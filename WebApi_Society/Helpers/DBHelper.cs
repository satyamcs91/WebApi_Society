namespace WebApi_Society.Helpers
{
    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.Xml;

    public class DBHelper
    {
        private string connectionString = @"Server=16.171.170.54;Database=Society_Management_System;User Id=sa;Password=Satyam1234;";

        public  string GenerateRandomCode()
        {
            Random random = new Random();
            // Generate a random integer between 1000 and 9999 (inclusive)
            int randomInt = random.Next(1000, 10000);

            // Convert the random integer to a string
            string randomCode = randomInt.ToString();

            return randomCode;
        }
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    DataTable dataTable = new DataTable();

                    try
                    {
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dataTable);
                    }
                    catch (Exception ex)
                    {
                        // Handle exceptions as per your application's needs
                        throw ex;
                    }

                    return dataTable;
                }
            }
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Handle exceptions as per your application's needs
                        throw ex;
                    }
                }
            }
        }

        public string ConvertXmlToJson(string xmlData)
        {
            // Load the XML string into an XmlDocument
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlData);

            // Convert XmlDocument to JSON string
            string jsonData = Newtonsoft.Json.JsonConvert.SerializeXmlNode(xmlDoc);

            return jsonData;
        }

        public DataTable ExecuteStoredProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    DataTable dataTable = new DataTable();

                    try
                    {
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dataTable);
                    }
                    catch (Exception ex)
                    {
                        // Handle exceptions as per your application's needs
                        throw ex;
                    }

                    return dataTable;
                }
            }
        }


        public SqlDataReader ExecuteStoredProcedureReader(string procedureName, SqlParameter[] parameters = null)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(procedureName, connection);
            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            try
            {
                connection.Open();
                SqlDataReader dataReader = command.ExecuteReader(CommandBehavior.CloseConnection);
                return dataReader;
            }
            catch (Exception ex)
            {
                // Handle exceptions as per your application's needs
                // You might want to log the exception or perform some other action
                throw ex;
            }
        }

        public int ExecuteStoredProcedureNonQuery(string procedureName, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Handle exceptions as per your application's needs
                        throw ex;
                    }
                }
            }
        }

        public int ExecuteStoredProcedureNonQueryWithScopeidentity(string procedureName, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    //// Add an output parameter to retrieve SCOPE_IDENTITY
                    //SqlParameter outputParameter = new SqlParameter
                    //{
                    //    ParameterName = "@ScopeIdentity",
                    //    SqlDbType = SqlDbType.Int,
                    //    Direction = ParameterDirection.Output
                    //};
                    //command.Parameters.Add(outputParameter);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        // Retrieve the SCOPE_IDENTITY
                        int scopeIdentity = Convert.ToInt32(command.Parameters["@ScopeIdentity"].Value);

                        return scopeIdentity;
                    }
                    catch (Exception ex)
                    {
                        // Handle exceptions as per your application's needs
                        throw ex;
                    }
                }
            }
        }


        public int MultipleExecuteStoredProcedureNonQuery(string procedureName, string tbltypparamname, string tbltypname, DataTable table, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                        SqlParameter tvpParam = command.Parameters.AddWithValue(tbltypparamname, table);
                        tvpParam.SqlDbType = SqlDbType.Structured;
                        tvpParam.TypeName = tbltypname;
                    }

                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Handle exceptions as per your application's needs
                        throw ex;
                    }
                }
            }
        }



        public byte[] ConvertBase64ToByteArray(string Base64)
        {
                      
          return Base64 == ""?null: Convert.FromBase64String(Base64);

        }

        public int GenerateOTP()
        {
            int minNumber = 100000; // Minimum 6-digit number (100000)
            int maxNumber = 999999; // Maximum 6-digit number (999999)

            // Create a new instance of Random class
            Random random = new Random();

            // Generate the random number
            return random.Next(minNumber, maxNumber + 1);
        }
    }
}
