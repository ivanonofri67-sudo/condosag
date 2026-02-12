using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;

public partial class IFcondorelmovimanuali : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idmovimenti;
    public string condominio;
    public int vrelmovi;
    public bool relmoviexist;
    public string divwin;

    public ArrayList col1Items = new ArrayList();
    public ArrayList col2Items = new ArrayList();
    public ArrayList col3Items = new ArrayList();
    public ArrayList col4Items = new ArrayList();
    public ArrayList col5Items = new ArrayList();

    protected String PostBackStr;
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
        PostBackStr = Page.ClientScript.GetPostBackEventReference(this, "MyCustomArgument");
        idcondominio = Convert.ToInt32(Request.QueryString["idcondominio"]);
        idmovimenti = Convert.ToInt32("0" + Request.QueryString["idmovimenti"]);
        vrelmovi = Convert.ToInt32("0" + Request.QueryString["vrelmovi"]);
        condominio = Request.QueryString["condominio"];
        relmoviexist = false;
        if (vrelmovi == 3) { divwin = "display:none;"; } else { divwin = "display:block;"; };
        
        HIidcondominio.Value = idcondominio.ToString();
        HIcondominio.Value = condominio.ToString();
        HIvrelmovi.Value = vrelmovi.ToString();
        HIidmovimenti.Value = idmovimenti.ToString();
       // ClientScript.RegisterStartupScript(this.GetType(), "xxx", "array_releve(); alert('HIcol1Items : ' + $('#HIcol1Items').val());", true);

        string queryString = "";
        if (IsPostBack)
        {

        }
        else
        {
            CBidunita_bind();
            DGrelmovispeciali_bind();
        }

    }
    private void CBidunita_bind()
    {
        CBidunita.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT IDcondostruttura, condostrucodpala, condostrucodscala FROM cnd" + SkinTB + "condostruttura WHERE (IDcondominio = " + idcondominio + ") AND (condostrucodscala <> '')", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "Tutto il condominio"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["IDcondostruttura"].ToString().Trim(), drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim()));
        }
        conn.Close();
        CBidunita.DataSource = CBcondotipoxx;
        CBidunita.DataBind();
    }
    private void DGrelmovispeciali_bind()
    {
        SqlCommand cmd = new SqlCommand("SELECT COUNT(idmovimenti) AS relmoviexist FROM cnd" + SkinTB + "relmovi WHERE (idrelmovi = " + vrelmovi + ") AND (moviriparti = 3) OR (moviriparti = 4)", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            if (Convert.ToInt32(drd["relmoviexist"].ToString().Trim()) > 0) { relmoviexist = true; }
        }
        conn.Close();

        
        string queryString = "";
        int vCBidunita = Convert.ToInt32(CBidunita.SelectedValue);
        if (vCBidunita == 0)
        {
            queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, ISNULL(derivedtbl_1.relmovih2o, 0) AS relmovih2o, ISNULL(derivedtbl_1.relmoviriscalda, 0) AS relmoviriscalda, ISNULL(derivedtbl_1.relmoviriscamc, 0) AS relmoviriscamc, ISNULL(derivedtbl_1.moviimpo, 0) AS moviimpo, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.relmovih2o, cnd" + SkinTB + "relmovi.relmoviriscalda, cnd" + SkinTB + "relmovi.relmoviriscamc, cnd" + SkinTB + "movimenti.moviimpo FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) OR (cnd" + SkinTB + "relmovi.moviriparti = 4)) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        }
        else
        {
            queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, ISNULL(derivedtbl_1.relmovih2o, 0) AS relmovih2o, ISNULL(derivedtbl_1.relmoviriscalda, 0) AS relmoviriscalda, ISNULL(derivedtbl_1.relmoviriscamc, 0) AS relmoviriscamc, ISNULL(derivedtbl_1.moviimpo, 0) AS moviimpo, cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.relmovih2o, cnd" + SkinTB + "relmovi.relmoviriscalda, cnd" + SkinTB + "relmovi.relmoviriscamc, cnd" + SkinTB + "movimenti.moviimpo FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) OR (cnd" + SkinTB + "relmovi.moviriparti = 4)) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "unita.idcondostruttura = " + vCBidunita + ")";
        }
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        

        DGrelmovispeciali.DataSource = drd;
        DGrelmovispeciali.DataBind();
        conn.Close();
        Hitotrighe.Value = DGrelmovispeciali.Items.Count.ToString();


    }
    protected void DGrelmovispeciali_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGrelmovispeciali1")).Text = DataBinder.Eval(e.Item.DataItem, "soggettidenome").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGrelmovispeciali2")).Text = Tx_formatt_leave(DataBinder.Eval(e.Item.DataItem, "relmoviriscalda").ToString().Trim());
            ((Label)e.Item.FindControl("LbDGrelmovispeciali3")).Text = DataBinder.Eval(e.Item.DataItem, "relmoviriscamc").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGrelmovispeciali4")).Text = DataBinder.Eval(e.Item.DataItem, "soggettidenome").ToString().Trim();
        }
    }
    protected void CBidunita_SelectedIndexChanged(object sender, EventArgs e)
    {
        DGrelmovispeciali_bind();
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
    public class IDlistbox
    {
        private string myShortName;
        private string myLongName;

        public IDlistbox(string strShortName, string strLongName)
        {

            this.myShortName = strShortName;
            this.myLongName = strLongName;
        }

        public string IDresti
        {
            get
            {
                return myShortName;
            }
        }

        public string VALresti
        {

            get
            {
                return myLongName;
            }
        }

    }
}