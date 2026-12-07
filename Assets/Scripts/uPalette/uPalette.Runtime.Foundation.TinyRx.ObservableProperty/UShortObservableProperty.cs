using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class UShortObservableProperty : ObservableProperty<ushort>
	{
		public UShortObservableProperty()
		{
		}

		public UShortObservableProperty(ushort value)
			: base(value)
		{
		}
	}
}
