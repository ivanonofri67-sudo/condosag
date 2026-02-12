using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class control : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LBcontrol.Text = "calcolo..."+ Request.QueryString["pagereload"];
        if (("" + Request.QueryString["logout"]).Trim() != "y")
        {
            if (("0" + Request.QueryString["idcondominio"]).Trim()!="0")
            {
                Response.Cookies["SAGcookidcondominio"].Value = Convert.ToInt32("0" + Request.QueryString["idcondominio"]).ToString();
                Response.Cookies["SAGcookidesercizio"].Value = Convert.ToInt32("0" + Request.QueryString["idesercizio"]).ToString();
                Response.Cookies["SAGcookcondominio"].Value = ("" + Request.QueryString["condominio"]).Trim();
                //Session["idcondominio"] = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
                //Session["idesercizio"] = Convert.ToInt32("0" + Request.QueryString["idesercizio"]);
                //Session["condominio"] = ("" + Request.QueryString["condominio"]).Trim();
                //LBcontrol.Text = Session["condominio"].ToString();
            }
            Response.Clear();
            //string pagereload = "/" + Request.QueryString["pagereload"] + ".aspx";
            //string pagereload =  Request.QueryString["pagereload"] ;
            //Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.location = '"+ pagereload + "';</script>"));
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='./';", true);
        }
        else
        {
            Response.Cookies["SAGcookuserid"].Value = "";
            Response.Cookies["SAGcookmyguid"].Value = "";
            Response.Cookies["SAGcookCondoConn"].Value = "";
            Response.Cookies["SAGcookCondoSkinTB"].Value = "";
            Response.Cookies["SAGcookCondoRole"].Value = "";
            Response.Cookies["SAGcookidcondominio"].Value = "";
            Response.Cookies["SAGcookidesercizio"].Value = "";
            Response.Cookies["SAGcookcondominio"].Value = "";
            //Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.location = 'Login.aspx';</script>"));
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='Login.aspx';", true);
        }

    }
}