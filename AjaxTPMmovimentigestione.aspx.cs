using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class AjaxTPMmovimentigestione : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int vDGmovimentigestioneSel;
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
        vDGmovimentigestioneSel = Convert.ToInt32("0" + Request.QueryString["vDGmovimentigestioneSel"]);

        DGmovimentigestione_bind();
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#10or" + vDGmovimentigestioneSel.ToString() + "').addClass('gridaavsel');", true);

    }
    protected void DGmovimentigestione_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "movimenti.idmovimenti, cnd" + SkinTB + "movimenti.idforni, cnd" + SkinTB + "movimenti.moviprotocol, cnd" + SkinTB + "movimenti.movidatacompe, cnd" + SkinTB + "movimenti.movidatapaga, cnd" + SkinTB + "movimenti.movipagasi, cnd" + SkinTB + "movimenti.movidatafatt, cnd" + SkinTB + "movimenti.movifattsi, cnd" + SkinTB + "movimenti.movidatascad, cnd" + SkinTB + "movimenti.movidescri, cnd" + SkinTB + "movimenti.moviimpo, cnd" + SkinTB + "forni.forniragsoc, cnd" + SkinTB + "movimenti.movirifpaga, cnd" + SkinTB + "movimenti.moviriffatt, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "movimenti.moviorder FROM cnd" + SkinTB + "movimenti LEFT OUTER JOIN cnd" + SkinTB + "risorsa ON cnd" + SkinTB + "movimenti.idrisorsa = cnd" + SkinTB + "risorsa.idrisorsa LEFT OUTER JOIN cnd" + SkinTB + "forni ON cnd" + SkinTB + "movimenti.idforni = cnd" + SkinTB + "forni.idforni WHERE (cnd" + SkinTB + "movimenti.idcondominio = " + idcondominio + ") AND (cnd" + SkinTB + "movimenti.movigruppo = N'G') ORDER BY cnd" + SkinTB + "movimenti.movidatacompe, cnd" + SkinTB + "movimenti.moviorder";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGmovimentigestione.DataSource = drd;
        DGmovimentigestione.DataBind();


        if (!drd.HasRows)
        {
            BTmovimentigestioneEdit.Visible = false;
            BTmovimentigestioneDel.Visible = false;
        }
        else
        {
            BTmovimentigestioneEdit.Visible = true;
            BTmovimentigestioneDel.Visible = true;
        }
        conn.Close();

    }
    protected void DGmovimentigestione_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            string vmovidatacompe = "";
            string vmovidatapaga = "";
            string vmovidatafatt = "";
            string vmovidatascad = "";
            string vforni = "";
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
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "movifattsi")))
            {
                vmovidatafatt = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "movidatafatt")).ToShortDateString();
            }
            else
            {
                vmovidatafatt = "";
            }
            if (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "idforni")) == 99991)
            {
                vforni = "Erario";
                vmovidatacompe = "";
            }
            else
            {
                vforni = DataBinder.Eval(e.Item.DataItem, "forniragsoc").ToString().Trim();
                vmovidatacompe = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "movidatacompe")).ToShortDateString();
            }
            ((Label)e.Item.FindControl("LbDGmovimentigestione1")).Text = DataBinder.Eval(e.Item.DataItem, "moviprotocol").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigestione2")).Text = vmovidatacompe;
            ((Label)e.Item.FindControl("LbDGmovimentigestione3")).Text = vmovidatapaga;
            ((Label)e.Item.FindControl("LbDGmovimentigestione4")).Text = vmovidatafatt;
            ((Label)e.Item.FindControl("LbDGmovimentigestione5")).Text = DataBinder.Eval(e.Item.DataItem, "movidescri").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigestione6")).Text = Tx_formatt_leave(DataBinder.Eval(e.Item.DataItem, "moviimpo").ToString().Trim());
            ((Label)e.Item.FindControl("LbDGmovimentigestione7")).Text = vforni;
            ((Label)e.Item.FindControl("LbDGmovimentigestione8")).Text = "";
            ((Label)e.Item.FindControl("LbDGmovimentigestione9")).Text = DataBinder.Eval(e.Item.DataItem, "moviriffatt").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigestione10")).Text = DataBinder.Eval(e.Item.DataItem, "risorsatipo").ToString().Trim() + ": " + DataBinder.Eval(e.Item.DataItem, "risorsanome").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigestione11")).Text = DataBinder.Eval(e.Item.DataItem, "movirifpaga").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGmovimentigestione12")).Text = vmovidatascad;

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