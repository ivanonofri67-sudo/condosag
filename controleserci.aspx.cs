using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Globalization;

public partial class controleserci : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";

    public string ope;
    public int idcondominio;
    public int idesercizio;
    public bool esechiu;
    public string DPcondoeserciini;
    public string DPcondoesercifin;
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
        idesercizio = Convert.ToInt32("0" + Request.QueryString["idesercizio"]);
        esechiu = Convert.ToBoolean(Request.QueryString["esechiu"]);
        DPcondoeserciini = ("" + Request.QueryString["DPcondoeserciini"]).Trim();
        DPcondoesercifin = ("" + Request.QueryString["DPcondoesercifin"]).Trim();
        if (ope == "BTsalvaese")
        {
            DateTime maxdatachiu = Convert.ToDateTime("01/01/1900");
            SqlCommand cmd = new SqlCommand("SELECT MAX(esedatachiu) AS maxdatachiu FROM cnd" + SkinTB + "esercizio WHERE (idcondominio = " + idcondominio + ") AND (idesercizio <> " + idesercizio + ")", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                if (!string.IsNullOrEmpty(drd["maxdatachiu"].ToString().Trim()))
                {
                    maxdatachiu = Convert.ToDateTime(drd["maxdatachiu"].ToString().Trim());
                }
                else
                {
                    maxdatachiu = Convert.ToDateTime("01/01/1900");
                }
            }
            conn.Close();
            if (maxdatachiu > Convert.ToDateTime(DPcondoeserciini) || (esechiu && Convert.ToDateTime(DPcondoeserciini) >= Convert.ToDateTime(DPcondoesercifin)))
            {
                //LBDPcondoeserciini2.Attributes.Add("style", "display:block;");
                //LBDPcondoeserciini.Attributes.Add("style", "display:none;");
                //DPcondoeserciini.Text = Convert.ToDateTime(vDPcondoeserciiniBK).ToShortDateString();
                ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.esercizio_return('1');", true);
            }
            else
            {
                SqlCommand comandoSQL = new SqlCommand("UPDATE cnd" + SkinTB + "esercizio SET esedataape = @Mypara1 WHERE  (idesercizio = " + idesercizio + ")", conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToDateTime(DPcondoeserciini));
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='./';", true);
                //TVcondominio_bind();
                //vDPcondoeserciiniBK = Convert.ToDateTime(DPcondoeserciini);
            }
            if (Convert.ToDateTime(DPcondoesercifin) > Convert.ToDateTime(DPcondoeserciini))
            {
                DateTime maxdataape = Convert.ToDateTime("01/01/1900");
                cmd = new SqlCommand("SELECT MAX(esedataape) AS maxdataape FROM cnd" + SkinTB + "esercizio WHERE (idcondominio = " + idcondominio + ") AND (idesercizio <> " + idesercizio + ")", conn);
                conn.Open();
                drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    if (!string.IsNullOrEmpty(drd["maxdataape"].ToString().Trim()))
                    {
                        maxdataape = Convert.ToDateTime(drd["maxdataape"].ToString().Trim());
                    }
                    else
                    {
                        maxdataape = Convert.ToDateTime("01/01/1900");
                    }
                }
                conn.Close();
                if (maxdataape >= Convert.ToDateTime(DPcondoesercifin))
                {
                    SqlCommand comandoSQL = new SqlCommand("UPDATE cnd" + SkinTB + "esercizio SET esedatachiu = @Mypara1 WHERE  (idesercizio = " + idesercizio + ")", conn);
                    comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToDateTime(DPcondoesercifin));
                    conn.Open();
                    comandoSQL.ExecuteNonQuery();
                    conn.Close();
                    //TVcondominio_bind();
                    //vDPcondoesercifinBK = Convert.ToDateTime(DPcondoesercifin);
                    ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='./';", true);
                }
                else
                {
                    //LBDPcondoesercifin2.Attributes.Add("style", "display:block;");
                    //LBDPcondoesercifin.Attributes.Add("style", "display:none;");
                    //DPcondoesercifin.Text = vDPcondoesercifinBK.ToShortDateString();
                    ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.esercizio_return('2');", true);
                }
            }
        };
        if (ope == "BTesechiudi")
        {
            SqlCommand comandoSQL = new SqlCommand("UPDATE cnd" + SkinTB + "esercizio SET esedatachiu = @Mypara1, esechiu = @Mypara2 WHERE (idesercizio = " + idesercizio + ")", conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", DateTime.Now);
            comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToBoolean(true));
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            //DPcondoesercifin.Text = DateTime.Now.ToShortDateString();
            //esechiu = true;
            //LBesechiuno.Visible = false;
            //LBesechiusi.Visible = true;
            //DPcondoesercifin.Visible = true;
            //LBDPcondoesercifin.Visible = true;
            //BTesechiudi.Visible = false;
            //BTeseapri.Visible = true;
            //TVcondominio_bind();
            //condoeseci_bind();
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='./';", true);

        }
        if (ope == "BTeseapri")
        {
            bool xxpass = true;
            int xxidesercizio = 0;
            SqlCommand cmd = new SqlCommand("SELECT idesercizio FROM cnd" + SkinTB + "esercizio WHERE (idcondominio = " + idcondominio + ") AND (esechiu = 0)", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                xxidesercizio = Convert.ToInt32(drd["idesercizio"].ToString().Trim());
            }
            conn.Close();
            if (xxidesercizio > 0)
            {

                SqlCommand comandoSQL = new SqlCommand("DELETE FROM cnd" + SkinTB + "esercizio WHERE  (idesercizio = " + xxidesercizio + ")", conn);
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                xxpass = true;

            }
            if (xxpass)
            {
                SqlCommand comandoSQL = new SqlCommand("UPDATE cnd" + SkinTB + "esercizio SET esedatachiu = @Mypara1, esechiu = @Mypara2 WHERE (idesercizio = " + idesercizio + ")", conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToDateTime("01/01/1900"));
                comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToBoolean(false));
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                //DPcondoesercifin.Text = Convert.ToDateTime("01/01/1900").ToShortDateString();
                //esechiu = false;
                //LBesechiuno.Visible = true;
                //LBesechiusi.Visible = false;
                //DPcondoesercifin.Visible = false;
                //LBDPcondoesercifin.Visible = false;
                //BTesechiudi.Visible = true;
                //BTeseapri.Visible = false;
                //TVcondominio_bind();
                //condoeseci_bind();
            }
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='./';", true);
        }
        if (ope == "BTcondoesercinew")
        {
            SqlCommand comandoSQL = new SqlCommand("UPDATE cnd" + SkinTB + "esercizio SET esedatachiu = @Mypara1, esechiu = @Mypara2 WHERE (idesercizio = " + idesercizio + ")", conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", DateTime.Now);
            comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToBoolean(true));
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();

            comandoSQL = new SqlCommand("INSERT INTO cnd" + SkinTB + "esercizio (idcondominio, esedataape, esedatachiu, esechiu, esedescri) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5)", conn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", idcondominio);
            comandoSQL.Parameters.AddWithValue("@Mypara2", DateTime.Now);
            comandoSQL.Parameters.AddWithValue("@Mypara3", Convert.ToDateTime("01/01/1900"));
            comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToBoolean(false));
            comandoSQL.Parameters.AddWithValue("@Mypara5", "");
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            SqlCommand cmd = new SqlCommand("SELECT MAX(idesercizio) as mmax FROM cnd" + SkinTB + "esercizio ", conn);
            conn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                idesercizio = Convert.ToInt32("0" + drd["mmax"].ToString().Trim());
            }
            conn.Close();
            //DPcondoesercifin.Text = Convert.ToDateTime("01/01/1900").ToShortDateString();
            //DPcondoeserciini.Text = DateTime.Now.ToShortDateString();
            //esechiu = false;
            //LBesechiuno.Visible = true;
            //LBesechiusi.Visible = false;
            //DPcondoesercifin.Visible = false;
            //LBDPcondoesercifin.Visible = false;
            //BTesechiudi.Visible = true;
            //BTeseapri.Visible = false;
            //TVcondominio_bind();
            //condoeseci_bind();
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "top.location.href='./';", true);
        }
    }
}