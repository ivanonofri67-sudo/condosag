using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class AjaxTPMversamentirate : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int vDGmovimentiversaSel;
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
        vDGmovimentiversaSel = Convert.ToInt32("0" + Request.QueryString["vDGmovimentiversaSel"]);

        DGmovimentiversa_bind();
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#12or" + vDGmovimentiversaSel.ToString() + "').addClass('gridaavsel');", true);
    }
    protected void DGmovimentiversa_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "movimenti.idmovimenti, cnd" + SkinTB + "movimenti.moviprotocol, cnd" + SkinTB + "movimenti.movidatacompe, cnd" + SkinTB + "movimenti.movidatapaga, cnd" + SkinTB + "movimenti.movipagasi, cnd" + SkinTB + "movimenti.movidatafatt, cnd" + SkinTB + "movimenti.movifattsi, cnd" + SkinTB + "movimenti.movidatascad, cnd" + SkinTB + "movimenti.movidescri, cnd" + SkinTB + "movimenti.moviimpo, cnd" + SkinTB + "forni.forniragsoc, cnd" + SkinTB + "movimenti.movirifpaga, cnd" + SkinTB + "movimenti.moviriffatt, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "movimenti.moviorder, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "soggetti.soggettidenome FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "relmovi.idsoggetti = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN cnd" + SkinTB + "condostruttura RIGHT OUTER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "condostruttura.IDcondostruttura = cnd" + SkinTB + "unita.idcondostruttura ON cnd" + SkinTB + "movimenti.idunita = cnd" + SkinTB + "unita.idunita LEFT OUTER JOIN cnd" + SkinTB + "risorsa ON cnd" + SkinTB + "movimenti.idrisorsa = cnd" + SkinTB + "risorsa.idrisorsa LEFT OUTER JOIN cnd" + SkinTB + "forni ON cnd" + SkinTB + "movimenti.idforni = cnd" + SkinTB + "forni.idforni WHERE (cnd" + SkinTB + "movimenti.idcondominio = " + idcondominio + ") AND (cnd" + SkinTB + "movimenti.movigruppo = N'V') ORDER BY cnd" + SkinTB + "movimenti.movidatacompe, cnd" + SkinTB + "movimenti.moviorder";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGmovimentiversa.DataSource = drd;
        DGmovimentiversa.DataBind();


        if (!drd.HasRows)
        {
            BTmovimentiversaEdit.Visible = false;
            BTmovimentiversaDel.Visible = false;
        }
        else
        {
            BTmovimentiversaEdit.Visible = true;
            BTmovimentiversaDel.Visible = true;
        }
        conn.Close();

    }
    protected void DGmovimentiversa_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            string vmovidatapaga = "";
            string vmovidatascad = "";
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "movipagasi")))
            {
                vmovidatapaga = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "movidatacompe")).ToShortDateString();
                vmovidatascad = "";
            }
            else
            {
                vmovidatapaga = "";
                vmovidatascad = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "movidatascad")).ToShortDateString();
            }
            ((Label)e.Item.FindControl("LbDGmovimentiversa1")).Text = DataBinder.Eval(e.Item.DataItem, "moviprotocol").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentiversa2")).Text = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "movidatacompe")).ToShortDateString();
            ((Label)e.Item.FindControl("LbDGmovimentiversa3")).Text = vmovidatapaga;
            ((Label)e.Item.FindControl("LbDGmovimentiversa4")).Text = DataBinder.Eval(e.Item.DataItem, "movidescri").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentiversa5")).Text = DataBinder.Eval(e.Item.DataItem, "condostrucodpala").ToString().Trim() + "/" + DataBinder.Eval(e.Item.DataItem, "condostrucodscala").ToString().Trim() + DataBinder.Eval(e.Item.DataItem, "unitasubalte").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentiversa6")).Text = DataBinder.Eval(e.Item.DataItem, "soggettidenome").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentiversa7")).Text = Tx_formatt_leave(DataBinder.Eval(e.Item.DataItem, "moviimpo").ToString().Trim());
            ((Label)e.Item.FindControl("LbDGmovimentiversa8")).Text = DataBinder.Eval(e.Item.DataItem, "risorsatipo").ToString().Trim() + ": " + DataBinder.Eval(e.Item.DataItem, "risorsanome").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentiversa9")).Text = DataBinder.Eval(e.Item.DataItem, "moviriffatt").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentiversa10")).Text = DataBinder.Eval(e.Item.DataItem, "movirifpaga").ToString().Trim();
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