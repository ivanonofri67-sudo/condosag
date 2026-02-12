<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IFopzioni1.aspx.cs" Inherits="IFopzioni1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >
    $(document).ready(function () {


    });



</script>

<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="Content/bootstrap.css" rel="stylesheet" />
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="LBtitolo" style="position:absolute; left: 0px; top: 5px; font-weight: bold; font-size: 12px;" runat="server">Utente</div>
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 30px">UserId</div>
        <div style="position:absolute;left: 80px; top: 30px"><asp:TextBox ID="TXLoguserid" runat="server" Text=""  MaxLength="128" Width="230px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 55px">Password</div>
        <div style="position:absolute;left: 80px; top: 55px"><asp:TextBox ID="TXLogpassword" runat="server" Text=""  MaxLength="50" Width="230px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 80px">Data reg.</div>
        <div style="position:absolute;left: 80px; top: 80px"><asp:Label id="LbLogdatareg" Text='' Runat="server"/></div>
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 105px">E-mail</div>
        <div style="position:absolute;left: 80px; top: 105px"><asp:TextBox ID="TXLogemail" runat="server" Text=""  MaxLength="256" Width="230px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 130px">Conn.Condo.</div>
        <div style="position:absolute;left: 100px; top: 130px"><asp:DropDownList ID="CBLogCondoConn" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="150px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 155px">SkinTB</div>
        <div style="position:absolute;left: 80px; top: 155px"><asp:DropDownList ID="CBLogCondoSkinTB" runat="server" DataTextField="VALresti" DataValueField="IDresti" BackColor="#CCCCCC" Width="200px" CssClass="CBbase"></asp:DropDownList></div>
        <div style="position:absolute; padding-left: 10px; left: 0px; top: 180px">Role</div>
        <div style="position:absolute;left: 80px; top: 180px"><asp:TextBox ID="TXLogCondoRole" runat="server" Text=""  MaxLength="3" Width="50px" CssClass="textbox"></asp:TextBox></div>
        <div style="position:absolute; padding-left: 10px; left: 210px; top: 180px">Blocco</div>
        <div style="position:absolute;left: 290px; top: 180px"><asp:CheckBox ID="CHLogCondoblocco" runat="server" /></div>
        <div style="position:absolute; left: 190px; top: 210px"><asp:Button ID="BTsalva" onclick="SubmitBtn_Click" usesubmitbehavior="false" runat="server" Text="Salva" /></div>

    </div>
    </form>
</body>
</html>
