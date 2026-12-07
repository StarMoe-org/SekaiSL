using UnityEngine;

namespace Sekai
{
	public class AreaGridData : global::UnityEngine.ScriptableObject
	{
		public global::UnityEngine.Vector2Int CellRange;

		public global::UnityEngine.Vector2 CellSize;

		public global::UnityEngine.Vector2 Offset;

		public AreaGridCell[] Cells;

		public AreaGridCell Cell(int column, int row)
		{
			AreaGridCell[] cells = Cells;
			int x = ((global::UnityEngine.Vector2Int)CellRange).x;
			if (column + x * row < cells.Length)
			{
				return cells[column + x * row];
			}
			return null;
		}
	}
}
