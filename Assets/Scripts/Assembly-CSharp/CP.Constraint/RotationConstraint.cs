using System;
using System.Collections.Generic;
using CP.Updatable;
using UnityEngine;

namespace CP.Constraint
{
	[global::UnityEngine.ExecuteAlways]
	public class RotationConstraint : global::UnityEngine.MonoBehaviour, global::CP.Updatable.IUpdatable
	{
		public bool isActive;

		public global::UnityEngine.Vector3 offset;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 weight;

		public global::System.Collections.Generic.List<global::UnityEngine.Transform> sources = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();

		public global::UnityEngine.Vector3 Weight
		{
			get
			{
				return weight;
			}
			set
			{
				global::UnityEngine.Vector3 vector = default;
				float x2;
				if (!(value.x < -1f))
				{
					float x = value.x;
					float num = 1f;
					float num2 = x;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					x2 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
				}
				else
				{
					x2 = -1f;
				}
				vector.x = x2;
				float y2;
				if (!(value.y < -1f))
				{
					float y = value.y;
					float num5 = 1f;
					float num6 = y;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					y2 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					y2 = -1f;
				}
				vector.y = y2;
				float z2;
				if (!(value.z < -1f))
				{
					float z = value.z;
					float num9 = 1f;
					float num10 = z;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					z2 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					z2 = -1f;
				}
				vector.z = z2;
				weight = vector;
			}
		}

		public global::CP.Updatable.UpdateType UpdateType => global::CP.Updatable.UpdateType.Update;

		private void OnEnable()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				global::CP.Updatable.UpdatableManager.Register(this);
			}
		}

		private void OnDisable()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				global::CP.Updatable.UpdatableManager.Unregister(this);
			}
		}

		public bool IsUpdate()
		{
			if (isActive)
			{
				return sources.Count > 0;
			}
			return false;
		}

		public void OnUpdate()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = sources;
			int count = list.Count;
			float num = global::UnityEngine.Quaternion.identity.z;
			float num2 = global::UnityEngine.Quaternion.identity.w;
			float num3 = global::UnityEngine.Quaternion.identity.x;
			float num4 = global::UnityEngine.Quaternion.identity.y;
			if (count >= 1)
			{
				int num5 = 0;
				while (true)
				{
					if (!(list[num5] == null))
					{
						global::UnityEngine.Quaternion localRotation = sources[num5].localRotation;
						float num6 = num4 * localRotation.z + (num2 * localRotation.x + num3 * localRotation.w) - num * localRotation.y;
						float num7 = num * localRotation.x + (num2 * localRotation.y + num4 * localRotation.w) - num3 * localRotation.z;
						float num8 = num3 * localRotation.y + (num2 * localRotation.z + num * localRotation.w) - num4 * localRotation.x;
						num2 = num2 * localRotation.w - num3 * localRotation.x - num4 * localRotation.y - num * localRotation.z;
						num = num8;
						num4 = num7;
						num3 = num6;
					}
					if (count + -1 == num5)
					{
						break;
					}
					list = sources;
					num5++;
				}
			}
			global::UnityEngine.Vector3 vector = new global::UnityEngine.Quaternion
			{
				x = num3,
				y = num4,
				z = num,
				w = num2
			}.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			float x = weight.x;
			float y = weight.y;
			float z = weight.z;
			global::UnityEngine.Transform transform = base.transform;
			float x2 = offset.x;
			float y2 = offset.y;
			float z2 = offset.z;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(x2, y2, z2);
			global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Euler(vector2.x * x, vector2.y * y, vector2.z * z);
			transform.localRotation = new global::UnityEngine.Quaternion
			{
				x = quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y,
				y = quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z,
				z = quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x,
				w = quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z
			};
		}
	}
}
