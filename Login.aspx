<%@ Page Title="Accesso" Language="C#" MasterPageFile="Site.Master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Accesso_Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <script src="Scripts/jquery-1.10.2.js"></script>
    <script src="Scripts/jquery.tools.min.js"></script>
    <link href="Content/login.css" rel="stylesheet" />
    <table style="width: 100%;">
        <tr style="height: 600px">
            <td style="vertical-align: top">
                <div id="divpresentazione">
                    <div id="vista1" class="vista" style="display: block;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Gestione Multi Condomini<br />
                                ~ Esercizi a data flessibile<br />
                                ~ Gestione Conti e Fondi<br />
                                ~ Dati catastali e Assicurativi<br />
                            </div>
                         </div>
                        <div id="vistasub1" class="vistasub" onclick="expandvista(1);"><img src="image/condoprev1.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista2" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Monitoraggio singole Unità condominiali<br />
                                ~ Subentri Soggetti<br />

                            </div>
                         </div>
                        <div id="vistasub2" class="vistasub" onclick="expandvista(2);"><img src="image/condoprev2.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista3" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Movimenti gestione<br />
                                ~ Movimenti personali<br />
                                ~ Versamenti condomini<br />
                                ~ Giroconti Conti/Fondi<br />

                            </div>
                         </div>
                        <div id="vistasub3" class="vistasub" onclick="expandvista(3);"><img src="image/condoprev3.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista4" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Riepilogo consuntivo<br />
                            </div>
                         </div>
                        <div id="vistasub4" class="vistasub" onclick="expandvista(4);"><img src="image/condoprev4.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista5" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Rendiconto Consuntivo<br />
                            </div>
                         </div>
                        <div id="vistasub5" class="vistasub" onclick="expandvista(5);"><img src="image/condoprev5.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista6" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Preventivo prossimo esercizio<br />
                                ~ Rate prossimo esercizio<br />
                            </div>
                         </div>
                        <div id="vistasub6" class="vistasub" onclick="expandvista(6);"><img src="image/condoprev6.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista7" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Documenti in Formato PDF<br />
                            </div>
                         </div>
                        <div id="vistasub7" class="vistasub" onclick="expandvista(7);"><img src="image/condoprev7.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista8" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Documenti in Formato PDF<br />
                            </div>
                         </div>
                        <div id="vistasub8" class="vistasub" onclick="expandvista(8);"><img src="image/condoprev8.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista9" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Documenti in Formato PDF<br />
                            </div>
                         </div>
                        <div id="vistasub9" class="vistasub" onclick="expandvista(9);"><img src="image/condoprev9.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista10" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Archivio Soggetti condomini<br />
                            </div>
                         </div>
                        <div id="vistasub10" class="vistasub" onclick="expandvista(10);"><img src="image/condoprev10.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista11" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Archivio Fornitori<br />
                            </div>
                         </div>
                        <div id="vistasub11" class="vistasub" onclick="expandvista(11);"><img src="image/condoprev11.jpg" style="width: 100%;" /></div>
                    </div>
                    <div id="vista12" class="vista" style="display: none;">
                        <div class="vistabis">
                            <div class="vistabissub">
                                ~ Inserimento a finestre Modulari<br />
                            </div>
                         </div>
                        <div id="vistasub12" class="vistasub" onclick="expandvista(12);"><img src="image/condoprev12.jpg" style="width: 100%;" /></div>
                    </div>
                </div>
                    
       




            </td>
            <td style=" width: 300px; vertical-align: top">
                <div style=" width: 270px;">
                <div style="background-image: url('image/homeombrasx.gif'); background-repeat: repeat-y; width: 10px; height: 400px; float: left;"></div>
                <div style=" height: 400px; background-color: #ECECEC; width: 250px; float: left;">
                    
                    <div style="font-size: large; width: 250px; text-align: center; height: 40px;">Accesso Area riservata</div>
                    <div style="width: 100px; height: 20px; float:left;"><asp:Label runat="server" AssociatedControlID="CondoSagUserName" CssClass="col-md-2 control-label">Utente</asp:Label></div>
                    <div style="width: 100px; height: 20px; float:left;"><asp:Label runat="server" ID="errorutente" ForeColor="Red" Visible="False"> - Errore utente</asp:Label></div>
                    <div style="width: 250px; height: 60px;">
                        <asp:TextBox runat="server" ID="CondoSagUserName" CssClass="form-control" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="CondoSagUserName" CssClass="text-danger" ErrorMessage="Il campo Nome utente è obbligatorio." />
                    </div>
                    <div style="width: 100px; height: 20px; float:left;"><asp:Label runat="server" AssociatedControlID="CondoSagPassword" CssClass="col-md-2 control-label">Password</asp:Label></div>
                    <div style="width: 100px; height: 20px; float:left;"><asp:Label runat="server" ID="errorpassword" ForeColor="Red" Visible="False"> - Errore password</asp:Label></div>
                    <div style="width: 250px; height: 60px;">
                        <asp:TextBox runat="server" ID="CondoSagPassword" TextMode="Password" CssClass="form-control" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="CondoSagPassword" CssClass="text-danger" ErrorMessage="Il campo Password è obbligatorio." />
                    </div>
                    <div class="checkbox">
                        <asp:CheckBox runat="server" ID="CondoSagRememberMe" />
                        <asp:Label runat="server" AssociatedControlID="CondoSagRememberMe">Memorizza account</asp:Label>
                    </div>
                    <div style="width: 250px; height: 20px; text-align: right;">
                        <asp:Button runat="server" OnClick="LogIn" Text="Accedi" CssClass="btn btn-default" />
                    </div>
                </div>
                <div style="background-image: url('image/homeombradx.gif'); background-repeat: repeat-y; width: 10px; height: 400px; float: left;"></div>
                <div style="background-image: url('image/homeombradwsx.gif'); background-repeat: no-repeat;  width: 10px; height: 15px; float: left;"></div>
                <div style="background-image: url('image/homeombradwce.gif'); background-repeat: repeat-x;  width: 250px; height: 15px; float: left;"></div>
                <div style="background-image: url('image/homeombradwdx.gif'); background-repeat: no-repeat;  width: 10px; height: 15px; float: left;"></div>
                </div>
            </td>

        </tr>
    </table>
    <script type="text/javascript" >
        vistitt=0;
        //alert($("#scroll").scrollable().getSize())
        var delay = setInterval('sccrr()', 5000);

        function sccrr() {
            $("#vista" + vistitt).fadeOut("slow");
            if (vistitt == 12) { vistitt = 1; } else { vistitt += 1;}
            $("#vista" + vistitt).fadeIn("slow");
        };
        
        function expandvista(itt) {
            //alert($("#vistasub" + itt).css("width") + "-" + $("#vistasub" + itt).css("height"));
            if ($("#vistasub" + itt).css("width") == "298px")
            {
                $("#vistasub" + itt).animate({
                    width: "+=300",
                    height: "+=300"
                })
                clearInterval(delay);
            } else {
                $("#vistasub" + itt).animate({
                    width: "-=296",
                    height: "-=296"
                })
                delay = setInterval('sccrr()', 5000);
            }

        };
    </script>
</asp:Content>