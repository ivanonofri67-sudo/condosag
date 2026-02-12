using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Data.SqlClient;


public partial class IFcondounitaaddsoggetto : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDunita;
    public string condominio;
    public string unita;
    public int vidunitarel = 0; 
    public DateTime vunitarelda = Convert.ToDateTime("01/01/1900");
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
        condominio = Request.QueryString["condominio"];
        unita = Request.QueryString["unita"];
        HIidcondominio.Value = idcondominio.ToString();
        HIcondominio.Value = Request.QueryString["condominio"];
        string queryString = "";

        if (IsPostBack)
        {
            if (HIreturnCB.Value.Trim()!="")
            {
                CBidsoggetti_bind(HIreturnCB.Value.Trim());
                HIreturnCB.Value = "";
            }
            
           // CBidsoggetti.SelectedValue = HIreturnCB.Value.Trim();
        }
        else
        {
            LBnomecondo.InnerHtml = condominio;
            LBnomeunita.InnerHtml = unita;
            CBidsoggetti_bind("0");
            BGtiposubentro_bind();
            //CBidsoggetti.SelectedValue = "0";
            BGtiposubentro.Text = "0";
            DPdatasubentro.Text = DateTime.Now.ToShortDateString();
            TXattuale.Text = "";
        }

    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        bool xxpass = true;
        if (Convert.ToInt32(CBidsoggetti.SelectedValue) == 0)
        {
            LBidsoggetti.Style.Add("display", "none");
            LBidsoggetti2.Style.Add("display", "block");
            xxpass = false;
        }
        if (BGtiposubentro.SelectedValue == "0")
        {
            LBtiposubentro.Style.Add("display", "none");
            LBtiposubentro2.Style.Add("display", "block");

            xxpass = false;
        }
        if (Convert.ToDateTime(DPdatasubentro.Text) < vunitarelda)
        {
            LBdatasubentro.Style.Add("display", "none");
            LBdatasubentro2.Style.Add("display", "block");
            LBdatasubentro3.Style.Add("display", "block");

            xxpass = false;
        }
        vidunitarel = Convert.ToInt32(Hividunitarel.Value);

        if (xxpass)
        {


            //DialogResult dialogResult = MessageBox.Show("Vuoi Realmente effettuare un subentro?", "Subentro in unità immobiliare ", MessageBoxButtons.YesNo);
            //if (dialogResult == DialogResult.Yes)
            //{
                SqlCommand comandoSQL = new SqlCommand("INSERT INTO cnd" + SkinTB + "unitarel (idsoggetto, idunita, unitarelda, unitarelal, unitareltipo) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5)", conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToInt32(CBidsoggetti.SelectedValue));
                comandoSQL.Parameters.AddWithValue("@Mypara2", IDunita);
                comandoSQL.Parameters.AddWithValue("@Mypara3", Convert.ToDateTime(DPdatasubentro.Text));
                comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToDateTime("01/01/1900"));
                comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToInt32(BGtiposubentro.SelectedValue));
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                if (vidunitarel > 0)
                {
                    SqlCommand cmd = new SqlCommand("UPDATE cnd" + SkinTB + "unitarel SET unitarelal = @Mypara1  WHERE (idunitarel = " + vidunitarel + ")", conn);
                    cmd.Parameters.AddWithValue("@Mypara1", Convert.ToDateTime(DPdatasubentro.Text));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
            //}
            //else if (dialogResult == DialogResult.No)
            //{
            //do something else
            //}
        }

    }
    protected void BGtiposubentro_SelectedIndexChanged(object sender, EventArgs e)
    {
        string vTXattuale = "";
        DateTime vunitarelal = Convert.ToDateTime("01/01/1900");
        vunitarelda = Convert.ToDateTime("01/01/1900");
        vidunitarel = 0;
        SqlCommand cmd = new SqlCommand("SELECT cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.unitarelda, cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "unitarel.idunitarel FROM cnd" + SkinTB + "unitarel INNER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE (cnd" + SkinTB + "unitarel.unitareltipo = " + BGtiposubentro.SelectedValue.ToString() + ") AND (cnd" + SkinTB + "unitarel.idunita = " + IDunita + ") ORDER BY cnd" + SkinTB + "unitarel.unitarelda", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            vTXattuale = drd["soggettidenome"].ToString().Trim();
            vunitarelal = Convert.ToDateTime(drd["unitarelal"].ToString().Trim());
            vunitarelda = Convert.ToDateTime(drd["unitarelda"].ToString().Trim());
            vidunitarel = Convert.ToInt32(drd["idunitarel"].ToString().Trim());
        }
        conn.Close();
        if (vunitarelal < vunitarelda)
        {
 
            LBattuale.Style.Add("color", "#008000");
            TXattuale.Text = vTXattuale.ToString();
        }
        else
        {

            LBattuale.Style.Add("color", "#0000FF");
            TXattuale.Text = "--- Nessun soggetto";
            vidunitarel = 0;
        }
        LBtiposubentro.Visible = true;
        LBtiposubentro2.Visible = false;
        Hividunitarel.Value = vidunitarel.ToString();
    }
    private void CBidsoggetti_bind(string srcc)
    {
        CBidsoggetti.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idsoggetti, soggettidenome FROM cnd" + SkinTB + "soggetti", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        string srccok = "0";
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            if (srcc== drd["idsoggetti"].ToString().Trim()) { srccok = srcc; }
            CBcondotipoxx.Add(new IDlistbox(drd["idsoggetti"].ToString().Trim(), drd["soggettidenome"].ToString().Trim()));
        }
        conn.Close();
        CBidsoggetti.DataSource = CBcondotipoxx;
        CBidsoggetti.DataBind();
        CBidsoggetti.SelectedValue = srccok;
    }
    private void BGtiposubentro_bind()
    {
        BGtiposubentro.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        CBcondotipoxx.Add(new IDlistbox("1", "Proprietario"));
        CBcondotipoxx.Add(new IDlistbox("2", "Conduttore"));
        CBcondotipoxx.Add(new IDlistbox("3", "Usufruttuario"));
        CBcondotipoxx.Add(new IDlistbox("4", "Altro Soggetto"));
        BGtiposubentro.DataSource = CBcondotipoxx;
        BGtiposubentro.DataBind();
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