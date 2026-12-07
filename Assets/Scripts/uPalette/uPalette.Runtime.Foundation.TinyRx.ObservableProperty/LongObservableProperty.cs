using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class LongObservableProperty : ObservableProperty<long>
	{
		public LongObservableProperty()
		{
		}

		public LongObservableProperty(long value)
			: base(value)
		{
		}
	}
}
