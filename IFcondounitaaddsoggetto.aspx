<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondounitaaddsoggetto.aspx.cs" Inherits="IFcondounitaaddsoggetto" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >
    $(document).ready(function () {
        $("#<%= DPdatasubentro.ClientID %>").datepicker();
        $("#dialog").hide();

    });
    function Divoscure(bol) {
        if (bol) {
            $("#DivOscure").css("display", "block");
        } else {
            $("#DivOscure").css("display", "none");
        }

    };
    function dialog_confirm(btnID)
    {
        if (btnID == 'BTsalva_ok') { titolo = "Subentro soggetto"; $("#dialog-confirm").html("Vuoi Realmente effettuare un subentro?"); };
        $("#dialog-confirm").dialog({
            resizable: false,
            height: 140,
            modal: true,
            title: titolo,
            buttons: {
                Ok: function () {
                    $(this).dialog("close");
                    if (btnID == 'BTsalva_ok') { <%= ClientScript.GetPostBackEventReference(BTsalva, string.Empty) %> }
                },
                Cancel: function () {
                    $(this).dialog("close");
                }
            }
        });
    }
    function dialogbox_open(titolo, locat, win, hei, funesc1) {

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
        if (ope == "BTaddsoggetto")
        {
            dialogbox_open('Gestione soggetti', 'IFcondosoggettiedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idsoggetti=0&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 580, 600, '');
        }

        if (ope == "BTeditsoggetto")
        {
            dialogbox_open('Gestione soggetti', 'IFcondosoggettiedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idsoggetti=' + $('#CBidsoggetti').val() + '&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 580, 600, '');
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
        <div id="LBnomecondo" style="position:absolute; left: 0px; top: 5px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div id="LBnomeunita" style="position:absolute; left: 0px; top: 30px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div id="LBidsoggetti" style="position:absolute; left: 0px; top: 55px; width:150px;" runat="server">Soggetto</div>
        <div id="LBidsoggetti2" style="position:absolute; left: 0px; top: 55px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Soggetto</div>
        <div style="position:absolute;left: 100px; top: 55px"><asp:DropDownList ID="CBidsoggetti" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="320px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="BTaddsoggetto" onclick="Divoscure(true); BTsoggetti_click('BTaddsoggetto');" runat="server" style="left: 430px; top: 52px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div></div>
        <div id="BTeditsoggetto" onclick="Divoscure(true); BTsoggetti_click('BTeditsoggetto');" runat="server" style="left: 460px; top: 52px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
        <div id="LBtiposubentro" style="position:absolute; left: 0px; top: 80px; width:150px;" runat="server">Tipo subentro</div>
        <div id="LBtiposubentro2" style="position:absolute; left: 0px; top: 80px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Tipo subentro</div>
        <div style="position:absolute;left: 100px; top: 80px"><asp:DropDownList ID="BGtiposubentro" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="200px" CssClass="CBbase" AutoPostBack="True" onselectedindexchanged="BGtiposubentro_SelectedIndexChanged"></asp:DropDownList></div>
        <div id="LBattuale" style="position:absolute; left: 0px; top: 105px; width:150px; font-weight: bold;" runat="server">Attuale</div>
        <div style="position:absolute; left: 100px; top: 105px; width:150px; font-weight: bold;" runat="server"><asp:TextBox ID="TXattuale" runat="server" Text=""  Width="320px" CssClass="textbox" Enabled="False"></asp:TextBox></div>
        <div id="LBdatasubentro" style="position:absolute; left: 0px; top: 130px; width:150px;" runat="server">Data Subetro</div>
        <div id="LBdatasubentro2" style="position:absolute; left: 0px; top: 130px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Data Subetro</div>
        <div style="position:absolute;left: 100px; top: 130px"><asp:TextBox id="DPdatasubentro" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div id="LBdatasubentro3" style="position:absolute; left: 0px; top: 130px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">* Data precedente al subentro soggetto attuale</div>
        <div style="position:absolute; left: 360px; top: 160px"><input id="BTsalva_ok" type="button" runat="server" value="Conferma subentro" class="BTbase" onclick="dialog_confirm('BTsalva_ok');" /><asp:Button ID="BTsalva" onclick="SubmitBtn_Click" style="display:none" runat="server" Text="Conferma subentro" /></div>

    </div>
    <div id="DivOscure" style="background-color: #C0C0C0;-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';filter: alpha(opacity=50); opacity: 0.5; position:absolute; top:0px; left:0px; width: 100%; height:100%; display:none;"></div>
    <div id="dialog" title="Basic dialog" >
        <div id="divbasedialog" style="width: 100%; height: 100%;">
            <iframe id="Ifbasedialog" name="Ifbasedialog" runat="server" width="100%" height="100%" src="IFnull.html" marginwidth="1" marginheight="1" align="top" border="1" frameborder="0" scrolling="no"></iframe>
        </div>
    </div>
    <div id="dialog-confirm" title="Empty the recycle bin?" style="display:none;">
    <p><span class="ui-icon ui-icon-alert" style="float:left; margin:0 7px 20px 0;"></span>These items will be permanently deleted and cannot be recovered. Are you sure?</p>
    </div>
        <asp:HiddenField ID="Hividunitarel" runat="server" Value="0" />
    <input id="HIidcondominio" runat="server" type="text" style="display: none" />
    <input id="HIcondominio" runat="server" type="text" style="display: none" />
    <input id="HIreturnCB" runat="server" type="text" style="display: none" />
    </form>
</body>
</html>
