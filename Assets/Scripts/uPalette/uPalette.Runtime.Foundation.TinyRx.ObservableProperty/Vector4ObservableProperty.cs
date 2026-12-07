using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class Vector4ObservableProperty : ObservableProperty<global::UnityEngine.Vector4>
	{
		public Vector4ObservableProperty()
		{
		}

		public Vector4ObservableProperty(global::UnityEngine.Vector4 value)
			: base(value)
		{
		}
	}
}
