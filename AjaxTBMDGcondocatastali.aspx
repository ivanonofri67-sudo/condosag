<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMDGcondocatastali.aspx.cs" Inherits="AjaxTBMDGcondocatastali" %>

<!DOCTYPE html>
<script type="text/javascript" >
    function DGcondocatastali2_click()
    {
        $('#<%= BTcondocatastiedit.ClientID %>').css('display', 'block');
        $('#<%= BTcondocatastidel.ClientID %>').css('display', 'block');
        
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
                        <asp:Repeater runat="server" ID="DGcondocatastali" OnItemDataBound="DGcondocatastali_Bound">
                        <HeaderTemplate>
                            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                            <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                                <td align="center" width="200">Dati catastali</td>
                                <td align="center">Note</td>
                            </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr id="2or<%# DataBinder.Eval(Container.DataItem, "IDdaticatasto")%>" class="gridaav" style="cursor: pointer; " onclick="$('#2or' + DGcondocatastaliSel).removeClass('gridaavsel'); DGcondocatastaliSel=<%# DataBinder.Eval(Container.DataItem, "IDdaticatasto")%>; $('#2or' + DGcondocatastaliSel).addClass('gridaavsel'); DGcondocatastali2_click();">
                                <td width="60" class="<%# (Convert.ToInt32(DataBinder.Eval(Container.DataItem, "catatipodoma"))==1) ? "condostruriga" : "condostrurigasub" %>"><asp:Label id="LbDGcondocatastali1" Text='' Runat="server"/></td>
                                <td ><asp:Label id="LbDGcondocatastali2" Text='' Runat="server"/></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <div id="BTcondocatastiadd" OnClick="Divoscure(true); BTcondocata_click('BTcondocatastiadd');" runat="server" style="left: 5px; top: 465px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Aggiungi</div>
                    <div id="BTcondocatastiedit" OnClick="Divoscure(true); BTcondocata_click('BTcondocatastiedit');" runat="server" style="left: 85px; top: 465px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
                    <div id="BTcondocatastidel" runat="server" style="left: 165px; top: 465px; width: 70px; display: none;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Elimina</div>

    </form>
</body>
</html>
