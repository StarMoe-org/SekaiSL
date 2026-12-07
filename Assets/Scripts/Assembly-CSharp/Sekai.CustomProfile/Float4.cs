using System;
using MessagePack;
using UnityEngine;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class Float4
	{
		[global::MessagePack.KeyAttribute("x")]
		public float x;

		[global::MessagePack.KeyAttribute("y")]
		public float y;

		[global::MessagePack.KeyAttribute("z")]
		public float z;

		[global::MessagePack.KeyAttribute("w")]
		public float w;

		public Float4(global::UnityEngine.Quaternion quaternion)
		{
			x = quaternion.x;
			y = quaternion.y;
			z = quaternion.z;
			w = quaternion.w;
		}

		public Float4()
		{
			x = 0f;
			y = 0f;
			z = 0f;
			w = 0f;
		}

		public global::UnityEngine.Quaternion ToQuaternion()
		{
			float num = x;
			float num2 = y;
			float num3 = z;
			float num4 = w;
			return new global::UnityEngine.Quaternion
			{
				x = num,
				y = num2,
				z = num3,
				w = num4
			};
		}
	}
}
