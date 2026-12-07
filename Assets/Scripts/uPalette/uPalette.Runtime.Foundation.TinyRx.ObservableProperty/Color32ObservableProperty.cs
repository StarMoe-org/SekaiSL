using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class Color32ObservableProperty : ObservableProperty<global::UnityEngine.Color32>
	{
		public Color32ObservableProperty()
		{
		}

		public Color32ObservableProperty(global::UnityEngine.Color32 value)
			: base(value)
		{
		}
	}
}
