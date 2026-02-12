<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMcondostruttura.aspx.cs" Inherits="AjaxTBMcondostruttura" %>

<!DOCTYPE html>
<script type="text/javascript" >
    function DGcondostruttura2_click()
    {
        $('#<%= BTcondostruaddsub.ClientID %>').css('display', 'block');
        $('#<%= BTcondostruedit.ClientID %>').css('display', 'block');
        $('#<%= BTcondostrudel.ClientID %>').css('display', 'block');
        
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
                        <asp:Repeater runat="server" ID="DGcondostruttura" OnItemDataBound="DGcondostruttura_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td align="center" width="200">Palazzia/Gruppi</td>
                                <td align="center"></td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="or<%# DataBinder.Eval(Container.DataItem, "IDcondostruttura")%>" class="gridaav" style="cursor: pointer; " onclick="$('#or' + DGcondostrutturaSel).removeClass('gridaavsel'); DGcondostrutturaSel=<%# DataBinder.Eval(Container.DataItem, "IDcondostruttura")%>; $('#or' + DGcondostrutturaSel).addClass('gridaavsel'); DGcondostruttura_click(<%# DataBinder.Eval(Container.DataItem, "IDcondostrutturasub")%>, <%# DataBinder.Eval(Container.DataItem, "condostrucodpala")%>); DGcondostruttura2_click();">
                                <td width="60" class="<%# (Convert.ToInt32(DataBinder.Eval(Container.DataItem, "IDcondostrutturasub"))==0) ? "condostruriga" : "condostrurigasub" %>"><asp:Label id="Lbtextcod" Text='' Runat="server"/></td>
                                <td ><asp:Label id="Lbcondostruindi" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <div id="BTcondostruaddpala" OnClick="Divoscure(true); BTcondostru_click('BTcondostruaddpala');" runat="server" style="left: 5px; top: 230px; width: 130px; " class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi palazzina</div>
                    <div id="BTcondostruaddsub" OnClick="Divoscure(true); BTcondostru_click('BTcondostruaddsub');" runat="server" style="left: 145px; top: 230px; width: 130px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi subalterno</div>
                    <div id="BTcondostruedit" OnClick="Divoscure(true); BTcondostru_click('BTcondostruedit');" runat="server" style="left: 285px; top: 230px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTcondostrudel" OnClick="Divoscure(true); BTcondostru_click('BTcondostrudel');" runat="server" style="left: 365px; top: 230px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/del.gif" /></div>Elimina</div>
    </form>
</body>
</html>
