using System;
using UnityEngine;

namespace Sekai.Core.Graphics
{
	[global::System.SerializableAttribute]
	public struct SaturationModule : IModule
	{
		public bool active;

		[global::UnityEngine.RangeAttribute(0f, 2f)]
		public float saturation;

		public SaturationModule(bool active = false)
		{
			this.active = active;
			saturation = 1f;
		}
	}
}
