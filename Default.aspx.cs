using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;

using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;

using System.IO;

public partial class _Default : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection SAGconn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int CondoRole = 0;
    public int idcondominio = 0;
    public int idesercizio = 0;
    public String condominio = "";
    public Boolean condoupdateattiva = false;
    public Boolean esechiu = false;
    //public DateTime vDPcondoeserciiniBK;
    //public DateTime vDPcondoesercifinBK;
    public int Printrigaconsuntivo = 0;
    public int Printrigarendiconto = 0;
    public int Totmch2o = 0;
    public int Totmch2opre = 0;


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Login_GUID()) { Response.Redirect("Login.aspx"); };

        if (Request.Cookies["SAGcookidcondominio"] != null)
        {
            idcondominio = Convert.ToInt32("0" + Server.HtmlEncode(Request.Cookies["SAGcookidcondominio"].Value));
        }
        if (Request.Cookies["SAGcookidesercizio"] != null)
        {
            idesercizio = Convert.ToInt32("0" + Server.HtmlEncode(Request.Cookies["SAGcookidesercizio"].Value));
        }
        if (Request.Cookies["SAGcookcondominio"] != null)
        {
            condominio = ("" + Server.HtmlEncode(Request.Cookies["SAGcookcondominio"].Value)).Trim();
        }
        if (Request.Cookies["SAGcookCondoConn"] != null)
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[("" + Server.HtmlEncode(Request.Cookies["SAGcookCondoConn"].Value)).Trim()].ConnectionString);
            SkinTB = ("" + Server.HtmlEncode(Request.Cookies["SAGcookCondoSkinTB"].Value)).Trim();
        } else
        {
            Response.Redirect("Login.aspx");
        }
        if (Request.Cookies["SAGcookCondoRole"] != null)
        {
            CondoRole = Convert.ToInt32("0" + Server.HtmlEncode(Request.Cookies["SAGcookCondoRole"].Value));
        }
        divsetup.Visible = false;
        divsetupute.Visible = false;
        if (CondoRole > 99)
        {
            divsetup.Visible = true;
        }
        else
        {
            if (CondoRole > 0)
            {
                divsetupute.Visible = true;
            }
        };


        //idcondominio = Convert.ToInt32("0" + Session["idcondominio"]);
        //idesercizio = Convert.ToInt32("0" + Session["idesercizio"]);
        //condominio = ("" + Session["condominio"]).Trim();
            string queryString = "";
        SqlCommand cmd;
        SqlDataReader drd;
        Boolean xpass = true;
        if (idesercizio == 0 && idcondominio != 0)
        {
            queryString = "SELECT idesercizio, esedataape, esedatachiu, esechiu, esedescri FROM cnd" + SkinTB + "esercizio WHERE (idcondominio = " + idcondominio + ") AND (esechiu = 0)";
        
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                xpass = false;
                idesercizio = Convert.ToInt32("0" + drd["idesercizio"].ToString().Trim());
                DPcondoeserciini.Text = Convert.ToDateTime(drd["esedataape"]).ToShortDateString();
                HiDPcondoeserciini.Value = DPcondoeserciini.Text;
                //vDPcondoeserciiniBK = Convert.ToDateTime(drd["esedataape"]);
                DPcondoesercifin.Text = Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString();
                //vDPcondoesercifinBK = Convert.ToDateTime(drd["esedatachiu"]);
                HIvDPcondoeserciiniBK.Value = Convert.ToDateTime(drd["esedataape"]).ToShortDateString();
                HIvDPcondoesercifinBK.Value = Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString();
                HIidesercizio.Value = idesercizio.ToString();
            }
            conn.Close();
            if (xpass)
            {
                queryString = "SELECT idesercizio, esedataape, esedatachiu, esechiu, esedescri FROM cnd" + SkinTB + "esercizio WHERE (idcondominio = " + idcondominio + ") ORDER BY esedataape DESC";

                cmd = new SqlCommand(queryString, conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    if (xpass)
                    {
                    idesercizio = Convert.ToInt32("0" + drd["idesercizio"].ToString().Trim());
                    DPcondoeserciini.Text = Convert.ToDateTime(drd["esedataape"]).ToShortDateString();
                    HiDPcondoeserciini.Value = DPcondoeserciini.Text;
                    //vDPcondoeserciiniBK = Convert.ToDateTime(drd["esedataape"]);
                    DPcondoesercifin.Text = Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString();
                    //vDPcondoesercifinBK = Convert.ToDateTime(drd["esedatachiu"]);
                    HIvDPcondoeserciiniBK.Value = Convert.ToDateTime(drd["esedataape"]).ToShortDateString();
                    HIvDPcondoesercifinBK.Value = Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString();
                    HIidesercizio.Value = idesercizio.ToString();
                    }
                    xpass = false;
                }
                conn.Close();
            }
            //condoeseci_bind();
        }

        if (IsPostBack)
        {


        }


        //idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        //idesercizio = Convert.ToInt32("0" + Request.QueryString["idesercizio"]);
        //condominio = ("" + Request.QueryString["condominio"]).Trim();
        if (SkinTB != "" && SkinTB != "0")
        { 
        LBcondominio.InnerText = condominio;
        TVcondominio_bind();
        condoedit_bind();
            //MainView.ActiveViewIndex = 0;
            //DGriepipreventivo_bind();
        HIidcondominio.Value = idcondominio.ToString();
        HIcondominio.Value = condominio.ToString();

        CBcondotipo.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondocf.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondonome.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondoindi.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondocap.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondocitta.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondoprov.Attributes.Add("onchange", "IFcondoedi_DB()");

        TXcondonote.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondoposiINPS.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondoposiINAIL.Attributes.Add("onchange", "IFcondoedi_DB()");
        DPcondodatacosti.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondoluogoass1.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondoluogoass2.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondoemail.Attributes.Add("onchange", "IFcondoedi_DB()");
        TXcondomappa.Attributes.Add("onchange", "IFcondoedi_DB()");
        CHcondostusetescl.Attributes.Add("onchange", "IFcondoedi_DB()");
        CHcondostusetspcon.Attributes.Add("onchange", "IFcondoedi_DB()");

        TXcondoesedesc.Attributes.Add("onblur", "IFcondoesedesc_DB()");
        } else
        {
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", " condo_nosel(1);", true);
        }

    }
    protected void TVcondominio_bind()
    {

        string queryString = "";
        string xxtag = "";
        string subnode = "";
        queryString = "SELECT cnd" + SkinTB + "condominio.IDcondominio, cnd" + SkinTB + "condominio.condonome, cnd" + SkinTB + "esercizio.idesercizio, cnd" + SkinTB + "esercizio.esedataape, cnd" + SkinTB + "esercizio.esedatachiu, cnd" + SkinTB + "esercizio.esechiu FROM cnd" + SkinTB + "condominio INNER JOIN cnd" + SkinTB + "esercizio ON cnd" + SkinTB + "condominio.IDcondominio = cnd" + SkinTB + "esercizio.idcondominio ORDER BY cnd" + SkinTB + "condominio.condonome";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        ArrayList values = new ArrayList();
        string vclass = "";
        while (drd.Read())
        {
            if (xxtag != "00000" + drd["IDCondominio"].ToString().Trim())
            {
                xxtag = "00000" + drd["IDCondominio"].ToString().Trim();
                if (Convert.ToInt32(drd["IDCondominio"].ToString().Trim()) == idcondominio) { vclass = "TVcondominioNomeSel"; } else { vclass = "TVcondominioNome"; };
                values.Add(new PositionData(drd["condonome"].ToString().Trim(), xxtag.Substring(xxtag.Length - 5) + "00000" + drd["condonome"].ToString().Trim(), vclass));
                if (!Convert.ToBoolean(drd["esechiu"])) { subnode = "Esercizio Aperto dal: " + Convert.ToDateTime(drd["esedataape"]).ToShortDateString(); } else { subnode = "Esercizio Chiuso dal: " + Convert.ToDateTime(drd["esedataape"]).ToShortDateString() + " - al: " + Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString(); }
                if (Convert.ToInt32(drd["idesercizio"].ToString().Trim()) == idesercizio) { vclass = "TVcondominioEseSel"; } else { vclass = "TVcondominioEse"; };

                values.Add(new PositionData(subnode.ToString(), xxtag.Substring(xxtag.Length - 5) + ("00000" + drd["idesercizio"].ToString().Trim()).Substring(("00000" + drd["idesercizio"].ToString().Trim()).Length - 5) + drd["condonome"].ToString().Trim(), vclass));
            }
            else
            {
                if (!Convert.ToBoolean(drd["esechiu"])) { subnode = "Esercizio Aperto dal: " + Convert.ToDateTime(drd["esedataape"]).ToShortDateString(); } else { subnode = "Esercizio Chiuso dal: " + Convert.ToDateTime(drd["esedataape"]).ToShortDateString() + " - al: " + Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString(); }
                if (Convert.ToInt32(drd["idesercizio"].ToString().Trim()) == idesercizio) { vclass = "TVcondominioEseSel"; } else { vclass = "TVcondominioEse"; };

                values.Add(new PositionData(subnode.ToString(), xxtag.Substring(xxtag.Length - 5) + ("00000" + drd["idesercizio"].ToString().Trim()).Substring(("00000" + drd["idesercizio"].ToString().Trim()).Length - 5) + drd["condonome"].ToString().Trim(), vclass));
            }
        }
        conn.Close();
        TVcondominio.DataSource = values;
        TVcondominio.DataBind();

    }
    private void CBcondotipo_bind()
    {

        CBcondotipo.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("0", "Seleziona..."));
        CBcondotipoxx.Add(new IDlistbox("1", "Compl.Residenziale"));
        CBcondotipoxx.Add(new IDlistbox("2", "Condominio"));
        CBcondotipoxx.Add(new IDlistbox("3", "Supercondominio"));
        CBcondotipo.DataSource = CBcondotipoxx;
        CBcondotipo.DataBind();
    }
    protected void condoedit_bind()
    {
        condoupdateattiva = false;
        string queryString = "";

        condoeseci_bind();

        //DGcondostruttura_bind();
        //DGcondocatastali_bind();
        //DGrisorse_bind();
        //DGfondi_bind();
        //DGassicura_bind();
        //DGincarichi_bind();
        //DGunita_bind();
        //DGmovimentigestione_bind();
        //DGmovimentipersonale_bind();
        //DGmovimentiversa_bind();
        //DGmovimentigiro_bind();

        //DGriepiconsuntivo_bind();
        //DGrendiconto_bind();

        //DGsoggetti_bind();
        //DGfornitori_bind();
        CBcondotipo_bind();

        queryString = "SELECT IDcondominio, condonome, condoindi, condocap, condocitta, condoprov, condocf, IDtipocondo, condoposiINPS, condoposiINAIL, condodatacostitu, condoluogoass1, condoluogoass2, condoemail, condomappa, condostusetescl, condostusetspcon, condonote FROM cnd" + SkinTB + "condominio WHERE (IDcondominio = " + idcondominio + ")";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            TXcondonome.Text = drd["condonome"].ToString().Trim();
            TXcondoindi.Text = drd["condoindi"].ToString().Trim();
            TXcondocap.Text = drd["condocap"].ToString().Trim();
            TXcondocitta.Text = drd["condocitta"].ToString().Trim();
            TXcondoprov.Text = drd["condoprov"].ToString().Trim();
            TXcondocf.Text = drd["condocf"].ToString().Trim();
            CBcondotipo.SelectedValue = Convert.ToInt32("0" + drd["IDtipocondo"].ToString().Trim()).ToString();
            TXcondoposiINPS.Text = drd["condoposiINPS"].ToString().Trim();
            TXcondoposiINAIL.Text = drd["condoposiINAIL"].ToString().Trim();
            string vDPcondodatacosti = drd["condodatacostitu"].ToString();
            if (vDPcondodatacosti == "")
            {
                DPcondodatacosti.Text = DateTime.Now.ToShortDateString();
            }
            else
            {
                DPcondodatacosti.Text = Convert.ToDateTime(drd["condodatacostitu"]).ToShortDateString();
            }
            TXcondoluogoass1.Text = drd["condoluogoass1"].ToString().Trim();
            TXcondoluogoass2.Text = drd["condoluogoass2"].ToString().Trim();
            TXcondoemail.Text = drd["condoemail"].ToString().Trim();
            TXcondomappa.Text = drd["condomappa"].ToString().Trim();
            if (Convert.ToBoolean(drd["condostusetescl"])) { CHcondostusetescl.Checked = true; } else { CHcondostusetescl.Checked = false; }
            if (Convert.ToBoolean(drd["condostusetspcon"])) { CHcondostusetspcon.Checked = true; } else { CHcondostusetspcon.Checked = false; }


            TXcondonote.Text = drd["condonote"].ToString().Trim();
        }
        conn.Close();

    }



    //******************************
    //******* esercizio
    //*****************************
    protected void condoeseci_bind()
    {
        condoupdateattiva = false;
        string queryString = "";
        bool xpass = true;
        //CBriepiconsuesercizio.SelectedIndexChanged -= new System.EventHandler(this.CBriepiconsuesercizio_SelectedIndexChanged);
        //DPcondoeserciini.ValueChanged -= new System.EventHandler(this.DPcondoeserciini_ValueChanged);
        //DPcondoesercifin.ValueChanged -= new System.EventHandler(this.DPcondoesercifin_ValueChanged);

        queryString = "SELECT idesercizio, esedataape, esedatachiu, esechiu, esedescri FROM cnd" + SkinTB + "esercizio WHERE (idesercizio = " + idesercizio + ")";

        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            xpass = false;
            idesercizio = Convert.ToInt32("0" + drd["idesercizio"].ToString().Trim());
            DPcondoeserciini.Text = Convert.ToDateTime(drd["esedataape"]).ToShortDateString();
            HiDPcondoeserciini.Value = DPcondoeserciini.Text;
            //vDPcondoeserciiniBK = Convert.ToDateTime(drd["esedataape"]);
            DPcondoesercifin.Text = Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString();
            //vDPcondoesercifinBK = Convert.ToDateTime(drd["esedatachiu"]);
            HIvDPcondoeserciiniBK.Value = Convert.ToDateTime(drd["esedataape"]).ToShortDateString();
            HIvDPcondoesercifinBK.Value = Convert.ToDateTime(drd["esedatachiu"]).ToShortDateString();
            HIidesercizio.Value = idesercizio.ToString();
            TXcondoesedesc.Text = drd["esedescri"].ToString().Trim();
            if (Convert.ToBoolean(drd["esechiu"]))
            {
                esechiu = true;
                LBesechiuno.Visible = false;
                LBesechiusi.Visible = true;
                LBesechiunotitolo.Visible = false;
                LBesechiusititolo.Visible = true;
                DPcondoesercifin.Attributes.Add("style", "display:block;");
                //DPcondoesercifin.Visible = true;
                LBDPcondoesercifin.Visible = true;
                BTesechiudi.Visible = false;
                BTeseapri.Visible = true;
                LBesercititolo.InnerText = "Esercizio chiuso dal : " + DPcondoeserciini.Text + " al : " + DPcondoesercifin.Text;

            }
            else
            {
                esechiu = false;
                LBesechiuno.Visible = true;
                LBesechiusi.Visible = false;
                LBesechiunotitolo.Visible = true;
                LBesechiusititolo.Visible = false;
                DPcondoesercifin.Attributes.Add("style", "display:none;");
                //DPcondoesercifin.Visible = false;
                LBDPcondoesercifin.Visible = false;
                BTesechiudi.Visible = true;
                BTeseapri.Visible = false;
                LBesercititolo.InnerText = "Esercizio aperto dal : " + DPcondoeserciini.Text;
            }
            LBesercititolo.Visible = true;
            LBcondominio.Visible = true;
            //CBriepiconsuesercizio.SelectedValue = idesercizio;
        }
        conn.Close();
        if (xpass)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "condo_nosel(0);", true);
        }
    }
   


    protected bool Login_GUID()
    {
        bool xret = false;
        if (Request.Cookies["SAGcookmyguid"] != null)
        {
            SqlCommand comandoSQL = new SqlCommand("SELECT idutenti FROM SAGLogutenti WHERE LogCondoGUID = '" + Server.HtmlEncode(Request.Cookies["SAGcookmyguid"].Value) + "'", SAGconn);
            SAGconn.Open();
            SqlDataReader drd = comandoSQL.ExecuteReader();
            while (drd.Read())
            {
                if (Convert.ToInt32(drd["idutenti"]) > 0) { xret = true; } else { xret = false; };
            }
            SAGconn.Close();
        }
        return xret;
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