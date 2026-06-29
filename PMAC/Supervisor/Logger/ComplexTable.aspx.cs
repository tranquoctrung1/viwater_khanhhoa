using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class Supervisor_Logger_ComplexTable : System.Web.UI.Page
{
    public List<myAlarm> listSiteAlarm = new List<myAlarm>();

    public class myAlarm
    {
        public string Id { get; set; }
        public string Descript { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        listSiteAlarm.Clear();

        OleDbConnection aCnn = new OleDbConnection("");
        aCnn.ConnectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data source=C:\PMAC\PMACSITE.MDB";
        try
        {
            aCnn.Open();
            OleDbCommand aCmd = new OleDbCommand("SELECT [Id],[Descript] FROM [ALARMLOG] WHERE Priority LIKE 'H' OR Priority LIKE 'L' GROUP BY [Id]", aCnn);
            OleDbDataReader aRdr = aCmd.ExecuteReader();
            while (aRdr.Read())
            {
                myAlarm alm = new myAlarm();
                alm.Id = aRdr[0].ToString();
                alm.Descript = aRdr[1].ToString();
                listSiteAlarm.Add(alm);
            }
            aCnn.Close();
            aCnn.Dispose();
        }
        catch (Exception ex)
        {

            //throw;
        }

        DataSource1.DataBind();
        //ListView2.DataBind();
        //ListView1.DataBind();
        Grid1.DataBind();
    }

    protected void Grid1_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem item = (GridDataItem)e.Item;
            string loggerId = item.KeyValues;
            foreach (var alm in listSiteAlarm)
            {
                if (alm.Id == loggerId)
                {
                    item.Font.Bold = true;
                    item.BackColor = System.Drawing.Color.Red;
                    item["Alarm"].Text = alm.Descript;
                }
            }
        }
    }
}