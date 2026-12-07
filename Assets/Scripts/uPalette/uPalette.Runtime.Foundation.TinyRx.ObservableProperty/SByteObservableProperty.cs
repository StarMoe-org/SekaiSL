using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class SByteObservableProperty : ObservableProperty<sbyte>
	{
		public SByteObservableProperty()
		{
		}

		public SByteObservableProperty(sbyte value)
			: base(value)
		{
		}
	}
}
