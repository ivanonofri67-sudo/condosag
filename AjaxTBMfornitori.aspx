<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMfornitori.aspx.cs" Inherits="AjaxTBMfornitori" %>

<!DOCTYPE html>

<script type="text/javascript" >
    function DGfornitori_click()
    {
        $('#<%= BTfornitoriEdit.ClientID %>').css('display', 'block');
        $('#<%= BTfornitoriDel.ClientID %>').css('display', 'block');
        
    }
    function TBMfornitorisub_refresh() {
        $('#TBMfornitorisub').html("<div align='center' style='vertical-align: middle; width: 100%; height: 100%; position: absolute'><img src='image/loading-x.gif' alt='Attendi'/></div>")
        $.get('AjaxTBMfornitorisub.aspx', 'idforni=' + DGfornitoriSel, function (data) { $('#TBMfornitorisub').html(data); });

    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="position:absolute; width: 700px; height:460px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">
            <div style="position:absolute; left: 0px; top: 0px; width:695px;">
                <asp:Repeater runat="server" ID="DGfornitori" OnItemDataBound="DGfornitori_Bound">
                <HeaderTemplate>
                <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                    <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                        <td style="text-align: center; ">Ragione sociale</td>
                        <td style="text-align: center; width: 100px">Telefono</td>
                        <td style="text-align: center; width: 250px">Tipo attività base</td>
                    </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr id="16or<%# DataBinder.Eval(Container.DataItem, "idforni")%>" class="gridaav" style="cursor: pointer; " onclick="$('#16or' + DGfornitoriSel).removeClass('gridaavsel'); DGfornitoriSel=<%# DataBinder.Eval(Container.DataItem, "idforni")%>; $('#16or' + DGfornitoriSel).addClass('gridaavsel');DGfornitori_click();TBMfornitorisub_refresh()">
                        <td ><asp:Label id="LbDGfornitori1" Text='' Runat="server"/></td>
                        <td ><asp:Label id="LbDGfornitori2" Text='' Runat="server"/></td>
                        <td ><asp:Label id="LbDGfornitori3" Text='' Runat="server"/></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                </table>
                </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
        <div id="BTfornitoriAdd" onclick="Divoscure(true); BTfornitori_click('BTfornitoriAdd');" runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
        <div id="BTfornitoriEdit" onclick="Divoscure(true); BTfornitori_click('BTfornitoriEdit');" runat="server" style="left: 80px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
        <div id="BTfornitoriDel" onclick="dialog_confirm('BTfornitoriDel_ok');" runat="server" style="left: 155px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>
        <div id="TBMfornitorisub" style="position:absolute; left: 705px; width: 450px; height:510px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">


        </div>
    </form>
</body>
</html>
