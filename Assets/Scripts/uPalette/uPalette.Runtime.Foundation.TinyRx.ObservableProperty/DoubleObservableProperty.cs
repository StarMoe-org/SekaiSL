using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class DoubleObservableProperty : ObservableProperty<double>
	{
		public DoubleObservableProperty()
		{
		}

		public DoubleObservableProperty(double value)
			: base(value)
		{
		}
	}
}
