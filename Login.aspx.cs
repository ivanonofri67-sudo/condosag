
using System;
using System.Configuration;
using System.Data.SqlClient;


public partial class Accesso_Login : System.Web.UI.Page
{
    public SqlConnection SAGconn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["logout"]=="y")
        {
            Response.Cookies["SAGcookuserid"].Value = "";
            Response.Cookies["SAGcookmyguid"].Value = "";
            Response.Cookies["SAGcookCondoConn"].Value = "";
            Response.Cookies["SAGcookCondoSkinTB"].Value = "";
            Response.Cookies["SAGcookCondoRole"].Value = "";
            Response.Cookies["SAGcookidcondominio"].Value = "";
            Response.Cookies["SAGcookidesercizio"].Value = "";
            Response.Cookies["SAGcookcondominio"].Value = "";
            Response.Redirect("Login");
        }
        bool xpass = true;
        string queryString = "SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'SAGLogutenti'; ";
        SqlCommand cmd = new SqlCommand(queryString, SAGconn);
        SAGconn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            xpass = false;
        }
        SAGconn.Close();
        if (xpass)
        {
            queryString = "CREATE TABLE [dbo].[SAGLogutenti] ( [idutenti] INT IDENTITY (1, 1) NOT NULL, [Loguserid] NCHAR(128) DEFAULT('') NULL, [Logpassword] NCHAR(50)  DEFAULT('') NULL, [Logdatareg] DATETIME DEFAULT('') NULL, [Logemail] NCHAR(256) DEFAULT('') NULL, [LogCondoblocco] BIT DEFAULT((0)) NULL, [LogCondoGUID]   NCHAR(50)  DEFAULT('') NULL, [LogCondoConn]   NCHAR(100) DEFAULT('') NULL, [LogCondoSkinTB] INT DEFAULT((0)) NULL, [LogCondoRole] INT DEFAULT((0)) NULL, PRIMARY KEY CLUSTERED([idutenti] ASC));";
            cmd = new SqlCommand(queryString, SAGconn);
            SAGconn.Open();
            cmd.ExecuteNonQuery();
            SAGconn.Close();
            queryString = "CREATE TABLE [dbo].[SAGLogutelogin] ( [idutentilog]  INT IDENTITY (1, 1) NOT NULL, [idutenti] INT DEFAULT ((0)) NULL, [LogDatalogin] DATETIME DEFAULT('') NULL,PRIMARY KEY CLUSTERED([idutentilog] ASC)); ";
            cmd = new SqlCommand(queryString, SAGconn);
            SAGconn.Open();
            cmd.ExecuteNonQuery();
            SAGconn.Close();
            queryString = "INSERT INTO SAGLogutenti ( Loguserid, Logpassword, Logdatareg, LogCondoRole, LogCondoConn) VALUES ('admin', 'admin', @Mypara1, 100,'DefaultConnection')";
            cmd = new SqlCommand(queryString, SAGconn);
            cmd.Parameters.AddWithValue("@Mypara1", DateTime.Now);
            SAGconn.Open();
            cmd.ExecuteNonQuery();
            SAGconn.Close();
        }
        xpass = true;
        queryString = "SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'cndskintb'; ";
        cmd = new SqlCommand(queryString, SAGconn);
        SAGconn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            xpass = false;
        }
        SAGconn.Close();
        if (xpass)
        {
            queryString = "CREATE TABLE [dbo].[cndskintb] ([idcndskintb] INT IDENTITY (1, 1) NOT NULL,[cndtitolo] NCHAR(100) DEFAULT('') NULL, [cnddatacreazione] DATETIME DEFAULT('') NULL, PRIMARY KEY CLUSTERED([idcndskintb] ASC));";
            cmd = new SqlCommand(queryString, SAGconn);
            SAGconn.Open();
            cmd.ExecuteNonQuery();
            SAGconn.Close();
        }
    }
    protected void LogIn(object sender, EventArgs e)
    {
        if (IsValid)
        {

            int idutenti = 0;
            string myGuid = "";
            errorutente.Visible = false;
            errorpassword.Visible = false;
            Response.Cookies["SAGcookuserid"].Value = "";
            Response.Cookies["SAGcookmyguid"].Value = "";
            Response.Cookies["SAGcookCondoConn"].Value = "";
            Response.Cookies["SAGcookCondoSkinTB"].Value = "";
            Response.Cookies["SAGcookCondoRole"].Value = "" ;
            Response.Cookies["SAGcookidcondominio"].Value = "";
            Response.Cookies["SAGcookidesercizio"].Value = "";
            Response.Cookies["SAGcookcondominio"].Value = "";

            // Validate the user password
            string queryString = "SELECT idutenti, Logpassword, Logdatareg, Logemail, LogCondoblocco, LogCondoGUID, LogCondoConn, LogCondoSkinTB, LogCondoRole FROM SAGLogutenti WHERE (Loguserid = '" + CondoSagUserName.Text.Trim() + "')";
            SqlCommand cmd = new SqlCommand(queryString, SAGconn);
            SAGconn.Open();
            SqlDataReader drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                if (drd["Logpassword"].ToString().Trim()== CondoSagPassword.Text.Trim())
                {
                    idutenti = Convert.ToInt32("0" + drd["idutenti"].ToString().Trim());
                    myGuid = Guid.NewGuid().ToString();
                    Response.Cookies["SAGcookuserid"].Value = CondoSagUserName.Text.Trim();
                    Response.Cookies["SAGcookmyguid"].Value = myGuid;
                    Response.Cookies["SAGcookCondoConn"].Value = drd["LogCondoConn"].ToString().Trim();
                    Response.Cookies["SAGcookCondoSkinTB"].Value = drd["LogCondoSkinTB"].ToString().Trim();
                    Response.Cookies["SAGcookCondoRole"].Value = drd["LogCondoRole"].ToString().Trim();
                }
                else
                {
                    
                    errorpassword.Visible = true;
                }

            }
            SAGconn.Close();
            if(idutenti==0)
            {
                errorutente.Visible = true;
            }
            else
            {
                Login_GUIDnew(myGuid, idutenti);
                Response.Redirect("Default.aspx");
            }


        }
    }
    protected void Login_GUIDnew(string myGUID, int idutenti)
    {
        SqlCommand comandoSQL = new SqlCommand("UPDATE SAGLogutenti SET LogCondoGUID = @Mypara1 WHERE (idutenti = " + idutenti + ")", SAGconn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", myGUID);
        SAGconn.Open();
        comandoSQL.ExecuteNonQuery();
        SAGconn.Close();
        comandoSQL = new SqlCommand("INSERT INTO SAGLogutelogin (idutenti, LogDatalogin) VALUES (@Mypara1, @Mypara2)", SAGconn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", idutenti);
        comandoSQL.Parameters.AddWithValue("@Mypara2", DateTime.Now);
        SAGconn.Open();
        comandoSQL.ExecuteNonQuery();
        SAGconn.Close();

    }


}