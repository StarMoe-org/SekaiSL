using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceVector2Blend : Vector2Blend, IReferenceParam<Vector2Blend>
	{
		public ReferenceVector2Blend(global::UnityEngine.Vector2 d = default(global::UnityEngine.Vector2))
			: base(d)
		{
		}
	}
}
