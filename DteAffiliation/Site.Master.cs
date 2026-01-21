using DteAffiliation.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


namespace DteAffiliation
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                LoadAcademicYears();
                if (Session["AcademicYearID"] != null)
                {
                    ddlAcademicYear.SelectedValue = Session["AcademicYearID"].ToString();
                }

                if (Session["AcademicYearID"] == null)
                {
                    Session["AcademicYearID"] = 7;          // <-- 2025–26 ID
                    
                }



                LoadAcademicYears();

                
            }

            // ALWAYS RUN THESE
            ValidateSession();
            LoadUserInfo();
            ConfigureMenu();
            PreventBackAfterLogout();
        }


        // --------------------------------------------------------
        // VALIDATE SESSION
        // --------------------------------------------------------

        private void LoadAcademicYears()
        {
            DataTable dt = LoginDao.GetAcademicYears();   // ✔ CORRECT


            ddlAcademicYear.DataSource = dt;
            ddlAcademicYear.DataTextField = "Academic_Year";
            ddlAcademicYear.DataValueField = "Academic_Year_ID";
            ddlAcademicYear.DataBind();

            ddlAcademicYear.Items.Insert(0, new ListItem("-- Select Year --", "0"));
        }

        protected void ddlAcademicYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAcademicYear.SelectedValue != "0")
            {
                Session["AcademicYearID"] = ddlAcademicYear.SelectedValue;
                Session["AcademicYear"] = ddlAcademicYear.SelectedItem.Text;
            }
        }
        private void ValidateSession()
        {
            try
            {
                if (Session["Designation"] == null ||
                    Session["Username"] == null ||
                    Session["CollegeName"] == null)
                {
                    string currentPage = Request.Url.AbsolutePath.ToLower();

                    // Avoid redirect loop
                    if (!currentPage.Contains("sessionexpired.aspx") &&
                        !currentPage.Contains("login.aspx"))
                    {
                        Response.Redirect("~/SessionExpired.aspx", false);
                    }
                    else
                    {
                        Response.Redirect("~/login/login.aspx", false);
                    }
                }
            }
            catch
            {
                Response.Redirect("~/login/login.aspx", false);
            }
        }


        // --------------------------------------------------------
        // LOAD LOGGED-IN USER INFO
        // --------------------------------------------------------
        private void LoadUserInfo()
            {
                lblUserName.Text =
                    (Session["Username"]?.ToString() ?? "User")
                    + " (" + (Session["CollegeCode"]?.ToString() ?? "") + ")";

                lblCollegeName.Text = Session["CollegeName"]?.ToString() ?? "N/A";
            }


        private void ConfigureMenu()
        {
            int userType = Convert.ToInt32(Session["Designation"]);

            DataTable menuItems = DashboardDao.GetMenusByAccessLevel(userType);

            if (menuItems == null || menuItems.Rows.Count == 0)
                return;

            // Group rows by ParentID
            Dictionary<int, List<DataRow>> groupedMenus = new Dictionary<int, List<DataRow>>();
            foreach (DataRow row in menuItems.Rows)
            {
                int parentId = Convert.ToInt32(row["ParentID"]);
                if (!groupedMenus.ContainsKey(parentId))
                    groupedMenus[parentId] = new List<DataRow>();

                groupedMenus[parentId].Add(row);
            }

            navDynamicMenus.Controls.Clear();

            // Get current request path (without query string) for active checks
            string currentPath = Request.Url.AbsolutePath.ToLowerInvariant();

            if (!groupedMenus.ContainsKey(0))
                return; // no top-level menus

            foreach (DataRow topLevelMenu in groupedMenus[0])
            {
                // Read DB fields
                string rawTopUrl = topLevelMenu["MenuUrl"]?.ToString() ?? "";
                string topMenuText = topLevelMenu["MenuName"]?.ToString() ?? "";
                string topMenuIcon = topLevelMenu.Table.Columns.Contains("MenuIcon")
                    ? topLevelMenu["MenuIcon"]?.ToString()
                    : "fa-circle";

                HtmlGenericControl li = new HtmlGenericControl("li");
                li.Attributes["class"] = "nav-item";

                int menuId = Convert.ToInt32(topLevelMenu["MenuID"]);
                bool parentHasChildren = groupedMenus.ContainsKey(menuId);
                bool isActiveParent = false;

                // Resolve the URL (ResolveUrl returns app-relative as absolute path)
                string resolvedTopUrl = "";
                try
                {
                    resolvedTopUrl = string.IsNullOrWhiteSpace(rawTopUrl) ? "" : ResolveUrl(rawTopUrl);
                }
                catch
                {
                    resolvedTopUrl = rawTopUrl; // fallback in case ResolveUrl throws
                }

                // If parent has children -> create dropdown (same behavior as before)
                if (parentHasChildren)
                {
                    li.Attributes["class"] = "nav-item dropdown";

                    // Parent anchor toggles dropdown; keep as non-navigating toggle (href="#")
                    HtmlAnchor a = new HtmlAnchor
                    {
                        HRef = "#",
                        InnerHtml = $"<i class='fa {topMenuIcon}'></i> {topMenuText}"
                    };
                    a.Attributes["class"] = "nav-link dropdown-toggle";
                    a.Attributes["data-bs-toggle"] = "dropdown";
                    a.Attributes["role"] = "button";
                    a.Attributes["aria-haspopup"] = "true";
                    a.Attributes["aria-expanded"] = "false";

                    HtmlGenericControl dropdownMenu = new HtmlGenericControl("ul");
                    dropdownMenu.Attributes["class"] = "dropdown-menu custom-dropdown";

                    // Build children
                    foreach (DataRow childMenu in groupedMenus[menuId])
                    {
                        string childRawUrl = childMenu["MenuUrl"]?.ToString() ?? "";
                        string childText = childMenu["MenuName"]?.ToString() ?? "";
                        string childIcon = childMenu.Table.Columns.Contains("MenuIcon")
                            ? childMenu["MenuIcon"]?.ToString()
                            : "fa-angle-right";

                        string resolvedChildUrl = "";
                        try
                        {
                            resolvedChildUrl = string.IsNullOrWhiteSpace(childRawUrl) ? "" : ResolveUrl(childRawUrl);
                        }
                        catch
                        {
                            resolvedChildUrl = childRawUrl;
                        }

                        HtmlGenericControl childLi = new HtmlGenericControl("li");
                        HtmlAnchor childA = new HtmlAnchor
                        {
                            HRef = resolvedChildUrl,
                            InnerHtml = $"<i class='fa {childIcon}'></i> {childText}"
                        };
                        childA.Attributes["class"] = "dropdown-item text-white";

                        // Active check for child: compare path parts (ignore query strings)
                        if (!string.IsNullOrEmpty(resolvedChildUrl) && currentPath.Contains(new Uri(Request.Url, resolvedChildUrl).AbsolutePath.ToLowerInvariant()))
                        {
                            childA.Attributes["class"] += " active";
                            isActiveParent = true;
                        }

                        childLi.Controls.Add(childA);
                        dropdownMenu.Controls.Add(childLi);
                    }

                    if (isActiveParent)
                    {
                        a.Attributes["class"] += " active";
                    }

                    li.Controls.Add(a);
                    li.Controls.Add(dropdownMenu);
                }
                else
                {
                    // Parent has NO children -> make it a normal navigable link
                    HtmlAnchor a = new HtmlAnchor
                    {
                        HRef = string.IsNullOrWhiteSpace(resolvedTopUrl) ? "#" : resolvedTopUrl,
                        InnerHtml = $"<i class='fa {topMenuIcon}'></i> {topMenuText}"
                    };
                    a.Attributes["class"] = "nav-link";

                    // Active check: compare resolvedTopUrl path to currentPath
                    if (!string.IsNullOrWhiteSpace(resolvedTopUrl))
                    {
                        try
                        {
                            string topPath = new Uri(Request.Url, resolvedTopUrl).AbsolutePath.ToLowerInvariant();
                            if (currentPath == topPath || currentPath.Contains(topPath))
                            {
                                a.Attributes["class"] += " active";
                            }
                        }
                        catch
                        {
                            // fallback to simple contains if Uri fails
                            if (!string.IsNullOrWhiteSpace(resolvedTopUrl) && currentPath.Contains(resolvedTopUrl.ToLowerInvariant()))
                                a.Attributes["class"] += " active";
                        }
                    }

                    li.Controls.Add(a);
                }

                navDynamicMenus.Controls.Add(li);
            }
        }
        // --------------------------------------------------------
        // LOGOUT CLICK
        // --------------------------------------------------------
        protected void btnLogout_Click(object sender, EventArgs e)
            {
                try
                {
                    Session.Clear();
                    Session.Abandon();

                    // Clear authentication cookie
                    if (Request.Cookies[".ASPXAUTH"] != null)
                    {
                        Response.Cookies[".ASPXAUTH"].Expires = DateTime.Now.AddDays(-1);
                    }

                    // Prevent caching
                    Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.Cache.SetNoStore();

                    Response.Redirect("~/login/login.aspx", false);
                }
                catch
                {
                    Response.Redirect("~/login/login.aspx", false);
                }
            }

            // --------------------------------------------------------
            // PREVENT BROWSER BACK AFTER LOGOUT
            // --------------------------------------------------------
            private void PreventBackAfterLogout()
            {
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetNoStore();
                Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
                Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            }
        }
    }
