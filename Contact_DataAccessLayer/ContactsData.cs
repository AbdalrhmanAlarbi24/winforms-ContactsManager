using System;
using System.Data;
using System.Data.SqlClient;


namespace Contact_DataAccessLayer
{
    public class clsContactDataAccess
    {
        public static bool GetContactInfoByID(int ID, ref string FirstName, ref string LastName, ref string Email, ref string Phone, ref string Address, ref string ImagePath, ref int CountryID, ref DateTime DateOfBirth)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Qurey = "Select * from COntacts where ContactID = @ContactID";

            SqlCommand Command = new SqlCommand(Qurey, Connection);

            Command.Parameters.AddWithValue("@ContactID", ID);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    // the record is found
                    IsFound = true;

                    FirstName   = Convert.IsDBNull(reader["FirstName"])   ?  string.Empty      : Convert.ToString(reader["FirstName"]);
                    LastName    = Convert.IsDBNull(reader["LastName"])    ?  string.Empty      : Convert.ToString(reader["LastName"]);
                    Email       = Convert.IsDBNull(reader["Email"])       ?  string.Empty      : Convert.ToString(reader["Email"]);
                    Phone       = Convert.IsDBNull(reader["Phone"])       ?  string.Empty      : Convert.ToString(reader["Phone"]);
                    Address     = Convert.IsDBNull(reader["Address"])     ?  string.Empty      : Convert.ToString(reader["Address"]);
                    DateOfBirth = Convert.IsDBNull(reader["DateOfBirth"]) ?  DateTime.MinValue : Convert.ToDateTime(reader["DateOfBirth"]);
                    CountryID   = Convert.IsDBNull(reader["CountryID"])   ?  0                 : Convert.ToInt32(reader["CountryID"]);
                    ImagePath   = Convert.IsDBNull(reader["ImagePath"])   ?  string.Empty      : Convert.ToString(reader["ImagePath"]);

                }
                else
                {
                    // the record is not found
                    IsFound = false;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }
    
    
        public static int AddNewContact(string FirstName, string LastName, string Phone, string Email, string Address, int CountryID, string ImagePath, DateTime DateOfBirth)
        {
            //this Variable will tell if the operation was succesfull or not
            int ContactID = -1;


            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"INSERT INTO Contacts (FirstName, LastName, Email, Phone, Address,DateOfBirth, CountryID,ImagePath)
                             VALUES (@FirstName, @LastName, @Email, @Phone, @Address,@DateOfBirth, @CountryID,@ImagePath);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrWhiteSpace(ImagePath) ? (object)DBNull.Value : ImagePath);


            try
            {
                Connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ContactID = insertedID;
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);

            }

            finally
            {
                Connection.Close();
            }


            return ContactID;
        }


        public static bool UpdateContact(int ID, string FirstName, string LastName, string Email, string Phone, string Address, DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            int rowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"Update Contacts set
                             FirstName = @FirstName,
                             LastName = @LastName,
                             Email = @Email,
                             Phone = @Phone,
                             Address = @Address,
                             DateOfBirth = @DateOfBirth,
                             CountryID = @CountryID,
                             ImagePath = @ImagePath
                             where ContactID = @ContactID";


            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@ContactID", ID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrWhiteSpace(ImagePath) ? (object)DBNull.Value : ImagePath);


            try
            {
                Connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch(Exception ex)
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


        public static bool DeleteContact(int ID)
        {
            int rowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"Delete Contacts 
                             where ContactID = @ContactID";


            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@ContactID", ID);
            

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


        public static DataTable GetAllContacts()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Contacts";

            SqlCommand command = new SqlCommand(query, connection);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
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


        public static bool IsContactExist(int ID)
        {
            bool isFound = false;

            // Using "using" pattern to ensure connection is closed automatically
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            
            string query = "SELECT Top 1 1 FROM Contacts WHERE ContactID = @ContactID";
            
            SqlCommand command = new SqlCommand(query, connection);
            
            command.Parameters.AddWithValue("@ContactID", ID);

            try
            {
                connection.Open();

                // Using ExecuteScalar to directly get a single value (count)
                object result = command.ExecuteScalar();

                
                // Default count to 0 if no result
                int count = 0;


                // Check if result is not DBNull
                if (result != DBNull.Value)
                {
                    count = Convert.ToInt32(result);
                }

                isFound = (count > 0); // If count > 0, the contact exists
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


    }
}
