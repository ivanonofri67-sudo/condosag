using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;


public partial class PDFpreve : System.Web.UI.Page
{    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idesercizio;
    public DateTime vDPcondoeserciiniBK;
    public DateTime vDPcondoesercifinBK;
    public string titolocondominio;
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
        decimal spesemil = 0;
        decimal speseasc = 0;
        decimal speseris = 0;
        decimal spesh2o = 0;
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        idesercizio = Convert.ToInt32("0" + Request.QueryString["idesercizio"]);
        vDPcondoeserciiniBK = Convert.ToDateTime(Request.QueryString["vDPcondoeserciiniBK"]);
        vDPcondoesercifinBK = Convert.ToDateTime(Request.QueryString["vDPcondoesercifinBK"]);
        titolocondominio = "Condominio " + Request.QueryString["condominio"] + " - prospetto rate preventivo " + vDPcondoeserciiniBK.Year + " - ";
        if (vDPcondoesercifinBK.Year == 1900) { titolocondominio += DateTime.Now.Year; } else { titolocondominio += vDPcondoesercifinBK.Year; }
        string filelogo = @"image/LO_id" + SkinTB + ".jpg";
        if (!File.Exists(filelogo))
        {
            filelogo = @"image/LO_idND.jpg";
        }
        Document doc = new Document();
        MemoryStream FS = new MemoryStream();
        PdfWriter writer = PdfWriter.GetInstance(doc, FS);
        doc.Open();
        //iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Server.MapPath("image/LO_id" + SkinTB + ".jpg"));
        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Server.MapPath(filelogo));
        logo.SetAbsolutePosition(5, 530);
        logo.ScaleAbsolute(200, 60);
        PdfContentByte cb = writer.DirectContent;
        BaseFont bfTit = BaseFont.CreateFont(BaseFont.TIMES_ITALIC, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        float yriga = 485.0F;
        doc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
        doc.NewPage();
        doc.Add(logo);

        cb.Rectangle(5.0F, yriga + 30, 775.0F, 15.0F);
        cb.Rectangle(5.0F, yriga, 40.0F, 30.0F);
        cb.Rectangle(45.0F, yriga, 185.0F, 30.0F);
        cb.Rectangle(230.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(280.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(330.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(380.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(430.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(480.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(530.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(580.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(630.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(680.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(730.0F, yriga, 50.0F, 30.0F);

        cb.SetGrayFill(0.9F);
        cb.FillStroke();
        cb.BeginText();
        cb.SetColorFill(Color.BLACK);
        cb.SetFontAndSize(bfTit, 10);
        cb.ShowTextAligned(1, titolocondominio, 400.0F, yriga + 34, 0);
        cb.SetFontAndSize(bfTit, 8);
        cb.ShowTextAligned(1, "Unità", 25.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Soggetto", 137.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Preventivo", 255.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString() + "/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 255.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "Saldi di fine", 305.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Eser.Prec.", 305.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "TOTALE", 355.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "RATA N°1", 405.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "30/09/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 405.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "RATA N°2", 455.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "31/10/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 455.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "RATA N°3", 505.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "30/11/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 505.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "RATA N°4", 555.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "31/12/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 555.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "RATA N°5", 605.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "30/01/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 605.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "RATA N°6", 655.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "28/02/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 655.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "RATA N°7", 705.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "31/03/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 705.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "RATA N°8", 755.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "30/04/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 755.0F, yriga + 9, 0);

        cb.EndText();
        queryString = "SELECT idpreve, spesemil, speseasc, speseris, spesh2o FROM cnd" + SkinTB + "preve WHERE (idesercizio = " + idesercizio + ") AND (idcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            //idpreve = Convert.ToInt32(drd["idpreve"]);
            spesemil = Convert.ToDecimal(drd["spesemil"]);
            speseasc = Convert.ToDecimal(drd["speseasc"]);
            speseris = Convert.ToDecimal(drd["speseris"]);
            spesh2o = Convert.ToDecimal(drd["spesh2o"]);

        }
        conn.Close();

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
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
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
        int vriga = 1;
        int vpage = 1;
        ArrayList values = new ArrayList();
        while (drd.Read())
        {
            vcondostrucodpala = drd["condostrucodpala"].ToString().Trim();
            if (vcondostrucodscala != drd["condostrucodscala"].ToString().Trim() && vcondostrucodscala != "")
            {
                cb.Rectangle(5.0F, yriga - (15 * vriga), 40.0F, 15.0F);
                cb.Rectangle(45.0F, yriga - (15 * vriga), 185.0F, 15.0F);
                cb.Rectangle(230.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(280.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(330.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(380.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(430.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(480.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(530.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(580.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(630.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(680.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(730.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.SetGrayFill(1.0F);
                cb.FillStroke();
                cb.BeginText();
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bf, 8);
                cb.ShowTextAligned(0, "TOTALE", 50.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totpreve1.ToString()), 275.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totpreve2.ToString()), 325.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave((totpreve1 + totpreve2).ToString()), 375.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 425.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 475.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 525.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 575.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 625.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 675.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 725.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 775.0F, yriga + 4 - (15 * vriga), 0);
                cb.EndText();



                totpreve1 = 0;
                totpreve2 = 0;
                totrata = 0;
                vriga += 1;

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
            preve1 = (spesemil * vunitamillecondo / 10000) + (speseasc * vunitamilleasce / 10000);
            if (Convert.ToDecimal(drd["impototmovi4"].ToString().Trim()) != 0)
            {
                preve1 += (Convert.ToDecimal(drd["impounimovi4"].ToString().Trim()) * speseris / Convert.ToDecimal(drd["impototmovi4"].ToString().Trim()));
            }
            if (vTotmch2o != 0)
            {
                preve1 += (spesh2o * Convert.ToInt32(drd["h2otot"].ToString().Trim()) / vTotmch2o);
            }
            totpreve1 += preve1;
            totpreve2 += preve2;
            totrata += ((preve1 + preve2) / 8);

            cb.Rectangle(5.0F, yriga - (15 * vriga), 40.0F, 15.0F);
            cb.Rectangle(45.0F, yriga - (15 * vriga), 185.0F, 15.0F);
            cb.Rectangle(230.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(280.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(330.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(380.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(430.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(480.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(530.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(580.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(630.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(680.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(730.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.SetGrayFill(1.0F);
            cb.FillStroke();
            cb.BeginText();
            cb.SetColorFill(Color.BLACK);
            cb.SetFontAndSize(bf, 8);
            cb.ShowTextAligned(0, vunitareltipotxt + drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim(), 10.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, drd["soggettidenome"].ToString().Trim(), 50.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(preve1.ToString()), 275.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(preve2.ToString()), 325.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave((preve1 + preve2).ToString()), 375.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 425.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 475.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 525.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 575.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 625.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 675.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 725.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(((preve1 + preve2) / 8).ToString()), 775.0F, yriga + 4 - (15 * vriga), 0);
            cb.EndText();
            vriga += 1;
            if (vriga > 28)
            {
                cb.BeginText();
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bf, 8);
                cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                cb.EndText();
                doc.NewPage();
                doc.Add(logo);
                vpage += 1;
                cb.Rectangle(5.0F, yriga + 30, 775.0F, 15.0F);
                cb.Rectangle(5.0F, yriga, 40.0F, 30.0F);
                cb.Rectangle(45.0F, yriga, 185.0F, 30.0F);
                cb.Rectangle(230.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(280.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(330.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(380.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(430.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(480.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(530.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(580.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(630.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(680.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(730.0F, yriga, 50.0F, 30.0F);

                cb.SetGrayFill(0.9F);
                cb.FillStroke();
                cb.BeginText();
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bfTit, 10);
                cb.ShowTextAligned(1, titolocondominio, 400.0F, yriga + 34, 0);
                cb.SetFontAndSize(bfTit, 8);
                cb.ShowTextAligned(1, "Unità", 25.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Soggetto", 137.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Preventivo", 255.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString() + "/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 255.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "Saldi di fine", 305.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Eser.Prec.", 305.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "TOTALE", 355.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "RATA N°1", 405.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "30/09/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 405.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "RATA N°2", 455.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "31/10/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 455.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "RATA N°3", 505.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "30/11/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 505.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "RATA N°4", 555.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "31/12/" + Convert.ToDateTime(vDPcondoeserciiniBK).Year.ToString(), 555.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "RATA N°5", 605.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "30/01/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 605.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "RATA N°6", 655.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "28/02/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 655.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "RATA N°7", 705.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "31/03/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 705.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "RATA N°8", 755.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "30/04/" + (Convert.ToDateTime(vDPcondoeserciiniBK).Year + 1).ToString(), 755.0F, yriga + 9, 0);

                cb.EndText();
                vriga = 1;
            }

        }
        conn.Close();
        cb.Rectangle(5.0F, yriga - (15 * vriga), 40.0F, 15.0F);
        cb.Rectangle(45.0F, yriga - (15 * vriga), 185.0F, 15.0F);
        cb.Rectangle(230.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(280.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(330.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(380.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(430.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(480.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(530.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(580.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(630.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(680.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.Rectangle(730.0F, yriga - (15 * vriga), 50.0F, 15.0F);
        cb.SetGrayFill(1.0F);
        cb.FillStroke();
        cb.BeginText();
        cb.SetColorFill(Color.BLACK);
        cb.SetFontAndSize(bf, 8);
        cb.ShowTextAligned(0, "TOTALE", 50.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totpreve1.ToString()), 275.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totpreve2.ToString()), 325.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave((totpreve1 + totpreve2).ToString()), 375.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 425.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 475.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 525.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 575.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 625.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 675.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 725.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(2, Tx_formatt_leave(totrata.ToString()), 775.0F, yriga + 4 - (15 * vriga), 0);
        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
        cb.EndText();
        vriga += 1;
        













        doc.Close();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", String.Format("attachment;filename=condosag-{0}.pdf", "PDF"));
        Response.BinaryWrite(FS.ToArray());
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