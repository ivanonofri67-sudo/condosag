<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTPMriepirendiconto.aspx.cs" Inherits="AjaxTPMriepirendiconto" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                     <div style="position:absolute; width: 100%; height:460px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">
                     <div style="position:absolute; left: 0px; top: 0px; width:500px;">
                        <asp:Repeater runat="server" ID="DGrendiconto" OnItemDataBound="DGrendiconto_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="0" width="100%" style="border-color: #FFFFFF">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr class="gridaav <%# DataBinder.Eval(Container.DataItem, "DGrendicontostyle")%>" style="cursor: pointer; font-style: italic;" onclick="">
                                <td ><asp:Label id="LbDGrendiconto1" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGrendiconto2" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>

                        </div>
                        </div>
                        <div id="BTPDFrendi" onclick="BTPDFrendi_click();" runat="server" style="left: 5px; top: 465px; width: 170px;" class="BTimage"><div style="position: absolute;"><img src="image/pdficona.gif" /></div>Crea PDF rendiconto</div>

    </form>
    <input id="HIPDFrendiriga1" runat="server" type="text" style="display: none"/>
    <input id="HIPDFrendiriga2" runat="server" type="text" style="display: none"/>
</body>
</html>
