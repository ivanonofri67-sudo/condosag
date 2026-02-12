<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondofondi.aspx.cs" Inherits="IFcondofondi" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >
    $(document).ready(function () {

        $("#<%= TXfondisaldoinizio.ClientID %>").maskMoney();
    });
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
    <div>
        <div id="LBtitolo" style="position:absolute; left: 0px; top: 5px; font-weight: bold; font-size: 12px;" runat="server">Condominio</div>
        <div id="LBnomecondo" style="position:absolute; left: 0px; top: 30px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div id="LBfondidescri" style="position:absolute; left: 0px; top: 55px; width:150px;" runat="server">Fondo</div>
        <div id="LBfondidescri2" style="position:absolute; left: 0px; top: 55px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Fondo</div>
        <div style="position:absolute;left: 150px; top: 55px"><asp:TextBox ID="TXfondidescri" runat="server" Text=""  MaxLength="50" Width="300px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 80px">Risorsa</div>
        <div style="position:absolute;left: 150px; top: 80px"><asp:DropDownList ID="CBrisorsa" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="200px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 0px; top: 105px; width:150px;">Saldo iniziale €</div>
        <div style="position:absolute;left: 150px; top: 105px"><asp:TextBox ID="TXfondisaldoinizio" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 360px; top: 130px"><asp:Button ID="Button1" runat="server" Text="Salva" /></div>

    </div>
    </form>
</body>
</html>
