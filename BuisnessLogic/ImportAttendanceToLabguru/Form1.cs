using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BL_Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;

namespace ImportAttendanceToLabguru
{
    public partial class Form1 : Form
    {
        SqlCommand SQL_MyCommand;          
        SqlDataAdapter SQL_MyDataAdapter;
        DataSet SQL_ImportNetxsDataSet;
        DataSet SQL_ImportNitgenAccessManagerDataSet;

        string varConnectionString_Illusion = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringIllusion"].ToString();
        string varConnectionString_Laxmi = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringLaxmi"].ToString();
        string varConnectionString_Bizdent = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringBizdent"].ToString();
        string varConnectionString_RSD = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringRSD"].ToString();
        string varConnectionString_Signature = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringSignature"].ToString();
        string varConnectionString_Kidsedent = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringKidsedent"].ToString();
        string varConnectionString_CUSP = ConfigurationManager.ConnectionStrings["DentaSoftConnectionStringCUSP"].ToString();

        string varConnectionString_netxs = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString_netxs"].ToString();
        string varConnectionString_NitgenAccessManager = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString_NitgenAccessManager"].ToString();

        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string[] varConnectionString = new string[7];

                varConnectionString[0] = varConnectionString_Illusion;
                varConnectionString[1] = varConnectionString_Laxmi;
                varConnectionString[2] = varConnectionString_Bizdent;
                varConnectionString[3] = varConnectionString_RSD;
                varConnectionString[4] = varConnectionString_Signature;
                varConnectionString[5] = varConnectionString_Kidsedent;
                varConnectionString[6] = varConnectionString_CUSP;
                GetLatestDateTimeOfDB(varConnectionString);
            }
             catch (Exception ex)
            {
                SQL_ImportNetxsDataSet = null;
                SQL_ImportNitgenAccessManagerDataSet = null;
                Console.Write(ex.Message);
                Console.Write("Form Load");
            }
             Application.Exit();
        }

        private void GetLatestDateTimeOfDB(string[] varConnectionString)
        {
            try
            {

                for (int i = 0; i < varConnectionString.Length; i++)
                {

                    try
                    {
                        string varCallingSource = ConfigurationManager.AppSettings["CallingSource"].ToString();//Srinivas

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_GetLatestDate_PP_MEmployee_Attendance_Biometrics";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand.Connection = new SqlConnection(varConnectionString[i]);

                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Close();
                    }
                    SQL_MyCommand.Connection.Open();

                    SqlDataReader reader;
                    reader = SQL_MyCommand.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                DateTime netxs_Datetime = Convert.ToDateTime(reader["netxs_Datetime"]);
                                DateTime nitgenAccessManager_Datetime = Convert.ToDateTime(reader["NitgenAccessManager_Datetime"]);
                                bool IsSyncAttendance = Convert.ToBoolean(reader["IsSyncAttendance"]);
                                if (IsSyncAttendance == true)
                                {
                                     ImportData(varCallingSource, netxs_Datetime, nitgenAccessManager_Datetime, varConnectionString[i]);
                                }
                            };
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        SQL_ImportNetxsDataSet = null;
                        SQL_ImportNitgenAccessManagerDataSet = null;
                        Console.Write(ex.Message);
                        Console.Write("GetLatestDateTimeOfDB");
                    }
                }
            }
            catch(Exception ex)
            {
                SQL_ImportNetxsDataSet = null;
                SQL_ImportNitgenAccessManagerDataSet = null;
                Console.Write(ex.Message);
                Console.Write("GetLatestDateTimeOfDB");
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        private void ImportData(string varCallingSource, DateTime Netxs, DateTime NitgenAccessManager,string varConnectionString)
        {

            //Import Netxs DB
            try
            {

                SQL_ImportNetxsDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_GetNetxsBiometricsData";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(varConnectionString_netxs);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LastDateTime", Netxs);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CallingSource", varCallingSource);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.Fill(SQL_ImportNetxsDataSet, SQL_MyDataAdapter.SelectCommand.CommandText);

                SaveAttendanceToLabguru(SQL_ImportNetxsDataSet.Tables[0], null, varConnectionString);
                Console.Write("Netxs Success.");
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                Console.Write("Error at Netxs");
            }

            try
            {
                //Import NitgenAccessManager DB           
                SQL_ImportNitgenAccessManagerDataSet = new DataSet();

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_GetNitgenAccessManagerBiometricsData";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(varConnectionString_NitgenAccessManager);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LastDateTime", NitgenAccessManager);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CallingSource", varCallingSource);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.Fill(SQL_ImportNitgenAccessManagerDataSet, SQL_MyDataAdapter.SelectCommand.CommandText);


                //Imported data, saving into Labguru DB
                SaveAttendanceToLabguru(null, SQL_ImportNitgenAccessManagerDataSet.Tables[0], varConnectionString);
                Console.Write("GetNitgenAccessManager Success.");
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                Console.Write("Error at GetNitgenAccessManager");
            }

          
            DumpAttendance(varConnectionString);
         

        }

        private void SaveAttendanceToLabguru(DataTable dtNetxs, DataTable dtNitgenAccessManager,string varConnectionString)
        {

            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MEmployee_Biometric";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Connection = new SqlConnection(varConnectionString);


                SQL_MyCommand.Parameters.AddWithValue("@udt_NetxsTrans", dtNetxs);
                SQL_MyCommand.Parameters.AddWithValue("@udt_NitgenAccessManagerAuthLog", dtNitgenAccessManager);

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch   (Exception ex)
            {
                Console.Write(ex.Message);
            }
                                                    
        }


        private void DumpAttendance(string varConnectionString)
        {

            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "USP_DUMP_PP_MEMPLOYEE_ATTENDANCE";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                 SQL_MyCommand.Connection = new SqlConnection(varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }

        }
    }
}
