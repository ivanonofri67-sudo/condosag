<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMsoggettisub.aspx.cs" Inherits="AjaxTBMsoggettisub" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                <div class="divsoggetti" style="left: 5px; top: 5px; width:440px;" runat="server">Denominaz. :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBsoggettidenome" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 35px; width:440px;" runat="server">Intidizzo :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBsoggettiindi" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 65px; width:80px;" runat="server">CAP :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBsoggetticap" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 95px; top: 65px; width:270px;" runat="server">Città :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBsoggetticitta" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 375px; top: 65px; width:70px;" runat="server">Prov. :<div style="position:absolute; left: 43px; top:0px;"><asp:Label ID="LBsoggettiprov" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 95px; width:140px;" runat="server">Nazione :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBnazioni" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 150px; top: 95px; width:160px;" runat="server">Cod.Fisc. :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBsoggetticf" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 315px; top: 95px; width:130px;" runat="server">P.IVA. :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBsoggettipiva" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 125px; width:440px;" runat="server">E-mail :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBsoggettiemail" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 155px; width:440px;" runat="server">PEC :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBsoggettipec" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 185px; width:105px;" runat="server">Tel.1<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBsoggettitel1" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 115px; top: 185px; width:105px;" runat="server">Tel.2<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBsoggettitel2" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 225px; top: 185px; width:105px;" runat="server">Tel.3<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBsoggettitel3" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 335px; top: 185px; width:110px;" runat="server">FAX<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBsoggettifax" runat="server" Text=""></asp:Label></div></div>
                <div style="border: 1px solid #C0C0C0; position:absolute; border-radius: 4px; left: 5px; top: 220px; width:440px; height: 130px;" runat="server"></div>
                <div style="position:absolute; left: 20px; top: 210px; width:180px; background-color: #FFFFFF; padding-left: 5px;" runat="server">Recapito alternativo se diverso</div>
                <div class="divsoggetti" style="left: 10px; top: 230px; width:430px;" runat="server">Denominaz. :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBsoggettidenomealt" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 260px; width:430px;" runat="server">Intidizzo :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBsoggettiindialt" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 290px; width:75px;" runat="server">CAP :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBsoggetticapalt" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 90px; top: 290px; width:275px;" runat="server">Città :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBsoggetticittaalt" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 375px; top: 290px; width:65px;" runat="server">Prov. :<div style="position:absolute; left: 43px; top:0px;"><asp:Label ID="LBsoggettiprovalt" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 320px; width:140px;" runat="server">Nazione :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBnazionialt" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 355px; width:440px; height:55px;" runat="server">
                    <div style="position:absolute; left: 5px; top:0px;">Tipo corrisp. :<asp:Label ID="LBsoggettipostaracco" runat="server" Text=""></asp:Label></div>
                    <div style="position:absolute; left: 150px; top:0px;">Priorità corrisp. :<asp:Label ID="LBsoggettipostapriorita" runat="server" Text=""></asp:Label></div>
                    <div style="position:absolute; left: 330px; top:0px;">Creato il :<asp:Label ID="LBsoggettiinizio" runat="server" Text=""></asp:Label></div>
                    <div style="position:absolute; left: 5px; top: 25px;">Modalità pagam.rate :<asp:Label ID="LBsoggettitiporate" runat="server" Text=""></asp:Label></div>
                    <div style="position:absolute; left: 250px; top:25px;">Tipo diritto soggetto :<asp:Label ID="LBsoggettidiritto" runat="server" Text=""></asp:Label></div>
                </div>
                <div class="divsoggetti" style="left: 5px; top: 415px; width:440px; height:65px;" runat="server"><div style="position:absolute; left: 5px; top:0px;"><asp:Label ID="LBsoggettinote" runat="server" Text="Label" Width="430" Height="60" Visible="True"></asp:Label></div></div>

    </form>
</body>
</html>
