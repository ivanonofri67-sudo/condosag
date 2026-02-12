<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondoforniedit.aspx.cs" Inherits="IFcondoforniedit" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >
    var tabsel = "";
    var tabselM = "";
    function TABdiv_change(obj, objM) {
        $(tabsel).removeClass('TABdivsel');
        $(tabselM).css('display', 'none');
        tabsel = $(obj);
        tabselM = $(objM);
        $(tabsel).addClass('TABdivsel');
        $(tabselM).css('display', 'block');
    };
    function Divoscure(bol) {
        if (bol) {
            $("#DivOscure").css("display", "block");
        } else {
            $("#DivOscure").css("display", "none");
        }

    };
    function dialogbox_open(titolo, locat, win, hei, funesc1) {
        //Divoscure(true);
        //$('#dialogbox').show();
        //alert(locat);
        
        $('#dialog').dialog({
            width: win,
            height: hei,
            title: titolo,
            close: function (event, ui) {
                Ifbasedialog.location.href = "IFnull.html";
                Divoscure(false);
                location.reload();
            },
            open: function (event, ui) { Ifbasedialog.location.href = locat }
        });

    };
    function BTidattivita_click(ope)
    {
        dialogbox_open('Gestione Attività Fornitore', 'IFcondoattivita.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() , 400, 450, '');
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
        <div style="position: absolute;top: 0px;">
        <div id="TBMgenerale" class="TABdivbase" style="width: 525px;" >
        <div id="LBragsoc" style="position:absolute; left: 5px; top: 5px; width:150px;" runat="server">Rag.Sociale</div>
        <div id="LBragsoc2" style="position:absolute; left: 5px; top: 5px; width:150px; display:none; color: #FF0000; font-weight: bold;" runat="server">Rag.Sociale</div>
        <div style="position:absolute;left: 90px; top: 5px"><asp:TextBox ID="TXforniragsoc" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
        <div id="LBidattivita" style="position:absolute; left: 5px; top: 30px; width:150px;" runat="server">Tipo Attività</div>
        <div id="LBidattivita2" style="position:absolute; left: 5px; top: 30px; width:150px; display:none; color: #FF0000; font-weight: bold;" runat="server">Tipo Attività</div>
        <div style="position:absolute;left: 90px; top: 30px"><asp:DropDownList ID="CBidattivita" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="400px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="BTidattivita" onclick="Divoscure(true); BTidattivita_click('');" runat="server" style="left: 495px; top: 28px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
        <div style="position:absolute; left: 5px; top: 55px; width:150px;" runat="server">Attribuzione</div>
        <div style="position:absolute;left: 90px; top: 55px"><asp:DropDownList ID="CBrelmovi" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="400px" CssClass="CBbase" AutoPostBack="True"></asp:DropDownList></div>
        <div style="position:absolute;left: 90px; top: 80px"><asp:DropDownList ID="CBsogattribuzione" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="230px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 5px; top: 105px; width:150px;" runat="server">Indirizzo</div>
        <div style="position:absolute;left: 90px; top: 105px"><asp:TextBox ID="TXforniindi" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 130px; width:150px;" runat="server">C.A.P.</div>
        <div style="position:absolute;left: 90px; top: 130px"><asp:TextBox ID="TXfornicap" runat="server" Text=""  MaxLength="5" Width="60px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 160px; top: 130px; width:150px;" runat="server">Città</div>
        <div style="position:absolute;left: 200px; top: 130px"><asp:TextBox ID="TXfornicitta" runat="server" Text=""  MaxLength="100" Width="220px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 440px; top: 130px; width:150px;" runat="server">Prov.</div>
        <div style="position:absolute;left: 480px; top: 130px"><asp:TextBox ID="TXforniprov" runat="server" Text=""  MaxLength="2" Width="40px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 155px; width:150px;" runat="server">Referente</div>
        <div style="position:absolute;left: 90px; top: 155px"><asp:TextBox ID="TXfornireferente" runat="server" Text=""  MaxLength="100" Width="200px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 300px; top: 155px; width:150px;" runat="server">Nazione</div>
        <div style="position:absolute;left: 350px; top: 155px"><asp:DropDownList ID="CBidnazioni" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="140px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="BTidnazioni" onclick="Divoscure(true); BTidnazioni_click('BTidnazioni');" runat="server" style="left: 495px; top: 153px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
        <div style="position:absolute; left: 5px; top: 180px; width:150px;" runat="server">Cod.Fiscale</div>
        <div style="position:absolute;left: 90px; top: 180px"><asp:TextBox ID="TXfornicodfis" runat="server" Text=""  MaxLength="16" Width="150px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 290px; top: 180px; width:150px;" runat="server">Partita.IVA</div>
        <div style="position:absolute;left: 370px; top: 180px"><asp:TextBox ID="TXfornipiva" runat="server" Text=""  MaxLength="13" Width="150px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 205px; width:150px;" runat="server">E-mail</div>
        <div style="position:absolute;left: 90px; top: 205px"><asp:TextBox ID="TXforniemail" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 230px; width:150px;" runat="server">PEC</div>
        <div style="position:absolute;left: 90px; top: 230px"><asp:TextBox ID="TXfornipec" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 255px; width:150px;" runat="server">Telef.1</div>
        <div style="position:absolute;left: 90px; top: 255px"><asp:TextBox ID="TXfornitel1" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 300px; top: 255px; width:150px;" runat="server">Telef.2</div>
        <div style="position:absolute;left: 350px; top: 255px"><asp:TextBox ID="TXfornitel2" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 280px; width:150px;" runat="server">Telef.3</div>
        <div style="position:absolute;left: 90px; top: 280px"><asp:TextBox ID="TXfornitel3" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 300px; top: 280px; width:150px;" runat="server">Fax</div>
        <div style="position:absolute;left: 350px; top: 280px"><asp:TextBox ID="TXfornifax" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 305px; width:150px;" runat="server">Sito WEB</div>
        <div style="position:absolute;left: 90px; top: 305px"><asp:TextBox ID="TXforniweb" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 330px; width:150px;" runat="server">Pagamento</div>
        <div style="position:absolute;left: 90px; top: 330px"><asp:TextBox ID="TXfornipagamento" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 355px; width:150px;" runat="server">Banca</div>
        <div style="position:absolute;left: 90px; top: 355px"><asp:TextBox ID="TXfornibanca" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 380px; width:150px;" runat="server">Note</div>
        <div style="position:absolute;left: 90px; top: 380px"><asp:TextBox ID="TXforninote" runat="server" Width="430px" TextMode="MultiLine" Height="110px" Wrap="False"></asp:TextBox></div>
        </div>
        <div id="TBMvario" class="TABdivbase" style="width: 525px;">
            <div style="border: 1px solid #C0C0C0; position:absolute; border-radius: 4px; left: 5px; top: 10px; width:510px; height: 125px;" runat="server"></div>
            <div style="position:absolute; left: 20px; top: 5px; width:280px; background-color: #FFFFFF; padding-left: 5px;" runat="server">Dati Corrispondenza se diversi da intestazione</div>
            <div style="position:absolute; left: 10px; top: 25px; width:150px;" runat="server">Recapito</div>
            <div style="position:absolute;left: 80px; top: 25px"><asp:TextBox ID="TXfornicorrecapito" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 50px; width:150px;" runat="server">Indirizzo</div>
            <div style="position:absolute;left: 80px; top: 50px"><asp:TextBox ID="TXfornicorindi" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 75px; width:150px;" runat="server">C.A.P.</div>
            <div style="position:absolute;left: 80px; top: 75px"><asp:TextBox ID="TXfornicorcap" runat="server" Text=""  MaxLength="5" Width="60px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 160px; top: 75px; width:150px;" runat="server">Città</div>
            <div style="position:absolute;left: 200px; top: 75px"><asp:TextBox ID="TXfornicorcitta" runat="server" Text=""  MaxLength="100" Width="220px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 435px; top: 75px; width:150px;" runat="server">Prov.</div>
            <div style="position:absolute;left: 470px; top: 75px"><asp:TextBox ID="TXfornicorprov" runat="server" Text=""  MaxLength="2" Width="40px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 100px; width:150px;" runat="server">Lingua</div>
            <div style="position:absolute;left: 80px; top: 100px"><asp:DropDownList ID="CBidnazioniling" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="130px" CssClass="CBbase"></asp:DropDownList></div>
            <div id="BTidnazioniling" onclick="Divoscure(true); BTidnazioni_click('BTidnazioniling');" runat="server" style="left: 215px; top: 98px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
            <div style="position:absolute; left: 250px; top: 100px; width:150px;" runat="server">Metodo spediz.</div>
            <div style="position:absolute;left: 340px; top: 100px"><asp:DropDownList ID="CBidspedizione" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="140px" CssClass="CBbase"></asp:DropDownList></div>
            <div id="BTidspedizione" onclick="Divoscure(true); BTidspedizione_click('BTidspedizione');" runat="server" style="left: 485px; top: 98px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>

            <div style="border: 1px solid #C0C0C0; position:absolute; border-radius: 4px; left: 5px; top: 145px; width:510px; height: 175px;" runat="server"></div>
            <div style="position:absolute; left: 20px; top: 140px; width:110px; background-color: #FFFFFF; padding-left: 5px;" runat="server">Rappresentante</div>
            <div style="position:absolute; left: 10px; top: 160px; width:150px;" runat="server">Cognome</div>
            <div style="position:absolute;left: 80px; top: 160px"><asp:TextBox ID="TXfornirappcognome" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 185px; width:150px;" runat="server">Nome</div>
            <div style="position:absolute;left: 80px; top: 185px"><asp:TextBox ID="TXfornirappnome" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 210px; width:150px;" runat="server">Nato a</div>
            <div style="position:absolute;left: 50px; top: 210px"><asp:TextBox ID="TXfornirappcittanato" runat="server" Text=""  MaxLength="100" Width="220px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 280px; top: 210px; width:150px;" runat="server">Prov.</div>
            <div style="position:absolute;left: 315px; top: 210px"><asp:TextBox ID="TXfornirappprov" runat="server" Text=""  MaxLength="2" Width="40px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 365px; top: 210px; width:150px;" runat="server">Data nascita</div>
            <div style="position:absolute;left: 440px; top: 210px"><asp:TextBox id="DPfornirappdatanato" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 235px; width:150px;" runat="server">Indirizzo</div>
            <div style="position:absolute;left: 80px; top: 235px"><asp:TextBox ID="TXfornirappresindi" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 260px; width:150px;" runat="server">C.A.P.</div>
            <div style="position:absolute;left: 80px; top: 260px"><asp:TextBox ID="TXforniraprescap" runat="server" Text=""  MaxLength="5" Width="60px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 160px; top: 260px; width:150px;" runat="server">Città</div>
            <div style="position:absolute;left: 200px; top: 260px"><asp:TextBox ID="TXforniraprescitta" runat="server" Text=""  MaxLength="100" Width="220px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 435px; top: 260px; width:150px;" runat="server">Prov.</div>
            <div style="position:absolute;left: 470px; top: 260px"><asp:TextBox ID="TXfornirapresprov" runat="server" Text=""  MaxLength="2" Width="40px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 285px; width:150px;" runat="server">Nazionalità</div>
            <div style="position:absolute;left: 80px; top: 285px"><asp:DropDownList ID="CBidnazionerapres" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="130px" CssClass="CBbase"></asp:DropDownList></div>
            <div id="BTidnazionerapres" onclick="Divoscure(true); BTidnazionerapres_click('BTidnazionerapres');" runat="server" style="left: 215px; top: 283px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>




            <div style="position:absolute; left: 5px; top: 325px; width:150px;" runat="server">C.C.I.A.A.</div>
            <div style="position:absolute;left: 80px; top: 325px"><asp:TextBox ID="TXfornicciaa" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 350px; width:150px;" runat="server">INAIL</div>
            <div style="position:absolute;left: 80px; top: 350px"><asp:TextBox ID="TXforniinail" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 375px; width:150px;" runat="server">INPAS</div>
            <div style="position:absolute;left: 80px; top: 375px"><asp:TextBox ID="TXforniinps" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 400px; width:150px;" runat="server">Albo</div>
            <div style="position:absolute;left: 80px; top: 400px"><asp:TextBox ID="TXfornialbo" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>


        </div>
        <div id="TBgenerale" class="TABdiv TABdivsel" style="top: 0px;" onclick="TABdiv_change($(this), $('#TBMgenerale'));">Generale</div>
        <div id="TBvario" class="TABdiv" style="top: 0px;" onclick="TABdiv_change($(this), $('#TBMvario'));">Vario</div>
        <div id="LBtitolo" style="position:absolute; left: 0px; top: 525px; font-weight: bold; font-size: 12px; width:320px" runat="server">Condominio</div>
        <div style="position:absolute; left: 360px; top: 525px"><asp:Button ID="BTsalva" onclick="SubmitBtn_Click" usesubmitbehavior="false" runat="server" Text="Salva" /></div>


        </div>
    <div id="DivOscure" style="background-color: #C0C0C0;-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';filter: alpha(opacity=50); opacity: 0.5; position:absolute; top:0px; left:0px; width: 100%; height:100%; display:none;"></div>
    <div id="dialog" title="Basic dialog" >
        <div id="divbasedialog" style="width: 100%; height: 100%;">
            <iframe id="Ifbasedialog" name="Ifbasedialog" runat="server" width="100%" height="100%" src="IFnull.html" marginwidth="1" marginheight="1" align="top" border="1" frameborder="0" scrolling="no"></iframe>
        </div>
    </div>
    <input id="HIidcondominio" runat="server" type="text" style="display: none" />
    <input id="HIcondominio" runat="server" type="text" style="display: none" />
        <input id="HIreturnCB" runat="server" type="text" style="display: none" />
        <input id="test" type="text" style="display: none" value="1" />
    </form>
</body>
</html>
    <script type="text/javascript" >
        tabsel = $('#TBgenerale');
        tabselM = $('#TBMgenerale');
        $('#TBMgenerale').css('display', 'block');
    </script>
