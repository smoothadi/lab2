<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="OnlineExam.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Student Login</h2>
            Username: <asp:TextBox ID="txtUser" runat="server" /><br />
            Password: <asp:TextBox ID="txtPass" runat="server" TextMode="Password" /><br />
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
            <asp:Label ID="lblMsg" runat="server" />
        </div>
    </form>
</body>
</html>
