using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class IntObservableProperty : ObservableProperty<int>
	{
		public IntObservableProperty()
		{
		}

		public IntObservableProperty(int value)
			: base(value)
		{
		}
	}
}
