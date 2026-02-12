using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;



public partial class AjaxTPMriepiconsuntivo : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public DateTime vDPcondoeserciiniBK;
    public DateTime vDPcondoesercifinBK;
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
        DGriepiconsuntivo_bind();
    }
    protected void DGriepiconsuntivo_bind()
    {
        int Totmch2o = 0;
        int Totmch2opre = 0;
        string queryString = "";
        bool xxpas = false;
        int vidsoggetti;
        int vunitamillecondo;
        int vunitamilleasce;
        int vunitareltipo;
        string vunitareltipotxt = "";
        string vcondostrucodscala = "";
        string vcondostrucodpala = "";
        decimal moviinp1 = 0;
        decimal moviinp2 = 0;
        decimal moviinp2sub = 0;
        decimal moviinp3 = 0;
        int moviinp3sub = 0;
        decimal moviinp4 = 0;
        decimal moviinp5 = 0;
        int moviinp5sub = 0;
        decimal moviinp6 = 0;
        decimal moviinp7 = 0;
        decimal moviinp8 = 0;
        decimal moviinp9 = 0;
        Decimal moviinp1tot = 0;
        Decimal moviinp2tot = 0;
        Decimal moviinp3tot = 0;
        int moviinp3subtot = 0;
        Decimal moviinp4tot = 0;
        int moviinp5subtot = 0;
        Decimal moviinp2subtot = 0;
        Decimal moviinp5tot = 0;
        Decimal moviinp6tot = 0;
        Decimal moviinp7tot = 0;
        Decimal moviinp8tot = 0;
        Decimal moviinp9tot = 0;
        int vunitamillecondotot = 0;
        int vunitamilleascetot = 0;
        //string vdataeseini = Convert.ToDateTime(vDPcondoeserciiniBK).ToString("yyyy-MM-dd HH:mm:ss");
        string vdataeseini = DateForSQL(Convert.ToDateTime(vDPcondoeserciiniBK));
        //string vdataesefin = Convert.ToDateTime("01/01/2090").ToString("yyyy-MM-dd HH:mm:ss");
        string vdataesefin = DateForSQL(Convert.ToDateTime("01/01/2090"));

        if (Convert.ToDateTime(vDPcondoesercifinBK).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
        {
            //vdataesefin = Convert.ToDateTime(vDPcondoesercifinBK).ToString("yyyy-MM-dd HH:mm:ss");
            vdataesefin = DateForSQL(Convert.ToDateTime(vDPcondoesercifinBK));
        }
        queryString = "SELECT ISNULL(SUM(derivedtbl_1.moviimpo5sub), 0) AS Totmch2o FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5sub FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            Totmch2o = Convert.ToInt32(drd["Totmch2o"].ToString().Trim());
        }
        conn.Close();

        queryString = "SELECT ISNULL(SUM(derivedtbl_1.moviimpo5sub), 0) AS Totmch2o FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5sub FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            Totmch2opre = Convert.ToInt32(drd["Totmch2o"].ToString().Trim());
        }
        conn.Close();
        //queryString = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(Qproprieta.moviimpo1, 0) AS moviimpo1, ISNULL(Qproprietapre.moviimpo1pre, 0) AS moviimpo1pre, ISNULL(Qconduttori.moviimpo2, 0) AS moviimpo2, ISNULL(Qconduttoripre.moviimpo2pre, 0) AS moviimpo2pre, ISNULL(Qriscalda.moviimpo3, 0) AS moviimpo3, ISNULL(Qriscaldapre.moviimpo3pre, 0) AS moviimpo3pre, ISNULL(Qriscalda.moviimpo3sub, 0) AS moviimpo3sub, ISNULL(Qriscaldapre.moviimpo3subpre, 0) AS moviimpo3subpre, ISNULL(Qascensore.moviimpo4, 0) AS moviimpo4, ISNULL(Qascensorepre.moviimpo4pre, 0) AS moviimpo4pre, ISNULL(Qacqua.moviimpo5, 0) AS moviimpo5, ISNULL(Qacquapre.moviimpo5pre, 0) AS moviimpo5pre, ISNULL(Qacqua.moviimpo5sub, 0) AS moviimpo5sub, ISNULL(Qacquapre.moviimpo5subpre, 0) AS moviimpo5subpre, ISNULL(Qconduttorisub.moviimpo6, 0) AS moviimpo6, ISNULL(Qconduttorisubpre.moviimpo6pre, 0) AS moviimpo6pre, ISNULL(Qversamenti.moviimpo8, 0) AS moviimpo8, ISNULL(Qversamentipre.moviimpo8pre, 0) AS moviimpo8pre, cnd" + SkinTB + "unitarel.unitareltipo FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "soggetti.idsoggetti = cnd" + SkinTB + "relmovi.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo8 FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 92) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qversamenti ON cnd" + SkinTB + "soggetti.idsoggetti = Qversamenti.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo8pre FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 92) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qversamentipre ON cnd" + SkinTB + "soggetti.idsoggetti = Qversamentipre.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo6 FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 91) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qconduttorisub ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttorisub.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo6pre FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 91) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qconduttorisubpre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttorisubpre.idsoggetti LEFT OUTER JOIN ";

        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo5, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5sub FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qacqua ON cnd" + SkinTB + "soggetti.idsoggetti = Qacqua.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo5pre, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5subpre FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qacquapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qacquapre.idsoggetti LEFT OUTER JOIN ";

        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo4 FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 2) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 5) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qascensore ON cnd" + SkinTB + "soggetti.idsoggetti = Qascensore.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo4pre FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 2) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 5) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qascensorepre ON cnd" + SkinTB + "soggetti.idsoggetti = Qascensorepre.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmoviriscalda) AS moviimpo3, SUM(cnd" + SkinTB + "relmovi.relmoviriscamc) AS moviimpo3sub FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 4) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 4) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qriscalda ON cnd" + SkinTB + "soggetti.idsoggetti = Qriscalda.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmoviriscalda) AS moviimpo3pre, SUM(cnd" + SkinTB + "relmovi.relmoviriscamc) AS moviimpo3subpre FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 4) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 4) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qriscaldapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qriscaldapre.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo2 FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 2) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qconduttori ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttori.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo2pre FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 2) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qconduttoripre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttoripre.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo1 FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 1) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qproprieta ON cnd" + SkinTB + "soggetti.idsoggetti = Qproprieta.idsoggetti LEFT OUTER JOIN ";
        //queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo1pre FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 1) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS Qproprietapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qproprietapre.idsoggetti ";
        //queryString = queryString + "WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ") GROUP BY cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(Qproprieta.moviimpo1, 0), ISNULL(Qproprietapre.moviimpo1pre, 0), ISNULL(Qconduttori.moviimpo2, 0), ISNULL(Qconduttoripre.moviimpo2pre, 0), ISNULL(Qriscalda.moviimpo3, 0), ISNULL(Qriscaldapre.moviimpo3pre, 0), ISNULL(Qriscalda.moviimpo3sub, 0), ISNULL(Qriscaldapre.moviimpo3subpre, 0), ISNULL(Qascensore.moviimpo4, 0), ISNULL(Qascensorepre.moviimpo4pre, 0), ISNULL(Qacqua.moviimpo5, 0), ISNULL(Qacquapre.moviimpo5pre, 0), ISNULL(Qacqua.moviimpo5sub, 0), ISNULL(Qacquapre.moviimpo5subpre, 0), ISNULL(Qconduttorisub.moviimpo6, 0), ISNULL(Qconduttorisubpre.moviimpo6pre, 0), ISNULL(Qversamenti.moviimpo8, 0), ISNULL(Qversamentipre.moviimpo8pre, 0), cnd" + SkinTB + "unitarel.unitareltipo ORDER BY cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte";



        queryString = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(Qproprieta.moviimpo1, 0) AS moviimpo1, ISNULL(Qproprietapre.moviimpo1pre, 0) AS moviimpo1pre, ISNULL(Qconduttori.moviimpo2, 0) AS moviimpo2, ISNULL(Qconduttoripre.moviimpo2pre, 0) AS moviimpo2pre, ISNULL(Qriscalda.moviimpo3, 0) AS moviimpo3, ISNULL(Qriscaldapre.moviimpo3pre, 0) AS moviimpo3pre, ISNULL(Qriscalda.moviimpo3sub, 0) AS moviimpo3sub, ISNULL(Qriscaldapre.moviimpo3subpre, 0) AS moviimpo3subpre, ISNULL(Qascensore.moviimpo4, 0) AS moviimpo4, ISNULL(Qascensorepre.moviimpo4pre, 0) AS moviimpo4pre, ISNULL(Qacqua.moviimpo5, 0) AS moviimpo5, ISNULL(Qacquapre.moviimpo5pre, 0) AS moviimpo5pre, ISNULL(Qacqua.moviimpo5sub, 0) AS moviimpo5sub, ISNULL(Qacquapre.moviimpo5subpre, 0) AS moviimpo5subpre, ISNULL(Qconduttorisub.moviimpo6, 0) AS moviimpo6, ISNULL(Qconduttorisubpre.moviimpo6pre, 0) AS moviimpo6pre, ISNULL(Qversamenti.moviimpo8, 0) AS moviimpo8, ISNULL(Qversamentipre.moviimpo8pre, 0) AS moviimpo8pre, cnd" + SkinTB + "unitarel.unitareltipo FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "soggetti.idsoggetti = cnd" + SkinTB + "relmovi.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = cnd" + SkinTB + "relmovi.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo8, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 92) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qversamenti ON cnd" + SkinTB + "soggetti.idsoggetti = Qversamenti.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qversamenti.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo8pre, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 92) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qversamentipre ON cnd" + SkinTB + "soggetti.idsoggetti = Qversamentipre.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qversamentipre.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo6, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 91) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qconduttorisub ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttorisub.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qconduttorisub.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo6pre, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 91) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qconduttorisubpre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttorisubpre.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qconduttorisubpre.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo5, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5sub, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qacqua ON cnd" + SkinTB + "soggetti.idsoggetti = Qacqua.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qacqua.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo5pre, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5subpre, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qacquapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qacquapre.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qacquapre.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo4, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 2) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 5) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qascensore ON cnd" + SkinTB + "soggetti.idsoggetti = Qascensore.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qascensore.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo4pre, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 2) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 5) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qascensorepre ON cnd" + SkinTB + "soggetti.idsoggetti = Qascensorepre.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qascensorepre.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmoviriscalda) AS moviimpo3, SUM(cnd" + SkinTB + "relmovi.relmoviriscamc) AS moviimpo3sub, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 4) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 4) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qriscalda ON cnd" + SkinTB + "soggetti.idsoggetti = Qriscalda.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qriscalda.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmoviriscalda) AS moviimpo3pre, SUM(cnd" + SkinTB + "relmovi.relmoviriscamc) AS moviimpo3subpre, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 4) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 4) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qriscaldapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qriscaldapre.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qriscaldapre.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo2, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 2) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qconduttori ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttori.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qconduttori.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo2pre, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 2) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qconduttoripre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttoripre.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qconduttoripre.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo1, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 1) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qproprieta ON cnd" + SkinTB + "soggetti.idsoggetti = Qproprieta.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qproprieta.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo1pre, cnd" + SkinTB + "relmovi.idunita FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 1) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 1) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.idunita) AS Qproprietapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qproprietapre.idsoggetti AND cnd" + SkinTB + "unitarel.idunita = Qproprietapre.idunita ";
        queryString = queryString + "WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ") GROUP BY cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(Qproprieta.moviimpo1, 0), ISNULL(Qproprietapre.moviimpo1pre, 0), ISNULL(Qconduttori.moviimpo2, 0), ISNULL(Qconduttoripre.moviimpo2pre, 0), ISNULL(Qriscalda.moviimpo3, 0), ISNULL(Qriscaldapre.moviimpo3pre, 0), ISNULL(Qriscalda.moviimpo3sub, 0), ISNULL(Qriscaldapre.moviimpo3subpre, 0), ISNULL(Qascensore.moviimpo4, 0), ISNULL(Qascensorepre.moviimpo4pre, 0), ISNULL(Qacqua.moviimpo5, 0), ISNULL(Qacquapre.moviimpo5pre, 0), ISNULL(Qacqua.moviimpo5sub, 0), ISNULL(Qacquapre.moviimpo5subpre, 0), ISNULL(Qconduttorisub.moviimpo6, 0), ISNULL(Qconduttorisubpre.moviimpo6pre, 0), ISNULL(Qversamenti.moviimpo8, 0), ISNULL(Qversamentipre.moviimpo8pre, 0), cnd" + SkinTB + "unitarel.unitareltipo ORDER BY cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte";


        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();

        ArrayList values = new ArrayList();
        while (drd.Read())
        {
            vcondostrucodpala = drd["condostrucodpala"].ToString().Trim();
            if (vcondostrucodscala != drd["condostrucodscala"].ToString().Trim() && vcondostrucodscala != "")
            {
                //string[] rowtot = new string[] {"Tot.Scala " + vcondostrucodpala + vcondostrucodscala, Tx_formatt_leave(moviinp1tot.ToString()), (vunitamillecondotot / 10).ToString(), Tx_formatt_leave((moviinp2tot + moviinp2subtot).ToString()), (vunitamillecondotot / 10).ToString(), Tx_formatt_leave(moviinp3tot.ToString()), moviinp3subtot.ToString(), Tx_formatt_leave(moviinp4tot.ToString()), vunitamilleascetot.ToString(), Tx_formatt_leave(moviinp5tot.ToString()), moviinp5subtot.ToString(), Tx_formatt_leave(moviinp6tot.ToString()), Tx_formatt_leave(moviinp7tot.ToString()), Tx_formatt_leave(moviinp8tot.ToString()), Tx_formatt_leave(moviinp9tot.ToString()) };
                values.Add(new Evaluation_DGriepiconsuntivo("0", "", "Tot.Scala " + vcondostrucodpala + vcondostrucodscala, Tx_formatt_leave(moviinp1tot.ToString()), (vunitamillecondotot / 10).ToString(), Tx_formatt_leave((moviinp2tot + moviinp2subtot).ToString()), (vunitamillecondotot / 10).ToString(), Tx_formatt_leave(moviinp3tot.ToString()), moviinp3subtot.ToString(), Tx_formatt_leave(moviinp4tot.ToString()), vunitamilleascetot.ToString(), Tx_formatt_leave(moviinp5tot.ToString()), moviinp5subtot.ToString(), Tx_formatt_leave(moviinp6tot.ToString()), Tx_formatt_leave(moviinp7tot.ToString()), Tx_formatt_leave(moviinp8tot.ToString()), Tx_formatt_leave(moviinp9tot.ToString())));
                moviinp1tot = 0;
                moviinp2tot = 0;
                moviinp3tot = 0;
                moviinp3subtot = 0;
                moviinp4tot = 0;
                moviinp5subtot = 0;
                moviinp2subtot = 0;
                moviinp5tot = 0;
                moviinp6tot = 0;
                moviinp7tot = 0;
                moviinp8tot = 0;
                moviinp9tot = 0;
                vunitamillecondotot = 0;
                vunitamilleascetot = 0;
            }
            vcondostrucodscala = drd["condostrucodscala"].ToString().Trim();
            vunitareltipo = Convert.ToInt32(drd["unitareltipo"].ToString().Trim());
            if (vunitareltipo == 1) { vunitareltipotxt = "Pr "; }
            if (vunitareltipo == 2) { vunitareltipotxt = "Inq "; }
            if (vunitareltipo == 3) { vunitareltipotxt = "Usuf "; }
            if (vunitareltipo == 4) { vunitareltipotxt = "Altro "; }
            vidsoggetti = Convert.ToInt32(drd["idsoggetti"].ToString().Trim());
            vunitamillecondo = Convert.ToInt32(drd["unitamillecondo"].ToString().Trim());
            vunitamillecondotot += vunitamillecondo;
            vunitamilleasce = Convert.ToInt32(drd["unitamilleasce"].ToString().Trim());
            vunitamilleascetot += vunitamilleasce;
            //DGriepiconsuntivo_bind_sub(vidsoggetti, 1, vunitamillecondo, vunitamilleasce);
            
            moviinp1 = Convert.ToDecimal(drd["moviimpo1"].ToString().Trim()) * vunitamillecondo / 10000;
            moviinp1tot += moviinp1;
            moviinp2 = Convert.ToDecimal(drd["moviimpo2"].ToString().Trim()) * vunitamillecondo / 10000;
            moviinp2tot += moviinp2;
            moviinp3 = Convert.ToDecimal(drd["moviimpo3"].ToString().Trim());
            moviinp3tot += moviinp3;
            moviinp3sub = Convert.ToInt32(drd["moviimpo3sub"].ToString().Trim());
            moviinp3subtot += moviinp3sub;
            moviinp4 = Convert.ToDecimal(drd["moviimpo4"].ToString().Trim()) * vunitamilleasce / 10000;
            moviinp4tot += moviinp4;
            moviinp5sub = Convert.ToInt32(drd["moviimpo5sub"].ToString().Trim());
            moviinp5subtot += moviinp5sub;
            moviinp2sub = Convert.ToDecimal(drd["moviimpo6"].ToString().Trim());
            moviinp2subtot += moviinp2sub;
            if (Totmch2o != 0)
            {
                moviinp5 = Convert.ToDecimal(drd["moviimpo5"].ToString().Trim()) * Convert.ToInt32(drd["moviimpo5sub"].ToString().Trim()) / Totmch2o;
                moviinp5tot += moviinp5;
            }
            moviinp6 = moviinp1 + moviinp2 + moviinp2sub + moviinp3 + moviinp4 + moviinp5;
            moviinp6tot += moviinp6;
            moviinp7 = Convert.ToDecimal(drd["moviimpo1pre"].ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(drd["moviimpo2pre"].ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(drd["moviimpo6pre"].ToString().Trim()) + Convert.ToDecimal(drd["moviimpo3pre"].ToString().Trim()) + Convert.ToDecimal(drd["moviimpo4pre"].ToString().Trim()) * vunitamilleasce / 10000 + Convert.ToDecimal(drd["moviimpo8pre"].ToString().Trim()); ;
            if (Totmch2opre != 0)
            {
                moviinp7 = moviinp7 + Convert.ToDecimal(drd["moviimpo5pre"].ToString().Trim()) * Convert.ToInt32(drd["moviimpo5subpre"].ToString().Trim()) / Totmch2opre;
            }
            moviinp7tot += moviinp7;
            moviinp8 = Convert.ToDecimal(drd["moviimpo8"].ToString().Trim());
            moviinp8tot += moviinp8;
            moviinp9 = moviinp6 + moviinp7 + moviinp8;
            moviinp9tot += moviinp9;
            xxpas = true;
            //string[] row = new string[] { drd["idsoggetti"].ToString().Trim(), vunitareltipotxt + drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim(), drd["soggettidenome"].ToString().Trim(), Tx_formatt_leave(moviinp1.ToString()), (vunitamillecondo / 10).ToString(), Tx_formatt_leave((moviinp2 + moviinp2sub).ToString()), (vunitamillecondo / 10).ToString(), Tx_formatt_leave(moviinp3.ToString()), moviinp3sub.ToString(), Tx_formatt_leave(moviinp4.ToString()), vunitamilleasce.ToString(), Tx_formatt_leave(moviinp5.ToString()), moviinp5sub.ToString(), Tx_formatt_leave(moviinp6.ToString()), Tx_formatt_leave(moviinp7.ToString()), Tx_formatt_leave(moviinp8.ToString()), Tx_formatt_leave(moviinp9.ToString()) };
            values.Add(new Evaluation_DGriepiconsuntivo(drd["idsoggetti"].ToString().Trim(), vunitareltipotxt + drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim(), drd["soggettidenome"].ToString().Trim(), Tx_formatt_leave(moviinp1.ToString()), (vunitamillecondo / 10).ToString(), Tx_formatt_leave((moviinp2 + moviinp2sub).ToString()), (vunitamillecondo / 10).ToString(), Tx_formatt_leave(moviinp3.ToString()), moviinp3sub.ToString(), Tx_formatt_leave(moviinp4.ToString()), (vunitamilleasce/10).ToString(), Tx_formatt_leave(moviinp5.ToString()), moviinp5sub.ToString(), Tx_formatt_leave(moviinp6.ToString()), Tx_formatt_leave(moviinp7.ToString()), Tx_formatt_leave(moviinp8.ToString()), Tx_formatt_leave(moviinp9.ToString())));
            
        }
        if (vcondostrucodscala != "")
        {
            values.Add(new Evaluation_DGriepiconsuntivo("0", "", "Tot.Scala " + vcondostrucodpala + vcondostrucodscala, Tx_formatt_leave(moviinp1tot.ToString()), (vunitamillecondotot / 10).ToString(), Tx_formatt_leave((moviinp2tot + moviinp2subtot).ToString()), (vunitamillecondotot / 10).ToString(), Tx_formatt_leave(moviinp3tot.ToString()), moviinp3subtot.ToString(), Tx_formatt_leave(moviinp4tot.ToString()), (vunitamilleascetot / 10).ToString(), Tx_formatt_leave(moviinp5tot.ToString()), moviinp5subtot.ToString(), Tx_formatt_leave(moviinp6tot.ToString()), Tx_formatt_leave(moviinp7tot.ToString()), Tx_formatt_leave(moviinp8tot.ToString()), Tx_formatt_leave(moviinp9tot.ToString())));
            values.Add(new Evaluation_DGriepiconsuntivo("0", "", ". ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "));
        }

        DGriepiconsuntivo.DataSource = values;
        DGriepiconsuntivo.DataBind();


        if (!drd.HasRows)
        {
            //BTmovimentigiroEdit.Visible = false;
            //BTmovimentigiroDel.Visible = false;
        }
        else
        {
            //BTmovimentigiroEdit.Visible = true;
            //BTmovimentigiroDel.Visible = true;
        }
        conn.Close();

    }
    protected void DGriepiconsuntivo_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo1")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo1").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo2")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo2").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo3")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo3").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo4")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo4").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo5")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo5").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo6")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo6").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo7")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo7").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo8")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo8").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo9")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo9").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo10")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo10").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo11")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo11").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo12")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo12").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo13")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo13").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo14")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo14").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo15")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo15").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepiconsuntivo16")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepiconsuntivo16").ToString().Trim();

        }
    }
    public class Evaluation_DGriepiconsuntivo
    {

        private string LbDGidconsuntivo;
        private string LbDGriepiconsuntivo1;
        private string LbDGriepiconsuntivo2;
        private string LbDGriepiconsuntivo3;
        private string LbDGriepiconsuntivo4;
        private string LbDGriepiconsuntivo5;
        private string LbDGriepiconsuntivo6;
        private string LbDGriepiconsuntivo7;
        private string LbDGriepiconsuntivo8;
        private string LbDGriepiconsuntivo9;
        private string LbDGriepiconsuntivo10;
        private string LbDGriepiconsuntivo11;
        private string LbDGriepiconsuntivo12;
        private string LbDGriepiconsuntivo13;
        private string LbDGriepiconsuntivo14;
        private string LbDGriepiconsuntivo15;
        private string LbDGriepiconsuntivo16;


        public Evaluation_DGriepiconsuntivo(string LbDGidconsuntivo, string LbDGriepiconsuntivo1, string LbDGriepiconsuntivo2, string LbDGriepiconsuntivo3, string LbDGriepiconsuntivo4, string LbDGriepiconsuntivo5, string LbDGriepiconsuntivo6, string LbDGriepiconsuntivo7, string LbDGriepiconsuntivo8, string LbDGriepiconsuntivo9, string LbDGriepiconsuntivo10, string LbDGriepiconsuntivo11, string LbDGriepiconsuntivo12, string LbDGriepiconsuntivo13, string LbDGriepiconsuntivo14, string LbDGriepiconsuntivo15, string LbDGriepiconsuntivo16)
        {
            this.LbDGidconsuntivo = LbDGidconsuntivo;
            this.LbDGriepiconsuntivo1 = LbDGriepiconsuntivo1;
            this.LbDGriepiconsuntivo2 = LbDGriepiconsuntivo2;
            this.LbDGriepiconsuntivo3 = LbDGriepiconsuntivo3;
            this.LbDGriepiconsuntivo4 = LbDGriepiconsuntivo4;
            this.LbDGriepiconsuntivo5 = LbDGriepiconsuntivo5;
            this.LbDGriepiconsuntivo6 = LbDGriepiconsuntivo6;
            this.LbDGriepiconsuntivo7 = LbDGriepiconsuntivo7;
            this.LbDGriepiconsuntivo8 = LbDGriepiconsuntivo8;
            this.LbDGriepiconsuntivo9 = LbDGriepiconsuntivo9;
            this.LbDGriepiconsuntivo10 = LbDGriepiconsuntivo10;
            this.LbDGriepiconsuntivo11 = LbDGriepiconsuntivo11;
            this.LbDGriepiconsuntivo12 = LbDGriepiconsuntivo12;
            this.LbDGriepiconsuntivo13 = LbDGriepiconsuntivo13;
            this.LbDGriepiconsuntivo14 = LbDGriepiconsuntivo14;
            this.LbDGriepiconsuntivo15 = LbDGriepiconsuntivo15;
            this.LbDGriepiconsuntivo16 = LbDGriepiconsuntivo16;

        }

        public string LBDGidconsuntivo
        {
            get
            {
                return LbDGidconsuntivo;
            }
        }
        public string LBDGriepiconsuntivo1
        {
            get
            {
                return LbDGriepiconsuntivo1;
            }
        }

        public string LBDGriepiconsuntivo2
        {
            get
            {
                return LbDGriepiconsuntivo2;
            }
        }
        public string LBDGriepiconsuntivo3
        {
            get
            {
                return LbDGriepiconsuntivo3;
            }
        }
        public string LBDGriepiconsuntivo4
        {
            get
            {
                return LbDGriepiconsuntivo4;
            }
        }
        public string LBDGriepiconsuntivo5
        {
            get
            {
                return LbDGriepiconsuntivo5;
            }
        }
        public string LBDGriepiconsuntivo6
        {
            get
            {
                return LbDGriepiconsuntivo6;
            }
        }
        public string LBDGriepiconsuntivo7
        {
            get
            {
                return LbDGriepiconsuntivo7;
            }
        }
        public string LBDGriepiconsuntivo8
        {
            get
            {
                return LbDGriepiconsuntivo8;
            }
        }
        public string LBDGriepiconsuntivo9
        {
            get
            {
                return LbDGriepiconsuntivo9;
            }
        }
        public string LBDGriepiconsuntivo10
        {
            get
            {
                return LbDGriepiconsuntivo10;
            }
        }
        public string LBDGriepiconsuntivo11
        {
            get
            {
                return LbDGriepiconsuntivo11;
            }
        }
        public string LBDGriepiconsuntivo12
        {
            get
            {
                return LbDGriepiconsuntivo12;
            }
        }
        public string LBDGriepiconsuntivo13
        {
            get
            {
                return LbDGriepiconsuntivo13;
            }
        }
        public string LBDGriepiconsuntivo14
        {
            get
            {
                return LbDGriepiconsuntivo14;
            }
        }
        public string LBDGriepiconsuntivo15
        {
            get
            {
                return LbDGriepiconsuntivo15;
            }
        }
        public string LBDGriepiconsuntivo16
        {
            get
            {
                return LbDGriepiconsuntivo16;
            }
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
    private string DateForSQL(DateTime data)
    {
        return data.Year + ("00" + data.Month).Substring(("00" + data.Month).Length-2,2) + ("00" + data.Day).Substring(("00" + data.Day).Length - 2, 2) ;
    }


}