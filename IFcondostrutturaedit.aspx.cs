using System;
using System.Configuration;
using System.Collections;
using System.Data.SqlClient;


public partial class IFcondostrutturaedit : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idcondostruttura;
    public int idcondominiosub;
    public string condostrucodpala;

    public string vecTXcondostrucodpala = "";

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
        idcondominio = Convert.ToInt32( Request.QueryString["idcondominio"]);
        int idcondostruttura = Convert.ToInt32("0" + Request.QueryString["idcondostruttura"]);
        int idcondominiosub = Convert.ToInt32("0" + Request.QueryString["idcondominiosub"]);
        string condostrucodpala = Request.QueryString["condostrucodpala"].Trim();
        LBnomecondo.InnerHtml = Request.QueryString["condominio"]; 
        
        string queryString = "";


        if (IsPostBack)
        {
            
            bool xpass = true;
            if (idcondostruttura == 0)
            {
                if (idcondominiosub > 0)
                {
                    queryString = "SELECT IDcondostruttura FROM cnd" + SkinTB + "condostruttura WHERE (IDcondominio = " + idcondominio + " AND condostrucodpala = " + TXcondostrucodpala.Text.Trim() + " AND condostrucodscala = '" + TXcondostrucodscala.Text.Trim() + "')";
                    SqlCommand cmd = new SqlCommand(queryString, conn);
                    conn.Open();
                    SqlDataReader drd = cmd.ExecuteReader();
                    while (drd.Read())
                    {
                        LBerrorsubparti.InnerHtml = "* Inserimento errato";
                        xpass = false;
                    }
                    conn.Close();
                    if (TXcondostrucodscala.Text.Trim() == "")
                    {
                        LBerrorsubparti.InnerHtml = "* Inserimento errato";
                        xpass = false;
                    };
                }
                else
                {
                    queryString = "SELECT IDcondostruttura FROM cnd" + SkinTB + "condostruttura WHERE (IDcondominio = " + idcondominio + " AND condostrucodpala = " + TXcondostrucodpala.Text.Trim() + ")";
                    SqlCommand cmd = new SqlCommand(queryString, conn);
                    conn.Open();
                    SqlDataReader drd = cmd.ExecuteReader();
                    while (drd.Read())
                    {
                        LBerrorpalazzina.InnerHtml = "* Inserimento errato";
                        xpass = false;
                    }
                    conn.Close();
                    if (TXcondostrucodpala.Text.Trim() == "")
                    {
                        LBerrorpalazzina.InnerHtml = "* Inserimento errato";
                        xpass = false;
                    };
                }
                if (xpass)
                {
                    queryString = "INSERT INTO cnd" + SkinTB + "condostruttura ( IDcondominio, IDcondostrutturasub, condostrucodpala, condostrucodscala, condostruindi, condostrudescri, iddaticatasto) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7)";
                    SqlCommand comandoSQL = new SqlCommand(queryString, conn);
                    comandoSQL.Parameters.AddWithValue("@Mypara1", idcondominio);
                    comandoSQL.Parameters.AddWithValue("@Mypara2", idcondominiosub);
                    comandoSQL.Parameters.AddWithValue("@Mypara3", TXcondostrucodpala.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara4", TXcondostrucodscala.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara5", TXcondostruindi.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara6", TXcondostrudescri.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara7", Convert.ToInt32(CBstrudaticatasto.SelectedValue));
                    conn.Open();
                    comandoSQL.ExecuteNonQuery();
                    conn.Close();
                    if (idcondominiosub == 0)
                    {
                        int mmax = 0;
                        SqlCommand cmd = new SqlCommand("SELECT MAX(IDcondostruttura) as mmax FROM cnd" + SkinTB + "condostruttura ", conn);
                        conn.Open();
                        SqlDataReader drd = cmd.ExecuteReader();
                        while (drd.Read())
                        {
                            mmax = Convert.ToInt32(drd["mmax"].ToString().Trim());
                        }
                        conn.Close();
                        queryString = "INSERT INTO cnd" + SkinTB + "condostruttura ( IDcondominio, IDcondostrutturasub, condostrucodpala, condostrucodscala, condostruindi, condostrudescri, iddaticatasto) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7)";
                        SqlCommand CMD = new SqlCommand(queryString, conn);
                        CMD.Parameters.AddWithValue("@Mypara1", idcondominio);
                        CMD.Parameters.AddWithValue("@Mypara2", mmax);
                        CMD.Parameters.AddWithValue("@Mypara3", TXcondostrucodpala.Text.Replace("'", "''"));
                        CMD.Parameters.AddWithValue("@Mypara4", "A");
                        CMD.Parameters.AddWithValue("@Mypara5", TXcondostruindi.Text.Replace("'", "''"));
                        CMD.Parameters.AddWithValue("@Mypara6", TXcondostrudescri.Text.Replace("'", "''"));
                        CMD.Parameters.AddWithValue("@Mypara7", Convert.ToInt32(CBstrudaticatasto.SelectedValue));
                        conn.Open();
                        CMD.ExecuteNonQuery();
                        conn.Close();
                    }
                    //this.Close();
                    ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
                    
                }

            }
            else
            {
                if (idcondominiosub > 0)
                {
                    queryString = "SELECT IDcondostruttura FROM cnd" + SkinTB + "condostruttura WHERE (condostrucodpala = " + TXcondostrucodpala.Text.Trim() + " AND condostrucodscala = '" + TXcondostrucodscala.Text.Trim() + "' AND IDcondostruttura <>" + idcondostruttura + ")";
                    SqlCommand cmd = new SqlCommand(queryString, conn);
                    conn.Open();
                    SqlDataReader drd = cmd.ExecuteReader();
                    while (drd.Read())
                    {
                        LBerrorsubparti.Visible = true;
                        xpass = false;
                    }
                    conn.Close();
                    if (TXcondostrucodscala.Text.Trim() == "")
                    {
                        LBerrorsubparti.Visible = true;
                        xpass = false;
                    };
                }
                else
                {
                    queryString = "SELECT IDcondostruttura FROM cnd" + SkinTB + "condostruttura WHERE (condostrucodpala = " + TXcondostrucodpala.Text.Trim() + " AND IDcondostruttura <>" + idcondostruttura + " AND IDcondostrutturasub = 0)";
                    SqlCommand cmd = new SqlCommand(queryString, conn);
                    conn.Open();
                    SqlDataReader drd = cmd.ExecuteReader();
                    while (drd.Read())
                    {
                        LBerrorpalazzina.Visible = true;
                        xpass = false;
                    }
                    conn.Close();
                    if (TXcondostrucodpala.Text.Trim() == "")
                    {
                        LBerrorpalazzina.Visible = true;
                        xpass = false;
                    };
                }
                if (xpass)
                {
                    queryString = "UPDATE cnd" + SkinTB + "condostruttura SET IDcondominio = @Mypara1, IDcondostrutturasub = @Mypara2, condostrucodpala = @Mypara3, condostrucodscala = @Mypara4, condostruindi = @Mypara5, condostrudescri = @Mypara6, iddaticatasto = @Mypara7 WHERE  (IDcondostruttura = " + idcondostruttura + ")";
                    SqlCommand comandoSQL = new SqlCommand(queryString, conn);
                    comandoSQL.Parameters.AddWithValue("@Mypara1", idcondominio);
                    comandoSQL.Parameters.AddWithValue("@Mypara2", idcondominiosub);
                    comandoSQL.Parameters.AddWithValue("@Mypara3", TXcondostrucodpala.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara4", TXcondostrucodscala.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara5", TXcondostruindi.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara6", TXcondostrudescri.Text.Replace("'", "''"));
                    comandoSQL.Parameters.AddWithValue("@Mypara7", Convert.ToInt32(CBstrudaticatasto.SelectedValue));
                    conn.Open();
                    comandoSQL.ExecuteNonQuery();
                    conn.Close();
                    if (idcondominiosub == 0 & vecTXcondostrucodpala != TXcondostrucodpala.Text.Trim())
                    {
                        queryString = "UPDATE cnd" + SkinTB + "condostruttura SET condostrucodpala = @Mypara1 WHERE  (IDcondostrutturasub = " + idcondostruttura + ")";
                        SqlCommand CMD = new SqlCommand(queryString, conn);
                        CMD.Parameters.AddWithValue("@Mypara1", TXcondostrucodpala.Text.Replace("'", "''"));
                        conn.Open();
                        CMD.ExecuteNonQuery();
                        conn.Close();
                    }
                    //this.Close();
                    
                    ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
                    
                }
            }
        }


        CBstrudaticatasto_bind();
        if (idcondostruttura == 0)
        {
            LBstrutturatitolo.Style.Add("color", "#0000FF");
            LBstrutturatitolo.Style.Add("background-color", "#ff0000");
            //LBstrutturatitolo.ForeColor = Color.Blue;
            if (idcondominiosub > 0)
            {
                LBstrutturatitolo.InnerHtml = "Inserimento nuova Subparte del condominio :";
                TXcondostrucodpala.Enabled = false;
                TXcondostrucodpala.Text = condostrucodpala;
                SqlCommand cmd = new SqlCommand("SELECT MAX(condostrucodscala) as mmax FROM cnd" + SkinTB + "condostruttura WHERE (idcondominio = " + idcondominio + " AND condostrucodpala = " + TXcondostrucodpala.Text.Trim() + ")", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                TXcondostrucodscala.Text = "A";
                while (drd.Read())
                {
                    if (drd["mmax"].ToString().Trim() != "")
                    {
                        TXcondostrucodscala.Text = "";
                    };
                }
                conn.Close();

            }
            else
            {
                LBstrutturatitolo.InnerHtml = "Inserimento nuova Palazzina del condominio :";
                SqlCommand cmd = new SqlCommand("SELECT MAX(condostrucodpala) as mmax FROM cnd" + SkinTB + "condostruttura WHERE (idcondominio = " + idcondominio + ")", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                int vTXcondostrucodpala = 0;
                while (drd.Read())
                {
                    vTXcondostrucodpala = Convert.ToInt32("0" + drd["mmax"].ToString());
                    TXcondostrucodpala.Text = (vTXcondostrucodpala + 1).ToString(); 
                    
                }
                conn.Close();
                LBcondostrucodscala.Visible = false;
                TXcondostrucodscala.Visible = false;
            }
            CBstrudaticatasto.SelectedValue = "0";
        }
        else
        {
            
            LBstrutturatitolo.Style.Add("background-color", "#00ff21");
            if (idcondominiosub > 0)
            {
                LBstrutturatitolo.InnerHtml = "Modifica Subparte del condominio :";
                TXcondostrucodpala.Enabled = false;
                TXcondostrucodpala.Text = condostrucodpala;
            }
            else
            {
                LBstrutturatitolo.InnerHtml = "Modifica Palazzina del condominio :";
                LBcondostrucodscala.Visible = false;
                TXcondostrucodscala.Visible = false;
                TXcondostrucodpala.Text = condostrucodpala;
            }
            queryString = "SELECT IDcondostruttura, IDcondominio, IDcondostrutturasub, condostrucodpala, condostrucodscala, condostruindi, condostrudescri, iddaticatasto FROM cnd" + SkinTB + "condostruttura WHERE (IDcondostruttura = " + idcondostruttura + ")";

            SqlCommand cmd = new SqlCommand(queryString, conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                TXcondostrucodpala.Text = drd["condostrucodpala"].ToString().Trim();
                TXcondostrucodscala.Text = drd["condostrucodscala"].ToString().Trim();
                TXcondostruindi.Text = drd["condostruindi"].ToString().Trim();
                TXcondostrudescri.Text = drd["condostrudescri"].ToString().Trim();
                CBstrudaticatasto.SelectedValue = Convert.ToInt32("0" + drd["iddaticatasto"].ToString().Trim()).ToString();
            }
            conn.Close();
        }
        vecTXcondostrucodpala = TXcondostrucodpala.Text.Trim();
    }
    private void CBstrudaticatasto_bind()
    {
        CBstrudaticatasto.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT IDdaticatasto, idcondominio, catatipodoma, catacomunecod, catatipo, cataparte, catacomune, catafoglio, cataparticella, catapartitipo, catasubalte, catadomdata, catadomnum, catadomprov, catanote FROM cnd" + SkinTB + "daticatasto WHERE (idcondominio = " + idcondominio + ") ", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["IDdaticatasto"].ToString(), drd["catacomunecod"].ToString().Trim() + " - " + drd["catatipo"].ToString().Trim() + " - " + drd["cataparte"].ToString().Trim() + " - " + drd["catacomune"].ToString().Trim() + " - " + drd["catafoglio"].ToString().Trim() + " - " + drd["cataparticella"].ToString().Trim() + " - " + drd["catasubalte"].ToString().Trim()));
        }
        conn.Close();
        CBstrudaticatasto.DataSource = CBcondotipoxx;
        CBstrudaticatasto.DataBind();
        if (CBcondotipoxx.Count > 0)
        {
            //CBstrudaticatasto.DisplayMember = "IDresti";
            //CBstrudaticatasto.ValueMember = "VALresti";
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