using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DteAffiliation.login
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Page load logic here
        }

        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Example: reload dashboard based on year
                // LoadDashboardData(Convert.ToInt32(ddlYear.SelectedValue));
            }
            catch (Exception ex)
            {
                // Optional: log the error
            }
        }
    
}
}