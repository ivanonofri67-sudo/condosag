<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondostrutturaedit.aspx.cs" Inherits="IFcondostrutturaedit" %>

<!DOCTYPE html>
<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>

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
        <div id="LBstrutturatitolo" style="position:absolute; left: 0px; top: 5px; font-weight: bold; font-size: 12px;" runat="server">Condominio</div>
        <div id="LBnomecondo" style="position:absolute; left: 0px; top: 30px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div style="position:absolute; left: 0px; top: 55px">Codice Palazzina</div>
        <div style="position:absolute;left: 120px; top: 55px"><asp:TextBox ID="TXcondostrucodpala" runat="server" Text=""  MaxLength="5" Width="50px" CssClass="textbox"></asp:TextBox></div>
        <div id="LBerrorpalazzina" style="position:absolute; left: 190px; top: 55px; color: #FF0000;" runat="server"></div>
        <div id="LBcondostrucodscala" style="position:absolute; left: 0px; top: 80px" runat="server">Codice Subalterno</div>
        <div style="position:absolute;left: 120px; top: 80px"><asp:TextBox ID="TXcondostrucodscala" runat="server" Text=""  MaxLength="5" Width="50px" CssClass="textbox"></asp:TextBox></div>
        <div id="LBerrorsubparti" style="position:absolute; left: 190px; top: 80px; color: #FF0000;" runat="server"></div>

        <div style="position:absolute; left: 0px; top: 105px">Indirizzo Struttura</div>
        <div style="position:absolute;left: 120px; top: 105px"><asp:TextBox ID="TXcondostruindi" runat="server" Text=""  MaxLength="100" Width="300px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 130px">Descizione</div>
        <div style="position:absolute;left: 120px; top: 130px"><asp:TextBox ID="TXcondostrudescri" runat="server" Text=""  MaxLength="100" Width="300px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 155px">Dati Catastali</div>
        <div style="position:absolute;left: 120px; top: 155px"><asp:DropDownList ID="CBstrudaticatasto" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="300px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 360px; top: 185px"><asp:Button ID="Button1" runat="server" Text="Salva" /></div>

    </div>
    </form>
</body>
</html>
