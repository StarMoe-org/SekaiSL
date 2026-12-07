using System;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
	[global::System.SerializableAttribute]
	public struct ControlPoint
	{
		public global::UnityEngine.Vector3 a;

		public global::UnityEngine.Vector3 b;

		public ControlPoint(global::UnityEngine.Vector3 a, global::UnityEngine.Vector3 b)
		{
			this.a = a;
			this.b = b;
		}

		public static ControlPoint operator +(ControlPoint cp, global::UnityEngine.Vector3 v)
		{
			return new ControlPoint
			{
				a = 
				{
					x = v.x + cp.a.x,
					y = v.y + cp.a.y,
					z = v.z + cp.a.z
				},
				b = 
				{
					x = v.x + cp.b.x,
					y = v.y + cp.b.y,
					z = v.z + cp.b.z
				}
			};
		}
	}
}
