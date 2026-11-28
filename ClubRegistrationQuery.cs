using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ClubRegistration
{
    public class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public ClubRegistrationQuery()
        {
            connectionString =
               @"Data Source=ANNEX-PC00;Initial Catalog=ClubDB20;User ID=Gonzalvo.302027;Password=123456;Encrypt=True;TrustServerCertificate=True";

            sqlConnect = new SqlConnection(connectionString);

            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        public bool DisplayList()
        {
            string ViewClubMembers =
                "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";

            sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);

            dataTable.Clear();
            sqlAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;

            return true;
        }

        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName,
                                    string LastName, int Age, string Gender, string Program)
        {
            try
            {
                

                sqlCommand = new SqlCommand(
                    "INSERT INTO ClubMembers VALUES(@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)",
                    sqlConnect);
                sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
                sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
                sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
                sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
                sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
                sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
                sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

                sqlConnect.Open();
                sqlCommand.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Register Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                if (sqlConnect.State == ConnectionState.Open)
                    sqlConnect.Close();
            }
        }

       
        public int GetMaxID()
        {
            try
            {
                sqlCommand = new SqlCommand("SELECT ISNULL(MAX(ID), 0) FROM ClubMembers", sqlConnect);
                sqlConnect.Open();
                return Convert.ToInt32(sqlCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            finally
            {
                if (sqlConnect.State == ConnectionState.Open)
                    sqlConnect.Close();
            }
        }

      
        public List<string> GetStudentIDs()
        {
            List<string> ids = new List<string>();
            try
            {
                sqlCommand = new SqlCommand("SELECT StudentId FROM ClubMembers ORDER BY ID", sqlConnect);
                sqlConnect.Open();
                sqlReader = sqlCommand.ExecuteReader();
                while (sqlReader.Read())
                    ids.Add(sqlReader["StudentId"].ToString());
                sqlReader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sqlConnect.State == ConnectionState.Open)
                    sqlConnect.Close();
            }
            return ids;
        }

        public bool GetStudent(long StudentID)
        {
            bool found = false;
            try
            {
                sqlCommand = new SqlCommand(
                    "SELECT FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers WHERE StudentId = @StudentID",
                    sqlConnect);
                sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;

                sqlConnect.Open();
                sqlReader = sqlCommand.ExecuteReader();
                if (sqlReader.Read())
                {
                    _FirstName = sqlReader["FirstName"].ToString();
                    _MiddleName = sqlReader["MiddleName"].ToString();
                    _LastName = sqlReader["LastName"].ToString();
                    _Age = Convert.ToInt32(sqlReader["Age"]);
                    _Gender = sqlReader["Gender"].ToString();
                    _Program = sqlReader["Program"].ToString();
                    found = true;
                }
                sqlReader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sqlConnect.State == ConnectionState.Open)
                    sqlConnect.Close();
            }
            return found;
        }

        public bool UpdateStudent(long StudentID, string FirstName, string MiddleName,
                                  string LastName, int Age, string Gender, string Program)
        {
            try
            {
                sqlCommand = new SqlCommand(
                    "UPDATE ClubMembers SET FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, " +
                    "Age = @Age, Gender = @Gender, Program = @Program WHERE StudentId = @StudentID",
                    sqlConnect);
                sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
                sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
                sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
                sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
                sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
                sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;
                sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;

                sqlConnect.Open();
                sqlCommand.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                if (sqlConnect.State == ConnectionState.Open)
                    sqlConnect.Close();
            }
        }
    }
}
