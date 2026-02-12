<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondorelmovimanuali.aspx.cs" Inherits="IFcondorelmovimanuali" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script src="Scripts/autoNumeric.js"></script>
<script type="text/javascript" >
    var trsel = "";
    var col1Items = [];
    var col2Items = [];
    var col3Items = [];
    var col4Items = [];
    var col5Items = [];
    var col6Items = [];
    
    $(document).ready(function () {
        
        //alert('HIcol1Items' + $("#HIcol1Items").val());
        array_releve();
        $("input.decimale").autoNumeric('init');
        $("input.intero").autoNumeric('init', { mDec: 0 });
        
        $("#dialog").hide();
    });
    function array_releve() {
        
        if ($("#HIcol1Items", window.parent.document).val().trim() != "") {

            $("#HIcol1Items").val($("#HIcol1Items", window.parent.document).val());
            $("#HIcol2Items").val($("#HIcol2Items", window.parent.document).val());
            $("#HIcol3Items").val($("#HIcol3Items", window.parent.document).val());
            $("#HIcol4Items").val($("#HIcol4Items", window.parent.document).val());
            $("#HIcol5Items").val($("#HIcol5Items", window.parent.document).val());
            $("#HIcol6Items").val($("#HIcol6Items", window.parent.document).val());
            col1Items = $("#HIcol1Items", window.parent.document).val().split(",")
            col2Items = $("#HIcol2Items", window.parent.document).val().split(",")
            col3Items = $("#HIcol3Items", window.parent.document).val().split(",")
            col4Items = $("#HIcol4Items", window.parent.document).val().split(",")
            col5Items = $("#HIcol5Items", window.parent.document).val().split(",")
            col6Items = $("#HIcol6Items", window.parent.document).val().split(",")
            iar = 0;
            $("#tb").contents().find("tr").each(function (i) {
                alert("-" + col1Items[iar] + "-");
                if (i != 0) {
                    $(this).find("input").val(col1Items[iar]);
                    $(this).find("input").eq(1).val(col2Items[iar]);
                    $(this).find("input").eq(2).val(col3Items[iar]);
                    $(this).find("input").eq(3).val(col4Items[iar]);
                    $(this).find("input").eq(3).val(col5Items[iar]);
                    $(this).find("input").eq(4).val(col6Items[iar]);
                }
                iar += 1;
            });
        };











    };
    function trdiv_change(id) {
        if (trsel != "")
        {
            $('#ris' + trsel).html($('#risedit' + trsel).find("input").val());
            $('#mc' + trsel).html($('#mcedit' + trsel).find("input").val());
            $('#ris' + trsel).css('display', 'block');
            $('#mc' + trsel).css('display', 'block');
            $('#risedit' + trsel).css('display', 'none');
            $('#mcedit' + trsel).css('display', 'none');
        }

        trsel = id;
        $('#ris' + trsel).css('display', 'none');
        $('#mc' + trsel).css('display', 'none');
        $('#risedit' + trsel).css('display', 'block');
        $('#mcedit' + trsel).css('display', 'block');
    };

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
        <div id="LBtitolo" style="position:absolute; left: 0px; top: 5px; font-weight: bold; font-size: 12px;" runat="server">Condominio</div>
        <div id="LBnomecondo" style="position:absolute; left: 0px; top: 30px; color: #0000FF; font-size: 12px; font-weight: bolder;" runat="server">Condominio</div>
        <div style="position:absolute; left: 0px; top: 60px; width:150px;" runat="server">Tipo ripartizione</div>
        <div style="position:absolute; left: 100px; top: 60px; width:150px;" runat="server"><asp:DropDownList ID="CBidunita" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="360px" CssClass="CBbase" AutoPostBack="True" OnSelectedIndexChanged="CBidunita_SelectedIndexChanged"></asp:DropDownList></div>
        <div style="position:absolute; left: 0px; top: 90px; width:460px;">
                    <asp:Repeater runat="server" ID="DGrelmovispeciali">
                    <HeaderTemplate>
                        <table id="tb" cellpadding="3" cellspacing="0" border="1" width="100%" style="border-color: #999999">
                        <tr style="line-height: 11px; background-image: url('image/sfotastih20.gif'); background-repeat: repeat-x">
                            <td style="text-align: center; width: 330px">Soggetto</td>
                            <td style="text-align: center; width: 70px; <%=divwin%>">Quota</td>
                            <td style="text-align: center; width: 60px">MC</td>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="relvis<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>" class="gridaav" style="cursor: pointer;" onclick="trdiv_change('<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>');">
                            <td style="width: 330px" ><%# DataBinder.Eval(Container.DataItem, "condostrucodpala") + "/" + DataBinder.Eval(Container.DataItem, "condostrucodscala") + DataBinder.Eval(Container.DataItem, "unitasubalte") +DataBinder.Eval(Container.DataItem, "soggettidenome")%><input type="text" class="textbox" style="display: none;" value="<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>" /><input type="text" class="textbox" style="display: none;" value="<%# DataBinder.Eval(Container.DataItem, "soggettidenome")%>" /></td>
                            <td style="width: 70px; <%=divwin%>; text-align: right;"><div id="ris<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>"><%# Convert.ToSingle(DataBinder.Eval(Container.DataItem, "relmoviriscalda")) %></div><div id="risedit<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>" style="display: none"><input type="text" class="textbox decimale" style="width: 62px" value="<%# DataBinder.Eval(Container.DataItem, "relmoviriscalda")%>" /></div></td>
                            <td style="width: 60px; text-align: right;"><div id="mc<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>"><%# DataBinder.Eval(Container.DataItem, "relmoviriscamc")%></div><div id="mcedit<%# DataBinder.Eval(Container.DataItem, "idunitarel")%>" style="display: none"><input type="text" class="textbox intero" style="width: 52px" value="<%# DataBinder.Eval(Container.DataItem, "relmoviriscamc")%>"/><input type="text" style="display: none;" value="<%# DataBinder.Eval(Container.DataItem, "idunita")%>" /></div></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                    </asp:Repeater>
        </div>
    </div>
    <input id="HIidcondominio" runat="server" type="text" style="display: none" />
    <input id="HIcondominio" runat="server" type="text" style="display: none" />
    <input id="HIvrelmovi" runat="server" type="text" style="display: none" />
    <input id="HIidmovimenti" runat="server" type="text" style="display: none" />
    <input id="Hitotrighe" runat="server" type="text" style="display: none" />

    <input id="HIcol1Items" runat="server" type="text" style="display: none" />
    <input id="HIcol2Items" runat="server" type="text" style="display: none" />
    <input id="HIcol3Items" runat="server" type="text" style="display: none" />
    <input id="HIcol4Items" runat="server" type="text" style="display: none" />
    <input id="HIcol5Items" runat="server" type="text" style="display: none" />
    <input id="HIcol6Items" runat="server" type="text" style="display: none" />

    <input id="HIreturnCB" runat="server" type="text" style="display: none" />
    </form>
</body>
</html>
