using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Data.SqlClient;

public partial class IFcondounitaedit : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDunita;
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
        IDunita = Convert.ToInt32("0" + Request.QueryString["idunita"]);
        LBnomecondo.InnerHtml = Request.QueryString["condominio"];
        HIidcondominio.Value = idcondominio.ToString();
        HIcondominio.Value = Request.QueryString["condominio"];
        string queryString = "";
        if (IsPostBack)
        {
            string xcreturnCB = Convert.ToInt32("0" + HIreturnCB.Value).ToString();
            
            if (xcreturnCB != "0")
            {
                
                //CBidsoggetti_bind();
                //CBidsoggetti.SelectedValue = xcreturnCB;
            }

        } else
        {
            CBidunitatipo_bind();
            CBcondostrucodpala_bind();
            
            CBattmovi_bind();
            CBiddaticatasto_bind();
            if (IDunita == 0)
            {

                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Inserimento nuovi dati unità :";
                CBidunitatipo.SelectedValue = "0";
                CBcondostrucodpala.SelectedValue = "0";
                CBcondostrucodscala.SelectedValue = "0";

                TXunitasubalte.Text = "1";
                conn.Close();
                TXunitasubalteex.Text = "";
                TXunitainterno.Text = "";
                TXunitainternoex.Text = "";
                TXunitapiano.Text = "";
                CBiddaticatasto.SelectedValue = "0";
                TXunitasubaccopp.Text = "";
                TXunitanote.Text = "";
                TXmilleasce.Text = "0";
                TXmillecondo.Text = "0";
                CBattmovi.SelectedValue = "1";
                HIreturnCB.Value = "0";
            }
            else
            {

                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica dati unità :";
                string vIDcondostrutturasub = "";
                queryString = "SELECT cnd" + SkinTB + "unita.idunita, cnd" + SkinTB + "unita.idunitatipo, cnd" + SkinTB + "condostruttura.IDcondostruttura, cnd" + SkinTB + "condostruttura.IDcondostrutturasub, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "unita.unitasubalteex, cnd" + SkinTB + "unita.unitainterno, cnd" + SkinTB + "unita.unitainternoex, cnd" + SkinTB + "unita.unitapiano, cnd" + SkinTB + "unita.iddaticatasto, cnd" + SkinTB + "unita.unitasubaccopp, cnd" + SkinTB + "unita.unitanote, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, cnd" + SkinTB + "unita.unitaattmovi FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura WHERE (cnd" + SkinTB + "unita.idunita = " + IDunita + ") ";
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    CBidunitatipo.SelectedValue = Convert.ToInt32("0" + drd["idunitatipo"].ToString().Trim()).ToString();
                    CBcondostrucodpala.SelectedValue = Convert.ToInt32("0" + drd["IDcondostrutturasub"].ToString().Trim()).ToString();
                    vIDcondostrutturasub = Convert.ToInt32("0" + drd["IDcondostruttura"].ToString().Trim()).ToString();
                    TXunitasubalte.Text = drd["unitasubalte"].ToString().Trim();
                    TXunitasubalteex.Text = drd["unitasubalteex"].ToString().Trim();
                    TXunitainterno.Text = drd["unitainterno"].ToString().Trim();
                    TXunitainternoex.Text = drd["unitainternoex"].ToString().Trim();
                    TXunitapiano.Text = drd["unitapiano"].ToString().Trim();
                    CBiddaticatasto.SelectedValue = Convert.ToInt32("0" + drd["iddaticatasto"].ToString().Trim()).ToString();
                    TXunitasubaccopp.Text = drd["unitasubaccopp"].ToString().Trim();
                    TXunitanote.Text = drd["unitanote"].ToString().Trim();
                    TXmillecondo.Text = (Convert.ToDecimal(drd["unitamillecondo"].ToString().Trim()) / 10).ToString();
                    TXmilleasce.Text = (Convert.ToDecimal(drd["unitamilleasce"].ToString().Trim()) / 10).ToString();
                    CBattmovi.SelectedValue = Convert.ToInt32("0" + drd["unitaattmovi"].ToString().Trim()).ToString();


                }
                conn.Close();
                CBcondostrucodscala_bind();
                CBcondostrucodscala.SelectedValue = vIDcondostrutturasub;
                HIreturnCB.Value = IDunita.ToString();

            }
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#HIreturnClient', window.parent.document).val(" + HIreturnCB.Value + "); ", true);

        }
    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        string queryString = "";
        bool xxpass = true;
        if (CBcondostrucodpala.SelectedValue == "0")
        {
            LBcondostrucodpala.Style.Add("display", "none");
            LBcondostrucodpala2.Style.Add("display", "block");
            xxpass = false;

        }
        if (CBcondostrucodscala.SelectedValue == "0")
        {
            LBcondostrucodscala.Style.Add("display", "none");
            LBcondostrucodscala2.Style.Add("display", "block");
            xxpass = false;

        }

        if (IDunita == 0)
        {
            queryString = "SELECT idunita FROM cnd" + SkinTB + "unita WHERE (unitasubalte = N'" + TXunitasubalte.Text.Trim() + "') AND (idcondostruttura = " + Convert.ToInt32(CBcondostrucodscala.SelectedValue) + ")";
        }
        else
        {
            queryString = "SELECT idunita FROM cnd" + SkinTB + "unita WHERE (unitasubalte = N'" + TXunitasubalte.Text.Trim() + "') AND (idunita <> " + IDunita + ") AND (idcondostruttura = " + Convert.ToInt32(CBcondostrucodscala.SelectedValue) + ")";
        }

        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            //DialogResult dialogResult = MessageBox.Show("Esiste già un subalterno con questo nome nella palazzina ", "Attenzione ", MessageBoxButtons.OK);
            LBunitasubalte.Style.Add("display", "none");
            LBunitasubalte2.Style.Add("display", "block");
            xxpass = false;
        }
        conn.Close();

        if (xxpass)
        {

            if (IDunita == 0)
            {
                queryString = "INSERT INTO cnd" + SkinTB + "unita ( idunitatipo, idcondostruttura, unitasubalte, unitasubalteex, unitainterno, unitainternoex, unitapiano, iddaticatasto, unitasubaccopp, unitanote, unitamillecondo, unitamilleasce, unitaattmovi) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8, @Mypara9, @Mypara10, @Mypara11, @Mypara12, @Mypara13)";
            }
            else
            {
                queryString = "UPDATE cnd" + SkinTB + "unita SET idunitatipo = @Mypara1, idcondostruttura = @Mypara2, unitasubalte = @Mypara3, unitasubalteex = @Mypara4, unitainterno = @Mypara5, unitainternoex = @Mypara6, unitapiano = @Mypara7, iddaticatasto = @Mypara8, unitasubaccopp = @Mypara9, unitanote = @Mypara10, unitamillecondo = @Mypara11, unitamilleasce = @Mypara12, unitaattmovi = @Mypara13 WHERE (idunita = " + IDunita + ")";
            }
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToInt32(CBidunitatipo.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToInt32(CBcondostrucodscala.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara3", TXunitasubalte.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara4", TXunitasubalteex.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara5", TXunitainterno.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara6", TXunitainternoex.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara7", TXunitapiano.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara8", Convert.ToInt32(CBiddaticatasto.SelectedValue));
            comandoSQL.Parameters.AddWithValue("@Mypara9", TXunitasubaccopp.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara10", TXunitanote.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara11", Math.Round(Convert.ToDecimal(TXmillecondo.Text.Trim().Replace(".", ",")) * 10));
            comandoSQL.Parameters.AddWithValue("@Mypara12", Math.Round(Convert.ToDecimal(TXmilleasce.Text.Trim().Replace(".", ",")) * 10));
            comandoSQL.Parameters.AddWithValue("@Mypara13", Convert.ToInt32(CBattmovi.SelectedValue));
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            if (IDunita == 0)
            {
                cmd = new SqlCommand("SELECT MAX(idunita) as mmax FROM cnd" + SkinTB + "unita ", conn);
                conn.Open();
                drd = cmd.ExecuteReader();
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
                HIreturnCB.Value = IDunita.ToString();
            }
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#HIreturnClient', window.parent.document).val(" + HIreturnCB.Value + "); window.parent.$('#dialog').dialog('close');", true);

        }
    }
    private void CBidunitatipo_bind()
    {
        CBidunitatipo.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idunitatipo, unitadescri FROM cnd" + SkinTB + "unitatipo", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idunitatipo"].ToString().Trim(), drd["unitadescri"].ToString().Trim()));
        }
        conn.Close();
        CBidunitatipo.DataSource = CBcondotipoxx;
        CBidunitatipo.DataBind();
    }
    private void CBcondostrucodpala_bind()
    {
        CBcondostrucodpala.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT IDcondostruttura, condostrucodpala FROM cnd" + SkinTB + "condostruttura WHERE (IDcondostrutturasub = 0) AND (IDcondominio = " + idcondominio + ") ", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["IDcondostruttura"].ToString().Trim(), "Palazzina : " + drd["condostrucodpala"].ToString().Trim()));
        }
        conn.Close();
        CBcondostrucodpala.DataSource = CBcondotipoxx;
        CBcondostrucodpala.DataBind();
    }
    private void CBcondostrucodscala_bind()
    {
        CBcondostrucodscala.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT IDcondostruttura, condostrucodscala FROM cnd" + SkinTB + "condostruttura WHERE (IDcondostrutturasub = " + Convert.ToInt32(CBcondostrucodpala.SelectedValue) + ") ", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["IDcondostruttura"].ToString().Trim(), "Gruppo : " + drd["condostrucodscala"].ToString().Trim()));
        }
        conn.Close();
        CBcondostrucodscala.DataSource = CBcondotipoxx;
        CBcondostrucodscala.DataBind();
    }
    private void CBattmovi_bind()
    {
        CBattmovi.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("1", "Proprietario"));
        CBcondotipoxx.Add(new IDlistbox("2", "Conduttore"));
        CBcondotipoxx.Add(new IDlistbox("3", "Usufruittuario"));
        CBcondotipoxx.Add(new IDlistbox("4", "Altro"));
        CBattmovi.DataSource = CBcondotipoxx;
        CBattmovi.DataBind();
    }
    private void CBiddaticatasto_bind()
    {
        CBiddaticatasto.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT IDdaticatasto, idcondominio, catatipodoma, catacomunecod, catatipo, cataparte, catacomune, catafoglio, cataparticella, catapartitipo, catasubalte, catadomdata, catadomnum, catadomprov, catanote FROM cnd" + SkinTB + "daticatasto WHERE (idcondominio = " + idcondominio + ") ", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        string textstruttu = "";
        while (drd.Read())
        {
            if (Convert.ToInt32(drd["catatipodoma"].ToString()) == 1)
            {
                textstruttu = "" + drd["catacomunecod"].ToString().Trim() + " - " + drd["catatipo"].ToString().Trim() + " - " + drd["cataparte"].ToString().Trim() + " - " + drd["catacomune"].ToString().Trim() + " - " + drd["catafoglio"].ToString().Trim() + " - " + drd["cataparticella"].ToString().Trim() + " - " + drd["catasubalte"].ToString().Trim();
            }
            else
            {
                textstruttu = "   Sub." + Convert.ToDateTime(drd["catadomdata"]).ToShortDateString() + " - " + drd["catadomnum"].ToString().Trim() + " - " + drd["catadomprov"].ToString().Trim();
            }

            CBcondotipoxx.Add(new IDlistbox(drd["IDdaticatasto"].ToString().Trim(), textstruttu));
        }
        conn.Close();
        CBiddaticatasto.DataSource = CBcondotipoxx;
        CBiddaticatasto.DataBind();
    }
    protected void CBcondostrucodpala_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        CBcondostrucodscala_bind();
    }
    protected void CBcondostrucodscala_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        if (IDunita == 0)
        {
            SqlCommand cmd = new SqlCommand("SELECT MAX(unitasubalte) as mmax FROM cnd" + SkinTB + "unita WHERE (idcondostruttura = " + Convert.ToInt32(CBcondostrucodscala.SelectedValue) + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                int vTXunitasubalte = 0;
                if (drd["mmax"].ToString().Trim() != "" && Int32.TryParse(drd["mmax"].ToString().Trim() , out vTXunitasubalte)  )
                {
                    TXunitasubalte.Text = (vTXunitasubalte + 1).ToString();
                };
            }
            conn.Close();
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