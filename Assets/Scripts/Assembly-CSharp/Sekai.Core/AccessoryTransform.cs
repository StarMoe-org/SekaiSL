using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct AccessoryTransform
	{
		public global::UnityEngine.Vector3 pos;

		public global::UnityEngine.Vector3 rot;

		public global::UnityEngine.Vector3 scale;

		public AccessoryTransform(global::UnityEngine.Vector3 pos, global::UnityEngine.Vector3 rot, global::UnityEngine.Vector3 scale)
		{
			this.pos = pos;
			this.rot = rot;
			this.scale = scale;
		}
	}
}
