using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class ULongObservableProperty : ObservableProperty<ulong>
	{
		public ULongObservableProperty()
		{
		}

		public ULongObservableProperty(ulong value)
			: base(value)
		{
		}
	}
}
