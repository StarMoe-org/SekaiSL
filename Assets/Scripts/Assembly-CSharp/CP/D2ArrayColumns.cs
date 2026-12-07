using System;

namespace CP
{
	[global::System.SerializableAttribute]
	public class D2ArrayColumns<T>
	{
		public T[] columns;

		public D2ArrayColumns(int size)
		{
			columns = new T[size];
		}
	}
}
