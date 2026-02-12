<%@ Page Language="C#" AutoEventWireup="true" CodeFile="opzioni.aspx.cs" Inherits="opzioni" %>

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
    var DGutentiSel = 0;
    $(document).ready(function () {
        $('#20or' + DGutentiSel).addClass('gridaavsel');

    });
    function dialog_confirm(btnID)
    {
        if (btnID == 'BTnewskinTB_ok') { titolo = "Creazione nuova Skin Tabelle?"; $("#dialog-confirm").html("Confermi creazione nuova Skin Tabelle?"); };
        $("#dialog-confirm").dialog({
            resizable: false,
            height: 140,
            modal: true,
            title: titolo,
            buttons: {
                Ok: function () {
                    $(this).dialog("close");
                    if (btnID == 'BTnewskinTB_ok') { <%= ClientScript.GetPostBackEventReference(BTnewskinTB_ok, string.Empty) %> }
                    
                },
                Cancel: function () {
                    $(this).dialog("close");
                    
                }
            }
        });
    }
    function TABdiv_change(obj, objM) {
        $(tabsel).removeClass('TABdivsel');
        $(tabselM).css('display', 'none');
        tabsel = $(obj);
        tabselM = $(objM);
        $(tabsel).addClass('TABdivsel');
        $(tabselM).css('display', 'block');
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
    <form id="form2" runat="server" submitdisabledcontrols="True">
        <div style="position:absolute; width: 100%; height:100%; top:0px; border-width: 1px; border-color: #ffffff; border-style: solid; text-align: left;">
            <div id="TBMDGarchivi" class="TABdivbase" style="width: 100%; height: 420px;">
                <div style="position:absolute; left: 200px; top: 0px">Gestione Skin Tabelle</div>
                <div style="border: 1px solid #808080; position:absolute; left: 5px; top: 40px; width:440px; height:375px">
                <asp:Repeater runat="server" ID="DGarchivi" OnItemDataBound="DGarchivi_Bound">
                <HeaderTemplate>
                <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                    <td align="center" width="50" >SkinTB</td>
                    <td align="center" width="250">Utenti</td>
                    <td align="center" width="100">Role</td>
                </tr>
                </HeaderTemplate>
                <ItemTemplate>
                <tr id="20or" class="gridaav" style="cursor: pointer; ">
                    <td ><asp:Label id="LbDGarchivi1" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGarchivi2" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGarchivi3" Text='' Runat="server"/></td>
                </tr>
                </ItemTemplate>
                <FooterTemplate>
                </table>
                </FooterTemplate>
                </asp:Repeater>
                </div>
                <div style="position:absolute; left: 0px; top: 0px">
                    <input id="BTnewskinTB" type="button" runat="server" value="Crea nuova SkinTB" class="BTbase" onclick="dialog_confirm('BTnewskinTB_ok');" /><asp:Button ID="BTnewskinTB_ok" runat="server" Text="OK" style="display:none" onclick="BTnewskinTB_Click" />
                    <asp:Label ID="LBalert" runat="server" Text="" Visible="False" Font-Size="10pt" ForeColor="Red"></asp:Label>
                </div>

            </div>


            <div id="TBMDGutenti" class="TABdivbase" style="width: 100%; height: 420px;">
                <div style="position:absolute; left: 200px; top: 0px">Gestione Utenti</div>
                <div style="border: 1px solid #808080; position:absolute; left: 5px; top:40px; width:440px; height:375px">
                <asp:Repeater runat="server" ID="DGutenti" OnItemDataBound="DGutenti_Bound">
                <HeaderTemplate>
                <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                    <td align="center" width="150" >IDUtente</td>
                    <td align="center" width="150">Password</td>
                    <td align="center" width="50">SkinTB</td>
                    <td align="center" width="50">Role</td>
                </tr>
                </HeaderTemplate>
                <ItemTemplate>

                <tr id="20or<%# DataBinder.Eval(Container.DataItem, "idutenti")%>" class="gridaav" style="cursor: pointer; " onclick="$('#20or' + DGutentiSel).removeClass('gridaavsel'); DGutentiSel=<%# DataBinder.Eval(Container.DataItem, "idutenti")%>; $('#20or' + DGutentiSel).addClass('gridaavsel'); IFopzioni.location.href='IFopzioni1.aspx?idutenti=<%# DataBinder.Eval(Container.DataItem, "idutenti")%>';">

                    <td ><asp:Label id="LbDGutenti1" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGutenti2" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGutenti3" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGutenti4" Text='' Runat="server"/></td>
                </tr>
                </ItemTemplate>
                <FooterTemplate>
                </table>
                </FooterTemplate>
                </asp:Repeater>
                </div>
                <div style="position:absolute; left: 0px; top: 0px">
                    <input type="button" runat="server" value="Crea nuova Utente" class="BTbase" onclick="IFopzioni.location.href='IFopzioni1.aspx?idutenti=0';" />
                </div>
                <div id="divutentedettaglio" style="border: 1px solid #808080; position:absolute; left: 450px; top:0px; width:345px; height:415px">
                    <iframe id="IFopzioni" name="IFopzioni"  runat="server" width="100%" height="100%" src="" marginwidth="1" marginheight="1" align="top" border="1" frameborder="0" scrolling="no" ></iframe>

                </div>
            </div>
            <div id="TBDGarchivi" class="TABdiv TABdivsel" onclick="TABdiv_change($(this), $('#TBMDGarchivi'));">Skin TB</div>
            <div id="TBDGutenti" class="TABdiv" onclick="TABdiv_change($(this), $('#TBMDGutenti'));">Utenti</div>
        </div>



    </form>
    <div id="DivOscure2" style="background-color: #C0C0C0;-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';filter: alpha(opacity=50); opacity: 0.5; position:absolute; top:0px; left:0px; width: 100%; height:100%; display:none;"></div>
        <div id="dialog-confirm" title="Empty the recycle bin?" style="display:none;">
    <p><span class="ui-icon ui-icon-alert" style="float:left; margin:0 7px 20px 0;"></span>These items will be permanently deleted and cannot be recovered. Are you sure?</p>
    </div>
        <script type="text/javascript" >
            tabsel = $('#TBDGarchivi');
            tabselM = $('#TBMDGarchivi');
            $('#TBMDGarchivi').css('display', 'block');
        </script>
</body>
</html>
