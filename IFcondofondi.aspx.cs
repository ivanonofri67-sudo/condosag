using System;
using System.Configuration;
using System.Collections;
using System.Data.SqlClient;
using System.Globalization;

public partial class IFcondofondi : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDfondi;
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
        IDfondi = Convert.ToInt32("0" + Request.QueryString["idfondi"]);
        LBnomecondo.InnerHtml = Request.QueryString["condominio"];
        string queryString = "";
        if (IsPostBack)
        {
            if (TXfondidescri.Text.Trim() == "")
            {
                LBfondidescri.Style.Add("display", "none");
                LBfondidescri2.Style.Add("display", "block");
            }
            else
            {

                if (IDfondi == 0)
                {
                    queryString = "INSERT INTO cnd" + SkinTB + "fondi ( idcondominio, idrisorsa, fondidescri, fondisaldoinizio) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4)";
                }
                else
                {
                    queryString = "UPDATE cnd" + SkinTB + "fondi SET idcondominio = @Mypara1, idrisorsa = @Mypara2, fondidescri = @Mypara3, fondisaldoinizio = @Mypara4 WHERE (idfondi = " + IDfondi + ")";
                }
                SqlCommand comandoSQL = new SqlCommand(queryString, conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", idcondominio);
                comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToInt32(CBrisorsa.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@Mypara3", TXfondidescri.Text.Replace("'", "''"));
                comandoSQL.Parameters.AddWithValue("@Mypara4", System.Convert.ToDecimal(TXfondisaldoinizio.Text.Replace(",", "").Replace(".", ",")));
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
            }
        }

        CBrisorsa_bind();
        if (IDfondi == 0)
        {
            LBtitolo.Style.Add("color", "#0000FF");
            LBtitolo.Style.Add("background-color", "#ff0000");
            LBtitolo.InnerHtml = "Inserimento nuovi dati Fondi :";
            TXfondidescri.Text = "";
            CBrisorsa.SelectedValue = "0";
            TXfondisaldoinizio.Text = "0.00";
        }
        else
        {

            LBtitolo.Style.Add("background-color", "#00ff21");
            LBtitolo.InnerHtml = "Modifica dati Fondi :";
            queryString = "SELECT idfondi, idcondominio, idrisorsa, fondidescri, fondisaldoinizio FROM cnd" + SkinTB + "fondi WHERE (idfondi = " + IDfondi + ")";
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                TXfondidescri.Text = drd["fondidescri"].ToString().Trim();
                CBrisorsa.SelectedValue = Convert.ToInt32("0" + drd["idrisorsa"].ToString().Trim()).ToString();
                TXfondisaldoinizio.Text = Tx_formatt_leave(drd["fondisaldoinizio"].ToString().Trim());

            }
            conn.Close();
        }
    }
    private void CBrisorsa_bind()
    {
        CBrisorsa.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idrisorsa, risorsatipo, risorsanome FROM cnd" + SkinTB + "risorsa WHERE (idcondominio = " + idcondominio + ")", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idrisorsa"].ToString(), drd["risorsatipo"].ToString().Trim() + " : " + drd["risorsanome"].ToString().Trim()));
        }
        conn.Close();
        CBrisorsa.DataSource = CBcondotipoxx;
        CBrisorsa.DataBind();
    }
    public bool IsNumeric(string numero)
    {
        try
        {
            Int32.Parse(numero);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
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