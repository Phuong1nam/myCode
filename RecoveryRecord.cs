using System;

namespace CST2550
{
	// This class stores the details of a car recovery record.
	public class RecoveryRecord
	{
		// The Number Plate is our unique "Key" for the Binary Search Tree.
		public string NumberPlate { get; set; }
		public string CarModel { get; set; }
		public string Issue { get; set; }
		public string Location { get; set; }
		public DateTime BreakdownTime { get; set; }
		public string Status { get; set; }

		public RecoveryRecord() { }

		public RecoveryRecord(string plate, string model, string issue, string location, DateTime time, string status)
		{
			NumberPlate = plate;
			CarModel = model;
			Issue = issue;
			Location = location;
			BreakdownTime = time;
			Status = status;
		}
	}
}