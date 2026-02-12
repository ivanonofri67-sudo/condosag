<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMDGrisorse.aspx.cs" Inherits="AjaxTBMDGrisorse" %>

<!DOCTYPE html>
<script type="text/javascript" >
    function DGrisorse2_click()
    {
        $('#<%= BTrisorseedit.ClientID %>').css('display', 'block');
        $('#<%= BTrisorsedel.ClientID %>').css('display', 'block');
        $('#<%= BTrisorseestra.ClientID %>').css('display', 'block');
        
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                        <div style="border: 1px solid #808080; position:absolute; left: 5px; top: 25px; width:440px; height:200px">
                        <asp:Repeater runat="server" ID="DGrisorse" OnItemDataBound="DGrisorse_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td align="center" >Risorsa</td>
                                <td align="center" width="150">Tipo</td>
                                <td align="center" width="20">Pred.</td>
                                <td align="center" width="70">Disponibilità</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="3or<%# DataBinder.Eval(Container.DataItem, "idrisorsa")%>" class="gridaav" style="cursor: pointer; " onclick="$('#3or' + DGrisorseSel).removeClass('gridaavsel'); DGrisorseSel=<%# DataBinder.Eval(Container.DataItem, "idrisorsa")%>; $('#3or' + DGrisorseSel).addClass('gridaavsel'); DGrisorse2_click();">
                                <td ><asp:Label id="LbDGrisorse1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGrisorse2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGrisorse3" Text='' Runat="server"/></td>
                                <td align="right"><asp:Label id="LbDGrisorse4" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>
                    </div>
                        
                    <div id="BTrisorseadd" onclick="Divoscure(true); BTrisorse_click('BTrisorseadd');" runat="server" style="left: 5px; top: 230px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTrisorseedit" onclick="Divoscure(true); BTrisorse_click('BTrisorseedit');" runat="server" style="left: 80px; top: 230px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTrisorsedel" onclick="Divoscure(true); BTrisorse_click('BTrisorsedel');" runat="server" style="left: 155px; top: 230px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>
                    <div id="BTrisorseestra" onclick="Divoscure(true); BTrisorse_click('BTrisorseestra');" runat="server" style="left: 230px; top: 230px; width: 100px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/estratto.gif" /></div>Estratto conto</div>

    </form>
</body>
</html>
