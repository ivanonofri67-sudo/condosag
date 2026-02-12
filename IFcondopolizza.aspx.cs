using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Data.SqlClient;


public partial class IFcondopolizza : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDpolizzaass;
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
        IDpolizzaass = Convert.ToInt32("0" + Request.QueryString["idpolizzaass"]);
        LBnomecondo.InnerHtml = Request.QueryString["condominio"];
        HIidcondominio.Value = idcondominio.ToString();
        HIcondominio.Value = Request.QueryString["condominio"];

        string queryString = "";
        if (IsPostBack)
        {
            string xcbforni = Convert.ToInt32("0" + HIreturnCB.Value).ToString();

            if (xcbforni != "0")
            {
                CBforni_bind();
                CBforni.SelectedValue = xcbforni;
            }
            
        }
        else
        {

            CBforni_bind();
            CBpolizzamesi_bind();
            if (IDpolizzaass == 0)
            {
                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Inserimento nuovi dati polizza :";
                CBforni.SelectedValue = "0";
                TXpolizzanum.Text = "";
                DPpolizzascadpremio.Text = DateTime.Now.ToShortDateString();
                DPpolizzascad.Text = DateTime.Now.ToShortDateString();
                CBpolizzamesi.Text = "1";
                TXpolizzanote.Text = "";
            }
            else
            {
                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica dati polizza :";
                queryString = "SELECT IDpolizzaass, IDforni, polizzanum, polizzascadpremio, polizzamesi, polizzascad, polizzanote, idcondopolizza FROM cnd" + SkinTB + "polizzaass WHERE (IDpolizzaass = " + IDpolizzaass + ") ";
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    CBforni.SelectedValue = Convert.ToInt32("0" + drd["IDforni"].ToString().Trim()).ToString();
                    TXpolizzanum.Text = drd["polizzanum"].ToString().Trim();
                    DPpolizzascadpremio.Text = Convert.ToDateTime(drd["polizzascadpremio"]).ToShortDateString();
                    DPpolizzascad.Text = Convert.ToDateTime(drd["polizzascad"]).ToShortDateString();
                    CBpolizzamesi.Text = drd["polizzamesi"].ToString().Trim();
                    TXpolizzanote.Text = drd["polizzanote"].ToString().Trim();

                }
                conn.Close();
            }
        }
    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        string queryString = "";
        if (IDpolizzaass == 0)
        {
            queryString = "INSERT INTO cnd" + SkinTB + "polizzaass ( IDforni, polizzanum, polizzascadpremio, polizzamesi, polizzascad, polizzanote, idcondopolizza) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7)";
        }
        else
        {
            queryString = "UPDATE cnd" + SkinTB + "polizzaass SET IDforni = @Mypara1, polizzanum = @Mypara2, polizzascadpremio = @Mypara3, polizzamesi = @Mypara4, polizzascad = @Mypara5, polizzanote = @Mypara6, idcondopolizza = @Mypara7 WHERE (IDpolizzaass = " + IDpolizzaass + ")";
        }
        SqlCommand comandoSQL = new SqlCommand(queryString, conn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToInt32(CBforni.SelectedValue));
        comandoSQL.Parameters.AddWithValue("@Mypara2", TXpolizzanum.Text.Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara3", Convert.ToDateTime(DPpolizzascadpremio.Text));
        comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToInt16(CBpolizzamesi.Text));
        comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToDateTime(DPpolizzascad.Text));
        comandoSQL.Parameters.AddWithValue("@Mypara6", TXpolizzanote.Text.Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara7", idcondominio);
        conn.Open();
        comandoSQL.ExecuteNonQuery();
        conn.Close();
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);


    }
    private void CBforni_bind()
    {
        CBforni.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idforni, forniragsoc FROM cnd" + SkinTB + "forni", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idforni"].ToString().Trim(), drd["forniragsoc"].ToString().Trim()));
        }
        conn.Close();
        CBforni.DataSource = CBcondotipoxx;
        CBforni.DataBind();
    }
    private void CBpolizzamesi_bind()
    {
        CBpolizzamesi.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        for (int i = 1; i <= 60; i++)
        {
            CBcondotipoxx.Add(new IDlistbox("" + i, "" + i));
        }

        CBpolizzamesi.DataSource = CBcondotipoxx;
        CBpolizzamesi.DataBind();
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