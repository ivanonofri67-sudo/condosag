using System;
using System.Configuration;
using System.Data.SqlClient;


public partial class IFcondoedit : System.Web.UI.Page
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
        
        queryString = "UPDATE cnd" + SkinTB + "condominio SET condonome = @Mypara1, condoindi = @Mypara2, condocap = @Mypara3, condocitta = @Mypara4, condoprov = @Mypara5, condocf = @Mypara6, IDtipocondo = @Mypara7, condoposiINPS = @Mypara8, condoposiINAIL = @Mypara9, condodatacostitu = @Mypara10, condoluogoass1 = @Mypara11, condoluogoass2 = @Mypara12, condoemail = @Mypara13, condomappa = @Mypara14, condostusetescl = @Mypara15, condostusetspcon = @Mypara16, condonote = @Mypara17 WHERE  (IDcondominio = " + Request.QueryString["idcondominio"] + ")";
        SqlCommand comandoSQL = new SqlCommand(queryString, conn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", Request.QueryString["condonome"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara2", Request.QueryString["condoindi"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara3", Request.QueryString["condocap"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara4", Request.QueryString["condocitta"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara5", Request.QueryString["condoprov"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara6", Request.QueryString["condocf"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara7", Convert.ToInt32(Request.QueryString["IDtipocondo"]));
        comandoSQL.Parameters.AddWithValue("@Mypara8", Request.QueryString["condoposiINPS"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara9", Request.QueryString["condoposiINAIL"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara10", Convert.ToDateTime(Request.QueryString["condodatacostitu"].Trim()));
        comandoSQL.Parameters.AddWithValue("@Mypara11", Request.QueryString["condoluogoass1"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara12", Request.QueryString["condoluogoass2"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara13", Request.QueryString["condoemail"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara14", Request.QueryString["condomappa"].Trim().Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara15", Convert.ToBoolean(Request.QueryString["condostusetescl"]));
        comandoSQL.Parameters.AddWithValue("@Mypara16", Convert.ToBoolean(Request.QueryString["condostusetspcon"]));
        //comandoSQL.Parameters.AddWithValue("@Mypara17", TXIDpolizzaass.Text.Replace("'", "''"));
        //comandoSQL.Parameters.AddWithValue("@Mypara18", TXIDincarichi.Text.Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara17", Request.QueryString["condonote"].Trim().Replace("'", "''"));
        conn.Open();
        comandoSQL.ExecuteNonQuery();
        conn.Close();
        Response.Redirect("IFredirect.aspx");
        
    }
}