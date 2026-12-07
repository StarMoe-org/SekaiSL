using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceColorBlend : ColorBlend, IReferenceParam<ColorBlend>
	{
		public ReferenceColorBlend(global::UnityEngine.Color d = default(global::UnityEngine.Color))
			: base(d)
		{
		}
	}
}
