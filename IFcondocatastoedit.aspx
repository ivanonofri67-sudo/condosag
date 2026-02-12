<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondocatastoedit.aspx.cs" Inherits="IFcondocatastoedit" %>

<!DOCTYPE html>
<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script type="text/javascript" >
    $(document).ready(function () {
        $("#<%= DPcatadomdata.ClientID %>").datepicker();
        CBcatatipodoma_change();
    });
    function CBcatatipodoma_change()
    {
        if ($("#<%= CBcatatipodoma.ClientID %>").val() == "Immobile accatastato") {
            $("#PNaccatastato").css("display", "block")
            $("#PNdomanda").css("display", "none")
        } else {
            $("#PNaccatastato").css("display", "none")
            $("#PNdomanda").css("display", "block")
        };
    }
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
        <div id="LBcatastotitolo" style="position:absolute; left: 0px; top: 5px; font-weight: bold; font-size: 12px;" runat="server">Condominio</div>
        <div id="LBnomecondo" style="position:absolute; left: 0px; top: 30px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div style="position:absolute; left: 0px; top: 55px">Tipo dati catastali</div>
        <div style="position:absolute;left: 120px; top: 55px"><asp:DropDownList ID="CBcatatipodoma" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="200px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="PNaccatastato"  style="position:absolute; left: 0px; top: 80px">
            <div style="position:absolute; left: 0px; top: 0px; width:150px;">Codice Comune</div>
            <div style="position:absolute;left: 150px; top: 0px"><asp:TextBox ID="TXcatacomunecod" runat="server" Text=""  MaxLength="50" Width="300px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 0px; top: 25px; width:150px;">Comune accatastamento</div>
            <div style="position:absolute;left: 150px; top: 25px"><asp:DropDownList ID="CBcatatipo" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="50px" CssClass="CBbase"></asp:DropDownList></div>
            <div style="position:absolute; left: 210px; top: 25px; width:150px;">T=Terreno / U=Urbano</div>
            <div style="position:absolute; left: 0px; top: 50px; width:150px;">Parte accatastata</div>
            <div style="position:absolute;left: 150px; top: 50px"><asp:DropDownList ID="CBcataparte" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="50px" CssClass="CBbase"></asp:DropDownList></div>
            <div style="position:absolute; left: 210px; top: 50px; width:150px;">I=Intero / P=Parte</div>
            <div style="position:absolute; left: 0px; top: 75px; width:150px;">Comune accatastamento</div>
            <div style="position:absolute;left: 150px; top: 75px"><asp:TextBox ID="TXcatacomune" runat="server" Text=""  MaxLength="100" Width="300px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 0px; top: 100px; width:150px;">Foglio</div>
            <div style="position:absolute;left: 150px; top: 100px"><asp:TextBox ID="TXcatafoglio" runat="server" Text=""  MaxLength="50" Width="300px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 0px; top: 125px; width:150px;">Particella</div>
            <div style="position:absolute;left: 150px; top: 125px"><asp:TextBox ID="TXcataparticella" runat="server" Text=""  MaxLength="50" Width="300px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 0px; top: 150px; width:150px;">Tipo Particella</div>
            <div style="position:absolute;left: 150px; top: 150px"><asp:DropDownList ID="CBcatapartitipo" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="50px" CssClass="CBbase"></asp:DropDownList></div>
            <div style="position:absolute; left: 210px; top: 150px; width:150px;">F=fondiaria / E=Edificabile</div>
            <div style="position:absolute; left: 0px; top: 175px; width:150px;">Subalterno</div>
            <div style="position:absolute;left: 150px; top: 175px"><asp:TextBox ID="TXcatasubalte" runat="server" Text=""  MaxLength="50" Width="300px" CssClass="textbox"></asp:TextBox></div>
        </div>
        <div id="PNdomanda"  style="position:absolute; left: 0px; top: 80px">
            <div style="position:absolute; left: 0px; top: 0px; width:150px;">Data richiesta domanda</div>
            <div style="position:absolute;left: 150px; top: 0px"><asp:TextBox id="DPcatadomdata" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 0px; top: 25px; width:150px;">Numero Domanda</div>
            <div style="position:absolute;left: 150px; top: 25px"><asp:TextBox ID="TXcatadomnum" runat="server" Text=""  MaxLength="10" Width="100px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 0px; top: 50px; width:150px;">Comune Domanda</div>
            <div style="position:absolute;left: 150px; top: 50px"><asp:TextBox ID="TXcatadomprov" runat="server" Text=""  MaxLength="2" Width="40px" CssClass="textbox"></asp:TextBox></div>

        </div>
        <div style="position:absolute; left: 0px; top: 280px">Note</div>
        <div style="position:absolute;left: 70px; top: 280px"><asp:TextBox ID="TXcatanote" runat="server" Width="380px" TextMode="MultiLine" Height="130px" Wrap="False"></asp:TextBox></div>
        <div style="position:absolute; left: 360px; top: 420px"><asp:Button ID="Button1" runat="server" Text="Salva" /></div>

    </div>
    </form>
</body>
</html>
