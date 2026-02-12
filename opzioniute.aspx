<%@ Page Language="C#" AutoEventWireup="true" CodeFile="opzioniute.aspx.cs" Inherits="opzioniute" %>

<!DOCTYPE html>

<link href="Scripts/UI/jquery-ui.css" rel="stylesheet" />
<link href="Scripts/UI/jquery-ui.theme.css" rel="stylesheet" />

<script src="Scripts/jquery-1.10.2.js"></script>
<script src="Scripts/UI/jquery-ui.js"></script>
<script src="Scripts/UI/jquery.ui.datepicker-it.js"></script>
<script src="Scripts/jquery.maskMoney.min.js"></script>
<script type="text/javascript" >
    var tabsel = "";
    var tabselM = "";
    var DGutentiSel = 0;
    $(document).ready(function () {
        $('#20or' + DGutentiSel).addClass('gridaavsel');


        var _URL = window.URL || window.webkitURL;
        $("#f_UploadImage").on('change', function () {

            $("#BTaggphoto").click(function () {
                var file, img;
                alert($('#f_UploadImage')[0].files[0]);
                if ((file = $("#f_UploadImage")[0].files[0])) {
                    img = new Image();
                    img.onload = function () {
                        alert('222');
                        sendFile(file);
                    };
                    img.onerror = function () {
                        alert("Not a valid file:" + file.type);
                    };
                    img.src = _URL.createObjectURL(file);
                }
            });
        });
    });
    function dialog_confirm(btnID)
    {
        if (btnID == 'BTnewskinTB_ok') { titolo = "Creazione nuova Skin Tabelle?"; $("#dialog-confirm").html("Confermi creazione nuova Skin Tabelle?"); };
        $("#dialog-confirm").dialog({
            resizable: false,
            height: 140,
            modal: true,
            title: titolo,
            buttons: {
                Ok: function () {
                    $(this).dialog("close");
                    if (btnID == 'BTnewskinTB_ok') { }
                    
                },
                Cancel: function () {
                    $(this).dialog("close");
                    
                }
            }
        });
    }
    function TABdiv_change(obj, objM) {
        $(tabsel).removeClass('TABdivsel');
        $(tabselM).css('display', 'none');
        tabsel = $(obj);
        tabselM = $(objM);
        $(tabsel).addClass('TABdivsel');
        $(tabselM).css('display', 'block');
    }

    function sendFile(file) {

        var formData = new FormData();
        formData.append('file', $('#f_UploadImage')[0].files[0]);
        $.ajax({
            type: 'post',
            url: 'fileUploader.ashx',
            data: formData,
            success: function (status) {
                if (status != 'error') {
                    var my_path = "image/logo/" + status;
                    $("#myUploadedImg").attr("src", my_path);
                }
            },
            processData: false,
            contentType: false,
            error: function () {
                alert("Errore Uload!");
            }
        });
    }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="Content/bootstrap.css" rel="stylesheet" />
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form2" runat="server" submitdisabledcontrols="True">
        <div style="position:absolute; width: 100%; height:100%; top:0px; border-width: 1px; border-color: #ffffff; border-style: solid; text-align: left;">
            <div id="TBMDGdatiutente" class="TABdivbase" style="width: 100%; height: 300px;">
            <div id="LBtitolo" style="position:absolute; left: 0px; top: 5px; font-weight: bold; font-size: 12px;" runat="server">Utente</div>
            <div style="position:absolute; padding-left: 10px; left: 0px; top: 30px">UserId</div>
            <div style="position:absolute;left: 80px; top: 30px"><asp:Label ID="TXLoguserid" runat="server" Text="Label"></asp:Label></div>
            <div style="position:absolute; padding-left: 10px; left: 0px; top: 55px">Password</div>
            <div style="position:absolute;left: 80px; top: 55px"><asp:TextBox ID="TXLogpassword" runat="server" Text=""  MaxLength="50" Width="230px" CssClass="textbox"></asp:TextBox></div>
            <div style="position:absolute; padding-left: 10px; left: 0px; top: 80px">Data reg.</div>
            <div style="position:absolute;left: 80px; top: 80px"><asp:Label id="LbLogdatareg" Text='' Runat="server"/></div>
            <div style="position:absolute; padding-left: 10px; left: 0px; top: 105px">E-mail</div>
            <div style="position:absolute;left: 80px; top: 105px"><asp:TextBox ID="TXLogemail" runat="server" Text=""  MaxLength="256" Width="230px" CssClass="textbox"></asp:TextBox></div>

            <div style="position:absolute; left: 190px; top: 210px"><asp:Button ID="BTsalva" onclick="SubmitBtn_Click" usesubmitbehavior="false" runat="server" Text="Salva" /></div>

            </div>


            <div id="TBMDGopzioni" class="TABdivbase" style="width: 100%; height: 300px;">
                <div style="position:absolute; left: 0px; top: 5px">Logo</div>
                <div style="position:absolute; left: 30px; top: 5px"><input type="file" class="upload"  id="f_UploadImage"></div>
                <div style="position:absolute; left: 240px; top: 5px"><input id="BTaggphoto" type="button" value="Aggiorna" /></div>  
                <div style="position:absolute; left: 30px; top: 35px">Attuale</div>
                <div style="position:absolute; left: 30px; top: 65px"><img id="myUploadedImg" alt="Photo" style="width:200px;" src="" runat="server" /></div>

            </div>
            <div id="TBDGdatiutente" class="TABdiv TABdivsel" onclick="TABdiv_change($(this), $('#TBMDGdatiutente'));">Dati utente</div>
            <div id="TBDGopzioni" class="TABdiv" onclick="TABdiv_change($(this), $('#TBMDGopzioni'));">Opzioni</div>
        </div>



    </form>
    <div id="DivOscure2" style="background-color: #C0C0C0;-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';filter: alpha(opacity=50); opacity: 0.5; position:absolute; top:0px; left:0px; width: 100%; height:100%; display:none;"></div>
        <div id="dialog-confirm" title="Empty the recycle bin?" style="display:none;">
    <p><span class="ui-icon ui-icon-alert" style="float:left; margin:0 7px 20px 0;"></span>These items will be permanently deleted and cannot be recovered. Are you sure?</p>
    </div>
        <script type="text/javascript" >
            tabsel = $('#TBDGdatiutente');
            tabselM = $('#TBMDGdatiutente');
            $('#TBMDGdatiutente').css('display', 'block');
        </script>
</body>
</html>
