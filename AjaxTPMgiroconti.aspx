<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTPMgiroconti.aspx.cs" Inherits="AjaxTPMgiroconti" %>

<!DOCTYPE html>

<script type="text/javascript" >
    function DGmovimentigiro2_click()
    {
        $('#<%= BTmovimentigiroEdit.ClientID %>').css('display', 'block');
        $('#<%= BTmovimentigiroDel.ClientID %>').css('display', 'block');

        
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                     <div style="position:absolute; width: 100%; height:460px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">
                     <div style="position:absolute; left: 0px; top: 0px; width:1570px;">
                        <asp:Repeater runat="server" ID="DGmovimentigiro" OnItemDataBound="DGmovimentigiro_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td style="text-align: center; width: 70px">Prot.</td>
                                <td style="text-align: center; width: 100px">Data</td>
                                <td style="text-align: center; width: 400px">Descrizione</td>
                                <td style="text-align: center; width: 100px">Importo</td>
                                <td style="text-align: center; width: 200px">Risorsa origine</td>
                                <td style="text-align: center; width: 200px">Risorsa destinaz.</td>
                                <td style="text-align: center; width: 250px">Rif. Documento</td>                                
                                <td style="text-align: center; width: 250px">Rif.Pagam.</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="13or<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>" class="gridaav" style="cursor: pointer; " onclick="$('#13or' + DGmovimentigiroSel).removeClass('gridaavsel'); DGmovimentigiroSel=<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>; $('#13or' + DGmovimentigiroSel).addClass('gridaavsel');DGmovimentigiro2_click();">
                                <td ><asp:Label id="LbDGmovimentigiro1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigiro2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigiro3" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigiro4" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigiro5" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigiro6" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigiro7" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigiro8" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>

                    </div>
                    </div>
                    <div id="BTmovimentigiroAdd" onclick="Divoscure(true); BTmovimentigiro_click('BTmovimentigiroAdd');" runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTmovimentigiroEdit" onclick="Divoscure(true); BTmovimentigiro_click('BTmovimentigiroEdit');" runat="server" style="left: 80px; top: 465px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTmovimentigiroDel" onclick="dialog_confirm('BTmovimentigiroDel_ok');" runat="server" style="left: 155px; top: 465px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>

    </form>
</body>
</html>
