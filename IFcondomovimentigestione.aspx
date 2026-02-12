<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondomovimentigestione.aspx.cs" Inherits="IFcondomovimentigestione" %>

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

    var trsel = "";
    var col1Items = [];
    var col2Items = [];
    var col3Items = [];
    var col4Items = [];
    var col5Items = [];
    var col6Items = [];
    
    $(document).ready(function () {
        $("#<%= DPmovidatacompe.ClientID %>").datepicker();
        $("#<%= DPmovidatapaga.ClientID %>").datepicker();
        $("#<%= DPmovidatafatt.ClientID %>").datepicker();
        $("#<%= DPmovidatascad.ClientID %>").datepicker();
        $("#<%= DPmovidatapagarite.ClientID %>").datepicker();
        $("#<%= TXmoviimpo.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmoviimporite.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmoviritaccinteressi.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmoviritaccdiffe.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmoviritaccversa.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmovi770lordo.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmovi770nosogge.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmovi770nosogge2.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmovi770imponibile.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXmovi770ritsospe.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        
        $("#<%= TXmoviimporite.ClientID %>").on("change", function () { TXmoviritaccversa_calcola(); })
        $("#<%= TXmoviritaccinteressi.ClientID %>").on("change", function () { TXmoviritaccversa_calcola(); })
        $("#<%= TXmoviritaccdiffe.ClientID %>").on("change", function () { TXmoviritaccversa_calcola(); })
        $("#dialog").hide();
        $("#dialog2").hide();
        $("#tbman").contents().find("tr").each(function (i) {
            if (i != 0) {
                $(this).find("input").eq(2).maskMoney({ allowZero: true, allowEmpty: true });
                $(this).find("input").eq(3).keypress(function (e) { if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) { return false; } });
                $(this).find("input").eq(4).keypress(function (e) { if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) { return false; } });
            }
        });
        array_releve();
        $("#divalert1").tooltip();
        
    });
    function TABdiv_change(obj, objM) {
        $(tabsel).removeClass('TABdivsel');
        $(tabselM).css('display', 'none');
        tabsel = $(obj);
        tabselM = $(objM);
        $(tabsel).addClass('TABdivsel');
        $(tabselM).css('display', 'block');
    };
    function RBimpotipo_onclick()
    {
        if ($("#<%= RBimpotipo1.ClientID %>").is(":checked")) 
        {
            $("#<%= TXmoviimpo.ClientID %>").css("color", "red");
        } else {
            $("#<%= TXmoviimpo.ClientID %>").css("color", "black");
        }
    };
    function TXmoviritaccversa_calcola()
    {
        var aaa = $("#<%= TXmoviimporite.ClientID %>").val().replace(",", "") * 1 + $("#<%= TXmoviritaccinteressi.ClientID %>").val().replace(",", "") * 1 + $("#<%= TXmoviritaccdiffe.ClientID %>").val().replace(",", "") * 1;
        $("#<%= TXmoviritaccversa.ClientID %>").val(aaa);

    };
    function Divoscure(bol) {
        if (bol) {
            $("#DivOscure").css("display", "block");
        } else {
            $("#DivOscure").css("display", "none");
        }

    }
    function dialogbox_open(titolo, locat, win, hei, funesc1) {
        Divoscure(true);

        //alert(locat);

        $('#dialog').dialog({
            width: win,
            height: hei,
            title: titolo,
            close: function (event, ui) {
                if (parseInt("0" + $("#HIreturnClient").val()) != 0) { DGunitaSel = parseInt("0" + $("#HIreturnClient").val()); }

                $("#<%= HIreturnCB.ClientID %>").val($("#Ifbasedialog").contents().find("#HIreturnCB").val());
                if (funesc1 = "BTrelmovispeciali_click") {
                    var jcol1Items = [];
                    var jcol2Items = [];
                    var jcol3Items = [];
                    var jcol4Items = [];
                    var jcol5Items = [];
                    var jcol6Items = [];
                    $("#Ifbasedialog").contents().find("tr").each(function (i) {

                        $("#<%= Hitotrighe.ClientID %>").val($("#Ifbasedialog").contents().find("#Hitotrighe").val());
                        if (i != 0) {
                            var $p = $(this);
                            //alert(i + ': ' + $(this).find("input").val() + ': ' + $(this).find("input").eq(1).val() + ': ' + $(this).find("input").eq(2).val() + ': ' + $(this).find("input").eq(3).val());
                            jcol1Items.push($(this).find("input").val());
                            jcol2Items.push($(this).find("input").eq(1).val());
                            jcol3Items.push($(this).find("input").eq(2).val().replace(",", ""));
                            jcol4Items.push($(this).find("input").eq(3).val().replace(",", ""));
                            jcol5Items.push($(this).find("input").eq(3).val().replace(",", ""));
                            jcol6Items.push($(this).find("input").eq(4).val().replace(",", ""));
                        }
                        HIcol1Items.value = jcol1Items.join(",");
                        HIcol2Items.value = jcol2Items.join(",");
                        HIcol3Items.value = jcol3Items.join(",");
                        HIcol4Items.value = jcol4Items.join(",");
                        HIcol5Items.value = jcol5Items.join(",");
                        HIcol6Items.value = jcol5Items.join(",");
                        <%= ClientScript.GetPostBackEventReference(arraysalva, string.Empty) %>

                    });
                    Ifbasedialog.location.href = "IFnull.html";
                    Divoscure(false);
                };
                if (funesc1 = "BTforni_click")
                {
                    Ifbasedialog.location.href = "IFnull.html";
                    Divoscure(false);
                    $("#<%= HIreturnCB.ClientID %>").val($("#Ifbasedialog").contents().find("#HIreturnCB").val())
                    
                    <%= PostBackStr %>
                }


                
            },
            open: function (event, ui) {
                
                    Ifbasedialog.location.href = locat;
                
            }
        });

    };
    function BTrelmovispeciali_click(ope)
    {
        if (ope == "BTrelmovispeciali")
        {
            dialogbox_open('Gestione ripartizioni movimenti speciali', 'IFcondorelmovimanuali.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idmovimenti=' + $('#<%= HIidmovimenti.ClientID %>').val() + '&vrelmovi=' + $('#<%= CBrelmovi.ClientID %>').val() + '&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 550, 500, 'BTrelmovispeciali_click');
        }

    }
    function BTrelmovispecialidiv_click(ope) {
        $('#dialog2').dialog({
            width: 550,
            height: 500,
            title: 'Gestione ripartizioni movimenti speciali',
            close: function (event, ui) {
                Divoscure(false);
            },
            open: function (event, ui) {

            }
        });

    };
    function BTrelmovispecialisave_click()
    {
        var jcol1Items = [];
        var jcol2Items = [];
        var jcol3Items = [];
        var jcol4Items = [];
        var jcol5Items = [];
        var jcol6Items = [];
        $("#tbman").contents().find("tr").each(function (i) {
            if (i != 0) {
                jcol1Items.push($(this).find("input").val());
                jcol2Items.push($(this).find("input").eq(1).val());
                jcol3Items.push($(this).find("input").eq(2).val().replace(",", ""));
                jcol4Items.push($(this).find("input").eq(3).val().replace(",", "."));
                jcol5Items.push($(this).find("input").eq(3).val().replace(",", "."));
                jcol6Items.push($(this).find("input").eq(4).val().replace(",", "."));
            }
            HIcol1Items.value = jcol1Items.join(",");
            HIcol2Items.value = jcol2Items.join(",");
            HIcol3Items.value = jcol3Items.join(",");
            HIcol4Items.value = jcol4Items.join(",");
            HIcol5Items.value = jcol5Items.join(",");
            HIcol6Items.value = jcol5Items.join(",");
            <%= ClientScript.GetPostBackEventReference(arraysalva, string.Empty) %>
        });

                    
    };
    function array_releve() {

        if ($("#HIcol1Items").val().trim() != "") {

            $("#HIcol1Items").val($("#HIcol1Items").val());
            $("#HIcol2Items").val($("#HIcol2Items").val());
            $("#HIcol3Items").val($("#HIcol3Items").val());
            $("#HIcol4Items").val($("#HIcol4Items").val());
            $("#HIcol5Items").val($("#HIcol5Items").val());
            $("#HIcol6Items").val($("#HIcol6Items").val());
            col1Items = $("#HIcol1Items").val().split(",")
            col2Items = $("#HIcol2Items").val().split(",")
            col3Items = $("#HIcol3Items").val().split(",")
            col4Items = $("#HIcol4Items").val().split(",")
            col5Items = $("#HIcol5Items").val().split(",")
            col6Items = $("#HIcol6Items").val().split(",")
            iar = 0;
            $("#tbman").contents().find("tr").each(function (i) {
                //alert("-col4Items[" + iar + "]:" + col4Items[iar] + "- i:" + i);
                if (i != 0) {
                    $(this).find("input").val(col1Items[iar]);
                    $(this).find("input").eq(1).val(col2Items[iar]);
                    $(this).find("input").eq(2).val(col3Items[iar]);
                    $(this).find("input").eq(3).val(col4Items[iar]);
                    $(this).find("input").eq(3).val(col5Items[iar]);
                    $(this).find("input").eq(4).val(col6Items[iar]);
                    iar += 1;
                }
                
            });
        };
    }

    function BTforni_click(ope)
    {
        if (ope == "BTaddforni")
        {
            dialogbox_open('Gestione fornitori', 'IFcondoforniedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idforni=0&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 600, 600, 'BTforni_click');
        }

        if (ope == "BTeditforni")
        {
            dialogbox_open('Gestione fornitori', 'IFcondoforniedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idforni=' + $('#CBidforni').val() + '&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 600, 600, 'BTforni_click');
        }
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
        <div id="LBtitolo" style="position:absolute; left: 0px; top: 5px; font-weight: bold; font-size: 12px;" runat="server">Condominio</div>
        <div id="LBnomecondo" style="position:absolute; left: 0px; top: 30px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div style="position:absolute; left: 100px; top: 55px; width:150px;" runat="server">Competenza</div>
        <div style="position:absolute; left: 180px; top: 55px; width:150px;" runat="server"><asp:CheckBox ID="CHmovipagasi" runat="server" AutoPostBack="True" OnCheckedChanged="CHmovipagasi_CheckedChanged"/></div>
        <div style="position:absolute; left: 195px; top: 55px; width:150px;" runat="server">Pagato</div>
        <div style="position:absolute; left: 260px; top: 55px; width:150px;" runat="server"><asp:CheckBox ID="CHmovifattsi" runat="server" AutoPostBack="True" OnCheckedChanged="CHmovifattsi_CheckedChanged" /></div>
        <div style="position:absolute; left: 275px; top: 55px; width:150px;" runat="server">Fatturato</div>
        <div style="position:absolute; left: 340px; top: 55px; width:150px;" runat="server">Scadenze</div>


        <div style="position:absolute; left: 0px; top: 80px; width:150px;" runat="server">Data</div>
        <div style="position:absolute; left: 100px; top: 80px; width:150px;" runat="server"><asp:TextBox id="DPmovidatacompe" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 180px; top: 80px; width:150px;" runat="server"><asp:TextBox id="DPmovidatapaga" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 260px; top: 80px; width:150px;" runat="server"><asp:TextBox id="DPmovidatafatt" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 340px; top: 80px; width:150px;" runat="server"><asp:TextBox id="DPmovidatascad" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 105px; width:150px;" runat="server">Tipo ripartizione</div>
        <div style="position:absolute; left: 100px; top: 105px; width:150px;" runat="server"><asp:DropDownList ID="CBrelmovi" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="415px" CssClass="CBbase" AutoPostBack="True" OnSelectedIndexChanged="CBrelmovi_SelectedIndexChanged"></asp:DropDownList></div>
        <div id="divalert1" style="position:absolute; left: 520px; top: 105px; display: none;" runat="server" title="Relazione non tipica del fornitore"><img src="image/alert.png" /></div>
        <div id="LBunita" style="position:absolute; left: 0px; top: 130px; width:150px;" runat="server">Unità</div>
        <div style="position:absolute; left: 100px; top: 130px; width:150px;" runat="server"><asp:DropDownList ID="CBsogattribuzione" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="200px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 100px; top: 130px; width:150px;" runat="server"><asp:DropDownList ID="CBidunita" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="100px" CssClass="CBbase" AutoPostBack="True" OnSelectedIndexChanged="CBidunita_SelectedIndexChanged"></asp:DropDownList></div>
        <div id="LBsoggetto" style="position:absolute; left: 220px; top: 130px; width:150px;" runat="server">Soggetto</div>
        <div id="LBsoggetto2" style="position:absolute; left: 220px; top: 130px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Soggetto</div>
        <div style="position:absolute; left: 280px; top: 130px; width:150px;" runat="server"><asp:DropDownList ID="CBsoggetto" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="235px" CssClass="CBbase" AutoPostBack="True" OnSelectedIndexChanged="CBsoggetto_SelectedIndexChanged"></asp:DropDownList></div>
        <div id="BTrelmovispeciali" OnClick="Divoscure(true);  BTrelmovispecialidiv_click('BTrelmovispeciali');" runat="server" style="left: 310px; top: 130px; width: 140px; height: 20px;" class="BTimage">Configura Ripartizione</div>
        <div id="LBBTrelmovispeciali" style="position:absolute; left: 455px; top: 130px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Errore</div>
        <div id="LBidforni" style="position:absolute; left: 0px; top: 155px; width:150px;" runat="server">Fornitore</div>
        <div id="LBidforni2" style="position:absolute; left: 0px; top: 155px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Fornitore</div>
        <div style="position:absolute;left: 100px; top: 155px"><asp:DropDownList ID="CBidforni" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="355px" CssClass="CBbase" AutoPostBack="True" OnSelectedIndexChanged="CBidforni_SelectedIndexChanged"></asp:DropDownList></div>
        <div id="BTaddforni" onclick="Divoscure(true); BTforni_click('BTaddforni');" runat="server" style="left: 460px; top: 153px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div></div>
        <div id="BTeditforni" onclick="Divoscure(true); BTforni_click('BTeditforni');" runat="server" style="left: 490px; top: 153px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
        <div id="LBidattivita" style="position:absolute; left: 0px; top: 180px; width:150px;" runat="server">Attività</div>
        <div id="LBidattivita2" style="position:absolute; left: 0px; top: 180px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Attività</div>
        <div style="position:absolute;left: 100px; top: 180px"><asp:DropDownList ID="CBidattivita" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="415px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="LBattivitapersonale" style="position:absolute; left: 100px; top: 180px; width:200px; font-weight: bolder;" runat="server">Spese Personali Conduttore</div>
        <div style="position:absolute; left: 0px; top: 205px; width:150px;" runat="server">Importo</div>
        <div style="position:absolute; left: 100px; top: 205px; width:150px;" runat="server"><asp:TextBox ID="TXmoviimpo" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox" Font-Bold="True"></asp:TextBox></div>
        <div id="LBcbrisorsa" style="position:absolute; left: 210px; top: 205px; width:150px;" runat="server">Risorsa</div>
        <div id="LBcbrisorsa2" style="position:absolute; left: 210px; top: 205px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Risorsa</div>
        <div style="position:absolute;left: 270px; top: 205px"><asp:DropDownList ID="CBrisorsa" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="245px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 100px; top: 230px; width:150px;" runat="server">
            <asp:RadioButton ID="RBimpotipo1" GroupName="RBimpotipoGroup" runat="server" onclick="RBimpotipo_onclick()"/>Spesa</div>
        <div style="position:absolute; left: 180px; top: 230px; width:150px;" runat="server">
            <asp:RadioButton ID="RBimpotipo2" GroupName="RBimpotipoGroup" runat="server" onclick="RBimpotipo_onclick()" />Incasso</div>
        <div style="position:absolute; left: 0px; top: 255px; width:150px;" runat="server">Descrizione</div>
        <div style="position:absolute;left: 100px; top: 255px"><asp:TextBox ID="TXmovidescri" runat="server" Text=""  MaxLength="100" Width="415px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 280px; width:150px;" runat="server">Rif.Pagamento</div>
        <div style="position:absolute;left: 100px; top: 280px"><asp:TextBox ID="TXmovirifpaga" runat="server" Text=""  MaxLength="100" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 205px; top: 280px; width:150px;" runat="server">Rif.Fattura</div>
        <div style="position:absolute;left: 280px; top: 280px"><asp:TextBox ID="TXmoviriffatt" runat="server" Text=""  MaxLength="100" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 400px; top: 280px; width:150px;" runat="server">Cod.Protoc.</div>
        <div style="position:absolute;left: 475px; top: 280px"><asp:TextBox ID="TXmoviprotocol" runat="server" Text=""  MaxLength="10" Width="40px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 305px"><asp:Button ID="BTritacc" runat="server" Text="Aggiungi ritenuta Acconto" style="width: 200px"  onclick="BTritacc_Click" /></div>
        <div style="position:absolute; left: 350px; top: 305px"><asp:Button ID="Btsalva" runat="server" Text="Salva" style="width: 200px"  onclick="Btsalva_Click" /></div>
        <div id="TCritacc" style="position:absolute; top: 335px; width:150px;" runat="server">
            
            <div id="TBMritcalcola" class="TABdivbase" style="width: 515px; height: 165px;" >
                <div style="position:absolute; left: 100px; top: 0px; width:150px;" runat="server"><asp:CheckBox ID="CHmovipagasirite" runat="server"  AutoPostBack="True" OnCheckedChanged="CHmovipagasirite_CheckedChanged"/></div>
                <div style="position:absolute; left: 115px; top: 0px; width:150px;" runat="server">Pagato</div>
                <div style="position:absolute; left: 5px; top: 25px; width:150px;" runat="server">Data versamento</div>
                <div style="position:absolute; left: 105px; top: 25px; width:150px;" runat="server"><asp:TextBox id="DPmovidatapagarite" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
                <div style="position:absolute; left: 200px; top: 25px; width:150px;" runat="server">Cod.Protoc.</div>
                <div style="position:absolute;left: 275px; top: 25px"><asp:TextBox ID="TXmoviprotocolrite" runat="server" Text=""  MaxLength="10" Width="40px" CssClass="textbox"></asp:TextBox></div>
                <div style="position:absolute; left: 5px; top: 50px; width:150px;" runat="server">Ritenuta operata</div>
                <div style="position:absolute; left: 105px; top: 50px; width:150px;" runat="server"><asp:TextBox ID="TXmoviimporite" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox" Font-Underline="False" Font-Bold="True" ></asp:TextBox></div>
                <div id="LBcbrisorsarite" style="position:absolute; left: 215px; top: 50px; width:150px;" runat="server">Risorsa</div>
                <div id="LBcbrisorsarite2" style="position:absolute; left: 215px; top: 50px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Risorsa</div>
                <div style="position:absolute;left: 270px; top: 50px"><asp:DropDownList ID="CBrisorsarite" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="240px" CssClass="CBbase"></asp:DropDownList></div>
                <div style="position:absolute; left: 5px; top: 75px; width:150px;" runat="server">Interessi</div>
                <div style="position:absolute; left: 105px; top: 75px; width:150px;" runat="server"><asp:TextBox ID="TXmoviritaccinteressi" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox" Font-Underline="False" Font-Bold="False"></asp:TextBox></div>
                <div style="position:absolute; left: 215px; top: 75px; width:150px;" runat="server">Rif.Pagamento</div>
                <div style="position:absolute;left: 300px; top: 75px"><asp:TextBox ID="TXmovirifpagarite" runat="server" Text=""  MaxLength="100" Width="210px" CssClass="textbox"></asp:TextBox></div>
                <div style="position:absolute; left: 5px; top: 100px; width:150px;" runat="server">Differenza di vers.</div>
                <div style="position:absolute; left: 105px; top: 100px; width:150px;" runat="server"><asp:TextBox ID="TXmoviritaccdiffe" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox" Font-Underline="False" Font-Bold="False"></asp:TextBox></div>
                <div style="position:absolute; left: 5px; top: 125px; width:150px;" runat="server">Ritenuta versata</div>
                <div style="position:absolute; left: 105px; top: 125px; width:150px;" runat="server"><asp:TextBox ID="TXmoviritaccversa" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox" Font-Underline="False" Font-Bold="True" ForeColor="Red" ReadOnly="False" Enabled="True"></asp:TextBox></div>
                <div style="position:absolute; left: 105px; top: 125px; width:100px; height: 22px;"></div>
            </div>
            <div id="TBM770" class="TABdivbase" style="width: 515px; height: 165px;" >
                <div style="position:absolute; left: 5px; top: 0px;" runat="server"><img src="image/ico770.jpg" /></div>
                <div style="position:absolute; left: 180px; top: 10px; width:250px;" runat="server">Ammontare Lordo corrisposto</div>
                <div style="position:absolute; left: 400px; top: 10px; width:150px;" runat="server"><asp:TextBox ID="TXmovi770lordo" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>
                <div style="position:absolute; left: 180px; top: 35px; width:250px;" runat="server">Somme non soggette</div>
                <div style="position:absolute; left: 400px; top: 35px; width:150px;" runat="server"><asp:TextBox ID="TXmovi770nosogge" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>
                <div style="position:absolute; left: 180px; top: 60px; width:250px;" runat="server">Altre somme non soggette a ritenuta</div>
                <div style="position:absolute; left: 400px; top: 60px; width:150px;" runat="server"><asp:TextBox ID="TXmovi770nosogge2" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>
                <div style="position:absolute; left: 180px; top: 85px; width:250px;" runat="server">Imponibile</div>
                <div style="position:absolute; left: 400px; top: 85px; width:150px;" runat="server"><asp:TextBox ID="TXmovi770imponibile" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>
                <div style="position:absolute; left: 180px; top: 110px; width:250px;" runat="server">Ritenute Sospese</div>
                <div style="position:absolute; left: 400px; top: 110px; width:150px;" runat="server"><asp:TextBox ID="TXmovi770ritsospe" runat="server" Text=""  MaxLength="20" Width="100px" CssClass="textbox"></asp:TextBox></div>

            </div>
            <div id="TBritcalcola" class="TABdiv TABdivsel" style="top: 0px;" onclick="TABdiv_change($(this), $('#TBMritcalcola'));">Rit.acconto</div>
            <div id="TB770" class="TABdiv" style="top: 0px;" onclick="TABdiv_change($(this), $('#TBM770'));">Dati 770</div>
        </div>
    
    
    </div>
    <div id="DivOscure" style="background-color: #C0C0C0;-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';filter: alpha(opacity=50); opacity: 0.5; position:absolute; top:0px; left:0px; width: 100%; height:100%; display:none;"></div>
    <div id="dialog" title="Basic dialog" >
        <div id="divbasedialog" style="width: 100%; height: 100%;">
            <iframe id="Ifbasedialog" name="Ifbasedialog" runat="server" width="100%" height="100%" src="IFnull.html" marginwidth="1" marginheight="1" align="top" border="1" frameborder="0" scrolling="no"></iframe>
        </div>
    </div>
    <div id="dialog2" title="Basic dialog" >
        <div id="divbasedialog2" style="width: 100%; height: 100%;">
            <div style="position:absolute; left: 10px; top: 40px; width:460px;">
                <asp:Repeater runat="server" ID="DGrelmovispeciali">
                <HeaderTemplate>
                <table id="tbman" cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                    <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                        <td style="text-align: center; width: 330px">Soggetto</td>
                        <td style="text-align: center; width: 70px; <%=divwin%>">Quota</td>
                        <td style="text-align: center; width: 60px">MC</td>
                    </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr class="gridaav" style="cursor: pointer;" >
                        <td style="width: 330px" ><%# DataBinder.Eval(Container.DataItem, "condostrucodpala") + "/" + DataBinder.Eval(Container.DataItem, "condostrucodscala") + DataBinder.Eval(Container.DataItem, "unitasubalte") +DataBinder.Eval(Container.DataItem, "soggettidenome")%><input type="text" class="textbox" style="display: none;" value="<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>" /><input type="text" class="textbox" style="display: none;" value="<%# DataBinder.Eval(Container.DataItem, "soggettidenome")%>" /></td>
                        <td style="width: 70px; <%=divwin%> text-align: right;"><div id="risedit<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>" ><input type="text" class="textbox decimale" style="width: 62px" value="<%# DataBinder.Eval(Container.DataItem, "relmoviriscalda")%>" /></div></td>
                        <td style="width: 60px; text-align: right;"><div id="mcedit<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>" ><input type="text" class="textbox intero" style="width: 52px" value="<%# DataBinder.Eval(Container.DataItem, "relmoviriscamc")%>"/><input type="text" style="display: none;" value="<%# DataBinder.Eval(Container.DataItem, "idunita")%>" /></div></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                </table>
                </FooterTemplate>
                </asp:Repeater>
            </div>
            <div style="position:absolute; left: 10px; top: 10px; width:460px;">
                <input id="Button1" type="button" value="Salva Modifiche" onclick="BTrelmovispecialisave_click();" />

            </div>
        </div>
    </div>
    <div id="dialog-confirm" title="Empty the recycle bin?" style="display:none;">
    <p><span class="ui-icon ui-icon-alert" style="float:left; margin:0 7px 20px 0;"></span>These items will be permanently deleted and cannot be recovered. Are you sure?</p>
    </div>
    <input id="HIidcondominio" runat="server" type="text" style="display: none" />
    <input id="HIcondominio" runat="server" type="text" style="display: none" />
    <input id="HIidmovimaster" runat="server" type="text" style="display: none" />
    <input id="HIidmovirite" runat="server" type="text" style="display: none" />
    <input id="HIritesi" runat="server" type="text" style="display: none" value="0" />
    <input id="HIidmovimenti" runat="server" type="text" style="display: none" />
    <input id="HIchangerelmovi" runat="server" type="text" style="display: none" />
    <input id="HIchangerelforni" runat="server" type="text" style="display: none" />
    
    <input id="Hitotrighe" runat="server" type="text" style="display: none" />
    <input id="HIcol1Items" runat="server" type="text" style="display: none" />
    <input id="HIcol2Items" runat="server" type="text" style="display: none" />
    <input id="HIcol3Items" runat="server" type="text" style="display: none" />
    <input id="HIcol4Items" runat="server" type="text" style="display: none" />
    <input id="HIcol5Items" runat="server" type="text" style="display: none" />
    <input id="HIcol6Items" runat="server" type="text" style="display: none" />

    <asp:Button ID="arraysalva" onclick="Array_salva" style="display:none" runat="server" Text="" />
    <input id="HIreturnCB" runat="server" type="text" style="display: none" value='' />
    </form>
</body>
</html>
    <script type="text/javascript" >
        tabsel = $('#TBritcalcola');
        tabselM = $('#TBMritcalcola');
        $('#TBMritcalcola').css('display', 'block');
    </script>