using System;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
	internal class CatmullRomDecoder : ABSPathDecoder
	{
		internal override void FinalizePath(Path p, global::UnityEngine.Vector3[] wps, bool isClosedPath)
		{
			int num = wps.Length;
			ControlPoint[] array = p.controlPoints;
			while (true)
			{
				if (array != null)
				{
					if (array.Length != 2)
					{
						array = null;
						continue;
					}
					break;
				}
				p.controlPoints = new ControlPoint[2];
				array = p.controlPoints;
				break;
			}
			if (isClosedPath)
			{
				if ((uint)(num + -2) >= (uint)wps.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3 a = wps[num + -2];
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
				array[0] = new ControlPoint
				{
					a = a,
					b = zero
				};
				if (1u >= (uint)wps.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ControlPoint[] controlPoints = p.controlPoints;
				if (1u >= (uint)controlPoints.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3 a2 = wps[1];
				global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
				controlPoints[1] = new ControlPoint
				{
					a = a2,
					b = zero2
				};
				int subdivisionsXSegment = p.subdivisionsXSegment;
				p.subdivisions = subdivisionsXSegment * num;
				SetTimeToLengthTables(p, subdivisionsXSegment * num);
				SetWaypointsLengths(p, p.subdivisionsXSegment);
				return;
			}
			if (1u >= (uint)wps.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector3 a3 = wps[1];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector3 zero3 = global::UnityEngine.Vector3.zero;
			array[0] = new ControlPoint
			{
				a = a3,
				b = zero3
			};
			int num2 = wps.Length;
			if ((uint)(num + -1) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(num + -2) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			ControlPoint[] controlPoints2 = p.controlPoints;
			if (1u >= (uint)controlPoints2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = wps[num + -1].x;
			float y = wps[num + -1].y;
			float z = wps[num + -1].z;
			float z2 = wps[num + -2].z;
			float x2 = wps[num + -2].x;
			float y2 = wps[num + -2].y;
			global::UnityEngine.Vector3 zero4 = global::UnityEngine.Vector3.zero;
			controlPoints2[1] = new ControlPoint
			{
				a = 
				{
					x = x + (x - x2),
					y = y + (y - y2),
					z = z + (z - z2)
				},
				b = zero4
			};
			int subdivisionsXSegment2 = p.subdivisionsXSegment;
			p.subdivisions = subdivisionsXSegment2 * num;
			SetTimeToLengthTables(p, subdivisionsXSegment2 * num);
			SetWaypointsLengths(p, p.subdivisionsXSegment);
		}

		internal override global::UnityEngine.Vector3 GetPoint(float perc, global::UnityEngine.Vector3[] wps, Path p, ControlPoint[] controlPoints)
		{
			int num = wps.Length;
			int num2 = num + -2;
			int num3;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			int num5;
			if (num2 > num3)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					if (num6 != num6)
					{
						goto IL_164f;
					}
					num5 = ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue));
				}
			}
			else
			{
				num5 = num + -2;
			}
			if (num5 == 0)
			{
				goto IL_164f;
			}
			int num7 = wps.Length;
			int num8 = num + -2;
			int num9;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num9 = int.MinValue;
			}
			else
			{
				float num10 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			int num11;
			if (num8 > num9)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num11 = int.MinValue;
				}
				else
				{
					float num12 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
				}
			}
			else
			{
				num11 = num + -2;
			}
			if ((uint)(num11 + -1) >= (uint)num7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num13 = num + -2;
			int num14;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num14 = int.MinValue;
			}
			else
			{
				float num15 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
			}
			int num16;
			if (num13 > num14)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num16 = int.MinValue;
				}
				else
				{
					float num17 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
				}
			}
			else
			{
				num16 = num + -2;
			}
			if ((uint)num16 >= (uint)num7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num18 = num + -2;
			int num19;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num19 = int.MinValue;
			}
			else
			{
				float num20 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
			}
			int num21;
			if (num18 > num19)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num21 = int.MinValue;
				}
				else
				{
					float num22 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
				}
			}
			else
			{
				num21 = num + -2;
			}
			if ((uint)(num21 + 1) >= (uint)num7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num23 = num + -2;
			int num24;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num24 = int.MinValue;
			}
			else
			{
				float num25 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
			}
			int num26;
			if (num23 > num24)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num26 = int.MinValue;
				}
				else
				{
					float num27 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num26 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0);
				}
			}
			else
			{
				num26 = num + -2;
			}
			float x = wps[num26 + -1].x;
			int num28 = num + -2;
			int num29;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num29 = int.MinValue;
			}
			else
			{
				float num30 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num29 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
			}
			int num31;
			if (num28 > num29)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num31 = int.MinValue;
				}
				else
				{
					float num32 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num31 = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
				}
			}
			else
			{
				num31 = num + -2;
			}
			float y = wps[num31 + -1].y;
			int num33 = num + -2;
			int num34;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num34 = int.MinValue;
			}
			else
			{
				float num35 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num34 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
			}
			int num36;
			if (num33 > num34)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num36 = int.MinValue;
				}
				else
				{
					float num37 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num36 = ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
				}
			}
			else
			{
				num36 = num + -2;
			}
			float z = wps[num36 + -1].z;
			int num38 = num + -2;
			int num39;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num39 = int.MinValue;
			}
			else
			{
				float num40 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num39 = ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0);
			}
			int num41;
			if (num38 > num39)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num41 = int.MinValue;
				}
				else
				{
					float num42 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num41 = ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0);
				}
			}
			else
			{
				num41 = num + -2;
			}
			float x2 = wps[num41].x;
			int num43 = num + -2;
			int num44;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num44 = int.MinValue;
			}
			else
			{
				float num45 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num44 = ((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0);
			}
			int num46;
			if (num43 > num44)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num46 = int.MinValue;
				}
				else
				{
					float num47 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num46 = ((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0);
				}
			}
			else
			{
				num46 = num + -2;
			}
			float y2 = wps[num46].y;
			int num48 = num + -2;
			int num49;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num49 = int.MinValue;
			}
			else
			{
				float num50 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num49 = ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
			}
			int num51;
			if (num48 > num49)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num51 = int.MinValue;
				}
				else
				{
					float num52 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num51 = ((num52 == num52) ? ((!(num52 < 2.1474836E+09f)) ? int.MaxValue : ((num52 > -2.1474836E+09f) ? ((int)num52) : int.MinValue)) : 0);
				}
			}
			else
			{
				num51 = num + -2;
			}
			float z2 = wps[num51].z;
			int num53 = num + -2;
			int num54;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num54 = int.MinValue;
			}
			else
			{
				float num55 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num54 = ((num55 == num55) ? ((!(num55 < 2.1474836E+09f)) ? int.MaxValue : ((num55 > -2.1474836E+09f) ? ((int)num55) : int.MinValue)) : 0);
			}
			int num56;
			if (num53 > num54)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num56 = int.MinValue;
				}
				else
				{
					float num57 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num56 = ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0);
				}
			}
			else
			{
				num56 = num + -2;
			}
			float x3 = wps[num56 + 1].x;
			int num58 = num + -2;
			int num59;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num59 = int.MinValue;
			}
			else
			{
				float num60 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num59 = ((num60 == num60) ? ((!(num60 < 2.1474836E+09f)) ? int.MaxValue : ((num60 > -2.1474836E+09f) ? ((int)num60) : int.MinValue)) : 0);
			}
			int num61;
			if (num58 > num59)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num61 = int.MinValue;
				}
				else
				{
					float num62 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num61 = ((num62 == num62) ? ((!(num62 < 2.1474836E+09f)) ? int.MaxValue : ((num62 > -2.1474836E+09f) ? ((int)num62) : int.MinValue)) : 0);
				}
			}
			else
			{
				num61 = num + -2;
			}
			float y3 = wps[num61 + 1].y;
			int num63 = num + -2;
			int num64;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num64 = int.MinValue;
			}
			else
			{
				float num65 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num64 = ((num65 == num65) ? ((!(num65 < 2.1474836E+09f)) ? int.MaxValue : ((num65 > -2.1474836E+09f) ? ((int)num65) : int.MinValue)) : 0);
			}
			int num66;
			if (num63 > num64)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num66 = int.MinValue;
				}
				else
				{
					float num67 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num66 = ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0);
				}
			}
			else
			{
				num66 = num + -2;
			}
			float z3 = wps[num66 + 1].z;
			int num68 = num + -2;
			int num69;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num69 = int.MinValue;
			}
			else
			{
				float num70 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num69 = ((num70 == num70) ? ((!(num70 < 2.1474836E+09f)) ? int.MaxValue : ((num70 > -2.1474836E+09f) ? ((int)num70) : int.MinValue)) : 0);
			}
			int num71;
			if (num68 > num69)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num71 = int.MinValue;
				}
				else
				{
					float num72 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num71 = ((num72 == num72) ? ((!(num72 < 2.1474836E+09f)) ? int.MaxValue : ((num72 > -2.1474836E+09f) ? ((int)num72) : int.MinValue)) : 0);
				}
			}
			else
			{
				num71 = num + -2;
			}
			if (num71 + 2 > num7 + -1)
			{
				goto IL_2514;
			}
			IL_437e:
			int num73 = num + -2;
			int num74;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num74 = int.MinValue;
			}
			else
			{
				float num75 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num74 = ((num75 == num75) ? ((!(num75 < 2.1474836E+09f)) ? int.MaxValue : ((num75 > -2.1474836E+09f) ? ((int)num75) : int.MinValue)) : 0);
			}
			int num76;
			if (num73 > num74)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num76 = int.MinValue;
				}
				else
				{
					float num77 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num76 = ((num77 == num77) ? ((!(num77 < 2.1474836E+09f)) ? int.MaxValue : ((num77 > -2.1474836E+09f) ? ((int)num77) : int.MinValue)) : 0);
				}
			}
			else
			{
				num76 = num + -2;
			}
			float x4 = wps[num76 + 2].x;
			int num78 = num + -2;
			int num79;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num79 = int.MinValue;
			}
			else
			{
				float num80 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num79 = ((num80 == num80) ? ((!(num80 < 2.1474836E+09f)) ? int.MaxValue : ((num80 > -2.1474836E+09f) ? ((int)num80) : int.MinValue)) : 0);
			}
			int num81;
			if (num78 > num79)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num81 = int.MinValue;
				}
				else
				{
					float num82 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num81 = ((num82 == num82) ? ((!(num82 < 2.1474836E+09f)) ? int.MaxValue : ((num82 > -2.1474836E+09f) ? ((int)num82) : int.MinValue)) : 0);
				}
			}
			else
			{
				num81 = num + -2;
			}
			float z4 = wps[num81 + 2].z;
			int num83 = num + -2;
			int num84;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num84 = int.MinValue;
			}
			else
			{
				float num85 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num84 = ((num85 == num85) ? ((!(num85 < 2.1474836E+09f)) ? int.MaxValue : ((num85 > -2.1474836E+09f) ? ((int)num85) : int.MinValue)) : 0);
			}
			int num86;
			if (num83 > num84)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num86 = int.MinValue;
				}
				else
				{
					float num87 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num86 = ((num87 == num87) ? ((!(num87 < 2.1474836E+09f)) ? int.MaxValue : ((num87 > -2.1474836E+09f) ? ((int)num87) : int.MinValue)) : 0);
				}
			}
			else
			{
				num86 = num + -2;
			}
			float y4 = wps[num86 + 2].y;
			global::UnityEngine.Vector3 result = default;
			float num88 = x2 + x2;
			float num89 = x3 - x;
			float num90 = (float)(num + -1) * perc;
			int num91 = num + -2;
			int num92;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num92 = int.MinValue;
			}
			else
			{
				float num93 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num92 = ((num93 == num93) ? ((!(num93 < 2.1474836E+09f)) ? int.MaxValue : ((num93 > -2.1474836E+09f) ? ((int)num93) : int.MinValue)) : 0);
			}
			int num94;
			if (num91 > num92)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num94 = int.MinValue;
				}
				else
				{
					float num95 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num94 = ((num95 == num95) ? ((!(num95 < 2.1474836E+09f)) ? int.MaxValue : ((num95 > -2.1474836E+09f) ? ((int)num95) : int.MinValue)) : 0);
				}
			}
			else
			{
				num94 = num + -2;
			}
			float num96 = num89 * (num90 - (float)num94);
			float num97 = x2 * 3f - x - x3 * 3f + x4;
			float num98 = (float)(num + -1) * perc;
			int num99 = num + -2;
			int num100;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num100 = int.MinValue;
			}
			else
			{
				float num101 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num100 = ((num101 == num101) ? ((!(num101 < 2.1474836E+09f)) ? int.MaxValue : ((num101 > -2.1474836E+09f) ? ((int)num101) : int.MinValue)) : 0);
			}
			int num102;
			if (num99 > num100)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num102 = int.MinValue;
				}
				else
				{
					float num103 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num102 = ((num103 == num103) ? ((!(num103 < 2.1474836E+09f)) ? int.MaxValue : ((num103 > -2.1474836E+09f) ? ((int)num103) : int.MinValue)) : 0);
				}
			}
			else
			{
				num102 = num + -2;
			}
			float num104 = num98 - (float)num102;
			float num105 = (float)(num + -1) * perc;
			int num106 = num + -2;
			int num107;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num107 = int.MinValue;
			}
			else
			{
				float num108 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num107 = ((num108 == num108) ? ((!(num108 < 2.1474836E+09f)) ? int.MaxValue : ((num108 > -2.1474836E+09f) ? ((int)num108) : int.MinValue)) : 0);
			}
			int num109;
			if (num106 > num107)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num109 = int.MinValue;
				}
				else
				{
					float num110 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num109 = ((num110 == num110) ? ((!(num110 < 2.1474836E+09f)) ? int.MaxValue : ((num110 > -2.1474836E+09f) ? ((int)num110) : int.MinValue)) : 0);
				}
			}
			else
			{
				num109 = num + -2;
			}
			float num111 = num105 - (float)num109;
			float num112 = (float)(num + -1) * perc;
			int num113 = num + -2;
			int num114;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num114 = int.MinValue;
			}
			else
			{
				float num115 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num114 = ((num115 == num115) ? ((!(num115 < 2.1474836E+09f)) ? int.MaxValue : ((num115 > -2.1474836E+09f) ? ((int)num115) : int.MinValue)) : 0);
			}
			int num116;
			if (num113 > num114)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num116 = int.MinValue;
				}
				else
				{
					float num117 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num116 = ((num117 == num117) ? ((!(num117 < 2.1474836E+09f)) ? int.MaxValue : ((num117 > -2.1474836E+09f) ? ((int)num117) : int.MinValue)) : 0);
				}
			}
			else
			{
				num116 = num + -2;
			}
			float num118 = num97 * (num104 * (num111 * (num112 - (float)num116)));
			float num119 = x + x + x2 * -5f + x3 * 4f - x4;
			float num120 = (float)(num + -1) * perc;
			int num121 = num + -2;
			int num122;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num122 = int.MinValue;
			}
			else
			{
				float num123 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num122 = ((num123 == num123) ? ((!(num123 < 2.1474836E+09f)) ? int.MaxValue : ((num123 > -2.1474836E+09f) ? ((int)num123) : int.MinValue)) : 0);
			}
			int num124;
			if (num121 > num122)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num124 = int.MinValue;
				}
				else
				{
					float num125 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num124 = ((num125 == num125) ? ((!(num125 < 2.1474836E+09f)) ? int.MaxValue : ((num125 > -2.1474836E+09f) ? ((int)num125) : int.MinValue)) : 0);
				}
			}
			else
			{
				num124 = num + -2;
			}
			float num126 = num120 - (float)num124;
			float num127 = (float)(num + -1) * perc;
			int num128 = num + -2;
			int num129;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num129 = int.MinValue;
			}
			else
			{
				float num130 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num129 = ((num130 == num130) ? ((!(num130 < 2.1474836E+09f)) ? int.MaxValue : ((num130 > -2.1474836E+09f) ? ((int)num130) : int.MinValue)) : 0);
			}
			int num131;
			if (num128 > num129)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num131 = int.MinValue;
				}
				else
				{
					float num132 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num131 = ((num132 == num132) ? ((!(num132 < 2.1474836E+09f)) ? int.MaxValue : ((num132 > -2.1474836E+09f) ? ((int)num132) : int.MinValue)) : 0);
				}
			}
			else
			{
				num131 = num + -2;
			}
			result.x = (num88 + (num96 + (num118 + num119 * (num126 * (num127 - (float)num131))))) * 0.5f;
			float num133 = y2 + y2;
			float num134 = y3 - y;
			float num135 = (float)(num + -1) * perc;
			int num136 = num + -2;
			int num137;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num137 = int.MinValue;
			}
			else
			{
				float num138 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num137 = ((num138 == num138) ? ((!(num138 < 2.1474836E+09f)) ? int.MaxValue : ((num138 > -2.1474836E+09f) ? ((int)num138) : int.MinValue)) : 0);
			}
			int num139;
			if (num136 > num137)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num139 = int.MinValue;
				}
				else
				{
					float num140 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num139 = ((num140 == num140) ? ((!(num140 < 2.1474836E+09f)) ? int.MaxValue : ((num140 > -2.1474836E+09f) ? ((int)num140) : int.MinValue)) : 0);
				}
			}
			else
			{
				num139 = num + -2;
			}
			float num141 = num134 * (num135 - (float)num139);
			float num142 = y2 * 3f - y - y3 * 3f + y4;
			float num143 = (float)(num + -1) * perc;
			int num144 = num + -2;
			int num145;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num145 = int.MinValue;
			}
			else
			{
				float num146 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num145 = ((num146 == num146) ? ((!(num146 < 2.1474836E+09f)) ? int.MaxValue : ((num146 > -2.1474836E+09f) ? ((int)num146) : int.MinValue)) : 0);
			}
			int num147;
			if (num144 > num145)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num147 = int.MinValue;
				}
				else
				{
					float num148 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num147 = ((num148 == num148) ? ((!(num148 < 2.1474836E+09f)) ? int.MaxValue : ((num148 > -2.1474836E+09f) ? ((int)num148) : int.MinValue)) : 0);
				}
			}
			else
			{
				num147 = num + -2;
			}
			float num149 = num143 - (float)num147;
			float num150 = (float)(num + -1) * perc;
			int num151 = num + -2;
			int num152;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num152 = int.MinValue;
			}
			else
			{
				float num153 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num152 = ((num153 == num153) ? ((!(num153 < 2.1474836E+09f)) ? int.MaxValue : ((num153 > -2.1474836E+09f) ? ((int)num153) : int.MinValue)) : 0);
			}
			int num154;
			if (num151 > num152)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num154 = int.MinValue;
				}
				else
				{
					float num155 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num154 = ((num155 == num155) ? ((!(num155 < 2.1474836E+09f)) ? int.MaxValue : ((num155 > -2.1474836E+09f) ? ((int)num155) : int.MinValue)) : 0);
				}
			}
			else
			{
				num154 = num + -2;
			}
			float num156 = num150 - (float)num154;
			float num157 = (float)(num + -1) * perc;
			int num158 = num + -2;
			int num159;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num159 = int.MinValue;
			}
			else
			{
				float num160 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num159 = ((num160 == num160) ? ((!(num160 < 2.1474836E+09f)) ? int.MaxValue : ((num160 > -2.1474836E+09f) ? ((int)num160) : int.MinValue)) : 0);
			}
			int num161;
			if (num158 > num159)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num161 = int.MinValue;
				}
				else
				{
					float num162 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num161 = ((num162 == num162) ? ((!(num162 < 2.1474836E+09f)) ? int.MaxValue : ((num162 > -2.1474836E+09f) ? ((int)num162) : int.MinValue)) : 0);
				}
			}
			else
			{
				num161 = num + -2;
			}
			float num163 = num142 * (num149 * (num156 * (num157 - (float)num161)));
			float num164 = y + y + y2 * -5f + y3 * 4f - y4;
			float num165 = (float)(num + -1) * perc;
			int num166 = num + -2;
			int num167;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num167 = int.MinValue;
			}
			else
			{
				float num168 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num167 = ((num168 == num168) ? ((!(num168 < 2.1474836E+09f)) ? int.MaxValue : ((num168 > -2.1474836E+09f) ? ((int)num168) : int.MinValue)) : 0);
			}
			int num169;
			if (num166 > num167)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num169 = int.MinValue;
				}
				else
				{
					float num170 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num169 = ((num170 == num170) ? ((!(num170 < 2.1474836E+09f)) ? int.MaxValue : ((num170 > -2.1474836E+09f) ? ((int)num170) : int.MinValue)) : 0);
				}
			}
			else
			{
				num169 = num + -2;
			}
			float num171 = num165 - (float)num169;
			float num172 = (float)(num + -1) * perc;
			int num173 = num + -2;
			int num174;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num174 = int.MinValue;
			}
			else
			{
				float num175 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num174 = ((num175 == num175) ? ((!(num175 < 2.1474836E+09f)) ? int.MaxValue : ((num175 > -2.1474836E+09f) ? ((int)num175) : int.MinValue)) : 0);
			}
			int num176;
			if (num173 > num174)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num176 = int.MinValue;
				}
				else
				{
					float num177 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num176 = ((num177 == num177) ? ((!(num177 < 2.1474836E+09f)) ? int.MaxValue : ((num177 > -2.1474836E+09f) ? ((int)num177) : int.MinValue)) : 0);
				}
			}
			else
			{
				num176 = num + -2;
			}
			result.y = (num133 + (num141 + (num163 + num164 * (num171 * (num172 - (float)num176))))) * 0.5f;
			float num178 = z2 + z2;
			float num179 = (float)(num + -1) * perc;
			int num180 = num + -2;
			int num181;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num181 = int.MinValue;
			}
			else
			{
				float num182 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num181 = ((num182 == num182) ? ((!(num182 < 2.1474836E+09f)) ? int.MaxValue : ((num182 > -2.1474836E+09f) ? ((int)num182) : int.MinValue)) : 0);
			}
			int num183;
			if (num180 > num181)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num183 = int.MinValue;
				}
				else
				{
					float num184 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num183 = ((num184 == num184) ? ((!(num184 < 2.1474836E+09f)) ? int.MaxValue : ((num184 > -2.1474836E+09f) ? ((int)num184) : int.MinValue)) : 0);
				}
			}
			else
			{
				num183 = num + -2;
			}
			float num185 = (num179 - (float)num183) * (z3 - z);
			float num186 = (float)(num + -1) * perc;
			int num187 = num + -2;
			int num188;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num188 = int.MinValue;
			}
			else
			{
				float num189 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num188 = ((num189 == num189) ? ((!(num189 < 2.1474836E+09f)) ? int.MaxValue : ((num189 > -2.1474836E+09f) ? ((int)num189) : int.MinValue)) : 0);
			}
			int num190;
			if (num187 > num188)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num190 = int.MinValue;
				}
				else
				{
					float num191 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num190 = ((num191 == num191) ? ((!(num191 < 2.1474836E+09f)) ? int.MaxValue : ((num191 > -2.1474836E+09f) ? ((int)num191) : int.MinValue)) : 0);
				}
			}
			else
			{
				num190 = num + -2;
			}
			float num192 = num186 - (float)num190;
			float num193 = (float)(num + -1) * perc;
			int num194 = num + -2;
			int num195;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num195 = int.MinValue;
			}
			else
			{
				float num196 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num195 = ((num196 == num196) ? ((!(num196 < 2.1474836E+09f)) ? int.MaxValue : ((num196 > -2.1474836E+09f) ? ((int)num196) : int.MinValue)) : 0);
			}
			int num197;
			if (num194 > num195)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num197 = int.MinValue;
				}
				else
				{
					float num198 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num197 = ((num198 == num198) ? ((!(num198 < 2.1474836E+09f)) ? int.MaxValue : ((num198 > -2.1474836E+09f) ? ((int)num198) : int.MinValue)) : 0);
				}
			}
			else
			{
				num197 = num + -2;
			}
			float num199 = num193 - (float)num197;
			float num200 = (float)(num + -1) * perc;
			int num201 = num + -2;
			int num202;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num202 = int.MinValue;
			}
			else
			{
				float num203 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num202 = ((num203 == num203) ? ((!(num203 < 2.1474836E+09f)) ? int.MaxValue : ((num203 > -2.1474836E+09f) ? ((int)num203) : int.MinValue)) : 0);
			}
			int num204;
			if (num201 > num202)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num204 = int.MinValue;
				}
				else
				{
					float num205 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num204 = ((num205 == num205) ? ((!(num205 < 2.1474836E+09f)) ? int.MaxValue : ((num205 > -2.1474836E+09f) ? ((int)num205) : int.MinValue)) : 0);
				}
			}
			else
			{
				num204 = num + -2;
			}
			float num206 = num192 * (num199 * (num200 - (float)num204)) * (z2 * 3f - z - z3 * 3f + z4);
			float num207 = (float)(num + -1) * perc;
			int num208 = num + -2;
			int num209;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num209 = int.MinValue;
			}
			else
			{
				float num210 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num209 = ((num210 == num210) ? ((!(num210 < 2.1474836E+09f)) ? int.MaxValue : ((num210 > -2.1474836E+09f) ? ((int)num210) : int.MinValue)) : 0);
			}
			int num211;
			if (num208 > num209)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num211 = int.MinValue;
				}
				else
				{
					float num212 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num211 = ((num212 == num212) ? ((!(num212 < 2.1474836E+09f)) ? int.MaxValue : ((num212 > -2.1474836E+09f) ? ((int)num212) : int.MinValue)) : 0);
				}
			}
			else
			{
				num211 = num + -2;
			}
			float num213 = num207 - (float)num211;
			float num214 = (float)(num + -1) * perc;
			int num215 = num + -2;
			int num216;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num216 = int.MinValue;
			}
			else
			{
				float num217 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num216 = ((num217 == num217) ? ((!(num217 < 2.1474836E+09f)) ? int.MaxValue : ((num217 > -2.1474836E+09f) ? ((int)num217) : int.MinValue)) : 0);
			}
			int num218;
			if (num215 > num216)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num218 = int.MinValue;
				}
				else
				{
					float num219 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num218 = ((num219 == num219) ? ((!(num219 < 2.1474836E+09f)) ? int.MaxValue : ((num219 > -2.1474836E+09f) ? ((int)num219) : int.MinValue)) : 0);
				}
			}
			else
			{
				num218 = num + -2;
			}
			result.z = (num178 + (num185 + (num206 + num213 * (num214 - (float)num218) * (z + z + z2 * -5f + z3 * 4f - z4)))) * 0.5f;
			return result;
			IL_164f:
			if (controlPoints.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num220 = wps.Length;
			int num221 = num + -2;
			int num222;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num222 = int.MinValue;
			}
			else
			{
				float num223 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num222 = ((num223 == num223) ? ((!(num223 < 2.1474836E+09f)) ? int.MaxValue : ((num223 > -2.1474836E+09f) ? ((int)num223) : int.MinValue)) : 0);
			}
			int num224;
			if (num221 > num222)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num224 = int.MinValue;
				}
				else
				{
					float num225 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num224 = ((num225 == num225) ? ((!(num225 < 2.1474836E+09f)) ? int.MaxValue : ((num225 > -2.1474836E+09f) ? ((int)num225) : int.MinValue)) : 0);
				}
			}
			else
			{
				num224 = num + -2;
			}
			if ((uint)num224 >= (uint)num220)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num226 = num + -2;
			int num227;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num227 = int.MinValue;
			}
			else
			{
				float num228 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num227 = ((num228 == num228) ? ((!(num228 < 2.1474836E+09f)) ? int.MaxValue : ((num228 > -2.1474836E+09f) ? ((int)num228) : int.MinValue)) : 0);
			}
			int num229;
			if (num226 > num227)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num229 = int.MinValue;
				}
				else
				{
					float num230 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num229 = ((num230 == num230) ? ((!(num230 < 2.1474836E+09f)) ? int.MaxValue : ((num230 > -2.1474836E+09f) ? ((int)num230) : int.MinValue)) : 0);
				}
			}
			else
			{
				num229 = num + -2;
			}
			if ((uint)(num229 + 1) >= (uint)num220)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			x = controlPoints[0].a.x;
			y = controlPoints[0].a.y;
			z = controlPoints[0].a.z;
			int num231 = num + -2;
			int num232;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num232 = int.MinValue;
			}
			else
			{
				float num233 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num232 = ((num233 == num233) ? ((!(num233 < 2.1474836E+09f)) ? int.MaxValue : ((num233 > -2.1474836E+09f) ? ((int)num233) : int.MinValue)) : 0);
			}
			int num234;
			if (num231 > num232)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num234 = int.MinValue;
				}
				else
				{
					float num235 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num234 = ((num235 == num235) ? ((!(num235 < 2.1474836E+09f)) ? int.MaxValue : ((num235 > -2.1474836E+09f) ? ((int)num235) : int.MinValue)) : 0);
				}
			}
			else
			{
				num234 = num + -2;
			}
			x2 = wps[num234].x;
			int num236 = num + -2;
			int num237;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num237 = int.MinValue;
			}
			else
			{
				float num238 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num237 = ((num238 == num238) ? ((!(num238 < 2.1474836E+09f)) ? int.MaxValue : ((num238 > -2.1474836E+09f) ? ((int)num238) : int.MinValue)) : 0);
			}
			int num239;
			if (num236 > num237)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num239 = int.MinValue;
				}
				else
				{
					float num240 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num239 = ((num240 == num240) ? ((!(num240 < 2.1474836E+09f)) ? int.MaxValue : ((num240 > -2.1474836E+09f) ? ((int)num240) : int.MinValue)) : 0);
				}
			}
			else
			{
				num239 = num + -2;
			}
			y2 = wps[num239].y;
			int num241 = num + -2;
			int num242;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num242 = int.MinValue;
			}
			else
			{
				float num243 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num242 = ((num243 == num243) ? ((!(num243 < 2.1474836E+09f)) ? int.MaxValue : ((num243 > -2.1474836E+09f) ? ((int)num243) : int.MinValue)) : 0);
			}
			int num244;
			if (num241 > num242)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num244 = int.MinValue;
				}
				else
				{
					float num245 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num244 = ((num245 == num245) ? ((!(num245 < 2.1474836E+09f)) ? int.MaxValue : ((num245 > -2.1474836E+09f) ? ((int)num245) : int.MinValue)) : 0);
				}
			}
			else
			{
				num244 = num + -2;
			}
			z2 = wps[num244].z;
			int num246 = num + -2;
			int num247;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num247 = int.MinValue;
			}
			else
			{
				float num248 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num247 = ((num248 == num248) ? ((!(num248 < 2.1474836E+09f)) ? int.MaxValue : ((num248 > -2.1474836E+09f) ? ((int)num248) : int.MinValue)) : 0);
			}
			int num249;
			if (num246 > num247)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num249 = int.MinValue;
				}
				else
				{
					float num250 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num249 = ((num250 == num250) ? ((!(num250 < 2.1474836E+09f)) ? int.MaxValue : ((num250 > -2.1474836E+09f) ? ((int)num250) : int.MinValue)) : 0);
				}
			}
			else
			{
				num249 = num + -2;
			}
			x3 = wps[num249 + 1].x;
			int num251 = num + -2;
			int num252;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num252 = int.MinValue;
			}
			else
			{
				float num253 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num252 = ((num253 == num253) ? ((!(num253 < 2.1474836E+09f)) ? int.MaxValue : ((num253 > -2.1474836E+09f) ? ((int)num253) : int.MinValue)) : 0);
			}
			int num254;
			if (num251 > num252)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num254 = int.MinValue;
				}
				else
				{
					float num255 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num254 = ((num255 == num255) ? ((!(num255 < 2.1474836E+09f)) ? int.MaxValue : ((num255 > -2.1474836E+09f) ? ((int)num255) : int.MinValue)) : 0);
				}
			}
			else
			{
				num254 = num + -2;
			}
			y3 = wps[num254 + 1].y;
			int num256 = num + -2;
			int num257;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num257 = int.MinValue;
			}
			else
			{
				float num258 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num257 = ((num258 == num258) ? ((!(num258 < 2.1474836E+09f)) ? int.MaxValue : ((num258 > -2.1474836E+09f) ? ((int)num258) : int.MinValue)) : 0);
			}
			int num259;
			if (num256 > num257)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num259 = int.MinValue;
				}
				else
				{
					float num260 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num259 = ((num260 == num260) ? ((!(num260 < 2.1474836E+09f)) ? int.MaxValue : ((num260 > -2.1474836E+09f) ? ((int)num260) : int.MinValue)) : 0);
				}
			}
			else
			{
				num259 = num + -2;
			}
			z3 = wps[num259 + 1].z;
			int num261 = num + -2;
			int num262;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num262 = int.MinValue;
			}
			else
			{
				float num263 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num262 = ((num263 == num263) ? ((!(num263 < 2.1474836E+09f)) ? int.MaxValue : ((num263 > -2.1474836E+09f) ? ((int)num263) : int.MinValue)) : 0);
			}
			int num264;
			if (num261 > num262)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num264 = int.MinValue;
				}
				else
				{
					float num265 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num264 = ((num265 == num265) ? ((!(num265 < 2.1474836E+09f)) ? int.MaxValue : ((num265 > -2.1474836E+09f) ? ((int)num265) : int.MinValue)) : 0);
				}
			}
			else
			{
				num264 = num + -2;
			}
			if (!(num264 + 2 > num220 + -1))
			{
				goto IL_437e;
			}
			IL_2514:
			float x5 = controlPoints[1].a.x;
			float z5 = controlPoints[1].a.z;
			float y5 = controlPoints[1].a.y;
			global::UnityEngine.Vector3 result2 = default;
			float num266 = x2 + x2;
			float num267 = x3 - x;
			float num268 = (float)(num + -1) * perc;
			int num269 = num + -2;
			int num270;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num270 = int.MinValue;
			}
			else
			{
				float num271 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num270 = ((num271 == num271) ? ((!(num271 < 2.1474836E+09f)) ? int.MaxValue : ((num271 > -2.1474836E+09f) ? ((int)num271) : int.MinValue)) : 0);
			}
			int num272;
			if (num269 > num270)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num272 = int.MinValue;
				}
				else
				{
					float num273 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num272 = ((num273 == num273) ? ((!(num273 < 2.1474836E+09f)) ? int.MaxValue : ((num273 > -2.1474836E+09f) ? ((int)num273) : int.MinValue)) : 0);
				}
			}
			else
			{
				num272 = num + -2;
			}
			float num274 = num267 * (num268 - (float)num272);
			float num275 = x2 * 3f - x - x3 * 3f + x5;
			float num276 = (float)(num + -1) * perc;
			int num277 = num + -2;
			int num278;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num278 = int.MinValue;
			}
			else
			{
				float num279 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num278 = ((num279 == num279) ? ((!(num279 < 2.1474836E+09f)) ? int.MaxValue : ((num279 > -2.1474836E+09f) ? ((int)num279) : int.MinValue)) : 0);
			}
			int num280;
			if (num277 > num278)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num280 = int.MinValue;
				}
				else
				{
					float num281 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num280 = ((num281 == num281) ? ((!(num281 < 2.1474836E+09f)) ? int.MaxValue : ((num281 > -2.1474836E+09f) ? ((int)num281) : int.MinValue)) : 0);
				}
			}
			else
			{
				num280 = num + -2;
			}
			float num282 = num276 - (float)num280;
			float num283 = (float)(num + -1) * perc;
			int num284 = num + -2;
			int num285;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num285 = int.MinValue;
			}
			else
			{
				float num286 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num285 = ((num286 == num286) ? ((!(num286 < 2.1474836E+09f)) ? int.MaxValue : ((num286 > -2.1474836E+09f) ? ((int)num286) : int.MinValue)) : 0);
			}
			int num287;
			if (num284 > num285)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num287 = int.MinValue;
				}
				else
				{
					float num288 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num287 = ((num288 == num288) ? ((!(num288 < 2.1474836E+09f)) ? int.MaxValue : ((num288 > -2.1474836E+09f) ? ((int)num288) : int.MinValue)) : 0);
				}
			}
			else
			{
				num287 = num + -2;
			}
			float num289 = num283 - (float)num287;
			float num290 = (float)(num + -1) * perc;
			int num291 = num + -2;
			int num292;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num292 = int.MinValue;
			}
			else
			{
				float num293 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num292 = ((num293 == num293) ? ((!(num293 < 2.1474836E+09f)) ? int.MaxValue : ((num293 > -2.1474836E+09f) ? ((int)num293) : int.MinValue)) : 0);
			}
			int num294;
			if (num291 > num292)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num294 = int.MinValue;
				}
				else
				{
					float num295 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num294 = ((num295 == num295) ? ((!(num295 < 2.1474836E+09f)) ? int.MaxValue : ((num295 > -2.1474836E+09f) ? ((int)num295) : int.MinValue)) : 0);
				}
			}
			else
			{
				num294 = num + -2;
			}
			float num296 = num275 * (num282 * (num289 * (num290 - (float)num294)));
			float num297 = x + x + x2 * -5f + x3 * 4f - x5;
			float num298 = (float)(num + -1) * perc;
			int num299 = num + -2;
			int num300;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num300 = int.MinValue;
			}
			else
			{
				float num301 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num300 = ((num301 == num301) ? ((!(num301 < 2.1474836E+09f)) ? int.MaxValue : ((num301 > -2.1474836E+09f) ? ((int)num301) : int.MinValue)) : 0);
			}
			int num302;
			if (num299 > num300)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num302 = int.MinValue;
				}
				else
				{
					float num303 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num302 = ((num303 == num303) ? ((!(num303 < 2.1474836E+09f)) ? int.MaxValue : ((num303 > -2.1474836E+09f) ? ((int)num303) : int.MinValue)) : 0);
				}
			}
			else
			{
				num302 = num + -2;
			}
			float num304 = num298 - (float)num302;
			float num305 = (float)(num + -1) * perc;
			int num306 = num + -2;
			int num307;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num307 = int.MinValue;
			}
			else
			{
				float num308 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num307 = ((num308 == num308) ? ((!(num308 < 2.1474836E+09f)) ? int.MaxValue : ((num308 > -2.1474836E+09f) ? ((int)num308) : int.MinValue)) : 0);
			}
			int num309;
			if (num306 > num307)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num309 = int.MinValue;
				}
				else
				{
					float num310 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num309 = ((num310 == num310) ? ((!(num310 < 2.1474836E+09f)) ? int.MaxValue : ((num310 > -2.1474836E+09f) ? ((int)num310) : int.MinValue)) : 0);
				}
			}
			else
			{
				num309 = num + -2;
			}
			result2.x = (num266 + (num274 + (num296 + num297 * (num304 * (num305 - (float)num309))))) * 0.5f;
			float num311 = y2 + y2;
			float num312 = y3 - y;
			float num313 = (float)(num + -1) * perc;
			int num314 = num + -2;
			int num315;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num315 = int.MinValue;
			}
			else
			{
				float num316 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num315 = ((num316 == num316) ? ((!(num316 < 2.1474836E+09f)) ? int.MaxValue : ((num316 > -2.1474836E+09f) ? ((int)num316) : int.MinValue)) : 0);
			}
			int num317;
			if (num314 > num315)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num317 = int.MinValue;
				}
				else
				{
					float num318 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num317 = ((num318 == num318) ? ((!(num318 < 2.1474836E+09f)) ? int.MaxValue : ((num318 > -2.1474836E+09f) ? ((int)num318) : int.MinValue)) : 0);
				}
			}
			else
			{
				num317 = num + -2;
			}
			float num319 = num312 * (num313 - (float)num317);
			float num320 = y2 * 3f - y - y3 * 3f + y5;
			float num321 = (float)(num + -1) * perc;
			int num322 = num + -2;
			int num323;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num323 = int.MinValue;
			}
			else
			{
				float num324 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num323 = ((num324 == num324) ? ((!(num324 < 2.1474836E+09f)) ? int.MaxValue : ((num324 > -2.1474836E+09f) ? ((int)num324) : int.MinValue)) : 0);
			}
			int num325;
			if (num322 > num323)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num325 = int.MinValue;
				}
				else
				{
					float num326 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num325 = ((num326 == num326) ? ((!(num326 < 2.1474836E+09f)) ? int.MaxValue : ((num326 > -2.1474836E+09f) ? ((int)num326) : int.MinValue)) : 0);
				}
			}
			else
			{
				num325 = num + -2;
			}
			float num327 = num321 - (float)num325;
			float num328 = (float)(num + -1) * perc;
			int num329 = num + -2;
			int num330;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num330 = int.MinValue;
			}
			else
			{
				float num331 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num330 = ((num331 == num331) ? ((!(num331 < 2.1474836E+09f)) ? int.MaxValue : ((num331 > -2.1474836E+09f) ? ((int)num331) : int.MinValue)) : 0);
			}
			int num332;
			if (num329 > num330)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num332 = int.MinValue;
				}
				else
				{
					float num333 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num332 = ((num333 == num333) ? ((!(num333 < 2.1474836E+09f)) ? int.MaxValue : ((num333 > -2.1474836E+09f) ? ((int)num333) : int.MinValue)) : 0);
				}
			}
			else
			{
				num332 = num + -2;
			}
			float num334 = num328 - (float)num332;
			float num335 = (float)(num + -1) * perc;
			int num336 = num + -2;
			int num337;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num337 = int.MinValue;
			}
			else
			{
				float num338 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num337 = ((num338 == num338) ? ((!(num338 < 2.1474836E+09f)) ? int.MaxValue : ((num338 > -2.1474836E+09f) ? ((int)num338) : int.MinValue)) : 0);
			}
			int num339;
			if (num336 > num337)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num339 = int.MinValue;
				}
				else
				{
					float num340 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num339 = ((num340 == num340) ? ((!(num340 < 2.1474836E+09f)) ? int.MaxValue : ((num340 > -2.1474836E+09f) ? ((int)num340) : int.MinValue)) : 0);
				}
			}
			else
			{
				num339 = num + -2;
			}
			float num341 = num320 * (num327 * (num334 * (num335 - (float)num339)));
			float num342 = y + y + y2 * -5f + y3 * 4f - y5;
			float num343 = (float)(num + -1) * perc;
			int num344 = num + -2;
			int num345;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num345 = int.MinValue;
			}
			else
			{
				float num346 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num345 = ((num346 == num346) ? ((!(num346 < 2.1474836E+09f)) ? int.MaxValue : ((num346 > -2.1474836E+09f) ? ((int)num346) : int.MinValue)) : 0);
			}
			int num347;
			if (num344 > num345)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num347 = int.MinValue;
				}
				else
				{
					float num348 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num347 = ((num348 == num348) ? ((!(num348 < 2.1474836E+09f)) ? int.MaxValue : ((num348 > -2.1474836E+09f) ? ((int)num348) : int.MinValue)) : 0);
				}
			}
			else
			{
				num347 = num + -2;
			}
			float num349 = num343 - (float)num347;
			float num350 = (float)(num + -1) * perc;
			int num351 = num + -2;
			int num352;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num352 = int.MinValue;
			}
			else
			{
				float num353 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num352 = ((num353 == num353) ? ((!(num353 < 2.1474836E+09f)) ? int.MaxValue : ((num353 > -2.1474836E+09f) ? ((int)num353) : int.MinValue)) : 0);
			}
			int num354;
			if (num351 > num352)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num354 = int.MinValue;
				}
				else
				{
					float num355 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num354 = ((num355 == num355) ? ((!(num355 < 2.1474836E+09f)) ? int.MaxValue : ((num355 > -2.1474836E+09f) ? ((int)num355) : int.MinValue)) : 0);
				}
			}
			else
			{
				num354 = num + -2;
			}
			result2.y = (num311 + (num319 + (num341 + num342 * (num349 * (num350 - (float)num354))))) * 0.5f;
			float num356 = z2 + z2;
			float num357 = (float)(num + -1) * perc;
			int num358 = num + -2;
			int num359;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num359 = int.MinValue;
			}
			else
			{
				float num360 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num359 = ((num360 == num360) ? ((!(num360 < 2.1474836E+09f)) ? int.MaxValue : ((num360 > -2.1474836E+09f) ? ((int)num360) : int.MinValue)) : 0);
			}
			int num361;
			if (num358 > num359)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num361 = int.MinValue;
				}
				else
				{
					float num362 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num361 = ((num362 == num362) ? ((!(num362 < 2.1474836E+09f)) ? int.MaxValue : ((num362 > -2.1474836E+09f) ? ((int)num362) : int.MinValue)) : 0);
				}
			}
			else
			{
				num361 = num + -2;
			}
			float num363 = (num357 - (float)num361) * (z3 - z);
			float num364 = (float)(num + -1) * perc;
			int num365 = num + -2;
			int num366;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num366 = int.MinValue;
			}
			else
			{
				float num367 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num366 = ((num367 == num367) ? ((!(num367 < 2.1474836E+09f)) ? int.MaxValue : ((num367 > -2.1474836E+09f) ? ((int)num367) : int.MinValue)) : 0);
			}
			int num368;
			if (num365 > num366)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num368 = int.MinValue;
				}
				else
				{
					float num369 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num368 = ((num369 == num369) ? ((!(num369 < 2.1474836E+09f)) ? int.MaxValue : ((num369 > -2.1474836E+09f) ? ((int)num369) : int.MinValue)) : 0);
				}
			}
			else
			{
				num368 = num + -2;
			}
			float num370 = num364 - (float)num368;
			float num371 = (float)(num + -1) * perc;
			int num372 = num + -2;
			int num373;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num373 = int.MinValue;
			}
			else
			{
				float num374 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num373 = ((num374 == num374) ? ((!(num374 < 2.1474836E+09f)) ? int.MaxValue : ((num374 > -2.1474836E+09f) ? ((int)num374) : int.MinValue)) : 0);
			}
			int num375;
			if (num372 > num373)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num375 = int.MinValue;
				}
				else
				{
					float num376 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num375 = ((num376 == num376) ? ((!(num376 < 2.1474836E+09f)) ? int.MaxValue : ((num376 > -2.1474836E+09f) ? ((int)num376) : int.MinValue)) : 0);
				}
			}
			else
			{
				num375 = num + -2;
			}
			float num377 = num371 - (float)num375;
			float num378 = (float)(num + -1) * perc;
			int num379 = num + -2;
			int num380;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num380 = int.MinValue;
			}
			else
			{
				float num381 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num380 = ((num381 == num381) ? ((!(num381 < 2.1474836E+09f)) ? int.MaxValue : ((num381 > -2.1474836E+09f) ? ((int)num381) : int.MinValue)) : 0);
			}
			int num382;
			if (num379 > num380)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num382 = int.MinValue;
				}
				else
				{
					float num383 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num382 = ((num383 == num383) ? ((!(num383 < 2.1474836E+09f)) ? int.MaxValue : ((num383 > -2.1474836E+09f) ? ((int)num383) : int.MinValue)) : 0);
				}
			}
			else
			{
				num382 = num + -2;
			}
			float num384 = num370 * (num377 * (num378 - (float)num382)) * (z2 * 3f - z - z3 * 3f + z5);
			float num385 = (float)(num + -1) * perc;
			int num386 = num + -2;
			int num387;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num387 = int.MinValue;
			}
			else
			{
				float num388 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num387 = ((num388 == num388) ? ((!(num388 < 2.1474836E+09f)) ? int.MaxValue : ((num388 > -2.1474836E+09f) ? ((int)num388) : int.MinValue)) : 0);
			}
			int num389;
			if (num386 > num387)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num389 = int.MinValue;
				}
				else
				{
					float num390 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num389 = ((num390 == num390) ? ((!(num390 < 2.1474836E+09f)) ? int.MaxValue : ((num390 > -2.1474836E+09f) ? ((int)num390) : int.MinValue)) : 0);
				}
			}
			else
			{
				num389 = num + -2;
			}
			float num391 = num385 - (float)num389;
			float num392 = (float)(num + -1) * perc;
			int num393 = num + -2;
			int num394;
			if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
			{
				num394 = int.MinValue;
			}
			else
			{
				float num395 = (float)global::System.Math.Floor((float)(num + -1) * perc);
				num394 = ((num395 == num395) ? ((!(num395 < 2.1474836E+09f)) ? int.MaxValue : ((num395 > -2.1474836E+09f) ? ((int)num395) : int.MinValue)) : 0);
			}
			int num396;
			if (num393 > num394)
			{
				if ((float)global::System.Math.Floor((float)(num + -1) * perc) == float.PositiveInfinity)
				{
					num396 = int.MinValue;
				}
				else
				{
					float num397 = (float)global::System.Math.Floor((float)(num + -1) * perc);
					num396 = ((num397 == num397) ? ((!(num397 < 2.1474836E+09f)) ? int.MaxValue : ((num397 > -2.1474836E+09f) ? ((int)num397) : int.MinValue)) : 0);
				}
			}
			else
			{
				num396 = num + -2;
			}
			result2.z = (num356 + (num363 + (num384 + num391 * (num392 - (float)num396) * (z + z + z2 * -5f + z3 * 4f - z5)))) * 0.5f;
			return result2;
		}

		internal void SetTimeToLengthTables(Path p, int subdivisions)
		{
			float[] array = new float[subdivisions];
			float[] array2 = new float[subdivisions];
			global::UnityEngine.Vector3 point = GetPoint(0f, p.wps, p, p.controlPoints);
			if (subdivisions + 1 < 2)
			{
				p.length = 0f;
				p.timesTable = array;
				p.lengthsTable = array2;
				return;
			}
			float z = point.z;
			float x = point.x;
			float y = point.y;
			float num = x;
			float num2 = z;
			float num3 = 0f;
			long num4 = 8L;
			int num5 = 8;
			global::UnityEngine.Vector3 vector;
			while (true)
			{
				vector = GetPoint(perc: 1f / (float)subdivisions * (float)(num5 + -7), wps: p.wps, p: p, controlPoints: p.controlPoints);
				array[(nint)(num4 + -8L)] = 1f / (float)subdivisions * (float)(num5 + -7);
				array2[(nint)(num4 + -8L)] = num3 + (float)global::System.Math.Sqrt((vector.z - num2) * (vector.z - num2) + ((vector.x - num) * (vector.x - num) + (vector.y - y) * (vector.y - y)));
				if (num4 + -6L == (uint)(subdivisions + 1))
				{
					break;
				}
				int num6 = num5 + 1;
				long num7 = num4 + 1L;
				float num8 = num3 + (float)global::System.Math.Sqrt((vector.z - num2) * (vector.z - num2) + ((vector.x - num) * (vector.x - num) + (vector.y - y) * (vector.y - y)));
				float z2 = vector.z;
				float x2 = vector.x;
				y = vector.y;
				num = x2;
				num2 = z2;
				num3 = num8;
				num4 = num7;
				num5 = num6;
			}
			p.length = num3 + (float)global::System.Math.Sqrt((vector.z - num2) * (vector.z - num2) + ((vector.x - num) * (vector.x - num) + (vector.y - y) * (vector.y - y)));
			p.timesTable = array;
			p.lengthsTable = array2;
		}

		internal void SetWaypointsLengths(Path p, int subdivisions)
		{
			int num = p.wps.Length;
			float[] array = new float[num];
			array[0] = 0f;
			ControlPoint[] array2 = new ControlPoint[2];
			global::UnityEngine.Vector3[] array3 = new global::UnityEngine.Vector3[2];
			if (num >= 2)
			{
				long num2 = 1L;
				int num3 = 1;
				while (true)
				{
					if (array2.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector3[] wps;
					if (num2 == 1L)
					{
						global::UnityEngine.Vector3 a = p.controlPoints[0].a;
						array2[0].a = a;
						wps = p.wps;
					}
					else
					{
						global::UnityEngine.Vector3[] wps2 = p.wps;
						if ((uint)(num3 + -2) >= (uint)wps2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Vector3 a2 = wps2[(nint)(num2 + -2L)];
						array2[0].a = a2;
						wps = p.wps;
					}
					if ((uint)(num2 + -1L) >= (uint)wps.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num4 = array3.Length;
					if (num4 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[0] = wps[(nint)(num2 + -1L)];
					global::UnityEngine.Vector3[] wps3 = p.wps;
					if ((uint)num2 >= (uint)wps3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (1u >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[1] = wps3[(nint)num2];
					if (1u >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x;
					float y;
					float z;
					if (num2 == (uint)(num + -1))
					{
						ControlPoint[] controlPoints = p.controlPoints;
						x = controlPoints[1].a.x;
						y = controlPoints[1].a.y;
						z = controlPoints[1].a.z;
					}
					else
					{
						global::UnityEngine.Vector3[] wps4 = p.wps;
						x = wps4[(nint)(num2 + 1L)].x;
						y = wps4[(nint)(num2 + 1L)].y;
						z = wps4[(nint)(num2 + 1L)].z;
					}
					array2[1].a = new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
					global::UnityEngine.Vector3 point = GetPoint(0f, array3, p, array2);
					float num5;
					if (subdivisions + 1 < 2)
					{
						num5 = 0f;
					}
					else
					{
						float z2 = point.z;
						float x2 = point.x;
						float y2 = point.y;
						float num6 = x2;
						float num7 = z2;
						float num8 = 0f;
						int num9 = 0;
						global::UnityEngine.Vector3 point2;
						while (true)
						{
							point2 = GetPoint(1f / (float)subdivisions * (float)(num9 + 1), array3, p, array2);
							if (subdivisions == num9 + 1)
							{
								break;
							}
							int num10 = num9 + 1;
							float num11 = num8 + (float)global::System.Math.Sqrt((point2.z - num7) * (point2.z - num7) + ((point2.x - num6) * (point2.x - num6) + (point2.y - y2) * (point2.y - y2)));
							float z3 = point2.z;
							float x3 = point2.x;
							y2 = point2.y;
							num6 = x3;
							num7 = z3;
							num8 = num11;
							num9 = num10;
						}
						num5 = num8 + (float)global::System.Math.Sqrt((point2.z - num7) * (point2.z - num7) + ((point2.x - num6) * (point2.x - num6) + (point2.y - y2) * (point2.y - y2)));
					}
					array[(nint)num2] = num5;
					if (num2 + 1L == (uint)num)
					{
						break;
					}
					num2++;
					num3++;
				}
				p.wpLengths = array;
			}
			else
			{
				p.wpLengths = array;
			}
		}
	}
}
