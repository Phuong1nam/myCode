using System;
using Microsoft.Data.SqlClient;

namespace CST2550
{
	public class DatabaseManager
	{
		private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRecoveryDB;Integrated Security=True;TrustServerCertificate=True";

		public void LoadFromDatabase(RecoveryTree tree)
		{
			string query = "SELECT NumberPlate, CarModel, Issue, Location, BreakdownTime, Status FROM CarRecoveries";
				
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				SqlCommand command = new SqlCommand(query, connection);
				try
				{
					connection.Open();
					SqlDataReader reader = command.ExecuteReader();

					while (reader.Read())
					{
						RecoveryRecord record = new RecoveryRecord
						{
							NumberPlate = reader["NumberPlate"].ToString(),
							CarModel = reader["CarModel"].ToString(),
							Issue = reader["Issue"].ToString(),
							Location = reader["Location"].ToString(),
							BreakdownTime = (DateTime)reader["BreakdownTime"],
							Status = reader["Status"].ToString()
						};
						tree.Add(record);
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine("Database Error: " + ex.Message);
				}
			}
		}
	}
}