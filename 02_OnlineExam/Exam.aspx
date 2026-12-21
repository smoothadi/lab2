<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Exam.aspx.cs" Inherits="OnlineExam.Exam" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Exam</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Online Exam</h2>
            1. What is 2 + 2?
            <asp:RadioButtonList ID="q1" runat="server">
                <asp:ListItem>3</asp:ListItem>
                <asp:ListItem>4</asp:ListItem>
            </asp:RadioButtonList>
            2. Capital of France?
            <asp:RadioButtonList ID="q2" runat="server">
                <asp:ListItem>Berlin</asp:ListItem>
                <asp:ListItem>Paris</asp:ListItem>
            </asp:RadioButtonList>
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            <asp:Label ID="lblResult" runat="server" />
        </div>
    </form>
</body>
</html>
