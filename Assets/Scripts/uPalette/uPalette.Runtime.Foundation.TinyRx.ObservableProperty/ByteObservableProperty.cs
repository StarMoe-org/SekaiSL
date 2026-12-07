using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class ByteObservableProperty : ObservableProperty<byte>
	{
		public ByteObservableProperty()
		{
		}

		public ByteObservableProperty(byte value)
			: base(value)
		{
		}
	}
}
