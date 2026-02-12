using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;

public partial class AjaxTBMfornitori : System.Web.UI.Page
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
        DGfornitori_bind();
    }
    protected void DGfornitori_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "forni.idforni, cnd" + SkinTB + "forni.forniragsoc, cnd" + SkinTB + "forni.fornitel1, cnd" + SkinTB + "forniattivita.fornigruppo, cnd" + SkinTB + "forniattivita.forniattivita FROM cnd" + SkinTB + "forni LEFT OUTER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "forni.idattivita = cnd" + SkinTB + "forniattivita.idattivita ORDER BY cnd" + SkinTB + "forni.forniragsoc";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();

        DGfornitori.DataSource = drd;
        DGfornitori.DataBind();


        if (!drd.HasRows)
        {
            BTfornitoriEdit.Visible = false;
            BTfornitoriDel.Visible = false;
        }
        else
        {
            BTfornitoriEdit.Visible = true;
            BTfornitoriDel.Visible = true;
        }
        conn.Close();

    }
    protected void DGfornitori_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            string vrelaunita = "* Non definito";
            if (DataBinder.Eval(e.Item.DataItem, "fornigruppo").ToString() == "1") { vrelaunita = "Spese generali proprietà : "; };
            if (DataBinder.Eval(e.Item.DataItem, "fornigruppo").ToString() == "2") { vrelaunita = "Spese generali conduttori : "; };
            if (DataBinder.Eval(e.Item.DataItem, "fornigruppo").ToString() == "3") { vrelaunita = "Spese acqua potabile : "; };
            if (DataBinder.Eval(e.Item.DataItem, "fornigruppo").ToString() == "4") { vrelaunita = "Spese riscaldamento : "; };
            if (DataBinder.Eval(e.Item.DataItem, "fornigruppo").ToString() == "5") { vrelaunita = "Spese ascensore : "; };
            if (DataBinder.Eval(e.Item.DataItem, "fornigruppo").ToString() == "6") { vrelaunita = "Spese varie: "; };
            if (vrelaunita != "* Non definito")
            {
                vrelaunita += DataBinder.Eval(e.Item.DataItem, "forniattivita").ToString().Trim();
            }
            ((Label)e.Item.FindControl("LbDGfornitori1")).Text = DataBinder.Eval(e.Item.DataItem, "forniragsoc").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGfornitori2")).Text = DataBinder.Eval(e.Item.DataItem, "fornitel1").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGfornitori3")).Text = vrelaunita;

        }
    }
}