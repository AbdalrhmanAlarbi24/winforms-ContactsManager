using System;
using System.Data;
using System.Data.SqlClient;

namespace Contact_DataAccessLayer
{
    public class clsCountryData
    {
        public static bool Exist(string CountryName)
        {
            bool isFound;
            
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select Top 1 1 from Countries where CountryName = @CountryName";


            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@CountryName", CountryName);

            

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                int Value = 0;

                if (result != DBNull.Value)
                {
                    Value = Convert.ToInt32(result);
                }

                isFound = (Value > 0);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error is : " + ex.Message);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }

        public static bool Exist(int CountryID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select Top 1 1 from Countries where CountryID = @CountryID";


            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@CountryID", CountryID);



            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                int Value = 0;

                if (result != DBNull.Value)
                {
                    Value = Convert.ToInt32(result);
                }

                isFound = (Value > 0);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error is : " + ex.Message);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }

        public static bool GetInfo(string CountryName, ref int CountryID, ref string Code, ref string PhoneCode)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select * from Countries where CountryName = @CountryName";


            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    CountryID = Convert.IsDBNull(reader["CountryID"]) ? 0 : Convert.ToInt32(reader["CountryID"]);
                    Code = Convert.IsDBNull(reader["Code"]) ? string.Empty : Convert.ToString(reader["Code"]);
                    PhoneCode = Convert.IsDBNull(reader["PhoneCode"]) ? string.Empty : Convert.ToString(reader["PhoneCode"]);
                }
                else
                {
                    isFound = false;
                }

                reader.Close();
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error is : " + ex.Message);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetInfo( ref string CountryName,  int CountryID, ref string Code, ref string PhoneCode)
        {

            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select * from Countries where CountryID = @CountryID";


            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    CountryName = Convert.IsDBNull(reader["CountryName"]) ? string.Empty : Convert.ToString(reader["CountryName"]);
                    Code = Convert.IsDBNull(reader["Code"]) ? string.Empty : Convert.ToString(reader["Code"]);
                    PhoneCode = Convert.IsDBNull(reader["PhoneCode"]) ? string.Empty : Convert.ToString(reader["PhoneCode"]);
                }
                else
                {
                    isFound = false;
                }


                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error is : " + ex.Message);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewCountry(string CountryName, string Code, string PhoneCode)
        {

            int CountryID = -1;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert into Countries (CountryName, Code, PhoneCode)
                             Values (@Countryname, @Code, @PhoneCode);
                             Select Scope_Identity();";


            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@Code", string.IsNullOrWhiteSpace(Code) ? (object)DBNull.Value : Code);
            command.Parameters.AddWithValue("@PhoneCode", string.IsNullOrWhiteSpace(PhoneCode) ? (object)DBNull.Value : PhoneCode);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    CountryID = InsertedID;
                }
            }

            catch(Exception ex)
            {
                Console.WriteLine("Error : " + ex.Message);
            }

            finally
            {
                connection.Close();
            }


            return CountryID;
        }

        public static bool UpdateCountry(int CountryID, string CountryName, string Code, string PhoneCode)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update Countries set
                             CountryName = @CountryName,
                             Code = @Code,
                             PhoneCode = @PhoneCode
                             where CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@Code", string.IsNullOrWhiteSpace(Code) ? (object)DBNull.Value : Code);
            command.Parameters.AddWithValue("@PhoneCode", string.IsNullOrWhiteSpace(PhoneCode) ? (object)DBNull.Value : PhoneCode);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.Message);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static bool DeleteCountry(int CountryID)
        {
            int rowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"Delete Countries 
                             where CountryID = @CountryID";


            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);


            try
            {
                Connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.Message);
                return false;
            }

            finally
            {
                Connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllCountry()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Countries";

            SqlCommand command = new SqlCommand(query, connection);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {

                connection.Close();
            }


            return dt;
        }


    }
}
