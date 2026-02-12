<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFcondounitaedit.aspx.cs" Inherits="IFcondounitaedit" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script type="text/javascript" >
    $(document).ready(function () {
        $("#dialog").hide();
        

    });
    function Divoscure(bol) {
        if (bol) {
            $("#DivOscure").css("display", "block");
        } else {
            $("#DivOscure").css("display", "none");
        }

    };
    function dialogbox_open(titolo, locat, win, hei, funesc1) {
        //Divoscure(true);
        //$('#dialogbox').show();
        //alert(locat);
        
        $('#dialog').dialog({
            width: win,
            height: hei,
            title: titolo,
            close: function (event, ui) {
                //alert($("#Ifbasedialog").contents().find("#HIreturnCB").val());
                $("#<%= HIreturnCB.ClientID %>").val($("#Ifbasedialog").contents().find("#HIreturnCB").val())
           
                
                Ifbasedialog.location.href = "IFnull.html";
                Divoscure(false);
                //CBforni_refresh($("#CBforni").val());
                //location.reload();
                <%= PostBackStr %>

                
            },
            open: function (event, ui) { Ifbasedialog.location.href = locat }
        });

    };
    function BTsoggetti_click(ope)
    {
        if (ope == "BTaddidsoggetti")
        {
            dialogbox_open('Gestione soggetti', 'IFcondosoggettiedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idsoggetti=0&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 580, 600, '');
        }

        if (ope == "BTeditidsoggetti")
        {
            dialogbox_open('Gestione soggetti', 'IFcondosoggettiedit.aspx?idcondominio=' + $('#<%= HIidcondominio.ClientID %>').val() + '&idsoggetti=' + $('#CBidsoggetti').val() + '&condominio=' + $('#<%= HIcondominio.ClientID %>').val(), 580, 600, '');
        }
    }


</script>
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
        <div style="position:absolute; left: 0px; top: 55px; width:150px;" runat="server">Tipo</div>
        <div style="position:absolute;left: 120px; top: 55px"><asp:DropDownList ID="CBidunitatipo" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="320px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="BTidunitatipo" onclick="Divoscure(true); BTidunitatipo_click('BTidunitatipo');" runat="server" style="left: 445px; top: 53px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>

        <div id="LBcondostrucodpala" style="position:absolute; left: 0px; top: 80px; width:150px;" runat="server">Palazzina</div>
        <div id="LBcondostrucodpala2" style="position:absolute; left: 0px; top: 80px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Palazzina</div>
        <div style="position:absolute;left: 120px; top: 80px"><asp:DropDownList ID="CBcondostrucodpala" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="350px" CssClass="CBbase" AutoPostBack="True" OnSelectedIndexChanged="CBcondostrucodpala_SelectedIndexChanged"></asp:DropDownList></div>
        <div id="LBcondostrucodscala" style="position:absolute; left: 0px; top: 105px; width:150px;" runat="server">Scala/Guppo</div>
        <div id="LBcondostrucodscala2" style="position:absolute; left: 0px; top: 105px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Scala/Guppo</div>
        <div style="position:absolute;left: 120px; top: 105px"><asp:DropDownList ID="CBcondostrucodscala" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="350px" CssClass="CBbase" AutoPostBack="True" OnSelectedIndexChanged="CBcondostrucodscala_SelectedIndexChanged"></asp:DropDownList></div>
        <div id="LBunitasubalte" style="position:absolute; left: 0px; top: 130px; width:150px;" runat="server">Subalterno</div>
        <div id="LBunitasubalte2" style="position:absolute; left: 0px; top: 130px; width:150px; display: none; color: #FF0000; font-weight: bold;" runat="server">Subalterno</div>
        <div style="position:absolute;left: 120px; top: 130px"><asp:TextBox ID="TXunitasubalte" runat="server" Text=""  MaxLength="9" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute;left: 230px; top: 130px"><asp:TextBox ID="TXunitasubalteex" runat="server" Text=""  MaxLength="1" Width="20px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 270px; top: 130px; width:150px;" runat="server">Millesimi condominio</div>
        <div style="position:absolute;left: 390px; top: 130px"><asp:TextBox ID="TXmillecondo" runat="server" Text=""  MaxLength="9" Width="80px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 155px; width:150px;" runat="server">Interno</div>
        <div style="position:absolute;left: 120px; top: 155px"><asp:TextBox ID="TXunitainterno" runat="server" Text=""  MaxLength="9" Width="100px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute;left: 230px; top: 155px"><asp:TextBox ID="TXunitainternoex" runat="server" Text=""  MaxLength="1" Width="20px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 270px; top: 155px; width:150px;" runat="server">Millesimi Ascensore</div>
        <div style="position:absolute;left: 390px; top: 155px"><asp:TextBox ID="TXmilleasce" runat="server" Text=""  MaxLength="9" Width="80px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 0px; top: 180px; width:150px;" runat="server">Piano</div>
        <div style="position:absolute;left: 120px; top: 180px"><asp:TextBox ID="TXunitapiano" runat="server" Text=""  MaxLength="5" Width="50px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 180px; top: 180px; width:150px;" runat="server">Attrib.movimenti</div>
        <div style="position:absolute;left: 280px; top: 180px"><asp:DropDownList ID="CBattmovi" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="190px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; left: 0px; top: 205px; width:150px;" runat="server">Catasto Condominio</div>
        <div style="position:absolute;left: 120px; top: 205px"><asp:DropDownList ID="CBiddaticatasto" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="320px" CssClass="CBbase"></asp:DropDownList></div>
        <div id="BTiddaticatasto" onclick="Divoscure(true); BTiddaticatasto_click('BTiddaticatasto');" runat="server" style="left: 445px; top: 203px; width: 25px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div></div>
        <div style="position:absolute; left: 0px; top: 230px; width:150px;" runat="server">Subalterni accorpati</div>
        <div style="position:absolute;left: 120px; top: 230px"><asp:TextBox ID="TXunitasubaccopp" runat="server" Text=""  MaxLength="50" Width="350px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; left: 5px; top: 255px; width:150px;" runat="server">Note</div>
        <div style="position:absolute;left: 120px; top: 255px"><asp:TextBox ID="TXunitanote" runat="server" Width="350px" TextMode="MultiLine" Height="110px" Wrap="False"></asp:TextBox></div>
        <div style="position:absolute; left: 400px; top: 385px"><asp:Button ID="BTsalva" onclick="SubmitBtn_Click" usesubmitbehavior="false" runat="server" Text="Salva" /></div>


    </div>
    <div id="DivOscure" style="background-color: #C0C0C0;-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';filter: alpha(opacity=50); opacity: 0.5; position:absolute; top:0px; left:0px; width: 100%; height:100%; display:none;"></div>
    <div id="dialog" title="Basic dialog" >
        <div id="divbasedialog" style="width: 100%; height: 100%;">
            <iframe id="Ifbasedialog" name="Ifbasedialog" runat="server" width="100%" height="100%" src="IFnull.html" marginwidth="1" marginheight="1" align="top" border="1" frameborder="0" scrolling="no"></iframe>
        </div>
    </div>
    <input id="HIidcondominio" runat="server" type="text" style="display: none" />
    <input id="HIcondominio" runat="server" type="text" style="display: none" />
    <input id="HIreturnCB" runat="server" type="text" style="display: none" />
    
    </form>
</body>
</html>
