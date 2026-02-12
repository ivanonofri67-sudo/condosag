<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondoattivita.aspx.cs" Inherits="IFcondoattivita" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >

</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="Content/bootstrap.css" rel="stylesheet" />
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div  style="position:absolute; left: 0px; top: 5px; width:150px;" runat="server">Gruppo</div>
        <div style="position:absolute;left: 70px; top: 5px"><asp:DropDownList ID="CBgruppoattivita" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="250px" CssClass="CBbase" AutoPostBack="True"></asp:DropDownList></div>
        <div style="position:absolute;left: 5px; top: 30px">
            <asp:GridView ID="DGforniattivita" runat="server"></asp:GridView>


        </div>
    </form>
</body>
</html>
