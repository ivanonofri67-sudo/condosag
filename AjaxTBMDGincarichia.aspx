<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMDGincarichia.aspx.cs" Inherits="AjaxTBMDGincarichia" %>

<!DOCTYPE html>

<script type="text/javascript" >
    function DGincarichi2_click()
    {
        $('#<%= BTincarichiedit.ClientID %>').css('display', 'block');
        $('#<%= BTincarichidel.ClientID %>').css('display', 'block');
        
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                      <div style="border: 1px solid #808080; position:absolute; left: 5px; top: 355px; width:440px; height:100px">
                        <asp:Repeater runat="server" ID="DGincarichi" OnItemDataBound="DGincarichi_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td style="text-align: center; width: 150px">Denominazione</td>
                                <td style="text-align: center; width: 100px">Tipo incarico</td>
                                <td style="text-align: center;">Note</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="6or<%# DataBinder.Eval(Container.DataItem, "IDincarichi")%>" class="gridaav" style="cursor: pointer; " onclick="$('#6or' + DGincarichiSel).removeClass('gridaavsel'); DGincarichiSel=<%# DataBinder.Eval(Container.DataItem, "IDincarichi")%>; $('#6or' + DGincarichiSel).addClass('gridaavsel'); DGincarichi2_click();">
                                <td ><asp:Label id="LbDGincarichi1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGincarichi2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGincarichi3" Text='' Runat="server"/></td>

                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <div id="BTincarichiadd" onclick="Divoscure(true); BTincarichi_click('BTincarichiadd');" runat="server" style="left: 5px; top: 460px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTincarichiedit" onclick="Divoscure(true); BTincarichi_click('BTincarichiedit');" runat="server" style="left: 80px; top: 460px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTincarichidel" runat="server" style="left: 155px; top: 460px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>

    </form>
</body>
</html>
