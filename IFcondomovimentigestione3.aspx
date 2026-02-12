<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondomovimentigestione3.aspx.cs" Inherits="IFcondomovimentigestione3" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >

    $(document).ready(function () {
        $("#<%= DPmovidatacompe.ClientID %>").datepicker();
        $("#<%= TXmoviimpo.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        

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
        <div style="position:absolute; left: 0px; top: 80px; width:150px;" runat="server">Data</div>
        <div style="position:absolute; left: 100px; top: 80px; width:150px;" runat="server"><asp:TextBox id="DPmovidatacompe" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 400px; top: 80px; width:150px;" runat="server">Cod.Protoc.</div>
        <div style="position:absolute;left: 475px; top: 80px"><asp:TextBox ID="TXmoviprotocol" runat="server" Text=""  MaxLength="10" Width="40px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 105px; width:150px;" runat="server">Descrizione</div>
        <div style="position:absolute;left: 100px; top: 105px"><asp:TextBox ID="TXmovidescri" runat="server" Text=""  MaxLength="100" Width="415px" CssClass="textbox"></asp:TextBox></div>
        <div id="LBimporto" style="position:absolute; left: 0px; top: 130px; width:150px;" runat="server">Importo</div>
        <div id="LBimporto2" style="position:absolute; left: 0px; top: 130px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Importo</div>
        <div style="position:absolute; left: 100px; top: 130px; width:150px;" runat="server"><asp:TextBox ID="TXmoviimpo" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox" Font-Bold="True"></asp:TextBox></div>
        <div id="LBcbrisorsaori" style="position:absolute; left: 0px; top: 155px; width:150px;" runat="server">Risorsa origine</div>
        <div id="LBcbrisorsaori2" style="position:absolute; left: 0px; top: 155px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Risorsa origine</div>
        <div style="position:absolute;left: 100px; top: 155px"><asp:DropDownList ID="CBrisorsaori" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="415px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="LBcbrisorsadesti" style="position:absolute; left: 0px; top: 180px; width:150px;" runat="server">Risorsa origine</div>
        <div id="LBcbrisorsadesti2" style="position:absolute; left: 0px; top: 180px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Risorsa origine</div>
        <div style="position:absolute;left: 100px; top: 180px"><asp:DropDownList ID="CBrisorsadesti" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="415px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 0px; top: 205px; width:150px;" runat="server">Rif.Pagamento</div>
        <div style="position:absolute;left: 100px; top: 205px"><asp:TextBox ID="TXmovirifpaga" runat="server" Text=""  MaxLength="100" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 205px; top: 205px; width:150px;" runat="server">Rif.Fattura</div>
        <div style="position:absolute;left: 280px; top: 205px"><asp:TextBox ID="TXmoviriffatt" runat="server" Text=""  MaxLength="100" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 350px; top: 235px"><asp:Button ID="Btsalva" runat="server" Text="Salva" style="width: 200px"  onclick="Btsalva_Click" /></div>
    </div>
    <input id="HIidcondominio" runat="server" type="text" style="display: none" />
    <input id="HIcondominio" runat="server" type="text" style="display: none" />

    <input id="HIritesi" runat="server" type="text" style="display: none" value="0" />
    </form>
</body>
</html>
