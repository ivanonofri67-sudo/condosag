using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class AjaxTPMgiroconti : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int vDGmovimentigiroSel;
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
        vDGmovimentigiroSel = Convert.ToInt32("0" + Request.QueryString["vDGmovimentigiroSel"]);

        DGmovimentigiro_bind();
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#13or" + vDGmovimentigiroSel.ToString() + "').addClass('gridaavsel');", true);
    }
    protected void DGmovimentigiro_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "movimenti.idmovimenti, cnd" + SkinTB + "movimenti.moviprotocol, cnd" + SkinTB + "movimenti.movidatacompe, cnd" + SkinTB + "movimenti.movidescri, cnd" + SkinTB + "movimenti.moviimpo, derivedtbl_1.idrisorsa AS idrisorsaorigi, cnd" + SkinTB + "movimenti.idrisorsa AS idrisorsadesti, cnd" + SkinTB + "movimenti.movirifpaga, cnd" + SkinTB + "movimenti.moviriffatt, derivedtbl_2.risorsatipo AS risorsatipoori, derivedtbl_2.risorsanome AS risorsanomeori, derivedtbl_3.risorsatipo AS risorsatipodesti, derivedtbl_3.risorsanome AS risorsanomedesti, cnd" + SkinTB + "movimenti.moviorder FROM cnd" + SkinTB + "movimenti INNER JOIN (SELECT moviorder, idrisorsa FROM cnd" + SkinTB + "movimenti AS movimenti_1 WHERE (movigruppo = N'I') AND (moviimpo < 0)) AS derivedtbl_1 ON cnd" + SkinTB + "movimenti.moviorder = derivedtbl_1.moviorder INNER JOIN (SELECT idrisorsa, risorsatipo, risorsanome FROM cnd" + SkinTB + "risorsa UNION SELECT idfondi + 10000 AS Expr2, '' AS Expr1, fondidescri FROM cnd" + SkinTB + "fondi) AS derivedtbl_2 ON derivedtbl_1.idrisorsa = derivedtbl_2.idrisorsa INNER JOIN (SELECT idrisorsa, risorsatipo, risorsanome FROM cnd" + SkinTB + "risorsa AS risorsa_1 UNION SELECT idfondi + 10000 AS Expr2, '' AS Expr1, fondidescri FROM cnd" + SkinTB + "fondi AS fondi_1) AS derivedtbl_3 ON cnd" + SkinTB + "movimenti.idrisorsa = derivedtbl_3.idrisorsa WHERE (cnd" + SkinTB + "movimenti.idcondominio = " + idcondominio + ") AND (cnd" + SkinTB + "movimenti.movigruppo = N'I') AND (cnd" + SkinTB + "movimenti.moviimpo > 0)";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGmovimentigiro.DataSource = drd;
        DGmovimentigiro.DataBind();


        if (!drd.HasRows)
        {
            BTmovimentigiroEdit.Visible = false;
            BTmovimentigiroDel.Visible = false;
        }
        else
        {
            BTmovimentigiroEdit.Visible = true;
            BTmovimentigiroDel.Visible = true;
        }
        conn.Close();

    }
    protected void DGmovimentigiro_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGmovimentigiro1")).Text = DataBinder.Eval(e.Item.DataItem, "moviprotocol").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigiro2")).Text = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "movidatacompe")).ToShortDateString();
            ((Label)e.Item.FindControl("LbDGmovimentigiro3")).Text = DataBinder.Eval(e.Item.DataItem, "movidescri").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigiro4")).Text = Tx_formatt_leave(DataBinder.Eval(e.Item.DataItem, "moviimpo").ToString().Trim());
            ((Label)e.Item.FindControl("LbDGmovimentigiro5")).Text = DataBinder.Eval(e.Item.DataItem, "risorsatipoori").ToString().Trim() + ": " + DataBinder.Eval(e.Item.DataItem, "risorsanomeori").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigiro6")).Text = DataBinder.Eval(e.Item.DataItem, "risorsatipodesti").ToString().Trim() + " " + DataBinder.Eval(e.Item.DataItem, "risorsanomedesti").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigiro7")).Text = DataBinder.Eval(e.Item.DataItem, "movirifpaga").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigiro8")).Text = DataBinder.Eval(e.Item.DataItem, "moviriffatt").ToString().Trim();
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