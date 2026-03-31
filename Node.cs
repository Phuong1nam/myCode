using System;

namespace CST2550
{
	// A Node represents a single "folder" in your Binary Search Tree.
	public class Node
	{
		public RecoveryRecord Data;
		public Node Left;
		public Node Right;

		public Node(RecoveryRecord data)
		{
			Data = data;
			Left = null;
			Right = null;
		}
	}
}