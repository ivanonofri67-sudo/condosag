using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;


public partial class IFestrattoconto : System.Web.UI.Page
{    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int IDrisorsa;
    public DateTime dataini;
    public DateTime datafine;
    public decimal totsaldo;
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
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        
        
        if (!IsPostBack)
        {
            IDrisorsa = Convert.ToInt32("0" + Request.QueryString["idrisorsa"]);
            dataini = Convert.ToDateTime(Request.QueryString["vDPcondoeserciiniBK"]);
            datafine = Convert.ToDateTime(Request.QueryString["vDPcondoesercifinBK"]);
            //DPdataini.Text = dataini.ToShortDateString();
            //DPdatafine.Text = datafine.ToShortDateString();
            CBrisorsa_bind();
            CBrisorsa.SelectedValue = IDrisorsa.ToString();
            string vdataeseini = "";
            string vdataesefin = "";
            if (Convert.ToBoolean(CHtutto.Checked))
            {
                vdataeseini = Convert.ToDateTime("01/01/1900").ToString("yyyy-MM-dd HH:mm:ss");
                vdataesefin = Convert.ToDateTime("01/01/2090").ToString("yyyy-MM-dd HH:mm:ss");
                DPdataini.Enabled = false;
                DPdatafine.Enabled = false;
            }
            else
            {
                vdataeseini = Convert.ToDateTime(dataini).ToString("yyyy-MM-dd HH:mm:ss");
                vdataesefin = Convert.ToDateTime("01/01/2090").ToString("yyyy-MM-dd HH:mm:ss");
                if (Convert.ToDateTime(datafine).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
                {
                    vdataesefin = Convert.ToDateTime(datafine).ToString("yyyy-MM-dd HH:mm:ss");
                }

            }
            DPdataini.Text = Convert.ToDateTime(vdataeseini).ToShortDateString();
            DPdatafine.Text = Convert.ToDateTime(vdataesefin).ToShortDateString();
        }
        
        DGestrattoconto_bind();
    }
    private void CBrisorsa_bind()
    {

        CBrisorsa.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT idrisorsa, risorsatipo, risorsanome, '' AS fondo FROM cnd" + SkinTB + "risorsa WHERE (idcondominio = " + idcondominio + ") UNION SELECT cnd" + SkinTB + "fondi.idfondi + 10000 AS Expr1, risorsa_1.risorsatipo, risorsa_1.risorsanome, cnd" + SkinTB + "fondi.fondidescri FROM cnd" + SkinTB + "fondi LEFT OUTER JOIN cnd" + SkinTB + "risorsa AS risorsa_1 ON cnd" + SkinTB + "fondi.idrisorsa = risorsa_1.idrisorsa WHERE (cnd" + SkinTB + "fondi.idcondominio = " + idcondominio + ")", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "Tutto il condominio"));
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
            //totsaldo = Convert.ToDecimal(drd["risorsaldoinizio"].ToString());
        }
        conn.Close();
        CBrisorsa.DataSource = CBcondotipoxx;
        CBrisorsa.DataBind();

    }
    protected void DGestrattoconto_bind()
    {
        string vdataeseini = Convert.ToDateTime(DPdataini.Text).ToShortDateString();
        string vdataesefin = Convert.ToDateTime(DPdatafine.Text).ToShortDateString();

        string vese = "";
        string vese2 = "";
        string queryString = "";
        totsaldo = 0;
        int vCBrisorsa = Convert.ToInt32(CBrisorsa.SelectedValue);
        //AND (idrisorsa = "+ CBrisorsa.SelectedValue + ")
        if (vCBrisorsa == 0)
        {
            queryString = "SELECT ISNULL(SUM(saldoini), 0) AS saldoini FROM(SELECT SUM(fondisaldoinizio) AS saldoini FROM cnd" + SkinTB + "fondi WHERE(idcondominio = " + idcondominio + ") UNION SELECT SUM(risorsaldoinizio) AS Expr1 FROM cnd" + SkinTB + "risorsa WHERE(idcondominio = " + idcondominio + " )) AS derivedtbl_1";
        }
        else
        {
            if (vCBrisorsa > 10000)
            {
                queryString = "SELECT ISNULL(SUM(fondisaldoinizio), 0) AS saldoini FROM cnd" + SkinTB + "fondi WHERE(idrisorsa = " + (vCBrisorsa-10000).ToString() + ")";
            }
            else
            {
                queryString = "SELECT ISNULL(SUM(risorsaldoinizio), 0) AS saldoini FROM cnd" + SkinTB + "risorsa WHERE(idrisorsa = " + vCBrisorsa + ")";
            }
        }
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
          while (drd.Read())
        {
            totsaldo += Convert.ToDecimal(drd["saldoini"].ToString());
        }
        conn.Close();


        queryString = "SELECT ISNULL(SUM(moviimpo), 0) AS saldopre FROM cnd" + SkinTB + "movimenti WHERE (idcondominio = " + idcondominio + ") AND (movidatacompe < '" + vdataeseini + "')";
        if (CBrisorsa.SelectedValue != "0") { queryString = queryString + " AND (idrisorsa = " + CBrisorsa.SelectedValue + ")"; }

        cmd = new SqlCommand(queryString, conn);
        conn.Open();

        drd = cmd.ExecuteReader();
        ArrayList values = new ArrayList();
        while (drd.Read())
        {
            totsaldo += Convert.ToDecimal(drd["saldopre"].ToString());
            //string[] row = new string[] { "0", "", "", "", "Saldo precedente", "", Tx_formatt_leave(Convert.ToDecimal(drd["saldopre"].ToString()).ToString()) };
            values.Add(new Evaluation_DGestrattoconto("0", "", "", "", "Saldo precedente", "", Tx_formatt_leave(totsaldo.ToString())));
        }
        conn.Close();

        queryString = "SELECT cnd" + SkinTB + "movimenti.idmovimenti, cnd" + SkinTB + "movimenti.moviprotocol, cnd" + SkinTB + "movimenti.movidatacompe, cnd" + SkinTB + "movimenti.movidatapaga, cnd" + SkinTB + "movimenti.movipagasi, derivedtbl_1.esedataape, derivedtbl_1.esedatachiu, derivedtbl_1.esechiu, cnd" + SkinTB + "movimenti.movidescri, cnd" + SkinTB + "movimenti.movirifpaga, cnd" + SkinTB + "movimenti.moviriffatt, cnd" + SkinTB + "movimenti.moviimpo, derivedtbl_2.risorsatipo, derivedtbl_2.risorsanome, derivedtbl_2.fondo, cnd" + SkinTB + "movimenti.idrisorsa FROM cnd" + SkinTB + "movimenti LEFT OUTER JOIN (SELECT idrisorsa, risorsatipo, risorsanome, '' AS fondo FROM cnd" + SkinTB + "risorsa UNION SELECT cnd" + SkinTB + "fondi.idfondi + 10000 AS Expr1, risorsa_1.risorsatipo, risorsa_1.risorsanome, cnd" + SkinTB + "fondi.fondidescri FROM cnd" + SkinTB + "fondi LEFT OUTER JOIN cnd" + SkinTB + "risorsa AS risorsa_1 ON cnd" + SkinTB + "fondi.idrisorsa = risorsa_1.idrisorsa) AS derivedtbl_2 ON cnd" + SkinTB + "movimenti.idrisorsa = derivedtbl_2.idrisorsa LEFT OUTER JOIN (SELECT esedataape, CASE WHEN esedatachiu <> '01/01/1900' THEN esedatachiu ELSE '01/01/2090' END AS esedatachiu, esechiu FROM cnd" + SkinTB + "esercizio AS esercizio_1 WHERE (idcondominio = " + idcondominio + ")) AS derivedtbl_1 ON cnd" + SkinTB + "movimenti.movidatacompe BETWEEN derivedtbl_1.esedataape AND derivedtbl_1.esedatachiu WHERE (cnd" + SkinTB + "movimenti.idcondominio = " + idcondominio + ")";
        if (CBrisorsa.SelectedValue != "0") { queryString = queryString + " AND (cnd" + SkinTB + "movimenti.idrisorsa = " + CBrisorsa.SelectedValue + ")"; }
        if (!Convert.ToBoolean(CHtutto.Checked)) { queryString = queryString + " AND (cnd" + SkinTB + "movimenti.movidatacompe BETWEEN '" + vdataeseini + "' AND '" + vdataesefin + "')"; }
        
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {

            if (Convert.ToBoolean(drd["esechiu"]))
            {
                vese = "Chiuso dal " + Convert.ToDateTime(drd["esedataape"]).ToShortDateString() + " al " + Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString();
            }
            else
            {
                vese = "Aperto dal " + Convert.ToDateTime(drd["esedataape"]).ToShortDateString();
            }
            if (Convert.ToInt32(drd["idrisorsa"]) < 10000)
            {
                vese2 = "Risorsa: " + drd["risorsatipo"].ToString().Trim() + " " + drd["risorsanome"].ToString().Trim() + " - " + drd["movidescri"].ToString().Trim();
            }
            else
            {
                vese2 = "Fondo: " + drd["fondo"].ToString().Trim() + " " + drd["risorsatipo"].ToString().Trim() + " - " + drd["movidescri"].ToString().Trim();
            }
            totsaldo += Convert.ToDecimal(drd["moviimpo"].ToString());
            //string[] row = new string[] { drd["idmovimenti"].ToString(), Convert.ToDateTime(drd["movidatacompe"]).ToShortDateString().Trim(), drd["moviprotocol"].ToString().Trim(), vese, vese2, drd["movirifpaga"].ToString().Trim() + "/" + drd["moviriffatt"].ToString().Trim(), Tx_formatt_leave(Convert.ToDecimal(drd["moviimpo"].ToString()).ToString()) };
            values.Add(new Evaluation_DGestrattoconto(drd["idmovimenti"].ToString(), Convert.ToDateTime(drd["movidatacompe"]).ToShortDateString().Trim(), drd["moviprotocol"].ToString().Trim(), vese, vese2, drd["movirifpaga"].ToString().Trim() + "/" + drd["moviriffatt"].ToString().Trim(), Tx_formatt_leave(Convert.ToDecimal(drd["moviimpo"].ToString()).ToString())));

        }
        conn.Close();
        values.Add(new Evaluation_DGestrattoconto("0", "", "", "", "Saldo al " + vdataesefin, "", Tx_formatt_leave(totsaldo.ToString())));

        //DGestratto.Rows.Add("0", "", "", "", "Saldo al " + DPdatafine.Text, "", Tx_formatt_leave(totsaldo.ToString()));


        DGestrattoconto.DataSource = values;
        DGestrattoconto.DataBind();

        conn.Close();

    }
    protected void DGestrattoconto_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGestrattoconto1")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGestrattoconto1").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGestrattoconto2")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGestrattoconto2").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGestrattoconto3")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGestrattoconto3").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGestrattoconto4")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGestrattoconto4").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGestrattoconto5")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGestrattoconto5").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGestrattoconto6")).Text = DataBinder.Eval(e.Item.DataItem, "LbDGestrattoconto6").ToString().Trim();
        }
    }
    public class Evaluation_DGestrattoconto
    {

        private string LbDGidrisorsa;
        private string LbDGestrattoconto1;
        private string LbDGestrattoconto2;
        private string LbDGestrattoconto3;
        private string LbDGestrattoconto4;
        private string LbDGestrattoconto5;
        private string LbDGestrattoconto6;



        public Evaluation_DGestrattoconto(string LbDGidrisorsa, string LbDGestrattoconto1, string LbDGestrattoconto2, string LbDGestrattoconto3, string LbDGestrattoconto4, string LbDGestrattoconto5, string LbDGestrattoconto6)
        {
            this.LbDGidrisorsa = LbDGidrisorsa;
            this.LbDGestrattoconto1 = LbDGestrattoconto1;
            this.LbDGestrattoconto2 = LbDGestrattoconto2;
            this.LbDGestrattoconto3 = LbDGestrattoconto3;
            this.LbDGestrattoconto4 = LbDGestrattoconto4;
            this.LbDGestrattoconto5 = LbDGestrattoconto5;
            this.LbDGestrattoconto6 = LbDGestrattoconto6;

        }

        public string LBDGidrisorsa
        {
            get
            {
                return LbDGidrisorsa;
            }
        }
        public string LBDGestrattoconto1
        {
            get
            {
                return LbDGestrattoconto1;
            }
        }

        public string LBDGestrattoconto2
        {
            get
            {
                return LbDGestrattoconto2;
            }
        }
        public string LBDGestrattoconto3
        {
            get
            {
                return LbDGestrattoconto3;
            }
        }
        public string LBDGestrattoconto4
        {
            get
            {
                return LbDGestrattoconto4;
            }
        }
        public string LBDGestrattoconto5
        {
            get
            {
                return LbDGestrattoconto5;
            }
        }
        public string LBDGestrattoconto6
        {
            get
            {
                return LbDGestrattoconto6;
            }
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
    protected void CHtutto_CheckedChanged(object sender, EventArgs e)
    {
        if (!CHtutto.Checked)
        {
            DPdataini.Enabled = true;
            DPdatafine.Enabled = true;
            //DPmovidatafatt.Visible = false;
        }
        else
        {
            DPdataini.Enabled = false;
            DPdatafine.Enabled = false;
            //DPmovidatafatt.Text = DateTime.Now.ToShortDateString();
            //DPmovidatafatt.Visible = true;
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