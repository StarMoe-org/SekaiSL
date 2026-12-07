using System;
using UnityEngine;

namespace CP
{
	[global::System.SerializableAttribute]
	public class D2Array<T>
	{
		[global::UnityEngine.SerializeField]
		private D2ArrayColumns<T>[] array;

		public T this[int row, int column]
		{
			get
			{
				T[] columns = array[row].columns;
				if ((uint)column >= (uint)columns.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return columns[column];
			}
			set
			{
				T[] columns = array[row].columns;
				int num = columns.Length;
				columns[column] = value;
				if ((uint)column >= (uint)columns.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
			}
		}

		public int TotalCount
		{
			get
			{
				D2ArrayColumns<T>[] array = this.array;
				if (array != null)
				{
					int num = array.Length;
					if (num == 0)
					{
						return 0;
					}
					return array[0].columns.Length * num;
				}
				return 0;
			}
		}

		public int RowCount => array?.Length ?? 0;

		public int ColumnCount
		{
			get
			{
				D2ArrayColumns<T>[] array = this.array;
				if (array != null)
				{
					if (array.Length == 0)
					{
						return 0;
					}
					return array[0].columns.Length;
				}
				return 0;
			}
		}

		public D2Array(int column, int row)
		{
			this.array = new D2ArrayColumns<T>[row];
			if (row < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				D2ArrayColumns<T>[] array = this.array;
				D2ArrayColumns<T> d2ArrayColumns = new D2ArrayColumns<T>(column);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (d2ArrayColumns != null)
				{
					object obj = d2ArrayColumns;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num] = d2ArrayColumns;
				if ((uint)row == num + 1L)
				{
					break;
				}
				num++;
			}
		}
	}
}
