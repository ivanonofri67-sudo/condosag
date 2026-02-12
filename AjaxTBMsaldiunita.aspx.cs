using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class AjaxTBMsaldiunita : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDunita;
    public string vDPcondoeserciiniBK;
    public string vDPcondoesercifinBK;
    public int Totmch2o = 0;
    public int Totmch2opre = 0;
    public decimal vLBtotalesaldounita = 0;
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
        IDunita = Convert.ToInt32("0" + Request.QueryString["IDunita"]);
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        vDPcondoeserciiniBK = ("" + Request.QueryString["vDPcondoeserciiniBK"]).ToString();
        vDPcondoesercifinBK = ("" + Request.QueryString["vDPcondoesercifinBK"]).ToString();
        DGsaldounita_bind(IDunita);
        LBtotalesaldounita.InnerText = Tx_formatt_leave(vLBtotalesaldounita.ToString());
    }
    private void DGsaldounita_bind(int IDunita)
    {
        string vdataeseini = Convert.ToDateTime(vDPcondoeserciiniBK).ToString("yyyy-MM-dd HH:mm:ss");
        string vdataesefin = Convert.ToDateTime("01/01/2090").ToString("yyyy-MM-dd HH:mm:ss");
        if (Convert.ToDateTime(vDPcondoesercifinBK).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
        {
            vdataesefin = Convert.ToDateTime(vDPcondoesercifinBK).ToString("yyyy-MM-dd HH:mm:ss");
        }
        string queryString = "";
        //int Totmch2o = 0;
        queryString = "SELECT ISNULL(SUM(derivedtbl_1.moviimpo5sub), 0) AS Totmch2o FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5sub FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        //SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(derivedtbl_1.moviimpo5sub), 0) AS Totmch2o FROM unita INNER JOIN  condostruttura ON unita.idcondostruttura = condostruttura.IDcondostruttura INNER JOIN unitarel ON unita.idunita = unitarel.idunita INNER JOIN soggetti ON unitarel.idsoggetto = soggetti.idsoggetti INNER JOIN (SELECT relmovi_1.idsoggetti, SUM(relmovi_1.relmovih2o) AS moviimpo5sub FROM movimenti AS movimenti_1 INNER JOIN relmovi AS relmovi_1 ON movimenti_1.idmovimenti = relmovi_1.idmovimenti INNER JOIN forniattivita ON movimenti_1.idattivita = forniattivita.idattivita WHERE (relmovi_1.moviriparti = 3) AND (forniattivita.fornigruppo = 3) AND (movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY relmovi_1.idsoggetti) AS derivedtbl_1 ON soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (condostruttura.IDcondominio = " + idcondominio + ")", conn);
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            Totmch2o = Convert.ToInt32(drd["Totmch2o"].ToString().Trim());
        }
        conn.Close();
        //int Totmch2opre = 0;
        queryString = "SELECT ISNULL(SUM(derivedtbl_1.moviimpo5sub), 0) AS Totmch2o FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5sub FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            Totmch2opre = Convert.ToInt32(drd["Totmch2o"].ToString().Trim());
        }
        conn.Close();
        queryString = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(Qproprieta.moviimpo1, 0) AS moviimpo1, ISNULL(Qproprietapre.moviimpo1pre, 0) AS moviimpo1pre, ISNULL(Qconduttori.moviimpo2, 0) AS moviimpo2, ISNULL(Qconduttoripre.moviimpo2pre, 0) AS moviimpo2pre, ISNULL(Qriscalda.moviimpo3, 0) AS moviimpo3, ISNULL(Qriscaldapre.moviimpo3pre, 0) AS moviimpo3pre, ISNULL(Qriscalda.moviimpo3sub, 0) AS moviimpo3sub, ISNULL(Qriscaldapre.moviimpo3subpre, 0) AS moviimpo3subpre, ISNULL(Qascensore.moviimpo4, 0) AS moviimpo4, ISNULL(Qascensorepre.moviimpo4pre, 0) AS moviimpo4pre, ISNULL(Qacqua.moviimpo5, 0) AS moviimpo5, ISNULL(Qacquapre.moviimpo5pre, 0) AS moviimpo5pre, ISNULL(Qacqua.moviimpo5sub, 0) AS moviimpo5sub, ISNULL(Qacquapre.moviimpo5subpre, 0) AS moviimpo5subpre, ISNULL(Qconduttorisub.moviimpo6, 0) AS moviimpo6, ISNULL(Qconduttorisubpre.moviimpo6pre, 0) AS moviimpo6pre, ISNULL(Qversamenti.moviimpo8, 0) AS moviimpo8, ISNULL(Qversamentipre.moviimpo8pre, 0) AS moviimpo8pre, cnd" + SkinTB + "unitarel.unitareltipo FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "soggetti.idsoggetti = cnd" + SkinTB + "relmovi.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_14.idsoggetti, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS moviimpo8 FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_14 ON cnd" + SkinTB + "movimenti.idmovimenti = relmovi_14.idmovimenti WHERE (relmovi_14.moviriparti = 5) AND (cnd" + SkinTB + "movimenti.idattivita = 92) AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY relmovi_14.idsoggetti) AS Qversamenti ON cnd" + SkinTB + "soggetti.idsoggetti = Qversamenti.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_13.idsoggetti, SUM(movimenti_13.moviimpo) AS moviimpo8pre FROM cnd" + SkinTB + "movimenti AS movimenti_13 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_13 ON movimenti_13.idmovimenti = relmovi_13.idmovimenti WHERE (relmovi_13.moviriparti = 5) AND (movimenti_13.idattivita = 92) AND (movimenti_13.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_13.idsoggetti) AS Qversamentipre ON cnd" + SkinTB + "soggetti.idsoggetti = Qversamentipre.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_12.idsoggetti, SUM(movimenti_12.moviimpo) AS moviimpo6 FROM cnd" + SkinTB + "movimenti AS movimenti_12 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_12 ON movimenti_12.idmovimenti = relmovi_12.idmovimenti WHERE (relmovi_12.moviriparti = 5) AND (movimenti_12.idattivita = 91) AND (movimenti_12.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY relmovi_12.idsoggetti) AS Qconduttorisub ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttorisub.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_11.idsoggetti, SUM(movimenti_11.moviimpo) AS moviimpo6pre FROM cnd" + SkinTB + "movimenti AS movimenti_11 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_11 ON movimenti_11.idmovimenti = relmovi_11.idmovimenti WHERE (relmovi_11.moviriparti = 5) AND (movimenti_11.idattivita = 91) AND (movimenti_11.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_11.idsoggetti) AS Qconduttorisubpre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttorisubpre.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_10.idsoggetti, SUM(movimenti_10.moviimpo) AS moviimpo5, SUM(relmovi_10.relmovih2o) AS moviimpo5sub FROM cnd" + SkinTB + "movimenti AS movimenti_10 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_10 ON movimenti_10.idmovimenti = relmovi_10.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_8 ON movimenti_10.idattivita = forniattivita_8.idattivita WHERE (relmovi_10.moviriparti = 3) AND (forniattivita_8.fornigruppo = 3) AND (movimenti_10.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY relmovi_10.idsoggetti) AS Qacqua ON cnd" + SkinTB + "soggetti.idsoggetti = Qacqua.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_9.idsoggetti, SUM(movimenti_9.moviimpo) AS moviimpo5pre, SUM(relmovi_9.relmovih2o) AS moviimpo5subpre FROM cnd" + SkinTB + "movimenti AS movimenti_9 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_9 ON movimenti_9.idmovimenti = relmovi_9.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_7 ON movimenti_9.idattivita = forniattivita_7.idattivita WHERE (relmovi_9.moviriparti = 3) AND (forniattivita_7.fornigruppo = 3) AND (movimenti_9.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_9.idsoggetti) AS Qacquapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qacquapre.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_8.idsoggetti, SUM(movimenti_8.moviimpo) AS moviimpo4 FROM cnd" + SkinTB + "movimenti AS movimenti_8 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_8 ON movimenti_8.idmovimenti = relmovi_8.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_6 ON movimenti_8.idattivita = forniattivita_6.idattivita WHERE (relmovi_8.moviriparti = 2) AND (forniattivita_6.fornigruppo = 5) AND (movimenti_8.movidatacompe BETWEEN '2014-09-20 00:00:00' AND  '2020-01-01 00:00:00') GROUP BY relmovi_8.idsoggetti) AS Qascensore ON cnd" + SkinTB + "soggetti.idsoggetti = Qascensore.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_7.idsoggetti, SUM(movimenti_7.moviimpo) AS moviimpo4pre FROM cnd" + SkinTB + "movimenti AS movimenti_7 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_7 ON movimenti_7.idmovimenti = relmovi_7.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_5 ON movimenti_7.idattivita = forniattivita_5.idattivita WHERE (relmovi_7.moviriparti = 2) AND (forniattivita_5.fornigruppo = 5) AND (movimenti_7.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_7.idsoggetti) AS Qascensorepre ON cnd" + SkinTB + "soggetti.idsoggetti = Qascensorepre.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_6.idsoggetti, SUM(relmovi_6.relmoviriscalda) AS moviimpo3, SUM(relmovi_6.relmoviriscamc) AS moviimpo3sub FROM cnd" + SkinTB + "movimenti AS movimenti_6 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_6 ON movimenti_6.idmovimenti = relmovi_6.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS cnd" + SkinTB + "forniattivita ON movimenti_6.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (relmovi_6.moviriparti = 4) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 4) AND (movimenti_6.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY relmovi_6.idsoggetti) AS Qriscalda ON cnd" + SkinTB + "soggetti.idsoggetti = Qriscalda.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_5.idsoggetti, SUM(relmovi_5.relmoviriscalda) AS moviimpo3pre, SUM(relmovi_5.relmoviriscamc) AS moviimpo3subpre FROM cnd" + SkinTB + "movimenti AS movimenti_5 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_5 ON movimenti_5.idmovimenti = relmovi_5.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS cnd" + SkinTB + "forniattivita ON movimenti_5.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (relmovi_5.moviriparti = 4) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 4) AND (movimenti_5.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_5.idsoggetti) AS Qriscaldapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qriscaldapre.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_4.idsoggetti, SUM(movimenti_4.moviimpo) AS moviimpo2 FROM cnd" + SkinTB + "movimenti AS movimenti_4 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_4 ON movimenti_4.idmovimenti = relmovi_4.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_4 ON movimenti_4.idattivita = forniattivita_4.idattivita WHERE (relmovi_4.moviriparti = 1) AND (forniattivita_4.fornigruppo = 2) AND (movimenti_4.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY relmovi_4.idsoggetti) AS Qconduttori ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttori.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_3.idsoggetti, SUM(movimenti_3.moviimpo) AS moviimpo2pre FROM cnd" + SkinTB + "movimenti AS movimenti_3 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_3 ON movimenti_3.idmovimenti = relmovi_3.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_3 ON movimenti_3.idattivita = forniattivita_3.idattivita WHERE (relmovi_3.moviriparti = 1) AND (forniattivita_3.fornigruppo = 2) AND (movimenti_3.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_3.idsoggetti) AS Qconduttoripre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttoripre.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_2.idsoggetti, SUM(movimenti_2.moviimpo) AS moviimpo1 FROM cnd" + SkinTB + "movimenti AS movimenti_2 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_2 ON movimenti_2.idmovimenti = relmovi_2.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_2 ON movimenti_2.idattivita = forniattivita_2.idattivita WHERE (relmovi_2.moviriparti = 1) AND (forniattivita_2.fornigruppo = 1) AND (movimenti_2.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "') GROUP BY relmovi_2.idsoggetti) AS Qproprieta ON cnd" + SkinTB + "soggetti.idsoggetti = Qproprieta.idsoggetti LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT relmovi_1.idsoggetti, SUM(movimenti_1.moviimpo) AS moviimpo1pre FROM cnd" + SkinTB + "movimenti AS movimenti_1 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_1 ON movimenti_1.idmovimenti = relmovi_1.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_1 ON movimenti_1.idattivita = forniattivita_1.idattivita WHERE (relmovi_1.moviriparti = 1) AND (forniattivita_1.fornigruppo = 1) AND (movimenti_1.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_1.idsoggetti) AS Qproprietapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qproprietapre.idsoggetti WHERE (cnd" + SkinTB + "unita.idunita = " + IDunita + ") ";
        queryString = queryString + "GROUP BY cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(Qproprieta.moviimpo1, 0), ISNULL(Qproprietapre.moviimpo1pre, 0), ISNULL(Qconduttori.moviimpo2, 0), ISNULL(Qconduttoripre.moviimpo2pre, 0), ISNULL(Qriscalda.moviimpo3, 0), ISNULL(Qriscaldapre.moviimpo3pre, 0), ISNULL(Qriscalda.moviimpo3sub, 0), ISNULL(Qriscaldapre.moviimpo3subpre, 0), ISNULL(Qascensore.moviimpo4, 0), ISNULL(Qascensorepre.moviimpo4pre, 0), ISNULL(Qacqua.moviimpo5, 0), ISNULL(Qacquapre.moviimpo5pre, 0), ISNULL(Qacqua.moviimpo5sub, 0), ISNULL(Qacquapre.moviimpo5subpre, 0), ISNULL(Qconduttorisub.moviimpo6, 0), ISNULL(Qconduttorisubpre.moviimpo6pre, 0), ISNULL(Qversamenti.moviimpo8, 0), ISNULL(Qversamentipre.moviimpo8pre, 0), cnd" + SkinTB + "unitarel.unitareltipo";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();

        DGsaldounita.DataSource = drd;
        DGsaldounita.DataBind();

        conn.Close();
    }
    protected void DGsaldounita_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            int vunitamillecondo = 0;
            int vunitamilleasce = 0;
            decimal moviinp7 = 0;
            decimal moviinp5 = 0;
            decimal moviinp9 = 0;
            vunitamillecondo = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "unitamillecondo").ToString().Trim());
            vunitamilleasce = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "unitamilleasce").ToString().Trim());
            if (Totmch2o != 0)
            {
                moviinp5 = Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo5").ToString().Trim()) * Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "moviimpo5sub").ToString().Trim()) / Totmch2o;
            }
            moviinp7 = Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo1pre").ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo2pre").ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo6pre").ToString().Trim()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo3pre").ToString().Trim()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo4pre").ToString().Trim()) * vunitamilleasce / 10000 - Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo8pre").ToString().Trim());
            if (Totmch2opre != 0)
            {
                moviinp7 = moviinp7 + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo5pre").ToString().Trim()) * Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "moviimpo5subpre").ToString().Trim()) / Totmch2opre;
            }
            moviinp9 = Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo1").ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo2").ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo6").ToString().Trim()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo3").ToString().Trim()) + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo4").ToString().Trim()) * vunitamilleasce / 10000 + moviinp5 + moviinp7 + Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "moviimpo8").ToString().Trim());

            ((Label)e.Item.FindControl("LbDGsaldounita1")).Text = DataBinder.Eval(e.Item.DataItem, "soggettidenome").ToString().Trim() ;
            ((Label)e.Item.FindControl("LbDGsaldounita2")).Text = Tx_formatt_leave(moviinp7.ToString());
            ((Label)e.Item.FindControl("LbDGsaldounita3")).Text = Tx_formatt_leave(moviinp9.ToString());
            vLBtotalesaldounita += moviinp9;
            if (moviinp7 < 0)
            {
                ((Label)e.Item.FindControl("LbDGsaldounita2")).ForeColor = System.Drawing.Color.Red;
            }
            if (moviinp9 < 0)
            {
                ((Label)e.Item.FindControl("LbDGsaldounita3")).ForeColor = System.Drawing.Color.Red;
            }

        }
    }
    private void DGsaldostraordi_bind(int IDunita)
    {

    }
    protected void DGsaldostraordi_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {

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