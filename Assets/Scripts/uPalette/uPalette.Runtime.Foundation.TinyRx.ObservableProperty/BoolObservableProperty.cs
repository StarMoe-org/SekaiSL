using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class BoolObservableProperty : ObservableProperty<bool>
	{
		public BoolObservableProperty()
		{
		}

		public BoolObservableProperty(bool value)
			: base(value)
		{
		}
	}
}
