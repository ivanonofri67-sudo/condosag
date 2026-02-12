using System;
using System.Configuration;
using System.Data.SqlClient;


public partial class IFcondonewcondo : System.Web.UI.Page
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
        if (IsPostBack)
        {
            bool xxxpass = true;
            if (TXcondonome.Text.Trim() == "") { xxxpass = false; LBcondonome.Attributes.Add("style", "display:none;");  LBcondonome2.Attributes.Add("style", "display:block;"); }
            if (xxxpass)
            {
                int vidcondominio = 0;
                SqlCommand comandoSQL = new SqlCommand("INSERT INTO cnd" + SkinTB + "condominio (condonome) VALUES (@Mypara1)", conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", TXcondonome.Text.Trim().Replace("'", "''"));
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                SqlCommand cmd = new SqlCommand("SELECT MAX(idcondominio) as mmax FROM cnd" + SkinTB + "condominio ", conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    vidcondominio = Convert.ToInt32("0" + drd["mmax"].ToString().Trim());
                }
                conn.Close();
                comandoSQL = new SqlCommand("INSERT INTO cnd" + SkinTB + "esercizio (idcondominio, esedataape, esedatachiu, esechiu, esedescri) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5)", conn);
                comandoSQL.Parameters.AddWithValue("@Mypara1", vidcondominio);
                comandoSQL.Parameters.AddWithValue("@Mypara2", Convert.ToDateTime(DPesedataape.Text));
                comandoSQL.Parameters.AddWithValue("@Mypara3", Convert.ToDateTime("01/01/1900"));
                comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToBoolean(false));
                comandoSQL.Parameters.AddWithValue("@Mypara5", "");
                conn.Open();
                comandoSQL.ExecuteNonQuery();
                conn.Close();
                ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);
                
            }
        }
        else
        {
            DPesedataape.Text = DateTime.Now.ToShortDateString();
            TXcondonome.Text = "";
        }
    }
}