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

public partial class PDFconsuntivo : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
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
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        vDPcondoeserciiniBK = Convert.ToDateTime(Request.QueryString["vDPcondoeserciiniBK"]);
        vDPcondoesercifinBK = Convert.ToDateTime(Request.QueryString["vDPcondoesercifinBK"]);
        titolocondominio = "Condominio " + Request.QueryString["condominio"] + " - prospetto consuntivo esercizio " + vDPcondoeserciiniBK.Year + " - " ;
        if (vDPcondoesercifinBK.Year==1900) { titolocondominio += DateTime.Now.Year; } else { titolocondominio += vDPcondoesercifinBK.Year; }
        string filelogo = @"image/LO_id" + SkinTB + ".jpg";
        if (! File.Exists(filelogo))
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


        cb.Rectangle(5.0F, yriga + 30, 825.0F, 15.0F);
        cb.Rectangle(5.0F, yriga, 40.0F, 30.0F);
        cb.Rectangle(45.0F, yriga, 185.0F, 30.0F);
        cb.Rectangle(230.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(280.0F, yriga, 30.0F, 30.0F);
        cb.Rectangle(310.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(360.0F, yriga, 30.0F, 30.0F);
        cb.Rectangle(390.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(440.0F, yriga, 30.0F, 30.0F);
        cb.Rectangle(470.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(520.0F, yriga, 30.0F, 30.0F);
        cb.Rectangle(550.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(600.0F, yriga, 30.0F, 30.0F);
        cb.Rectangle(630.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(680.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(730.0F, yriga, 50.0F, 30.0F);
        cb.Rectangle(780.0F, yriga, 50.0F, 30.0F);
        cb.SetGrayFill(0.9F);
        cb.FillStroke();
        cb.BeginText();
        cb.SetColorFill(Color.BLACK);
        cb.SetFontAndSize(bfTit, 10);
        cb.ShowTextAligned(1, titolocondominio, 400.0F, yriga + 34, 0);
        cb.SetFontAndSize(bfTit, 8);
        cb.ShowTextAligned(1, "Unità", 25.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Soggetto", 137.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Spese di", 255.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "proprietà", 255.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "mill.", 295.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Spese generali", 335.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "conduttori", 335.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "mill.", 375.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Spese", 415.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "riscaldam.", 415.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "MC", 455.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Spese", 495.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Ascensore", 495.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "mill.", 535.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Spese", 575.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Acqua", 575.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "N°", 615.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Totale", 655.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "Gestione", 655.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "Saldi di fine", 705.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "eserc.", 705.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "Acconti", 755.0F, yriga + 19, 0);
        cb.ShowTextAligned(1, "versati", 755.0F, yriga + 9, 0);
        cb.ShowTextAligned(1, "SALDO", 805.0F, yriga + 19, 0);
        cb.EndText();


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
        int vriga = 1;
        int vpage = 1;
        ArrayList values = new ArrayList();
        while (drd.Read())
        //int xxx = 1;
        //drd.Read();
        //while (xxx<40)
        {
            //xxx += 1;
            vcondostrucodpala = drd["condostrucodpala"].ToString().Trim();
            if (vcondostrucodscala != drd["condostrucodscala"].ToString().Trim() && vcondostrucodscala != "")
            {
                cb.Rectangle(5.0F, yriga - (15 * vriga), 40.0F, 15.0F);
                cb.Rectangle(45.0F, yriga - (15 * vriga), 185.0F, 15.0F);
                cb.Rectangle(230.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(280.0F, yriga - (15 * vriga), 30.0F, 15.0F);
                cb.Rectangle(310.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(360.0F, yriga - (15 * vriga), 30.0F, 15.0F);
                cb.Rectangle(390.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(440.0F, yriga - (15 * vriga), 30.0F, 15.0F);
                cb.Rectangle(470.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(520.0F, yriga - (15 * vriga), 30.0F, 15.0F);
                cb.Rectangle(550.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(600.0F, yriga - (15 * vriga), 30.0F, 15.0F);
                cb.Rectangle(630.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(680.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(730.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.Rectangle(780.0F, yriga - (15 * vriga), 50.0F, 15.0F);
                cb.SetGrayFill(1.0F);
                cb.FillStroke();
                cb.BeginText();
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bf, 8);
                cb.ShowTextAligned(0, "", 10.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(0, "Tot.Scala " + vcondostrucodpala + vcondostrucodscala, 50.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp1tot.ToString()), 275.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(0, (vunitamillecondotot / 10).ToString(), 285.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave((moviinp2tot + moviinp2subtot).ToString()), 355.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(0, (vunitamillecondotot / 10).ToString(), 365.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp3tot.ToString()), 435.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(0, moviinp3subtot.ToString(), 445.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp4tot.ToString()), 515.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(0, vunitamilleascetot.ToString(), 525.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp5tot.ToString()), 595.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(0, moviinp5subtot.ToString(), 605.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp6tot.ToString()), 675.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp7tot.ToString()), 725.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp8tot.ToString()), 775.0F, yriga + 4 - (15 * vriga), 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(moviinp9tot.ToString()), 825.0F, yriga + 4 - (15 * vriga), 0);
                cb.EndText();
                vriga += 1;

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
            moviinp7 = Convert.ToDecimal(drd["moviimpo1pre"].ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(drd["moviimpo2pre"].ToString().Trim()) * vunitamillecondo / 10000 + Convert.ToDecimal(drd["moviimpo6pre"].ToString().Trim()) + Convert.ToDecimal(drd["moviimpo3pre"].ToString().Trim()) + Convert.ToDecimal(drd["moviimpo4pre"].ToString().Trim()) * vunitamilleasce / 10000 + Convert.ToDecimal(drd["moviimpo8pre"].ToString().Trim());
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
            cb.Rectangle(5.0F, yriga - (15 * vriga), 40.0F, 15.0F);
            cb.Rectangle(45.0F, yriga - (15 * vriga), 185.0F, 15.0F);
            cb.Rectangle(230.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(280.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(310.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(360.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(390.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(440.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(470.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(520.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(550.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(600.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(630.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(680.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(730.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(780.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.SetGrayFill(1.0F);
            cb.FillStroke();
            cb.BeginText();
            cb.SetColorFill(Color.BLACK);
            cb.SetFontAndSize(bf, 8);
            cb.ShowTextAligned(0, vunitareltipotxt + drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim(), 10.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, drd["soggettidenome"].ToString().Trim(), 50.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp1.ToString()), 275.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, (vunitamillecondo / 10).ToString(), 285.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave((moviinp2 + moviinp2sub).ToString()), 355.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, (vunitamillecondo / 10).ToString(), 365.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp3.ToString()), 435.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, moviinp3sub.ToString(), 445.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp4.ToString()), 515.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, vunitamilleasce.ToString(), 525.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp5.ToString()), 595.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, moviinp5sub.ToString(), 605.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp6.ToString()), 675.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp7.ToString()), 725.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp8.ToString()), 775.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp9.ToString()), 825.0F, yriga + 4 - (15 * vriga), 0);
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
                cb.Rectangle(5.0F, yriga + 30, 825.0F, 15.0F);
                cb.Rectangle(5.0F, yriga, 40.0F, 30.0F);
                cb.Rectangle(45.0F, yriga, 185.0F, 30.0F);
                cb.Rectangle(230.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(280.0F, yriga, 30.0F, 30.0F);
                cb.Rectangle(310.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(360.0F, yriga, 30.0F, 30.0F);
                cb.Rectangle(390.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(440.0F, yriga, 30.0F, 30.0F);
                cb.Rectangle(470.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(520.0F, yriga, 30.0F, 30.0F);
                cb.Rectangle(550.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(600.0F, yriga, 30.0F, 30.0F);
                cb.Rectangle(630.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(680.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(730.0F, yriga, 50.0F, 30.0F);
                cb.Rectangle(780.0F, yriga, 50.0F, 30.0F);
                cb.SetGrayFill(0.9F);
                cb.FillStroke();
                cb.BeginText();
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bfTit, 10);
                cb.ShowTextAligned(1, titolocondominio, 400.0F, yriga + 34, 0);
                cb.SetFontAndSize(bfTit, 8);
                cb.ShowTextAligned(1, "Unità", 25.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Soggetto", 137.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Spese di", 255.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "proprietà", 255.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "mill.", 295.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Spese generali", 335.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "conduttori", 335.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "mill.", 375.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Spese", 415.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "riscaldam.", 415.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "MC", 455.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Spese", 495.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Ascensore", 495.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "mill.", 535.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Spese", 575.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Acqua", 575.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "N°", 615.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Totale", 655.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "Gestione", 655.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "Saldi di fine", 705.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "eserc.", 705.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "Acconti", 755.0F, yriga + 19, 0);
                cb.ShowTextAligned(1, "versati", 755.0F, yriga + 9, 0);
                cb.ShowTextAligned(1, "SALDO", 805.0F, yriga + 19, 0);

                
                cb.EndText();
                vriga = 1;
            }
        }
        if (vcondostrucodscala != "")
        {
            cb.Rectangle(5.0F, yriga - (15 * vriga), 40.0F, 15.0F);
            cb.Rectangle(45.0F, yriga - (15 * vriga), 185.0F, 15.0F);
            cb.Rectangle(230.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(280.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(310.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(360.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(390.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(440.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(470.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(520.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(550.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(600.0F, yriga - (15 * vriga), 30.0F, 15.0F);
            cb.Rectangle(630.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(680.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(730.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.Rectangle(780.0F, yriga - (15 * vriga), 50.0F, 15.0F);
            cb.SetGrayFill(1.0F);
            cb.FillStroke();
            cb.BeginText();
            cb.SetColorFill(Color.BLACK);
            cb.SetFontAndSize(bf, 8);
            cb.ShowTextAligned(0, "", 10.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, "Tot.Scala " + vcondostrucodpala + vcondostrucodscala, 50.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp1tot.ToString()), 275.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, (vunitamillecondotot / 10).ToString(), 285.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave((moviinp2tot + moviinp2subtot).ToString()), 355.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, (vunitamillecondotot / 10).ToString(), 365.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp3tot.ToString()), 435.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, moviinp3subtot.ToString(), 445.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp4tot.ToString()), 515.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, vunitamilleascetot.ToString(), 525.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp5tot.ToString()), 595.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(0, moviinp5subtot.ToString(), 605.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp6tot.ToString()), 675.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp7tot.ToString()), 725.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp8tot.ToString()), 775.0F, yriga + 4 - (15 * vriga), 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(moviinp9tot.ToString()), 825.0F, yriga + 4 - (15 * vriga), 0);

            cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
            cb.EndText();
            vriga += 1;

        }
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