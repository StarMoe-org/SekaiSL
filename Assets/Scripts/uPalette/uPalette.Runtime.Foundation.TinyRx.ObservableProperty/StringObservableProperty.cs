using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class StringObservableProperty : ObservableProperty<string>
	{
		public StringObservableProperty()
		{
		}

		public StringObservableProperty(string value)
			: base(value)
		{
		}
	}
}
