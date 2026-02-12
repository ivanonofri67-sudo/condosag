using System;
using System.Configuration;
using System.Collections;
using System.Data.SqlClient;


public partial class IFcondocatastoedit : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDdaticatasto;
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
        int IDdaticatasto = Convert.ToInt32("0" + Request.QueryString["iddaticatasto"]);
        //string condostrucodpala = Request.QueryString["condostrucodpala"].Trim();
        LBnomecondo.InnerHtml = Request.QueryString["condominio"];
        string queryString = "";

        if (IsPostBack)
        {
            if (IDdaticatasto == 0)
            {
                queryString = "INSERT INTO cnd" + SkinTB + "daticatasto ( idcondominio, catatipodoma, catacomunecod, catatipo, cataparte, catacomune, catafoglio, cataparticella, catapartitipo, catasubalte, catadomdata, catadomnum, catadomprov, catanote) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8, @Mypara9, @Mypara10, @Mypara11, @Mypara12, @Mypara13, @Mypara14)";
            }
            else
            {
                queryString = "UPDATE cnd" + SkinTB + "daticatasto SET idcondominio = @Mypara1, catatipodoma = @Mypara2, catacomunecod = @Mypara3, catatipo = @Mypara4, cataparte = @Mypara5, catacomune = @Mypara6, catafoglio = @Mypara7, cataparticella = @Mypara8, catapartitipo = @Mypara9, catasubalte = @Mypara10, catadomdata = @Mypara11, catadomnum = @Mypara12, catadomprov = @Mypara13, catanote = @Mypara14 WHERE (IDdaticatasto = " + IDdaticatasto + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", idcondominio);
            if (CBcatatipodoma.Text == "Immobile accatastato")
            {
                comandoSQL.Parameters.AddWithValue("@Mypara2", 1);
            }
            else
            {
                comandoSQL.Parameters.AddWithValue("@Mypara2", 2);
            }
            comandoSQL.Parameters.AddWithValue("@Mypara3", TXcatacomunecod.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara4", CBcatatipo.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara5", CBcataparte.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara6", TXcatacomune.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara7", TXcatafoglio.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara8", TXcataparticella.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara9", CBcatapartitipo.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara10", TXcatasubalte.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara11", Convert.ToDateTime(DPcatadomdata.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara12", TXcatadomnum.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara13", TXcatadomprov.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara14", TXcatanote.Text.Replace("'", "''"));
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);

        }
        CBcatatipodoma_bind();
        CBcatatipo_bind();
        CBcataparte_bind();
        CBcatapartitipo_bind();
        CBcatatipodoma.Attributes.Add("onchange", "CBcatatipodoma_change()");
        if (IDdaticatasto == 0)
        {

            CBcatatipodoma.Text = "Immobile accatastato";
            LBcatastotitolo.Style.Add("color", "#0000FF");
            LBcatastotitolo.Style.Add("background-color", "#ff0000");
            LBcatastotitolo.InnerHtml = "Inserimento nuovi dati catastali :";
            TXcatacomunecod.Text = "";
            CBcatatipo.Text = "U";
            CBcataparte.Text = "I";
            TXcatacomune.Text = "";
            TXcatafoglio.Text = "";
            TXcataparticella.Text = "";
            CBcatapartitipo.Text = "E";
            TXcatasubalte.Text = "";
            DPcatadomdata.Text = DateTime.Now.ToShortDateString();
            TXcatadomnum.Text = "";
            TXcatadomprov.Text = "";
            TXcatanote.Text = "";
        }
        else
        {
            LBcatastotitolo.Style.Add("background-color", "#00ff21");
            LBcatastotitolo.InnerHtml = "Modifica dati catastali :";
            queryString = "SELECT IDdaticatasto, idcondominio, catatipodoma, catacomunecod, catatipo, cataparte, catacomune, catafoglio, cataparticella, catapartitipo, catasubalte, catadomdata, catadomnum, catadomprov, catanote FROM cnd" + SkinTB + "daticatasto WHERE (IDdaticatasto = " + IDdaticatasto + ") ";
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {

                if (Convert.ToInt16(drd["catatipodoma"].ToString()) == 1)
                {
                    CBcatatipodoma.Text = "Immobile accatastato";
                }
                else
                {
                    CBcatatipodoma.Text = "Domanda accatastamento";
                }

                TXcatacomunecod.Text = drd["catacomunecod"].ToString().Trim();
                CBcatatipo.Text = drd["catatipo"].ToString().Trim();
                CBcataparte.Text = drd["cataparte"].ToString().Trim();
                TXcatacomune.Text = drd["catacomune"].ToString().Trim();
                TXcatafoglio.Text = drd["catafoglio"].ToString().Trim();
                TXcataparticella.Text = drd["cataparticella"].ToString().Trim();
                CBcatapartitipo.Text = drd["catapartitipo"].ToString().Trim();
                TXcatasubalte.Text = drd["catasubalte"].ToString().Trim();
                DPcatadomdata.Text = Convert.ToDateTime(drd["catadomdata"]).ToShortDateString();
                TXcatadomnum.Text = drd["catadomnum"].ToString().Trim();
                TXcatadomprov.Text = drd["catadomprov"].ToString().Trim();
                TXcatanote.Text = drd["catanote"].ToString().Trim();
            }
            conn.Close();
        }
    }
    private void CBcatatipodoma_bind()
    {
        CBcatatipodoma.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("Immobile accatastato", "Immobile accatastato"));
        CBcondotipoxx.Add(new IDlistbox("Domanda accatastamento", "Domanda accatastamento"));

        CBcatatipodoma.DataSource = CBcondotipoxx;
        CBcatatipodoma.DataBind();
    }
    private void CBcatatipo_bind()
    {
        CBcatatipo.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("T", "T"));
        CBcondotipoxx.Add(new IDlistbox("U", "U"));

        CBcatatipo.DataSource = CBcondotipoxx;
        CBcatatipo.DataBind();
    }
    private void CBcataparte_bind()
    {
        CBcataparte.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("I", "I"));
        CBcondotipoxx.Add(new IDlistbox("P", "P"));

        CBcataparte.DataSource = CBcondotipoxx;
        CBcataparte.DataBind();
    }
    private void CBcatapartitipo_bind()
    {
        CBcatapartitipo.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("F", "F"));
        CBcondotipoxx.Add(new IDlistbox("E", "E"));

        CBcatapartitipo.DataSource = CBcondotipoxx;
        CBcatapartitipo.DataBind();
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