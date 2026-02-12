<%@ WebHandler Language="C#" Class="Ajaxautoesercizio" %>

using System;
using System.Web;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

using System.Collections;

using System.Globalization;

public class Ajaxautoesercizio : IHttpHandler {
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int idesercizio;
    public string vDPcondoeserciini;
    public string vDPcondoesercifin;
    public bool esechiu;
    public string vDPcondoeserciiniBK;


    public void ProcessRequest (HttpContext context) {
        context.Response.ContentType = "text/plain";
        if (context.Request.Cookies["SAGcookCondoConn"] != null)
        {
            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[("" + context.Server.HtmlEncode(context.Request.Cookies["SAGcookCondoConn"].Value)).Trim()].ConnectionString);
            SkinTB = ("" + context.Server.HtmlEncode(context.Request.Cookies["SAGcookCondoSkinTB"].Value)).Trim();
        }
        else
        {
            context.Response.Redirect("Login.aspx");
        }
        idcondominio = Convert.ToInt32("0" + context.Request.QueryString["idcondominio"]);
        idesercizio = Convert.ToInt32("0" + context.Request.QueryString["idesercizio"]);
        vDPcondoeserciini = context.Request.QueryString["vDPcondoeserciini"];
        vDPcondoesercifin = context.Request.QueryString["vDPcondoesercifin"];
        vDPcondoeserciiniBK= context.Request.QueryString["vDPcondoeserciiniBK"];
        esechiu= Convert.ToBoolean(context.Request.QueryString["esechiu"]);
        //context.Response.Write("Hello World");
        try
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
            if (maxdatachiu > Convert.ToDateTime(vDPcondoeserciini) || (esechiu && Convert.ToDateTime(vDPcondoeserciini) >= Convert.ToDateTime(vDPcondoesercifin)))
            {
                context.Response.Write("BTsalvaese1");
                //LBDPcondoeserciini2.Attributes.Add("style", "display:block;");
                //LBDPcondoeserciini.Attributes.Add("style", "display:none;");

                //DPcondoeserciini.Text = Convert.ToDateTime(vDPcondoeserciiniBK).ToShortDateString();

            }
            else
            {
                SqlCommand comandoSQL = new SqlCommand("UPDATE cnd" + SkinTB + "esercizio SET esedataape = @Mypara1 WHERE  (idesercizio = " + idesercizio + ")", conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToDateTime(vDPcondoeserciini));
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                ////TVcondominio_bind();
                //vDPcondoeserciiniBK = Convert.ToDateTime(vDPcondoeserciini);
            }

            if (Convert.ToDateTime(vDPcondoesercifin) > Convert.ToDateTime(vDPcondoeserciini))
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
                if (maxdataape >= Convert.ToDateTime(vDPcondoesercifin))
                {
                    SqlCommand comandoSQL = new SqlCommand("UPDATE cnd" + SkinTB + "esercizio SET esedatachiu = @Mypara1 WHERE  (idesercizio = " + idesercizio + ")", conn);
                    comandoSQL.Parameters.AddWithValue("@Mypara1", Convert.ToDateTime(vDPcondoesercifin));
                    conn.Open();
                    comandoSQL.ExecuteNonQuery();
                    conn.Close();
                    ////TVcondominio_bind();
                    //vDPcondoesercifinBK = Convert.ToDateTime(vDPcondoesercifin);
                }
                else
                {
                    //LBDPcondoesercifin2.Attributes.Add("style", "display:block;");
                    //LBDPcondoesercifin.Attributes.Add("style", "display:none;");

                    //DPcondoesercifin.Text = vDPcondoesercifinBK.ToShortDateString();

                }
            }




        }
        catch (Exception ac)
        {

        }
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}