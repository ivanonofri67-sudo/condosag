using System;
using System.Configuration;
using System.Collections;
using System.Drawing;
using System.Web.UI;
using System.Data.SqlClient;
using System.Globalization;


public partial class IFcondomovimentigestione3 : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idmovimenti;
    public string condominio;
    public string movigruppo;
    protected String PostBackStr;
    public int idmovidesti;
    public int idmoviori;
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
        idmovimenti = Convert.ToInt32("0" + Request.QueryString["idmovimenti"]);
        condominio = Request.QueryString["condominio"];
        movigruppo = Request.QueryString["movigruppo"];
        HIidcondominio.Value = idcondominio.ToString();
        HIcondominio.Value = Request.QueryString["condominio"];
        string queryString = "";

        if (IsPostBack)
        {

        }
        else
        {
            CBrisorsaori_bind();
            CBrisorsadesti_bind();
            LBnomecondo.InnerHtml = condominio;
            if (idmovimenti == 0)
            {

                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Inserimento nuovo movimento giroconto:";
                DPmovidatacompe.Text = DateTime.Now.ToShortDateString();

                TXmoviimpo.Text = "0.00";
                CBrisorsaori.SelectedValue = "0";
                CBrisorsadesti.SelectedValue = "0";
                TXmovidescri.Text = "";
                TXmovirifpaga.Text = "";
                TXmoviriffatt.Text = "";

                int vTXmoviprotocol = 1;
                SqlCommand cmd = new SqlCommand("SELECT MAX(moviprotocol) AS mmax FROM cnd" + SkinTB + "movimenti WHERE (movigruppo = N'" + movigruppo.ToString() + "')", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    if (drd["mmax"].ToString().Trim() == "")
                    {
                        vTXmoviprotocol = 1;
                    }
                    else
                    {
                        vTXmoviprotocol = Convert.ToInt32("0" + drd["mmax"].ToString().Trim().Substring(1)) + 1;
                    }
                }
                conn.Close();
                TXmoviprotocol.Text = movigruppo.ToString() + vTXmoviprotocol.ToString();

            }
            else
            {

                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica movimento giroconto:";
                string vmoviorder = "";
                idmovidesti = 0;
                idmoviori = 0;


                SqlCommand cmd = new SqlCommand("SELECT moviorder FROM cnd" + SkinTB + "movimenti WHERE (idmovimenti = " + idmovimenti + ")", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    vmoviorder = drd["moviorder"].ToString().Trim();
                }
                conn.Close();

                cmd = new SqlCommand("SELECT idmovimenti FROM cnd" + SkinTB + "movimenti WHERE (moviorder = '" + vmoviorder.Substring(0, 9) + "') AND (moviimpo < 0)", conn);
                conn.Open();
                idmoviori = 0;
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    idmoviori = Convert.ToInt32(drd["idmovimenti"].ToString().Trim());
                }
                conn.Close();

                idmovidesti = idmovimenti;

                int coefnega = 1;
                queryString = "SELECT moviprotocol, movidatacompe, movidescri, moviimpo, idrisorsa, movirifpaga, moviriffatt FROM cnd" + SkinTB + "movimenti WHERE (idmovimenti = " + idmovidesti + ")";
                cmd = new SqlCommand(queryString, conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    DPmovidatacompe.Text = Convert.ToDateTime(drd["movidatacompe"]).ToShortDateString();
                    if (Convert.ToDecimal(drd["moviimpo"].ToString().Trim()) < 0)
                    {
                        TXmoviimpo.ForeColor = Color.Red;
                        coefnega = -1;
                    }
                    else
                    {
                        TXmoviimpo.ForeColor = Color.Black;
                        coefnega = 1;
                    };
                    TXmoviimpo.Text = Tx_formatt_leave((Convert.ToDecimal(drd["moviimpo"].ToString().Trim()) * coefnega).ToString());
                    CBrisorsadesti.SelectedValue = Convert.ToInt32("0" + drd["idrisorsa"].ToString().Trim()).ToString();
                    TXmovidescri.Text = drd["movidescri"].ToString().Trim();
                    TXmovirifpaga.Text = drd["movirifpaga"].ToString().Trim();
                    TXmoviriffatt.Text = drd["moviriffatt"].ToString().Trim();
                    TXmoviprotocol.Text = drd["moviprotocol"].ToString().Trim();
                }
                conn.Close();
                queryString = "SELECT idrisorsa FROM cnd" + SkinTB + "movimenti WHERE (idmovimenti = " + idmoviori + ")";
                cmd = new SqlCommand(queryString, conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    CBrisorsaori.SelectedValue = Convert.ToInt32("0" + drd["idrisorsa"].ToString().Trim()).ToString();
                }
                conn.Close();

            }
        }
    }
    protected void Btsalva_Click(object sender, EventArgs e)
    {
        int coefnega = 1;
        string queryString = "";
        string queryString2 = "";
        int vmoviorder = 0;
        bool xxxpass = true;
        if (CBrisorsaori.SelectedValue == "0") { xxxpass = false; LBcbrisorsaori.Visible = false; LBcbrisorsaori2.Visible = true; }
        if (CBrisorsadesti.SelectedValue == "0" || Convert.ToInt16(CBrisorsadesti.SelectedValue) == Convert.ToInt16(CBrisorsaori.SelectedValue)) { xxxpass = false; LBcbrisorsadesti.Visible = false; LBcbrisorsadesti2.Visible = true; }
        if (Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) == 0) { xxxpass = false; LBimporto.Visible = false; LBimporto2.Visible = true; }
        if (xxxpass)
        {
            if (idmovidesti == 0)
            {
                int mmax = 0;
                SqlCommand cmd = new SqlCommand("SELECT MAX(idmovimenti) as mmax FROM cnd" + SkinTB + "movimenti ", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    mmax = Convert.ToInt32("0" + drd["mmax"].ToString().Trim());
                }
                conn.Close();
                vmoviorder = mmax + 1;
                queryString = "INSERT INTO cnd" + SkinTB + "movimenti ( moviprotocol, movidatacompe, movidescri, moviimpo, idrisorsa, movirifpaga, moviriffatt, moviorder, idcondominio, movigruppo ) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8, @Mypara9, @Mypara10)";
                queryString2 = queryString;
            }
            else
            {
                vmoviorder = idmovidesti;
                queryString = "UPDATE cnd" + SkinTB + "movimenti SET moviprotocol = @Mypara1, movidatacompe = @Mypara2, movidescri = @Mypara3, moviimpo = @Mypara4, idrisorsa = @Mypara5, movirifpaga = @Mypara6, moviriffatt = @Mypara7, moviorder = @Mypara8, idcondominio = @Mypara9, movigruppo = @Mypara10 WHERE (idmovimenti = " + idmovidesti + ")";
                queryString2 = "UPDATE cnd" + SkinTB + "movimenti SET moviprotocol = @Mypara1, movidatacompe = @Mypara2, movidescri = @Mypara3, moviimpo = @Mypara4, idrisorsa = @Mypara5, movirifpaga = @Mypara6, moviriffatt = @Mypara7, moviorder = @Mypara8, idcondominio = @Mypara9, movigruppo = @Mypara10 WHERE (idmovimenti = " + idmoviori + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", TXmoviprotocol.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToDateTime(DPmovidatacompe.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara3", TXmovidescri.Text.Replace("'", "''"));
            if (Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) < 0) { coefnega = -1; } else { coefnega = 1; };
            comandoSQL.Parameters.AddWithValue("@Mypara4", System.Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) * coefnega);
            comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToInt32(CBrisorsadesti.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara6", TXmovirifpaga.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara7", TXmoviriffatt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara8", moviorder_formatta(vmoviorder.ToString().Trim()));
            comandoSQL.Parameters.AddWithValue("@Mypara9", idcondominio);
            comandoSQL.Parameters.AddWithValue("@Mypara10", movigruppo);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            comandoSQL = new SqlCommand(queryString2, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", TXmoviprotocol.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToDateTime(DPmovidatacompe.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara3", TXmovidescri.Text.Replace("'", "''"));
            if (Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) > 0) { coefnega = -1; } else { coefnega = 1; };
            comandoSQL.Parameters.AddWithValue("@Mypara4", System.Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) * coefnega);
            comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToInt32(CBrisorsaori.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara6", TXmovirifpaga.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara7", TXmoviriffatt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara8", moviorder_formatta(vmoviorder.ToString().Trim()));
            comandoSQL.Parameters.AddWithValue("@Mypara9", idcondominio);
            comandoSQL.Parameters.AddWithValue("@Mypara10", movigruppo);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
        }
    }
    private string moviorder_formatta(string idd)
    {
        string aa = ("000000000" + idd.Trim()).Substring(("000000000" + idd.Trim()).Length - 9);
        return ("000000000" + idd.Trim()).Substring(("000000000" + idd.Trim()).Length - 9);

    }
    private void CBrisorsaori_bind()
    {
        CBrisorsaori.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idrisorsa, risorsatipo, risorsanome, '' AS fondo FROM cnd" + SkinTB + "risorsa WHERE (idcondominio = " + idcondominio + ") UNION SELECT cnd" + SkinTB + "fondi.idfondi + 10000 AS Expr1, risorsa_1.risorsatipo, risorsa_1.risorsanome, cnd" + SkinTB + "fondi.fondidescri FROM cnd" + SkinTB + "fondi LEFT OUTER JOIN cnd" + SkinTB + "risorsa AS risorsa_1 ON cnd" + SkinTB + "fondi.idrisorsa = risorsa_1.idrisorsa WHERE (cnd" + SkinTB + "fondi.idcondominio = " + idcondominio + ")", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            if (Convert.ToInt32(drd["idrisorsa"].ToString().Trim()) > 10000)
            {
                CBcondotipoxx.Add(new IDlistbox(drd["idrisorsa"].ToString().Trim(), drd["fondo"].ToString().Trim() + " (" + drd["risorsatipo"].ToString().Trim() + ": " + drd["risorsanome"].ToString().Trim() + ")"));
            }
            else
            {
                CBcondotipoxx.Add(new IDlistbox(drd["idrisorsa"].ToString().Trim(), drd["risorsatipo"].ToString().Trim() + ": " + drd["risorsanome"].ToString().Trim()));
            }
        }
        conn.Close();
        CBrisorsaori.DataSource = CBcondotipoxx;
        CBrisorsaori.DataBind();
    }
    private void CBrisorsadesti_bind()
    {
        CBrisorsadesti.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idrisorsa, risorsatipo, risorsanome, '' AS fondo FROM cnd" + SkinTB + "risorsa WHERE (idcondominio = " + idcondominio + ") UNION SELECT cnd" + SkinTB + "fondi.idfondi + 10000 AS Expr1, risorsa_1.risorsatipo, risorsa_1.risorsanome, cnd" + SkinTB + "fondi.fondidescri FROM cnd" + SkinTB + "fondi LEFT OUTER JOIN cnd" + SkinTB + "risorsa AS risorsa_1 ON cnd" + SkinTB + "fondi.idrisorsa = risorsa_1.idrisorsa WHERE (cnd" + SkinTB + "fondi.idcondominio = " + idcondominio + ")", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            if (Convert.ToInt32(drd["idrisorsa"].ToString().Trim()) > 10000)
            {
                CBcondotipoxx.Add(new IDlistbox(drd["idrisorsa"].ToString().Trim(), drd["fondo"].ToString().Trim() + " (" + drd["risorsatipo"].ToString().Trim() + ": " + drd["risorsanome"].ToString().Trim() + ")"));
            }
            else
            {
                CBcondotipoxx.Add(new IDlistbox(drd["idrisorsa"].ToString().Trim(), drd["risorsatipo"].ToString().Trim() + ": " + drd["risorsanome"].ToString().Trim()));
            }
        }
        conn.Close();
        CBrisorsadesti.DataSource = CBcondotipoxx;
        CBrisorsadesti.DataBind();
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