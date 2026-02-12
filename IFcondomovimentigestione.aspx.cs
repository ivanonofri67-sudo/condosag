using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;



public partial class IFcondomovimentigestione : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idmovimenti;
    public string condominio;
    public string movigruppo;

    public bool ritesi = false;
    public int idmovimaster;
    public int idmovirite;
    public bool confpass;

    public ArrayList col1Items = new ArrayList();
    public ArrayList col2Items = new ArrayList();
    public ArrayList col3Items = new ArrayList();
    public ArrayList col4Items = new ArrayList();
    public ArrayList col5Items = new ArrayList();
    public ArrayList col6Items = new ArrayList();
    public string divwin;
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
        HIidmovimenti.Value = Request.QueryString["idmovimenti"];
        string queryString = "";

        if (IsPostBack)
        {
            idmovimaster = Convert.ToInt32(HIidmovimaster.Value);
            idmovirite = Convert.ToInt32(HIidmovirite.Value);
            if(Convert.ToInt32("0" + HIreturnCB.Value)>0)
            {
                CBidforni_bind();
                CBidforni.SelectedValue = HIreturnCB.Value.Trim();
                HIreturnCB.Value = "";
            }
            else
            {

                //string xCBidattivita = CBidattivita.SelectedValue;
                CBidattivita_bind(CBidattivita.SelectedValue);
                //CBidattivita.SelectedValue = xCBidattivita;
            }
            
        }
        else
        {

            CBidforni_bind();
            CBrisorsa_bind();
            CBrisorsarite_bind();
            CBrelmovi_bind();
            CBsogattribuzione_bind();
            CBidunita_bind();
  
            DGrelmovispeciali_bind();

            if (movigruppo == "P")
            {
                CBrelmovi.SelectedValue = "5";
                CBrelmovi.Enabled = false;
                CBidattivita.Visible = false;
                LBattivitapersonale.Visible = true;
                //BTaddforni.Visible = false;
                //BTeditforni.Visible = false;
            }
            else
            {
                LBattivitapersonale.Visible = false;
                //CBidattivita_bind("0");

            }
            //TXmovidescri_bind();
            LBnomecondo.InnerHtml = condominio;
            
            TCritacc.Visible = false;
            CBsogattribuzione.SelectedValue = "99";
            if (idmovimenti == 0)
            {

                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Inserimento nuovo movimento di gestione:";
                DPmovidatacompe.Text = DateTime.Now.ToShortDateString();
                DPmovidatapaga.Text = DateTime.Now.ToShortDateString();
                DPmovidatafatt.Text = DateTime.Now.ToShortDateString();
                DPmovidatascad.Text = DateTime.Now.ToShortDateString();
                RBimpotipo1.Checked = true;
                CHmovipagasi.Checked = false;
                DPmovidatapaga.Visible = false;
                CHmovifattsi.Checked = false;
                DPmovidatafatt.Visible = false;
                DPmovidatascad.Visible = true;
                CBidforni.SelectedValue = "0";
                TXmoviimpo.Text = "0.00";
                TXmoviimpo.Style.Add("color", "#ff0000");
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

                DPmovidatapagarite.Text = DateTime.Now.ToShortDateString();
                CHmovipagasirite.Checked = false;
                DPmovidatapagarite.Visible = false;
                TXmoviimporite.Text = "0.00";
                TXmoviritaccinteressi.Text = "0.00";
                TXmoviritaccdiffe.Text = "0.00";
                TXmoviritaccversa.Text = "0.00";
                TXmoviprotocolrite.Text = "";
                CBrisorsarite.SelectedValue = "0";
                if (movigruppo != "P") { CBidattivita.SelectedValue = "0"; }
                TXmovirifpagarite.Text = "";
                TXmovi770lordo.Text = "0.00";
                TXmovi770nosogge.Text = "0.00";
                TXmovi770nosogge2.Text = "0.00";
                TXmovi770imponibile.Text = "0.00";
                TXmovi770ritsospe.Text = "0.00";

                HIidmovimaster.Value = idmovimaster.ToString();
                HIidmovirite.Value = idmovirite.ToString();
                CBidattivita_bind("0");
                CBsoggetto_bind();
            }
            else
            {

                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica movimento di gestione:";
                string vmoviorder = "";
                idmovimaster = 0;
                idmovirite = 0;


                SqlCommand cmd = new SqlCommand("SELECT moviorder FROM cnd" + SkinTB + "movimenti WHERE (idmovimenti = " + idmovimenti + ")", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    vmoviorder = drd["moviorder"].ToString().Trim();
                }
                conn.Close();
                if (vmoviorder.Substring(vmoviorder.Length - 1) == "R")
                {
                    idmovimaster = Convert.ToInt32(vmoviorder.Substring(0, 9));
                    idmovirite = idmovimenti;
                }
                else
                {
                    cmd = new SqlCommand("SELECT idmovimenti FROM cnd" + SkinTB + "movimenti WHERE (moviorder = '" + vmoviorder.Substring(0, 9) + "R" + "')", conn);
                    conn.Open();
                    idmovirite = 0;
                    drd = cmd.ExecuteReader();
                    while (drd.Read())
                    {
                        idmovirite = Convert.ToInt32(drd["idmovimenti"].ToString().Trim());
                    }
                    conn.Close();

                    idmovimaster = idmovimenti;
                }
                HIidmovimaster.Value = idmovimaster.ToString();
                HIidmovirite.Value = idmovirite.ToString();

                string vCBidattivita = "0";
                int coefnega = 1;
                queryString = "SELECT idunita, idforni, moviorder, idattivita, movidatacompe, movidatapaga, movipagasi, movidatafatt, movifattsi, movidatascad, moviimpo, movidescri, movirifpaga, moviriffatt, moviprotocol, idrisorsa, moviriparti, moviritaccimpo, moviritaccinteressi, moviritaccdiffe, movi770lordo, movi770nosogge, movi770nosogge2, movi770imponibile, movi770ritsospe, idmovimenti, movirelmovi FROM cnd" + SkinTB + "movimenti WHERE (idmovimenti = " + idmovimaster + ")";
                cmd = new SqlCommand(queryString, conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    DPmovidatacompe.Text = Convert.ToDateTime(drd["movidatacompe"]).ToShortDateString();
                    DPmovidatapaga.Text = Convert.ToDateTime(drd["movidatapaga"]).ToShortDateString();
                    DPmovidatafatt.Text = Convert.ToDateTime(drd["movidatafatt"]).ToShortDateString();
                    DPmovidatascad.Text = Convert.ToDateTime(drd["movidatascad"]).ToShortDateString();
                    CHmovipagasi.Checked = Convert.ToBoolean(drd["movipagasi"]);
                    CHmovifattsi.Checked = Convert.ToBoolean(drd["movifattsi"]);
                    if (CHmovipagasi.Checked)
                    {
                        DPmovidatapaga.Visible = true;
                        DPmovidatascad.Visible = false;
                    }
                    else
                    {
                        DPmovidatapaga.Visible = false;
                        DPmovidatascad.Visible = true;
                    }
                    if (CHmovifattsi.Checked)
                    {
                        DPmovidatafatt.Visible = true;
                    }
                    else
                    {
                        DPmovidatafatt.Visible = false;
                    }

                    CBidforni.SelectedValue = Convert.ToInt32("0" + drd["idforni"].ToString().Trim()).ToString();
                    CBrelmovi.SelectedValue = Convert.ToInt32("0" + drd["movirelmovi"].ToString().Trim()).ToString();
                    if (movigruppo != "P")
                    {
                        vCBidattivita = Convert.ToInt32("0" + drd["idattivita"].ToString().Trim()).ToString();
                        //CBidattivita.SelectedValue = Convert.ToInt32("0" + drd["idattivita"].ToString().Trim()).ToString();
                    }
                    
                    if (Convert.ToDecimal(drd["moviimpo"].ToString().Trim()) < 0)
                    {
                        RBimpotipo1.Checked = true;
                        RBimpotipo2.Checked = false;
                        //TXmoviimpo.ForeColor = Color.Red;
                        TXmoviimpo.Style.Add("color", "#ff0000");
                        coefnega = -1;
                    }
                    else
                    {
                        RBimpotipo1.Checked = false;
                        RBimpotipo2.Checked = true;
                        //TXmoviimpo.ForeColor = Color.Black;
                        TXmoviimpo.Style.Add("color", "#000000");
                        coefnega = 1;
                    };
                    TXmoviimpo.Text = Tx_formatt_leave((Convert.ToDecimal(drd["moviimpo"].ToString().Trim()) * coefnega).ToString());
                    CBrisorsa.SelectedValue = Convert.ToInt32("0" + drd["idrisorsa"].ToString().Trim()).ToString();
                    TXmovidescri.Text = drd["movidescri"].ToString().Trim();
                    TXmovirifpaga.Text = drd["movirifpaga"].ToString().Trim();
                    TXmoviriffatt.Text = drd["moviriffatt"].ToString().Trim();
                    TXmoviprotocol.Text = drd["moviprotocol"].ToString().Trim();


                }
                conn.Close();
                CBidattivita_bind(vCBidattivita);
                Array_carica(CBrelmovi.SelectedValue);
                if (idmovirite > 0)
                {
                    queryString = "SELECT idunita, idforni, moviorder, movidatacompe, movidatapaga, movipagasi, movidatafatt, movifattsi, movidatascad, moviimpo, movidescri, movirifpaga, moviriffatt, moviprotocol, idrisorsa, moviriparti, moviritaccimpo, moviritaccinteressi, moviritaccdiffe, movi770lordo, movi770nosogge, movi770nosogge2, movi770imponibile, movi770ritsospe, idmovimenti FROM cnd" + SkinTB + "movimenti WHERE (idmovimenti = " + idmovirite + ")";
                    cmd = new SqlCommand(queryString, conn);
                    conn.Open();
                    drd = cmd.ExecuteReader();
                    while (drd.Read())
                    {
                        DPmovidatapagarite.Text = Convert.ToDateTime(drd["movidatapaga"]).ToShortDateString();
                        CHmovipagasirite.Checked = Convert.ToBoolean(drd["movipagasi"]);

                        TXmoviimporite.Text = Tx_formatt_leave((Convert.ToDecimal(drd["moviritaccimpo"].ToString().Trim()) * -1).ToString());
                        TXmoviritaccinteressi.Text = Tx_formatt_leave((Convert.ToDecimal(drd["moviritaccinteressi"].ToString().Trim()) * -1).ToString());
                        TXmoviritaccdiffe.Text = Tx_formatt_leave((Convert.ToDecimal(drd["moviritaccdiffe"].ToString().Trim()) * -1).ToString());
                        TXmoviritaccversa.Text = Tx_formatt_leave((Convert.ToDecimal(drd["moviimpo"].ToString().Trim()) * -1).ToString());
                        TXmoviprotocolrite.Text = drd["moviprotocol"].ToString().Trim();
                        CBrisorsarite.SelectedValue = Convert.ToInt32("0" + drd["idrisorsa"].ToString().Trim()).ToString();
                        TXmovirifpagarite.Text = drd["movirifpaga"].ToString().Trim();
                        TXmovi770lordo.Text = Tx_formatt_leave(drd["movi770lordo"].ToString().Trim());
                        TXmovi770nosogge.Text = Tx_formatt_leave(drd["movi770nosogge"].ToString().Trim());
                        TXmovi770nosogge2.Text = Tx_formatt_leave(drd["movi770nosogge2"].ToString().Trim());
                        TXmovi770imponibile.Text = Tx_formatt_leave(drd["movi770imponibile"].ToString().Trim());
                        TXmovi770ritsospe.Text = Tx_formatt_leave(drd["movi770ritsospe"].ToString().Trim());
                    }
                    conn.Close();
                    BTritacc.Visible = false;
                    TCritacc.Visible = true;
                    ritesi = true;
                    HIritesi.Value = "1";
                }
                if (CBrelmovi.SelectedValue.ToString() == "5")
                {
                    string xxCBsoggetto = "";
                    cmd = new SqlCommand("SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "unitarel.idunita FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "relmovi.idsoggetti = cnd" + SkinTB + "unitarel.idsoggetto WHERE (cnd" + SkinTB + "relmovi.idmovimenti = " + idmovimaster + ")", conn);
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

        CBrelmovi_SelectedIndexChanged_sub();
        if (Convert.ToInt32(CBrelmovi.SelectedValue) == 3) { divwin = "display:none;"; } else { divwin = "display:block;"; };

    }
    protected void Btsalva_Click(object sender, EventArgs e)
    {
        if (HIcol1Items.Value.Trim() != "")
        {
            string[] vcol1Items = HIcol1Items.Value.Split(',');
            string[] vcol2Items = HIcol2Items.Value.Split(',');
            string[] vcol3Items = HIcol3Items.Value.Split(',');
            string[] vcol4Items = HIcol4Items.Value.Split(',');
            string[] vcol5Items = HIcol5Items.Value.Split(',');
            string[] vcol6Items = HIcol6Items.Value.Split(',');
            //int vtotrighe = Convert.ToInt32(Hitotrighe.Value);
            int vtotrighe = vcol1Items.Length;
            for (int i = 0; i < vtotrighe; i++)
            {
                col1Items.Add(vcol1Items[i].ToString().Replace(".", ","));
                col2Items.Add(vcol2Items[i].ToString().Replace(".", ","));
                col3Items.Add(vcol3Items[i].ToString().Replace(".", ","));
                col4Items.Add(vcol4Items[i].ToString().Replace(".", ","));
                col5Items.Add(vcol5Items[i].ToString().Replace(".", ","));
                col6Items.Add(vcol6Items[i].ToString().Replace(".", ","));
            }
            //ClientScript.RegisterStartupScript(this.GetType(), "xxx", "alert('->" + col4Items[0] + "-" + HIcol4Items.Value + "');", true);
        }


        idmovimaster = Convert.ToInt32(HIidmovimaster.Value);
        idmovirite = Convert.ToInt32(HIidmovirite.Value);
        if (HIritesi.Value == "0") { ritesi = false; } else { ritesi = true; }

        int coefnega = 1;
        string queryString = "";
        int vmoviorder = 0;
        bool xxxpass = true;
        if (CBrisorsa.SelectedValue == "0") { xxxpass = false; LBcbrisorsa.Style.Add("display", "none"); LBcbrisorsa2.Style.Add("display", "block"); }
        if (CBrisorsarite.SelectedValue == "0" && ritesi) { xxxpass = false; LBcbrisorsarite.Style.Add("display", "none"); LBcbrisorsarite2.Style.Add("display", "block"); }
        if (CBidforni.SelectedValue == "0") { xxxpass = false; LBidforni.Style.Add("display", "none"); ; LBidforni2.Style.Add("display", "block"); }
        if (movigruppo != "P")
        {
            if (CBidattivita.SelectedValue == "0") { xxxpass = false; LBidattivita.Style.Add("display", "none"); ; LBidattivita2.Style.Add("display", "block"); }
        }
        int vCBrelmovi = Convert.ToInt32("0" + CBrelmovi.SelectedValue.ToString());

        if ((vCBrelmovi == 3 || vCBrelmovi == 4) && (col1Items[0] == "")) { xxxpass = false; BTrelmovispeciali.Style.Add("border", "1px solid #FF0000"); LBBTrelmovispeciali.Style.Add("display", "block"); }
        if ((vCBrelmovi == 5) && (CBsoggetto.SelectedValue == "0" || CBsoggetto.SelectedValue == "")) { xxxpass = false; LBsoggetto.Style.Add("display", "none"); ; LBsoggetto2.Style.Add("display", "block"); }

        if (xxxpass)
        {

            if (idmovimaster == 0)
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
                vmoviorder = idmovimaster;
                queryString = "UPDATE cnd" + SkinTB + "movimenti SET idunita = @Mypara1, idforni = @Mypara2, moviorder = @Mypara3, movidatacompe = @Mypara4, movidatapaga = @Mypara5, movipagasi = @Mypara6, movidatafatt = @Mypara7, movifattsi = @Mypara8, movidatascad = @Mypara9, moviimpo = @Mypara10, movidescri = @Mypara11, movirifpaga = @Mypara12, moviriffatt = @Mypara13, moviprotocol = @Mypara14, idrisorsa = @Mypara15, moviriparti = @Mypara16, idcondominio = @Mypara17, movigruppo = @Mypara18, idattivita = @Mypara19, movirelmovi = @Mypara20 WHERE (idmovimenti = " + idmovimaster + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", 0);
            comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToInt32(CBidforni.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara3", moviorder_formatta(vmoviorder.ToString().Trim()));
            comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToDateTime(DPmovidatacompe.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToDateTime(DPmovidatapaga.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara6", Convert.ToBoolean(CHmovipagasi.Checked));
            comandoSQL.Parameters.AddWithValue("@Mypara7", Convert.ToDateTime(DPmovidatafatt.Text));
            comandoSQL.Parameters.AddWithValue("@Mypara8", Convert.ToBoolean(CHmovifattsi.Checked));
            comandoSQL.Parameters.AddWithValue("@Mypara9", Convert.ToDateTime(DPmovidatascad.Text));
            if (RBimpotipo1.Checked) { coefnega = -1; } else { coefnega = 1; };
            comandoSQL.Parameters.AddWithValue("@Mypara10", System.Convert.ToDecimal(TXmoviimpo.Text.Replace(",", "").Replace(".", ",")) * coefnega);
            comandoSQL.Parameters.AddWithValue("@Mypara11", TXmovidescri.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara12", TXmovirifpaga.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara13", TXmoviriffatt.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara14", TXmoviprotocol.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara15", Convert.ToInt32(CBrisorsa.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara16", Convert.ToInt32(CBrelmovi.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara17", idcondominio);
            comandoSQL.Parameters.AddWithValue("@Mypara18", movigruppo);
            if (movigruppo != "P")
            {
                comandoSQL.Parameters.AddWithValue("@Mypara19", Convert.ToInt32(CBidattivita.SelectedValue));
            }
            else
            {
                comandoSQL.Parameters.AddWithValue("@Mypara19", 91);
            }

            comandoSQL.Parameters.AddWithValue("@Mypara20", vCBrelmovi);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();

            if (idmovimaster == 0)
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
                relmovi_save(mmax, vCBrelmovi);
            }
            else
            {
                if (vCBrelmovi==3 || vCBrelmovi == 4)
                {
                    queryString = "UPDATE cnd" + SkinTB + "movimenti SET idunita = @Mypara1, idforni = @Mypara2, moviorder = @Mypara3, movidatacompe = @Mypara4, movidatapaga = @Mypara5, movipagasi = @Mypara6, movidatafatt = @Mypara7, movifattsi = @Mypara8, movidatascad = @Mypara9, moviimpo = @Mypara10, movidescri = @Mypara11, movirifpaga = @Mypara12, moviriffatt = @Mypara13, moviprotocol = @Mypara14, idrisorsa = @Mypara15, moviriparti = @Mypara16, idcondominio = @Mypara17, movigruppo = @Mypara18, idattivita = @Mypara19, movirelmovi = @Mypara20 WHERE (idmovimenti = " + idmovimaster + ")";
                }
                //relmovi_save(idmovimaster, vCBrelmovi);
            }




            if (ritesi)
            {
                if (idmovirite == 0)
                {
                    queryString = "INSERT INTO cnd" + SkinTB + "movimenti ( idunita, idforni, moviorder, movidatacompe, movidatapaga, movipagasi, moviimpo, movirifpaga, moviprotocol, idrisorsa, moviriparti, idcondominio, movigruppo, moviritaccimpo, moviritaccinteressi, moviritaccdiffe, movi770lordo, movi770nosogge, movi770nosogge2, movi770imponibile, movi770ritsospe, movidescri, idattivita, movirelmovi) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8, @Mypara9, @Mypara10, @Mypara11, @Mypara12, @Mypara13, @Mypara14, @Mypara15, @Mypara16, @Mypara17, @Mypara18, @Mypara19, @Mypara20, @Mypara21, @Mypara22, @Mypara23, @Mypara24)";
                }
                else
                {
                    queryString = "UPDATE cnd" + SkinTB + "movimenti SET idunita = @Mypara1, idforni = @Mypara2, moviorder = @Mypara3, movidatacompe = @Mypara4, movidatapaga = @Mypara5, movipagasi = @Mypara6, moviimpo = @Mypara7, movirifpaga = @Mypara8,  moviprotocol = @Mypara9, idrisorsa = @Mypara10, moviriparti = @Mypara11, idcondominio = @Mypara12, movigruppo = @Mypara13, moviritaccimpo = @Mypara14, moviritaccinteressi = @Mypara15, moviritaccdiffe = @Mypara16, movi770lordo = @Mypara17, movi770nosogge = @Mypara18, movi770nosogge2 = @Mypara19, movi770imponibile = @Mypara20, movi770ritsospe = @Mypara21, movidescri = @Mypara22, idattivita = @Mypara23, movirelmovi = @Mypara24 WHERE (idmovimenti = " + idmovirite + ")";
                }
                comandoSQL = new SqlCommand(queryString, conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", 0);
                comandoSQL.Parameters.AddWithValue("@Mypara2", 99991);
                comandoSQL.Parameters.AddWithValue("@Mypara3", moviorder_formatta(vmoviorder.ToString().Trim()) + "R");
                comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToDateTime(DPmovidatacompe.Text));
                comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToDateTime(DPmovidatapagarite.Text));
                comandoSQL.Parameters.AddWithValue("@Mypara6", Convert.ToBoolean(CHmovipagasirite.Checked));
                comandoSQL.Parameters.AddWithValue("@Mypara7", Convert.ToDecimal(TXmoviritaccversa.Text.Replace(",", "").Replace(".", ",")) * -1);
                comandoSQL.Parameters.AddWithValue("@Mypara8", TXmovirifpagarite.Text.Replace("'", "''"));
                comandoSQL.Parameters.AddWithValue("@Mypara9", TXmoviprotocolrite.Text.Replace("'", "''"));
                comandoSQL.Parameters.AddWithValue("@Mypara10", Convert.ToInt32(CBrisorsa.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@Mypara11", Convert.ToInt32(CBrelmovi.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@Mypara12", idcondominio);
                comandoSQL.Parameters.AddWithValue("@Mypara13", movigruppo);
                comandoSQL.Parameters.AddWithValue("@Mypara14", Convert.ToDecimal(TXmoviimporite.Text.Replace(",", "").Replace(".", ",")) * -1);
                comandoSQL.Parameters.AddWithValue("@Mypara15", Convert.ToDecimal(TXmoviritaccinteressi.Text.Replace(",", "").Replace(".", ",")) * -1);
                comandoSQL.Parameters.AddWithValue("@Mypara16", Convert.ToDecimal(TXmoviritaccdiffe.Text.Replace(",", "").Replace(".", ",")) * -1);
                comandoSQL.Parameters.AddWithValue("@Mypara17", Convert.ToDecimal(TXmovi770lordo.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@Mypara18", Convert.ToDecimal(TXmovi770nosogge.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@Mypara19", Convert.ToDecimal(TXmovi770nosogge2.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@Mypara20", Convert.ToDecimal(TXmovi770imponibile.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@Mypara21", Convert.ToDecimal(TXmovi770ritsospe.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@Mypara22", "Ritenita Acconto");
                if (movigruppo != "P")
                {
                    comandoSQL.Parameters.AddWithValue("@Mypara23", Convert.ToInt32(CBidattivita.SelectedValue));
                }
                else
                {
                    comandoSQL.Parameters.AddWithValue("@Mypara23", 91);
                }
                comandoSQL.Parameters.AddWithValue("@Mypara24", vCBrelmovi);
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                if (idmovirite == 0)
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
                    if (idmovimaster==0)
                    {
                        if (vCBrelmovi==3 || vCBrelmovi == 4)
                        {
                            relmovi_save_ritesi(mmax, vCBrelmovi);
                        }
                        else
                        {
                            relmovi_save(mmax, vCBrelmovi);
                        }
                        
                    }
                    else
                    {
                        if (vCBrelmovi == 3 || vCBrelmovi == 4)
                        {
                            relmovi_save_cp(idmovimaster, mmax, true);
                        }
                        else
                        {
                            relmovi_save_cp(idmovimaster, mmax, false);
                        }
                        
                    }
                    
                    
                }
                else
                {
                    //relmovi_save(idmovimaster, vCBrelmovi);
                }


            }
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
        }
    }
    private string moviorder_formatta(string idd)
    {
        string aa = ("000000000" + idd.Trim()).Substring(("000000000" + idd.Trim()).Length - 9);
        return ("000000000" + idd.Trim()).Substring(("000000000" + idd.Trim()).Length - 9);

    }
    private void relmovi_save_cp(int idmoviori, int idmovides, bool ritesi)
    {
        string querystring = "SELECT idsoggetti, moviriparti, relmovih2o, relmoviriscalda, relmoviriscamc, idunita FROM cnd" + SkinTB + "relmovi WHERE(idmovimenti = +" + idmoviori + ")";
        SqlCommand cmd = new SqlCommand(querystring, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            col1Items.Add(Convert.ToInt32(drd["idsoggetti"].ToString().Trim()));
            col2Items.Add(Convert.ToInt32(drd["moviriparti"].ToString().Trim()));
            col3Items.Add(Convert.ToInt32(drd["relmovih2o"].ToString().Trim()));
            col4Items.Add(Convert.ToDecimal(drd["relmoviriscalda"].ToString().Trim().Replace(",", "").Replace(".", ",")));
            col5Items.Add(Convert.ToInt32(drd["relmoviriscamc"].ToString().Trim()));
            col6Items.Add(Convert.ToInt32(drd["idunita"].ToString().Trim()));
        }
        conn.Close();
        for (int i = 1; i <= col1Items.Count; i++)
        {
            if (ritesi)
            {
                relmovi_sub(idmovides, Convert.ToInt32(col1Items[i - 1].ToString()), Convert.ToInt32(col2Items[i - 1].ToString()), 0, 0, 0, Convert.ToInt32(col6Items[i - 1].ToString()));
            }
            else
            {
                relmovi_sub(idmovides, Convert.ToInt32(col1Items[i - 1].ToString()), Convert.ToInt32(col2Items[i - 1].ToString()), Convert.ToInt32(col4Items[i - 1].ToString()), Convert.ToInt32(col3Items[i - 1].ToString()), Convert.ToInt32(col5Items[i - 1].ToString()), Convert.ToInt32(col6Items[i - 1].ToString()));
            }
        }
    }

    private void relmovi_save_ritesi(int idmovi, int relmovi)
    {
        int vidsoggetto = 0;
        for (int i = 1; i <= col1Items.Count; i++)
        {
            vidsoggetto = Convert.ToInt32("0" + col1Items[i - 1].ToString());
            relmovi_sub(idmovi, vidsoggetto, relmovi, 0, 0, 0, Convert.ToInt32(col6Items[i - 1].ToString()));
        }
    }
    private void relmovi_save(int idmovi, int relmovi)
    {
    
        //int vmoviriparti = 0;
        int vunitaattmovi = 0;
        int vidsoggetto = 0;
        int vidunita = 0;
        int vunitareltipo = 0;
        int vCBsogatt = 0;
        int negasegno = 0;
        //SqlCommand cmd = new SqlCommand("SELECT moviriparti FROM relmovi WHERE (idmovimenti = " + idmovi +")", conn);
        //conn.Open();
        //SqlDataReader drd = cmd.ExecuteReader();
        //while (drd.Read())
        //{
        //vmoviriparti = Convert.ToInt32(drd["moviriparti"].ToString().Trim());
        //}
        //conn.Close();

        SqlCommand cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "relmovi WHERE  (idmovimenti = " + idmovi + ")", conn);
        conn.Open();
        cmd.ExecuteNonQuery();
        conn.Close();


        if (relmovi == 1 || relmovi == 2)
        {
            string querystring;
            int vsogattribuito = Convert.ToInt32(CBsogattribuzione.SelectedValue);
            if (vsogattribuito==99)
            {
                querystring = "SELECT cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unita.unitaattmovi, cnd" + SkinTB + "unitarel.unitareltipo, ISNULL(derivedtbl_1.unitareltipo, 0) AS CBsogatt FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura LEFT OUTER JOIN (SELECT idunita, unitareltipo FROM cnd" + SkinTB + "unitarel AS unitarel_1 WHERE(unitarelal = '01/01/1900') GROUP BY idunita, unitareltipo) AS derivedtbl_1 ON cnd" + SkinTB + "unita.unitaattmovi = derivedtbl_1.unitareltipo AND cnd" + SkinTB + "unitarel.idunita = derivedtbl_1.idunita WHERE(cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ") AND(cnd" + SkinTB + "unitarel.unitarelal = '01/01/1900')";
            }
            else
            {
                querystring = "SELECT cnd" + SkinTB + "unitarel.idsoggetto,cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unita.unitaattmovi, cnd" + SkinTB + "unitarel.unitareltipo, ISNULL(derivedtbl_1.unitareltipo, 0) AS CBsogatt FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura LEFT OUTER JOIN (SELECT idunita, unitareltipo FROM cnd" + SkinTB + "unitarel AS unitarel_1 WHERE (unitareltipo = " + vsogattribuito + ") AND (unitarelal = '01/01/1900') GROUP BY idunita, unitareltipo) AS derivedtbl_1 ON cnd" + SkinTB + "unitarel.idunita = derivedtbl_1.idunita WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ") AND (cnd" + SkinTB + "unitarel.unitarelal = '01/01/1900')";
            }
            //cmd = new SqlCommand("SELECT unitarel.idsoggetto, unita.unitaattmovi, unitarel.unitareltipo FROM unita INNER JOIN unitarel ON unita.idunita = unitarel.idunita INNER JOIN condostruttura ON unita.idcondostruttura = condostruttura.IDcondostruttura WHERE (condostruttura.IDcondominio = " + idcondominio + ") AND (unitarel.unitareltipo = " + vsogattribuito + ")", conn);
            cmd = new SqlCommand(querystring, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                vunitaattmovi = Convert.ToInt32(drd["unitaattmovi"].ToString().Trim());
                vunitareltipo = Convert.ToInt32(drd["unitareltipo"].ToString().Trim());
                vidsoggetto = Convert.ToInt32(drd["idsoggetto"].ToString().Trim());
                vidunita = Convert.ToInt32(drd["idunita"].ToString().Trim());
                vCBsogatt = Convert.ToInt32(drd["CBsogatt"].ToString().Trim());
                if (vCBsogatt > 0)
                {
                    if (vunitareltipo == vCBsogatt)
                    {
                        col1Items.Add(vidsoggetto);
                        col6Items.Add(vidunita);
                    }
                }
                else
                {
                    if (vunitaattmovi == vunitareltipo)
                    {
                        col1Items.Add(vidsoggetto);
                        col6Items.Add(vidunita);
                    }
                }

            }
            conn.Close();
            for (int i = 1; i <= col1Items.Count; i++)
            {
                vidsoggetto = Convert.ToInt32(col1Items[i - 1].ToString());
                vidunita = Convert.ToInt32(col6Items[i - 1].ToString());
                relmovi_sub(idmovi, vidsoggetto, relmovi, 0, 0, 0, vidunita);
            }
        }
        if (relmovi == 3 || relmovi == 4)
        {

            for (int i = 1; i <= col1Items.Count; i++)
            {
                vidsoggetto = Convert.ToInt32("0" + col1Items[i - 1].ToString());
                if (Convert.ToDecimal(col3Items[i - 1].ToString())>0) { negasegno = -1; }
                relmovi_sub(idmovi, vidsoggetto, relmovi, negasegno * Convert.ToDecimal(col3Items[i - 1].ToString()), Convert.ToInt32(col4Items[i - 1].ToString()), Convert.ToInt32(col5Items[i - 1].ToString()), Convert.ToInt32(col6Items[i - 1].ToString()));
            }

        }
        if (relmovi == 5)
        {
            //vidsoggetto = Convert.ToInt32(CBsoggetto.SelectedValue);
            vidsoggetto = Convert.ToInt32(CBsoggetto.SelectedValue.Substring(0, 6));
            vidunita =Convert.ToInt32(CBidunita.SelectedValue);
            //vidunita = Convert.ToInt32(CBidunita.SelectedValue.Substring(6, 6));
            relmovi_sub(idmovi, vidsoggetto, relmovi, 0, 0, 0, vidunita);
        }


    }
    private void relmovi_sub(int vidmovimenti, int vidsoggetto, int vmoviriparti, decimal vrelmoviriscalda, int vrelmovih2o, int vrelmoviriscamc, int vidunita)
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
    private void CBidforni_bind()
    {
        CBidforni.DataSource = null;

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
        CBidforni.DataSource = CBcondotipoxx;
        CBidforni.DataBind();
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
    private void CBrisorsarite_bind()
    {
        CBrisorsarite.DataSource = null;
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
        CBrisorsarite.DataSource = CBcondotipoxx;
        CBrisorsarite.DataBind();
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
    private void CBidattivita_bind(string strc)
    {
        CBidattivita.DataSource = null;
        string querystring = "";
        ArrayList CBcondotipoxx = new ArrayList();
        string vCBrelmovi = CBrelmovi.SelectedValue;
        string filtxt = filtxt = " WHERE fornigruppo <> '3' AND fornigruppo <> '4' AND fornigruppo <> '5' ";
        if (vCBrelmovi == "2") { filtxt = " WHERE fornigruppo = '5'"; }
        if (vCBrelmovi == "3") { filtxt = " WHERE fornigruppo = '3'"; }
        if (vCBrelmovi == "4") { filtxt = " WHERE fornigruppo = '4'"; }

        string strcok = "0";
        if (strc=="") { strc = "0"; }
        querystring = "SELECT idattivita, fornigruppo, forniattivita FROM cnd" + SkinTB + "forniattivita " + filtxt + "ORDER BY fornigruppo, forniattivita";

        SqlCommand cmd = new SqlCommand(querystring, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            if (strc== drd["idattivita"].ToString().Trim()) { strcok = strc; }
            CBcondotipoxx.Add(new IDlistbox(drd["idattivita"].ToString().Trim(), gruppotext(Convert.ToInt32(drd["fornigruppo"].ToString().Trim())) + drd["forniattivita"].ToString().Trim()));
        }
        conn.Close();
        CBidattivita.DataSource = CBcondotipoxx;
        CBidattivita.DataBind();
        CBidattivita.SelectedValue = strcok;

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
    private void CBsoggetto_bind()
    {
        CBsoggetto.DataSource = null;
        int vcbidunita = Convert.ToInt32(CBidunita.SelectedValue);
        string querystring = "";
        if (vcbidunita==0)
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
    protected void BTritacc_Click(object sender, EventArgs e)
    {
        TCritacc.Visible = true;
        ritesi = true;
        HIritesi.Value = "1"; 

        BTritacc.Visible = false;
        DPmovidatapagarite.Text = DateTime.Now.ToShortDateString();
        CHmovipagasirite.Checked = false;
        TXmoviimporite.Text = "0.00";
        TXmoviritaccinteressi.Text = "0.00";
        TXmoviritaccdiffe.Text = "0.00";
        TXmoviritaccversa.Text = "0.00";
        //TXmoviprotocolrite.Text = "";
        CBrisorsarite.SelectedValue = "0";
        TXmovirifpagarite.Text = "";
        TXmovi770lordo.Text = "0.00";
        TXmovi770nosogge.Text = "0.00";
        TXmovi770nosogge2.Text = "0.00";
        TXmovi770imponibile.Text = "0.00";
        TXmovi770ritsospe.Text = "0.00";

        SqlCommand cmd2 = new SqlCommand("SELECT idrisorsa FROM cnd" + SkinTB + "risorsa WHERE (idcondominio = " + idcondominio + ") AND (risorsapredef = 1)", conn);
        conn.Open();
        SqlDataReader drd2 = cmd2.ExecuteReader();
        while (drd2.Read())
        {
            CBrisorsarite.SelectedValue = drd2["idrisorsa"].ToString().Trim();
        }
        conn.Close();

        int vTXmoviprotocol = 1;
        if (idmovimenti == 0)
        {
            vTXmoviprotocol = Convert.ToInt32(TXmoviprotocol.Text.ToString().Trim().Substring(1)) + 1;
        }
        else
        {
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
        }
        TXmoviprotocolrite.Text = movigruppo.ToString() + vTXmoviprotocol.ToString();
    }
    protected void CHmovipagasi_CheckedChanged(object sender, EventArgs e)
    {
        if (!CHmovipagasi.Checked)
        {
            DPmovidatapaga.Visible = false;
            DPmovidatascad.Text = DateTime.Now.ToShortDateString();
            DPmovidatascad.Visible = true;
        }
        else
        {
            DPmovidatapaga.Text = DateTime.Now.ToShortDateString();
            DPmovidatapaga.Visible = true;
            DPmovidatascad.Visible = false;
        }
    }
    protected void CHmovifattsi_CheckedChanged(object sender, EventArgs e)
    {
        if (!CHmovifattsi.Checked)
        {
            DPmovidatafatt.Visible = false;
        }
        else
        {
            DPmovidatafatt.Text = DateTime.Now.ToShortDateString();
            DPmovidatafatt.Visible = true;
        }
    }
    protected void CHmovipagasirite_CheckedChanged(object sender, EventArgs e)
    {
        if (!CHmovipagasirite.Checked)
        {
            DPmovidatapagarite.Visible = false;
        }
        else
        {
            DPmovidatapagarite.Text = DateTime.Now.ToShortDateString();
            DPmovidatapagarite.Visible = true;
        }
    }

    protected void CBrelmovi_SelectedIndexChanged(object sender, EventArgs e)
    {
        HIchangerelmovi.Value = CBrelmovi.SelectedValue.ToString();
        divalert1.Style.Add("display", "none");
        if (HIchangerelforni.Value.Trim() != "")
        {
            if (HIchangerelmovi.Value.Trim() != HIchangerelforni.Value.Trim())
            {   
                divalert1.Style.Add("display", "block");
            }
        }
        CBrelmovi_SelectedIndexChanged_sub();
    }
    private void CBrelmovi_SelectedIndexChanged_sub()
    {
        string xsel = CBrelmovi.SelectedValue.ToString();
        if (xsel == "5")
        {
            LBunita.Visible = true;
            CBidunita.Visible = true;
            LBsoggetto.Visible = true;
            CBsoggetto.Visible = true;
            CBsogattribuzione.Visible = false;
        }
        else
        {
            LBunita.Visible = false;
            CBidunita.Visible = false;
            LBsoggetto.Visible = false;
            CBsoggetto.Visible = false;
            CBsogattribuzione.Visible = true;
        }
        if (xsel == "3" || xsel == "4") { BTrelmovispeciali.Visible = true; } else { BTrelmovispeciali.Visible = false; }
         
        //CBidattivita_bind();
    }
    protected void CBidunita_SelectedIndexChanged(object sender, EventArgs e)
    {
        CBsoggetto_bind();
    }
    protected void CBsoggetto_SelectedIndexChanged(object sender, EventArgs e)
    {
        CBidunita.SelectedValue = Convert.ToInt32(CBsoggetto.SelectedValue.Substring(6, 6)).ToString();
    }
    protected void CBidforni_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (movigruppo != "P" && idmovimenti==0)
        { 
            SqlCommand cmd = new SqlCommand("SELECT idattivita, fornirelmovibase, fornisogattbase FROM cnd" + SkinTB + "forni WHERE (idforni = " + Convert.ToInt32(CBidforni.SelectedValue) + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            string vCBrelmovi="";
            string vCBsogattribuzione="";
            bool xxxpasss = false;
            while (drd.Read())
            {
                //string asd = drd["idattivita"].ToString().Trim();
                //CBidattivita.SelectedValue = drd["idattivita"].ToString().Trim();
                vCBrelmovi = drd["fornirelmovibase"].ToString().Trim();
                vCBsogattribuzione = drd["fornisogattbase"].ToString().Trim();
                xxxpasss = true;
            }
            conn.Close();
            divalert1.Style.Add("display", "none");
            HIchangerelforni.Value = vCBrelmovi;
            if (xxxpasss)
            {
                
                
                if (HIchangerelmovi.Value.Trim() != "")
                {
                    if (HIchangerelmovi.Value.Trim() != vCBrelmovi && vCBrelmovi !="")
                    {
                        divalert1.Style.Add("display", "block");
                    } 
                }
                else
                {
                    divalert1.Style.Add("display", "none");
                    CBrelmovi.SelectedValue = vCBrelmovi;
                    CBsogattribuzione.SelectedValue = vCBsogattribuzione;
                }
                
            }
            
            //CBidattivita_bind();
        }
    }
    protected void Array_salva(object sender, EventArgs e)
    {
        string[] vcol1Items = HIcol1Items.Value.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
        string[] vcol2Items = HIcol2Items.Value.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
        string[] vcol3Items = HIcol3Items.Value.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
        string[] vcol4Items = HIcol4Items.Value.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
        string[] vcol5Items = HIcol5Items.Value.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
        string[] vcol6Items = HIcol6Items.Value.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
        //int vtotrighe = Convert.ToInt32(Hitotrighe.Value);
        int vtotrighe = vcol1Items.Length;
        for (int i = 0; i < vtotrighe; i++)
        {
            col1Items.Add(vcol1Items[i].ToString().Replace(".", ","));
            col2Items.Add(vcol1Items[i].ToString().Replace(".", ","));
            col3Items.Add(vcol1Items[i].ToString().Replace(".", ","));
            col4Items.Add(vcol1Items[i].ToString().Replace(".", ","));
            col5Items.Add(vcol1Items[i].ToString().Replace(".", ","));
            col6Items.Add(vcol1Items[i].ToString().Replace(".", ","));
        }
        

    }





    private void Array_carica(string vCBrelmovi)
    { 
        if (vCBrelmovi=="3" || vCBrelmovi == "4")
        { 
        string queryString = "";
        if (idmovimenti == 0)
        {
            //queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, ISNULL(derivedtbl_1.relmovih2o, 0) AS relmovih2o, ISNULL(derivedtbl_1.relmoviriscalda, 0) AS relmoviriscalda, ISNULL(derivedtbl_1.relmoviriscamc, 0) AS relmoviriscamc, ISNULL(derivedtbl_1.moviimpo, 0) AS moviimpo, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.relmovih2o, cnd" + SkinTB + "relmovi.relmoviriscalda, cnd" + SkinTB + "relmovi.relmoviriscamc, cnd" + SkinTB + "movimenti.moviimpo FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) OR (cnd" + SkinTB + "relmovi.moviriparti = 4)) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
            queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, 0 AS relmovih2o, 0 AS relmoviriscalda, 0 AS relmoviriscamc, 0 AS moviimpo, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE(cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        }
        else
        {
        queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, ISNULL(derivedtbl_1.relmovih2o, 0) AS relmovih2o, ISNULL(derivedtbl_1.relmoviriscalda, 0) AS relmoviriscalda, ISNULL(derivedtbl_1.relmoviriscamc, 0) AS relmoviriscamc, ISNULL(derivedtbl_1.moviimpo, 0) AS moviimpo, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.relmovih2o, cnd" + SkinTB + "relmovi.relmoviriscalda, cnd" + SkinTB + "relmovi.relmoviriscamc, cnd" + SkinTB + "movimenti.moviimpo FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE ((cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "relmovi.idmovimenti = " + idmovimenti + ")) OR ((cnd" + SkinTB + "relmovi.moviriparti = 4) AND (cnd" + SkinTB + "relmovi.idmovimenti = " + idmovimenti + "))) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        }
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        string vcol1Items = "";
        string vcol2Items = "";
        string vcol3Items = "";
        string vcol4Items = "";
        string vcol5Items = "";
        string vcol6Items = "";
        while (drd.Read())
        {
            vcol1Items += drd["idunitarel"].ToString().Trim() + ",";
            vcol2Items += drd["soggettidenome"].ToString().Trim().Replace(",",".") + ",";
            vcol3Items += Convert.ToDecimal(drd["relmoviriscalda"]).ToString().Replace(",", ".").Replace("-", "") + ",";
            vcol4Items += drd["relmoviriscamc"].ToString().Trim().Replace(",", ".") + ",";
            vcol5Items += drd["relmoviriscamc"].ToString().Trim().Replace(",", ".") + ",";
            vcol6Items += drd["idunita"].ToString().Trim() + ",";
            }
            conn.Close();
        if (vcol1Items.Length>0)
        {
            HIcol1Items.Value = vcol1Items.Substring(0, vcol1Items.Length - 1);
            HIcol2Items.Value = vcol2Items.Substring(0, vcol2Items.Length - 1);
            HIcol3Items.Value = vcol3Items.Substring(0, vcol3Items.Length - 3);
            HIcol4Items.Value = vcol4Items.Substring(0, vcol4Items.Length - 1);
            HIcol5Items.Value = vcol5Items.Substring(0, vcol5Items.Length - 1);
            HIcol6Items.Value = vcol6Items.Substring(0, vcol6Items.Length - 1);
        }
        } else
        {
            HIcol1Items.Value = "";
            HIcol2Items.Value = "";
            HIcol3Items.Value = "";
            HIcol4Items.Value = "";
            HIcol5Items.Value = "";
            HIcol6Items.Value = "";
        }
    }


    private void DGrelmovispeciali_bind()
    {
        string queryString = "";
        if (idmovimenti == 0)
        {
            //queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, ISNULL(derivedtbl_1.relmovih2o, 0) AS relmovih2o, ISNULL(derivedtbl_1.relmoviriscalda, 0) AS relmoviriscalda, ISNULL(derivedtbl_1.relmoviriscamc, 0) AS relmoviriscamc, ISNULL(derivedtbl_1.moviimpo, 0) AS moviimpo, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.relmovih2o, cnd" + SkinTB + "relmovi.relmoviriscalda, cnd" + SkinTB + "relmovi.relmoviriscamc, cnd" + SkinTB + "movimenti.moviimpo FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE (cnd" + SkinTB + "relmovi.moviriparti = 3) OR (cnd" + SkinTB + "relmovi.moviriparti = 4)) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
            queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, 0 AS relmovih2o, 0 AS relmoviriscalda, 0 AS relmoviriscamc, 0 AS moviimpo, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE(cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        }
        else
        {
            queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.idsoggetto, cnd" + SkinTB + "soggetti.soggettidenome, ISNULL(derivedtbl_1.relmovih2o, 0) AS relmovih2o, ISNULL(derivedtbl_1.relmoviriscalda, 0) AS relmoviriscalda, ISNULL(derivedtbl_1.relmoviriscamc, 0) AS relmoviriscamc, ISNULL(derivedtbl_1.moviimpo, 0) AS moviimpo, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita AND cnd" + SkinTB + "unita.unitaattmovi = cnd" + SkinTB + "unitarel.unitareltipo INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti LEFT OUTER JOIN (SELECT cnd" + SkinTB + "relmovi.idsoggetti, cnd" + SkinTB + "relmovi.relmovih2o, cnd" + SkinTB + "relmovi.relmoviriscalda, cnd" + SkinTB + "relmovi.relmoviriscamc, cnd" + SkinTB + "movimenti.moviimpo FROM cnd" + SkinTB + "relmovi INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE ((cnd" + SkinTB + "relmovi.moviriparti = 3) AND (cnd" + SkinTB + "relmovi.idmovimenti = " + idmovimenti + ")) OR ((cnd" + SkinTB + "relmovi.moviriparti = 4) AND (cnd" + SkinTB + "relmovi.idmovimenti = " + idmovimenti + "))) AS derivedtbl_1 ON cnd" + SkinTB + "soggetti.idsoggetti = derivedtbl_1.idsoggetti WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ")";
        }

        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();

        DGrelmovispeciali.DataSource = drd;
        DGrelmovispeciali.DataBind();
        conn.Close();
        Hitotrighe.Value = DGrelmovispeciali.Items.Count.ToString();


    }
    protected void DGrelmovispeciali_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGrelmovispeciali1")).Text = DataBinder.Eval(e.Item.DataItem, "soggettidenome").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGrelmovispeciali2")).Text = Tx_formatt_leave(DataBinder.Eval(e.Item.DataItem, "relmoviriscalda").ToString().Trim());
            ((Label)e.Item.FindControl("LbDGrelmovispeciali3")).Text = DataBinder.Eval(e.Item.DataItem, "relmoviriscamc").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGrelmovispeciali4")).Text = DataBinder.Eval(e.Item.DataItem, "soggettidenome").ToString().Trim();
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