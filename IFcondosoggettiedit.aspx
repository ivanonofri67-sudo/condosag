<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondosoggettiedit.aspx.cs" Inherits="IFcondosoggettiedit" %>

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
    $(document).ready(function () {
        $("#<%= DPsoggettiinizio.ClientID %>").datepicker();
    });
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
    function BTidnazioni_click(ope)
    {
        //dialogbox_open('Gestione Nazioni', 'IFcondoattivita.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() , 400, 450, '');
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
        <div id="TBMgenerale" class="TABdivbase" style="width: 525px; height: 270px;" >
            <div id="LBsoggettidenome" style="position:absolute; left: 5px; top: 5px; width:150px;" runat="server">Denominaz.</div>
            <div id="LBsoggettidenome2" style="position:absolute; left: 5px; top: 5px; width:150px; display:none; color: #FF0000; font-weight: bold;" runat="server">Denominaz.</div>
            <div style="position:absolute;left: 90px; top: 5px"><asp:TextBox ID="TXsoggettidenome" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 30px; width:150px;" runat="server">Indirizzo</div>
            <div style="position:absolute;left: 90px; top: 30px"><asp:TextBox ID="TXsoggettiindi" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 55px; width:150px;" runat="server">C.A.P.</div>
            <div style="position:absolute;left: 90px; top: 55px"><asp:TextBox ID="TXsoggetticap" runat="server" Text=""  MaxLength="5" Width="60px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 160px; top: 55px; width:150px;" runat="server">Città</div>
            <div style="position:absolute;left: 200px; top: 55px"><asp:TextBox ID="TXsoggetticitta" runat="server" Text=""  MaxLength="100" Width="220px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 440px; top: 55px; width:150px;" runat="server">Prov.</div>
            <div style="position:absolute;left: 480px; top: 55px"><asp:TextBox ID="TXsoggettiprov" runat="server" Text=""  MaxLength="2" Width="40px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 300px; top: 80px; width:150px;" runat="server">Nazione</div>
            <div style="position:absolute;left: 350px; top: 80px"><asp:DropDownList ID="CBidnazioni" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="140px" CssClass="CBbase"></asp:DropDownList></div>
            <div id="BTidnazioni" onclick="Divoscure(true); BTidnazioni_click('BTidnazioni');" runat="server" style="left: 495px; top: 78px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
            <div style="position:absolute; left: 5px; top: 105px; width:150px;" runat="server">Cod.Fiscale</div>
            <div style="position:absolute;left: 90px; top: 105px"><asp:TextBox ID="TXsoggetticf" runat="server" Text=""  MaxLength="16" Width="150px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 290px; top: 105px; width:150px;" runat="server">Partita.IVA</div>
            <div style="position:absolute;left: 370px; top: 105px"><asp:TextBox ID="TXsoggettipiva" runat="server" Text=""  MaxLength="13" Width="150px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 130px; width:150px;" runat="server">E-mail</div>
            <div style="position:absolute;left: 90px; top: 130px"><asp:TextBox ID="TXsoggettiemail" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 155px; width:150px;" runat="server">PEC</div>
            <div style="position:absolute;left: 90px; top: 155px"><asp:TextBox ID="TXsoggettipec" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 180px; width:150px;" runat="server">Telef.1</div>
            <div style="position:absolute;left: 90px; top: 180px"><asp:TextBox ID="TXsoggettitel1" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 300px; top: 180px; width:150px;" runat="server">Telef.2</div>
            <div style="position:absolute;left: 350px; top: 180px"><asp:TextBox ID="TXsoggettitel2" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 205px; width:150px;" runat="server">Telef.3</div>
            <div style="position:absolute;left: 90px; top: 205px"><asp:TextBox ID="TXsoggettitel3" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 300px; top: 205px; width:150px;" runat="server">Fax</div>
            <div style="position:absolute;left: 350px; top: 205px"><asp:TextBox ID="TXsoggettifax" runat="server" Text=""  MaxLength="14" Width="170px" CssClass="textbox"></asp:TextBox></div>

        </div>
        <div id="TBMvario" class="TABdivbase" style="width: 525px; height: 270px;">
            <div style="border: 1px solid #C0C0C0; position:absolute; border-radius: 4px; left: 5px; top: 10px; width:510px; height: 125px;" runat="server"></div>
            <div style="position:absolute; left: 20px; top: 5px; width:250px; background-color: #FFFFFF; padding-left: 5px;" runat="server">Recapito alternativo se diverso</div>
            <div style="position:absolute; left: 10px; top: 25px; width:150px;" runat="server">Denominaz.</div>
            <div style="position:absolute;left: 80px; top: 25px"><asp:TextBox ID="TXsoggettidenomealt" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 50px; width:150px;" runat="server">Indirizzo</div>
            <div style="position:absolute;left: 80px; top: 50px"><asp:TextBox ID="TXsoggettiindialt" runat="server" Text=""  MaxLength="100" Width="430px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 75px; width:150px;" runat="server">C.A.P.</div>
            <div style="position:absolute;left: 80px; top: 75px"><asp:TextBox ID="TXsoggetticapalt" runat="server" Text=""  MaxLength="5" Width="60px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 160px; top: 75px; width:150px;" runat="server">Città</div>
            <div style="position:absolute;left: 200px; top: 75px"><asp:TextBox ID="TXsoggetticittaalt" runat="server" Text=""  MaxLength="100" Width="220px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 435px; top: 75px; width:150px;" runat="server">Prov.</div>
            <div style="position:absolute;left: 470px; top: 75px"><asp:TextBox ID="TXsoggettiprovalt" runat="server" Text=""  MaxLength="2" Width="40px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 10px; top: 100px; width:150px;" runat="server">Nazione</div>
            <div style="position:absolute;left: 80px; top: 100px"><asp:DropDownList ID="CBidnazionialt" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="130px" CssClass="CBbase"></asp:DropDownList></div>
            <div id="BTidnazionialt" onclick="Divoscure(true); BTidnazioni_click('BTidnazionialt');" runat="server" style="left: 215px; top: 98px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
            
            <div style="position:absolute; left: 5px; top: 140px; width:150px;" runat="server">Preferenza corrispondenza</div>
            <div style="position:absolute;left: 160px; top: 140px"><asp:DropDownList ID="CBsoggettipostaracco" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="350px" CssClass="CBbase"></asp:DropDownList></div>
            <div style="position:absolute; left: 5px; top: 165px; width:150px;" runat="server">Priorità corrispondenza</div>
            <div style="position:absolute;left: 160px; top: 165px"><asp:DropDownList ID="CBsoggettipostapriorita" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="350px" CssClass="CBbase"></asp:DropDownList></div>
            <div style="position:absolute; left: 5px; top: 190px; width:150px;" runat="server">Modalità pagamento rate</div>
            <div style="position:absolute;left: 160px; top: 190px"><asp:DropDownList ID="CBsoggettitiporate" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="350px" CssClass="CBbase"></asp:DropDownList></div>
            <div style="position:absolute; left: 5px; top: 215px; width:150px;" runat="server">Data creazione soggetto</div>
            <div style="position:absolute;left: 160px; top: 215px"><asp:TextBox id="DPsoggettiinizio" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; left: 5px; top: 240px; width:150px;" runat="server">Tipo diritto soggetto</div>
            <div style="position:absolute;left: 160px; top: 240px"><asp:DropDownList ID="CBsoggettidiritto" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="350px" CssClass="CBbase"></asp:DropDownList></div>


        </div>
        <div style="position:absolute; left: 0px; top: 300px">Note</div>
        <div style="position:absolute;left: 70px; top: 300px"><asp:TextBox ID="TXsoggettinote" runat="server" Width="455px" TextMode="MultiLine" Height="130px" Wrap="False"></asp:TextBox></div>

        <div id="TBgenerale" class="TABdiv TABdivsel" style="top: 0px;" onclick="TABdiv_change($(this), $('#TBMgenerale'));">Generale</div>
        <div id="TBvario" class="TABdiv" style="top: 0px;" onclick="TABdiv_change($(this), $('#TBMvario'));">Vario</div>
        <div id="LBtitolo" style="position:absolute; left: 0px; top: 440px; font-weight: bold; font-size: 12px; width:320px" runat="server">Condominio</div>
        <div style="position:absolute; left: 360px; top: 440px"><asp:Button ID="BTsalva" onclick="SubmitBtn_Click" usesubmitbehavior="false" runat="server" Text="Salva" /></div>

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