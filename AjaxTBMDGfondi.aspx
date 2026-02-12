<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMDGfondi.aspx.cs" Inherits="AjaxTBMDGfondi" %>

<!DOCTYPE html>
<script type="text/javascript" >
    function DGfondi2_click()
    {
        $('#<%= BTfondiedit.ClientID %>').css('display', 'block');
        $('#<%= BTfondidel.ClientID %>').css('display', 'block');
        $('#<%= BTfondiestra.ClientID %>').css('display', 'block');
        
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                          <div style="border: 1px solid #808080; position:absolute; left: 5px; top: 275px; width:440px; height:185px">
                        <asp:Repeater runat="server" ID="DGfondi" OnItemDataBound="DGfondi_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td align="center" >Fondo</td>
                                <td align="center" width="150">Risorsa</td>
                                <td align="center" width="70">Disponibilità</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="4or<%# DataBinder.Eval(Container.DataItem, "idfondi")%>" class="gridaav" style="cursor: pointer; " onclick="$('#4or' + DGfondiSel).removeClass('gridaavsel'); DGfondiSel=<%# DataBinder.Eval(Container.DataItem, "idfondi")%>; $('#4or' + DGfondiSel).addClass('gridaavsel'); DGfondi2_click();">
                                <td ><asp:Label id="LbDGfondi1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGfondi2" Text='' Runat="server"/></td>
                                <td align="right"><asp:Label id="LbDGfondi3" Text='' Runat="server"/></td>
                             </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <div id="BTfondiadd" onclick="Divoscure(true); BTfondi_click('BTfondiadd');" runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTfondiedit" onclick="Divoscure(true); BTfondi_click('BTfondiedit');" runat="server" style="left: 80px; top: 465px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTfondidel" onclick="Divoscure(true); BTfondi_click('BTfondidel');" runat="server" style="left: 155px; top: 465px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>
                    <div id="BTfondiestra" runat="server" style="left: 230px; top: 465px; width: 100px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/estratto.gif" /></div>Estratto conto</div>


    </form>
</body>
</html>
