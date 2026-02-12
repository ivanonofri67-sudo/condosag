<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTPMmovimentigestione.aspx.cs" Inherits="AjaxTPMmovimentigestione" %>

<!DOCTYPE html>
<script type="text/javascript" >
    function DGmovimentigestione2_click()
    {
        $('#<%= BTmovimentigestioneEdit.ClientID %>').css('display', 'block');
        $('#<%= BTmovimentigestioneDel.ClientID %>').css('display', 'block');

        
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
                     <div style="position:absolute; left: 0px; top: 0px; width:2270px;">
                        <asp:Repeater runat="server" ID="DGmovimentigestione" OnItemDataBound="DGmovimentigestione_Bound">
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
                                <td style="text-align: center; width: 100px">Dt Scad.</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="10or<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>" class="gridaav<%# (Convert.ToInt32(DataBinder.Eval(Container.DataItem, "idforni")) == 99991) ? " gridaavrite" : "" %>" style="cursor: pointer; " onclick="$('#10or' + DGmovimentigestioneSel).removeClass('gridaavsel'); DGmovimentigestioneSel=<%# DataBinder.Eval(Container.DataItem, "idmovimenti")%>; $('#10or' + DGmovimentigestioneSel).addClass('gridaavsel');DGmovimentigestione2_click()">
                                <td ><asp:Label id="LbDGmovimentigestione1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione3" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione4" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione5" Text='' Runat="server"/></td>
                                <td style="text-align: right;" ><asp:Label id="LbDGmovimentigestione6" Text='' Runat="server"/></tdstyle="text-align:>
                                <td ><asp:Label id="LbDGmovimentigestione7" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione8" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione9" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione10" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione11" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGmovimentigestione12" Text='' Runat="server"/></td>

                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>

                    </div>
                    </div>
                    <div id="BTmovimentigestioneADD" onclick="Divoscure(true); BTmovimentigestione_click('BTmovimentigestioneADD');"  runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTmovimentigestioneEdit" onclick="Divoscure(true); BTmovimentigestione_click('BTmovimentigestioneEdit');"  runat="server" style="left: 80px; top: 465px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTmovimentigestioneDel" onclick="dialog_confirm('BTmovimentigestioneDel_ok');" runat="server" style="left: 155px; top: 465px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>
                    
    </form>
</body>
</html>
