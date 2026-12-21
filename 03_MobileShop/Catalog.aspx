<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Catalog.aspx.cs" Inherits="MobileShop.Catalog" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Catalog</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Mobile Phone Shop</h2>
            <asp:Repeater ID="rptPhones" runat="server">
                <ItemTemplate>
                    <h3><%# Eval("Name") %></h3>
                    Brand: <%# Eval("Brand") %> | Price: Rs.<%# Eval("Price") %>
                    <button type="button" onclick="alert('Added to cart!')">Add to Cart</button>
                    <hr />
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>
