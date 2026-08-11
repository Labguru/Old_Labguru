using BL_Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportAttendanceToLabguru
{
    public partial class Form1 : Form
    {
        SqlCommand SQL_MyCommand;

        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ImportData();
        }
        private void ImportData()
        {
            try
            {
                string connectionString = "Provider=Microsoft.JET.OLEDB.4.0;data source=C:\\BioRep.mdb";

                OleDbConnection conn = new OleDbConnection(connectionString);

                string sql = "SELECT * FROM Log";

                OleDbCommand cmd = new OleDbCommand(sql, conn);

                conn.Open();

                OleDbDataReader reader;
                reader = cmd.ExecuteReader();
                List<Attendance> objAtt = new List<Attendance>();
                while (reader.Read())
                {
                    objAtt.Add(new Attendance() { LogID = Convert.ToInt32(reader["LogID"]), LogDate = Convert.ToDateTime(reader["LogDate"]), LogTime = Convert.ToDateTime(reader["LogTime"]), MachineID = reader["MachineID"].ToString() });
                }

                reader.Close();
                conn.Close();

                SaveAttendanceToLabguru(objAtt);
            }
            catch { throw; }
        }

        private void SaveAttendanceToLabguru(List<Attendance> objAtt)
        {
            
            try
            {
                for (int i = 0; i < objAtt.Count; i++)
                {

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_insert_PP_MEmployee_Biometric";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Close();
                    }
                    SQL_MyCommand.Connection.Open();

                    SQL_MyCommand.Parameters.AddWithValue("@LogID", objAtt[i].LogID);
                    SQL_MyCommand.Parameters.AddWithValue("@LogDate", objAtt[i].LogDate);
                    SQL_MyCommand.Parameters.AddWithValue("@LogTime", objAtt[i].LogTime.TimeOfDay);
                    SQL_MyCommand.Parameters.AddWithValue("@MachineID", objAtt[i].MachineID);

                    SQL_MyCommand.ExecuteNonQuery();
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Close();
                    }
                }
            }
            catch (Exception ex) { }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
            }
        }
    }
}
