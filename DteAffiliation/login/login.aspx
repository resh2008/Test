<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="DteAffiliation.login.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>DTE Affiliation Portal - Login</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        body {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            background: linear-gradient(135deg, #1a2a6c, #b21f1f, #fdbb2d);
            padding: 20px;
            position: relative;
        }
        
        body::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-image: url('https://images.unsplash.com/photo-1523050854058-8df90110c9f1?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=2070&q=80');
            background-size: cover;
            background-position: center;
            opacity: 0.15;
            z-index: -1;
        }
        
        .login-container {
            width: 100%;
            max-width: 450px;
            background: rgba(255, 255, 255, 0.95);
            border-radius: 20px;
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.3);
            overflow: hidden;
            backdrop-filter: blur(10px);
        }
        
        .login-header {
            background: linear-gradient(135deg, rgba(26, 42, 108, 0.9), rgba(178, 31, 31, 0.9));
            color: white;
            padding: 30px 20px;
            text-align: center;
            position: relative;
            overflow: hidden;
        }
        
        .login-header::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-image: url('https://images.unsplash.com/photo-1523240795612-9a054b0db644?ixlib=rb-4.0.3&auto=format&fit=crop&w=1350&q=80');
            background-size: cover;
            background-position: center;
            opacity: 0.2;
            z-index: 0;
        }
        
        .login-header-content {
            position: relative;
            z-index: 1;
        }
        
        .login-header h1 {
            font-size: 28px;
            margin-bottom: 10px;
            font-weight: 700;
            text-shadow: 1px 1px 3px rgba(0, 0, 0, 0.3);
        }
        
        .kannada-heading {
            font-size: 24px;
            margin-bottom: 15px;
            font-weight: 600;
            text-shadow: 1px 1px 3px rgba(0, 0, 0, 0.3);
        }
        
        .login-header p {
            font-size: 18px;
            opacity: 0.9;
            text-shadow: 1px 1px 2px rgba(0, 0, 0, 0.3);
        }
        
        .login-form {
            padding: 30px;
        }
        
        .form-group {
            margin-bottom: 20px;
            position: relative;
        }
        
        .form-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: 500;
            color: #333;
        }
        
        .form-group input {
            width: 100%;
            padding: 15px 15px 15px 45px;
            border: 1px solid #ddd;
            border-radius: 10px;
            font-size: 16px;
            transition: all 0.3s;
        }
        
        .form-group input:focus {
            border-color: #1a2a6c;
            box-shadow: 0 0 0 2px rgba(26, 42, 108, 0.2);
            outline: none;
        }
        
        .form-group i {
            position: absolute;
            left: 15px;
            top: 40px;
            color: #1a2a6c;
            font-size: 18px;
        }
        
        .captcha-container {
            display: flex;
            align-items: center;
            gap: 15px;
            margin-bottom: 20px;
        }
        
        .captcha-box {
            flex: 1;
            background: #f5f5f5;
            padding: 12px;
            border-radius: 8px;
            text-align: center;
            font-size: 24px;
            font-weight: bold;
            letter-spacing: 5px;
            color: #1a2a6c;
            border: 1px dashed #1a2a6c;
            cursor: pointer;
            transition: all 0.3s;
        }
        
        .captcha-box:hover {
            background: #e9e9e9;
        }
        
        .captcha-input {
            flex: 1;
            padding: 12px;
            border: 1px solid #ddd;
            border-radius: 8px;
            font-size: 16px;
        }
        
        .login-btn {
            width: 100%;
            padding: 15px;
            background: linear-gradient(135deg, #1a2a6c, #b21f1f);
            color: white;
            border: none;
            border-radius: 10px;
            font-size: 18px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s;
            margin-top: 10px;
        }
        
        .login-btn:hover {
            transform: translateY(-3px);
            box-shadow: 0 7px 15px rgba(0, 0, 0, 0.2);
        }
        
        .login-footer {
            text-align: center;
            margin-top: 20px;
            color: #666;
            font-size: 14px;
        }
        
        .login-footer a {
            color: #1a2a6c;
            text-decoration: none;
            font-weight: 500;
        }
        
        .login-footer a:hover {
            text-decoration: underline;
        }
        
        .language-toggle {
            text-align: center;
            margin-top: 15px;
        }
        
        .language-toggle button {
            background: none;
            border: none;
            color: #1a2a6c;
            cursor: pointer;
            font-size: 14px;
            text-decoration: underline;
        }
        
        .alert {
            padding: 12px 15px;
            border-radius: 8px;
            margin-bottom: 20px;
            font-weight: 500;
        }
        
        .alert-success {
            background-color: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        
        .alert-danger {
            background-color: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
        
        @media (max-width: 480px) {
            .login-container {
                border-radius: 15px;
            }
            
            .login-header {
                padding: 20px 15px;
            }
            
            .login-header h1 {
                font-size: 24px;
            }
            
            .kannada-heading {
                font-size: 20px;
            }
            
            .login-form {
                padding: 20px;
            }
            
            .captcha-container {
                flex-direction: column;
            }
            
            .captcha-box, .captcha-input {
                width: 100%;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <div class="login-header">
                <div class="login-header-content">
                    <h1>Department Of Technical Education</h1>
                    <div class="kannada-heading">ತಾಂತ್ರಿಕ ಶಿಕ್ಷಣ ಇಲಾಖೆ</div>
                    <p>DTE Affiliation Portal</p>
                    <p>ಡಿಟಿಇ ಅಫಿಲಿಯೇಶನ್ ಪೋರ್ಟಲ್</p>
                </div>
            </div>
            
            <div class="login-form">
                <!-- Success Message -->
                <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success" Visible="false" />
                
                   <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" />  
               
                <br />
                <br />
                <div class="form-group">
                    <label for="txtUsername">Username</label>
                    <i class="fas fa-user"></i>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter your username" />
                </div>
                
                <div class="form-group">
                    <label for="txtPassword">Password</label>
                    <i class="fas fa-lock"></i>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter your password" />
                </div>
                
                <div class="form-group">
                    <label>Captcha Verification</label>
                    <div class="captcha-container">
                        <asp:Label ID="lblCaptcha" runat="server" CssClass="captcha-box" />
                        <asp:TextBox ID="txtCaptcha" runat="server" CssClass="captcha-input" onkeyup="this.value = this.value.toUpperCase();" placeholder="Enter captcha" />
                    </div>
                    <asp:Button ID="btnRefreshCaptcha" runat="server" Text="⟳" CssClass="btn btn-outline-secondary" 
                        OnClick="btnRefreshCaptcha_Click" style="margin-top: 5px; padding: 5px 10px; border-radius: 5px; background: #f8f9fa; border: 1px solid #ced4da;" />
                    <asp:Label ID="lblCaptchaError" runat="server" CssClass="text-danger" />
                </div>
                
                <asp:Button ID="btnLoginUnified" runat="server" Text="Login" 
                    CssClass="login-btn" OnClick="btnLoginUnified_Click" />
                
                <div class="login-footer">
                    <p>
                        <a href="ForgotPassword.aspx">Forgot Password?</a> | 
                        <a href="Registration.aspx">New User Registration</a>
                    </p>
                </div>
                
                <div class="language-toggle">
                    <button type="button" id="toggle-lang">Switch to Kannada</button>
                </div>
            </div>
        </div>
    </form>

    <script>
        // Language toggle functionality
        document.getElementById('toggle-lang').addEventListener('click', function() {
            const button = this;
            const labels = document.querySelectorAll('label');
            const placeholders = document.querySelectorAll('input[type="text"], input[type="password"]');
            const loginBtn = document.getElementById('<%= btnLoginUnified.ClientID %>');
            const footerLinks = document.querySelectorAll('.login-footer a');
            
            if (button.textContent === 'Switch to Kannada') {
                // Switch to Kannada
                labels[0].textContent = 'ಬಳಕೆದಾರಹೆಸರು';
                labels[1].textContent = 'ಗುಪ್ತಪದ';
                labels[2].textContent = 'ಕ್ಯಾಪ್ಚಾ ಪರಿಶೀಲನೆ';
                
                placeholders[0].placeholder = 'ನಿಮ್ಮ ಬಳಕೆದಾರಹೆಸರನ್ನು ನಮೂದಿಸಿ';
                placeholders[1].placeholder = 'ನಿಮ್ಮ ಗುಪ್ತಪದವನ್ನು ನಮೂದಿಸಿ';
                placeholders[2].placeholder = 'ಕ್ಯಾಪ್ಚಾ ನಮೂದಿಸಿ';
                
                loginBtn.value = 'ಲಾಗಿನ್';
                
                footerLinks[0].textContent = 'ಗುಪ್ತಪದ ಮರೆತಿರಾ?';
                footerLinks[1].textContent = 'ಹೊಸ ಬಳಕೆದಾರ ನೋಂದಣಿ';
                
                button.textContent = 'Switch to English';
            } else {
                // Switch to English
                labels[0].textContent = 'Username';
                labels[1].textContent = 'Password';
                labels[2].textContent = 'Captcha Verification';
                
                placeholders[0].placeholder = 'Enter your username';
                placeholders[1].placeholder = 'Enter your password';
                placeholders[2].placeholder = 'Enter captcha';
                
                loginBtn.value = 'Login';
                
                footerLinks[0].textContent = 'Forgot Password?';
                footerLinks[1].textContent = 'New User Registration';
                
                button.textContent = 'Switch to Kannada';
            }
        });
        
        // Add click handler to captcha label for refresh
        document.getElementById('<%= lblCaptcha.ClientID %>').addEventListener('click', function() {
            document.getElementById('<%= btnRefreshCaptcha.ClientID %>').click();
        });
    </script>
</body>
</html>