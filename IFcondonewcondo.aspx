<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondonewcondo.aspx.cs" Inherits="IFcondonewcondo" %>

<!DOCTYPE html>
<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>

<script type="text/javascript" >


    $(document).ready(function () {
        $("#<%= DPesedataape.ClientID %>").datepicker();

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
        <div id="LBcondonome" style="position:absolute; left: 0px; top: 5px" runat="server">Nome Condominio</div>
        <div id="LBcondonome2" style="position:absolute; left: 0px; top: 5px; color: #FF0000; font-weight: bold; display: none;" runat="server">Nome Condominio</div>
        <div style="position:absolute;left: 120px; top: 5px"><asp:TextBox ID="TXcondonome" runat="server" Text=""  MaxLength="100" Width="300px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 30px" runat="server">Data inizio nuovo esercizio</div>
        <div style="position:absolute;left: 180px; top: 30px"><asp:TextBox id="DPesedataape" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 300px; top: 30px"><asp:Button ID="Button1" runat="server" Text="Salva" /></div>
    </form>
</body>
</html>
