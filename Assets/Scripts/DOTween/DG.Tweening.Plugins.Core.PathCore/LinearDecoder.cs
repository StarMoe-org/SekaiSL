using System;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
	internal class LinearDecoder : ABSPathDecoder
	{
		internal override void FinalizePath(Path p, global::UnityEngine.Vector3[] wps, bool isClosedPath)
		{
			p.controlPoints = null;
			p.subdivisions = p.subdivisionsXSegment * wps.Length;
			SetTimeToLengthTables(p, 0);
		}

		internal override global::UnityEngine.Vector3 GetPoint(float perc, global::UnityEngine.Vector3[] wps, Path p, ControlPoint[] controlPoints)
		{
			float x3;
			float y3;
			float z3;
			if (!(perc <= 0f))
			{
				float[] timesTable = p.timesTable;
				int num = timesTable.Length;
				int num3;
				int num4;
				long num5;
				long num6;
				if (num >= 2)
				{
					long num2 = 0L;
					num3 = 0;
					while (true)
					{
						if (!(timesTable[(nint)(num2 + 1L)] >= perc))
						{
							if ((uint)num + -1L != num2 + 1L)
							{
								num2++;
								num3++;
								continue;
							}
							num3 = 0;
							num4 = 0;
							num5 = 0L;
							num6 = 0L;
							break;
						}
						num4 = num3 + 1;
						num5 = num3;
						num6 = (uint)(num3 + 1);
						break;
					}
				}
				else
				{
					num3 = 0;
					num4 = 0;
					num5 = 0L;
					num6 = 0L;
				}
				if ((uint)num3 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num7 = wps.Length;
				if ((uint)num3 >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num4 >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float num8 = timesTable[(nint)num5];
				float length = p.length;
				float x = wps[(nint)num5].x;
				float y = wps[(nint)num5].y;
				float z = wps[(nint)num5].z;
				float x2 = wps[(nint)num6].x;
				float y2 = wps[(nint)num6].y;
				float z2 = wps[(nint)num6].z;
				p.linearWPIndex = num4;
				float num9;
				float num10;
				float num11;
				if (!((z2 - z) * (z2 - z) + ((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > length * (perc - num8) * (length * (perc - num8))))
				{
					num9 = x2 - x;
					num10 = y2 - y;
					num11 = z2 - z;
				}
				else
				{
					float num12 = (x2 - x) / (float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y))) * (length * (perc - num8));
					float num13 = (y2 - y) / (float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y))) * (length * (perc - num8));
					num11 = length * (perc - num8) * ((z2 - z) / (float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y))));
					num10 = num13;
					num9 = num12;
				}
				x3 = x + num9;
				y3 = y + num10;
				z3 = z + num11;
			}
			else
			{
				p.linearWPIndex = 1;
				if (wps.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				x3 = wps[0].x;
				y3 = wps[0].y;
				z3 = wps[0].z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x3,
				y = y3,
				z = z3
			};
		}

		internal void SetTimeToLengthTables(Path p, int subdivisions)
		{
			int num = p.wps.Length;
			float[] array = new float[num];
			global::UnityEngine.Vector3[] wps = p.wps;
			if (wps.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float[] array2;
			float length;
			if (num > 0)
			{
				float num2 = wps[0].x;
				float num3 = wps[0].y;
				float num4 = wps[0].z;
				long num5 = 0L;
				float num6 = 0f;
				float x;
				float y;
				float z;
				while (true)
				{
					x = wps[(nint)num5].x;
					y = wps[(nint)num5].y;
					z = wps[(nint)num5].z;
					array[(nint)num5] = (float)global::System.Math.Sqrt((z - num4) * (z - num4) + ((x - num2) * (x - num2) + (y - num3) * (y - num3)));
					if ((uint)num + -1L == num5)
					{
						break;
					}
					wps = p.wps;
					if (wps == null)
					{
						throw new global::System.NullReferenceException();
					}
					long num7 = num5 + 1L;
					num6 += (float)global::System.Math.Sqrt((z - num4) * (z - num4) + ((x - num2) * (x - num2) + (y - num3) * (y - num3)));
					num3 = y;
					num2 = x;
					num4 = z;
					num5 = num7;
				}
				array2 = new float[num];
				if (num < 2)
				{
					length = num6 + (float)global::System.Math.Sqrt((z - num4) * (z - num4) + ((x - num2) * (x - num2) + (y - num3) * (y - num3)));
				}
				else
				{
					int num8 = array.Length;
					long num9 = 0L;
					float num10 = 0f;
					while (true)
					{
						if ((uint)(num9 + 1L) >= (uint)num8)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num9 + 1L) >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float num11 = array[(nint)(num9 + 1L)];
						array2[(nint)(num9 + 1L)] = (num10 + num11) / (num6 + (float)global::System.Math.Sqrt((z - num4) * (z - num4) + ((x - num2) * (x - num2) + (y - num3) * (y - num3))));
						if ((uint)num + -1L == num9 + 1L)
						{
							break;
						}
						num9++;
						num10 += num11;
					}
					length = num6 + (float)global::System.Math.Sqrt((z - num4) * (z - num4) + ((x - num2) * (x - num2) + (y - num3) * (y - num3)));
				}
			}
			else
			{
				array2 = new float[num];
				length = 0f;
			}
			p.length = length;
			p.wpLengths = array;
			p.timesTable = array2;
		}

		internal void SetWaypointsLengths(Path p, int subdivisions)
		{
		}
	}
}
