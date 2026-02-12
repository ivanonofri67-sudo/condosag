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

public partial class PDFrendi : System.Web.UI.Page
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
        //titolocondominio = "Condominio " + Request.QueryString["condominio"] + " -  esercizio " + vDPcondoeserciiniBK.Year + " - ";
        //if (vDPcondoesercifinBK.Year == 1900) { titolocondominio += DateTime.Now.Year; } else { titolocondominio += vDPcondoesercifinBK.Year; }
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
        string filelogo = @"image/LO_id" + SkinTB + ".jpg";
        if (!File.Exists(filelogo))
        {
            filelogo = @"image/LO_idND.jpg";
        }
        Document doc = new Document();
        MemoryStream FS = new MemoryStream();
        PdfWriter writer = PdfWriter.GetInstance(doc, FS);
        doc.Open();
        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(Server.MapPath(filelogo));
        
        PdfContentByte cb = writer.DirectContent;
        BaseFont bfTit = BaseFont.CreateFont(BaseFont.TIMES_ITALIC, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        int vpage = 1;
        doc.SetPageSize(iTextSharp.text.PageSize.A4);
        float windpage = doc.PageSize.Right;
        float yriga = doc.PageSize.Top;
        logo.SetAbsolutePosition(20, yriga-90);
        logo.ScaleAbsolute(200, 60);
        doc.NewPage();
        doc.Add(logo);
        cb.BeginText();
        cb.SetColorFill(Color.BLACK);
        cb.SetFontAndSize(bfTit, 14);
        yriga -= 110;
        cb.ShowTextAligned(1, "RENDICONTO CONSUNTIVO GESTIONE:", windpage / 2, yriga, 0);
        cb.SetFontAndSize(bfTit, 10);
        yriga -= 20;
        cb.ShowTextAligned(0, "Condominio : " + condominio + " - C.Fisc. " + TXcondocf.Trim(), 20, yriga, 0);
        yriga -= 20;
        cb.ShowTextAligned(0, TXcondoindi.Trim() + "-" + TXcondocap.Trim() + TXcondocitta.Trim() + "(" + TXcondoprov.Trim() + ")", 20, yriga, 0);
        cb.SetFontAndSize(bfTit, 14);
        yriga -= 20;
        cb.ShowTextAligned(0, "IMPORTO", windpage-150, yriga, 0);
        cb.SetFontAndSize(bfTit, 10);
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
                        yriga -= 20;
                        if (yriga < 30)
                        {
                            
                            cb.SetColorFill(Color.BLACK);
                            cb.SetFontAndSize(bf, 8);
                            cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                            cb.EndText();
                            doc.NewPage();
                            doc.Add(logo);
                            cb.BeginText();
                            vpage = +1;
                            yriga = doc.PageSize.Top-110;
                        }
                        cb.ShowTextAligned(0, "TOTALE SPESE GENERALI PROPRIETA'", 20, yriga, 0);
                        cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);
                       // values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI PROPRIETA'", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 2)
                    {
                        yriga -= 20;
                        if (yriga < 30)
                        {
                            
                            cb.SetColorFill(Color.BLACK);
                            cb.SetFontAndSize(bf, 8);
                            cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                            cb.EndText();
                            doc.NewPage();
                            doc.Add(logo);
                            cb.BeginText();
                            vpage = +1;
                            yriga = doc.PageSize.Top - 110;
                        }
                        cb.ShowTextAligned(0, "TOTALE SPESE GENERALI CONDUTTORI", 20, yriga, 0);
                        cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                        //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI CONDUTTORI", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 3)
                    {
                        yriga -= 20;
                        if (yriga < 30)
                        {
                            
                            cb.SetColorFill(Color.BLACK);
                            cb.SetFontAndSize(bf, 8);
                            cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                            cb.EndText();
                            doc.NewPage();
                            doc.Add(logo);
                            cb.BeginText();
                            vpage = +1;
                            yriga = doc.PageSize.Top - 110;
                        }
                        cb.ShowTextAligned(0, "TOTALE SPESE ACQUA POTABILE", 20, yriga, 0);
                        cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                        //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ACQUA POTABILE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 4)
                    {
                        yriga -= 20;
                        if (yriga < 30)
                        {
                            
                            cb.SetColorFill(Color.BLACK);
                            cb.SetFontAndSize(bf, 8);
                            cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                            cb.EndText();
                            doc.NewPage();
                            doc.Add(logo);
                            cb.BeginText();
                            vpage = +1;
                            yriga = doc.PageSize.Top - 110;
                        }
                        cb.ShowTextAligned(0, "TOTALE SPESE RISCALDAMENTO", 20, yriga, 0);
                        cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                        //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE RISCALDAMENTO", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 5)
                    {
                        yriga -= 20;
                        if (yriga < 30)
                        {
                            
                            cb.SetColorFill(Color.BLACK);
                            cb.SetFontAndSize(bf, 8);
                            cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                            cb.EndText();
                            doc.NewPage();
                            doc.Add(logo);
                            cb.BeginText();
                            vpage = +1;
                            yriga = doc.PageSize.Top - 110;
                        }
                        cb.ShowTextAligned(0, "TOTALE SPESE ASCENSORE", 20, yriga, 0);
                        cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                        //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ASCENSORE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    if (vfornigruppo == 6)
                    {
                        yriga -= 20;
                        if (yriga < 30)
                        {
                            
                            cb.SetColorFill(Color.BLACK);
                            cb.SetFontAndSize(bf, 8);
                            cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                            cb.EndText();
                            doc.NewPage();
                            doc.Add(logo);
                            cb.BeginText();
                            vpage = +1;
                            yriga = doc.PageSize.Top - 110;
                        }
                        cb.ShowTextAligned(0, "TOTALE SPESE VARIE", 20, yriga, 0);
                        cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                        //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE VARIE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
                    }
                    yriga -= 40;
                    if (yriga < 30)
                    {
                        
                        cb.SetColorFill(Color.BLACK);
                        cb.SetFontAndSize(bf, 8);
                        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                        cb.EndText();
                        doc.NewPage();
                        doc.Add(logo);
                        cb.BeginText();
                        vpage = +1;
                        yriga = doc.PageSize.Top - 110;
                    }
                    //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
                    //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
                    vtotaleparz = 0;
                }
                vfornigruppo = Convert.ToInt32(drd["fornigruppo"].ToString().Trim());
                if (vfornigruppo == 1)
                {
                    yriga -= 20;
                    if (yriga < 30)
                    {
                        
                        cb.SetColorFill(Color.BLACK);
                        cb.SetFontAndSize(bf, 8);
                        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                        cb.EndText();
                        doc.NewPage();
                        doc.Add(logo);
                        cb.BeginText();
                        vpage = +1;
                        yriga = doc.PageSize.Top - 110;
                    }
                    cb.ShowTextAligned(0, "SPESE GENERALI PROPRIETA'", 20, yriga, 0);

                    //values.Add(new Evaluation_DGrendiconto("SPESE GENERALI PROPRIETA'", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 2)
                {
                    yriga -= 20;
                    if (yriga < 30)
                    {
                        
                        cb.SetColorFill(Color.BLACK);
                        cb.SetFontAndSize(bf, 8);
                        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                        cb.EndText();
                        doc.NewPage();
                        doc.Add(logo);
                        cb.BeginText();
                        vpage = +1;
                        yriga = doc.PageSize.Top - 110;
                    }
                    cb.ShowTextAligned(0, "SPESE GENERALI CONDUTTORI", 20, yriga, 0);

                    //values.Add(new Evaluation_DGrendiconto("SPESE GENERALI CONDUTTORI", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 3)
                {
                    yriga -= 20;
                    if (yriga < 30)
                    {
                        
                        cb.SetColorFill(Color.BLACK);
                        cb.SetFontAndSize(bf, 8);
                        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                        cb.EndText();
                        doc.NewPage();
                        doc.Add(logo);
                        cb.BeginText();
                        vpage = +1;
                        yriga = doc.PageSize.Top - 110;
                    }
                    cb.ShowTextAligned(0, "SPESE ACQUA POTABILE", 20, yriga, 0);

                    //values.Add(new Evaluation_DGrendiconto("SPESE ACQUA POTABILE", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 4)
                {
                    yriga -= 20;
                    if (yriga < 30)
                    {
                        
                        cb.SetColorFill(Color.BLACK);
                        cb.SetFontAndSize(bf, 8);
                        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                        cb.EndText();
                        doc.NewPage();
                        doc.Add(logo);
                        cb.BeginText();
                        vpage = +1;
                        yriga = doc.PageSize.Top - 110;
                    }
                    cb.ShowTextAligned(0, "SPESE RISCALDAMENTO", 20, yriga, 0);

                    //values.Add(new Evaluation_DGrendiconto("SPESE RISCALDAMENTO", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 5)
                {
                    yriga -= 20;
                    if (yriga < 30)
                    {
                        
                        cb.SetColorFill(Color.BLACK);
                        cb.SetFontAndSize(bf, 8);
                        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                        cb.EndText();
                        doc.NewPage();
                        doc.Add(logo);
                        cb.BeginText();
                        vpage = +1;
                        yriga = doc.PageSize.Top - 110;
                    }
                    cb.ShowTextAligned(0, "SPESE ASCENSORE", 20, yriga, 0);

                    //values.Add(new Evaluation_DGrendiconto("SPESE ASCENSORE", "", "classDGrendiconto4"));
                }
                if (vfornigruppo == 6)
                {
                    yriga -= 20;
                    if (yriga < 30)
                    {
                        
                        cb.SetColorFill(Color.BLACK);
                        cb.SetFontAndSize(bf, 8);
                        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                        cb.EndText();
                        doc.NewPage();
                        doc.Add(logo);
                        cb.BeginText();
                        vpage = +1;
                        yriga = doc.PageSize.Top - 110;
                    }
                    cb.ShowTextAligned(0, "SPESE VARIE", 20, yriga, 0);

                    //values.Add(new Evaluation_DGrendiconto("SPESE VARIE", "", "classDGrendiconto4"));
                }

            }
            if (vforniattivita != drd["forniattivita"].ToString().Trim())
            {
                vforniattivita = drd["forniattivita"].ToString().Trim();
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, vforniattivita, 20, yriga, 0);
                //values.Add(new Evaluation_DGrendiconto(vforniattivita, "", "classDGrendiconto4"));

            }
            yriga -= 20;
            if (yriga < 30)
            {
                
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bf, 8);
                cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                cb.EndText();
                doc.NewPage();
                doc.Add(logo);
                cb.BeginText();
                vpage = +1;
                yriga = doc.PageSize.Top - 110;
            }
            cb.ShowTextAligned(0, drd["forniragsoc"].ToString().Trim(), 20, yriga, 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(Convert.ToDecimal(drd["totmovi"].ToString().Trim()).ToString()), windpage - 50, yriga, 0);
            //values.Add(new Evaluation_DGrendiconto(drd["forniragsoc"].ToString().Trim(), Tx_formatt_leave(Convert.ToDecimal(drd["totmovi"].ToString().Trim()).ToString()), "classDGrendiconto4"));

            if (Convert.ToBoolean(drd["movifattsi"].ToString().Trim()))
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, "Fattura del " + Convert.ToDateTime(drd["movidatafatt"].ToString()).ToShortTimeString() + " - " + drd["moviriffatt"].ToString().Trim(), 50, yriga, 0);

                //values.Add(new Evaluation_DGrendiconto("    Fattura del " + Convert.ToDateTime(drd["movidatafatt"].ToString()).ToShortTimeString() + " - " + drd["moviriffatt"].ToString().Trim(), "", "classDGrendiconto4"));
            }
            if (drd["movidescri"].ToString().Trim() != "")
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, drd["movidescri"].ToString().Trim(), 50, yriga, 0);

                //values.Add(new Evaluation_DGrendiconto("    " + drd["movidescri"].ToString().Trim(), "", "classDGrendiconto4"));

            }
            vtotaleparz += Convert.ToDecimal(drd["totmovi"].ToString().Trim());
            vtotale += Convert.ToDecimal(drd["totmovi"].ToString().Trim());

        }
        conn.Close();
        if (vfornigruppo != 0)
        {
            if (vfornigruppo == 1)
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, "TOTALE SPESE GENERALI PROPRIETA'", 20, yriga, 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI PROPRIETA'", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 2)
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, "TOTALE SPESE GENERALI CONDUTTORI", 20, yriga, 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);
                
                //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE GENERALI CONDUTTORI", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 3)
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, "TOTALE SPESE ACQUA POTABILE", 20, yriga, 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ACQUA POTABILE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 4)
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, "TOTALE SPESE RISCALDAMENTO", 20, yriga, 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE RISCALDAMENTO", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 5)
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, "TOTALE SPESE ASCENSORE", 20, yriga, 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE ASCENSORE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            if (vfornigruppo == 6)
            {
                yriga -= 20;
                if (yriga < 30)
                {
                    
                    cb.SetColorFill(Color.BLACK);
                    cb.SetFontAndSize(bf, 8);
                    cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                    cb.EndText();
                    doc.NewPage();
                    doc.Add(logo);
                    cb.BeginText();
                    vpage = +1;
                    yriga = doc.PageSize.Top - 110;
                }
                cb.ShowTextAligned(0, "TOTALE SPESE VARIE", 20, yriga, 0);
                cb.ShowTextAligned(2, Tx_formatt_leave(vtotaleparz.ToString()), windpage - 50, yriga, 0);

                //values.Add(new Evaluation_DGrendiconto("               TOTALE SPESE VARIE", Tx_formatt_leave(vtotaleparz.ToString()), "classDGrendiconto4"));
            }
            //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            yriga -= 60;
            if (yriga < 30)
            {
                
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bf, 8);
                cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                cb.EndText();
                doc.NewPage();
                doc.Add(logo);
                cb.BeginText();
                vpage = +1;
                yriga = doc.PageSize.Top - 110;
            }
            cb.ShowTextAligned(0, "TOTALE GESTIONE", 20, yriga, 0);
            cb.ShowTextAligned(2, Tx_formatt_leave(vtotale.ToString()), windpage - 50, yriga, 0);
            //values.Add(new Evaluation_DGrendiconto("               TOTALE GESTIONE", Tx_formatt_leave(vtotale.ToString()), "classDGrendiconto4"));
            //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
            //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
        }


        queryString = "SELECT cnd" + SkinTB + "risorsa.idrisorsa, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "risorsa.risorsalimite, cnd" + SkinTB + "risorsa.risorsaldoinizio, cnd" + SkinTB + "risorsa.risorsanote, cnd" + SkinTB + "risorsa.risorsapredef, ISNULL(derivedtbl_1.Totmovi, 0) AS Totmovi FROM cnd" + SkinTB + "risorsa LEFT OUTER JOIN (SELECT risorsa_1.idrisorsa, SUM(cnd" + SkinTB + "movimenti.moviimpo) AS Totmovi FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "risorsa AS risorsa_1 ON cnd" + SkinTB + "movimenti.idrisorsa = risorsa_1.idrisorsa GROUP BY risorsa_1.idrisorsa) AS derivedtbl_1 ON cnd" + SkinTB + "risorsa.idrisorsa = derivedtbl_1.idrisorsa WHERE (cnd" + SkinTB + "risorsa.idcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            yriga -= 60;
            if (yriga < 30)
            {
                
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bf, 8);
                cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                cb.EndText();
                doc.NewPage();
                doc.Add(logo);
                cb.BeginText();
                vpage = +1;
                yriga = doc.PageSize.Top - 110;
            }
            cb.ShowTextAligned(0, "RESIDUO :" + drd["risorsatipo"].ToString().Trim() + " " + drd["risorsanome"].ToString().Trim(), 20, yriga, 0);
            cb.ShowTextAligned(2, Tx_formatt_leave((Convert.ToDecimal(drd["Totmovi"].ToString()) + Convert.ToDecimal(drd["risorsaldoinizio"].ToString())).ToString()), windpage - 50, yriga, 0);
            //values.Add(new Evaluation_DGrendiconto("RESIDUO :" + drd["risorsatipo"].ToString().Trim() + " " + drd["risorsanome"].ToString().Trim(), Tx_formatt_leave((Convert.ToDecimal(drd["Totmovi"].ToString()) + Convert.ToDecimal(drd["risorsaldoinizio"].ToString())).ToString()), "classDGrendiconto4"));
            //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
        }
        conn.Close();
        queryString = "SELECT cnd" + SkinTB + "fondi.idfondi, cnd" + SkinTB + "fondi.idrisorsa, cnd" + SkinTB + "risorsa.risorsanome, cnd" + SkinTB + "risorsa.risorsatipo, cnd" + SkinTB + "fondi.fondidescri, cnd" + SkinTB + "fondi.fondisaldoinizio, ISNULL(derivedtbl_1.Totmovi,0) AS Totmovi FROM cnd" + SkinTB + "fondi LEFT OUTER JOIN (SELECT SUM(cnd" + SkinTB + "movimenti.moviimpo) AS Totmovi, fondi_1.idfondi FROM cnd" + SkinTB + "movimenti INNER JOIN cnd" + SkinTB + "fondi AS fondi_1 ON cnd" + SkinTB + "movimenti.idrisorsa = fondi_1.idfondi + 10000 GROUP BY fondi_1.idfondi) AS derivedtbl_1 ON cnd" + SkinTB + "fondi.idfondi = derivedtbl_1.idfondi LEFT OUTER JOIN cnd" + SkinTB + "risorsa ON cnd" + SkinTB + "fondi.idrisorsa = cnd" + SkinTB + "risorsa.idrisorsa WHERE (cnd" + SkinTB + "fondi.idcondominio = " + idcondominio + ")";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            yriga -= 60;
            if (yriga < 30)
            {
                
                cb.SetColorFill(Color.BLACK);
                cb.SetFontAndSize(bf, 8);
                cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
                cb.EndText();
                doc.NewPage();
                doc.Add(logo);
                cb.BeginText();
                vpage = +1;
                yriga = doc.PageSize.Top - 110;
            }
            cb.ShowTextAligned(0, "RESIDUO FONDO :" + drd["fondidescri"].ToString().Trim() + "(" + drd["risorsatipo"].ToString().Trim() + " " + drd["risorsanome"].ToString().Trim() + ")", 20, yriga, 0);
            cb.ShowTextAligned(2, Tx_formatt_leave((Convert.ToDecimal(drd["Totmovi"].ToString()) + Convert.ToDecimal(drd["fondisaldoinizio"].ToString())).ToString()), windpage - 50, yriga, 0);

            //values.Add(new Evaluation_DGrendiconto("RESIDUO FONDO :" + drd["fondidescri"].ToString().Trim() + "(" + drd["risorsatipo"].ToString().Trim() + " " + drd["risorsanome"].ToString().Trim() + ")", Tx_formatt_leave((Convert.ToDecimal(drd["Totmovi"].ToString()) + Convert.ToDecimal(drd["fondisaldoinizio"].ToString())).ToString()), "classDGrendiconto4"));
            //values.Add(new Evaluation_DGrendiconto("", "", "classDGrendiconto3"));
        }

        conn.Close();
        cb.SetColorFill(Color.BLACK);
        cb.SetFontAndSize(bf, 8);
        cb.ShowTextAligned(1, "Pag.: " + vpage, doc.Right / 2, 20, 0);
        cb.EndText();

        doc.Close();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", String.Format("attachment;filename=Receipt-{0}.pdf", "123"));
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
}