<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMsaldiunita.aspx.cs" Inherits="AjaxTBMsaldiunita" %>

<body>
    <form runat="server">
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 5px;">Saldo relativo dell'esercizio precedente relativo all'unità</div>
        <div style="border: 1px solid #808080; position:absolute; left: 5px; top: 25px; width:440px; height:300px">
        <asp:Repeater runat="server" ID="DGsaldounita" OnItemDataBound="DGsaldounita_Bound">
        <HeaderTemplate>
            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                <td style="text-align: center;">Anagrafica</td>
                <td style="text-align: center; width: 130px">Esercizio Precedente</td>
                <td style="text-align: center; width: 70px"">Saldo</td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr id="8or<%# DataBinder.Eval(Container.DataItem, "idsoggetti")%>" class="gridaav" style="cursor: pointer; " onclick="$('#8or' + DGsaldounitaSel).removeClass('gridaavsel'); DGsaldounitaSel=<%# DataBinder.Eval(Container.DataItem, "idsoggetti")%>; $('#8or' + DGsaldounitaSel).addClass('gridaavsel');">
                <td ><asp:Label id="LbDGsaldounita1" Text='' Runat="server"/></td>
                <td align="right"><asp:Label id="LbDGsaldounita2" Text='' Runat="server"/></td>
                <td align="right"><asp:Label id="LbDGsaldounita3" Text='' Runat="server"/></td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
        </asp:Repeater>
        </div>
        <div style="position:absolute; left: 340px; top: 330px;">Totali</div>
        <div id="LBtotalesaldounita" style="position:absolute; left: 375px; top: 330px; background-color: #CCCCCC; font-weight: bold; width: 70px; text-align: right; padding-right: 5px;" runat="server" >0</div>

        <div style="position:absolute; padding-left: 10px; left: 0px; top: 345px;">Saldo degli esercizi straordinari dell'unità immobiliare</div>
        <div style="border: 1px solid #808080; position:absolute; left: 5px; top: 365px; width:440px; height:95px">
        <asp:Repeater runat="server" ID="DGsaldostraordi" OnItemDataBound="DGsaldostraordi_Bound">
        <HeaderTemplate>
            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                <td style="text-align: center;">Anagrafica</td>
                <td style="text-align: center; width: 70px"">Importo</td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr id="9or" class="gridaav" style="cursor: pointer; " onclick="$('#9or' + DGsaldostraordiSel).removeClass('gridaavsel'); DGsaldostraordiSel=; $('#9or' + DGsaldostraordiSel).addClass('gridaavsel');">
                <td ><asp:Label id="LbDGsaldostraordi1" Text='' Runat="server"/></td>
                <td ><asp:Label id="LbDGsaldostraordi2" Text='' Runat="server"/></td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
        </asp:Repeater>
        </div>
        <div style="position:absolute; left: 340px; top: 465px;">Totali</div>
        <div id="LBtotalesaldostraordi" style="position:absolute; left: 375px; top: 465px; background-color: #CCCCCC; font-weight: bold; width: 70px; text-align: right; padding-right: 5px;" runat="server" >0</div>

    </form>
</body>
