<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTPMriepipreventivo.aspx.cs" Inherits="AjaxTPMriepipreventivo" %>

<!DOCTYPE html>

<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >

    function btaggiorna()
    {
        top.TPMriepipreventivo_refresh($("#<%= TXspesemil.ClientID %>").val().replace(',', ''), $("#<%= TXspeseasc.ClientID %>").val().replace(',', ''), $("#<%= TXspeseris.ClientID %>").val().replace(',', ''), $("#<%= TXspesh2o.ClientID %>").val().replace(',', ''), 'E')
    }
    function BTconsu(tipoTX)
    {
        if (tipoTX == "TXspesemil")
        {
            $("#<%= TXspesemil.ClientID %>").val($("#<%= HIspesemilconsu.ClientID %>").val());
            $("#<%= TXspesemil.ClientID %>").css("background-color", "#FF0000");
        }
        if (tipoTX == "TXspeseasc")
        {
            $("#<%= TXspeseasc.ClientID %>").val($("#<%= HIspeseascconsu.ClientID %>").val());
            $("#<%= TXspeseasc.ClientID %>").css("background-color", "#FF0000");
        }
        if (tipoTX == "TXspeseris")
        {
            $("#<%= TXspeseris.ClientID %>").val($("#<%= HIspeserisconsu.ClientID %>").val());
            $("#<%= TXspeseris.ClientID %>").css("background-color", "#FF0000");
        }
        if (tipoTX == "TXspesh2o")
        {
            $("#<%= TXspesh2o.ClientID %>").val($("#<%= HIspesh2oconsu.ClientID %>").val());
            $("#<%= TXspesh2o.ClientID %>").css("background-color", "#FF0000");
        }
    }

