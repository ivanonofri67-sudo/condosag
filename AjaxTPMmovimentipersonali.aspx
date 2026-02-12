<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTPMmovimentipersonali.aspx.cs" Inherits="AjaxTPMmovimentipersonali" %>
<!DOCTYPE html>
<script type="text/javascript" >
    function DGmovimentipersonale2_click()
    {
        $('#<%= BTmovimentipersonaleEdit.ClientID %>').css('display', 'block');
        $('#<%= BTmovimentipersonaleDel.ClientID %>').css('display', 'block');

        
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
                     <div style="position:absolute; left: 0px; top: 0px; width:2620px;">
                        <asp:Repeater runat="server" ID="DGmovimentipersonale" OnItemDataBound="DGmovimentipersonale_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td style="text-align: center; width: 70px">Prot.</td>
                                <td style="text-align: center; width: 100px">Dt comp.</td>
                                <td style="text-align: center; width: 100px">Dt paga.</td>
                                <td style="text-align: center; width: 100px">Dt Fatt.</td>
                                <td style="text-align: center; width: 400px">Descrizione</td>
                                <td style="text-align: center; width: 100px">Importo</td>
                                <td style="text-align: center; width: 300px">Fornitore</td>
                                <td style="text-align: center; width: 250px">Conteggio</td>
                                <td style="text-align: center; width: 250px">Rif. Documento</td>
                                <td style="text-align: center; width: 250px">Risorsa</td>
                                <td style="text-align: center; width: 250px">Rif.Pagam.</td>
                                <td style="text-align: center; width: 100px">Unità</td>
                                <td style="text-align: center; width: 250px">Soggetto</td>
                                <td style="text-align: center; width: 100px">Dt Scad.</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="11or<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>" class="gridaav" style="cursor: pointer; " onclick="$('#11or' + DGmovimentipersonaleSel).removeClass('gridaavsel'); DGmovimentipersonaleSel=<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>; $('#11or' + DGmovimentipersonaleSel).addClass('gridaavsel');DGmovimentipersonale2_click();">
                                <td ><asp:Label id="LbDGmovimentipersonale1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale3" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale4" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale5" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale6" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale7" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale8" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale9" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale10" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale11" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale12" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale13" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentipersonale14" Text='' Runat="server"/></td>

                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>

                    </div>
                    </div>
                    <div id="BTmovimentipersonaleADD" onclick="Divoscure(true); BTmovimentipersonale_click('BTmovimentipersonaleADD');" runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTmovimentipersonaleEdit" onclick="Divoscure(true); BTmovimentipersonale_click('BTmovimentipersonaleEdit');" runat="server" style="left: 80px; top: 465px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTmovimentipersonaleDel" onclick="dialog_confirm('BTmovimentipersonaleDel_ok');" runat="server" style="left: 155px; top: 465px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>

    </form>
</body>
</html>
