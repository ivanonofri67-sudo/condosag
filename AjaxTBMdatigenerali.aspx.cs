using System;
using System.Configuration;
using System.Collections;
using System.Data.SqlClient;


public partial class AjaxTBMdatigenerali : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int IDunita;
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
        IDunita = Convert.ToInt32("0" + Request.QueryString["IDunita"]);
        unitaedit_bind(IDunita);
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#HILBdescriunita').val('"+ LBdescriunita.Text + "');", true);

    }
    private void unitaedit_bind(int IDunita)
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "unita.idunita, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "unitatipo.unitadescri, cnd" + SkinTB + "unita.unitapiano FROM cnd" + SkinTB + "unita LEFT OUTER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura LEFT OUTER JOIN cnd" + SkinTB + "unitatipo ON cnd" + SkinTB + "unita.idunitatipo = cnd" + SkinTB + "unitatipo.idunitatipo WHERE (cnd" + SkinTB + "unita.idunita = " + IDunita + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            TXdescriunita.Text = drd["condostrucodpala"].ToString().Trim() + "/" + drd["condostrucodscala"].ToString().Trim() + drd["unitasubalte"].ToString().Trim() + " - " + drd["unitadescri"].ToString().Trim() + " -Piano " + drd["unitapiano"].ToString().Trim();
            LBdescriunita.Text = "Palazzina : " + drd["condostrucodpala"].ToString().Trim() + ", Scala : " + drd["condostrucodscala"].ToString().Trim() + ", Sub. : " + drd["unitasubalte"].ToString().Trim();
        }
        conn.Close();

        string xxunitasel = "";
        DateTime vunitarelal;
        bool xxsubnode = true;
        queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "unita.unitaattmovi FROM cnd" + SkinTB + "unitarel INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "unitarel.idunita = cnd" + SkinTB + "unita.idunita LEFT OUTER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE (cnd" + SkinTB + "unitarel.idunita = " + IDunita + ") AND (cnd" + SkinTB + "unitarel.unitareltipo = 1) ORDER BY cnd" + SkinTB + "unitarel.unitarelal";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        ArrayList values = new ArrayList();
        while (drd.Read())
        {
            if (xxsubnode)
            {
                values.Add(new PositionData("Proprietario", "", "TVcondominioNome"));
            }
            vunitarelal = Convert.ToDateTime(drd["unitarelal"].ToString().Trim());
            if (vunitarelal > Convert.ToDateTime("01/01/1900") && vunitarelal < DateTime.Now)
            {
                xxunitasel = " - fino al " + vunitarelal.ToShortDateString();
            }
            else
            {
                if (Convert.ToInt32(drd["unitaattmovi"].ToString().Trim()) == 1) { xxunitasel = " - (Attribuzione movimenti al soggetto)"; }
            }
            values.Add(new PositionData((drd["soggettidenome"].ToString().Trim() + xxunitasel).ToString(), "-", "TVcondominioEse"));
            xxunitasel = "";
            xxsubnode = false;
        }
        conn.Close();
        xxsubnode = true;
        queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "unita.unitaattmovi FROM cnd" + SkinTB + "unitarel INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "unitarel.idunita = cnd" + SkinTB + "unita.idunita LEFT OUTER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE (cnd" + SkinTB + "unitarel.idunita = " + IDunita + ") AND (cnd" + SkinTB + "unitarel.unitareltipo = 2) ORDER BY cnd" + SkinTB + "unitarel.unitarelal";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        //values = new ArrayList();
        while (drd.Read())
        {
            if (xxsubnode)
            {
                values.Add(new PositionData("Conduttore", "", "TVcondominioNome"));
            }
            vunitarelal = Convert.ToDateTime(drd["unitarelal"].ToString().Trim());
            if (vunitarelal > Convert.ToDateTime("01/01/1900") && vunitarelal < DateTime.Now)
            {
                xxunitasel = " - fino al " + vunitarelal.ToShortDateString();
            }
            else
            {
                if (Convert.ToInt32(drd["unitaattmovi"].ToString().Trim()) == 2) { xxunitasel = " - (Attribuzione movimenti al soggetto)"; }
            }
            values.Add(new PositionData((drd["soggettidenome"].ToString().Trim() + xxunitasel).ToString(), "-", "TVcondominioEse"));
            xxunitasel = "";
            xxsubnode = false;
        }
        conn.Close();
        xxsubnode = true;
        queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "unita.unitaattmovi FROM cnd" + SkinTB + "unitarel INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "unitarel.idunita = cnd" + SkinTB + "unita.idunita LEFT OUTER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE (cnd" + SkinTB + "unitarel.idunita = " + IDunita + ") AND (cnd" + SkinTB + "unitarel.unitareltipo = 3) ORDER BY cnd" + SkinTB + "unitarel.unitarelal";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        //values = new ArrayList();
        while (drd.Read())
        {
            if (xxsubnode)
            {
                values.Add(new PositionData("Usufruttuario", "", "TVcondominioNome"));
            }
            vunitarelal = Convert.ToDateTime(drd["unitarelal"].ToString().Trim());
            if (vunitarelal > Convert.ToDateTime("01/01/1900") && vunitarelal < DateTime.Now)
            {
                xxunitasel = " - fino al " + vunitarelal.ToShortDateString();
            }
            else
            {
                if (Convert.ToInt32(drd["unitaattmovi"].ToString().Trim()) == 3) { xxunitasel = " - (Attribuzione movimenti al soggetto)"; }
            }
            values.Add(new PositionData((drd["soggettidenome"].ToString().Trim() + xxunitasel).ToString(), "-", "TVcondominioEse"));
            xxunitasel = "";
            xxsubnode = false;
        }
        conn.Close();
        xxsubnode = true;
        queryString = "SELECT cnd" + SkinTB + "unitarel.idunitarel, cnd" + SkinTB + "soggetti.soggettidenome, cnd" + SkinTB + "unitarel.unitarelal, cnd" + SkinTB + "unitarel.unitareltipo, cnd" + SkinTB + "unita.unitaattmovi FROM cnd" + SkinTB + "unitarel INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "unitarel.idunita = cnd" + SkinTB + "unita.idunita LEFT OUTER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE (cnd" + SkinTB + "unitarel.idunita = " + IDunita + ") AND (cnd" + SkinTB + "unitarel.unitareltipo = 4) ORDER BY cnd" + SkinTB + "unitarel.unitarelal";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        //values = new ArrayList();
        while (drd.Read())
        {
            if (xxsubnode)
            {
                values.Add(new PositionData("Altro Soggetto", "", "TVcondominioNome"));
            }
            vunitarelal = Convert.ToDateTime(drd["unitarelal"].ToString().Trim());
            if (vunitarelal > Convert.ToDateTime("01/01/1900") && vunitarelal < DateTime.Now)
            {
                xxunitasel = " - fino al " + vunitarelal.ToShortDateString();
            }
            else
            {
                if (Convert.ToInt32(drd["unitaattmovi"].ToString().Trim()) == 4) { xxunitasel = " - (Attribuzione movimenti al soggetto)"; }
            }
            values.Add(new PositionData((drd["soggettidenome"].ToString().Trim() + xxunitasel).ToString(), "-", "TVcondominioEse"));
            xxunitasel = "";
            xxsubnode = false;
        }
        conn.Close();
        TVunita.DataSource = values;
        TVunita.DataBind();

    }
    public class PositionData
    {

        private string name;
        private string ticker;
        private string classe;

        public PositionData(string name, string ticker, string classe)
        {
            this.name = name;
            this.ticker = ticker;
            this.classe = classe;
        }

        public string Name
        {
            get
            {
                return name;
            }
        }

        public string Ticker
        {
            get
            {
                return ticker;
            }
        }
        public string Classe
        {
            get
            {
                return classe;
            }
        }
    }
}