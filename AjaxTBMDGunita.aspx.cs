using System;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;


public partial class AjaxTBMDGunita : System.Web.UI.Page
{
    //public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    public SqlConnection conn;
    public string SkinTB = "";
    public int idcondominio;
    public int vDGunitaSel;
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
        idcondominio = Convert.ToInt32("0" + Request.QueryString["idcondominio"]);
        vDGunitaSel = Convert.ToInt32("0" + Request.QueryString["vDGunitaSel"]);
        DGunita_bind();
        ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#7or" + vDGunitaSel.ToString() + "').addClass('gridaavsel');", true);

    }
    protected void DGunita_bind()
    {
        string queryString = "";
        queryString = "SELECT cnd" + SkinTB + "unita.idunita, cnd" + SkinTB + "unitatipo.unitadescri, derivedtbl_1.soggettidenome AS AltroSoggetto, derivedtbl_2.soggettidenome AS Conduttore, derivedtbl_3.soggettidenome AS Proprietario, derivedtbl_4.soggettidenome AS Usufruttuario, cnd" + SkinTB + "condostruttura.condostrucodpala, cnd" + SkinTB + "condostruttura.condostrucodscala, cnd" + SkinTB + "unita.unitasubalte, cnd" + SkinTB + "unita.unitasubalteex, cnd" + SkinTB + "unita.unitainterno, cnd" + SkinTB + "unita.unitainternoex, cnd" + SkinTB + "unita.unitapiano, cnd" + SkinTB + "unita.unitamillecondo, cnd" + SkinTB + "unita.unitamilleasce, cnd" + SkinTB + "unita.unitanote, cnd" + SkinTB + "daticatasto.catacomunecod, cnd" + SkinTB + "daticatasto.catatipo, cnd" + SkinTB + "daticatasto.cataparte, cnd" + SkinTB + "condostruttura.IDcondominio FROM cnd" + SkinTB + "unita INNER JOIN cnd" + SkinTB + "condostruttura ON cnd" + SkinTB + "unita.idcondostruttura = cnd" + SkinTB + "condostruttura.IDcondostruttura LEFT OUTER JOIN cnd" + SkinTB + "daticatasto ON cnd" + SkinTB + "unita.iddaticatasto = cnd" + SkinTB + "daticatasto.IDdaticatasto LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT unitarel_3.idunita, soggetti_3.soggettidenome FROM cnd" + SkinTB + "unitarel AS unitarel_3 LEFT OUTER JOIN cnd" + SkinTB + "soggetti AS soggetti_3 ON unitarel_3.idsoggetto = soggetti_3.idsoggetti WHERE (unitarel_3.unitareltipo = 3) AND (unitarel_3.unitarelal < '05/01/1901')) AS derivedtbl_4 ON cnd" + SkinTB + "unita.idunita = derivedtbl_4.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT unitarel_2.idunita, soggetti_2.soggettidenome FROM cnd" + SkinTB + "unitarel AS unitarel_2 LEFT OUTER JOIN cnd" + SkinTB + "soggetti AS soggetti_2 ON unitarel_2.idsoggetto = soggetti_2.idsoggetti WHERE (unitarel_2.unitareltipo = 1) AND (unitarel_2.unitarelal < '05/01/1901')) AS derivedtbl_3 ON cnd" + SkinTB + "unita.idunita = derivedtbl_3.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT unitarel_1.idunita, soggetti_1.soggettidenome FROM cnd" + SkinTB + "unitarel AS unitarel_1 LEFT OUTER JOIN cnd" + SkinTB + "soggetti AS soggetti_1 ON unitarel_1.idsoggetto = soggetti_1.idsoggetti WHERE (unitarel_1.unitareltipo = 2) AND (unitarel_1.unitarelal < '05/01/1901')) AS derivedtbl_2 ON cnd" + SkinTB + "unita.idunita = derivedtbl_2.idunita LEFT OUTER JOIN ";
        queryString = queryString + "(SELECT cnd" + SkinTB + "unitarel.idunita, cnd" + SkinTB + "soggetti.soggettidenome FROM cnd" + SkinTB + "unitarel LEFT OUTER JOIN cnd" + SkinTB + "soggetti ON cnd" + SkinTB + "unitarel.idsoggetto = cnd" + SkinTB + "soggetti.idsoggetti WHERE (cnd" + SkinTB + "unitarel.unitareltipo = 4) AND (cnd" + SkinTB + "unitarel.unitarelal < '05/01/1901')) AS derivedtbl_1 ON cnd" + SkinTB + "unita.idunita = derivedtbl_1.idunita LEFT OUTER JOIN cnd" + SkinTB + "unitatipo ON cnd" + SkinTB + "unita.idunitatipo = cnd" + SkinTB + "unitatipo.idunitatipo WHERE (cnd" + SkinTB + "condostruttura.IDcondominio = " + idcondominio + ") ORDER BY condostrucodpala, condostrucodscala, unitasubalte";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGunita.DataSource = drd;
        DGunita.DataBind();


        if (!drd.HasRows)
        {
            //BTunitaedit.Visible = false;
            BTunitadel.Visible = false;
            ClientScript.RegisterStartupScript(this.GetType(), "xxx", "$('#esclunita').css('display','block');", true);

        }
        else
        {
            //BTunitaedit.Visible = true;
            BTunitadel.Visible = true;
        }
        conn.Close();

    }
    protected void DGunita_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGunita1")).Text = DataBinder.Eval(e.Item.DataItem, "condostrucodpala").ToString().Trim() + "/" + DataBinder.Eval(e.Item.DataItem, "condostrucodscala").ToString().Trim() + DataBinder.Eval(e.Item.DataItem, "unitasubalte").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita2")).Text = DataBinder.Eval(e.Item.DataItem, "unitadescri").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita3")).Text = DataBinder.Eval(e.Item.DataItem, "Proprietario").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita4")).Text = DataBinder.Eval(e.Item.DataItem, "Conduttore").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita5")).Text = DataBinder.Eval(e.Item.DataItem, "Usufruttuario").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita6")).Text = DataBinder.Eval(e.Item.DataItem, "AltroSoggetto").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita7")).Text = DataBinder.Eval(e.Item.DataItem, "unitainterno").ToString().Trim() + "-" + DataBinder.Eval(e.Item.DataItem, "unitainternoex").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita8")).Text = DataBinder.Eval(e.Item.DataItem, "unitapiano").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita9")).Text = "Codice comune catastale " + DataBinder.Eval(e.Item.DataItem, "catacomunecod").ToString().Trim() + "Tipo Unità " + DataBinder.Eval(e.Item.DataItem, "catatipo").ToString().Trim() + "Sez. " + DataBinder.Eval(e.Item.DataItem, "cataparte").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita10")).Text = (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "unitamillecondo"))/10).ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita11")).Text = (Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "unitamilleasce")) / 10).ToString().Trim();
            ((Label)e.Item.FindControl("LbDGunita12")).Text = DataBinder.Eval(e.Item.DataItem, "unitanote").ToString().Trim();
        }
    }
}