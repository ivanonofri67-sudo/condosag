<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMDGassicura.aspx.cs" Inherits="AjaxTBMDGassicura" %>

<!DOCTYPE html>

<script type="text/javascript" >
    function DGassicura2_click()
    {
        $('#<%= BTassicuraedit.ClientID %>').css('display', 'block');
        $('#<%= BTassicuradel.ClientID %>').css('display', 'block');
        
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                      <div style="border: 1px solid #808080; position:absolute; left: 5px; top: 195px; width:440px; height:100px">
                        <asp:Repeater runat="server" ID="DGassicura" OnItemDataBound="DGassicura_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td align="center" width="150">Denominazione</td>
                                <td align="center" width="100">Num.Polizza</td>
                                <td align="center" width="50">Scad.Premio</td>
                                <td align="center" width="50">Scad.Polizza</td>
                                <td align="center">Note</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="5or<%# DataBinder.Eval(Container.DataItem, "IDpolizzaass")%>" class="gridaav" style="cursor: pointer; " onclick="$('#5or' + DGassicuraSel).removeClass('gridaavsel'); DGassicuraSel=<%# DataBinder.Eval(Container.DataItem, "IDpolizzaass")%>; $('#5or' + DGassicuraSel).addClass('gridaavsel');DGassicura2_click();">
                                <td ><asp:Label id="LbDGassicura1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGassicura2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGassicura3" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGassicura4" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGassicura5" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <div id="BTassicuraadd" onclick="Divoscure(true); BTassicura_click('BTassicuraadd');" runat="server" style="left: 5px; top: 300px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTassicuraedit" onclick="Divoscure(true); BTassicura_click('BTassicuraedit');" runat="server" style="left: 80px; top: 300px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTassicuradel" runat="server" style="left: 155px; top: 300px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>

    </form>
</body>
</html>
