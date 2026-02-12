using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;



public partial class AjaxTBMDGassicura : System.Web.UI.Page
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
        DGassicura_bind();
    }
    protected void DGassicura_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "polizzaass.IDpolizzaass, cnd" + SkinTB + "forni.forniragsoc, cnd" + SkinTB + "polizzaass.polizzanum, cnd" + SkinTB + "polizzaass.polizzascadpremio, cnd" + SkinTB + "polizzaass.polizzascad, cnd" + SkinTB + "polizzaass.polizzanote FROM cnd" + SkinTB + "polizzaass LEFT OUTER JOIN cnd" + SkinTB + "forni ON cnd" + SkinTB + "polizzaass.IDforni = cnd" + SkinTB + "forni.idforni WHERE (cnd" + SkinTB + "polizzaass.idcondopolizza = " + idcondominio + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGassicura.DataSource = drd;
        DGassicura.DataBind();


        if (!drd.HasRows)
        {
            BTassicuraedit.Visible = false;
            BTassicuradel.Visible = false;
        }
        else
        {
            BTassicuraedit.Visible = true;
            BTassicuradel.Visible = true;
        }
        conn.Close();

    }
    protected void DGassicura_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGassicura1")).Text = DataBinder.Eval(e.Item.DataItem, "forniragsoc").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGassicura2")).Text = DataBinder.Eval(e.Item.DataItem, "polizzanum").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGassicura3")).Text = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "polizzascadpremio")).ToShortDateString();
            ((Label)e.Item.FindControl("LbDGassicura4")).Text = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "polizzascad")).ToShortDateString();
            ((Label)e.Item.FindControl("LbDGassicura5")).Text = DataBinder.Eval(e.Item.DataItem, "polizzanote").ToString().Trim();
        }
    }
}