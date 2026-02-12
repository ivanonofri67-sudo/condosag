<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMsoggetti.aspx.cs" Inherits="AjaxTBMsoggetti" %>

<!DOCTYPE html>

<script type="text/javascript" >
    function DGsoggetti_click()
    {
        $('#<%= BTsoggettiEdit.ClientID %>').css('display', 'block');
        $('#<%= BTsoggettiDel.ClientID %>').css('display', 'block');
        
    }
    function TBMsoggettisub_refresh()
    {
        $('#TBMsoggettisub').html("<div align='center' style='vertical-align: middle; width: 100%; height: 100%; position: absolute'><img src='image/loading-x.gif' alt='Attendi'/></div>")
        $.get('AjaxTBMsoggettisub.aspx', 'idsoggetti=' + DGsoggettiSel, function (data) { $('#TBMsoggettisub').html(data); });
        
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
            <div style="position:absolute; width: 700px; height:460px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">
                <div style="position:absolute; left: 0px; top: 0px; width:695px;">
                    <asp:Repeater runat="server" ID="DGsoggetti" OnItemDataBound="DGsoggetti_Bound">
                    <HeaderTemplate>
                        <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                        <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                            <td style="text-align: center; ">Soggetto</td>
                            <td style="text-align: center; width: 80px">Eser.Prec</td>
                            <td style="text-align: center; width: 80px">Saldo</td>
                            <td style="text-align: center; width: 250px">Relazione Unità</td>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="15or<%# DataBinder.Eval(Container.DataItem, "idsoggetti")%>" class="gridaav" style="cursor: pointer; " onclick="$('#15or' + DGsoggettiSel).removeClass('gridaavsel'); DGsoggettiSel=<%# DataBinder.Eval(Container.DataItem, "idsoggetti")%>; $('#15or' + DGsoggettiSel).addClass('gridaavsel');DGsoggetti_click();TBMsoggettisub_refresh();">
                            <td ><asp:Label id="LbDGsoggetti1" Text='' Runat="server"/></td>
                            <td style="text-align: right;"><asp:Label id="LbDGsoggetti2" Text='' Runat="server"/></td>
                            <td style="text-align: right;"><asp:Label id="LbDGsoggetti3" Text='' Runat="server"/></td>
                            <td ><asp:Label id="LbDGsoggetti4" Text='' Runat="server"/></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
            <div id="BTsoggettiAdd" onclick="Divoscure(true); BTsoggetti_click('BTsoggettiAdd');" runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
            <div id="BTsoggettiEdit" onclick="Divoscure(true); BTsoggetti_click('BTsoggettiEdit');" runat="server" style="left: 80px; top: 465px; width: 70px;display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
            <div id="BTsoggettiDel" onclick="dialog_confirm('BTsoggettiDel_ok');" runat="server" style="left: 155px; top: 465px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>
            <div id="TBMsoggettisub" style="position:absolute; left: 705px; width: 450px; height:510px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">

            </div>
    </form>
</body>
</html>
