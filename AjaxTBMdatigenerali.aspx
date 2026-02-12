<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AjaxTBMdatigenerali.aspx.cs" Inherits="AjaxTBMdatigenerali" %>


<body>
    <form id="formauto" runat="server">
<div style="position:absolute; padding-left: 10px; left: 0px; top: 5px">Unità</div>
<div style="position:absolute;left: 80px; top: 5px"><asp:TextBox ID="TXdescriunita" runat="server" Text="" Width="280px" CssClass="textbox" Enabled="False"></asp:TextBox></div>
<div id="BTunitaedit" onclick="Divoscure(true); BTunita_click('BTunitaedit');" runat="server" style="left: 370px; top: 5px; width: 70px;" class="BTimage"><div style="position: absolute;"><img src="image/edit.gif" /></div>Modifica</div>
<div style="position:absolute; left: 80px; top: 25px"><asp:Label id="LBdescriunita" Text='descrizione' Runat="server"/></div>
<div style="position:absolute; padding-left: 10px; left: 0px; top: 43px">Anagrafiche dell'unità</div>
<div style="border: 1px solid #808080; position:absolute; top:60px; width: 440px; left:5px; height:200px; overflow: auto;">
<asp:Repeater ID="TVunita" runat="server" > 
<ItemTemplate>
    <div class="<%# DataBinder.Eval(Container.DataItem, "Classe")%>" onclick=""><%# DataBinder.Eval(Container.DataItem, "Name")%></div>
</ItemTemplate>
</asp:Repeater>
</div>
<div id="BTunitaaddsoggetto" onclick="Divoscure(true); BTunita_click('BTunitaaddsoggetto');" runat="server" style="left: 5px; top: 265px; width: 120px;" class="BTimage"><div style="position: absolute;"><img src="image/add.gif" /></div>Subentra soggetto</div>
<div style="position:absolute; padding-left: 10px; left: 0px; top: 290px">Note :</div>
<div style="position:absolute; padding-left: 10px; left: 0px; top: 310px;"><asp:TextBox ID="TXunitanote" runat="server" Width="430px" TextMode="MultiLine" Height="180px" Wrap="False"></asp:TextBox></div>
</form>
</body>