</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    
    <form id="form1" runat="server">
    
    <div style="position:absolute; width: 100%; height:460px; top:2px; border-width: 1px; border-color: #808080; border-style: solid; overflow: auto;">
        <div style="margin: 5px; border-style: solid; border-width: 1px; position:absolute; left: 0px; top: 0px; width: 900px; height:55px; border-radius:5px;">
            <div style="position:absolute; left: 5px; top: 5px;">Spese Millesimi</div>
            <div style="position:absolute; left: 5px; top: 27px;">Consuntivo</div>
            <div style="position:absolute;left: 90px; top: 5px"><asp:TextBox ID="TXspesemil" runat="server" Text=""  MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
            <div id="BTspesemilconsu" class="BTbase" runat="server" style="position:absolute; left: 90px; top: 27px; width: 70px; border-style: solid; border-width: 1px;  text-align: right; padding-right: 4px;" onclick="BTconsu('TXspesemil')">0.00</div>
            <div style="position:absolute; left: 170px; top: 5px;">Spese Ascensore</div>
            <div style="position:absolute;left: 260px; top: 5px"><asp:TextBox ID="TXspeseasc" runat="server" Text=""  MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
            <div class="BTbase" id="BTspeseascconsu" runat="server" style="position:absolute; left: 260px; top: 27px; border-style: solid; border-width: 1px; width: 70px; text-align: right; padding-right: 4px;" onclick="BTconsu('TXspeseasc')">0.00</div>
            <div style="position:absolute; left: 340px; top: 5px;">Spese Riscaldam.</div>
            <div style="position:absolute;left: 430px; top: 5px;"><asp:TextBox ID="TXspeseris" runat="server" Text=""  MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
            <div class="BTbase" id="BTspeserisconsu" runat="server" style="position:absolute; left: 430px; top: 27px; border-style: solid; border-width: 1px; width: 70px; text-align: right; padding-right: 4px;" onclick="BTconsu('TXspeseris')">0.00</div>
            <div style="position:absolute; left: 530px; top: 5px;">Spese Acqua</div>
            <div style="position:absolute;left: 620px; top: 5px"><asp:TextBox ID="TXspesh2o" runat="server" Text=""  MaxLength="10" Width="70px" CssClass="textbox"></asp:TextBox></div>
            <div class="BTbase" id="BTspesh2oconsu" runat="server" style="position:absolute; left: 620px; top: 27px; border-style: solid; border-width: 1px; width: 70px; text-align: right; padding-right: 4px;" onclick="BTconsu('TXspesh2o')">0.00</div>
            <div class="BTbase" id="BTaggiorna" runat="server" style="position:absolute; left: 720px; top: 5px; border-style: solid; border-width: 1px; width: 70px; " onclick="btaggiorna();">Aggiorna</div>
            <div id="LBesepre" runat="server" style="position:absolute; left: 720px; top: 28px;"></div>
            <div id="disabconsu" runat="server" style="position:absolute; left: 89px; top: 26px; width:603px; height:28px; display: none;"></div>
        </div>
        <div style="position:absolute; left: 0px; top: 65px; width:100%">
            <asp:Repeater runat="server" ID="DGriepipreventivo" OnItemDataBound="DGriepipreventivo_Bound">
            <HeaderTemplate>
            <table cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                <tr style="line-height: 11px; background-image: url('image/sfotastih30.gif'); background-repeat: repeat-x">
                    <td style="text-align: center; width: 150px" colspan="2">Condomini</td>
                    <td style="text-align: center; width: 70px">Preventivo <%=titpreve %></td>
                    <td style="text-align: center; width: 70px">Saldi di Fine Eser.Prec.</td>
                    <td style="text-align: center; width: 70px">Totale</td>
                    <td style="text-align: center; width: 70px">Rata N°1 <%=titrata1 %></td>
                    <td style="text-align: center; width: 70px">Rata N°2 <%=titrata2 %></td>
                    <td style="text-align: center; width: 70px">Rata N°3 <%=titrata3 %></td>
                    <td style="text-align: center; width: 70px">Rata N°4 <%=titrata4 %></td>
                    <td style="text-align: center; width: 70px">Rata N°5 <%=titrata5 %></td>
                    <td style="text-align: center; width: 70px">Rata N°6 <%=titrata6 %></td>
                    <td style="text-align: center; width: 70px">Rata N°7 <%=titrata7 %></td>
                    <td style="text-align: center; width: 70px">Rata N°8 <%=titrata8 %></td>
                </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr id="31or<%# DataBinder.Eval(Container.DataItem, "LbDGidpreventivo")%>" class="gridaav" style="cursor: pointer; " onclick="">
                    <td style="width: 70px"><asp:Label id="LbDGriepipreventivo1" Text='' Runat="server"/></td>
                    <td ><asp:Label id="LbDGriepipreventivo2" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo3" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo4" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo5" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo6" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo7" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo8" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo9" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo10" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo11" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo12" Text='' Runat="server"/></td>
                    <td style="text-align: right"><asp:Label id="LbDGriepipreventivo13" Text='' Runat="server"/></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
            </table>
            </FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div id="BTPDFpreventivo" onclick="BTPDFpreventivo_click();" runat="server" style="left: 5px; top: 465px; width: 170px;" class="BTimage"><div style="position: absolute;"><img src="image/pdficona.gif" /></div>Crea PDF preventivo</div>

    <asp:HiddenField ID="HIspesemilconsu" runat="server" Value="0" />
    <asp:HiddenField ID="HIspeseascconsu" runat="server" Value="0"/>
    <asp:HiddenField ID="HIspeserisconsu" runat="server" Value="0"/>
    <asp:HiddenField ID="HIspesh2oconsu" runat="server" Value="0"/>
    </form>
    <script type="text/javascript" >
        $("#<%= TXspesemil.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXspeseasc.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXspeseris.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXspesh2o.ClientID %>").maskMoney({ allowZero: true, allowEmpty: true });
        $("#<%= TXspesemil.ClientID %>").keypress(function () { $(this).css('background-color', '#FF0000'); });
        $("#<%= TXspeseasc.ClientID %>").keypress(function () { $(this).css('background-color', '#FF0000'); });
        $("#<%= TXspeseris.ClientID %>").keypress(function () { $(this).css('background-color', '#FF0000'); });
        $("#<%= TXspesh2o.ClientID %>").keypress(function () { $(this).css('background-color', '#FF0000'); });

    </script>
</body>
</html>
