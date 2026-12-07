using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class FloatObservableProperty : ObservableProperty<float>
	{
		public FloatObservableProperty()
		{
		}

		public FloatObservableProperty(float value)
			: base(value)
		{
		}
	}
}
