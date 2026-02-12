<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTPMriepiconsuntivo.aspx.cs" Inherits="AjaxTPMriepiconsuntivo" %>

<!DOCTYPE html>

<script type="text/javascript" >

</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                     <div style="position:absolute; width: 100%; height:460px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">
                     <div style="position:absolute; left: 0px; top: 0px; width:1150px;">
                        <asp:Repeater runat="server" ID="DGriepiconsuntivo" OnItemDataBound="DGriepiconsuntivo_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih30.gif'); background-repeat: repeat-x">
                                <td style="text-align: center; width: 70px">Unità</td>
                                <td style="text-align: center; ">Soggetto</td>
                                <td style="text-align: center; width: 70px">Spese di proprietà</td>
                                <td style="text-align: center; width: 40px">mill.</td>
                                <td style="text-align: center; width: 70px">Spese gen. conduttori</td>
                                <td style="text-align: center; width: 40px">mill.</td>
                                <td style="text-align: center; width: 70px">Spese riscaldam.</td>
                                <td style="text-align: center; width: 40px">mc</td>
                                <td style="text-align: center; width: 70px">Spese Ascensore</td>
                                <td style="text-align: center; width: 40px">mill.</td>
                                <td style="text-align: center; width: 70px">Spese Acqua</td>
                                <td style="text-align: center; width: 40px">N°</td>
                                <td style="text-align: center; width: 70px">Totale Gestione</td>
                                <td style="text-align: center; width: 70px">Saldi di fine eserc.</td>
                                <td style="text-align: center; width: 70px">Acconti versati</td>
                                <td style="text-align: center; width: 70px">SALDO</td>

                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="14or<%# DataBinder.Eval(Container.DataItem, "LbDGidconsuntivo")%>" class="gridaav" style="cursor: pointer; " onclick="">
                                <td ><asp:Label id="LbDGriepiconsuntivo1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGriepiconsuntivo2" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo3" Text='' Runat="server"/></td>
                                <td style="text-align: center"><asp:Label id="LbDGriepiconsuntivo4" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo5" Text='' Runat="server"/></td>
                                <td style="text-align: center"><asp:Label id="LbDGriepiconsuntivo6" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo7" Text='' Runat="server"/></td>
                                <td style="text-align: center"><asp:Label id="LbDGriepiconsuntivo8" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo9" Text='' Runat="server"/></td>
                                <td style="text-align: center"><asp:Label id="LbDGriepiconsuntivo10" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo11" Text='' Runat="server"/></td>
                                <td style="text-align: center"><asp:Label id="LbDGriepiconsuntivo12" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo13" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo14" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo15" Text='' Runat="server"/></td>
                                <td style="text-align: right"><asp:Label id="LbDGriepiconsuntivo16" Text='' Runat="server"/></td>

                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>

                        </div>
                        </div>
                        <div id="BTPDFconsuntivo" onclick="BTPDFconsuntivo_click();" runat="server" style="left: 5px; top: 465px; width: 170px;" class="BTimage"><div style="position: absolute;"><img src="image/pdficona.gif" /></div>Crea PDF consuntivo</div>
        
    </form>
</body>
</html>
