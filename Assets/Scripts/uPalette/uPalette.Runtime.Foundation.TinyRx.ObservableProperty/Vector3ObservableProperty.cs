using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class Vector3ObservableProperty : ObservableProperty<global::UnityEngine.Vector3>
	{
		public Vector3ObservableProperty()
		{
		}

		public Vector3ObservableProperty(global::UnityEngine.Vector3 value)
			: base(value)
		{
		}
	}
}
