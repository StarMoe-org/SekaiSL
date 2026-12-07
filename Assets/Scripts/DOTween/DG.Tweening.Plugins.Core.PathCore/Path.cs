using System;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
	[global::System.SerializableAttribute]
	public class Path
	{
		private static CatmullRomDecoder _catmullRomDecoder;

		private static LinearDecoder _linearDecoder;

		public float[] wpLengths;

		[global::UnityEngine.SerializeField]
		internal global::DG.Tweening.PathType type;

		[global::UnityEngine.SerializeField]
		internal int subdivisionsXSegment;

		[global::UnityEngine.SerializeField]
		internal int subdivisions;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Vector3[] wps;

		[global::UnityEngine.SerializeField]
		internal ControlPoint[] controlPoints;

		[global::UnityEngine.SerializeField]
		internal float length;

		[global::UnityEngine.SerializeField]
		internal bool isFinalized;

		[global::UnityEngine.SerializeField]
		internal float[] timesTable;

		[global::UnityEngine.SerializeField]
		internal float[] lengthsTable;

		internal int linearWPIndex = -1;

		private Path _incrementalClone;

		private int _incrementalIndex;

		private ABSPathDecoder _decoder;

		private bool _changed;

		internal global::UnityEngine.Vector3[] nonLinearDrawWps;

		internal global::UnityEngine.Vector3 targetPosition;

		internal global::UnityEngine.Vector3? lookAtPosition;

		internal global::UnityEngine.Color gizmoColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 0.7f
		};

		public Path(global::DG.Tweening.PathType type, global::UnityEngine.Vector3[] waypoints, int subdivisionsXSegment, global::UnityEngine.Color? gizmoColor = null)
		{
			this.type = type;
			this.subdivisionsXSegment = subdivisionsXSegment;
			if (gizmoColor.HasValue)
			{
				this.gizmoColor = ((global::UnityEngine.Color?)gizmoColor).Value;
			}
			AssignWaypoints(waypoints, cloneWps: true);
			AssignDecoder(type);
			if (global::DG.Tweening.DOTween.isUnityEditor)
			{
				global::DG.Tweening.DOTween.GizmosDelegates.Add(Draw);
			}
		}

		internal Path()
		{
		}

		internal void FinalizePath(bool isClosedPath, global::DG.Tweening.AxisConstraint lockPositionAxes, global::UnityEngine.Vector3 currTargetVal)
		{
			if (lockPositionAxes != global::DG.Tweening.AxisConstraint.None)
			{
				global::UnityEngine.Vector3[] array = wps;
				for (long num = 0L; num < array.Length; num++)
				{
					float x = array[(nint)num].x;
					float y = array[(nint)num].y;
					float z = array[(nint)num].z;
					array[(nint)num] = new global::UnityEngine.Vector3
					{
						x = (((((uint)lockPositionAxes >> 1) & 1) << 1 != 0) ? currTargetVal.x : x),
						y = (((((uint)lockPositionAxes >> 2) & 1) << 2 != 0) ? currTargetVal.y : y),
						z = (((((uint)lockPositionAxes >> 3) & 1) << 3 != 0) ? currTargetVal.z : z)
					};
					array = wps;
				}
			}
			_decoder.FinalizePath(this, wps, isClosedPath);
			isFinalized = true;
		}

		internal global::UnityEngine.Vector3 GetPoint(float perc, bool convertToConstantPerc = false)
		{
			float perc2 = (convertToConstantPerc ? ConvertToConstantPathPerc(perc) : perc);
			return _decoder.GetPoint(perc2, wps, this, controlPoints);
		}

		internal float ConvertToConstantPathPerc(float perc)
		{
			if (type != global::DG.Tweening.PathType.Linear)
			{
				float num;
				if (!(perc > 0f))
				{
					num = perc;
				}
				else if (!(perc < 1f))
				{
					num = perc;
				}
				else
				{
					float[] array = lengthsTable;
					int num2 = array.Length;
					float num3 = length;
					float num6;
					float num7;
					float num8;
					float num9;
					if (num2 >= 1)
					{
						float[] array2 = timesTable;
						long num4 = 0L;
						int num5 = 0;
						num6 = 0f;
						while (true)
						{
							if ((uint)num4 >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num7 = array[(nint)num4];
							num8 = array2[(nint)num4];
							if (!(num7 > num3 * perc))
							{
								if ((uint)num2 != num4 + 1L)
								{
									num4++;
									num5++;
									num6 = num8;
									continue;
								}
								num6 = num8;
								num8 = 0f;
								num7 = 0f;
								num9 = 0f;
								break;
							}
							num9 = ((num5 >= 1) ? array[num5 + -1] : 0f);
							break;
						}
					}
					else
					{
						num6 = 0f;
						num8 = 0f;
						num7 = 0f;
						num9 = 0f;
					}
					num = num6 + (num8 - num6) * ((num3 * perc - num9) / (num7 - num9));
				}
				if (num > 1f)
				{
					return 1f;
				}
				float num10 = num;
				float num11 = 0f;
				float num12 = num10;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				return (num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 > num11)) ? num11 : num12)))));
			}
			return perc;
		}

		internal int GetWaypointIndexFromPerc(float perc, bool isMovingForward)
		{
			if (!(perc >= 1f))
			{
				if (!(perc <= 0f))
				{
					float[] array = wpLengths;
					int num = array.Length;
					if (num < 1)
					{
						return 0;
					}
					if (num != 1)
					{
						float num2 = length;
						float num3 = array[0] + 0f;
						long num4 = 0L;
						int num5 = 0;
						while (num3 < num2 * perc)
						{
							float num6 = array[(nint)(num4 + 1L)];
							if ((uint)(num + -1) != num4 + 1L)
							{
								num3 += num6;
								num4++;
								num5++;
								continue;
							}
							return num + -1 - (isMovingForward ? 1 : 0);
						}
						return num5 - (((num3 > num2 * perc && isMovingForward) ? 1 : 0) & 1);
					}
					return num + -1 - (isMovingForward ? 1 : 0);
				}
				return 0;
			}
			return wps.Length + -1;
		}

		internal static global::UnityEngine.Vector3[] GetDrawPoints(Path p, int drawSubdivisionsXSegment)
		{
			global::UnityEngine.Vector3[] array = p.wps;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (p.type != global::DG.Tweening.PathType.Linear)
			{
				int num = array.Length;
				array = new global::UnityEngine.Vector3[num * drawSubdivisionsXSegment + 1];
				if ((uint)(num * drawSubdivisionsXSegment) >> 31 << 31 != 0)
				{
					return array;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					array[(nint)num3] = p.GetPoint((float)num2 / (float)(num * drawSubdivisionsXSegment));
					if (num2 + 1 > num * drawSubdivisionsXSegment)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				return array;
			}
			return array;
		}

		internal static void RefreshNonLinearDrawWps(Path p)
		{
			int num = p.wps.Length;
			global::UnityEngine.Vector3[] array = p.nonLinearDrawWps;
			if (array != null && (1 | ((((num & 0x7FFFFFFF) * 5) & 0x7FFFFFFF) << 1)) == array.Length)
			{
				if ((uint)(num * 10) >> 31 << 31 != 0)
				{
					return;
				}
			}
			else
			{
				int num2 = (int)((uint)(num * 10) >> 31 << 31);
				p.nonLinearDrawWps = new global::UnityEngine.Vector3[1 | ((((num & 0x7FFFFFFF) * 5) & 0x7FFFFFFF) << 1)];
				if (num2 != 0)
				{
					return;
				}
			}
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				int num5 = ((num & 0x7FFFFFFF) * 5) & 0x7FFFFFFF;
				global::UnityEngine.Vector3 point = p.GetPoint((float)num3 / (float)(num * 10));
				p.nonLinearDrawWps[(nint)num4] = point;
				if ((1L | ((ulong)(uint)num5 << 1)) == (ulong)(num4 + 1L))
				{
					break;
				}
				num3++;
				num4++;
			}
		}

		internal void Destroy()
		{
			if (global::DG.Tweening.DOTween.isUnityEditor)
			{
				bool flag = global::DG.Tweening.DOTween.GizmosDelegates.Remove(Draw);
			}
			wps = null;
			lengthsTable = null;
			timesTable = null;
			wpLengths = null;
			nonLinearDrawWps = null;
			isFinalized = false;
		}

		internal Path CloneIncremental(int loopIncrement)
		{
			Path incrementalClone = _incrementalClone;
			if (incrementalClone != null)
			{
				if (_incrementalIndex == loopIncrement)
				{
					return incrementalClone;
				}
				incrementalClone.Destroy();
			}
			global::UnityEngine.Vector3[] array = wps;
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = array[0].x;
			float y = array[0].y;
			float z = array[0].z;
			float x2 = array[num + -1].x;
			float y2 = array[num + -1].y;
			float z2 = array[num + -1].z;
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Vector3[] array3 = wps;
					if ((uint)num2 >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x3 = array3[(nint)num2].x;
					float y3 = array3[(nint)num2].y;
					float z3 = array3[(nint)num2].z;
					array2[(nint)num2] = new global::UnityEngine.Vector3
					{
						x = (x2 - x) * (float)loopIncrement + x3,
						y = (y2 - y) * (float)loopIncrement + y3,
						z = (z2 - z) * (float)loopIncrement + z3
					};
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			int num3 = controlPoints.Length;
			ControlPoint[] array4 = new ControlPoint[num3];
			if (num3 >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					ControlPoint[] array5 = controlPoints;
					if ((uint)num4 >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num4 >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x4 = array5[(nint)num4].a.x;
					float y4 = array5[(nint)num4].a.y;
					float z4 = array5[(nint)num4].a.z;
					float x5 = array5[(nint)num4].b.x;
					float y5 = array5[(nint)num4].b.y;
					float z5 = array5[(nint)num4].b.z;
					array4[(nint)num4] = new ControlPoint
					{
						a = 
						{
							x = (x2 - x) * (float)loopIncrement + x4,
							y = (y2 - y) * (float)loopIncrement + y4,
							z = (z2 - z) * (float)loopIncrement + z4
						},
						b = 
						{
							x = (x2 - x) * (float)loopIncrement + x5,
							y = (y2 - y) * (float)loopIncrement + y5,
							z = (z2 - z) * (float)loopIncrement + z5
						}
					};
					if ((uint)num3 == num4 + 1L)
					{
						break;
					}
					num4++;
				}
			}
			global::UnityEngine.Vector3[] array6 = nonLinearDrawWps;
			global::UnityEngine.Vector3[] array7;
			if (array6 != null)
			{
				int num5 = array6.Length;
				array7 = new global::UnityEngine.Vector3[num5];
				if (num5 >= 1)
				{
					long num6 = 0L;
					while (true)
					{
						global::UnityEngine.Vector3[] array8 = nonLinearDrawWps;
						if ((uint)num6 >= (uint)array8.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num6 >= (uint)array7.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x6 = array8[(nint)num6].x;
						float y6 = array8[(nint)num6].y;
						float z6 = array8[(nint)num6].z;
						array7[(nint)num6] = new global::UnityEngine.Vector3
						{
							x = (x2 - x) * (float)loopIncrement + x6,
							y = (y2 - y) * (float)loopIncrement + y6,
							z = (z2 - z) * (float)loopIncrement + z6
						};
						if ((uint)num5 == num6 + 1L)
						{
							break;
						}
						num6++;
					}
				}
			}
			else
			{
				array7 = null;
			}
			_incrementalClone = new Path();
			Path incrementalClone2 = _incrementalClone;
			_incrementalIndex = loopIncrement;
			global::DG.Tweening.PathType pathType = type;
			int num7 = subdivisionsXSegment;
			incrementalClone2.type = pathType;
			incrementalClone2.subdivisionsXSegment = num7;
			int num8 = subdivisions;
			incrementalClone2.wps = array2;
			incrementalClone2.subdivisions = num8;
			_incrementalClone.controlPoints = array4;
			if (global::DG.Tweening.DOTween.isUnityEditor)
			{
				global::DG.Tweening.DOTween.GizmosDelegates.Add(_incrementalClone.Draw);
			}
			Path incrementalClone3 = _incrementalClone;
			incrementalClone3.length = length;
			incrementalClone3.wpLengths = wpLengths;
			_incrementalClone.timesTable = timesTable;
			_incrementalClone.lengthsTable = lengthsTable;
			_incrementalClone._decoder = _decoder;
			_incrementalClone.nonLinearDrawWps = array7;
			_incrementalClone.targetPosition = targetPosition;
			_incrementalClone.lookAtPosition = lookAtPosition;
			incrementalClone = _incrementalClone;
			incrementalClone.isFinalized = true;
			return incrementalClone;
		}

		internal void AssignWaypoints(global::UnityEngine.Vector3[] newWps, bool cloneWps = false)
		{
			if (cloneWps)
			{
				int num = newWps.Length;
				wps = new global::UnityEngine.Vector3[num];
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)newWps.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector3[] array = wps;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = newWps[(nint)num2];
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			else
			{
				wps = newWps;
			}
		}

		internal void AssignDecoder(global::DG.Tweening.PathType pathType)
		{
			type = pathType;
			ABSPathDecoder decoder;
			if (pathType != global::DG.Tweening.PathType.Linear)
			{
				if (_catmullRomDecoder == null)
				{
					_catmullRomDecoder = new CatmullRomDecoder();
				}
				decoder = _catmullRomDecoder;
			}
			else
			{
				LinearDecoder linearDecoder = _linearDecoder;
				if (linearDecoder != null)
				{
					decoder = linearDecoder;
				}
				else
				{
					_linearDecoder = new LinearDecoder();
					decoder = _linearDecoder;
				}
			}
			_decoder = decoder;
		}

		internal void Draw()
		{
			Draw(this);
		}

		private static void Draw(Path p)
		{
			if (p.timesTable == null)
			{
				return;
			}
			float r = p.gizmoColor.r;
			global::UnityEngine.Color color = p.gizmoColor;
			float g = p.gizmoColor.g;
			float b = p.gizmoColor.b;
			float a = p.gizmoColor.a;
			global::UnityEngine.Gizmos.color = color;
			int num = p.wps.Length;
			bool changed = p._changed;
			global::DG.Tweening.PathType pathType = p.type;
			if (changed)
			{
				p._changed = false;
				if (pathType != global::DG.Tweening.PathType.Linear)
				{
					goto IL_0151;
				}
			}
			else if (pathType != global::DG.Tweening.PathType.Linear)
			{
				if (p.nonLinearDrawWps != null)
				{
					goto IL_018c;
				}
				p._changed = false;
				goto IL_0151;
			}
			goto IL_03c2;
			IL_0151:
			RefreshNonLinearDrawWps(p);
			if (p.type != global::DG.Tweening.PathType.Linear)
			{
				goto IL_018c;
			}
			IL_03c2:
			global::UnityEngine.Vector3[] array = p.wps;
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num > 0)
			{
				float x = array[0].x;
				float y = array[0].y;
				float z = array[0].z;
				long num2 = 0L;
				while (true)
				{
					float x2 = array[(nint)num2].x;
					global::UnityEngine.Vector3 vector = array[(nint)num2];
					float y2 = array[(nint)num2].y;
					float z2 = array[(nint)num2].z;
					global::UnityEngine.Gizmos.DrawLine(vector, new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					});
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					array = p.wps;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					num2++;
					x = x2;
					y = y2;
					z = z2;
				}
			}
			else
			{
				global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a * 0.5f
				};
				goto IL_06c3;
			}
			IL_057b:
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a * 0.5f
			};
			if (num >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.Gizmos.DrawSphere(p.wps[(nint)num3], 0.075f);
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num3++;
				}
			}
			IL_06c3:
			if (((global::UnityEngine.Vector3?)p.lookAtPosition).HasValue)
			{
				global::UnityEngine.Vector3 value = p.lookAtPosition.Value;
				global::UnityEngine.Gizmos.DrawLine(p.targetPosition, value);
				global::UnityEngine.Gizmos.DrawWireSphere(value, 0.075f);
			}
			return;
			IL_018c:
			global::UnityEngine.Vector3[] array2 = p.nonLinearDrawWps;
			int num4 = array2.Length;
			if (num4 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num4 > 1)
			{
				float x3 = array2[0].x;
				float y3 = array2[0].y;
				float z3 = array2[0].z;
				long num5 = 1L;
				long num6 = 0L;
				while (true)
				{
					if ((uint)num5 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x4 = array2[(nint)(num6 + 1L)].x;
					global::UnityEngine.Vector3 vector2 = array2[(nint)(num6 + 1L)];
					float y4 = array2[(nint)(num6 + 1L)].y;
					float z4 = array2[(nint)(num6 + 1L)].z;
					global::UnityEngine.Gizmos.DrawLine(vector2, new global::UnityEngine.Vector3
					{
						x = x3,
						y = y3,
						z = z3
					});
					if ((uint)num4 == num5 + 1L)
					{
						break;
					}
					array2 = p.nonLinearDrawWps;
					num5++;
					num6++;
					x3 = x4;
					y3 = y4;
					z3 = z4;
				}
			}
			goto IL_057b;
		}
	}
}
