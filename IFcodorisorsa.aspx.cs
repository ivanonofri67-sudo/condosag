using System;
using System.Configuration;
using System.Collections;
using System.Data.SqlClient;
using System.Globalization;


public partial class IFcodorisorsa : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDrisorsa;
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
        IDrisorsa = Convert.ToInt32("0" + Request.QueryString["idrisorsa"]);
        LBnomecondo.InnerHtml = Request.QueryString["condominio"];
        string queryString = "";
        
        if (IsPostBack)
        {
            if (TXrisorsanome.Text.Trim() == "")
            {
                LBrisorsanome.Style.Add("display", "none");
                LBrisorsanome2.Style.Add("display", "block");
            }
            else
            {

                if (IDrisorsa == 0)
                {
                    queryString = "INSERT INTO cnd" + SkinTB + "risorsa ( risorsanome, risorsatipo, risorsalimite, risorsaldoinizio, risorsanote, risorsapredef, idcondominio) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7)";
                }
                else
                {
                    queryString = "UPDATE cnd" + SkinTB + "risorsa SET risorsanome = @Mypara1, risorsatipo = @Mypara2, risorsalimite = @Mypara3, risorsaldoinizio = @Mypara4, risorsanote = @Mypara5, risorsapredef = @Mypara6, idcondominio = @Mypara7 WHERE (idrisorsa = " + IDrisorsa + ")";
                }
                SqlCommand comandoSQL = new SqlCommand(queryString, conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", TXrisorsanome.Text.Replace("'", "''"));
                comandoSQL.Parameters.AddWithValue("@Mypara2", CBtiporisorsa.SelectedValue);
                comandoSQL.Parameters.AddWithValue("@Mypara3", System.Convert.ToDecimal(TXrisorsalimite.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@Mypara4", System.Convert.ToDecimal(TXrisorsaldoinizio.Text.Replace(",", "").Replace(".", ",")));
                comandoSQL.Parameters.AddWithValue("@Mypara5", TXrisorsanote.Text.Replace("'", "''"));
                comandoSQL.Parameters.AddWithValue("@Mypara6", Convert.ToBoolean(CHrisorsapredef.Checked));
                comandoSQL.Parameters.AddWithValue("@Mypara7", idcondominio);
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);


            }
        }


        CBtiporisorsa_bind();
        if (IDrisorsa == 0)
        {

            LBtitolo.Style.Add("color", "#0000FF");
            LBtitolo.Style.Add("background-color", "#ff0000");
            LBtitolo.InnerHtml = "Inserimento nuovi dati risorsa :";
            TXrisorsanome.Text = "";
            CBtiporisorsa.Text = "Banca";
            TXrisorsalimite.Text = "0.00";
            TXrisorsaldoinizio.Text = "0.00";
            TXrisorsanote.Text = "";
            CHrisorsapredef.Checked = false;
        }
        else
        {
            LBtitolo.Style.Add("background-color", "#00ff21");
            LBtitolo.InnerHtml = "Modifica dati risorsa :";
            queryString = "SELECT idrisorsa, risorsanome, risorsatipo, risorsalimite, risorsaldoinizio, risorsanote, risorsapredef FROM cnd" + SkinTB + "risorsa WHERE (idrisorsa = " + IDrisorsa + ")";
            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                TXrisorsanome.Text = drd["risorsanome"].ToString().Trim();
                CBtiporisorsa.Text = drd["risorsatipo"].ToString().Trim();
                TXrisorsalimite.Text = Tx_formatt_leave(drd["risorsalimite"].ToString().Trim());
                TXrisorsaldoinizio.Text = Tx_formatt_leave(drd["risorsaldoinizio"].ToString().Trim());
                TXrisorsanote.Text = drd["risorsanote"].ToString().Trim();
                CHrisorsapredef.Checked = Convert.ToBoolean(drd["risorsapredef"]);

            }
            conn.Close();
        }


    }
    private void CBtiporisorsa_bind()
    {
        CBtiporisorsa.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("Banca", "Banca"));
        CBcondotipoxx.Add(new IDlistbox("Bolli", "Bolli"));
        CBcondotipoxx.Add(new IDlistbox("Contanti", "Contanti"));
        CBcondotipoxx.Add(new IDlistbox("Posta", "Posta"));
        CBcondotipoxx.Add(new IDlistbox("Titoli", "Titoli"));
        CBcondotipoxx.Add(new IDlistbox("Bancomat", "Bancomat"));
        CBcondotipoxx.Add(new IDlistbox("Carta di Credito", "Carta di Credito"));
        CBcondotipoxx.Add(new IDlistbox("Generica", "Generica"));
        CBtiporisorsa.DataSource = CBcondotipoxx;
        CBtiporisorsa.DataBind();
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