using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class Vector2ObservableProperty : ObservableProperty<global::UnityEngine.Vector2>
	{
		public Vector2ObservableProperty()
		{
		}

		public Vector2ObservableProperty(global::UnityEngine.Vector2 value)
			: base(value)
		{
		}
	}
}
