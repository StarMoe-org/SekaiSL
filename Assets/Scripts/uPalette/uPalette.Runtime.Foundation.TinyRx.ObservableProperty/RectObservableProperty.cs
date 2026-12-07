using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class RectObservableProperty : ObservableProperty<global::UnityEngine.Rect>
	{
		public RectObservableProperty()
		{
		}

		public RectObservableProperty(global::UnityEngine.Rect value)
			: base(value)
		{
		}
	}
}
