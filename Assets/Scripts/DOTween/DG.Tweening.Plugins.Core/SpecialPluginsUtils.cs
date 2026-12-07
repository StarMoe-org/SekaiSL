using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins.Core
{
	internal static class SpecialPluginsUtils
	{
		internal static bool SetLookAt(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> t)
		{
			global::UnityEngine.Transform transform = t.target as global::UnityEngine.Transform;
			float z = t.endValue.z;
			float y = t.endValue.y;
			float x = t.endValue.x;
			global::UnityEngine.Vector3 position = transform.position;
			float z2;
			float y2;
			float x2;
			switch (t.plugOptions.axisConstraint)
			{
			default:
			{
				float num5 = x - position.x;
				float num6 = y - position.y;
				z2 = z - position.z;
				y2 = num6;
				x2 = num5;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Z:
			{
				float num3 = x - position.x;
				float num4 = y - position.y;
				z2 = 0f;
				y2 = num4;
				x2 = num3;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Y:
			{
				float num2 = x - position.x;
				z2 = z - position.z;
				y2 = 0f;
				x2 = num2;
				break;
			}
			case global::DG.Tweening.AxisConstraint.X:
			{
				float num = y - position.y;
				z2 = z - position.z;
				y2 = num;
				x2 = 0f;
				break;
			}
			}
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(upwards: t.plugOptions.up, forward: new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}).eulerAngles;
			t.endValue = vector;
			return true;
		}

		internal static bool SetPunch(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t)
		{
			global::UnityEngine.Vector3 vector;
			try
			{
				vector = t.getter();
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					return false;
				}
				throw ex;
			}
			t.customEase = null;
			t.isSpeedBased = false;
			t.isRelative = false;
			t.easeType = global::DG.Tweening.Ease.OutQuad;
			global::UnityEngine.Vector3[] endValue = t.endValue;
			int num = endValue.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)endValue.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = endValue[(nint)num2].x;
					float y = endValue[(nint)num2].y;
					float z = endValue[(nint)num2].z;
					endValue[(nint)num2] = new global::UnityEngine.Vector3
					{
						x = vector.x + x,
						y = vector.y + y,
						z = vector.z + z
					};
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					endValue = t.endValue;
					num2++;
				}
				return true;
			}
			return true;
		}

		internal static bool SetShake(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t)
		{
			bool flag = SetPunch(t);
			if (flag)
			{
				t.easeType = global::DG.Tweening.Ease.Linear;
			}
			return flag;
		}

		internal static bool SetCameraShakePosition(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t)
		{
			if (SetShake(t))
			{
				object target = t.target;
				global::UnityEngine.Camera camera = ((target == null) ? null : (target as global::UnityEngine.Camera));
				if (camera == null)
				{
					return false;
				}
				global::UnityEngine.Vector3 vector = t.getter();
				global::UnityEngine.Transform transform = camera.transform;
				global::UnityEngine.Vector3[] endValue = t.endValue;
				int num = endValue.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)endValue.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (transform is null)
						{
							throw new global::System.NullReferenceException();
						}
						float y = endValue[(nint)num2].y;
						float z = endValue[(nint)num2].z;
						float x = endValue[(nint)num2].x;
						global::UnityEngine.Vector3 vector2 = transform.localRotation * new global::UnityEngine.Vector3
						{
							x = x - vector.x,
							y = y - vector.y,
							z = z - vector.z
						};
						endValue[(nint)num2] = new global::UnityEngine.Vector3
						{
							x = vector.x + vector2.x,
							y = vector.y + vector2.y,
							z = vector.z + vector2.z
						};
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						endValue = t.endValue;
						num2++;
					}
					return true;
				}
				return true;
			}
			return false;
		}
	}
}
