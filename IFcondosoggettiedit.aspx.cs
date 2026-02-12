using System;
using System.Configuration;
using System.Collections;
using System.Data.SqlClient;


public partial class IFcondosoggettiedit : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idsoggetti;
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
        idcondominio = Convert.ToInt32(Request.QueryString["idcondominio"]);
        idsoggetti = Convert.ToInt32("0" + Request.QueryString["idsoggetti"]);

        string queryString = "";

        if (IsPostBack)
        {

        }
        else
        {
            CBnazioni_bind();
            CBidnazionialt_bind();
            CBsoggettipostaracco_bind();
            CBsoggettipostapriorita_bind();
            CBsoggettitiporate_bind();
            CBsoggettidiritto_bind();
            if (idsoggetti == 0)
            {

                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Inserimento nuovo soggetto :";
                TXsoggettidenome.Text = "";
                TXsoggettiindi.Text = "";
                TXsoggetticap.Text = "";
                TXsoggetticitta.Text = "";
                TXsoggettiprov.Text = "";
                CBidnazioni.SelectedValue = "0";
                TXsoggetticf.Text = "";
                TXsoggettipiva.Text = "";
                TXsoggettiemail.Text = "";
                TXsoggettipec.Text = "";
                TXsoggettitel1.Text = "";
                TXsoggettitel2.Text = "";
                TXsoggettitel3.Text = "";
                TXsoggettifax.Text = "";
                TXsoggettidenomealt.Text = "";
                TXsoggettiindialt.Text = "";
                TXsoggetticapalt.Text = "";
                TXsoggetticittaalt.Text = "";
                TXsoggettiprovalt.Text = "";
                CBidnazionialt.SelectedValue = "0";
                CBsoggettipostaracco.Text = "Raccomandata";
                CBsoggettipostapriorita.Text = "Prioritaria";
                CBsoggettitiporate.Text = "Qualsiasi";
                DPsoggettiinizio.Text = DateTime.Now.ToShortDateString();
                CBsoggettidiritto.Text = "Locazione";
                TXsoggettinote.Text = "";
            }
            else
            {

                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica dati soggetto :";
                queryString = "SELECT idsoggetti, soggettidenome, soggettiindi, soggetticap, soggetticitta, soggettiprov, idnazioni, soggetticf, soggettipiva, soggettiemail, soggettipec, soggettitel1, soggettitel2, soggettitel3, soggettifax, soggettinote, soggettidenomealt, soggettiindialt, soggetticapalt, soggetticittaalt, soggettiprovalt, idnazionialt, soggettipostaracco, soggettipostapriorita, soggettitiporate, soggettiinizio, soggettidiritto FROM cnd" + SkinTB + "soggetti WHERE (idsoggetti = " + idsoggetti + ") ";
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    TXsoggettidenome.Text = drd["soggettidenome"].ToString().Trim();
                    TXsoggettiindi.Text = drd["soggettiindi"].ToString().Trim();
                    TXsoggetticap.Text = drd["soggetticap"].ToString().Trim();
                    TXsoggetticitta.Text = drd["soggetticitta"].ToString().Trim();
                    TXsoggettiprov.Text = drd["soggettiprov"].ToString().Trim();
                    CBidnazioni.SelectedValue = Convert.ToInt32("0" + drd["idnazioni"].ToString().Trim()).ToString();
                    TXsoggetticf.Text = drd["soggetticf"].ToString().Trim();
                    TXsoggettipiva.Text = drd["soggettipiva"].ToString().Trim();
                    TXsoggettiemail.Text = drd["soggettiemail"].ToString().Trim();
                    TXsoggettipec.Text = drd["soggettipec"].ToString().Trim();
                    TXsoggettitel1.Text = drd["soggettitel1"].ToString().Trim();
                    TXsoggettitel2.Text = drd["soggettitel2"].ToString().Trim();
                    TXsoggettitel3.Text = drd["soggettitel3"].ToString().Trim();
                    TXsoggettifax.Text = drd["soggettifax"].ToString().Trim();
                    TXsoggettidenomealt.Text = drd["soggettidenomealt"].ToString().Trim();
                    TXsoggettiindialt.Text = drd["soggettiindialt"].ToString().Trim();
                    TXsoggetticapalt.Text = drd["soggetticapalt"].ToString().Trim();
                    TXsoggetticittaalt.Text = drd["soggetticittaalt"].ToString().Trim();
                    TXsoggettiprovalt.Text = drd["soggettiprovalt"].ToString().Trim();
                    CBidnazionialt.SelectedValue = Convert.ToInt32("0" + drd["idnazionialt"].ToString().Trim()).ToString();
                    CBsoggettipostaracco.Text = drd["soggettipostaracco"].ToString().Trim();
                    CBsoggettipostapriorita.Text = drd["soggettipostapriorita"].ToString().Trim();
                    CBsoggettitiporate.Text = drd["soggettitiporate"].ToString().Trim();
                    DPsoggettiinizio.Text = Convert.ToDateTime(drd["soggettiinizio"]).ToShortDateString();
                    CBsoggettidiritto.Text = drd["soggettidiritto"].ToString().Trim();
                    TXsoggettinote.Text = drd["soggettinote"].ToString().Trim();
                }
                conn.Close();
            }
            HIreturnCB.Value = idsoggetti.ToString();

        }

    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        string queryString = "";
        if (TXsoggettidenome.Text.Trim() == "")
        {
            LBsoggettidenome.Style.Add("display", "none");
            LBsoggettidenome2.Style.Add("display", "block");
            //TBgenerale.Show();
        }
        else
        {

            if (idsoggetti == 0)
            {
                queryString = "INSERT INTO cnd" + SkinTB + "soggetti ( soggettidenome, soggettiindi, soggetticap, soggetticitta, soggettiprov, idnazioni, soggetticf, soggettipiva, soggettiemail, soggettipec, soggettitel1, soggettitel2, soggettitel3,soggettifax, soggettinote, soggettidenomealt, soggettiindialt, soggetticapalt, soggetticittaalt, soggettiprovalt, idnazionialt, soggettipostaracco, soggettipostapriorita, soggettitiporate, soggettiinizio, soggettidiritto) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8, @Mypara9, @Mypara10, @Mypara11, @Mypara12, @Mypara13, @Mypara14, @Mypara15, @Mypara16, @Mypara17, @Mypara18, @Mypara19, @Mypara20, @Mypara21, @Mypara22, @Mypara23, @Mypara24, @Mypara25, @Mypara26)";
            }
            else
            {
                queryString = "UPDATE cnd" + SkinTB + "soggetti SET soggettidenome = @Mypara1, soggettiindi = @Mypara2, soggetticap = @Mypara3, soggetticitta = @Mypara4, soggettiprov = @Mypara5, idnazioni = @Mypara6, soggetticf = @Mypara7, soggettipiva = @Mypara8, soggettiemail = @Mypara9, soggettipec = @Mypara10, soggettitel1 = @Mypara11, soggettitel2 = @Mypara12, soggettitel3 = @Mypara13, soggettifax = @Mypara14, soggettinote = @Mypara15, soggettidenomealt = @Mypara16, soggettiindialt = @Mypara17, soggetticapalt = @Mypara18, soggetticittaalt = @Mypara19, soggettiprovalt = @Mypara20, idnazionialt = @Mypara21, soggettipostaracco = @Mypara22, soggettipostapriorita = @Mypara23, soggettitiporate = @Mypara24, soggettiinizio = @Mypara25, soggettidiritto = @Mypara26 WHERE (idsoggetti = " + idsoggetti + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", TXsoggettidenome.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara2", TXsoggettiindi.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara3", TXsoggetticap.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara4", TXsoggetticitta.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara5", TXsoggettiprov.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara6", Convert.ToInt32(CBidnazioni.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara7", TXsoggetticf.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara8", TXsoggettipiva.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara9", TXsoggettiemail.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara10", TXsoggettipec.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara11", TXsoggettitel1.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara12", TXsoggettitel2.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara13", TXsoggettitel3.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara14", TXsoggettifax.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara15", TXsoggettinote.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara16", TXsoggettidenomealt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara17", TXsoggettiindialt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara18", TXsoggetticapalt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara19", TXsoggetticittaalt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara20", TXsoggettiprovalt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara21", Convert.ToInt32(CBidnazionialt.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara22", CBsoggettipostaracco.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara23", CBsoggettipostapriorita.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara24", CBsoggettitiporate.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara25", Convert.ToDateTime(DPsoggettiinizio.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara26", CBsoggettidiritto.Text.Replace("'", "''"));
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            if (idsoggetti == 0)
            {
                SqlCommand cmd = new SqlCommand("SELECT MAX(idsoggetti) as mmax FROM cnd" + SkinTB + "soggetti ", conn);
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
                HIreturnCB.Value = idsoggetti.ToString();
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
    private void CBidnazionialt_bind()
    {
        CBidnazionialt.DataSource = null;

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
        CBidnazionialt.DataSource = CBcondotipoxx;
        CBidnazionialt.DataBind();
    }
    private void CBsoggettipostaracco_bind()
    {
        CBsoggettipostaracco.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("Raccomandata", "Raccomandata"));
        CBcondotipoxx.Add(new IDlistbox("Fax", "Fax"));
        CBcondotipoxx.Add(new IDlistbox("PEC", "PEC"));
        CBcondotipoxx.Add(new IDlistbox("Email", "Email"));

        CBsoggettipostaracco.DataSource = CBcondotipoxx;
        CBsoggettipostaracco.DataBind();
    }
    private void CBsoggettipostapriorita_bind()
    {
        CBsoggettipostapriorita.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("Prioritaria", "Prioritaria"));
        CBcondotipoxx.Add(new IDlistbox("Fax", "Fax"));
        CBcondotipoxx.Add(new IDlistbox("PEC", "PEC"));
        CBcondotipoxx.Add(new IDlistbox("Email", "Email"));

        CBsoggettipostapriorita.DataSource = CBcondotipoxx;
        CBsoggettipostapriorita.DataBind();
    }
    private void CBsoggettitiporate_bind()
    {
        CBsoggettitiporate.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("Qualsiasi", "Qualsiasi"));
        CBcondotipoxx.Add(new IDlistbox("Bollettino di pagamento", "Bollettino di pagamento"));
        CBcondotipoxx.Add(new IDlistbox("Bollettino postale", "Bollettino postale"));
        CBcondotipoxx.Add(new IDlistbox("MAV bancario", "MAV bancario"));
        CBcondotipoxx.Add(new IDlistbox("Bollettino freccia", "Bollettino freccia"));
        CBcondotipoxx.Add(new IDlistbox("Nessuno", "Nessuno"));

        CBsoggettitiporate.DataSource = CBcondotipoxx;
        CBsoggettitiporate.DataBind();
    }
    private void CBsoggettidiritto_bind()
    {
        CBsoggettidiritto.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("Locazione", "Locazione"));
        CBcondotipoxx.Add(new IDlistbox("Leasing", "Leasing"));
        CBcondotipoxx.Add(new IDlistbox("Comodato", "Comodato"));
        CBcondotipoxx.Add(new IDlistbox("Diritto di Uso", "Diritto di Uso"));
        CBcondotipoxx.Add(new IDlistbox("Diritto di abitazione", "Diritto di abitazione"));
        CBcondotipoxx.Add(new IDlistbox("Altri diritti", "Altri diritti"));

        CBsoggettidiritto.DataSource = CBcondotipoxx;
        CBsoggettidiritto.DataBind();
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