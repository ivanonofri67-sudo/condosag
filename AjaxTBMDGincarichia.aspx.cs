using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;


public partial class AjaxTBMDGincarichia : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["SAGcookCondoConn"] != null)
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[("" + Server.HtmlEncode(Request.Cookies["SAGcookCondoConn"].Value)).Trim()].ConnectionString);
            SkinTB = ("" + Server.HtmlEncode(Request.Cookies["SAGcookCondoSkinTB"].Value)).Trim();
        }
        else
        {
            Response.Redirect("Login.aspx");
        }
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        DGincarichi_bind();
    }
    protected void DGincarichi_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "incarichi.IDincarichi, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "tipoincarichi.tipoincarichi, cnd" + SkinTB + "incarichi.incanote FROM cnd" + SkinTB + "incarichi LEFT OUTER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "incarichi.IDsoggetti = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN cnd" + SkinTB + "tipoincarichi ON cnd" + SkinTB + "incarichi.IDtipoinca = cnd" + SkinTB + "tipoincarichi.IDtipoincarichi WHERE (cnd" + SkinTB + "incarichi.Idcondoincarichi = " + idcondominio + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGincarichi.DataSource = drd;
        DGincarichi.DataBind();



        conn.Close();

    }
    protected void DGincarichi_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGincarichi1")).Text = DataBinder.Eval(e.Item.DataItem, "soggettidenome").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGincarichi2")).Text = DataBinder.Eval(e.Item.DataItem, "tipoincarichi").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGincarichi3")).Text = DataBinder.Eval(e.Item.DataItem, "incanote").ToString().Trim();
        }
    }
}