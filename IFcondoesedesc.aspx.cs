using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class IFcondoesedesc : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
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
        string queryString = "";
        SqlCommand comandoSQL;
        queryString = "UPDATE cnd" + SkinTB + "esercizio SET esedescri = @Mypara1 WHERE  (idesercizio = " + Request.QueryString["idesercizio"] + ")";
        comandoSQL = new SqlCommand(queryString, conn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", Request.QueryString["esedescri"].Trim().Replace("'", "''"));
        conn.Open();
        comandoSQL.ExecuteNonQuery();
        conn.Close();
        Response.Redirect("IFredirect.aspx");
    }
}