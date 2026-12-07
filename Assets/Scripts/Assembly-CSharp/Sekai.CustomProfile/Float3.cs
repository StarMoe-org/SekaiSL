using System;
using MessagePack;
using UnityEngine;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class Float3
	{
		[global::MessagePack.KeyAttribute("x")]
		public float x;

		[global::MessagePack.KeyAttribute("y")]
		public float y;

		[global::MessagePack.KeyAttribute("z")]
		public float z;

		public Float3(global::UnityEngine.Vector3 vector3)
		{
			x = vector3.x;
			y = vector3.y;
			z = vector3.z;
		}

		public Float3()
		{
			z = 0f;
			x = 0f;
			y = 0f;
		}

		public global::UnityEngine.Vector3 ToVector3()
		{
			float num = x;
			float num2 = y;
			float num3 = z;
			return new global::UnityEngine.Vector3
			{
				x = num,
				y = num2,
				z = num3
			};
		}
	}
}
