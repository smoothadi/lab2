<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OnlineForm.aspx.cs" Inherits="OnlineRegistration.OnlineForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>OnlineForm</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Online Registration</h2>
            Name: <asp:TextBox ID="txtName" runat="server" /><br />
            Contact: <asp:TextBox ID="txtContact" runat="server" /><br />
            City: <asp:TextBox ID="txtCity" runat="server" /><br />
            Password: <asp:TextBox ID="txtPass" runat="server" TextMode="Password" /><br />
            Confirm: <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" /><br />
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            <asp:Label ID="lblMsg" runat="server" />
            <asp:GridView ID="gvUsers" runat="server" />
        </div>
    </form>
</body>
</html>
