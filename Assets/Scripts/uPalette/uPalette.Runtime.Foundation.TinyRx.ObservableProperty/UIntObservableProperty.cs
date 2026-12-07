using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class UIntObservableProperty : ObservableProperty<uint>
	{
		public UIntObservableProperty()
		{
		}

		public UIntObservableProperty(uint value)
			: base(value)
		{
		}
	}
}
