using System;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class QuaternionObservableProperty : ObservableProperty<global::UnityEngine.Quaternion>
	{
		public QuaternionObservableProperty()
		{
		}

		public QuaternionObservableProperty(global::UnityEngine.Quaternion value)
			: base(value)
		{
		}
	}
}
