<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFestrattoconto.aspx.cs" Inherits="IFestrattoconto" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >
    $(document).ready(function () {
        $("#<%= DPdataini.ClientID %>").datepicker();
        $("#<%= DPdatafine.ClientID %>").datepicker();
    });
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="Content/bootstrap.css" rel="stylesheet" />
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="LBnomecondo" style="position:absolute; left: 5px; top: 5px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div style="border: 1px solid #C0C0C0; position:absolute; border-radius: 4px; left: 0px; top: 2px; width:760px; height: 55px;" runat="server"></div>
        <div style="position:absolute; left: 5px; top: 30px; width:150px;" runat="server">Dal</div>
        <div style="position:absolute; left: 40px; top: 30px; width:150px;" runat="server"><asp:TextBox id="DPdataini" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 130px; top: 30px; width:150px;" runat="server">al</div>
        <div style="position:absolute; left: 160px; top: 30px; width:150px;" runat="server"><asp:TextBox id="DPdatafine" runat="server" Text="" MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 260px; top: 30px; width:150px;" runat="server"><asp:CheckBox ID="CHtutto" runat="server" AutoPostBack="True" OnCheckedChanged="CHtutto_CheckedChanged" />Tutto</div>
        <div style="position:absolute; left: 310px; top: 30px; width:150px;" runat="server">Risorse/Fondi</div>
        <div style="position:absolute; left: 400px; top: 30px; width:150px;" runat="server"><asp:DropDownList ID="CBrisorsa" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="235px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 640px; top: 30px; width:150px;" runat="server"><asp:Button ID="Button1" runat="server" Text="Filtra" /></div>
        
        <div style="border: 1px solid #808080; position:absolute; left: 0px; top: 60px; width:760px; height:400px; overflow: auto;">
            <asp:Repeater runat="server" ID="DGestrattoconto" OnItemDataBound="DGestrattoconto_Bound">
            <HeaderTemplate>
            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                    <td align="center" width="60" >Pagamento</td>
                    <td align="center" width="60">Protocollo</td>
                    <td align="center" width="60">Esercizio</td>
                    <td align="center" >Descrizione</td>
                    <td align="center" width="150">Documento</td>
                    <td align="center" width="70">Importo</td>
                </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr id="20or<%# DataBinder.Eval(Container.DataItem, "LbDGidrisorsa")%>" class="gridaav" style="cursor: pointer; " onclick="$('#20or' + DGrisorseSel).removeClass('gridaavsel'); DGestrattocontoSel=<%# DataBinder.Eval(Container.DataItem, "LbDGidrisorsa")%>; $('#20or' + DGrisorseSel).addClass('gridaavsel'); ">
                    <td ><asp:Label id="LbDGestrattoconto1" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGestrattoconto2" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGestrattoconto3" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGestrattoconto4" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGestrattoconto5" Text='' Runat="server"/></td>
                    <td  align="right"><asp:Label id="LbDGestrattoconto6" Text='' Runat="server"/></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
            </table>
            </FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
    </form>
</body>
</html>
