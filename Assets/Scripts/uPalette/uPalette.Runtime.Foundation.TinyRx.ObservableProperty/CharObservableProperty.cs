using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class CharObservableProperty : ObservableProperty<char>
	{
		public CharObservableProperty()
		{
		}

		public CharObservableProperty(char value)
			: base(value)
		{
		}
	}
}
