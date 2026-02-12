using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class AjaxTBMDGrisorse : System.Web.UI.Page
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
        DGrisorse_bind();
    }
    protected void DGrisorse_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "risorsa.idrisorsa, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "risorsa.risorsalimite, cnd" + SkinTB + "risorsa.risorsaldoinizio, cnd" + SkinTB + "risorsa.risorsanote, cnd" + SkinTB + "risorsa.risorsapredef, ISNULL(derivedtbl_1.Totmovi, 0) AS Totmovi FROM cnd" + SkinTB + "risorsa LEFT OUTER JOIN (SELECT risorsa_1.idrisorsa, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS Totmovi FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "risorsa AS risorsa_1 ON cnd" + SkinTB + "movimenti.idrisorsa = risorsa_1.idrisorsa GROUP BY risorsa_1.idrisorsa) AS derivedtbl_1 ON cnd" + SkinTB + "risorsa.idrisorsa = derivedtbl_1.idrisorsa WHERE (cnd" + SkinTB + "risorsa.idcondominio = " + idcondominio + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGrisorse.DataSource = drd;
        DGrisorse.DataBind();


        if (!drd.HasRows)
        {
            BTrisorseedit.Visible = false;
            BTrisorsedel.Visible = false;
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#esclris').css('display','block');", true);

        }
        else
        {
            BTrisorseedit.Visible = true;
            BTrisorsedel.Visible = true;
        }
        conn.Close();

    }
    protected void DGrisorse_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGrisorse1")).Text = DataBinder.Eval(e.Item.DataItem, "risorsanome").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGrisorse2")).Text = DataBinder.Eval(e.Item.DataItem, "risorsatipo").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGrisorse3")).Text = DataBinder.Eval(e.Item.DataItem, "risorsapredef").ToString().Trim();
            decimal vLbDGrisorse4 = Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "Totmovi").ToString()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "risorsaldoinizio").ToString());
            //((Label)e.Item.FindControl("LbDGrisorse4")).Text = Tx_formatt_leave((Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "Totmovi").ToString()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "risorsaldoinizio").ToString())).ToString());
            ((Label)e.Item.FindControl("LbDGrisorse4")).Text = Tx_formatt_leave(vLbDGrisorse4.ToString());
            if (vLbDGrisorse4<0)
            {
                ((Label)e.Item.FindControl("LbDGrisorse4")).ForeColor = System.Drawing.Color.Red;
            }
        }
    }
    public bool IsNumeric(string numero)
    {
        try
        {
            Int32.Parse(numero);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
    private string Tx_formatt_leave(string e)
    {
        if (e.Trim() == "") { e = "0.00"; };
        decimal value = Convert.ToDecimal(e.Replace(".", ","));
        if (value == 0)
        {
            return "0.00";
        }
        else
        {
            return value.ToString("0,0.00", CultureInfo.InvariantCulture);
        }
    }
}
