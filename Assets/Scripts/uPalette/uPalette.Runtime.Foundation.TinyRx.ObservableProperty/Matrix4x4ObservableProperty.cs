using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class Matrix4x4ObservableProperty : ObservableProperty<global::UnityEngine.Matrix4x4>
	{
		public Matrix4x4ObservableProperty()
		{
		}

		public Matrix4x4ObservableProperty(global::UnityEngine.Matrix4x4 value)
			: base(value)
		{
		}
	}
}
