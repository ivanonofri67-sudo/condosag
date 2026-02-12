using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;

public partial class AjaxTPMriepipreventivo : System.Web.UI.Page
{    
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public DateTime vDPcondoeserciiniBK;
    public DateTime vDPcondoesercifinBK;
    public string titpreve;
    public string titrata1;
    public string titrata2;
    public string titrata3;
    public string titrata4;
    public string titrata5;
    public string titrata6;
    public string titrata7;
    public string titrata8;
    public int idesercizio;
    public int idpreve;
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

            
        
        SqlCommand cmd;
        SqlDataReader drd;
        string queryString;
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        idesercizio = Convert.ToInt32("0" + Request.QueryString["idesercizio"]);
        vDPcondoeserciiniBK = Convert.ToDateTime(Request.QueryString["vDPcondoeserciiniBK"]);
        vDPcondoesercifinBK = Convert.ToDateTime(Request.QueryString["vDPcondoesercifinBK"]);
        TXspesemil.Text = Tx_formatt_leave(Convert.ToDecimal(Request.QueryString["TXspesemil"].Replace(".", ",")).ToString().Replace(",", "."));
        TXspeseasc.Text = Tx_formatt_leave(Convert.ToDecimal(Request.QueryString["TXspeseasc"].Replace(".", ",")).ToString().Replace(",", "."));
        TXspeseris.Text = Tx_formatt_leave(Convert.ToDecimal(Request.QueryString["TXspeseris"].Replace(".", ",")).ToString().Replace(",", "."));
        TXspesh2o.Text = Tx_formatt_leave(Convert.ToDecimal(Request.QueryString["TXspesh2o"].Replace(".", ",")).ToString().Replace(",", "."));
        idpreve = 0;
        

