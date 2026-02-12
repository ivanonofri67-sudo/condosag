using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;

public partial class AjaxTBMsoggettisub : System.Web.UI.Page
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

            idsoggetti = Convert.ToInt32("0" + Request.QueryString["idsoggetti"]);
            //string queryString = "SELECT idsoggetti, soggettidenome, soggettiindi, soggetticap, soggetticitta, soggettiprov, idnazioni, soggetticf, soggettipiva, soggettiemail, soggettipec, soggettitel1, soggettitel2, soggettitel3, soggettifax, soggettinote, soggettidenomealt, soggettiindialt, soggetticapalt, soggetticittaalt, soggettiprovalt, idnazionialt, soggettipostaracco, soggettipostapriorita, soggettitiporate, soggettiinizio, soggettidiritto FROM cnd" + SkinTB + "soggetti WHERE (idsoggetti = " + idsoggetti + ") ";
            string queryString = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "soggetti.soggettiindi, cnd" + SkinTB + "soggetti.soggetticap, cnd" + SkinTB + "soggetti.soggetticitta, cnd" + SkinTB + "soggetti.soggettiprov, cnd" + SkinTB + "soggetti.idnazioni, cnd" + SkinTB + "soggetti.soggetticf, cnd" + SkinTB + "soggetti.soggettipiva, cnd" + SkinTB + "soggetti.soggettiemail, cnd" + SkinTB + "soggetti.soggettipec, cnd" + SkinTB + "soggetti.soggettitel1, cnd" + SkinTB + "soggetti.soggettitel2, cnd" + SkinTB + "soggetti.soggettitel3, cnd" + SkinTB + "soggetti.soggettifax, cnd" + SkinTB + "soggetti.soggettinote, cnd" + SkinTB + "soggetti.soggettidenomealt, cnd" + SkinTB + "soggetti.soggettiindialt, cnd" + SkinTB + "soggetti.soggetticapalt, cnd" + SkinTB + "soggetti.soggetticittaalt, cnd" + SkinTB + "soggetti.soggettiprovalt, cnd" + SkinTB + "soggetti.idnazionialt, cnd" + SkinTB + "soggetti.soggettipostaracco, cnd" + SkinTB + "soggetti.soggettipostapriorita, cnd" + SkinTB + "soggetti.soggettitiporate, cnd" + SkinTB + "soggetti.soggettiinizio, cnd" + SkinTB + "soggetti.soggettidiritto, cnd" + SkinTB + "nazioni.nazioni, nazioni_1.nazioni AS nazionialt FROM cnd" + SkinTB + "soggetti LEFT OUTER JOIN cnd" + SkinTB + "nazioni AS nazioni_1 ON cnd" + SkinTB + "soggetti.idnazionialt = nazioni_1.idnazioni LEFT OUTER JOIN cnd" + SkinTB + "nazioni ON cnd" + SkinTB + "soggetti.idnazioni = cnd" + SkinTB + "nazioni.idnazioni WHERE (idsoggetti = " + idsoggetti + ") ";
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                LBsoggettidenome.Text = drd["soggettidenome"].ToString().Trim();
                LBsoggettiindi.Text = drd["soggettiindi"].ToString().Trim();
                LBsoggetticap.Text = drd["soggetticap"].ToString().Trim();
                LBsoggetticitta.Text = drd["soggetticitta"].ToString().Trim();
                LBsoggettiprov.Text = drd["soggettiprov"].ToString().Trim();
                LBnazioni.Text = drd["nazioni"].ToString().Trim();
                LBsoggetticf.Text = drd["soggetticf"].ToString().Trim();
                LBsoggettipiva.Text = drd["soggettipiva"].ToString().Trim();
                LBsoggettiemail.Text = drd["soggettiemail"].ToString().Trim();
                LBsoggettipec.Text = drd["soggettipec"].ToString().Trim();
                LBsoggettitel1.Text = drd["soggettitel1"].ToString().Trim();
                LBsoggettitel2.Text = drd["soggettitel2"].ToString().Trim();
                LBsoggettitel3.Text = drd["soggettitel3"].ToString().Trim();
                LBsoggettifax.Text = drd["soggettifax"].ToString().Trim();
                LBsoggettidenomealt.Text = drd["soggettidenomealt"].ToString().Trim();
                LBsoggettiindialt.Text = drd["soggettiindialt"].ToString().Trim();
                LBsoggetticapalt.Text = drd["soggetticapalt"].ToString().Trim();
                LBsoggetticittaalt.Text = drd["soggetticittaalt"].ToString().Trim();
                LBsoggettiprovalt.Text = drd["soggettiprovalt"].ToString().Trim();
                LBnazionialt.Text= drd["nazionialt"].ToString().Trim();
                LBsoggettipostaracco.Text = drd["soggettipostaracco"].ToString().Trim();
                LBsoggettipostapriorita.Text = drd["soggettipostapriorita"].ToString().Trim();
                LBsoggettitiporate.Text = drd["soggettitiporate"].ToString().Trim();
                LBsoggettiinizio.Text = Convert.ToDateTime(drd["soggettiinizio"]).ToShortDateString();
                LBsoggettidiritto.Text = drd["soggettidiritto"].ToString().Trim();
                LBsoggettinote.Text = drd["soggettinote"].ToString().Trim();
            }
            conn.Close();

        }
    }