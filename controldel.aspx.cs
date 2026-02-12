using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;

public partial class controldel : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";

    public string ope;
    public int idcondominio;
    public int idmovimenti;
    public string movigruppo;
    public string condominio;
    public int idsoggetti;
    public int idforni;
    public int idrisorsa;
    public int idfondi;
    public int idstruttura;
    public int idunita;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["SAGcookCondoConn"] != null)
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[("" + Server.HtmlEncode(Request.Cookies["SAGcookCondoConn"].Value)).Trim()].ConnectionString);
            SkinTB = ("" + Server.HtmlEncode(Request.Cookies["SAGcookCondoSkinTB"].Value)).Trim();
        }
        else
        {
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='Login.aspx';", true);
        }
        ope = ("" + Request.QueryString["ope"]).Trim();
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        condominio = ("" + Request.QueryString["condominio"]).Trim();
        if (ope == "BTmovimentigestioneDel" || ope== "BTmovimentipersonaleDel" || ope == "BTmovimentiversaDel" || ope == "BTmovimentigiroDel")
        {
            idmovimenti = Convert.ToInt32("0" + Request.QueryString["idmovimenti"]);
            movigruppo = ("" + Request.QueryString["movigruppo"]).Trim();
            string vmoviorder = "";
            int idmovimaster = 0;
            int idmovirite = 0;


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

            cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "movimenti WHERE  (idmovimenti = " + idmovimaster + ")", conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "relmovi WHERE  (idmovimenti = " + idmovimaster + ")", conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            if (idmovirite>0)
            {
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "movimenti WHERE  (idmovimenti = " + idmovirite + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "relmovi WHERE  (idmovimenti = " + idmovirite + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            if (ope == "BTmovimentigestioneDel" )
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">topTPMmovimentigestione_refresh(); top.TPMriepiconsuntivo_refresh(); top.TPMriepirendiconto_refresh(); top.TBMDGrisorse_refresh(); top.TBMDGunita_refresh(); top.Divoscure(false);</script>"));
            }
            if (ope == "BTmovimentipersonaleDel")
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TPMmovimentipersonali_refresh(); top.TPMriepiconsuntivo_refresh(); top.TPMriepirendiconto_refresh(); top.TBMDGrisorse_refresh(); top.TBMDGunita_refresh(); top.Divoscure(false);</script>"));
            }
            if (ope == "BTmovimentiversaDel")
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TPMversamentirate_refresh(); top.TPMriepiconsuntivo_refresh(); top.TPMriepirendiconto_refresh(); top.TBMDGrisorse_refresh(); top.TBMDGunita_refresh(); top.Divoscure(false);</script>"));
            }
            if (ope == "BTmovimentigiroDel")
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TPMgiroconti_refresh(); top.TPMriepiconsuntivo_refresh(); top.TPMriepirendiconto_refresh(); top.TBMDGrisorse_refresh(); top.TBMDGunita_refresh(); top.Divoscure(false);</script>"));
            }
        }
        if (ope == "BTsoggettiDel" )
        {
            idsoggetti = Convert.ToInt32("0" + Request.QueryString["idsoggetti"]);
            int vcounrelmovi = 0;
            SqlCommand cmd = new SqlCommand("SELECT COUNT(idrelmovi)AS counrelmovi FROM cnd" + SkinTB + "relmovi WHERE(idsoggetti = " + idsoggetti + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                vcounrelmovi = Convert.ToInt32(drd["counrelmovi"].ToString().Trim());
            }
            conn.Close();
            if (vcounrelmovi>0)
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.dialog_ok('BTsoggettiDel');</script>"));
            }
            else
            {
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "incarichi WHERE (idsoggetti = " + idsoggetti + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "unitarel WHERE(idsoggetto = " + idsoggetti + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "soggetti WHERE (idsoggetti = " + idsoggetti + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TBMsoggetti_refresh(); top.Divoscure(false);</script>"));

            }

        }
        if (ope == "BTfornitoriDel")
        {
            idforni = Convert.ToInt32("0" + Request.QueryString["idforni"]);
            int vcounrelmovi = 0;
            SqlCommand cmd = new SqlCommand("SELECT COUNT(idmovimenti)AS counrelmovi FROM cnd" + SkinTB + "movimenti WHERE(idforni = " + idforni + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                vcounrelmovi = Convert.ToInt32(drd["counrelmovi"].ToString().Trim());
            }
            conn.Close();
            if (vcounrelmovi > 0)
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.dialog_ok('BTfornitoriDel');</script>"));
            }
            else
            {
                cmd = new SqlCommand("UPDATE cnd" + SkinTB + "polizzaass SET idforni = 0 WHERE(idforni = " + idforni + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "forni WHERE (idforni = " + idforni + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TBMfornitori_refresh(); top.Divoscure(false);</script>"));

            }

        }
        if (ope == "BTrisorsedel")
        {
            idrisorsa = Convert.ToInt32("0" + Request.QueryString["idrisorsa"]);
            int vcounrelmovi = 0;
            SqlCommand cmd = new SqlCommand("SELECT COUNT(idmovimenti)AS counrelmovi FROM cnd" + SkinTB + "movimenti WHERE(idrisorsa = " + idrisorsa + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                vcounrelmovi = Convert.ToInt32(drd["counrelmovi"].ToString().Trim());
            }
            conn.Close();
            if (vcounrelmovi > 0)
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.dialog_ok('BTrisorsedel');</script>"));
            }
            else
            {
                cmd = new SqlCommand("UPDATE cnd" + SkinTB + "fondi SET idrisorsa = 0 WHERE(idrisorsa = " + idrisorsa + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "risorsa WHERE (idrisorsa = " + idrisorsa + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TBMDGrisorse_refresh(); top.Divoscure(false);</script>"));

            }

        }
        if (ope == "BTfondidel")
        {
            idfondi = Convert.ToInt32("0" + Request.QueryString["idfondi"]);
            SqlCommand cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "risorsa WHERE (idfondi = " + idfondi + ")", conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TBMDGfondi_refresh(); top.Divoscure(false);</script>"));

        }
        if (ope == "BTcondostrudel")
        {
            idstruttura = Convert.ToInt32("0" + Request.QueryString["idstruttura"]);

            int vcounrelmovi = 0;
            int vcounrelunita = 0;
            int vcondostrutturasub = 0;
            int vcounstrutturasub = 0;
            bool vpass = true;
            SqlCommand cmd = new SqlCommand("SELECT COUNT(cnd" + SkinTB + "condostruttura.IDcondostruttura)AS counrelmovi FROM cnd" + SkinTB + "condostruttura INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "condostruttura.IDcondostruttura = cnd" + SkinTB + "unita.idcondostruttura INNER JOIN cnd" + SkinTB + "relmovi ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "relmovi.idunita INNER JOIN cnd" + SkinTB + "movimenti ON cnd" + SkinTB + "relmovi.idmovimenti = cnd" + SkinTB + "movimenti.idmovimenti WHERE(cnd" + SkinTB + "condostruttura.IDcondostruttura = " + idstruttura + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                vcounrelmovi = Convert.ToInt32(drd["counrelmovi"].ToString().Trim());
            }
            conn.Close();
            cmd = new SqlCommand("SELECT COUNT(cnd" + SkinTB + "condostruttura.IDcondostruttura)AS counrelunita FROM cnd" + SkinTB + "condostruttura INNER JOIN cnd" + SkinTB + "unita ON cnd" + SkinTB + "condostruttura.IDcondostruttura = cnd" + SkinTB + "unita.idcondostruttura WHERE(cnd" + SkinTB + "condostruttura.IDcondostruttura = " + idstruttura + ")", conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                vcounrelunita = Convert.ToInt32(drd["counrelunita"].ToString().Trim());
            }
            conn.Close();
            if (vcounrelmovi > 0)
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.dialog_ok('BTcondostrudel');</script>"));
            }
            else
            {
                if (vcounrelunita > 0)
                {
                    Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.dialog_ok('BTcondostrudel2');</script>"));
                }
                else
                {
                    cmd = new SqlCommand("SELECT IDcondostrutturasub FROM cnd" + SkinTB + "condostruttura WHERE(IDcondostruttura = " + idstruttura + ")", conn);
                    conn.Open();
                    drd = cmd.ExecuteReader();
                    while (drd.Read())
                    {
                        vcondostrutturasub = Convert.ToInt32(drd["IDcondostrutturasub"].ToString().Trim());
                    }
                    conn.Close();
                    if(vcondostrutturasub==0)
                    {
                        cmd = new SqlCommand("SELECT COUNT(IDcondostruttura)AS counstrutturasub FROM cnd" + SkinTB + "condostruttura WHERE(IDcondostrutturasub = " + idstruttura + ")", conn);
                        conn.Open();
                        drd = cmd.ExecuteReader();
                        while (drd.Read())
                        {
                            vcounstrutturasub = Convert.ToInt32(drd["counstrutturasub"].ToString().Trim());
                        }
                        conn.Close();
                        if (vcounstrutturasub > 0)
                        {
                            Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.dialog_ok('BTcondostrudel3');</script>"));
                            vpass = false;
                        }
                    }

                    if (vpass)
                    {
                        cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "condostruttura WHERE (IDcondostruttura  = " + idstruttura + ")", conn);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TBMcondostruttura_refresh(); top.Divoscure(false);</script>"));

                    }

                }

            }

        }
        if (ope == "BTunitadel")
        {
            idunita = Convert.ToInt32("0" + Request.QueryString["idunita"]);
            int vcounrelmovi = 0;
            SqlCommand cmd = new SqlCommand("SELECT COUNT(cnd" + SkinTB + "unita.idunita) AS counrelmovi FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "unitarel ON cnd" + SkinTB + "unita.idunita = cnd" + SkinTB + "unitarel.idunita INNER JOIN cnd" + SkinTB + "unitarel AS unitarel_1 ON cnd" + SkinTB + "unitarel.idsoggetto = unitarel_1.idsoggetto WHERE(cnd" + SkinTB + "unita.idunita = " + idunita + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                vcounrelmovi = Convert.ToInt32(drd["counrelmovi"].ToString().Trim());
            }
            conn.Close();
            if (vcounrelmovi > 0)
            {
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.dialog_ok('BTunitadel');</script>"));
            }
            else
            {
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "unitarel WHERE (idunita = " + idunita + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                cmd = new SqlCommand("DELETE FROM cnd" + SkinTB + "unita WHERE (idunita = " + idunita + ")", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                Header.Controls.Add(new LiteralControl(@"<script type=""text/javascript"">top.TBMDGunita_refresh(); top.Divoscure(false);</script>"));

            }

        }
    }
}