using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Data.SqlClient;


public partial class IFcondoforniedit : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idforni;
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
        idforni = Convert.ToInt32("0" + Request.QueryString["idforni"]);

        string queryString = "";

        if (IsPostBack)
        {

            

        }
        else
        { 
            CBnazioni_bind();
            CBidnazioniling_bind();
            CBidnazionerapres_bind();
            CBidattivita_bind();
            CBidspedizione_bind();
            CBrelmovi_bind();
            CBsogattribuzione_bind();

            if (idforni == 0)
            {

            LBtitolo.Style.Add("color", "#0000FF");
            LBtitolo.Style.Add("background-color", "#ff0000");
            LBtitolo.InnerHtml = "Inserimento nuovo fornitore :";
            TXforniragsoc.Text = "";
            CBidattivita.SelectedValue = "0";
            TXforniindi.Text = "";
            TXfornicap.Text = "";
            TXfornicitta.Text = "";
            TXforniprov.Text = "";
            TXfornireferente.Text = "";
            CBidnazioni.SelectedValue = "0";
            TXfornicodfis.Text = "";
            TXfornipiva.Text = "";
            TXforniemail.Text = "";
            TXfornipec.Text = "";
            TXfornitel1.Text = "";
            TXfornitel2.Text = "";
            TXfornitel3.Text = "";
            TXfornifax.Text = "";
            TXforniweb.Text = "";
            TXfornipagamento.Text = "";
            TXfornibanca.Text = "";
            TXfornicorrecapito.Text = "";
            TXfornicorindi.Text = "";
            TXfornicorcap.Text = "";
            TXfornicorcitta.Text = "";
            TXfornicorprov.Text = "";
            CBidnazioniling.SelectedValue = "0";
            CBidspedizione.SelectedValue = "0";
            TXfornirappcognome.Text = "";
            TXfornirappnome.Text = "";
            TXfornirappcittanato.Text = "";
            TXfornirappprov.Text = "";
            DPfornirappdatanato.Text = DateTime.Now.ToShortDateString();
            TXfornirappresindi.Text = "";
            TXforniraprescap.Text = "";
            TXforniraprescitta.Text = "";
            TXfornirapresprov.Text = "";
            CBidnazionerapres.SelectedValue = "0";
            CBrelmovi.SelectedValue = "1";
            CBsogattribuzione.SelectedValue = "99";
            TXfornicciaa.Text = "";
            TXforniinail.Text = "";
            TXforniinps.Text = "";
            TXfornialbo.Text = "";
            TXforninote.Text = "";

            HIreturnCB.Value = "0";
            }
            else
            {

            LBtitolo.Style.Add("background-color", "#00ff21");
            LBtitolo.InnerHtml = "Modifica dati fornitore :";
            queryString = "SELECT idforni, forniragsoc, idattivita, forniindi, fornicap, fornicitta, forniprov, fornireferente, idnazioni, fornicodfis, fornipiva, forniemail, fornipec, fornitel1, fornitel2, fornitel3, fornifax, forniweb, fornipagamento, fornibanca, fornicorrecapito, fornicorindi, fornicorcap, fornicorcitta, fornicorprov, idnazioniling, idspedizione, fornirappcognome, fornirappnome, fornirappcittanato, fornirappprov, fornirappdatanato, fornirappresindi, forniraprescap, forniraprescitta, fornirapresprov, idnazionerapres, fornicciaa, forniinail, forniinps, fornialbo, forninote, fornirelmovibase, fornisogattbase FROM cnd" + SkinTB + "forni WHERE (idforni = " + idforni + ") ";
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                TXforniragsoc.Text = drd["forniragsoc"].ToString().Trim();
                CBidattivita.SelectedValue = Convert.ToInt32("0" + drd["idattivita"].ToString().Trim()).ToString();
                TXforniindi.Text = drd["forniindi"].ToString().Trim();
                TXfornicap.Text = drd["fornicap"].ToString().Trim();
                TXfornicitta.Text = drd["fornicitta"].ToString().Trim();
                TXforniprov.Text = drd["forniprov"].ToString().Trim();
                TXfornireferente.Text = drd["fornireferente"].ToString().Trim();
                CBidnazioni.SelectedValue = Convert.ToInt32("0" + drd["idnazioni"].ToString().Trim()).ToString();
                TXfornicodfis.Text = drd["fornicodfis"].ToString().Trim();
                TXfornipiva.Text = drd["fornipiva"].ToString().Trim();
                TXforniemail.Text = drd["forniemail"].ToString().Trim();
                TXfornipec.Text = drd["fornipec"].ToString().Trim();
                TXfornitel1.Text = drd["fornitel1"].ToString().Trim();
                TXfornitel2.Text = drd["fornitel2"].ToString().Trim();
                TXfornitel3.Text = drd["fornitel3"].ToString().Trim();
                TXfornifax.Text = drd["fornifax"].ToString().Trim();
                TXforniweb.Text = drd["forniweb"].ToString().Trim();
                TXfornipagamento.Text = drd["fornipagamento"].ToString().Trim();
                TXfornibanca.Text = drd["fornibanca"].ToString().Trim();
                TXfornicorrecapito.Text = drd["fornicorrecapito"].ToString().Trim();
                TXfornicorindi.Text = drd["fornicorindi"].ToString().Trim();
                TXfornicorcap.Text = drd["fornicorcap"].ToString().Trim();
                TXfornicorcitta.Text = drd["fornicorcitta"].ToString().Trim();
                TXfornicorprov.Text = drd["fornicorprov"].ToString().Trim();
                CBidnazioniling.SelectedValue = Convert.ToInt32("0" + drd["idnazioniling"].ToString().Trim()).ToString();
                CBidspedizione.SelectedValue = Convert.ToInt32("0" + drd["idspedizione"].ToString().Trim()).ToString();
                TXfornirappcognome.Text = drd["fornirappcognome"].ToString().Trim();
                TXfornirappnome.Text = drd["fornirappnome"].ToString().Trim();
                TXfornirappcittanato.Text = drd["fornirappcittanato"].ToString().Trim();
                TXfornirappprov.Text = drd["fornirappprov"].ToString().Trim();
                DPfornirappdatanato.Text = Convert.ToDateTime(drd["fornirappdatanato"]).ToShortDateString();
                TXfornirappresindi.Text = drd["fornirappresindi"].ToString().Trim();
                TXforniraprescap.Text = drd["forniraprescap"].ToString().Trim();
                TXforniraprescitta.Text = drd["forniraprescitta"].ToString().Trim();
                TXfornirapresprov.Text = drd["fornirapresprov"].ToString().Trim();
                CBidnazionerapres.SelectedValue = Convert.ToInt32("0" + drd["idnazionerapres"].ToString().Trim()).ToString();
                TXfornicciaa.Text = drd["fornicciaa"].ToString().Trim();
                TXforniinail.Text = drd["forniinail"].ToString().Trim();
                TXforniinps.Text = drd["forniinps"].ToString().Trim();
                TXfornialbo.Text = drd["fornialbo"].ToString().Trim();
                TXforninote.Text = drd["forninote"].ToString().Trim();
                CBrelmovi.SelectedValue = Convert.ToInt32("0" + drd["fornirelmovibase"].ToString().Trim()).ToString();
                CBsogattribuzione.SelectedValue = Convert.ToInt32("0" + drd["fornisogattbase"].ToString().Trim()).ToString();
                }
                conn.Close();
            }

            HIreturnCB.Value = idforni.ToString();
            
        }
        string xsel = CBrelmovi.SelectedValue.ToString();
        if (xsel == "5")
        {
            CBsogattribuzione.Style.Add("display", "none");
        }
        else
        {
            CBsogattribuzione.Style.Add("display", "block");
        }

    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        string queryString = "";
        bool xpass = true;
        if (TXforniragsoc.Text.Trim() == "")
        {
            LBragsoc.Style.Add("display", "none");
            LBragsoc2.Style.Add("display", "block");
            //TBgenerale.Show();
            xpass = false;
        }
        if (CBidattivita.SelectedValue == "0" || CBidattivita.SelectedValue == "")
        {
            LBidattivita.Style.Add("display", "none");
            LBidattivita2.Style.Add("display", "block");
            xpass = false;
        }
        if (xpass)
        {

            if (idforni == 0)
            {
                queryString = "INSERT INTO cnd" + SkinTB + "forni ( forniragsoc, idattivita, forniindi, fornicap, fornicitta, forniprov, fornireferente, idnazioni, fornicodfis, fornipiva, forniemail, fornipec, fornitel1, fornitel2, fornitel3, fornifax, forniweb, fornipagamento, fornibanca, fornicorrecapito, fornicorindi, fornicorcap, fornicorcitta, fornicorprov, idnazioniling, idspedizione, fornirappcognome, fornirappnome, fornirappcittanato, fornirappprov, fornirappdatanato, fornirappresindi, forniraprescap, forniraprescitta, fornirapresprov, idnazionerapres, fornicciaa, forniinail, forniinps, fornialbo, forninote, fornirelmovibase, fornisogattbase) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8, @Mypara9, @Mypara10, @Mypara11, @Mypara12, @Mypara13, @Mypara14, @Mypara15, @Mypara16, @Mypara17, @Mypara18, @Mypara19, @Mypara20, @Mypara21, @Mypara22, @Mypara23, @Mypara24, @Mypara25, @Mypara26, @Mypara27, @Mypara28, @Mypara29, @Mypara30, @Mypara31, @Mypara32, @Mypara33, @Mypara34, @Mypara35, @Mypara36, @Mypara37, @Mypara38, @Mypara39, @Mypara40, @Mypara41, @Mypara42, @Mypara43)";
            }
            else
            {
                queryString = "UPDATE cnd" + SkinTB + "forni SET forniragsoc = @Mypara1, idattivita = @Mypara2, forniindi = @Mypara3, fornicap = @Mypara4, fornicitta = @Mypara5, forniprov = @Mypara6, fornireferente = @Mypara7, idnazioni = @Mypara8, fornicodfis = @Mypara9, fornipiva = @Mypara10, forniemail = @Mypara11, fornipec = @Mypara12, fornitel1 = @Mypara13, fornitel2 = @Mypara14, fornitel3 = @Mypara15, fornifax = @Mypara16, forniweb = @Mypara17, fornipagamento = @Mypara18, fornibanca = @Mypara19, fornicorrecapito = @Mypara20, fornicorindi = @Mypara21, fornicorcap = @Mypara22, fornicorcitta = @Mypara23, fornicorprov = @Mypara24, idnazioniling = @Mypara25, idspedizione = @Mypara26, fornirappcognome = @Mypara27, fornirappnome = @Mypara28, fornirappcittanato = @Mypara29, fornirappprov = @Mypara30, fornirappdatanato = @Mypara31, fornirappresindi = @Mypara32, forniraprescap = @Mypara33, forniraprescitta = @Mypara34, fornirapresprov = @Mypara35, idnazionerapres = @Mypara36, fornicciaa = @Mypara37, forniinail = @Mypara38, forniinps = @Mypara39, fornialbo = @Mypara40, forninote = @Mypara41, fornirelmovibase = @Mypara42, fornisogattbase = @Mypara43 WHERE (idforni = " + idforni + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", TXforniragsoc.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToInt32(CBidattivita.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara3", TXforniindi.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara4", TXfornicap.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara5", TXfornicitta.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara6", TXforniprov.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara7", TXfornireferente.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara8", Convert.ToInt32(CBidnazioni.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara9", TXfornicodfis.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara10", TXfornipiva.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara11", TXforniemail.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara12", TXfornipec.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara13", TXfornitel1.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara14", TXfornitel2.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara15", TXfornitel3.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara16", TXfornifax.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara17", TXforniweb.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara18", TXfornipagamento.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara19", TXfornibanca.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara20", TXfornicorrecapito.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara21", TXfornicorindi.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara22", TXfornicorcap.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara23", TXfornicorcitta.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara24", TXfornicorprov.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara25", Convert.ToInt32(CBidnazioniling.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara26", Convert.ToInt32(CBidspedizione.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara27", TXfornirappcognome.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara28", TXfornirappnome.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara29", TXfornirappcittanato.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara30", TXfornirappprov.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara31", Convert.ToDateTime(DPfornirappdatanato.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara32", TXfornirappresindi.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara33", TXforniraprescap.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara34", TXforniraprescitta.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara35", TXfornirapresprov.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara36", Convert.ToInt32(CBidnazionerapres.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara37", TXfornicciaa.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara38", TXforniinail.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara39", TXforniinps.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara40", TXfornialbo.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara41", TXforninote.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara42", Convert.ToInt32(CBrelmovi.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara43", Convert.ToInt32(CBsogattribuzione.SelectedValue));
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            if (idforni == 0)
            {
                SqlCommand cmd = new SqlCommand("SELECT MAX(idforni) as mmax FROM cnd" + SkinTB + "forni ", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    if (drd["mmax"].ToString().Trim() != "")
                    {
                        HIreturnCB.Value = Convert.ToInt32(drd["mmax"].ToString().Trim()).ToString();
                    };
                }
                conn.Close();
            }
            else
            {
                HIreturnCB.Value = idforni.ToString();
            }
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
        }
    }
    private void CBnazioni_bind()
    {
        CBidnazioni.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idnazioni, nazioni FROM cnd" + SkinTB + "nazioni", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idnazioni"].ToString().Trim(), drd["nazioni"].ToString().Trim()));
        }
        conn.Close();
        CBidnazioni.DataSource = CBcondotipoxx;
        CBidnazioni.DataBind();
    }
    private void CBidnazioniling_bind()
    {
        CBidnazioniling.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idnazioni, nazioni FROM cnd" + SkinTB + "nazioni", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idnazioni"].ToString().Trim(), drd["nazioni"].ToString().Trim()));
        }
        conn.Close();
        CBidnazioniling.DataSource = CBcondotipoxx;
        CBidnazioniling.DataBind();
    }
    private void CBidnazionerapres_bind()
    {
        CBidnazionerapres.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idnazioni, nazioni FROM cnd" + SkinTB + "nazioni", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idnazioni"].ToString().Trim(), drd["nazioni"].ToString().Trim()));
        }
        conn.Close();
        CBidnazionerapres.DataSource = CBcondotipoxx;
        CBidnazionerapres.DataBind();
    }
    private void CBidattivita_bind()
    {
        CBidattivita.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idattivita, fornigruppo, forniattivita FROM cnd" + SkinTB + "forniattivita ORDER BY fornigruppo, forniattivita", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idattivita"].ToString().Trim(), gruppotext(Convert.ToInt32(drd["fornigruppo"].ToString().Trim())) + drd["forniattivita"].ToString().Trim()));
        }
        conn.Close();
        CBidattivita.DataSource = CBcondotipoxx;
        CBidattivita.DataBind();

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
    private void CBidspedizione_bind()
    {
        CBidspedizione.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idspedizione, spedizione FROM cnd" + SkinTB + "spedizione", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idspedizione"].ToString().Trim(), drd["spedizione"].ToString().Trim()));
        }
        conn.Close();
        CBidspedizione.DataSource = CBcondotipoxx;
        CBidspedizione.DataBind();

    }
    private void CBrelmovi_bind()
    {
        CBrelmovi.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("1", "Ripartizione millesimi condominio"));
        CBcondotipoxx.Add(new IDlistbox("2", "Ripartizione millesimi ascensore"));
        CBcondotipoxx.Add(new IDlistbox("3", "Ripartizione metri cubi acqua"));
        CBcondotipoxx.Add(new IDlistbox("4", "Ripartizione riscaldamento immissione manuale"));
        CBcondotipoxx.Add(new IDlistbox("5", "Ripartizione singolo soggetto"));
        CBrelmovi.DataSource = CBcondotipoxx;
        CBrelmovi.DataBind();
    }
    private void CBsogattribuzione_bind()
    {
        CBsogattribuzione.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("99", "Attribuisci automaticamente"));
        CBcondotipoxx.Add(new IDlistbox("1", "Attribuisci a Proprietario"));
        CBcondotipoxx.Add(new IDlistbox("2", "Attribuisci a Conduttore"));
        CBcondotipoxx.Add(new IDlistbox("3", "Attribuisci a Usufruttuario"));
        CBcondotipoxx.Add(new IDlistbox("4", "Attribuisci a Altro Soggetto"));
        CBsogattribuzione.DataSource = CBcondotipoxx;
        CBsogattribuzione.DataBind();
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