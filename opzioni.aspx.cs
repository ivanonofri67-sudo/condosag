using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;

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
public partial class opzioni : System.Web.UI.Page
{
    public SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        DGarchivi_bind();
        DGutenti_bind();
    }
    protected void DGarchivi_bind()
    {
        string queryString = "SELECT cndskintb.idcndskintb, cndskintb.cndtitolo, SAGLogutenti.idutenti, SAGLogutenti.Loguserid, SAGLogutenti.Logpassword, SAGLogutenti.Logdatareg, SAGLogutenti.Logemail, SAGLogutenti.LogCondoblocco, SAGLogutenti.LogCondoConn, SAGLogutenti.LogCondoRole FROM cndskintb LEFT OUTER JOIN SAGLogutenti ON cndskintb.idcndskintb = SAGLogutenti.LogCondoSkinTB";
        //queryString = "SELECT TABLE_NAME, SUBSTRING(TABLE_NAME, 2, 1) AS TBskin FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE '%condominio' ";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGarchivi.DataSource = drd;
        DGarchivi.DataBind();

        conn.Close();

    }
    protected void DGarchivi_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGarchivi1")).Text = DataBinder.Eval(e.Item.DataItem, "idcndskintb").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGarchivi2")).Text = DataBinder.Eval(e.Item.DataItem, "cndtitolo").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGarchivi3")).Text = DataBinder.Eval(e.Item.DataItem, "idutenti").ToString().Trim();
        }
    }
    protected void DGutenti_bind()
    {
        string queryString = "SELECT idutenti, Loguserid, Logpassword, LogCondoSkinTB, LogCondoRole FROM SAGLogutenti";
        //queryString = "SELECT TABLE_NAME, SUBSTRING(TABLE_NAME, 2, 1) AS TBskin FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE '%condominio' ";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();


        DGutenti.DataSource = drd;
        DGutenti.DataBind();

        conn.Close();

    }
    protected void DGutenti_Bound(Object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            ((Label)e.Item.FindControl("LbDGutenti1")).Text = DataBinder.Eval(e.Item.DataItem, "Loguserid").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGutenti2")).Text = DataBinder.Eval(e.Item.DataItem, "Logpassword").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGutenti3")).Text = DataBinder.Eval(e.Item.DataItem, "LogCondoSkinTB").ToString().Trim();
            ((Label)e.Item.FindControl("LbDGutenti4")).Text = DataBinder.Eval(e.Item.DataItem, "LogCondoRole").ToString().Trim();
        }
    }
    protected void BTnewskinTB_Click(object sender, EventArgs e)
    {
        int newskinTB = 0;
        bool xpass = true;
        string queryString = "SELECT ISNULL(MAX(idcndskintb), 0) AS Mmax FROM cndskintb";
        SqlCommand cmd = new SqlCommand(queryString, conn);
        conn.Open();
        SqlDataReader drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            newskinTB = Convert.ToInt32(drd["Mmax"].ToString()) + 1;
        }
        conn.Close();
        queryString = "SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'cnd" + newskinTB + "condominio'; ";
        cmd = new SqlCommand(queryString, conn);
        conn.Open();
        drd = cmd.ExecuteReader();
        while (drd.Read())
        {
            LBalert.Text = "Tabelle gia create con questa skin ->" + newskinTB;
            xpass = false;
        }
        conn.Close();
        if (xpass)
        {
            cmd = new SqlCommand("INSERT INTO cndskintb (cndtitolo, cnddatacreazione) VALUES (@Mypara1, @Mypara2)", conn);
            cmd.Parameters.AddWithValue("@Mypara1", "");
            cmd.Parameters.AddWithValue("@Mypara2", DateTime.Now);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "SELECT ISNULL(MAX(idcndskintb), 0) AS Mmax FROM cndskintb";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            drd = cmd.ExecuteReader();
            while (drd.Read())
            {
                newskinTB = Convert.ToInt32(drd["Mmax"].ToString());
            }
            conn.Close();
            LBalert.Text = "Creazione ...";
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "condoeserci] ([idcondoeserci]     INT IDENTITY (1, 1) NOT NULL, [idcondominio]      INT DEFAULT ((0)) NULL, [condoeserciini]    DATE        DEFAULT('') NULL, [condoesercifin]    DATE        DEFAULT('') NULL, [condoesercichiuso] BIT         DEFAULT((0)) NULL, [condoesercidescri] NCHAR(100) DEFAULT('') NULL,PRIMARY KEY CLUSTERED([idcondoeserci] ASC)); ";
            SqlCommand comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "condominio] ( [IDcondominio]     INT IDENTITY (1, 1) NOT NULL, [condonome]        NCHAR(100)   DEFAULT('') NULL, [condoindi]        NCHAR(100)   DEFAULT('') NULL, [condocap]         NCHAR(5)     DEFAULT('') NULL, [condocitta]       NCHAR(100)   DEFAULT('') NULL, [condoprov]        NCHAR(2)     DEFAULT('') NULL, [condocf]          NCHAR(16)    DEFAULT('') NULL, [IDtipocondo] INT DEFAULT((0)) NULL, [condoposiINPS]    NCHAR(50)    DEFAULT('') NULL, [condoposiINAIL]   NCHAR(50)    DEFAULT('') NULL, [condodatacostitu] DATE DEFAULT('') NULL, [condoluogoass1]   NCHAR(100)   DEFAULT('') NULL, [condoluogoass2]   NCHAR(100)   DEFAULT('') NULL, [condoemail]       NCHAR(100)   DEFAULT('') NULL, [condomappa]       NCHAR(150)   DEFAULT('') NULL, [condostusetescl] BIT DEFAULT((0)) NULL, [condostusetspcon] BIT DEFAULT((0)) NULL, [condonote]        VARCHAR(MAX) DEFAULT('') NULL, PRIMARY KEY CLUSTERED([IDcondominio] ASC));";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "condostruttura] ( [IDcondostruttura]    INT IDENTITY (1, 1) NOT NULL, [IDcondominio]        INT DEFAULT ((0)) NULL, [IDcondostrutturasub] INT         DEFAULT((0)) NULL, [condostrucodpala]    NCHAR(5)   DEFAULT('') NULL, [condostrucodscala]   NCHAR(5)   DEFAULT('') NULL, [condostruindi]       NCHAR(150) DEFAULT('') NULL, [condostrudescri]     NCHAR(100) DEFAULT('') NULL, [iddaticatasto]       INT         DEFAULT((0)) NULL,PRIMARY KEY CLUSTERED([IDcondostruttura] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "daticatasto] ( [IDdaticatasto]  INT IDENTITY (1, 1) NOT NULL, [idcondominio]   INT DEFAULT ((0)) NULL, [catatipodoma]   SMALLINT      DEFAULT((0)) NULL, [catacomunecod]  NCHAR(50)    DEFAULT('') NULL, [catatipo]       NCHAR(1)     DEFAULT('') NULL, [cataparte]      NCHAR(1)     DEFAULT('') NULL, [catacomune]     NCHAR(100)   DEFAULT('') NULL, [catafoglio]     NCHAR(50)    DEFAULT('') NULL, [cataparticella] NCHAR(50)    DEFAULT('') NULL, [catapartitipo]  NCHAR(1)     DEFAULT('') NULL, [catasubalte]    NCHAR(50)    DEFAULT('') NULL, [catadomdata]    DATE          DEFAULT('') NULL, [catadomnum]     NCHAR(10)    DEFAULT('') NULL, [catadomprov]    NCHAR(2)     DEFAULT('') NULL, [catanote]       VARCHAR(MAX) DEFAULT('') NULL,PRIMARY KEY CLUSTERED([IDdaticatasto] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "esercizio] ( [idesercizio]  INT IDENTITY (1, 1) NOT NULL, [idcondominio] INT DEFAULT ((0)) NULL, [esedataape]   DATE        DEFAULT('') NULL, [esedatachiu]  DATE        DEFAULT('') NULL, [esechiu]      BIT         DEFAULT((0)) NULL, [esedescri]    NCHAR(100) DEFAULT('') NULL,PRIMARY KEY CLUSTERED([idesercizio] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "fondi] ( [idfondi]          INT IDENTITY (1, 1) NOT NULL, [idcondominio]     INT DEFAULT ((0)) NULL, [idrisorsa]        INT        DEFAULT((0)) NULL, [fondidescri]      NCHAR(50) DEFAULT('') NULL, [fondisaldoinizio] MONEY      DEFAULT((0)) NULL,PRIMARY KEY CLUSTERED([idfondi] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "forni] ( [idforni]            INT IDENTITY (1, 1) NOT NULL,    [forniragsoc]        NCHAR(100)    DEFAULT('') NULL,    [idattivita]    INT DEFAULT((0)) NULL,    [forniindi]          NCHAR(100)    DEFAULT('') NULL,    [fornicap]           NCHAR(5)      DEFAULT('') NULL,    [fornicitta]         NCHAR(100)    DEFAULT('') NULL,    [forniprov]          NCHAR(2)      DEFAULT('') NULL,    [fornireferente]     NCHAR(100)    DEFAULT('') NULL,    [idnazioni]    INT DEFAULT((0)) NULL,    [fornicodfis]        NCHAR(16)     DEFAULT('') NULL,    [fornipiva]          NCHAR(13)     DEFAULT('') NULL,    [forniemail]         NCHAR(100)    DEFAULT('') NULL,    [fornipec]           NCHAR(100)    DEFAULT('') NULL,    [fornitel1]          NCHAR(14)     DEFAULT('') NULL,    [fornitel2]          NCHAR(14)     DEFAULT('') NULL,    [fornitel3]          NCHAR(14)     DEFAULT('') NULL,    [fornifax]           NCHAR(14)     DEFAULT('') NULL,    [forniweb]           NCHAR(150)    DEFAULT('') NULL,    [fornipagamento]     NCHAR(150)    DEFAULT('') NULL,    [fornibanca]         NCHAR(150)    DEFAULT('') NULL,    [fornicorrecapito]   NCHAR(100)    DEFAULT('') NULL,    [fornicorindi]       NCHAR(100)    DEFAULT('') NULL,    [fornicorcap]        NCHAR(5)      DEFAULT('') NULL,    [fornicorcitta]      NCHAR(100)    DEFAULT('') NULL,    [fornicorprov]       NCHAR(2)      DEFAULT('') NULL,    [idnazioniling]    INT DEFAULT((0)) NULL,    [idspedizione]    INT DEFAULT((0)) NULL,    [fornirappcognome]   NCHAR(100)    DEFAULT('') NULL,    [fornirappnome]      NCHAR(100)    DEFAULT('') NULL,    [fornirappcittanato] NCHAR(100)    DEFAULT('') NULL,    [fornirappprov]      NCHAR(2)      DEFAULT('') NULL,    [fornirappdatanato]    DATE DEFAULT('') NULL,    [fornirappresindi]   NCHAR(10)     DEFAULT('') NULL,    [forniraprescap]     NCHAR(5)      DEFAULT('') NULL,    [forniraprescitta]   NCHAR(100)    DEFAULT('') NULL,    [fornirapresprov]    NCHAR(2)      DEFAULT('') NULL,    [idnazionerapres]    INT DEFAULT((0)) NULL,    [fornicciaa]         NCHAR(100)    DEFAULT('') NULL,    [forniinail]         NCHAR(100)    DEFAULT('') NULL,    [forniinps]          NCHAR(100)    DEFAULT('') NULL,    [fornialbo]          NCHAR(100)    DEFAULT('') NULL,    [forninote]          NVARCHAR(MAX) DEFAULT('') NULL,    [fornirelmovibase]    INT DEFAULT((0)) NULL,    [fornisogattbase]    INT DEFAULT((99)) NULL,    PRIMARY KEY CLUSTERED([idforni] ASC));";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "forniattivita] (    [idattivita]    INT IDENTITY (1, 1) NOT NULL,    [fornigruppo]   INT DEFAULT ((0)) NULL,    [forniattivita] NCHAR(50) DEFAULT('') NULL,PRIMARY KEY CLUSTERED([idattivita] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "incarichi] (    [IDincarichi]      INT IDENTITY (1, 1) NOT NULL,    [IDsoggetti]       INT DEFAULT ((0)) NULL,    [IDtipoinca]       INT           DEFAULT((0)) NULL,    [incanote]         VARCHAR(MAX) DEFAULT('') NULL,    [Idcondoincarichi] INT           DEFAULT((0)) NULL,PRIMARY KEY CLUSTERED([IDincarichi] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "movimenti] (    [idmovimenti]         INT IDENTITY (1, 1) NOT NULL,    [idcondominio]        INT DEFAULT ((0)) NULL,    [idunita]             INT         DEFAULT((0)) NULL,    [idforni]             INT         DEFAULT((0)) NULL,    [moviorder]           NCHAR(10)  DEFAULT('') NULL,    [movigruppo]          NCHAR(1)   DEFAULT('') NULL,    [moviriparti]         INT         DEFAULT((0)) NULL,    [idattivita]          INT         DEFAULT((0)) NULL,    [movidatacompe]       DATE        DEFAULT('') NULL,    [movidatapaga]        DATE        DEFAULT('') NULL,    [movipagasi]          BIT         DEFAULT((0)) NULL,    [movidatafatt]        DATE        DEFAULT('') NULL,    [movifattsi]          BIT         DEFAULT((0)) NULL,    [movidatascad]        DATE        DEFAULT('') NULL,    [moviimpo]            MONEY       DEFAULT((0)) NULL,    [movidescri]          NCHAR(100) DEFAULT('') NULL,    [movirifpaga]         NCHAR(100) DEFAULT('') NULL,    [moviriffatt]         NCHAR(100) DEFAULT('') NULL,    [moviprotocol]        NCHAR(10)  DEFAULT('') NULL,    [idrisorsa]           INT         DEFAULT((0)) NULL,    [moviritaccimpo]      MONEY       DEFAULT((0)) NULL,    [moviritaccinteressi] MONEY       DEFAULT((0)) NULL,    [moviritaccdiffe]     MONEY       DEFAULT((0)) NULL,    [movi770lordo]        MONEY       DEFAULT((0)) NULL,    [movi770nosogge]      MONEY       DEFAULT((0)) NULL,    [movi770nosogge2]     MONEY       DEFAULT((0)) NULL,    [movi770imponibile]   MONEY       DEFAULT((0)) NULL,    [movi770ritsospe]     MONEY       DEFAULT((0)) NULL,    [movirelmovi]         INT         DEFAULT((0)) NULL,PRIMARY KEY CLUSTERED([idmovimenti] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "nazioni] (    [idnazioni] INT IDENTITY (1, 1) NOT NULL,    [nazioni]   NCHAR(50) DEFAULT('') NULL,    PRIMARY KEY CLUSTERED([idnazioni] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "polizzaass] (    [IDpolizzaass]      INT IDENTITY (1, 1) NOT NULL,    [IDforni]           INT DEFAULT ((0)) NULL,    [polizzanum]        NCHAR(50)    DEFAULT('') NULL,    [polizzascadpremio] DATE          DEFAULT('') NULL,    [polizzamesi]       INT           DEFAULT((0)) NULL,    [polizzascad]       DATE          DEFAULT('') NULL,    [polizzanote]       VARCHAR(MAX) DEFAULT('') NULL,    [idcondopolizza]    INT           DEFAULT((0)) NULL,PRIMARY KEY CLUSTERED([IDpolizzaass] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "relmovi] (    [idrelmovi]       INT IDENTITY (1, 1) NOT NULL,    [idmovimenti]     INT DEFAULT ((0)) NULL,    [idsoggetti]      INT   DEFAULT((0)) NULL,    [moviriparti]     INT   DEFAULT((0)) NULL,    [relmovih2o]      INT   DEFAULT((0)) NULL,    [relmoviriscalda] MONEY DEFAULT((0)) NULL,    [relmoviriscamc]  INT   DEFAULT((0)) NULL, [idunita] INT NULL DEFAULT ((0)),   PRIMARY KEY CLUSTERED([idrelmovi] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "risorsa] (    [idrisorsa]        INT IDENTITY (1, 1) NOT NULL,    [idcondominio]     INT DEFAULT ((0)) NULL,    [risorsanome]      NCHAR(50)     DEFAULT('') NULL,    [risorsatipo]      NCHAR(20)     DEFAULT('') NULL,    [risorsalimite]    MONEY          DEFAULT((0)) NULL,    [risorsaldoinizio] MONEY          DEFAULT((0)) NULL,    [risorsanote]      NVARCHAR(MAX) DEFAULT('') NULL,    [risorsapredef]    BIT            DEFAULT((0)) NULL,PRIMARY KEY CLUSTERED([idrisorsa] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "soggetti] (    [idsoggetti]            INT IDENTITY (1, 1) NOT NULL,    [soggettidenome]        NCHAR(100)    DEFAULT('') NULL,    [soggettiindi]          NCHAR(100)    DEFAULT('') NULL,    [soggetticap]           NCHAR(5)      DEFAULT('') NULL,    [soggetticitta]         NCHAR(100)    DEFAULT('') NULL,    [soggettiprov]          NCHAR(2)      DEFAULT('') NULL,    [idnazioni]    INT DEFAULT((0)) NULL,    [soggetticf]            NCHAR(16)     DEFAULT('') NULL,    [soggettipiva]          NCHAR(13)     DEFAULT('') NULL,    [soggettiemail]         NCHAR(100)    DEFAULT('') NULL,    [soggettipec]           NCHAR(100)    DEFAULT('') NULL,    [soggettitel1]          NCHAR(14)     DEFAULT('') NULL,    [soggettitel2]          NCHAR(14)     DEFAULT('') NULL,    [soggettitel3]          NCHAR(14)     DEFAULT('') NULL,    [soggettifax]           NCHAR(14)     DEFAULT('') NULL,    [soggettinote]          NVARCHAR(MAX) DEFAULT('') NULL,    [soggettidenomealt]     NCHAR(100)    DEFAULT('') NULL,    [soggettiindialt]       NCHAR(100)    DEFAULT('') NULL,    [soggetticapalt]        NCHAR(5)      DEFAULT('') NULL,    [soggetticittaalt]      NCHAR(100)    DEFAULT('') NULL,    [soggettiprovalt]       NCHAR(2)      DEFAULT('') NULL,    [idnazionialt]    INT DEFAULT((0)) NULL,    [soggettipostaracco]    NCHAR(30)     DEFAULT('Raccomandata') NULL,    [soggettipostapriorita] NCHAR(30)     DEFAULT('Prioritaria') NULL,    [soggettitiporate]      NCHAR(30)     DEFAULT('Qualsiasi') NULL,    [soggettiinizio]    DATE DEFAULT('') NULL,    [soggettidiritto]       NCHAR(30)     DEFAULT('Locazione') NULL,    PRIMARY KEY CLUSTERED([idsoggetti] ASC));";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "spedizione] (    [idspedizione] INT IDENTITY (1, 1) NOT NULL,    [spedizione]   NCHAR(50) DEFAULT('') NULL,    PRIMARY KEY CLUSTERED([idspedizione] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "tipocondo] (    [IDtipocondo] INT IDENTITY (1, 1) NOT NULL,    [tipocondo]   NCHAR(50) DEFAULT('') NULL,    PRIMARY KEY CLUSTERED([IDtipocondo] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "tipoincarichi] (    [IDtipoincarichi] INT IDENTITY (1, 1) NOT NULL,    [tipoincarichi]   NCHAR(50) DEFAULT('') NULL,    PRIMARY KEY CLUSTERED([IDtipoincarichi] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "unita] (    [idunita]          INT IDENTITY (1, 1) NOT NULL,    [idunitatipo]      INT DEFAULT ((0)) NULL,    [idcondostruttura] INT            DEFAULT((0)) NULL,    [unitasubalte]     NCHAR(9)      DEFAULT('') NULL,    [unitasubalteex]   NCHAR(1)      DEFAULT('') NULL,    [unitainterno]     NCHAR(9)      DEFAULT('') NULL,    [unitainternoex]   NCHAR(1)      DEFAULT('') NULL,    [unitapiano]       NCHAR(5)      DEFAULT('') NULL,    [iddaticatasto]    INT            DEFAULT((0)) NULL,    [unitasubaccopp]   NCHAR(50)     DEFAULT('') NULL,    [unitanote]        NVARCHAR(MAX) DEFAULT('') NULL,    [idsoggettopro]    INT            DEFAULT((0)) NULL,    [idsoggettocon]    INT            DEFAULT((0)) NULL,    [idsoggettousu]    INT            DEFAULT((0)) NULL,    [issoggettoalt]    INT            DEFAULT((0)) NULL,    [unitamillecondo]  INT            DEFAULT((0)) NULL,    [unitamilleasce]   INT            DEFAULT((0)) NULL,    [unitaattmovi]     INT            DEFAULT((0)) NULL,PRIMARY KEY CLUSTERED([idunita] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "unitarel] (    [idunitarel]   INT IDENTITY (1, 1) NOT NULL,    [idsoggetto]   INT DEFAULT ((0)) NULL,    [idunita]      INT  DEFAULT((0)) NULL,    [unitarelda]   DATE DEFAULT('') NULL,    [unitarelal]   DATE DEFAULT('') NULL,    [unitareltipo] INT  DEFAULT((1)) NULL,   PRIMARY KEY CLUSTERED([idunitarel] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "unitatipo] (    [idunitatipo] INT IDENTITY (1, 1) NOT NULL,    [unitadescri] NCHAR(50) DEFAULT('') NULL,    [unitaclassi] NCHAR(50) DEFAULT('') NULL,    PRIMARY KEY CLUSTERED([idunitatipo] ASC));";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();
            queryString = "CREATE TABLE [dbo].[cnd" + newskinTB + "preve] ( [idpreve]      INT IDENTITY (1, 1) NOT NULL, [idcondominio] INT DEFAULT ((0)) NULL, [idesercizio]  INT   DEFAULT((0)) NULL, [spesemil]     MONEY DEFAULT((0)) NULL, [speseasc]     MONEY DEFAULT((0)) NULL, [speseris]     MONEY DEFAULT((0)) NULL, [spesh2o]      MONEY DEFAULT((0)) NULL, PRIMARY KEY CLUSTERED([idpreve] ASC)); ";
            comandoSQL = new SqlCommand(queryString, conn);
            conn.Open();
            comandoSQL.ExecuteNonQuery();
            conn.Close();


            queryString = "INSERT INTO cnd" + newskinTB + "forniattivita ( fornigruppo, forniattivita) VALUES (1, 'Amministrazione')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "forniattivita ( fornigruppo, forniattivita) VALUES (2, 'Amministrazione')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "forniattivita ( fornigruppo, forniattivita) VALUES (3, 'Acqua Potabile')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "forniattivita ( fornigruppo, forniattivita) VALUES (4, 'Riscaldamento')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "forniattivita ( fornigruppo, forniattivita) VALUES (5, 'Ascensore')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "forniattivita ( fornigruppo, forniattivita) VALUES (6, 'Vario')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Abitazione', 'Abitazione/Ufficio')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Ambulatorio', 'Negozio')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Banca', 'Negozio')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('BAR', 'Negozio')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Box', 'Box - pertinenza')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Garage', 'Box')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Lastrico Solare', '')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Magazzino', '')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Negozio', 'Negozio')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Pizzeria', 'Negozio')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Posti auto', 'Box')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('Ufficio', 'Abitazione/Ufficio')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            queryString = "INSERT INTO cnd" + newskinTB + "unitatipo ( unitadescri, unitaclassi) VALUES ('	Altro', '')";
            cmd = new SqlCommand(queryString, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            LBalert.Text = "Creazione completata";
            DGarchivi_bind();

        }

    }

}