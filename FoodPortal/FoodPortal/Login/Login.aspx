<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="FoodPortal.Login.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>FoodPortal - Admin Login</title>

    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Optional: Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet" />

    <style>
        body {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .login-card {
            background: white;
            border-radius: 16px;
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.1);
            padding: 40px;
            width: 100%;
            max-width: 420px;
        }

        .login-header {
            text-align: center;
            margin-bottom: 30px;
        }

        .login-header h2 {
            color: #333;
            font-weight: 700;
        }

        .login-header p {
            color: #777;
            font-size: 14px;
        }

        .form-control {
            border-radius: 10px;
            padding: 12px 15px;
            font-size: 16px;
        }

        .btn-login {
            background: #ff6b6b;
            border: none;
            border-radius: 10px;
            padding: 12px;
            font-size: 16px;
            font-weight: 600;
            transition: all 0.3s;
        }

        .btn-login:hover {
            background: #ff5252;
            transform: translateY(-2px);
        }

        .alert {
            border-radius: 10px;
            font-size: 14px;
        }

        .logo-img {
            width: 80px;
            margin-bottom: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="login-card">
                <div class="login-header">
                    <!-- You can add your logo here -->
                    <img src="../Images/logo.png" alt="FoodPortal" class="logo-img" onerror="this.style.display='none'" />
                    <h2>Welcome Back</h2>
                    <p>Sign in to access Admin Dashboard</p>
                </div>

                <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger d-none" role="alert"></asp:Label>

                <div class="mb-3">
                    <label for="txtUsername" class="form-label"><i class="bi bi-person-circle"></i> Username</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter username" required="true"></asp:TextBox>
                </div>

                <div class="mb-4">
                    <label for="txtPassword" class="form-label"><i class="bi bi-lock-fill"></i> Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter password" required="true"></asp:TextBox>
                </div>

                <div class="d-grid">
                    <asp:Button ID="btnLogin" runat="server" Text="Login as Admin" CssClass="btn btn-login text-white" OnClick="btnLogin_Click" />
                </div>

                <div class="text-center mt-3">
                    <small class="text-muted">© 2025 FoodPortal - All Rights Reserved</small>
                </div>
            </div>
        </div>
    </form>

    <!-- Bootstrap 5 JS (Optional for better UX) -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>