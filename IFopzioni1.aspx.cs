using System;
using System.Configuration;
using System.Collections;
using System.Web.UI;
using System.Data.SqlClient;


public partial class IFopzioni1 : System.Web.UI.Page
{
    public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public int idutenti;

    protected String PostBackStr;

    protected void Page_Load(object sender, EventArgs e)
    {
        PostBackStr = Page.ClientScript.GetPostBackEventReference(this, "MyCustomArgument");
        idutenti = Convert.ToInt32(Request.QueryString["idutenti"]);

        string queryString = "";
        if (IsPostBack)
        {


        }
        else
        {
            CBLogCondoConn_bind();
            CBLogCondoSkinTB_bind();
            if (idutenti == 0)
            {
                LBtitolo.Style.Add("color", "#0000FF");
                LBtitolo.Style.Add("background-color", "#ff0000");
                LBtitolo.InnerHtml = "Inserimento nuovo utente :";
                
                TXLoguserid.Text = "";
                TXLogpassword.Text = "";
                LbLogdatareg.Text = DateTime.Now.ToShortDateString();
                TXLogemail.Text = "";
                CBLogCondoConn.SelectedValue = "DefaultConnection";
                CBLogCondoSkinTB.SelectedValue = "0";
                TXLogCondoRole.Text = "1";
                CHLogCondoblocco.Checked = false;

            }
            else
            {
                LBtitolo.Style.Add("background-color", "#00ff21");
                LBtitolo.InnerHtml = "Modifica dati utente ID :" + idutenti;
                queryString = "SELECT idutenti, Loguserid, Logpassword, LogCondoSkinTB, LogCondoRole, Logdatareg, Logemail, LogCondoblocco, LogCondoConn FROM SAGLogutenti WHERE (idutenti = " + idutenti + ") ";
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                SqlDataReader drd = cmd.ExecuteReader();
                while (drd.Read())
                {
                    TXLoguserid.Text = drd["Loguserid"].ToString().Trim();
                    TXLogpassword.Text = drd["Logpassword"].ToString().Trim();
                    LbLogdatareg.Text = Convert.ToDateTime(drd["Logdatareg"]).ToShortDateString();
                    TXLogemail.Text = drd["Logemail"].ToString().Trim();
                    CBLogCondoConn.SelectedValue = drd["LogCondoConn"].ToString().Trim();
                    CBLogCondoSkinTB.SelectedValue = drd["LogCondoSkinTB"].ToString().Trim();
                    TXLogCondoRole.Text = drd["LogCondoRole"].ToString().Trim();
                    CHLogCondoblocco.Checked = Convert.ToBoolean(drd["LogCondoblocco"]);

                }
                conn.Close();
            }
        }
    }
    protected void SubmitBtn_Click(object sender, EventArgs e)
    {
        string queryString = "";
        if (idutenti == 0)
        {
            queryString = "INSERT INTO SAGLogutenti ( Loguserid, Logpassword, LogCondoSkinTB, LogCondoRole, Logdatareg, Logemail, LogCondoblocco, LogCondoConn) VALUES (@Mypara1, @Mypara2, @Mypara3, @Mypara4, @Mypara5, @Mypara6, @Mypara7, @Mypara8)";
        }
        else
        {
            queryString = "UPDATE SAGLogutenti SET Loguserid = @Mypara1, Logpassword = @Mypara2, LogCondoSkinTB = @Mypara3, LogCondoRole = @Mypara4, Logdatareg = @Mypara5, Logemail = @Mypara6, LogCondoblocco = @Mypara7, LogCondoConn = @Mypara8 WHERE (idutenti = " + idutenti + ")";
        }
        SqlCommand comandoSQL = new SqlCommand(queryString, conn);
        comandoSQL.Parameters.AddWithValue("@Mypara1", TXLoguserid.Text.Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara2", TXLogpassword.Text.Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara3", CBLogCondoSkinTB.SelectedValue);
        comandoSQL.Parameters.AddWithValue("@Mypara4", Convert.ToInt16(TXLogCondoRole.Text));
        comandoSQL.Parameters.AddWithValue("@Mypara5", Convert.ToDateTime(LbLogdatareg.Text));
        comandoSQL.Parameters.AddWithValue("@Mypara6", TXLogemail.Text.Replace("'", "''"));
        comandoSQL.Parameters.AddWithValue("@Mypara7", Convert.ToBoolean(CHLogCondoblocco.Checked));
        comandoSQL.Parameters.AddWithValue("@Mypara8", CBLogCondoConn.SelectedValue);


        conn.Open();
        comandoSQL.ExecuteNonQuery();
        conn.Close();
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "window.parent.$('#dialog').dialog('close');", true);


    }
    private void CBLogCondoConn_bind()
    {
        CBLogCondoConn.DataSource = null;
        ArrayList CBcondotipoxx = new ArrayList();
        CBcondotipoxx.Add(new IDlistbox("DefaultConnection", "DefaultConnection"));
        CBLogCondoConn.DataSource = CBcondotipoxx;
        CBLogCondoConn.DataBind();
    }
    private void CBLogCondoSkinTB_bind()
    {
        CBLogCondoSkinTB.DataSource = null;

        ArrayList CBcondotipoxx = new ArrayList();
        SqlCommand cmd = new SqlCommand("SELECT  idcndskintb, cndtitolo FROM cndskintb", conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        CBcondotipoxx.Add(new IDlistbox("0", "-- Seleziona"));
        while (drd.Read())
        {
            CBcondotipoxx.Add(new IDlistbox(drd["idcndskintb"].ToString().Trim(), drd["idcndskintb"].ToString().Trim() + ": " + drd["cndtitolo"].ToString().Trim()));
        }
        conn.Close();
        CBLogCondoSkinTB.DataSource = CBcondotipoxx;
        CBLogCondoSkinTB.DataBind();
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