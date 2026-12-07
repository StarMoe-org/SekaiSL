using System;
using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class MysekaCameraCaptureFilterData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class ColorBalanceData
		{
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			private float r = 1f;

			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float g = 1f;

			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float b = 1f;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.MinAttribute(0f)]
			private float brightness = 1f;

			public global::UnityEngine.Vector3 ToVector()
			{
				float num = r;
				float num2 = g;
				float num3 = b;
				float num6;
				float num7;
				float num8;
				if ((float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2)) > 1E-05f)
				{
					float num4 = num / (float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2));
					float num5 = num2 / (float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2));
					num6 = num3 / (float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2));
					num7 = num5;
					num8 = num4;
				}
				else
				{
					num8 = global::UnityEngine.Vector3.zero.x;
					num7 = global::UnityEngine.Vector3.zero.y;
					num6 = global::UnityEngine.Vector3.zero.z;
				}
				float num9 = brightness;
				return new global::UnityEngine.Vector3
				{
					x = num8 * num9,
					y = num7 * num9,
					z = num6 * num9
				};
			}
		}

		[global::UnityEngine.SerializeField]
		private ColorBalanceData _colorBalance = new ColorBalanceData();

		public ColorBalanceData ColorBalance => _colorBalance;
	}
}
