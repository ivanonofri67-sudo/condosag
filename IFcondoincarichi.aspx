<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondoincarichi.aspx.cs" Inherits="IFcondoincarichi" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script type="text/javascript" >
    $(document).ready(function () {
        $("#dialog").hide();

    });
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
                //alert($("#Ifbasedialog").contents().find("#HIreturnCB").val());
                $("#<%= HIreturnCB.ClientID %>").val($("#Ifbasedialog").contents().find("#HIreturnCB").val())
           
                
                Ifbasedialog.location.href = "IFnull.html";
                Divoscure(false);
                //CBforni_refresh($("#CBforni").val());
                //location.reload();
                <%= PostBackStr %>

                
            },
            open: function (event, ui) { Ifbasedialog.location.href = locat }
        });

    };
    function BTsoggetti_click(ope)
    {
        if (ope == "BTaddidsoggetti")
        {
            dialogbox_open('Gestione soggetti', 'IFcondosoggettiedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idsoggetti=0&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 580, 600, '');
        }

        if (ope == "BTeditidsoggetti")
        {
            dialogbox_open('Gestione soggetti', 'IFcondosoggettiedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idsoggetti=' + $('#CBidsoggetti').val() + '&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 580, 600, '');
        }
    }


</script>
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
        <div style="position:absolute; left: 0px; top: 55px; width:150px;" runat="server">Soggetto</div>
        <div style="position:absolute;left: 120px; top: 55px"><asp:DropDownList ID="CBidsoggetti" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="320px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="BTaddidsoggetti" onclick="Divoscure(true); BTsoggetti_click('BTaddidsoggetti');" runat="server" style="left: 455px; top: 52px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div></div>
        <div id="BTeditidsoggetti" onclick="Divoscure(true); BTsoggetti_click('BTeditidsoggetti');" runat="server" style="left: 485px; top: 52px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
        <div style="position:absolute; left: 0px; top: 80px; width:150px;" runat="server">Tipo incarico</div>
        <div style="position:absolute;left: 120px; top: 80px"><asp:DropDownList ID="CBidtipoinca" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="220px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="BTidtipoinca" onclick="Divoscure(true); BTassicura_click('BTassicuraadd');" runat="server" style="left: 345px; top: 78px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
        <div style="position:absolute; left: 0px; top: 110px">Note</div>
        <div style="position:absolute;left: 70px; top: 110px"><asp:TextBox ID="TXincanote" runat="server" Width="380px" TextMode="MultiLine" Height="130px" Wrap="False"></asp:TextBox></div>
        <div style="position:absolute; left: 360px; top: 250px"><asp:Button ID="BTsalva" onclick="SubmitBtn_Click" usesubmitbehavior="false" runat="server" Text="Salva" /></div>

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
    </form>
</body>
</html>
