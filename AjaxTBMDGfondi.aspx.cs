using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class AjaxTBMDGfondi : System.Web.UI.Page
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
        DGfondi_bind();
    }
    protected void DGfondi_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "fondi.idfondi, cnd" + SkinTB + "fondi.idrisorsa, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "fondi.fondidescri, cnd" + SkinTB + "fondi.fondisaldoinizio, ISNULL(derivedtbl_1.Totmovi,0) AS Totmovi FROM cnd" + SkinTB + "fondi LEFT OUTER JOIN (SELECT SUM(cnd" + SkinTB + "movimenti.moviimpo) AS Totmovi, fondi_1.idfondi FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "fondi AS fondi_1 ON cnd" + SkinTB + "movimenti.idrisorsa = fondi_1.idfondi + 10000 GROUP BY fondi_1.idfondi) AS derivedtbl_1 ON cnd" + SkinTB + "fondi.idfondi = derivedtbl_1.idfondi LEFT OUTER JOIN cnd" + SkinTB + "risorsa ON cnd" + SkinTB + "fondi.idrisorsa = cnd" + SkinTB + "risorsa.idrisorsa WHERE (cnd" + SkinTB + "fondi.idcondominio = " + idcondominio + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGfondi.DataSource = drd;
        DGfondi.DataBind();


        if (!drd.HasRows)
        {
            BTfondiedit.Visible = false;
            BTfondidel.Visible = false;
        }
        else
        {
            BTfondiedit.Visible = true;
            BTfondidel.Visible = true;
        }
        conn.Close();

    }
    protected void DGfondi_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGfondi1")).Text = DataBinder.Eval(e.Item.DataItem, "fondidescri").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGfondi2")).Text = DataBinder.Eval(e.Item.DataItem, "risorsatipo").ToString().Trim() + " " + DataBinder.Eval(e.Item.DataItem, "risorsanome").ToString().Trim();
            decimal vLbDGfondi3 = Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "Totmovi").ToString()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "fondisaldoinizio").ToString());
            //((Label)e.Item.FindControl("LbDGfondi3")).Text = Tx_formatt_leave((Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "Totmovi").ToString()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "fondisaldoinizio").ToString())).ToString());
            ((Label)e.Item.FindControl("LbDGfondi3")).Text = Tx_formatt_leave(vLbDGfondi3.ToString());
            if (vLbDGfondi3 < 0)
            {
                ((Label)e.Item.FindControl("LbDGfondi3")).ForeColor = System.Drawing.Color.Red;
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