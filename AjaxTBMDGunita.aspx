<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMDGunita.aspx.cs" Inherits="AjaxTBMDGunita" %>

<!DOCTYPE html>
<script type="text/javascript" >

    function DGunita2_click()
    {

        $('#<%= BTunitadel.ClientID %>').css('display', 'block');

    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                <div style="position:absolute; width: 50%; height:490px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">
                     <div style="position:absolute; left: 0px; top: 0px; width:2490px;">
                        <asp:Repeater runat="server" ID="DGunita" OnItemDataBound="DGunita_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td style="text-align: center; width: 70px">Unità</td>
                                <td style="text-align: center; width: 50px">Interno</td>
                                <td style="text-align: center; width: 40px">Piano</td>
                                <td style="text-align: center; width: 100px">Tipo</td>
                                <td style="text-align: center; width: 50px">Mill.Condo.</td>
                                <td style="text-align: center; width: 50px">Mill.Ascen.</td>
                                <td style="text-align: center; width: 300px">Proprietario</td>
                                <td style="text-align: center; width: 300px">Conduttore</td>
                                <td style="text-align: center; width: 300px">Usufruittuario</td>
                                <td style="text-align: center; width: 300px">Altro soggetto</td>

                                <td style="text-align: center; width: 400px">Dati Catastali</td>
                                
                                <td style="text-align: center;">Note</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="7or<%# DataBinder.Eval(Container.DataItem, "idunita")%>" class="gridaav" style="cursor: pointer; " onclick="$('#7or' + DGunitaSel).removeClass('gridaavsel'); DGunitaSel=<%# DataBinder.Eval(Container.DataItem, "idunita")%>; $('#7or' + DGunitaSel).addClass('gridaavsel'); TBMdatigenerali_get(<%# DataBinder.Eval(Container.DataItem, "idunita")%>);DGunita2_click();">
                                <td ><asp:Label id="LbDGunita1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita7" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita8" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita2" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita10" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita11" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita3" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita4" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita5" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGunita6" Text='' Runat="server"/></td>
                                
                                <td ><asp:Label id="LbDGunita9" Text='' Runat="server"/></td>
                                
                                <td ><asp:Label id="LbDGunita12" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>

                    </div>
                </div>
        
                <div id="BTunitaadd" onclick="Divoscure(true); BTunita_click('BTunitaadd');" runat="server" style="left: 5px; top: 495px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                <div id="BTunitadel" onclick="Divoscure(true); BTunita_click('BTunitadel');" runat="server" style="left: 85px; top: 495px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>
    </form>
</body>
</html>
