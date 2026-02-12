using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Data.SqlClient;


public partial class IFcondoincarichi : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDincarichi;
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
        IDincarichi = Convert.ToInt32("0" + Request.QueryString["idincarichi"]);
        LBnomecondo.InnerHtml = Request.QueryString["condominio"];
        HIidcondominio.Value = idcondominio.ToString();
        HIcondominio.Value = Request.QueryString["condominio"];
        string queryString = "";
        if (IsPostBack)
        {
            string xcreturnCB = Convert.ToInt32("0" + HIreturnCB.Value).ToString();

            if (xcreturnCB != "0")
            {
                CBidsoggetti_bind();
                CBidsoggetti.SelectedValue = xcreturnCB;
            }

        }

        CBidsoggetti_bind();
        CBidtipoinca_bind();
        if (IDincarichi == 0)
        {

            LBtitolo.Style.Add("color", "#0000FF");
            LBtitolo.Style.Add("background-color", "#ff0000");
            LBtitolo.InnerHtml = "Inserimento nuovi dati polizza :";
            CBidsoggetti.SelectedValue = "0";
            CBidtipoinca.SelectedValue = "0";
            TXincanote.Text = "";
        }
        else
        {

            LBtitolo.Style.Add("background-color", "#00ff21");
            LBtitolo.InnerHtml = "Modifica dati polizza :";
            queryString = "SELECT IDincarichi, IDsoggetti, IDtipoinca, incanote, Idcondoincarichi FROM cnd" + SkinTB + "incarichi WHERE (IDincarichi = " + IDincarichi + ") ";
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                CBidsoggetti.SelectedValue = Convert.ToInt32("0" + drd["IDsoggetti"].ToString().Trim()).ToString();
                CBidtipoinca.SelectedValue = Convert.ToInt32("0" + drd["IDtipoinca"].ToString().Trim()).ToString();
                TXincanote.Text = drd["incanote"].ToString().Trim();

            }
            conn.Close();
        }
    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        string queryString = "";
        if (IDincarichi == 0)
        {
            queryString = "INSERT INTO cnd" + SkinTB + "incarichi ( IDsoggetti, IDtipoinca, incanote, Idcondoincarichi) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4)";
        }
        else
        {
            queryString = "UPDATE cnd" + SkinTB + "incarichi SET IDsoggetti = @Mypara1, IDtipoinca = @Mypara2, incanote = @Mypara3, Idcondoincarichi = @Mypara4 WHERE (IDincarichi = " + IDincarichi + ")";
        }
        SqlCommand comandoSQL = new SqlCommand(queryString, conn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToInt32(CBidsoggetti.SelectedValue));
        comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToInt32(CBidtipoinca.SelectedValue));
        comandoSQL.Parameters.AddWithValue("@Mypara3", TXincanote.Text.Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara4", idcondominio);
        conn.Open();
        comandoSQL.ExecuteNonQuery();
        conn.Close();
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);


    }

    private void CBidsoggetti_bind()
    {
        CBidsoggetti.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idsoggetti, soggettidenome FROM cnd" + SkinTB + "soggetti", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idsoggetti"].ToString().Trim(), drd["soggettidenome"].ToString().Trim()));
        }
        conn.Close();
        CBidsoggetti.DataSource = CBcondotipoxx;
        CBidsoggetti.DataBind();
    }
    private void CBidtipoinca_bind()
    {
        CBidtipoinca.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT IDtipoincarichi, tipoincarichi FROM cnd" + SkinTB + "tipoincarichi", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["IDtipoincarichi"].ToString().Trim(), drd["tipoincarichi"].ToString().Trim()));
        }
        conn.Close();
        CBidtipoinca.DataSource = CBcondotipoxx;
        CBidtipoinca.DataBind();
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