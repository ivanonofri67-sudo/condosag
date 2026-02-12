using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class AjaxTPMriepirendiconto : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public DateTime vDPcondoeserciiniBK;
    public DateTime vDPcondoesercifinBK;
    public string condominio;
    public string TXcondocf;
    public string TXcondoindi;
    public string TXcondocap;
    public string TXcondocitta;
    public string TXcondoprov;
    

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
        vDPcondoeserciiniBK = Convert.ToDateTime(Request.QueryString["vDPcondoeserciiniBK"]);
        vDPcondoesercifinBK = Convert.ToDateTime(Request.QueryString["vDPcondoesercifinBK"]);
        condominio = Request.QueryString["condominio"];
        TXcondocf = Request.QueryString["TXcondocf"];
        TXcondoindi = Request.QueryString["TXcondoindi"];
        TXcondocap = Request.QueryString["TXcondocap"];
        TXcondocitta = Request.QueryString["TXcondocitta"];
        TXcondoprov = Request.QueryString["TXcondoprov"];
        HIPDFrendiriga1.Value = "Condominio : " + condominio + " - C.Fisc. " + TXcondocf.Trim();
        HIPDFrendiriga2.Value = TXcondoindi.Trim() + "-" + TXcondocap.Trim() + TXcondocitta.Trim() + "(" + TXcondoprov.Trim() + ")";
        DGrendiconto_bind();
    }
    protected void DGrendiconto_bind()
    {

        string queryString = "";
        string vdataeseini = Convert.ToDateTime(vDPcondoeserciiniBK).ToString("yyyy-MM-dd HH:mm:ss");
        string vdataesefin = Convert.ToDateTime("01/01/2090").ToString("yyyy-MM-dd HH:mm:ss");
        if (Convert.ToDateTime(vDPcondoesercifinBK).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
        {
            vdataesefin = Convert.ToDateTime(vDPcondoesercifinBK).ToString("yyyy-MM-dd HH:mm:ss");
        }
        int vfornigruppo = 0;
        string vforniattivita = "";
        decimal vtotaleparz = 0;
        decimal vtotale = 0;
        ArrayList values = new ArrayList();
        values.Add(new Evaluation_DGrendiconto("               RENDICONTO CONSUNTIVO GESTIONE : ", "", "classDGrendiconto1"));
        values.Add(new Evaluation_DGrendiconto("Condominio : " + condominio + " - C.Fisc. " + TXcondocf.Trim(), "", "classDGrendiconto2"));
        values.Add(new Evaluation_DGrendiconto(TXcondoindi.Trim() + "-" + TXcondocap.Trim() + TXcondocitta.Trim() + "(" + TXcondoprov.Trim() + ")", "", "classDGrendiconto2"));
        values.Add(new Evaluation_DGrendiconto("", "IMPORTO", "classDGrendiconto3"));
        values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));




        queryString = "SELECT cnd" + SkinTB + "forniattivita.fornigruppo, cnd" + SkinTB + "forniattivita.forniattivita, cnd" + SkinTB + "forni.forniragsoc, cnd" + SkinTB + "movimenti.movidescri, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS totmovi, cnd" + SkinTB + "movimenti.movifattsi, cnd" + SkinTB + "movimenti.movidatafatt, cnd" + SkinTB + "movimenti.moviriffatt FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "forni ON cnd" + SkinTB + "movimenti.idforni = cnd" + SkinTB + "forni.idforni INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "movimenti.movidatacompe  BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') AND (cnd" + SkinTB + "movimenti.idcondominio = " + idcondominio + ") AND (cnd" + SkinTB + "forniattivita.fornigruppo<6) GROUP BY cnd" + SkinTB + "forni.forniragsoc, cnd" + SkinTB + "forniattivita.fornigruppo, cnd" + SkinTB + "forniattivita.forniattivita, cnd" + SkinTB + "movimenti.movidescri, cnd" + SkinTB + "movimenti.movifattsi, cnd" + SkinTB + "movimenti.movidatafatt, cnd" + SkinTB + "movimenti.moviriffatt";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            if (vfornigruppo != Convert.ToInt32(drd["fornigruppo"].ToString().Trim()))
            {
                if (vfornigruppo != 0)
                {
                    if (vfornigruppo == 1)
                    {
                        values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI PROPRIETA'", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 2)
                    {
                        values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI CONDUTTORI", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 3)
                    {
                        values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ACQUA POTABILE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 4)
                    {
                        values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE RISCALDAMENTO", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 5)
                    {
                        values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ASCENSORE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 6)
                    {
                        values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE VARIE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
                    values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
                    vtotaleparz = 0;
                }
                vfornigruppo = Convert.ToInt32(drd["fornigruppo"].ToString().Trim());
                if (vfornigruppo == 1)
                {
                    values.Add(new Evaluation_DGrendiconto("SPESE GENERALI PROPRIETA'", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 2)
                {
                    values.Add(new Evaluation_DGrendiconto("SPESE GENERALI CONDUTTORI", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 3)
                {
                    values.Add(new Evaluation_DGrendiconto("SPESE ACQUA POTABILE", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 4)
                {
                    values.Add(new Evaluation_DGrendiconto("SPESE RISCALDAMENTO", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 5)
                {
                    values.Add(new Evaluation_DGrendiconto("SPESE ASCENSORE", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 6)
                {
                    values.Add(new Evaluation_DGrendiconto("SPESE VARIE", "", "classDGrendiconto4"));
                }

            }
            if (vforniattivita != drd["forniattivita"].ToString().Trim())
            {
                vforniattivita = drd["forniattivita"].ToString().Trim();
                values.Add(new Evaluation_DGrendiconto(vforniattivita, "", "classDGrendiconto4"));

            }
            values.Add(new Evaluation_DGrendiconto(drd["forniragsoc"].ToString().Trim(), Tx_formatt_leave(Convert.ToDecimal(drd["totmovi"].ToString().Trim()).ToString()), "classDGrendiconto4"));

            if (Convert.ToBoolean(drd["movifattsi"].ToString().Trim()))
            {
                values.Add(new Evaluation_DGrendiconto("    Fattura del " + Convert.ToDateTime(drd["movidatafatt"].ToString()).ToShortTimeString() + " - " + drd["moviriffatt"].ToString().Trim(), "", "classDGrendiconto4"));
            }
            if (drd["movidescri"].ToString().Trim() != "")
            {
                values.Add(new Evaluation_DGrendiconto("    " + drd["movidescri"].ToString().Trim(), "", "classDGrendiconto4"));

            }
            vtotaleparz += Convert.ToDecimal(drd["totmovi"].ToString().Trim());
            vtotale += Convert.ToDecimal(drd["totmovi"].ToString().Trim());

        }
        conn.Close();
        if (vfornigruppo != 0)
        {
            if (vfornigruppo == 1)
            {
                values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI PROPRIETA'", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 2)
            {
                values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI CONDUTTORI", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 3)
            {
                values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ACQUA POTABILE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 4)
            {
                values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE RISCALDAMENTO", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 5)
            {
                values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ASCENSORE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 6)
            {
                values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE VARIE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            values.Add(new Evaluation_DGrendiconto("               TOTALE GESTIONE", Tx_formatt_leave(vtotale.ToString()), "classDGrendiconto4"));
            values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
        }


        queryString = "SELECT cnd" + SkinTB + "risorsa.idrisorsa, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "risorsa.risorsalimite, cnd" + SkinTB + "risorsa.risorsaldoinizio, cnd" + SkinTB + "risorsa.risorsanote, cnd" + SkinTB + "risorsa.risorsapredef, ISNULL(derivedtbl_1.Totmovi, 0) AS Totmovi FROM cnd" + SkinTB + "risorsa LEFT OUTER JOIN (SELECT risorsa_1.idrisorsa, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS Totmovi FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "risorsa AS risorsa_1 ON cnd" + SkinTB + "movimenti.idrisorsa = risorsa_1.idrisorsa GROUP BY risorsa_1.idrisorsa) AS derivedtbl_1 ON cnd" + SkinTB + "risorsa.idrisorsa = derivedtbl_1.idrisorsa WHERE (cnd" + SkinTB + "risorsa.idcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            values.Add(new Evaluation_DGrendiconto("RESIDUO :" + drd["risorsatipo"].ToString().Trim() + " " + drd["risorsanome"].ToString().Trim(), Tx_formatt_leave((Convert.ToDecimal(drd["Totmovi"].ToString()) + Convert.ToDecimal(drd["risorsaldoinizio"].ToString())).ToString()), "classDGrendiconto4"));
            values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
        }
        conn.Close();
        queryString = "SELECT cnd" + SkinTB + "fondi.idfondi, cnd" + SkinTB + "fondi.idrisorsa, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "fondi.fondidescri, cnd" + SkinTB + "fondi.fondisaldoinizio, ISNULL(derivedtbl_1.Totmovi,0) AS Totmovi FROM cnd" + SkinTB + "fondi LEFT OUTER JOIN (SELECT SUM(cnd" + SkinTB + "movimenti.moviimpo) AS Totmovi, fondi_1.idfondi FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "fondi AS fondi_1 ON cnd" + SkinTB + "movimenti.idrisorsa = fondi_1.idfondi + 10000 GROUP BY fondi_1.idfondi) AS derivedtbl_1 ON cnd" + SkinTB + "fondi.idfondi = derivedtbl_1.idfondi LEFT OUTER JOIN cnd" + SkinTB + "risorsa ON cnd" + SkinTB + "fondi.idrisorsa = cnd" + SkinTB + "risorsa.idrisorsa WHERE (cnd" + SkinTB + "fondi.idcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            values.Add(new Evaluation_DGrendiconto("RESIDUO FONDO :" + drd["fondidescri"].ToString().Trim() + "(" + drd["risorsatipo"].ToString().Trim() + " " + drd["risorsanome"].ToString().Trim() + ")", Tx_formatt_leave((Convert.ToDecimal(drd["Totmovi"].ToString()) + Convert.ToDecimal(drd["fondisaldoinizio"].ToString())).ToString()), "classDGrendiconto4"));
            values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
        }

        conn.Close();
        DGrendiconto.DataSource = values;
        DGrendiconto.DataBind();


    }
    protected void DGrendiconto_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGrendiconto1")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGrendiconto1").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGrendiconto2")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGrendiconto2").ToString().Trim();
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

    public class Evaluation_DGrendiconto
    {
        private string LbDGrendiconto1;
        private string LbDGrendiconto2;
        private string DGrendicontostyle;
        public Evaluation_DGrendiconto(string LbDGrendiconto1, string LbDGrendiconto2, string DGrendicontostyle)
        {
            this.LbDGrendiconto1 = LbDGrendiconto1;
            this.LbDGrendiconto2 = LbDGrendiconto2;
            this.DGrendicontostyle = DGrendicontostyle;
        }
        public string LBDGrendiconto1
        {
            get
            {
                return LbDGrendiconto1;
            }
        }
        public string LBDGrendiconto2
        {
            get
            {
                return LbDGrendiconto2;
            }
        }
        public string DGRendicontostyle
        {
            get
            {
                return DGrendicontostyle;
            }
        }

    }
}