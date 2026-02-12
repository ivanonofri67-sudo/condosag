<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcodorisorsa.aspx.cs" Inherits="IFcodorisorsa" %>

<!DOCTYPE html>
<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >
    $(document).ready(function () {
        $("#<%= TXrisorsalimite.ClientID %>").maskMoney();
        $("#<%= TXrisorsaldoinizio.ClientID %>").maskMoney();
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
        <div id="LBrisorsanome" style="position:absolute; left: 0px; top: 55px; width:150px;" runat="server">Nome risorsa</div>
        <div id="LBrisorsanome2" style="position:absolute; left: 0px; top: 55px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Nome risorsa</div>
        <div style="position:absolute;left: 150px; top: 55px"><asp:TextBox ID="TXrisorsanome" runat="server" Text=""  MaxLength="50" Width="300px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 80px">Tipo risorsa</div>
        <div style="position:absolute;left: 150px; top: 80px"><asp:DropDownList ID="CBtiporisorsa" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="200px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 0px; top: 105px; width:150px;">Limite riorsa €</div>
        <div style="position:absolute;left: 150px; top: 105px"><asp:TextBox ID="TXrisorsalimite" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 130px; width:150px;">Saldo iniziale €</div>
        <div style="position:absolute;left: 150px; top: 130px"><asp:TextBox ID="TXrisorsaldoinizio" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 155px; width:150px;">Risorsa predefinita</div>
        <div style="position:absolute;left: 150px; top: 155px"><asp:CheckBox ID="CHrisorsapredef" runat="server" /></div>
        <div style="position:absolute; left: 0px; top: 180px; width:150px;">Note</div>
        <div style="position:absolute;left: 150px; top: 180px"><asp:TextBox ID="TXrisorsanote" runat="server" Width="300px" TextMode="MultiLine" Height="150px" Wrap="False"></asp:TextBox></div>
        <div style="position:absolute; left: 360px; top: 340px"><asp:Button ID="Button1" runat="server" Text="Salva" /></div>

    </div>
    </form>
</body>
</html>
