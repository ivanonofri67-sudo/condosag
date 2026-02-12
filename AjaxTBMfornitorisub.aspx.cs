using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;

public partial class AjaxTBMfornitorisub : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idforni;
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

        idforni = Convert.ToInt32("0" + Request.QueryString["idforni"]);
        //string queryString = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "soggetti.soggettiindi, cnd" + SkinTB + "soggetti.soggetticap, cnd" + SkinTB + "soggetti.soggetticitta, cnd" + SkinTB + "soggetti.soggettiprov, cnd" + SkinTB + "soggetti.idnazioni, cnd" + SkinTB + "soggetti.soggetticf, cnd" + SkinTB + "soggetti.soggettipiva, cnd" + SkinTB + "soggetti.soggettiemail, cnd" + SkinTB + "soggetti.soggettipec, cnd" + SkinTB + "soggetti.soggettitel1, cnd" + SkinTB + "soggetti.soggettitel2, cnd" + SkinTB + "soggetti.soggettitel3, cnd" + SkinTB + "soggetti.soggettifax, cnd" + SkinTB + "soggetti.soggettinote, cnd" + SkinTB + "soggetti.soggettidenomealt, cnd" + SkinTB + "soggetti.soggettiindialt, cnd" + SkinTB + "soggetti.soggetticapalt, cnd" + SkinTB + "soggetti.soggetticittaalt, cnd" + SkinTB + "soggetti.soggettiprovalt, cnd" + SkinTB + "soggetti.idnazionialt, cnd" + SkinTB + "soggetti.soggettipostaracco, cnd" + SkinTB + "soggetti.soggettipostapriorita, cnd" + SkinTB + "soggetti.soggettitiporate, cnd" + SkinTB + "soggetti.soggettiinizio, cnd" + SkinTB + "soggetti.soggettidiritto, cnd" + SkinTB + "nazioni.nazioni, nazioni_1.nazioni AS nazionialt FROM cnd" + SkinTB + "soggetti LEFT OUTER JOIN cnd" + SkinTB + "nazioni AS nazioni_1 ON cnd" + SkinTB + "soggetti.idnazionialt = nazioni_1.idnazioni LEFT OUTER JOIN cnd" + SkinTB + "nazioni ON cnd" + SkinTB + "soggetti.idnazioni = cnd" + SkinTB + "nazioni.idnazioni WHERE (idsoggetti = " + idsoggetti + ") ";
        string queryString = "SELECT cnd" + SkinTB + "forni.idforni, cnd" + SkinTB + "forni.forniragsoc, cnd" + SkinTB + "forniattivita.fornigruppo, cnd" + SkinTB + "forniattivita.forniattivita, cnd" + SkinTB + "forni.forniindi, cnd" + SkinTB + "forni.fornicap, cnd" + SkinTB + "forni.fornicitta, cnd" + SkinTB + "forni.forniprov, cnd" + SkinTB + "forni.fornireferente, nazioni_2.nazioni, cnd" + SkinTB + "forni.fornicodfis, cnd" + SkinTB + "forni.fornipiva, cnd" + SkinTB + "forni.forniemail, cnd" + SkinTB + "forni.fornipec, cnd" + SkinTB + "forni.fornitel1, cnd" + SkinTB + "forni.fornitel2, cnd" + SkinTB + "forni.fornitel3, cnd" + SkinTB + "forni.fornifax, cnd" + SkinTB + "forni.forniweb, cnd" + SkinTB + "forni.fornipagamento, cnd" + SkinTB + "forni.fornibanca, cnd" + SkinTB + "forni.fornicorrecapito, cnd" + SkinTB + "forni.fornicorindi, cnd" + SkinTB + "forni.fornicorcap, cnd" + SkinTB + "forni.fornicorcitta, cnd" + SkinTB + "forni.fornicorprov, nazioni_1.nazioni AS lingua, cnd" + SkinTB + "spedizione.spedizione, cnd" + SkinTB + "forni.fornirappcognome, cnd" + SkinTB + "forni.fornirappnome, cnd" + SkinTB + "forni.fornirappcittanato, cnd" + SkinTB + "forni.fornirappprov, cnd" + SkinTB + "forni.fornirappdatanato, cnd" + SkinTB + "forni.fornirappresindi, cnd" + SkinTB + "forni.forniraprescap, cnd" + SkinTB + "forni.forniraprescitta, cnd" + SkinTB + "forni.fornirapresprov, cnd" + SkinTB + "nazioni.nazioni AS nazionerapres, cnd" + SkinTB + "forni.fornicciaa, cnd" + SkinTB + "forni.forniinail, cnd" + SkinTB + "forni.forniinps, cnd" + SkinTB + "forni.fornialbo, cnd" + SkinTB + "forni.forninote, cnd" + SkinTB + "forni.fornirelmovibase, cnd" + SkinTB + "forni.fornisogattbase FROM cnd" + SkinTB + "forni LEFT OUTER JOIN cnd" + SkinTB + "nazioni ON cnd" + SkinTB + "forni.idnazionerapres = cnd" + SkinTB + "nazioni.idnazioni LEFT OUTER JOIN cnd" + SkinTB + "spedizione ON cnd" + SkinTB + "forni.idspedizione = cnd" + SkinTB + "spedizione.idspedizione LEFT OUTER JOIN cnd" + SkinTB + "nazioni AS nazioni_1 ON cnd" + SkinTB + "forni.idnazioniling = nazioni_1.idnazioni LEFT OUTER JOIN cnd" + SkinTB + "nazioni AS nazioni_2 ON cnd" + SkinTB + "forni.idnazioni = nazioni_2.idnazioni LEFT OUTER JOIN cnd" + SkinTB + "forniattivita ON cnd" + SkinTB + "forni.idattivita = cnd" + SkinTB + "forniattivita.idattivita WHERE(cnd" + SkinTB + "forni.idforni = " + idforni + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            LBforniragsoc.Text = drd["forniragsoc"].ToString().Trim();
            LBfornigruppo.Text = gruppotext(Convert.ToInt32(drd["fornigruppo"].ToString().Trim())) + drd["forniattivita"].ToString().Trim();
            LBforniindi.Text = drd["forniindi"].ToString().Trim();
            LBfornicap.Text = drd["fornicap"].ToString().Trim();
            LBfornicitta.Text = drd["fornicitta"].ToString().Trim();
            LBforniprov.Text = drd["forniprov"].ToString().Trim();
            LBfornireferente.Text = drd["fornireferente"].ToString().Trim();
            LBnazioni.Text = drd["nazioni"].ToString().Trim();
            LBfornicodfis.Text = drd["fornicodfis"].ToString().Trim();
            LBfornipiva.Text = drd["fornipiva"].ToString().Trim();
            LBforniemail.Text = drd["forniemail"].ToString().Trim();
            LBfornipec.Text = drd["fornipec"].ToString().Trim();
            LBfornitel1.Text = drd["fornitel1"].ToString().Trim();
            LBfornitel2.Text = drd["fornitel2"].ToString().Trim();
            LBfornitel3.Text = drd["fornitel3"].ToString().Trim();
            LBfornifax.Text = drd["fornifax"].ToString().Trim();
            LBforniweb.Text = drd["forniweb"].ToString().Trim();
            LBfornipagamento.Text = drd["fornipagamento"].ToString().Trim();
            LBfornibanca.Text = drd["fornibanca"].ToString().Trim();
            LBfornicorrecapito.Text = drd["fornicorrecapito"].ToString().Trim();
            LBfornicorindi.Text = drd["fornicorindi"].ToString().Trim();
            LBfornicorcap.Text = drd["fornicorcap"].ToString().Trim();
            LBfornicorcitta.Text = drd["fornicorcitta"].ToString().Trim();
            LBfornicorprov.Text = drd["fornicorprov"].ToString().Trim();
            LBlingua.Text = drd["lingua"].ToString().Trim();
            LBspedizione.Text = drd["spedizione"].ToString().Trim();
            LBfornirappcognome.Text = drd["fornirappcognome"].ToString().Trim();
            LBfornirappnome.Text = drd["fornirappnome"].ToString().Trim();
            LBfornirappcittanato.Text = drd["fornirappcittanato"].ToString().Trim();
            LBfornirappprov.Text = drd["fornirappprov"].ToString().Trim();
            LBfornirappdatanato.Text = Convert.ToDateTime(drd["fornirappdatanato"]).ToShortDateString();
            LBfornirappresindi.Text = drd["fornirappresindi"].ToString().Trim();
            LBforniraprescap.Text = drd["forniraprescap"].ToString().Trim();
            LBforniraprescitta.Text = drd["forniraprescitta"].ToString().Trim();
            LBfornirapresprov.Text = drd["fornirapresprov"].ToString().Trim();
            LBnazionerapres.Text = drd["nazionerapres"].ToString().Trim();
            LBfornicciaa.Text = drd["fornicciaa"].ToString().Trim();
            LBforniinail.Text = drd["forniinail"].ToString().Trim();
            LBforniinps.Text = drd["forniinps"].ToString().Trim();
            LBfornialbo.Text = drd["fornialbo"].ToString().Trim();
            LBforninote.Text = drd["forninote"].ToString().Trim();
            LBtipoattribu.Text = grupporelmovi(Convert.ToInt32(drd["fornirelmovibase"].ToString().Trim())) + " : " + grupposogattribuzione(Convert.ToInt32(drd["fornisogattbase"].ToString().Trim()));
        }
        conn.Close();

    }
    private string grupporelmovi(int dd)
    {
        string xxret = "";
        if (dd == 1) { xxret = "Ripartizione millesimi condominio"; }
        if (dd == 2) { xxret = "Ripartizione millesimi ascensore"; }
        if (dd == 3) { xxret = "Ripartizione metri cubi acqua"; }
        if (dd == 4) { xxret = "Ripartizione riscaldamento immissione manuale"; }
        if (dd == 5) { xxret = "Ripartizione singolo soggetto"; }
        return xxret;
    }
    private string grupposogattribuzione(int dd)
    {
        string xxret = "";
        if (dd == 99) { xxret = "Attribuisci automaticamente"; }
        if (dd == 1) { xxret = "Attribuisci a Proprietario"; }
        if (dd == 2) { xxret = "Attribuisci a Conduttore"; }
        if (dd == 3) { xxret = "Attribuisci a Usufruttuario"; }
        if (dd == 4) { xxret = "Attribuisci a Altro Soggetto"; }
        return xxret;
    }
    private string gruppotext(int dd)
    {
        string xxret = "";
        if (dd == 1) { xxret = "Spese generali proprietà: "; }
        if (dd == 2) { xxret = "Spese generali conduttori: "; }
        if (dd == 3) { xxret = "Spese acqua potabile: "; }
        if (dd == 4) { xxret = "Spese riscaldamento: "; }
        if (dd == 5) { xxret = "Spese ascensore: "; }
        if (dd == 6) { xxret = "Spese varie: "; }
        return xxret;
    }
}