using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

public partial class AjaxTBMcondostruttura : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn ;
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
        DGcondostruttura_bind();
    }
    protected void DGcondostruttura_bind()
    {
        //DGcondostruttura.Rows.Clear();
        string queryString = "";
        queryString = "SELECT IDcondostruttura, IDcondominio, IDcondostrutturasub, condostrucodpala, condostrucodscala, condostruindi, condostrudescri, iddaticatasto FROM cnd" + SkinTB + "condostruttura WHERE (idcondominio = " + idcondominio + ") ORDER BY condostrucodpala, condostrucodscala ";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGcondostruttura.DataSource = drd;
        DGcondostruttura.DataBind();


        if (!drd.HasRows)
        {
            BTcondostruedit.Visible = false;
            BTcondostrudel.Visible = false;
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#esclstru').css('display','block');", true);

        }
        else
        {
            BTcondostruedit.Visible = true;
            BTcondostrudel.Visible = true;
        }
        conn.Close();

    }
    protected void DGcondostruttura_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            //someBool ? "true" : "false"
            //Label Lbtextcod = (Label)e.Item.FindControl("Lbtextcod");
            if (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "IDcondostrutturasub").ToString()) == 0)
            {
                ((Label)e.Item.FindControl("Lbtextcod")).Text = "Palaz." + DataBinder.Eval(e.Item.DataItem, "condostrucodpala").ToString();
            }
            else
            {
                ((Label)e.Item.FindControl("Lbtextcod")).Text = "   Sub." + DataBinder.Eval(e.Item.DataItem, "condostrucodscala").ToString();
            }
            ((Label)e.Item.FindControl("Lbcondostruindi")).Text = DataBinder.Eval(e.Item.DataItem, "condostruindi").ToString();
        }
    }
}