        if (Request.QueryString["ope"].Trim() == "E")
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "xxx", "alert(" + idesercizio + ");", true);
            queryString = "SELECT idpreve FROM cnd" + SkinTB + "preve WHERE (idesercizio = " + idesercizio + ") AND (idcondominio = " + idcondominio + ")";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                idpreve = Convert.ToInt32(drd["idpreve"]);
            }
            conn.Close();
            if (idpreve == 0)
            {
                queryString = "INSERT INTO cnd" + SkinTB + "preve ( idcondominio, idesercizio, spesemil, speseasc, speseris, spesh2o) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6)";
            }
            else
            {
                queryString = "UPDATE cnd" + SkinTB + "preve SET idcondominio = @Mypara1, idesercizio = @Mypara2, spesemil = @Mypara3, speseasc = @Mypara4, speseris = @Mypara5, spesh2o = @Mypara6 WHERE (idpreve = " + idpreve + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", idcondominio);
            comandoSQL.Parameters.AddWithValue("@Mypara2", idesercizio);
            comandoSQL.Parameters.AddWithValue("@Mypara3", System.Convert.ToDecimal(TXspesemil.Text.Replace(",", "").Replace(".", ",")));
            comandoSQL.Parameters.AddWithValue("@Mypara4", System.Convert.ToDecimal(TXspeseasc.Text.Replace(",", "").Replace(".", ",")));
            comandoSQL.Parameters.AddWithValue("@Mypara5", System.Convert.ToDecimal(TXspeseris.Text.Replace(",", "").Replace(".", ",")));
            comandoSQL.Parameters.AddWithValue("@Mypara6", System.Convert.ToDecimal(TXspesh2o.Text.Replace(",", "").Replace(".", ",")));
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            if (idpreve == 0)
            {
                cmd = new SqlCommand("SELECT MAX(idpreve) as mmax FROM cnd" + SkinTB + "preve ", conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    idpreve = Convert.ToInt32("0" + drd["mmax"].ToString().Trim());
                }
                conn.Close();
            };
        }


        queryString = "SELECT idpreve, spesemil, speseasc, speseris, spesh2o FROM cnd" + SkinTB + "preve WHERE (idesercizio = " + idesercizio + ") AND (idcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            idpreve = Convert.ToInt32(drd["idpreve"]);
            TXspesemil.Text = Tx_formatt_leave(Convert.ToDecimal(drd["spesemil"]).ToString().Replace(",", "."));
            TXspeseasc.Text = Tx_formatt_leave(Convert.ToDecimal(drd["speseasc"]).ToString().Replace(",", "."));
            TXspeseris.Text = Tx_formatt_leave(Convert.ToDecimal(drd["speseris"]).ToString().Replace(",", "."));
            TXspesh2o.Text = Tx_formatt_leave(Convert.ToDecimal(drd["spesh2o"]).ToString().Replace(",", "."));

        }
        conn.Close();
        if (idpreve == 0)
        {
            TXspesemil.Style.Add("background-color", "#FF0000");
            TXspeseasc.Style.Add("background-color", "#FF0000");
            TXspeseris.Style.Add("background-color", "#FF0000");
            TXspesh2o.Style.Add("background-color", "#FF0000");
        }
        else
        {
            TXspesemil.Style.Add("background-color", "#00FF00");
            TXspeseasc.Style.Add("background-color", "#00FF00");
            TXspeseris.Style.Add("background-color", "#00FF00");
            TXspesh2o.Style.Add("background-color", "#00FF00");
        }

        titpreve = Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString() + "/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString();
        titrata1 = "30/09/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString();
        titrata2 = "31/10/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString();
        titrata3 = "30/11/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString();
        titrata4 = "31/12/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString();
        titrata5 = "30/01/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString();
        titrata6 = "28/02/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString();
        titrata7 = "31/03/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString();
        titrata8 = "30/04/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString();


        string vesedataape = "";
        string vesedatachiu = "";
        queryString = "SELECT idcondominio, esedataape, esedatachiu, esechiu FROM cnd" + SkinTB + "esercizio WHERE(esechiu = 1) AND (idcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            vesedataape = Convert.ToDateTime(drd["esedataape"]).ToString("yyyy-MM-dd HH:mm:ss");
            vesedatachiu = Convert.ToDateTime(drd["esedatachiu"]).ToString("yyyy-MM-dd HH:mm:ss");
        }
        conn.Close();
        if (vesedataape != "")
        {
            queryString = "SELECT SUM(moviimpo) AS impo FROM movimenti WHERE(moviriparti = 1) AND(idcondominio = 1) AND(movidatacompe BETWEEN '" + vesedataape + "' AND '" + vesedatachiu + "')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                HIspesemilconsu.Value = Tx_formatt_leave(Convert.ToDecimal(drd["impo"].ToString().Trim()).ToString());
                BTspesemilconsu.InnerHtml = HIspesemilconsu.Value;
            }
            conn.Close();
            queryString = "SELECT SUM(moviimpo) AS impo FROM movimenti WHERE(moviriparti = 2) AND(idcondominio = 1) AND(movidatacompe BETWEEN '" + vesedataape + "' AND '" + vesedatachiu + "')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                HIspeseascconsu.Value = Tx_formatt_leave(Convert.ToDecimal(drd["impo"].ToString().Trim()).ToString());
                BTspeseascconsu.InnerHtml = HIspesemilconsu.Value;
            }
            conn.Close();
            queryString = "SELECT SUM(moviimpo) AS impo FROM movimenti WHERE(moviriparti = 3) AND(idcondominio = 1) AND(movidatacompe BETWEEN '" + vesedataape + "' AND '" + vesedatachiu + "')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                HIspesh2oconsu.Value = Tx_formatt_leave(Convert.ToDecimal(drd["impo"].ToString().Trim()).ToString());
                BTspesh2oconsu.InnerHtml = HIspesemilconsu.Value;
            }
            conn.Close();
            queryString = "SELECT SUM(moviimpo) AS impo FROM movimenti WHERE(moviriparti = 4) AND(idcondominio = 1) AND(movidatacompe BETWEEN '" + vesedataape + "' AND '" + vesedatachiu + "')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                HIspeserisconsu.Value = Tx_formatt_leave(Convert.ToDecimal(drd["impo"].ToString().Trim()).ToString());
                BTspeserisconsu.InnerHtml = HIspesemilconsu.Value;
            }
            conn.Close();
            if (Convert.ToDateTime(vesedataape).Year == Convert.ToDateTime(vesedatachiu).Year)
            {
                LBesepre.InnerHtml = "esercizio precedente " +  Convert.ToDateTime(vesedataape).Year;
            }
            else
            {
                LBesepre.InnerHtml = "esercizio precedente " + Convert.ToDateTime(vesedataape).Year + "/" + Convert.ToDateTime(vesedatachiu).Year;
            }

        }
        else
        {
            BTspesemilconsu.InnerHtml = "0.00";
            HIspesemilconsu.Value = "0.00";
            BTspeseascconsu.InnerHtml = "0.00";
            HIspeseascconsu.Value = "0.00";
            BTspeserisconsu.InnerHtml = "0.00";
            HIspeserisconsu.Value = "0.00";
            BTspesh2oconsu.InnerHtml = "0.00";
            HIspesh2oconsu.Value = "0.00";
            LBesepre.InnerHtml = "nesun esercizio precedente chiuso";
            LBesepre.Style.Add("color", "#FF0000");
            disabconsu.Style.Add("display", "block");
            TXspeseris.Enabled = false;
            TXspesh2o.Enabled = false;
            TXspeseris.Style.Add("background-color", "#e2e2e2");
            TXspesh2o.Style.Add("background-color", "#e2e2e2");



        }




        DGriepipreventivo_bind();
    }
    protected void DGriepipreventivo_bind()
    {
        string queryString = "";
        string vcondostrucodpala = "";
        string vcondostrucodscala = "";
        decimal preve1 = 0;
        decimal preve2 = 0;
        int vunitamillecondo = 0;
        int vunitamilleasce = 0;
        decimal totpreve1 = 0;
        decimal totpreve2 = 0;
        decimal totrata = 0;

        int vunitareltipo = 0;
        int vTotmch2opre = 0;
        int vTotmch2o = 0;

        string vunitareltipotxt = "";
        string vdataeseini = Convert.ToDateTime(vDPcondoeserciiniBK).ToString("yyyy-MM-dd HH:mm:ss");
        //string vdataeseini = Convert.ToDateTime("22/02/2016").ToString("yyyy-MM-dd HH:mm:ss");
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
            vTotmch2o = Convert.ToInt32(drd["Totmch2o"].ToString().Trim());
        }
        conn.Close();

        queryString = "SELECT ISNULL(SUM(derivedtbl_1.moviimpo5sub), 0) AS Totmch2o FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, SUM(cnd" + SkinTB + "relmovi.relmovih2o) AS moviimpo5sub FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "movimenti.idmovimenti = cnd" + SkinTB + "relmovi.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "movimenti.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 3) AND (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idsoggetti) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            vTotmch2opre = Convert.ToInt32(drd["Totmch2o"].ToString().Trim());
        }
        conn.Close();

        //queryString = "SELECT cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "unita.idunita, derivedtbl_1.unitareltipo, derivedtbl_1.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(derivedtbl_2.impototmovi4, 0) AS impototmovi4, ISNULL(derivedtbl_2.impounimovi4, 0) AS impounimovi4, ISNULL(derivedtbl_3.h2otot, 0) AS h2otot FROM cnd" + SkinTB + "condostruttura INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "condostruttura.IDcondostruttura = cnd" + SkinTB + "unita.idcondostruttura INNER JOIN (SELECT unitarel_1.idunita, soggetti_1.soggettidenome, unitarel_1.unitareltipo, soggetti_1.idsoggetti FROM cnd" + SkinTB + "unitarel AS unitarel_1 LEFT OUTER JOIN cnd" + SkinTB + "soggetti AS soggetti_1 ON unitarel_1.idsoggetto = soggetti_1.idsoggetti WHERE(unitarel_1.unitarelal < '05/01/1901')) AS derivedtbl_1 ON cnd" + SkinTB + "unita.idunita = derivedtbl_1.idunita AND cnd" + SkinTB + "unita.unitaattmovi = derivedtbl_1.unitareltipo LEFT OUTER JOIN (SELECT SUM(relmovi_1.relmovih2o) AS h2otot, relmovi_1.idsoggetti, relmovi_1.idunita FROM cnd" + SkinTB + "relmovi AS relmovi_1 INNER JOIN cnd" + SkinTB + "movimenti AS movimenti_1 ON relmovi_1.idmovimenti = movimenti_1.idmovimenti WHERE(relmovi_1.moviriparti = 3) AND(movimenti_1.movidatacompe BETWEEN '01/01/1901' AND '20/02/2016') GROUP BY relmovi_1.idsoggetti, relmovi_1.idunita) AS derivedtbl_3 ON derivedtbl_1.idsoggetti = derivedtbl_3.idsoggetti AND cnd" + SkinTB + "unita.idunita = derivedtbl_3.idunita LEFT OUTER JOIN (SELECT SUM(cnd" + SkinTB + "movimenti.moviimpo) AS impototmovi4, SUM(cnd" + SkinTB + "relmovi.relmoviriscalda) AS impounimovi4, cnd" + SkinTB + "relmovi.idunita, cnd" + SkinTB + "relmovi.idsoggetti FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE(cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '01/01/1901' AND '20/02/2016') GROUP BY cnd" + SkinTB + "relmovi.idunita, cnd" + SkinTB + "relmovi.moviriparti, cnd" + SkinTB + "relmovi.idsoggetti HAVING(cnd" + SkinTB + "relmovi.moviriparti = 4)) AS derivedtbl_2 ON cnd" + SkinTB + "unita.idunita = derivedtbl_2.idunita AND derivedtbl_1.idsoggetti = derivedtbl_2.idsoggetti WHERE(cnd" + SkinTB + "condostruttura.IDcondominio = "+ idcondominio + ")";
        queryString = "SELECT cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "unita.idunita, derivedtbl_1.unitareltipo, derivedtbl_1.soggettidenome, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, ISNULL(derivedtbl_2.impototmovi4, 0) AS impototmovi4, ISNULL(derivedtbl_2.impounimovi4, 0) AS impounimovi4, ISNULL(derivedtbl_3.h2otot, 0) AS h2otot, ISNULL(derivedtbl_4.moviimpo1pre, 0) AS moviimpo1pre, ISNULL(derivedtbl_4.moviimpo2pre, 0) AS moviimpo2pre, ISNULL(derivedtbl_4.moviimpo3pre, 0) AS moviimpo3pre, ISNULL(derivedtbl_4.moviimpo3subpre, 0) AS moviimpo3subpre, ISNULL(derivedtbl_4.moviimpo4pre, 0) AS moviimpo4pre, ISNULL(derivedtbl_4.moviimpo5pre, 0) AS moviimpo5pre, ISNULL(derivedtbl_4.moviimpo5subpre, 0) AS moviimpo5subpre, ISNULL(derivedtbl_4.moviimpo6pre, 0) AS moviimpo6pre, ISNULL(derivedtbl_4.moviimpo8pre, 0) AS moviimpo8pre, ISNULL(derivedtbl_4.unitareltipo, 0) AS preunitareltipo FROM cnd" + SkinTB + "condostruttura INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "condostruttura.IDcondostruttura = cnd" + SkinTB + "unita.idcondostruttura INNER JOIN ";
        queryString += "(SELECT unitarel_1.idunita, soggetti_1.soggettidenome, unitarel_1.unitareltipo, soggetti_1.idsoggetti FROM cnd" + SkinTB + "unitarel AS unitarel_1 LEFT OUTER JOIN cnd" + SkinTB + "soggetti AS soggetti_1 ON unitarel_1.idsoggetto = soggetti_1.idsoggetti WHERE (unitarel_1.unitarelal < '02/01/1901')) AS derivedtbl_1 ON cnd" + SkinTB + "unita.idunita = derivedtbl_1.idunita AND cnd" + SkinTB + "unita.unitaattmovi = derivedtbl_1.unitareltipo LEFT OUTER JOIN ";
        queryString += "(SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "unitarel.idunita, Qproprietapre.moviimpo1pre, Qconduttoripre.moviimpo2pre, Qriscaldapre.moviimpo3pre, Qriscaldapre.moviimpo3subpre, Qascensorepre.moviimpo4pre, Qacquapre.moviimpo5pre, Qacquapre.moviimpo5subpre, Qconduttorisubpre.moviimpo6pre, Qversamentipre.moviimpo8pre, cnd" + SkinTB + "unitarel.unitareltipo FROM cnd" + SkinTB + "unitarel INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_2 ON cnd" + SkinTB + "soggetti.idsoggetti = relmovi_2.idsoggetti LEFT OUTER JOIN ";
        queryString += "(SELECT relmovi_13.idsoggetti, SUM(movimenti_13.moviimpo) AS moviimpo8pre FROM cnd" + SkinTB + "movimenti AS movimenti_13 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_13 ON movimenti_13.idmovimenti = relmovi_13.idmovimenti WHERE (relmovi_13.moviriparti = 5) AND (movimenti_13.idattivita = 92) AND (movimenti_13.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_13.idsoggetti) AS Qversamentipre ON cnd" + SkinTB + "soggetti.idsoggetti = Qversamentipre.idsoggetti LEFT OUTER JOIN ";
        queryString += "(SELECT relmovi_11.idsoggetti, SUM(movimenti_11.moviimpo) AS moviimpo6pre FROM cnd" + SkinTB + "movimenti AS movimenti_11 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_11 ON movimenti_11.idmovimenti = relmovi_11.idmovimenti WHERE (relmovi_11.moviriparti = 5) AND (movimenti_11.idattivita = 91) AND (movimenti_11.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_11.idsoggetti) AS Qconduttorisubpre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttorisubpre.idsoggetti LEFT OUTER JOIN ";
        queryString += "(SELECT relmovi_9.idsoggetti, SUM(movimenti_9.moviimpo) AS moviimpo5pre, SUM(relmovi_9.relmovih2o) AS moviimpo5subpre FROM cnd" + SkinTB + "movimenti AS movimenti_9 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_9 ON movimenti_9.idmovimenti = relmovi_9.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_7 ON movimenti_9.idattivita = forniattivita_7.idattivita WHERE (relmovi_9.moviriparti = 3) AND (forniattivita_7.fornigruppo = 3) AND (movimenti_9.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_9.idsoggetti) AS Qacquapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qacquapre.idsoggetti LEFT OUTER JOIN ";
        queryString += "(SELECT relmovi_7.idsoggetti, SUM(movimenti_7.moviimpo) AS moviimpo4pre FROM cnd" + SkinTB + "movimenti AS movimenti_7 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_7 ON movimenti_7.idmovimenti = relmovi_7.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_5 ON movimenti_7.idattivita = forniattivita_5.idattivita WHERE (relmovi_7.moviriparti = 2) AND (forniattivita_5.fornigruppo = 5) AND (movimenti_7.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_7.idsoggetti) AS Qascensorepre ON cnd" + SkinTB + "soggetti.idsoggetti = Qascensorepre.idsoggetti LEFT OUTER JOIN ";
        queryString += "(SELECT relmovi_5.idsoggetti, SUM(relmovi_5.relmoviriscalda) AS moviimpo3pre, SUM(relmovi_5.relmoviriscamc) AS moviimpo3subpre FROM cnd" + SkinTB + "movimenti AS movimenti_5 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_5 ON movimenti_5.idmovimenti = relmovi_5.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS cnd" + SkinTB + "forniattivita ON movimenti_5.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE (relmovi_5.moviriparti = 4) AND (cnd" + SkinTB + "forniattivita.fornigruppo = 4) AND (movimenti_5.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_5.idsoggetti) AS Qriscaldapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qriscaldapre.idsoggetti LEFT OUTER JOIN ";
        queryString += "(SELECT relmovi_3.idsoggetti, SUM(movimenti_3.moviimpo) AS moviimpo2pre FROM cnd" + SkinTB + "movimenti AS movimenti_3 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_3 ON movimenti_3.idmovimenti = relmovi_3.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_3 ON movimenti_3.idattivita = forniattivita_3.idattivita WHERE (relmovi_3.moviriparti = 1) AND (forniattivita_3.fornigruppo = 2) AND (movimenti_3.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_3.idsoggetti) AS Qconduttoripre ON cnd" + SkinTB + "soggetti.idsoggetti = Qconduttoripre.idsoggetti LEFT OUTER JOIN ";
        queryString += "(SELECT relmovi_1.idsoggetti, SUM(movimenti_1.moviimpo) AS moviimpo1pre FROM cnd" + SkinTB + "movimenti AS movimenti_1 INNER JOIN cnd" + SkinTB + "relmovi AS relmovi_1 ON movimenti_1.idmovimenti = relmovi_1.idmovimenti INNER JOIN cnd" + SkinTB + "forniattivita AS forniattivita_1 ON movimenti_1.idattivita = forniattivita_1.idattivita WHERE(relmovi_1.moviriparti = 1) AND (forniattivita_1.fornigruppo = 1) AND (movimenti_1.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_1.idsoggetti) AS Qproprietapre ON cnd" + SkinTB + "soggetti.idsoggetti = Qproprietapre.idsoggetti GROUP BY cnd" + SkinTB + "soggetti.idsoggetti, Qproprietapre.moviimpo1pre, Qconduttoripre.moviimpo2pre, Qriscaldapre.moviimpo3pre, Qriscaldapre.moviimpo3subpre, Qascensorepre.moviimpo4pre, Qacquapre.moviimpo5pre, Qacquapre.moviimpo5subpre, Qconduttorisubpre.moviimpo6pre, Qversamentipre.moviimpo8pre, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "unitarel.idunita) AS derivedtbl_4 ON derivedtbl_1.idsoggetti = derivedtbl_4.idsoggetti AND cnd" + SkinTB + "unita.idunita = derivedtbl_4.idunita LEFT OUTER JOIN ";
        queryString += "(SELECT SUM(relmovi_1.relmovih2o) AS h2otot, relmovi_1.idsoggetti, relmovi_1.idunita FROM cnd" + SkinTB + "relmovi AS relmovi_1 INNER JOIN cnd" + SkinTB + "movimenti AS movimenti_1 ON relmovi_1.idmovimenti = movimenti_1.idmovimenti WHERE (relmovi_1.moviriparti = 3) AND (movimenti_1.movidatacompe < '" + vdataeseini + "') GROUP BY relmovi_1.idsoggetti, relmovi_1.idunita) AS derivedtbl_3 ON derivedtbl_1.idsoggetti = derivedtbl_3.idsoggetti AND cnd" + SkinTB + "unita.idunita = derivedtbl_3.idunita LEFT OUTER JOIN ";
        queryString += "(SELECT SUM(cnd" + SkinTB + "movimenti.moviimpo) AS impototmovi4, SUM(cnd" + SkinTB + "relmovi.relmoviriscalda) AS impounimovi4, cnd" + SkinTB + "relmovi.idunita, cnd" + SkinTB + "relmovi.idsoggetti FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE (cnd" + SkinTB + "movimenti.movidatacompe < '" + vdataeseini + "') GROUP BY cnd" + SkinTB + "relmovi.idunita, cnd" + SkinTB + "relmovi.moviriparti, cnd" + SkinTB + "relmovi.idsoggetti HAVING (cnd" + SkinTB + "relmovi.moviriparti = 4)) AS derivedtbl_2 ON cnd" + SkinTB + "unita.idunita = derivedtbl_2.idunita AND derivedtbl_1.idsoggetti = derivedtbl_2.idsoggetti WHERE(cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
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
                values.Add(new Evaluation_DGriepipreventivo("0", "", "TOTALE", Tx_formatt_leave(totpreve1.ToString()), Tx_formatt_leave(totpreve2.ToString()), Tx_formatt_leave((totpreve1 + totpreve2).ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString())));
                totpreve1 = 0;
                totpreve2 = 0;
                totrata = 0;

            }
            vcondostrucodscala = drd["condostrucodscala"].ToString().Trim();
            vunitareltipo = Convert.ToInt32(drd["unitareltipo"].ToString().Trim());
            vunitamillecondo = Convert.ToInt32(drd["unitamillecondo"].ToString().Trim());
            vunitamilleasce = Convert.ToInt32(drd["unitamilleasce"].ToString().Trim());
            if (vunitareltipo == 1) { vunitareltipotxt = "Pr "; }
            if (vunitareltipo == 2) { vunitareltipotxt = "Inq "; }
            if (vunitareltipo == 3) { vunitareltipotxt = "Usuf "; }
            if (vunitareltipo == 4) { vunitareltipotxt = "Altro "; }
            preve2 = Convert.ToDecimal(drd["moviimpo1pre"].ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(drd["moviimpo2pre"].ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(drd["moviimpo6pre"].ToString().Trim()) + Convert.ToDecimal(drd["moviimpo3pre"].ToString().Trim()) + Convert.ToDecimal(drd["moviimpo4pre"].ToString().Trim()) * vunitamilleasce / 10000 + Convert.ToDecimal(drd["moviimpo8pre"].ToString().Trim()); ;
            if (vTotmch2opre != 0)
            {
                preve2 = preve2 + Convert.ToDecimal(drd["moviimpo5pre"].ToString().Trim()) * Convert.ToInt32(drd["moviimpo5subpre"].ToString().Trim()) / vTotmch2opre;
            }
            preve1 = (Convert.ToDecimal(TXspesemil.Text.Trim().Replace(",","").Replace(".", ",")) * vunitamillecondo / 10000) + (Convert.ToDecimal(TXspeseasc.Text.Trim().Replace(",", "").Replace(".", ",")) * vunitamilleasce / 10000); 
            if (Convert.ToDecimal(drd["impototmovi4"].ToString().Trim()) != 0)
            {
                preve1 += (Convert.ToDecimal(drd["impounimovi4"].ToString().Trim()) * Convert.ToDecimal(TXspeseris.Text.Trim().Replace(",", "").Replace(".", ",")) / Convert.ToDecimal(drd["impototmovi4"].ToString().Trim()));
            }
            if (vTotmch2o != 0)
            {
                preve1 += (Convert.ToDecimal(TXspesh2o.Text.Trim().Replace(",", "").Replace(".", ",")) * Convert.ToInt32(drd["h2otot"].ToString().Trim()) / vTotmch2o);
            }
            totpreve1 += preve1;
            totpreve2 += preve2;
            totrata += ((preve1 + preve2) / 8);

            values.Add(new Evaluation_DGriepipreventivo(drd["idunita"].ToString().Trim(), vunitareltipotxt + drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim(), drd["soggettidenome"].ToString().Trim(), Tx_formatt_leave(preve1.ToString()), Tx_formatt_leave(preve2.ToString()), Tx_formatt_leave((preve1 + preve2).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), Tx_formatt_leave(((preve1 + preve2) / 8).ToString())));

            



        }
        values.Add(new Evaluation_DGriepipreventivo("0", "", "TOTALE", Tx_formatt_leave(totpreve1.ToString()), Tx_formatt_leave(totpreve2.ToString()), Tx_formatt_leave((totpreve1 + totpreve2).ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString()), Tx_formatt_leave(totrata.ToString())));
        DGriepipreventivo.DataSource = values;
        DGriepipreventivo.DataBind();
        conn.Close();
    }

    protected void DGriepipreventivo_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGriepipreventivo1")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo1").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo2")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo2").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo3")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo3").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo4")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo4").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo5")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo5").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo6")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo6").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo7")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo7").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo8")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo8").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo9")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo9").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo10")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo10").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo11")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo11").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo12")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo12").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGriepipreventivo13")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGriepipreventivo13").ToString().Trim();
        }
    }
    public class Evaluation_DGriepipreventivo
    {

        private string LbDGidpreventivo;
        private string LbDGriepipreventivo1;
        private string LbDGriepipreventivo2;
        private string LbDGriepipreventivo3;
        private string LbDGriepipreventivo4;
        private string LbDGriepipreventivo5;
        private string LbDGriepipreventivo6;
        private string LbDGriepipreventivo7;
        private string LbDGriepipreventivo8;
        private string LbDGriepipreventivo9;
        private string LbDGriepipreventivo10;
        private string LbDGriepipreventivo11;
        private string LbDGriepipreventivo12;
        private string LbDGriepipreventivo13;



        public Evaluation_DGriepipreventivo(string LbDGidpreventivo, string LbDGriepipreventivo1, string LbDGriepipreventivo2, string LbDGriepipreventivo3, string LbDGriepipreventivo4, string LbDGriepipreventivo5, string LbDGriepipreventivo6, string LbDGriepipreventivo7, string LbDGriepipreventivo8, string LbDGriepipreventivo9, string LbDGriepipreventivo10, string LbDGriepipreventivo11, string LbDGriepipreventivo12, string LbDGriepipreventivo13)
        {
            this.LbDGidpreventivo = LbDGidpreventivo;
            this.LbDGriepipreventivo1 = LbDGriepipreventivo1;
            this.LbDGriepipreventivo2 = LbDGriepipreventivo2;
            this.LbDGriepipreventivo3 = LbDGriepipreventivo3;
            this.LbDGriepipreventivo4 = LbDGriepipreventivo4;
            this.LbDGriepipreventivo5 = LbDGriepipreventivo5;
            this.LbDGriepipreventivo6 = LbDGriepipreventivo6;
            this.LbDGriepipreventivo7 = LbDGriepipreventivo7;
            this.LbDGriepipreventivo8 = LbDGriepipreventivo8;
            this.LbDGriepipreventivo9 = LbDGriepipreventivo9;
            this.LbDGriepipreventivo10 = LbDGriepipreventivo10;
            this.LbDGriepipreventivo11 = LbDGriepipreventivo11;
            this.LbDGriepipreventivo12 = LbDGriepipreventivo12;
            this.LbDGriepipreventivo13 = LbDGriepipreventivo13;


        }

        public string LBDGidpreventivo
        {
            get
            {
                return LbDGidpreventivo;
            }
        }
        public string LBDGriepipreventivo1
        {
            get
            {
                return LbDGriepipreventivo1;
            }
        }

        public string LBDGriepipreventivo2
        {
            get
            {
                return LbDGriepipreventivo2;
            }
        }
        public string LBDGriepipreventivo3
        {
            get
            {
                return LbDGriepipreventivo3;
            }
        }
        public string LBDGriepipreventivo4
        {
            get
            {
                return LbDGriepipreventivo4;
            }
        }
        public string LBDGriepipreventivo5
        {
            get
            {
                return LbDGriepipreventivo5;
            }
        }
        public string LBDGriepipreventivo6
        {
            get
            {
                return LbDGriepipreventivo6;
            }
        }
        public string LBDGriepipreventivo7
        {
            get
            {
                return LbDGriepipreventivo7;
            }
        }
        public string LBDGriepipreventivo8
        {
            get
            {
                return LbDGriepipreventivo8;
            }
        }
        public string LBDGriepipreventivo9
        {
            get
            {
                return LbDGriepipreventivo9;
            }
        }
        public string LBDGriepipreventivo10
        {
            get
            {
                return LbDGriepipreventivo10;
            }
        }
        public string LBDGriepipreventivo11
        {
            get
            {
                return LbDGriepipreventivo11;
            }
        }
        public string LBDGriepipreventivo12
        {
            get
            {
                return LbDGriepipreventivo12;
            }
        }
        public string LBDGriepipreventivo13
        {
            get
            {
                return LbDGriepipreventivo13;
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
        return data.Year + ("00" + data.Month).Substring(("00" + data.Month).Length - 2, 2) + ("00" + data.Day).Substring(("00" + data.Day).Length - 2, 2);
    }
}