using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class PathPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>
	{
		public const float MinLookAhead = 0.0001f;

		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t)
		{
			t.endValue.Destroy();
			t.changeValue = null;
			t.endValue = null;
			t.startValue = null;
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, bool isRelative)
		{
		}

		public static global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> Get()
		{
			return global::DG.Tweening.Plugins.Core.PluginsManager.GetCustomPlugin<PathPlugin, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>();
		}

		public override global::DG.Tweening.Plugins.Core.PathCore.Path ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, global::UnityEngine.Vector3 value)
		{
			return t.endValue;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t)
		{
			if (t.endValue.isFinalized)
			{
				return;
			}
			global::UnityEngine.Vector3 vector = t.getter();
			global::DG.Tweening.Plugins.Core.PathCore.Path endValue = t.endValue;
			int num = endValue.wps.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				global::UnityEngine.Vector3[] wps = endValue.wps;
				if ((uint)num2 >= (uint)wps.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = wps[(nint)num2].x;
				float y = wps[(nint)num2].y;
				float z = wps[(nint)num2].z;
				wps[(nint)num2] = new global::UnityEngine.Vector3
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
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t)
		{
			global::UnityEngine.Transform transform = ((global::UnityEngine.Component)t.target).transform;
			if (t.plugOptions.orientType == global::DG.Tweening.Plugins.Options.OrientType.ToPath && t.plugOptions.useLocalPosition)
			{
				global::UnityEngine.Transform parent = transform.parent;
				t.plugOptions.parent = parent;
			}
			global::DG.Tweening.Plugins.Core.PathCore.Path endValue = t.endValue;
			if (!endValue.isFinalized)
			{
				global::UnityEngine.Vector3 vector = t.getter();
				global::DG.Tweening.Plugins.Core.PathCore.Path endValue2 = t.endValue;
				global::UnityEngine.Vector3[] wps = endValue2.wps;
				int num = wps.Length;
				float x = wps[0].x;
				float y = wps[0].y;
				float z = wps[0].z;
				int num3;
				int num4;
				if (t.plugOptions.isClosedPath)
				{
					float x2 = wps[num + -1].x;
					float y2 = wps[num + -1].y;
					float z2 = wps[num + -1].z;
					if ((z2 - vector.z) * (z2 - vector.z) + ((x2 - vector.x) * (x2 - vector.x) + (y2 - vector.y) * (y2 - vector.y)) < 9.9999994E-11f)
					{
						uint num2 = ((!((z - vector.z) * (z - vector.z) + ((x - vector.x) * (x - vector.x) + (y - vector.y) * (y - vector.y)) < 9.9999994E-11f)) ? 1u : 0u) & 1u;
						num3 = 0;
						num4 = (int)num2;
					}
					else
					{
						int num5 = (((z - vector.z) * (z - vector.z) + ((x - vector.x) * (x - vector.x) + (y - vector.y) * (y - vector.y)) < 9.9999994E-11f) ? 1 : 2);
						num3 = 1;
						num4 = num5;
					}
				}
				else
				{
					uint num6 = ((!((z - vector.z) * (z - vector.z) + ((x - vector.x) * (x - vector.x) + (y - vector.y) * (y - vector.y)) < 9.9999994E-11f)) ? 1u : 0u) & 1u;
					num3 = 0;
					num4 = (int)num6;
				}
				global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[num4 + num];
				if (!((z - vector.z) * (z - vector.z) + ((x - vector.x) * (x - vector.x) + (y - vector.y) * (y - vector.y)) < 9.9999994E-11f))
				{
					array[0] = vector;
				}
				if (num >= 1)
				{
					long num7 = 0L;
					while (true)
					{
						global::UnityEngine.Vector3[] wps2 = endValue2.wps;
						if ((uint)num7 >= (uint)wps2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num8 = array.Length;
						if ((uint)((uint)(((!((z - vector.z) * (z - vector.z) + ((x - vector.x) * (x - vector.x) + (y - vector.y) * (y - vector.y)) < 9.9999994E-11f)) ? 1 : 0) & 1) + num7) >= (uint)num8)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Vector3 vector2 = wps2[(nint)num7];
						array[(nint)((uint)(((!((z - vector.z) * (z - vector.z) + ((x - vector.x) * (x - vector.x) + (y - vector.y) * (y - vector.y)) < 9.9999994E-11f)) ? 1 : 0) & 1) + num7)] = vector2;
						if ((uint)num == num7 + 1L)
						{
							break;
						}
						num7++;
					}
				}
				if (num3 != 0)
				{
					array[array.Length + -1] = array[0];
				}
				endValue2.wps = array;
				endValue2.FinalizePath(t.plugOptions.isClosedPath, t.plugOptions.lockPositionAxis, vector);
				global::UnityEngine.Quaternion rotation = transform.rotation;
				t.plugOptions.startupRot = rotation;
				global::UnityEngine.Vector3 eulerAngles = transform.eulerAngles;
				endValue = t.endValue;
				t.plugOptions.startupZRot = eulerAngles.z;
			}
			t.changeValue = endValue;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.PathOptions options, float unitsXSecond, global::DG.Tweening.Plugins.Core.PathCore.Path changeValue)
		{
			return changeValue.length / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.PathOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, float elapsed, global::DG.Tweening.Plugins.Core.PathCore.Path startValue, global::DG.Tweening.Plugins.Core.PathCore.Path changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.Plugins.Core.PathCore.Path path;
			if (t.loopType != global::DG.Tweening.LoopType.Incremental)
			{
				path = changeValue;
			}
			else if (options.isClosedPath)
			{
				path = changeValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				path = ((completedLoops - (isComplete ? 1 : 0) >= 1) ? changeValue.CloneIncremental(completedLoops - (isComplete ? 1 : 0)) : changeValue);
			}
			float perc = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float num = path.ConvertToConstantPathPerc(perc);
			global::UnityEngine.Vector3 vector = (path.targetPosition = path.GetPoint(num));
			setter(vector);
			if (options.mode != global::DG.Tweening.PathMode.Ignore && options.orientType != global::DG.Tweening.Plugins.Options.OrientType.None)
			{
				SetOrientation(options, t, path, num, vector, updateNotice);
			}
			int waypointIndexFromPerc = path.GetWaypointIndexFromPerc(perc, !t.isBackwards != usingInversePosition);
			int num2 = t.miscInt;
			if (waypointIndexFromPerc == num2)
			{
				return;
			}
			global::DG.Tweening.TweenCallback<int> onWaypointChange = t.onWaypointChange;
			t.miscInt = waypointIndexFromPerc;
			if (onWaypointChange == null)
			{
				return;
			}
			if (waypointIndexFromPerc < num2)
			{
				if (num2 + -1 > waypointIndexFromPerc + -1)
				{
					bool flag = global::DG.Tweening.Tween.OnTweenCallback(onWaypointChange, num2 + -1);
					for (int num3 = num2 + -2; num3 > waypointIndexFromPerc + -1; num3 += -1)
					{
						bool flag2 = global::DG.Tweening.Tween.OnTweenCallback(t.onWaypointChange, num3);
					}
				}
			}
			else
			{
				if (num2 + 1 >= waypointIndexFromPerc + 1)
				{
					return;
				}
				bool flag3 = global::DG.Tweening.Tween.OnTweenCallback(onWaypointChange, num2 + 1);
				if (num2 + 1 == waypointIndexFromPerc)
				{
					return;
				}
				while (true)
				{
					bool flag4 = global::DG.Tweening.Tween.OnTweenCallback(t.onWaypointChange, num2 + 2);
					if (waypointIndexFromPerc + -1 == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
		}

		public void SetOrientation(global::DG.Tweening.Plugins.Options.PathOptions options, global::DG.Tweening.Tween t, global::DG.Tweening.Plugins.Core.PathCore.Path path, float pathPerc, global::UnityEngine.Vector3 tPos, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::UnityEngine.Transform transform = ((global::UnityEngine.Component)t.target).transform;
			float num = global::UnityEngine.Quaternion.identity.x;
			float num2 = global::UnityEngine.Quaternion.identity.y;
			float num3 = global::UnityEngine.Quaternion.identity.z;
			float num4 = global::UnityEngine.Quaternion.identity.w;
			if (updateNotice == global::DG.Tweening.Core.Enums.UpdateNotice.RewindStep)
			{
				transform.rotation = options.startupRot;
			}
			float z;
			float num5;
			float num6;
			float z7;
			float y10;
			float x11;
			float z10;
			float y16;
			float x18;
			global::UnityEngine.Quaternion quaternion;
			if (options.orientType != global::DG.Tweening.Plugins.Options.OrientType.ToPath)
			{
				if (options.orientType != global::DG.Tweening.Plugins.Options.OrientType.LookAtTransform)
				{
					if (options.orientType == global::DG.Tweening.Plugins.Options.OrientType.LookAtPosition)
					{
						global::UnityEngine.Vector3? vector = null;
						path.lookAtPosition = options.lookAtPosition;
						float x = options.lookAtPosition.x;
						float y = options.lookAtPosition.y;
						z = options.lookAtPosition.z;
						num5 = y;
						num6 = x;
						goto IL_0211;
					}
				}
				else if (options.lookAtTransform != null)
				{
					global::UnityEngine.Vector3 position = options.lookAtTransform.position;
					global::UnityEngine.Vector3? vector2 = null;
					path.lookAtPosition = position;
					global::UnityEngine.Vector3 position2 = options.lookAtTransform.position;
					float x2 = position2.x;
					float y2 = position2.y;
					z = position2.z;
					num5 = y2;
					num6 = x2;
					goto IL_0211;
				}
			}
			else
			{
				global::DG.Tweening.PathType type = path.type;
				float num10;
				float num11;
				float num12;
				if (options.lookAhead <= 0.0001f && type == global::DG.Tweening.PathType.Linear)
				{
					global::UnityEngine.Vector3[] wps = path.wps;
					int linearWPIndex = path.linearWPIndex;
					int num7 = wps.Length;
					if ((uint)linearWPIndex >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(linearWPIndex + -1) >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float y3 = wps[linearWPIndex].y;
					float z2 = wps[linearWPIndex].z;
					float x3 = wps[linearWPIndex].x;
					float x4 = wps[linearWPIndex + -1].x;
					float y4 = wps[linearWPIndex + -1].y;
					float z3 = wps[linearWPIndex + -1].z;
					float num8 = tPos.z + z2 - z3;
					float num9 = tPos.x + x3 - x4;
					num10 = tPos.y + y3 - y4;
					num11 = num9;
					num12 = num8;
				}
				else
				{
					global::UnityEngine.Vector3 point = path.GetPoint((options.lookAhead + pathPerc > 1f) ? (options.isClosedPath ? (options.lookAhead + pathPerc + -1f) : ((type != global::DG.Tweening.PathType.Linear) ? 1.00001f : 1f)) : (options.lookAhead + pathPerc));
					if (path.type != global::DG.Tweening.PathType.Linear)
					{
						float x5 = point.x;
						float y5 = point.y;
						num12 = point.z;
						num10 = y5;
						num11 = x5;
						goto IL_07b0;
					}
					float z4 = point.z;
					float x6 = point.x;
					num10 = point.y;
					num11 = x6;
					num12 = z4;
				}
				global::UnityEngine.Vector3[] wps2 = path.wps;
				int num13 = wps2.Length;
				if (num13 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x7 = wps2[num13 + -1].x;
				float y6 = wps2[num13 + -1].y;
				float z5 = wps2[num13 + -1].z;
				if ((num12 - z5) * (num12 - z5) + ((num11 - x7) * (num11 - x7) + (num10 - y6) * (num10 - y6)) < 9.9999994E-11f)
				{
					if ((tPos.z - z5) * (tPos.z - z5) + ((tPos.x - x7) * (tPos.x - x7) + (tPos.y - y6) * (tPos.y - y6)) < 9.9999994E-11f)
					{
						if (1u >= (uint)num13)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x8 = wps2[num13 + -2].x;
						float y7 = wps2[num13 + -2].y;
						float z6 = wps2[num13 + -2].z;
						num11 = x7 + (x7 - x8);
						num10 = y6 + (y6 - y7);
						num12 = z5 + (z5 - z6);
					}
					else
					{
						num11 = x7;
						num10 = y6;
						num12 = z5;
					}
				}
				IL_07b0:
				global::UnityEngine.Vector3 up = transform.up;
				if (options.useLocalPosition && options.parent != null)
				{
					global::UnityEngine.Vector3 vector3 = options.parent.TransformPoint(new global::UnityEngine.Vector3
					{
						x = num11,
						y = num10,
						z = num12
					});
					float x9 = vector3.x;
					float y8 = vector3.y;
					num12 = vector3.z;
					num10 = y8;
					num11 = x9;
				}
				if (options.lockRotationAxis == global::DG.Tweening.AxisConstraint.None)
				{
					float x10 = up.x;
					float y9 = up.y;
					z7 = up.z;
					y10 = y9;
					x11 = x10;
				}
				else
				{
					if ((((uint)options.lockRotationAxis >> 1) & 1) << 1 == 0)
					{
						float x12 = up.x;
						float y11 = up.y;
						z7 = up.z;
						y10 = y11;
						x11 = x12;
					}
					else
					{
						global::UnityEngine.Vector3 vector4 = transform.InverseTransformPoint(new global::UnityEngine.Vector3
						{
							x = num11,
							y = num10,
							z = num12
						});
						global::UnityEngine.Vector3 vector5 = transform.TransformPoint(new global::UnityEngine.Vector3
						{
							x = vector4.x,
							z = vector4.z
						});
						if (options.useLocalPosition)
						{
							if (!(options.parent != null))
							{
								x11 = global::UnityEngine.Vector3.up.x;
								y10 = global::UnityEngine.Vector3.up.y;
								z7 = global::UnityEngine.Vector3.up.z;
							}
							else
							{
								global::UnityEngine.Vector3 up2 = options.parent.up;
								float x13 = up2.x;
								float y12 = up2.y;
								z7 = up2.z;
								y10 = y12;
								x11 = x13;
							}
						}
						else
						{
							x11 = global::UnityEngine.Vector3.up.x;
							y10 = global::UnityEngine.Vector3.up.y;
							z7 = global::UnityEngine.Vector3.up.z;
						}
						float x14 = vector5.x;
						float y13 = vector5.y;
						num12 = vector5.z;
						num10 = y13;
						num11 = x14;
					}
					if ((((uint)options.lockRotationAxis >> 2) & 1) << 2 != 0)
					{
						global::UnityEngine.Vector3 vector6 = transform.InverseTransformPoint(new global::UnityEngine.Vector3
						{
							x = num11,
							y = num10,
							z = num12
						});
						global::UnityEngine.Vector3 vector7 = transform.TransformPoint(new global::UnityEngine.Vector3
						{
							y = vector6.y,
							z = ((!(vector6.z < 0f)) ? vector6.z : (-vector6.z))
						});
						float z8 = vector7.z;
						float x15 = vector7.x;
						num10 = vector7.y;
						num11 = x15;
						num12 = z8;
					}
					if ((((uint)options.lockRotationAxis >> 3) & 1) << 3 != 0)
					{
						global::UnityEngine.Vector3 vector8 = ((!options.useLocalPosition) ? transform : ((options.parent != null) ? options.parent : transform)).TransformDirection(global::UnityEngine.Vector3.up);
						float x16 = vector8.x;
						float y14 = vector8.y;
						z7 = options.startupZRot;
						y10 = y14;
						x11 = x16;
					}
				}
				global::UnityEngine.Vector3 position3 = transform.position;
				if (options.mode == global::DG.Tweening.PathMode.Full3D)
				{
					float x17 = global::UnityEngine.Vector3.zero.x;
					float y15 = global::UnityEngine.Vector3.zero.y;
					float z9 = global::UnityEngine.Vector3.zero.z;
					if (!((num12 - position3.z - z9) * (num12 - position3.z - z9) + ((num11 - position3.x - x17) * (num11 - position3.x - x17) + (num10 - position3.y - y15) * (num10 - position3.y - y15)) < 9.9999994E-11f))
					{
						float num14 = num11 - position3.x;
						float num15 = num10 - position3.y;
						z10 = num12 - position3.z;
						y16 = num15;
						x18 = num14;
					}
					else
					{
						global::UnityEngine.Vector3 forward = transform.forward;
						float x19 = forward.x;
						float y17 = forward.y;
						z10 = forward.z;
						y16 = y17;
						x18 = x19;
					}
					quaternion = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
					{
						x = x18,
						y = y16,
						z = z10
					}, new global::UnityEngine.Vector3
					{
						x = x11,
						y = y10,
						z = z7
					});
					float x20 = quaternion.x;
					float y18 = quaternion.y;
					float w = quaternion.w;
					num3 = quaternion.z;
					num4 = w;
					num2 = y18;
					num = x20;
				}
				else
				{
					float num16 = global::DG.Tweening.Core.Utils.Angle2D(position3, new global::UnityEngine.Vector3
					{
						x = num11,
						y = num10,
						z = num12
					});
					float num17;
					int value;
					if (options.mode != global::DG.Tweening.PathMode.Sidescroller2D)
					{
						num17 = ((!(num16 < 0f)) ? num16 : (num16 + 360f));
						value = 0;
					}
					else
					{
						int num18 = ((num11 < transform.position.x) ? 1078530011 : 0);
						num17 = ((((!(num16 < 0f)) ? num16 : (num16 + 360f)) < 270f && ((!(num16 < 0f)) ? num16 : (num16 + 360f)) > 90f) ? (180f - ((!(num16 < 0f)) ? num16 : (num16 + 360f))) : ((!(num16 < 0f)) ? num16 : (num16 + 360f)));
						value = num18;
					}
					global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
					{
						y = global::System.BitConverter.Int32BitsToSingle(value),
						z = num17 * ((float)3.141592653589793 / 180f)
					} * 57.29578f);
					float x21 = quaternion2.x;
					float y19 = quaternion2.y;
					float w2 = quaternion2.w;
					num3 = quaternion2.z;
					num4 = w2;
					num2 = y19;
					num = x21;
				}
			}
			IL_120c:
			if (options.hasCustomForwardDirection)
			{
				float num19 = num2 * options.forward.z + (num4 * options.forward.x + num * options.forward.w) - num3 * options.forward.y;
				float num20 = num3 * options.forward.x + (num4 * options.forward.y + num2 * options.forward.w) - num * options.forward.z;
				float num21 = num * options.forward.y + (num4 * options.forward.z + num3 * options.forward.w) - num2 * options.forward.x;
				num4 = num4 * options.forward.w - num * options.forward.x - num2 * options.forward.y - num3 * options.forward.z;
				num3 = num21;
				num2 = num20;
				num = num19;
			}
			if (!options.isRigidbody)
			{
				transform.rotation = new global::UnityEngine.Quaternion
				{
					x = num,
					y = num2,
					z = num3,
					w = num4
				};
			}
			else
			{
				((global::UnityEngine.Rigidbody)t.target).rotation = new global::UnityEngine.Quaternion
				{
					x = num,
					y = num2,
					z = num3,
					w = num4
				};
			}
			return;
			IL_0211:
			global::UnityEngine.Vector3 position4 = transform.position;
			global::UnityEngine.Vector3 up3 = transform.up;
			float num22 = num6 - position4.x;
			float num23 = num5 - position4.y;
			float num24 = z - position4.z;
			float x22 = up3.x;
			float y20 = up3.y;
			z7 = up3.z;
			y10 = y20;
			x11 = x22;
			z10 = num24;
			y16 = num23;
			x18 = num22;
			quaternion = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = x18,
				y = y16,
				z = z10
			}, new global::UnityEngine.Vector3
			{
				x = x11,
				y = y10,
				z = z7
			});
			float x23 = quaternion.x;
			float y21 = quaternion.y;
			float w3 = quaternion.w;
			num3 = quaternion.z;
			num4 = w3;
			num2 = y21;
			num = x23;
			goto IL_120c;
		}
	}
}
