using System;

namespace CST2550
{
	class Program
	{
		static void Main(string[] args)
		{
			// Initialize the custom engine and database manager
			RecoveryTree myTree = new RecoveryTree();
			DatabaseManager db = new DatabaseManager();

			// 1. Load data from the SQL Database into our Tree at startup
			Console.WriteLine("Loading recovery records from database...");
			db.LoadFromDatabase(myTree);

			bool running = true;
			while (running)
			{
				Console.WriteLine("\n================================================");
				Console.WriteLine("   MOBILE CAR RECOVERY MANAGEMENT SYSTEM");
				Console.WriteLine("================================================");
				Console.WriteLine("1. Add New Recovery Record");
				Console.WriteLine("2. Search for Recovery by Number Plate");
				Console.WriteLine("3. Exit System");
				Console.Write("\nPlease select an option (1-3): ");

				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1":
						AddNewRecord(myTree);
						break;
					case "2":
						SearchRecords(myTree);
						break;
					case "3":
						Console.WriteLine("Exiting system. Goodbye!");
						running = false;
						break;
					default:
						Console.WriteLine("Invalid selection. Please try again.");
						break;
				}
			}
		}

		static void AddNewRecord(RecoveryTree tree)
		{
			Console.WriteLine("\n--- Add New Recovery ---");

			Console.Write("Enter Number Plate: ");
			string plate = Console.ReadLine();

			Console.Write("Enter Car Model: ");
			string model = Console.ReadLine();

			Console.Write("Enter Issue Description: ");
			string issue = Console.ReadLine();

			Console.Write("Enter Location: ");
			string location = Console.ReadLine();

			// Create the record object
			RecoveryRecord newRecord = new RecoveryRecord(
				plate,
				model,
				issue,
				location,
				DateTime.Now,
				"Pending"
			);

			// Add to our custom Binary Search Tree
			tree.Add(newRecord);

			Console.WriteLine("\nSuccess: Record added to the system locally!");
			Console.WriteLine("Note: In a full version, this would also run a SQL INSERT command.");
		}

		static void SearchRecords(RecoveryTree tree)
		{
			Console.WriteLine("\n--- Search Recovery ---");
			Console.Write("Enter Number Plate to find: ");
			string searchPlate = Console.ReadLine();

			RecoveryRecord result = tree.Search(searchPlate);

			if (result != null)
			{
				Console.WriteLine("\n>>> Record Found <<<");
				Console.WriteLine($"Plate:    {result.NumberPlate}");
				Console.WriteLine($"Model:    {result.CarModel}");
				Console.WriteLine($"Issue:    {result.Issue}");
				Console.WriteLine($"Location: {result.Location}");
				Console.WriteLine($"Time:     {result.BreakdownTime}");
				Console.WriteLine($"Status:   {result.Status}");
			}
			else
			{
				Console.WriteLine("\nNo record found for that number plate.");
			}
		}
	}
}