using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class ColorObservableProperty : ObservableProperty<global::UnityEngine.Color>
	{
		public ColorObservableProperty()
		{
		}

		public ColorObservableProperty(global::UnityEngine.Color value)
			: base(value)
		{
		}
	}
}
