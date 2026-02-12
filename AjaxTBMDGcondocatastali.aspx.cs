using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;


public partial class AjaxTBMDGcondocatastali : System.Web.UI.Page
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
        DGcondocatastali_bind();
    }
    protected void DGcondocatastali_bind()
    {
        //DGcondostruttura.Rows.Clear();
        string queryString = "";
        queryString = "SELECT IDdaticatasto, idcondominio, catatipodoma, catacomunecod, catatipo, cataparte, catacomune, catafoglio, cataparticella, catapartitipo, catasubalte, catadomdata, catadomnum, catadomprov, catanote FROM cnd" + SkinTB + "daticatasto WHERE (idcondominio = " + idcondominio + ") ";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGcondocatastali.DataSource = drd;
        DGcondocatastali.DataBind();


        if (!drd.HasRows)
        {
            BTcondocatastiedit.Visible = false;
            BTcondocatastidel.Visible = false;
        }
        else
        {
            BTcondocatastiedit.Visible = true;
            BTcondocatastidel.Visible = true;
        }
        conn.Close();

    }
    protected void DGcondocatastali_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            if (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "catatipodoma").ToString()) == 1)
            {
                ((Label)e.Item.FindControl("LbDGcondocatastali1")).Text = "" + DataBinder.Eval(e.Item.DataItem, "catacomunecod").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "catatipo").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "cataparte").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "catacomune").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "catafoglio").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "cataparticella").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "catasubalte").ToString();
            }
            else
            {
                ((Label)e.Item.FindControl("LbDGcondocatastali1")).Text = "   Sub." + DataBinder.Eval(e.Item.DataItem, "catadomdata").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "catadomnum").ToString() + " - " + DataBinder.Eval(e.Item.DataItem, "catadomprov").ToString();
            }
            ((Label)e.Item.FindControl("LbDGcondocatastali2")).Text = DataBinder.Eval(e.Item.DataItem, "catanote").ToString();
        }
    }
}