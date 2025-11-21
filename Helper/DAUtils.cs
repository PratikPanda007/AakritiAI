using System.Data;
using System.Data.SqlClient;
using AakritiAI.Models;

namespace AakritiAI.Helper
{
    public class DAUtils
    {
        private readonly string _connectionString;

        public DAUtils(IConfiguration configuration)
        {
            // Reads connection string from appsettings.json
            _connectionString = configuration.GetConnectionString("WebAIDevDB");
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public int GetOrCreateUser(string email, string name)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("Aakriti_GetOrCreateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Name", name);
                var outputParam = new SqlParameter("@MaxTokens", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                conn.Open();
                cmd.ExecuteNonQuery();

                return (int)outputParam.Value;
            }
        }


        public List<AakritiAIPrompts> GetAakritiPrompts()
        {
            var aakritiList = new List<AakritiAIPrompts>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("aakriti_getAllPrompts", con))
            {
                com.CommandType = CommandType.StoredProcedure;

                try
                {
                    con.Open();
                    using (SqlDataReader reader = com.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var aai = new AakritiAIPrompts
                            {
                                Aakriti_id = reader["aakriti_id"] != DBNull.Value ? Convert.ToInt32(reader["aakriti_id"]) : 0,
                                CategoryName = reader["CategoryName"]?.ToString(),
                                PromptName = reader["promptName"]?.ToString(),
                                Prompt = reader["prompt"]?.ToString(),
                                ImgsNeeded = reader["imgsNeeded"] != DBNull.Value ? Convert.ToInt32(reader["imgsNeeded"]) : 0
                            };

                            aakritiList.Add(aai);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error fetching prompts: {ex.Message}");
                }
            }

            return aakritiList;
        }
    }
}
