<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTPMversamentirate.aspx.cs" Inherits="AjaxTPMversamentirate" %>

<!DOCTYPE html>
<script type="text/javascript" >
    function DGmovimentiversa2_click()
    {
        $('#<%= BTmovimentiversaEdit.ClientID %>').css('display', 'block');
        $('#<%= BTmovimentiversaDel.ClientID %>').css('display', 'block');

        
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
                     <div style="position:absolute; left: 0px; top: 0px; width:1870px;">
                        <asp:Repeater runat="server" ID="DGmovimentiversa" OnItemDataBound="DGmovimentiversa_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td style="text-align: center; width: 70px">Prot.</td>
                                <td style="text-align: center; width: 100px">Dt comp.</td>
                                <td style="text-align: center; width: 100px">Dt paga.</td>
                                <td style="text-align: center; width: 400px">Descrizione</td>
                                <td style="text-align: center; width: 100px">Unità</td>
                                <td style="text-align: center; width: 250px">Soggetto</td>
                                <td style="text-align: center; width: 100px">Importo</td>
                                <td style="text-align: center; width: 250px">Risorsa</td>
                                <td style="text-align: center; width: 250px">Rif. Documento</td>
                                <td style="text-align: center; width: 250px">Rif.Pagam.</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="12or<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>" class="gridaav" style="cursor: pointer; " onclick="$('#12or' + DGmovimentiversaSel).removeClass('gridaavsel'); DGmovimentiversaSel=<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>; $('#12or' + DGmovimentiversaSel).addClass('gridaavsel');DGmovimentiversa2_click();">
                                <td ><asp:Label id="LbDGmovimentiversa1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa3" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa4" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa5" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa6" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa7" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa8" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa9" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentiversa10" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>

                    </div>
                    </div>
                    <div id="BTmovimentiversaAdd" onclick="Divoscure(true); BTmovimentiversa_click('BTmovimentiversaAdd');" runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTmovimentiversaEdit" onclick="Divoscure(true); BTmovimentiversa_click('BTmovimentiversaEdit');" runat="server" style="left: 80px; top: 465px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTmovimentiversaDel" onclick="dialog_confirm('BTmovimentiversaDel_ok');" runat="server" style="left: 155px; top: 465px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>

    </form>
</body>
</html>
