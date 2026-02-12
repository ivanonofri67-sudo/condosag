using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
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

public partial class opzioniute : System.Web.UI.Page
{
    public SqlConnection SAGconn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public int idutenti;
    public string userid;
    public string SkinTB;
    protected void Page_Load(object sender, EventArgs e)
    {
        string queryString;
        SqlCommand cmd;
        SqlDataReader drd;
        if (Request.Cookies["SAGcookuserid"] != null)
        {
            userid = Server.HtmlEncode(Request.Cookies["SAGcookuserid"].Value);
            //userid = ("" + Server.HtmlEncode(Response.Cookies["SAGcookuserid"].Value).Trim());
            SkinTB = ("" + Server.HtmlEncode(Request.Cookies["SAGcookCondoSkinTB"].Value)).Trim();
        }
        else
        {
            Response.Redirect("Login.aspx");
        }
        //ClientScript.RegisterStartupScript(this.GetType(), "xxx", "alert('" + SkinTB + "');", true);
        string filelogo = @"image/LO_id" + SkinTB + ".jpg";
        if (!File.Exists(filelogo))
        {
            filelogo = @"image/LO_idND.jpg";
        }
        myUploadedImg.Attributes.Add("src", filelogo);
        queryString = "SELECT idutenti, Loguserid, Logpassword, LogCondoSkinTB, LogCondoRole, Logdatareg, Logemail, LogCondoblocco, LogCondoConn FROM SAGLogutenti WHERE (Loguserid = '" + Request.Cookies["SAGcookuserid"].Value.Trim() + "') ";
        cmd = new SqlCommand(queryString, SAGconn);
        SAGconn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            idutenti = Convert.ToInt32(drd["idutenti"].ToString());
            TXLoguserid.Text = drd["Loguserid"].ToString().Trim();
            TXLogpassword.Text = drd["Logpassword"].ToString().Trim();
            LbLogdatareg.Text = Convert.ToDateTime(drd["Logdatareg"]).ToShortDateString();
            TXLogemail.Text = drd["Logemail"].ToString().Trim();
            //CBLogCondoConn.SelectedValue = drd["LogCondoConn"].ToString().Trim();
            //CBLogCondoSkinTB.SelectedValue = drd["LogCondoSkinTB"].ToString().Trim();
            //TXLogCondoRole.Text = drd["LogCondoRole"].ToString().Trim();
            //CHLogCondoblocco.Checked = Convert.ToBoolean(drd["LogCondoblocco"]);

        }
        SAGconn.Close();
    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        string queryString = "";
        if (idutenti > 0)
        {
            queryString = "UPDATE SAGLogutenti SET Loguserid = @Mypara1, Logpassword = @Mypara2, Logemail = @Mypara3 WHERE (idutenti = " + idutenti + ")";
        
            SqlCommand comandoSQL = new SqlCommand(queryString, SAGconn);
            comandoSQL.Parameters.AddWithValue("@Mypara1", TXLoguserid.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara2", TXLogpassword.Text.Replace("'", "''"));
            comandoSQL.Parameters.AddWithValue("@Mypara3", TXLogemail.Text.Replace("'", "''"));
            SAGconn.Open();
            comandoSQL.ExecuteNonQuery();
            SAGconn.Close();
        }
        //ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);


    }
}