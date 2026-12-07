using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceVector3Blend : Vector3Blend, IReferenceParam<Vector3Blend>
	{
		public ReferenceVector3Blend(global::UnityEngine.Vector3 d = default(global::UnityEngine.Vector3))
			: base(d)
		{
		}
	}
}
