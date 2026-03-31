using System;

namespace CST2550
{
	// Custom Binary Search Tree for the Mobile Car Recovery Management System.
	public class RecoveryTree
	{
		public Node Root;

		// Adds a new car record to the tree based on the Number Plate.
		public void Add(RecoveryRecord newRecord)
		{
			Root = InsertRecursive(Root, newRecord);
		}

		private Node InsertRecursive(Node root, RecoveryRecord record)
		{
			if (root == null)
				return new Node(record);

			// Alphabetical comparison of Number Plates.
			int comparison = string.Compare(record.NumberPlate, root.Data.NumberPlate);

			if (comparison < 0)
				root.Left = InsertRecursive(root.Left, record);
			else if (comparison > 0)
				root.Right = InsertRecursive(root.Right, record);

			return root;
		}

		// Searches for a car record using the Number Plate.
		public RecoveryRecord Search(string plate)
		{
			return SearchRecursive(Root, plate);
		}

		private RecoveryRecord SearchRecursive(Node root, string plate)
		{
			if (root == null)
				return null;

			int comparison = string.Compare(plate, root.Data.NumberPlate);

			if (comparison == 0)
				return root.Data;

			return comparison < 0
				? SearchRecursive(root.Left, plate)
				: SearchRecursive(root.Right, plate);
		}
	}
}