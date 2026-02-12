using System;
using System.Configuration;
using System.Collections;
using System.Data.SqlClient;


public partial class IFcondoattivita : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int vgruppo = 0;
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
        if (!IsPostBack)
        {
            CBgruppoattivita_bind();
        }
        DGforniattivita_bind();
    }
    private void DGforniattivita_bind()
    {
        DGforniattivita.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idattivita, forniattivita FROM cnd" + SkinTB + "forniattivita WHERE (fornigruppo = " + Convert.ToInt32("0" + CBgruppoattivita.SelectedValue) + ")", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idattivita"].ToString().Trim(), drd["forniattivita"].ToString().Trim()));
        }
        conn.Close();
        DGforniattivita.DataSource = CBcondotipoxx;
        DGforniattivita.DataBind();
    }
    private void CBgruppoattivita_bind()
    {
        CBgruppoattivita.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        CBcondotipoxx.Add(new IDlistbox("1", "Spese generali proprietà"));
        CBcondotipoxx.Add(new IDlistbox("2", "Spese generali conduttori"));
        CBcondotipoxx.Add(new IDlistbox("3", "Spese acqua potabile"));
        CBcondotipoxx.Add(new IDlistbox("4", "Spese riscaldamento"));
        CBcondotipoxx.Add(new IDlistbox("5", "Spese ascensore"));
        CBcondotipoxx.Add(new IDlistbox("6", "Spese varie"));
        CBgruppoattivita.DataSource = CBcondotipoxx;
        CBgruppoattivita.DataBind();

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