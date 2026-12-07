using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class ShortObservableProperty : ObservableProperty<short>
	{
		public ShortObservableProperty()
		{
		}

		public ShortObservableProperty(short value)
			: base(value)
		{
		}
	}
}
