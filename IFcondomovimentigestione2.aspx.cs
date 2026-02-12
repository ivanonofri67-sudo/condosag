using System;
using System.Configuration;
using System.Collections;
using System.Drawing;
using System.Web.UI;
using System.Data.SqlClient;
using System.Globalization;


public partial class IFcondomovimentigestione2 : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idmovimenti;
    public string condominio;
    public string movigruppo = "V";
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
            CBrisorsa_bind();
            CBidunita_bind();
            LBnomecondo.InnerHtml = condominio;
            if (idmovimenti == 0)
            {

                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Inserimento nuovo versamento soggetto:";
                DPmovidatacompe.Text = DateTime.Now.ToShortDateString();
                DPmovidatapaga.Text = DateTime.Now.ToShortDateString();
                CHmovipagasi.Checked = false;
                DPmovidatapaga.Visible = false;
                TXmoviimpo.Text = "0.00";
                CBrisorsa.SelectedValue = "0";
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


                cmd = new SqlCommand("SELECT idrisorsa FROM cnd" + SkinTB + "risorsa WHERE (idcondominio = " + idcondominio + ") AND (risorsapredef = 1)", conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    CBrisorsa.SelectedValue = drd["idrisorsa"].ToString().Trim();
                }
                conn.Close();
                CBsoggetto_bind();

            }
            else
            {
                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica versamento soggetto:";
                int coefnega = 1;
                queryString = "SELECT idunita, idforni, moviorder, idattivita, movidatacompe, movidatapaga, movipagasi, movidatafatt, movifattsi, movidatascad, moviimpo, movidescri, movirifpaga, moviriffatt, moviprotocol, idrisorsa, moviriparti, moviritaccimpo, moviritaccinteressi, moviritaccdiffe, movi770lordo, movi770nosogge, movi770nosogge2, movi770imponibile, movi770ritsospe, idmovimenti, movirelmovi FROM cnd" + SkinTB + "movimenti WHERE (idmovimenti = " + idmovimenti + ")";
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    DPmovidatacompe.Text = Convert.ToDateTime(drd["movidatacompe"]).ToShortDateString();
                    DPmovidatapaga.Text = Convert.ToDateTime(drd["movidatapaga"]).ToShortDateString();
                    CHmovipagasi.Checked = Convert.ToBoolean(drd["movipagasi"]);
                    if (CHmovipagasi.Checked)
                    {
                        DPmovidatapaga.Visible = true;
                    }
                    else
                    {
                        DPmovidatapaga.Visible = false;
                    }

                    TXmoviimpo.ForeColor = Color.Black;

                    TXmoviimpo.Text = Tx_formatt_leave((Convert.ToDecimal(drd["moviimpo"].ToString().Trim()) * coefnega).ToString());
                    CBrisorsa.SelectedValue = Convert.ToInt32("0" + drd["idrisorsa"].ToString().Trim()).ToString();
                    TXmovidescri.Text = drd["movidescri"].ToString().Trim();
                    TXmovirifpaga.Text = drd["movirifpaga"].ToString().Trim();
                    TXmoviriffatt.Text = drd["moviriffatt"].ToString().Trim();
                    TXmoviprotocol.Text = drd["moviprotocol"].ToString().Trim();


                }
                conn.Close();
                string xxCBsoggetto = "";
                cmd = new SqlCommand("SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "unitarel.idunita FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "relmovi.idsoggetti = cnd" + SkinTB + "unitarel.idsoggetto WHERE (cnd" + SkinTB + "relmovi.idmovimenti = " + idmovimenti + ")", conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    CBidunita.SelectedValue = Convert.ToInt32("0" + drd["idunita"].ToString().Trim()).ToString();
                    xxCBsoggetto = Convert.ToInt32("0" + drd["idsoggetti"].ToString().Trim()).ToString();
                }
                conn.Close();
                CBsoggetto_bind();
                CBsoggetto.SelectedValue = xxCBsoggetto;


            }
        }


    }
    protected void Btsalva_Click(object sender, EventArgs e)
    {
        int coefnega = 1;
        string queryString = "";
        int vmoviorder = 0;
        bool xxxpass = true;
        if (CBrisorsa.SelectedValue == "0") { xxxpass = false; LBcbrisorsa.Visible = false; LBcbrisorsa2.Visible = true; }

        if (xxxpass)
        {
            if (idmovimenti == 0)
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
                queryString = "INSERT INTO cnd" + SkinTB + "movimenti ( idunita, idforni, moviorder, movidatacompe, movidatapaga, movipagasi, movidatafatt, movifattsi, movidatascad, moviimpo, movidescri, movirifpaga, moviriffatt, moviprotocol, idrisorsa, moviriparti, idcondominio, movigruppo, idattivita, movirelmovi) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8, @Mypara9, @Mypara10, @Mypara11, @Mypara12, @Mypara13, @Mypara14, @Mypara15, @Mypara16, @Mypara17, @Mypara18, @Mypara19, @Mypara20)";
            }
            else
            {
                vmoviorder = idmovimenti;
                queryString = "UPDATE cnd" + SkinTB + "movimenti SET idunita = @Mypara1, idforni = @Mypara2, moviorder = @Mypara3, movidatacompe = @Mypara4, movidatapaga = @Mypara5, movipagasi = @Mypara6, movidatafatt = @Mypara7, movifattsi = @Mypara8, movidatascad = @Mypara9, moviimpo = @Mypara10, movidescri = @Mypara11, movirifpaga = @Mypara12, moviriffatt = @Mypara13, moviprotocol = @Mypara14, idrisorsa = @Mypara15, moviriparti = @Mypara16, idcondominio = @Mypara17, movigruppo = @Mypara18, idattivita = @Mypara19, movirelmovi = @Mypara20 WHERE (idmovimenti = " + idmovimenti + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", 0);
            comandoSQL.Parameters.AddWithValue("@Mypara2", 0);
            comandoSQL.Parameters.AddWithValue("@Mypara3", moviorder_formatta(vmoviorder.ToString().Trim()));
            comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToDateTime(DPmovidatacompe.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToDateTime(DPmovidatapaga.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara6", Convert.ToBoolean(CHmovipagasi.Checked));
            comandoSQL.Parameters.AddWithValue("@Mypara7", Convert.ToDateTime("01/01/1900"));
            comandoSQL.Parameters.AddWithValue("@Mypara8", Convert.ToBoolean(false));
            comandoSQL.Parameters.AddWithValue("@Mypara9", Convert.ToDateTime("01/01/1900"));
            if (Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) < 0) { coefnega = -1; } else { coefnega = 1; };
            comandoSQL.Parameters.AddWithValue("@Mypara10", System.Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) * coefnega);
            comandoSQL.Parameters.AddWithValue("@Mypara11", TXmovidescri.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara12", TXmovirifpaga.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara13", TXmoviriffatt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara14", TXmoviprotocol.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara15", Convert.ToInt32(CBrisorsa.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara16", 0);
            comandoSQL.Parameters.AddWithValue("@Mypara17", idcondominio);
            comandoSQL.Parameters.AddWithValue("@Mypara18", movigruppo);
            comandoSQL.Parameters.AddWithValue("@Mypara19", 92);

            comandoSQL.Parameters.AddWithValue("@Mypara20", 7);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();

            if (idmovimenti == 0)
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
                relmovi_save(mmax, 5);
            }
            else
            {
                //relmovi_save(idmovimenti, 5);
            }

            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
        }

    }
    private void relmovi_save(int idmovi, int relmovi)
    {
        int vmoviriparti = 0;
        int vidunita = 0;
        int vidsoggetto = 0;
        string vunitareltipo = "";
        SqlCommand cmd = new SqlCommand("SELECT moviriparti FROM cnd" + SkinTB + "relmovi WHERE (idmovimenti = " + idmovi + ")", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            vmoviriparti = Convert.ToInt32(drd["moviriparti"].ToString().Trim());
        }
        conn.Close();
        cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "relmovi WHERE  (idmovimenti = " + idmovi + ")", conn);
        conn.Open();
        cmd.ExecuteNonQuery();
        conn.Close();

        //vidsoggetto = Convert.ToInt32(CBsoggetto.SelectedValue);
        vidsoggetto = Convert.ToInt32(CBsoggetto.SelectedValue.Substring(0, 6));
        vidunita = Convert.ToInt32(CBidunita.SelectedValue);
        //vidunita = Convert.ToInt32(CBidunita.SelectedValue.Substring(6, 6));
        relmovi_sub(idmovi, vidsoggetto, relmovi, 0, 0, 0, vidunita);



    }
    private void relmovi_sub(int vidmovimenti, int vidsoggetto, int vmoviriparti, decimal vrelmovih2o, int vrelmoviriscalda, int vrelmoviriscamc, int vidunita)
    {
        SqlCommand comandoSQL = new SqlCommand("INSERT INTO cnd" + SkinTB + "relmovi ( idmovimenti, idsoggetti, moviriparti, relmovih2o, relmoviriscalda, relmoviriscamc, idunita) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7)", conn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", vidmovimenti);
        comandoSQL.Parameters.AddWithValue("@Mypara2", vidsoggetto);
        comandoSQL.Parameters.AddWithValue("@Mypara3", vmoviriparti);
        comandoSQL.Parameters.AddWithValue("@Mypara4", vrelmovih2o);
        comandoSQL.Parameters.AddWithValue("@Mypara5", vrelmoviriscalda);
        comandoSQL.Parameters.AddWithValue("@Mypara6", vrelmoviriscamc);
        comandoSQL.Parameters.AddWithValue("@Mypara7", vidunita);
        conn.Open();
        comandoSQL.ExecuteNonQuery();
        conn.Close();

    }
    private string moviorder_formatta(string idd)
    {
        string aa = ("000000000" + idd.Trim()).Substring(("000000000" + idd.Trim()).Length - 9);
        return ("000000000" + idd.Trim()).Substring(("000000000" + idd.Trim()).Length - 9);

    }
    private void CBrisorsa_bind()
    {
        CBrisorsa.DataSource = null;
        int vidrisorsa = 0;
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
        CBrisorsa.DataSource = CBcondotipoxx;
        CBrisorsa.DataBind();
    }
    private void CBidunita_bind()
    {
        CBidunita.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT cnd" + SkinTB + "unita.idunita, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idunita"].ToString().Trim(), drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim()));
        }
        conn.Close();
        CBidunita.DataSource = CBcondotipoxx;
        CBidunita.DataBind();
    }
    private void CBsoggetto_bind()
    {
        CBsoggetto.DataSource = null;
        int vcbidunita = Convert.ToInt32(CBidunita.SelectedValue);
        string querystring = "";
        if (vcbidunita == 0)
        {
            querystring = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unitarel.idunita FROM cnd" + SkinTB + "soggetti INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "soggetti.idsoggetti = cnd" + SkinTB + "unitarel.idsoggetto INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "unitarel.idunita = cnd" + SkinTB + "unita.idunita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura ORDER BY cnd" + SkinTB + "soggetti.soggettidenome";
        }
        else
        {
            //querystring = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "soggetti.soggettidenome FROM cnd" + SkinTB + "soggetti INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "soggetti.idsoggetti = cnd" + SkinTB + "unitarel.idsoggetto WHERE (cnd" + SkinTB + "unitarel.idunita = " + vcbidunita + ")";
            querystring = "SELECT cnd" + SkinTB + "soggetti.idsoggetti, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unitarel.idunita FROM cnd" + SkinTB + "soggetti INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "soggetti.idsoggetti = cnd" + SkinTB + "unitarel.idsoggetto INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "unitarel.idunita = cnd" + SkinTB + "unita.idunita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura WHERE (cnd" + SkinTB + "unitarel.idunita = " + vcbidunita + ") ORDER BY cnd" + SkinTB + "soggetti.soggettidenome";
        }

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand(querystring, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        string idxx = "";
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            idxx = ("000000" + drd["idsoggetti"].ToString().Trim()).Substring(("000000" + drd["idsoggetti"].ToString().Trim()).Length - 6) + ("000000" + drd["idunita"].ToString().Trim()).Substring(("000000" + drd["idunita"].ToString().Trim()).Length - 6);
            CBcondotipoxx.Add(new IDlistbox(idxx, drd["soggettidenome"].ToString().Trim() + " -(" + drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim() + ")"));
        }
        conn.Close();
        CBsoggetto.DataSource = CBcondotipoxx;
        CBsoggetto.DataBind();
    }
    protected void CBidunita_SelectedIndexChanged(object sender, EventArgs e)
    {
        CBsoggetto_bind();
    }
    protected void CBsoggetto_SelectedIndexChanged(object sender, EventArgs e)
    {
        CBidunita.SelectedValue = Convert.ToInt32(CBsoggetto.SelectedValue.Substring(6, 6)).ToString();
    }
    protected void CHmovipagasi_CheckedChanged(object sender, EventArgs e)
    {
        if (!CHmovipagasi.Checked)
        {
            DPmovidatapaga.Visible = false;
        }
        else
        {
            DPmovidatapaga.Text = DateTime.Now.ToShortDateString();
            DPmovidatapaga.Visible = true;
        }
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