<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMfornitorisub.aspx.cs" Inherits="AjaxTBMfornitorisub" %>

<!DOCTYPE html>
<script type="text/javascript" >
    var tabselsub = "";
    var tabselMsub = "";
    function TABdiv_changesub(obj, objM) {
        $(tabselsub).removeClass('TABdivsel');
        $(tabselMsub).css('display', 'none');
        tabselsub = $(obj);
        tabselMsub = $(objM);
        $(tabselsub).addClass('TABdivsel');
        $(tabselMsub).css('display', 'block');
    };
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
            <div id="TBMfornitorisubgenerale" class="TABdivbase" style="width: 440px; height:480px;" >
                <div class="divsoggetti" style="left: 5px; top: 5px; width:430px;" runat="server">Rag.Sociale :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBforniragsoc" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 35px; width:430px;" runat="server">Tipo Attività :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornigruppo" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 65px; width:430px;" runat="server">Intidizzo :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBforniindi" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 95px; width:75px;" runat="server">CAP :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBfornicap" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 90px; top: 95px; width:270px;" runat="server">Città :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBfornicitta" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 370px; top: 95px; width:65px;" runat="server">Prov. :<div style="position:absolute; left: 43px; top:0px;"><asp:Label ID="LBforniprov" runat="server" Text="TO"></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 125px; width:140px;" runat="server">Nazione :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBnazioni" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 155px; top: 125px; width:280px;" runat="server">Referete :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBfornireferente" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 155px; width:190px;" runat="server">Cod.Fisc. :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBfornicodfis" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 200px; top: 155px; width:190px;" runat="server">P.IVA. :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBfornipiva" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 185px; width:430px;" runat="server">E-mail :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBforniemail" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 215px; width:430px;" runat="server">PEC :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBfornipec" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 245px; width:105px;" runat="server">Tel.1<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBfornitel1" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 112px; top: 245px; width:105px;" runat="server">Tel.2<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBfornitel2" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 219px; top: 245px; width:105px;" runat="server">Tel.3<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBfornitel3" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 325px; top: 245px; width:110px;" runat="server">FAX<div style="position:absolute; left: 35px; top:0px;"><asp:Label ID="LBfornifax" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 275px; width:430px;" runat="server">Sito WEB :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBforniweb" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 305px; width:430px;" runat="server">Pagamento :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBfornipagamento" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 335px; width:430px;" runat="server">Banca :<div style="position:absolute; left: 45px; top:0px;"><asp:Label ID="LBfornibanca" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 365px; width:430px;" runat="server">Att.Base :<div style="position:absolute; left: 65px; top:0px;"><asp:Label ID="LBtipoattribu" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 395px; width:430px; height:75px;" runat="server"><div style="position:absolute; left: 5px; top:0px;"><asp:Label ID="LBforninote" runat="server" Text="Label" Width="430" Height="60" Visible="True"></asp:Label></div></div>
            </div>
            <div id="TBMfornitorisubvario" class="TABdivbase" style="width: 440px;height:480px;" >
                <div style="border: 1px solid #C0C0C0; position:absolute; border-radius: 4px; left: 5px; top: 10px; width:430px; height: 135px;" runat="server"></div>
                <div style="position:absolute; left: 20px; top: 0px; width:250px; background-color: #FFFFFF; padding-left: 5px;" runat="server">Dati Corrispondenza se diversi da intestazione</div>
                <div class="divsoggetti" style="left: 10px; top: 25px; width:420px;" runat="server">Recapito :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornicorrecapito" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 55px; width:420px;" runat="server">Intidizzo :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornicorindi" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 85px; width:75px;" runat="server">CAP :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBfornicorcap" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 90px; top: 85px; width:270px;" runat="server">Città :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBfornicorcitta" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 365px; top: 85px; width:65px;" runat="server">Prov. :<div style="position:absolute; left: 43px; top:0px;"><asp:Label ID="LBfornicorprov" runat="server" Text="TO"></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 115px; width:140px;" runat="server">Lingua :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBlingua" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 155px; top: 115px; width:275px;" runat="server">Metodo spediz. :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBspedizione" runat="server" Text=""></asp:Label></div></div>
                <div style="border: 1px solid #C0C0C0; position:absolute; border-radius: 4px; left: 5px; top: 155px; width:430px; height: 195px;" runat="server"></div>
                <div style="position:absolute; left: 20px; top: 145px; width:110px; background-color: #FFFFFF; padding-left: 5px;" runat="server">Rappresentante</div>
                <div class="divsoggetti" style="left: 10px; top: 170px; width:420px;" runat="server">Cognome :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornirappcognome" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 200px; width:420px;" runat="server">Nome :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornirappnome" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 230px; width:250px;" runat="server">Nato a :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBfornirappcittanato" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 265px; top: 230px; width:65px;" runat="server">Prov. :<div style="position:absolute; left: 43px; top:0px;"><asp:Label ID="LBfornirappprov" runat="server" Text="TO"></asp:Label></div></div>
                <div class="divsoggetti" style="left: 335px; top: 230px; width:95px;" runat="server">il <div style="position:absolute; left: 20px; top:0px;"><asp:Label ID="LBfornirappdatanato" runat="server" Text="12/12/1212"></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 260px; width:420px;" runat="server">Intidizzo :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornirappresindi" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 290px; width:75px;" runat="server">CAP :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBforniraprescap" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 90px; top: 290px; width:270px;" runat="server">Città :<div style="position:absolute; left: 40px; top:0px;"><asp:Label ID="LBforniraprescitta" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 365px; top: 290px; width:65px;" runat="server">Prov. :<div style="position:absolute; left: 43px; top:0px;"><asp:Label ID="LBfornirapresprov" runat="server" Text="TO"></asp:Label></div></div>
                <div class="divsoggetti" style="left: 10px; top: 320px; width:140px;" runat="server">Nazione :<div style="position:absolute; left: 50px; top:0px;"><asp:Label ID="LBnazionerapres" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 360px; width:430px;" runat="server">C.C.I.A.A. :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornicciaa" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 390px; width:430px;" runat="server">INAIL :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBforniinail" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 420px; width:430px;" runat="server">INPAS :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBforniinps" runat="server" Text=""></asp:Label></div></div>
                <div class="divsoggetti" style="left: 5px; top: 450px; width:430px;" runat="server">Albo :<div style="position:absolute; left: 70px; top:0px;"><asp:Label ID="LBfornialbo" runat="server" Text=""></asp:Label></div></div>

            </div>
            <div id="TBfornitorisubgenerale" class="TABdiv TABdivsel" style="top: 0px;" onclick="TABdiv_changesub($(this), $('#TBMfornitorisubgenerale'));">Generale</div>
            <div id="TBfornitorisubvario" class="TABdiv" style="top: 0px;" onclick="TABdiv_changesub($(this), $('#TBMfornitorisubvario'));">Vario</div>

    </form>
</body>
</html>
    <script type="text/javascript" >
        tabselsub = $('#TBfornitorisubgenerale');
        tabselMsub = $('#TBMfornitorisubgenerale');
        $('#TBMfornitorisubgenerale').css('display', 'block');
    </script>
