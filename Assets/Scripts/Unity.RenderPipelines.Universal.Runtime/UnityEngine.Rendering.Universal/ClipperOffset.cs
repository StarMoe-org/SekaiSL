using System;
using System.Collections.Generic;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering.Universal
{
	internal class ClipperOffset
	{
		private global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> m_destPolys;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> m_srcPoly;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> m_destPoly;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> m_normals = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint>();

		private double m_delta;

		private double m_sinA;

		private double m_sin;

		private double m_cos;

		private double m_StepsPerRad;

		private IntPoint m_lowest;

		private PolyNode m_polyNodes = new PolyNode();

		private const double two_pi = 3.141592653589793 * 2.0;

		private const double def_arc_tolerance = 0.25;

		public double ArcTolerance { get; set; }

		public ClipperOffset(double arcTolerance = 0.25)
		{
			ArcTolerance = arcTolerance;
			m_lowest.X = -1L;
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs = m_polyNodes.m_Childs;
			int count = childs.Count;
			childs.Clear();
			m_lowest.X = -1L;
		}

		internal static long Round(double value)
		{
			long result;
			if (((!(value < 0.0)) ? (value + 0.5) : (value + -0.5)) == double.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				double num = ((!(value < 0.0)) ? (value + 0.5) : (value + -0.5));
				result = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
			}
			return result;
		}

		public void AddPath(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path, JoinType joinType, EndType endType)
		{
			int num = path.Count;
			if (num + -1 < 0)
			{
				return;
			}
			PolyNode polyNode = new PolyNode();
			polyNode.m_jointype = joinType;
			polyNode.m_endtype = endType;
			int num2;
			if ((uint)endType > 1u)
			{
				num2 = num + -1;
			}
			else if (num + -1 < 1)
			{
				num2 = num + -1;
			}
			else
			{
				while (true)
				{
					if (path[0] == path[num + -1])
					{
						if (num + -1 >= 2)
						{
							num += -1;
							continue;
						}
						num2 = 0;
						break;
					}
					num2 = num + -1;
					break;
				}
			}
			polyNode.m_polygon.Capacity = num2 + 1;
			polyNode.m_polygon.Add(path[0]);
			int num3;
			int num5;
			if (num2 >= 1)
			{
				num3 = 0;
				int num4 = 1;
				num5 = 0;
				while (true)
				{
					if (polyNode.m_polygon[num3] != path[num4])
					{
						polyNode.m_polygon.Add(path[num4]);
						IntPoint intPoint = path[num4];
						IntPoint intPoint2 = polyNode.m_polygon[num5];
						if (intPoint.Y > intPoint2.Y)
						{
							num5 = num3 + 1;
							num3++;
							goto IL_03cf;
						}
						IntPoint intPoint3 = path[num4];
						IntPoint intPoint4 = polyNode.m_polygon[num5];
						if (intPoint3.Y != intPoint4.Y)
						{
							num3++;
						}
						else
						{
							IntPoint intPoint5 = path[num4];
							IntPoint intPoint6 = polyNode.m_polygon[num5];
							if (intPoint5.X < intPoint6.X)
							{
								num5 = num3 + 1;
								num3++;
								goto IL_03cf;
							}
							num3++;
						}
					}
					IL_03cf:
					if (num4 + 1 > num2)
					{
						break;
					}
					num4++;
				}
			}
			else
			{
				num3 = 0;
				num5 = 0;
			}
			if (num3 <= 1 && endType == EndType.etClosedPolygon)
			{
				return;
			}
			m_polyNodes.AddChild(polyNode);
			if (endType != EndType.etClosedPolygon)
			{
				return;
			}
			PolyNode polyNodes = m_polyNodes;
			long x = m_lowest.X;
			if ((ulong)x >> 63 << 63 == 0L)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> polygon = polyNodes.m_Childs[(int)(x & 0xFFFFFFFFL)].m_polygon;
				if (polygon == null)
				{
					throw new global::System.NullReferenceException();
				}
				IntPoint intPoint7 = polygon[(int)m_lowest.Y];
				if (polyNode.m_polygon[num5].Y <= intPoint7.Y)
				{
					if (polyNode.m_polygon[num5].Y == intPoint7.Y && polyNode.m_polygon[num5].X < intPoint7.X)
					{
						int num6 = m_polyNodes.ChildCount + -1;
						IntPoint intPoint8 = default;
						m_lowest = new IntPoint(num6, num5);
					}
				}
				else
				{
					int num6 = m_polyNodes.ChildCount + -1;
					IntPoint intPoint8 = default;
					m_lowest = new IntPoint(num6, num5);
				}
			}
			else
			{
				int num6 = polyNodes.ChildCount + -1;
				IntPoint intPoint8 = default;
				m_lowest = new IntPoint(num6, num5);
			}
		}

		public void AddPaths(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> paths, JoinType joinType, EndType endType)
		{
			foreach (global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path in paths)
			{
				AddPath(path, joinType, endType);
			}
		}

		private void FixOrientations()
		{
			long x = m_lowest.X;
			PolyNode polyNodes2;
			int num2;
			if ((ulong)x >> 63 << 63 == 0L)
			{
				if (!Clipper.Orientation(m_polyNodes.m_Childs[(int)(x & 0xFFFFFFFFL)].m_polygon))
				{
					PolyNode polyNodes = m_polyNodes;
					for (int num = 0; num < polyNodes.ChildCount; num++)
					{
						PolyNode polyNode = m_polyNodes.m_Childs[num];
						EndType endtype = polyNode.m_endtype;
						if (endtype == EndType.etClosedPolygon || (endtype == EndType.etClosedLine && Clipper.Orientation(polyNode.m_polygon)))
						{
							polyNode.m_polygon.Reverse();
						}
						polyNodes = m_polyNodes;
					}
					return;
				}
				polyNodes2 = m_polyNodes;
				num2 = 0;
			}
			else
			{
				polyNodes2 = m_polyNodes;
				num2 = 0;
			}
			while (num2 < polyNodes2.ChildCount)
			{
				PolyNode polyNode2 = m_polyNodes.m_Childs[num2];
				if (polyNode2.m_endtype == EndType.etClosedLine && !Clipper.Orientation(polyNode2.m_polygon))
				{
					polyNode2.m_polygon.Reverse();
				}
				polyNodes2 = m_polyNodes;
				num2++;
			}
		}

		internal static DoublePoint GetUnitNormal(IntPoint pt1, IntPoint pt2)
		{
			DoublePoint doublePoint;
			if (pt2.Y - pt1.Y != 0L || pt2.X - pt1.X != 0L)
			{
				doublePoint = default;
				doublePoint = new DoublePoint(1.0 / global::System.Math.Sqrt((double)(pt2.X - pt1.X) * (double)(pt2.X - pt1.X) + (double)(pt2.Y - pt1.Y) * (double)(pt2.Y - pt1.Y)) * (double)(pt2.Y - pt1.Y), (double)(pt2.X - pt1.X) * -(1.0 / global::System.Math.Sqrt((double)(pt2.X - pt1.X) * (double)(pt2.X - pt1.X) + (double)(pt2.Y - pt1.Y) * (double)(pt2.Y - pt1.Y))));
			}
			else
			{
				doublePoint = default;
			}
			return doublePoint;
		}

		private void DoOffset(double delta)
		{
			m_destPolys = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			m_delta = delta;
			if (ClipperBase.near_zero(delta))
			{
				PolyNode polyNodes = m_polyNodes;
				m_destPolys.Capacity = polyNodes.ChildCount;
				PolyNode polyNodes2 = m_polyNodes;
				for (int num = 0; num < polyNodes2.ChildCount; num++)
				{
					PolyNode polyNode = m_polyNodes.m_Childs[num];
					if (polyNode.m_endtype == EndType.etClosedPolygon)
					{
						m_destPolys.Add(polyNode.m_polygon);
					}
					polyNodes2 = m_polyNodes;
				}
				return;
			}
			double num2 = ArcTolerance;
			double num3 = global::ReSekai.Decompiler.NativeImports.acos(1.0 - ((!(num2 <= 0.0)) ? ((!(num2 > global::System.Math.Abs(delta) * 0.25)) ? ArcTolerance : (global::System.Math.Abs(delta) * 0.25)) : 0.25) / global::System.Math.Abs(delta));
			double sine = default;
			double cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincos(3.141592653589793 * 2.0 / (3.141592653589793 / num3), ref sine, ref cosine);
			m_StepsPerRad = 3.141592653589793 / num3 / (3.141592653589793 * 2.0);
			m_sin = sine;
			m_cos = cosine;
			if (delta < 0.0)
			{
				m_sin = -sine;
			}
			PolyNode polyNodes3 = m_polyNodes;
			m_destPolys.Capacity = (polyNodes3.ChildCount & 0x7FFFFFFF) << 1;
			PolyNode polyNodes4 = m_polyNodes;
			for (int num4 = 0; num4 < polyNodes4.ChildCount; polyNodes4 = m_polyNodes, num4++)
			{
				PolyNode polyNode2 = m_polyNodes.m_Childs[num4];
				m_srcPoly = polyNode2.m_polygon;
				int num5 = m_srcPoly.Count;
				if (num5 == 0 || (delta <= 0.0 && (num5 < 3 || polyNode2.m_endtype != EndType.etClosedPolygon)))
				{
					continue;
				}
				m_destPoly = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();
				global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> destPolys;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> destPoly3;
				if (num5 == 1)
				{
					if (polyNode2.m_jointype != JoinType.jtRound)
					{
						double num6 = -1.0;
						double num7 = -1.0;
						int num8 = 4;
						while (true)
						{
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> srcPoly = m_srcPoly;
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> destPoly = m_destPoly;
							IntPoint intPoint = srcPoly[0];
							IntPoint intPoint2 = m_srcPoly[0];
							IntPoint item = default;
							long x;
							if (((!(num6 * delta + (double)intPoint.X < 0.0)) ? (num6 * delta + (double)intPoint.X + 0.5) : (num6 * delta + (double)intPoint.X + -0.5)) == double.PositiveInfinity)
							{
								x = long.MinValue;
							}
							else
							{
								double num9 = ((!(num6 * delta + (double)intPoint.X < 0.0)) ? (num6 * delta + (double)intPoint.X + 0.5) : (num6 * delta + (double)intPoint.X + -0.5));
								x = ((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue)));
							}
							long y;
							if (((!(num7 * delta + (double)intPoint2.Y < 0.0)) ? (num7 * delta + (double)intPoint2.Y + 0.5) : (num7 * delta + (double)intPoint2.Y + -0.5)) == double.PositiveInfinity)
							{
								y = long.MinValue;
							}
							else
							{
								double num10 = ((!(num7 * delta + (double)intPoint2.Y < 0.0)) ? (num7 * delta + (double)intPoint2.Y + 0.5) : (num7 * delta + (double)intPoint2.Y + -0.5));
								y = ((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue)));
							}
							item = new IntPoint(x, y);
							destPoly.Add(item);
							if (num6 < global::System.BitConverter.Int64BitsToDouble(0L))
							{
								num6 = 1.0;
							}
							else if (num7 < global::System.BitConverter.Int64BitsToDouble(0L))
							{
								num7 = 1.0;
							}
							else
							{
								num6 = -1.0;
							}
							if (num8 == 1)
							{
								break;
							}
							num8 += -1;
						}
					}
					else if (3.141592653589793 / num3 >= 1.0)
					{
						double num11 = 1.0;
						double num12 = 0.0;
						int num13 = 2;
						while (true)
						{
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> srcPoly2 = m_srcPoly;
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> destPoly2 = m_destPoly;
							IntPoint intPoint3 = srcPoly2[0];
							IntPoint intPoint4 = m_srcPoly[0];
							IntPoint item2 = default;
							long x2;
							if (((!(num11 * delta + (double)intPoint3.X < 0.0)) ? (num11 * delta + (double)intPoint3.X + 0.5) : (num11 * delta + (double)intPoint3.X + -0.5)) == double.PositiveInfinity)
							{
								x2 = long.MinValue;
							}
							else
							{
								double num14 = ((!(num11 * delta + (double)intPoint3.X < 0.0)) ? (num11 * delta + (double)intPoint3.X + 0.5) : (num11 * delta + (double)intPoint3.X + -0.5));
								x2 = ((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue)));
							}
							long y2;
							if (((!(num12 * delta + (double)intPoint4.Y < 0.0)) ? (num12 * delta + (double)intPoint4.Y + 0.5) : (num12 * delta + (double)intPoint4.Y + -0.5)) == double.PositiveInfinity)
							{
								y2 = long.MinValue;
							}
							else
							{
								double num15 = ((!(num12 * delta + (double)intPoint4.Y < 0.0)) ? (num12 * delta + (double)intPoint4.Y + 0.5) : (num12 * delta + (double)intPoint4.Y + -0.5));
								y2 = ((num15 != num15) ? 0L : ((!(num15 < 9.223372036854776E+18)) ? long.MaxValue : ((num15 > -9.223372036854776E+18) ? ((long)num15) : long.MinValue)));
							}
							item2 = new IntPoint(x2, y2);
							destPoly2.Add(item2);
							double sin = m_sin;
							double cos = m_cos;
							if (!(3.141592653589793 / num3 >= (double)num13))
							{
								break;
							}
							double num16 = num11 * cos - num12 * sin;
							double num17 = num12 * cos + num11 * sin;
							num13++;
							num12 = num17;
							num11 = num16;
						}
					}
				}
				else
				{
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals = m_normals;
					normals.Clear();
					normals.Capacity = num5;
					if (num5 + -1 >= 1)
					{
						int num18 = 1;
						while (true)
						{
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> srcPoly3 = m_srcPoly;
							m_normals.Add(GetUnitNormal(srcPoly3[num18 + -1], m_srcPoly[num18]));
							if (num5 == num18 + 1)
							{
								break;
							}
							num18++;
						}
					}
					EndType endtype = polyNode2.m_endtype;
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals2 = m_normals;
					DoublePoint item3;
					if ((uint)endtype <= 1u)
					{
						item3 = GetUnitNormal(m_srcPoly[num5 + -1], m_srcPoly[0]);
					}
					else
					{
						DoublePoint dp = normals2[num5 + -2];
						item3 = default;
						item3 = new DoublePoint(dp);
					}
					normals2.Add(item3);
					EndType endtype2 = polyNode2.m_endtype;
					if (endtype2 == EndType.etClosedLine)
					{
						if (num5 >= 1)
						{
							int num19 = 0;
							int k = num5 + -1;
							while (true)
							{
								OffsetPoint(num19, ref k, polyNode2.m_jointype);
								if (num5 == num19 + 1)
								{
									break;
								}
								num19++;
							}
						}
						m_destPolys.Add(m_destPoly);
						m_destPoly = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();
						DoublePoint doublePoint = m_normals[num5 + -1];
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals3 = m_normals;
						if (num5 + -1 >= 1)
						{
							int num20 = num5;
							while (true)
							{
								DoublePoint doublePoint2 = normals3[num20 + -2];
								DoublePoint doublePoint3 = m_normals[num20 + -2];
								DoublePoint doublePoint4 = default;
								normals3[num20 + -1] = new DoublePoint(-doublePoint2.X, -doublePoint3.Y);
								normals3 = m_normals;
								if (num20 + -1 <= 1)
								{
									break;
								}
								num20 += -1;
							}
						}
						DoublePoint doublePoint5 = default;
						normals3[0] = new DoublePoint(-doublePoint.X, -doublePoint.Y);
						if ((uint)(num5 + -1) >> 31 << 31 == 0)
						{
							int k2 = 0;
							while (true)
							{
								OffsetPoint(num5 + -1, ref k2, polyNode2.m_jointype);
								if (num5 + -1 <= 0)
								{
									break;
								}
								num5 += -1;
							}
						}
						destPolys = m_destPolys;
						destPoly3 = m_destPoly;
						goto IL_1624;
					}
					if (endtype2 != EndType.etClosedPolygon)
					{
						if (num5 + -1 >= 2)
						{
							int num21 = 2;
							int k3 = 0;
							while (true)
							{
								OffsetPoint(num21 + -1, ref k3, polyNode2.m_jointype);
								if (num5 == num21 + 1)
								{
									break;
								}
								num21++;
							}
						}
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals4 = m_normals;
						m_sinA = 0.0;
						DoublePoint doublePoint6 = normals4[num5 + -1];
						DoublePoint doublePoint7 = m_normals[num5 + -1];
						DoublePoint doublePoint8 = default;
						normals4[num5 + -1] = new DoublePoint(-doublePoint6.X, -doublePoint7.Y);
						DoRound(num5 + -1, num5 + -2);
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals5 = m_normals;
						for (int num22 = num5 + -1; num22 > 0; num22 += -1)
						{
							DoublePoint doublePoint9 = normals5[num22 + -1];
							DoublePoint doublePoint10 = m_normals[num22 + -1];
							DoublePoint doublePoint11 = default;
							normals5[num22] = new DoublePoint(-doublePoint9.X, -doublePoint10.Y);
							normals5 = m_normals;
							if (normals5 == null)
							{
								throw new global::System.NullReferenceException();
							}
						}
						DoublePoint doublePoint12 = normals5[1];
						DoublePoint doublePoint13 = m_normals[1];
						DoublePoint doublePoint14 = default;
						normals5[0] = new DoublePoint(-doublePoint12.X, -doublePoint13.Y);
						if (num5 + -2 >= 1)
						{
							int num23 = num5 + -1;
							int k4 = num5 + -1;
							while (true)
							{
								OffsetPoint(num23 + -1, ref k4, polyNode2.m_jointype);
								if (num23 + -1 <= 1)
								{
									break;
								}
								num23 += -1;
							}
						}
						m_sinA = 0.0;
						DoRound(0, 1);
						destPolys = m_destPolys;
						destPoly3 = m_destPoly;
						goto IL_1624;
					}
					if (num5 >= 1)
					{
						int num24 = 0;
						int k5 = num5 + -1;
						while (true)
						{
							OffsetPoint(num24, ref k5, polyNode2.m_jointype);
							if (num5 == num24 + 1)
							{
								break;
							}
							num24++;
						}
					}
				}
				destPolys = m_destPolys;
				destPoly3 = m_destPoly;
				IL_1624:
				destPolys.Add(destPoly3);
				continue;
			}
		}

		public void Execute(ref global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> solution, double delta, int inputSize)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = solution;
			int count = list.Count;
			list.Clear();
			FixOrientations();
			DoOffset(delta);
			Clipper clipper = new Clipper();
			bool flag = clipper.AddPaths(m_destPolys, PolyType.ptSubject, closed: true);
			clipper.LastIndex = inputSize + -1;
			if (delta > 0.0)
			{
				clipper.Execute(ClipType.ctUnion, solution, PolyFillType.pftPositive, PolyFillType.pftPositive);
				return;
			}
			IntRect bounds = ClipperBase.GetBounds(m_destPolys);
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>(4);
			IntPoint intPoint = default;
			list2.Add(new IntPoint(bounds.left + -10L, bounds.bottom + 10L));
			IntPoint intPoint2 = default;
			list2.Add(new IntPoint(bounds.right + 10L, bounds.bottom + 10L));
			IntPoint intPoint3 = default;
			list2.Add(new IntPoint(bounds.right + 10L, bounds.top + -10L));
			IntPoint intPoint4 = default;
			list2.Add(new IntPoint(bounds.left + -10L, bounds.top + -10L));
			bool flag2 = clipper.AddPath(list2, PolyType.ptSubject, Closed: true);
			clipper.ReverseSolution = true;
			bool flag3 = clipper.Execute(ClipType.ctUnion, solution, PolyFillType.pftNegative, PolyFillType.pftNegative);
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list3 = solution;
			if (list3.Count >= 1)
			{
				list3.RemoveAt(0);
			}
		}

		public void Execute(ref PolyTree solution, double delta)
		{
			solution.Clear();
			FixOrientations();
			DoOffset(delta);
			Clipper clipper = new Clipper();
			bool flag = clipper.AddPaths(m_destPolys, PolyType.ptSubject, closed: true);
			if (delta > 0.0)
			{
				clipper.Execute(ClipType.ctUnion, solution, PolyFillType.pftPositive, PolyFillType.pftPositive);
				return;
			}
			IntRect bounds = ClipperBase.GetBounds(m_destPolys);
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>(4);
			IntPoint intPoint = default;
			list.Add(new IntPoint(bounds.left + -10L, bounds.bottom + 10L));
			IntPoint intPoint2 = default;
			list.Add(new IntPoint(bounds.right + 10L, bounds.bottom + 10L));
			IntPoint intPoint3 = default;
			list.Add(new IntPoint(bounds.right + 10L, bounds.top + -10L));
			IntPoint intPoint4 = default;
			list.Add(new IntPoint(bounds.left + -10L, bounds.top + -10L));
			bool flag2 = clipper.AddPath(list, PolyType.ptSubject, Closed: true);
			clipper.ReverseSolution = true;
			bool flag3 = clipper.Execute(ClipType.ctUnion, solution, PolyFillType.pftNegative, PolyFillType.pftNegative);
			if (solution.ChildCount == 1)
			{
				if (solution.m_Childs[0].ChildCount < 1)
				{
					solution.Clear();
					return;
				}
				PolyNode polyNode = solution.m_Childs[0];
				solution.m_Childs.Capacity = polyNode.ChildCount;
				PolyTree polyTree = solution;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs = polyNode.m_Childs;
				polyTree.m_Childs[0] = childs[0];
				solution.m_Childs[0].m_Parent = solution;
				if (polyNode.ChildCount < 2)
				{
					return;
				}
				int num = 1;
				while (true)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs2 = polyNode.m_Childs;
					solution.AddChild(childs2[num]);
					if (num + 1 >= polyNode.ChildCount)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				solution.Clear();
			}
		}

		private void OffsetPoint(int j, ref int k, JoinType jointype)
		{
			DoublePoint doublePoint = m_normals[k];
			DoublePoint doublePoint2 = m_normals[j];
			DoublePoint doublePoint3 = m_normals[j];
			DoublePoint doublePoint4 = m_normals[k];
			m_sinA = doublePoint.X * doublePoint2.Y - doublePoint3.X * doublePoint4.Y;
			double num3;
			if (global::System.Math.Abs(m_delta * (doublePoint.X * doublePoint2.Y - doublePoint3.X * doublePoint4.Y)) < 1.0)
			{
				DoublePoint doublePoint5 = m_normals[k];
				DoublePoint doublePoint6 = m_normals[j];
				DoublePoint doublePoint7 = m_normals[j];
				DoublePoint doublePoint8 = m_normals[k];
				if (doublePoint5.X * doublePoint6.X + doublePoint7.Y * doublePoint8.Y > 0.0)
				{
					IntPoint intPoint = m_srcPoly[j];
					DoublePoint doublePoint9 = m_normals[k];
					double delta = m_delta;
					IntPoint intPoint2 = m_srcPoly[j];
					DoublePoint doublePoint10 = m_normals[k];
					double delta2 = m_delta;
					IntPoint intPoint3 = default;
					long x;
					if (((!(doublePoint9.X * delta + (double)intPoint.X < 0.0)) ? (doublePoint9.X * delta + (double)intPoint.X + 0.5) : (doublePoint9.X * delta + (double)intPoint.X + -0.5)) == double.PositiveInfinity)
					{
						x = long.MinValue;
					}
					else
					{
						double num = ((!(doublePoint9.X * delta + (double)intPoint.X < 0.0)) ? (doublePoint9.X * delta + (double)intPoint.X + 0.5) : (doublePoint9.X * delta + (double)intPoint.X + -0.5));
						x = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
					}
					long y;
					if (((!(doublePoint10.Y * delta2 + (double)intPoint2.Y < 0.0)) ? (doublePoint10.Y * delta2 + (double)intPoint2.Y + 0.5) : (doublePoint10.Y * delta2 + (double)intPoint2.Y + -0.5)) == double.PositiveInfinity)
					{
						y = long.MinValue;
					}
					else
					{
						double num2 = ((!(doublePoint10.Y * delta2 + (double)intPoint2.Y < 0.0)) ? (doublePoint10.Y * delta2 + (double)intPoint2.Y + 0.5) : (doublePoint10.Y * delta2 + (double)intPoint2.Y + -0.5));
						y = ((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue)));
					}
					intPoint3 = new IntPoint(x, y);
					DoublePoint doublePoint11 = m_normals[k];
					DoublePoint doublePoint12 = m_normals[k];
					m_destPoly.Add(new IntPoint
					{
						N = j,
						X = intPoint3.X,
						Y = intPoint3.Y,
						D = 1L,
						NX = doublePoint11.X,
						NY = doublePoint12.Y
					});
					return;
				}
				num3 = m_sinA;
			}
			else
			{
				num3 = m_sinA;
				if (num3 > 1.0)
				{
					m_sinA = 1.0;
					num3 = 1.0;
				}
				else if (num3 < -1.0)
				{
					m_sinA = -1.0;
					num3 = -1.0;
				}
			}
			if (num3 * m_delta < 0.0)
			{
				IntPoint intPoint4 = m_srcPoly[j];
				DoublePoint doublePoint13 = m_normals[k];
				double delta3 = m_delta;
				IntPoint intPoint5 = m_srcPoly[j];
				DoublePoint doublePoint14 = m_normals[k];
				double delta4 = m_delta;
				IntPoint intPoint6 = default;
				long x2;
				if (((!(doublePoint13.X * delta3 + (double)intPoint4.X < 0.0)) ? (doublePoint13.X * delta3 + (double)intPoint4.X + 0.5) : (doublePoint13.X * delta3 + (double)intPoint4.X + -0.5)) == double.PositiveInfinity)
				{
					x2 = long.MinValue;
				}
				else
				{
					double num4 = ((!(doublePoint13.X * delta3 + (double)intPoint4.X < 0.0)) ? (doublePoint13.X * delta3 + (double)intPoint4.X + 0.5) : (doublePoint13.X * delta3 + (double)intPoint4.X + -0.5));
					x2 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue)));
				}
				long y2;
				if (((!(doublePoint14.Y * delta4 + (double)intPoint5.Y < 0.0)) ? (doublePoint14.Y * delta4 + (double)intPoint5.Y + 0.5) : (doublePoint14.Y * delta4 + (double)intPoint5.Y + -0.5)) == double.PositiveInfinity)
				{
					y2 = long.MinValue;
				}
				else
				{
					double num5 = ((!(doublePoint14.Y * delta4 + (double)intPoint5.Y < 0.0)) ? (doublePoint14.Y * delta4 + (double)intPoint5.Y + 0.5) : (doublePoint14.Y * delta4 + (double)intPoint5.Y + -0.5));
					y2 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue)));
				}
				intPoint6 = new IntPoint(x2, y2);
				DoublePoint doublePoint15 = m_normals[k];
				DoublePoint doublePoint16 = m_normals[k];
				m_destPoly.Add(new IntPoint
				{
					N = intPoint6.N,
					X = intPoint6.X,
					Y = intPoint6.Y,
					D = intPoint6.D,
					NX = doublePoint15.X,
					NY = doublePoint16.Y
				});
				IntPoint intPoint7 = m_srcPoly[j];
				DoublePoint doublePoint17 = m_normals[k];
				DoublePoint doublePoint18 = m_normals[k];
				m_destPoly.Add(new IntPoint
				{
					N = j,
					X = intPoint7.X,
					Y = intPoint7.Y,
					D = 1L,
					NX = doublePoint17.X,
					NY = doublePoint18.Y
				});
				IntPoint intPoint8 = m_srcPoly[j];
				DoublePoint doublePoint19 = m_normals[j];
				double delta5 = m_delta;
				IntPoint intPoint9 = m_srcPoly[j];
				DoublePoint doublePoint20 = m_normals[j];
				double delta6 = m_delta;
				IntPoint intPoint10 = new IntPoint
				{
					N = j,
					X = intPoint7.X,
					Y = intPoint7.Y,
					D = 1L,
					NX = doublePoint17.X,
					NY = doublePoint18.Y
				};
				long x3;
				if (((!(doublePoint19.X * delta5 + (double)intPoint8.X < 0.0)) ? (doublePoint19.X * delta5 + (double)intPoint8.X + 0.5) : (doublePoint19.X * delta5 + (double)intPoint8.X + -0.5)) == double.PositiveInfinity)
				{
					x3 = long.MinValue;
				}
				else
				{
					double num6 = ((!(doublePoint19.X * delta5 + (double)intPoint8.X < 0.0)) ? (doublePoint19.X * delta5 + (double)intPoint8.X + 0.5) : (doublePoint19.X * delta5 + (double)intPoint8.X + -0.5));
					x3 = ((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue)));
				}
				long y3;
				if (((!(doublePoint20.Y * delta6 + (double)intPoint9.Y < 0.0)) ? (doublePoint20.Y * delta6 + (double)intPoint9.Y + 0.5) : (doublePoint20.Y * delta6 + (double)intPoint9.Y + -0.5)) == double.PositiveInfinity)
				{
					y3 = long.MinValue;
				}
				else
				{
					double num7 = ((!(doublePoint20.Y * delta6 + (double)intPoint9.Y < 0.0)) ? (doublePoint20.Y * delta6 + (double)intPoint9.Y + 0.5) : (doublePoint20.Y * delta6 + (double)intPoint9.Y + -0.5));
					y3 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue)));
				}
				intPoint10 = new IntPoint(x3, y3);
				DoublePoint doublePoint21 = m_normals[j];
				DoublePoint doublePoint22 = m_normals[j];
				m_destPoly.Add(new IntPoint
				{
					N = j,
					X = intPoint10.X,
					Y = intPoint10.Y,
					D = 1L,
					NX = doublePoint21.X,
					NY = doublePoint22.Y
				});
			}
			else if (jointype == JoinType.jtRound)
			{
				DoRound(j, k);
			}
			k = j;
		}

		internal void DoSquare(int j, int k)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals = m_normals;
			double sinA = m_sinA;
			DoublePoint doublePoint = normals[k];
			DoublePoint doublePoint2 = m_normals[j];
			DoublePoint doublePoint3 = m_normals[k];
			DoublePoint doublePoint4 = m_normals[j];
			double num = global::ReSekai.Decompiler.NativeImports.tan(global::ReSekai.Decompiler.NativeImports.atan2(sinA, doublePoint.X * doublePoint2.X + doublePoint3.Y * doublePoint4.Y) * 0.25);
			IntPoint intPoint = m_srcPoly[j];
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals2 = m_normals;
			double delta = m_delta;
			DoublePoint doublePoint5 = normals2[k];
			DoublePoint doublePoint6 = m_normals[k];
			IntPoint intPoint2 = m_srcPoly[j];
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals3 = m_normals;
			double delta2 = m_delta;
			DoublePoint doublePoint7 = normals3[k];
			DoublePoint doublePoint8 = m_normals[k];
			IntPoint intPoint3 = default;
			long x;
			if (((!(delta * (doublePoint5.X - num * doublePoint6.Y) + (double)intPoint.X < 0.0)) ? (delta * (doublePoint5.X - num * doublePoint6.Y) + (double)intPoint.X + 0.5) : (delta * (doublePoint5.X - num * doublePoint6.Y) + (double)intPoint.X + -0.5)) == double.PositiveInfinity)
			{
				x = long.MinValue;
			}
			else
			{
				double num2 = ((!(delta * (doublePoint5.X - num * doublePoint6.Y) + (double)intPoint.X < 0.0)) ? (delta * (doublePoint5.X - num * doublePoint6.Y) + (double)intPoint.X + 0.5) : (delta * (doublePoint5.X - num * doublePoint6.Y) + (double)intPoint.X + -0.5));
				x = ((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue)));
			}
			long y;
			if (((!(delta2 * (doublePoint7.Y + num * doublePoint8.X) + (double)intPoint2.Y < 0.0)) ? (delta2 * (doublePoint7.Y + num * doublePoint8.X) + (double)intPoint2.Y + 0.5) : (delta2 * (doublePoint7.Y + num * doublePoint8.X) + (double)intPoint2.Y + -0.5)) == double.PositiveInfinity)
			{
				y = long.MinValue;
			}
			else
			{
				double num3 = ((!(delta2 * (doublePoint7.Y + num * doublePoint8.X) + (double)intPoint2.Y < 0.0)) ? (delta2 * (doublePoint7.Y + num * doublePoint8.X) + (double)intPoint2.Y + 0.5) : (delta2 * (doublePoint7.Y + num * doublePoint8.X) + (double)intPoint2.Y + -0.5));
				y = ((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue)));
			}
			intPoint3 = new IntPoint(x, y);
			DoublePoint doublePoint9 = m_normals[k];
			DoublePoint doublePoint10 = m_normals[k];
			DoublePoint doublePoint11 = m_normals[k];
			DoublePoint doublePoint12 = m_normals[k];
			m_destPoly.Add(new IntPoint
			{
				N = intPoint3.N,
				X = intPoint3.X,
				Y = intPoint3.Y,
				D = intPoint3.D,
				NX = doublePoint9.X - num * doublePoint10.Y,
				NY = doublePoint11.Y + num * doublePoint12.X
			});
			IntPoint intPoint4 = m_srcPoly[j];
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals4 = m_normals;
			double delta3 = m_delta;
			DoublePoint doublePoint13 = normals4[j];
			DoublePoint doublePoint14 = m_normals[j];
			IntPoint intPoint5 = m_srcPoly[j];
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals5 = m_normals;
			double delta4 = m_delta;
			DoublePoint doublePoint15 = normals5[j];
			DoublePoint doublePoint16 = m_normals[j];
			IntPoint intPoint6 = new IntPoint
			{
				N = intPoint3.N,
				X = intPoint3.X,
				Y = intPoint3.Y,
				D = intPoint3.D,
				NX = doublePoint9.X - num * doublePoint10.Y,
				NY = doublePoint11.Y + num * doublePoint12.X
			};
			long x2;
			if (((!(delta3 * (doublePoint13.X + num * doublePoint14.Y) + (double)intPoint4.X < 0.0)) ? (delta3 * (doublePoint13.X + num * doublePoint14.Y) + (double)intPoint4.X + 0.5) : (delta3 * (doublePoint13.X + num * doublePoint14.Y) + (double)intPoint4.X + -0.5)) == double.PositiveInfinity)
			{
				x2 = long.MinValue;
			}
			else
			{
				double num4 = ((!(delta3 * (doublePoint13.X + num * doublePoint14.Y) + (double)intPoint4.X < 0.0)) ? (delta3 * (doublePoint13.X + num * doublePoint14.Y) + (double)intPoint4.X + 0.5) : (delta3 * (doublePoint13.X + num * doublePoint14.Y) + (double)intPoint4.X + -0.5));
				x2 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue)));
			}
			long y2;
			if (((!(delta4 * (doublePoint15.Y - num * doublePoint16.X) + (double)intPoint5.Y < 0.0)) ? (delta4 * (doublePoint15.Y - num * doublePoint16.X) + (double)intPoint5.Y + 0.5) : (delta4 * (doublePoint15.Y - num * doublePoint16.X) + (double)intPoint5.Y + -0.5)) == double.PositiveInfinity)
			{
				y2 = long.MinValue;
			}
			else
			{
				double num5 = ((!(delta4 * (doublePoint15.Y - num * doublePoint16.X) + (double)intPoint5.Y < 0.0)) ? (delta4 * (doublePoint15.Y - num * doublePoint16.X) + (double)intPoint5.Y + 0.5) : (delta4 * (doublePoint15.Y - num * doublePoint16.X) + (double)intPoint5.Y + -0.5));
				y2 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue)));
			}
			intPoint6 = new IntPoint(x2, y2);
			DoublePoint doublePoint17 = m_normals[k];
			DoublePoint doublePoint18 = m_normals[k];
			DoublePoint doublePoint19 = m_normals[k];
			DoublePoint doublePoint20 = m_normals[k];
			m_destPoly.Add(new IntPoint
			{
				N = intPoint6.N,
				X = intPoint6.X,
				Y = intPoint6.Y,
				D = intPoint6.D,
				NX = doublePoint17.X + num * doublePoint18.Y,
				NY = doublePoint19.Y - num * doublePoint20.X
			});
		}

		internal void DoMiter(int j, int k, double r)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> srcPoly = m_srcPoly;
			double delta = m_delta;
			IntPoint intPoint = srcPoly[j];
			DoublePoint doublePoint = m_normals[k];
			DoublePoint doublePoint2 = m_normals[j];
			IntPoint intPoint2 = m_srcPoly[j];
			DoublePoint doublePoint3 = m_normals[k];
			DoublePoint doublePoint4 = m_normals[j];
			IntPoint intPoint3 = default;
			long x;
			if (((!(delta / r * (doublePoint.X + doublePoint2.X) + (double)intPoint.X < 0.0)) ? (delta / r * (doublePoint.X + doublePoint2.X) + (double)intPoint.X + 0.5) : (delta / r * (doublePoint.X + doublePoint2.X) + (double)intPoint.X + -0.5)) == double.PositiveInfinity)
			{
				x = long.MinValue;
			}
			else
			{
				double num = ((!(delta / r * (doublePoint.X + doublePoint2.X) + (double)intPoint.X < 0.0)) ? (delta / r * (doublePoint.X + doublePoint2.X) + (double)intPoint.X + 0.5) : (delta / r * (doublePoint.X + doublePoint2.X) + (double)intPoint.X + -0.5));
				x = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
			}
			long y;
			if (((!(delta / r * (doublePoint3.Y + doublePoint4.Y) + (double)intPoint2.Y < 0.0)) ? (delta / r * (doublePoint3.Y + doublePoint4.Y) + (double)intPoint2.Y + 0.5) : (delta / r * (doublePoint3.Y + doublePoint4.Y) + (double)intPoint2.Y + -0.5)) == double.PositiveInfinity)
			{
				y = long.MinValue;
			}
			else
			{
				double num2 = ((!(delta / r * (doublePoint3.Y + doublePoint4.Y) + (double)intPoint2.Y < 0.0)) ? (delta / r * (doublePoint3.Y + doublePoint4.Y) + (double)intPoint2.Y + 0.5) : (delta / r * (doublePoint3.Y + doublePoint4.Y) + (double)intPoint2.Y + -0.5));
				y = ((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue)));
			}
			intPoint3 = new IntPoint(x, y);
			DoublePoint doublePoint5 = m_normals[k];
			DoublePoint doublePoint6 = m_normals[j];
			DoublePoint doublePoint7 = m_normals[k];
			DoublePoint doublePoint8 = m_normals[j];
			m_destPoly.Add(new IntPoint
			{
				N = intPoint3.N,
				X = intPoint3.X,
				Y = intPoint3.Y,
				D = intPoint3.D,
				NX = delta / r * (doublePoint5.X + doublePoint6.X),
				NY = delta / r * (doublePoint7.Y + doublePoint8.Y)
			});
		}

		internal void DoRound(int j, int k)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DoublePoint> normals = m_normals;
			double sinA = m_sinA;
			DoublePoint doublePoint = normals[k];
			DoublePoint doublePoint2 = m_normals[j];
			DoublePoint doublePoint3 = m_normals[k];
			DoublePoint doublePoint4 = m_normals[j];
			double value = global::ReSekai.Decompiler.NativeImports.atan2(sinA, doublePoint.X * doublePoint2.X + doublePoint3.Y * doublePoint4.Y);
			double stepsPerRad = m_StepsPerRad;
			int val;
			if (((!(stepsPerRad * global::System.Math.Abs(value) < 0.0)) ? (stepsPerRad * global::System.Math.Abs(value) + 0.5) : (stepsPerRad * global::System.Math.Abs(value) + -0.5)) == double.PositiveInfinity)
			{
				val = 0;
			}
			else
			{
				double num = ((!(stepsPerRad * global::System.Math.Abs(value) < 0.0)) ? (stepsPerRad * global::System.Math.Abs(value) + 0.5) : (stepsPerRad * global::System.Math.Abs(value) + -0.5));
				val = (int)(((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue))) & 0xFFFFFFFFL);
			}
			int num2 = global::System.Math.Max(val, 1);
			DoublePoint doublePoint5 = m_normals[k];
			DoublePoint doublePoint6 = m_normals[k];
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> srcPoly = m_srcPoly;
			int num3 = (num2 & ~((int)((uint)num2 >> 31 << 31) >> 31)) + 1;
			double x = doublePoint5.X;
			double num4 = doublePoint6.Y;
			double num5 = x;
			IntPoint intPoint = default;
			int num6 = num3;
			while (num6 != 1)
			{
				IntPoint intPoint2 = srcPoly[j];
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> srcPoly2 = m_srcPoly;
				double delta = m_delta;
				IntPoint intPoint3 = srcPoly2[j];
				double delta2 = m_delta;
				long x2;
				if (((!(num5 * delta + (double)intPoint2.X < 0.0)) ? (num5 * delta + (double)intPoint2.X + 0.5) : (num5 * delta + (double)intPoint2.X + -0.5)) == double.PositiveInfinity)
				{
					x2 = long.MinValue;
				}
				else
				{
					double num7 = ((!(num5 * delta + (double)intPoint2.X < 0.0)) ? (num5 * delta + (double)intPoint2.X + 0.5) : (num5 * delta + (double)intPoint2.X + -0.5));
					x2 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue)));
				}
				long y;
				if (((!(num4 * delta2 + (double)intPoint3.Y < 0.0)) ? (num4 * delta2 + (double)intPoint3.Y + 0.5) : (num4 * delta2 + (double)intPoint3.Y + -0.5)) == double.PositiveInfinity)
				{
					y = long.MinValue;
				}
				else
				{
					double num8 = ((!(num4 * delta2 + (double)intPoint3.Y < 0.0)) ? (num4 * delta2 + (double)intPoint3.Y + 0.5) : (num4 * delta2 + (double)intPoint3.Y + -0.5));
					y = ((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue)));
				}
				intPoint = new IntPoint(x2, y);
				m_destPoly.Add(new IntPoint
				{
					N = j,
					X = intPoint.X,
					Y = intPoint.Y,
					D = 1L,
					NX = num5,
					NY = num4
				});
				double sin = m_sin;
				double cos = m_cos;
				srcPoly = m_srcPoly;
				if (srcPoly == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num9 = num6 + -1;
				IntPoint intPoint4 = new IntPoint
				{
					N = j,
					X = intPoint.X,
					Y = intPoint.Y,
					D = 1L,
					NX = num5,
					NY = num4
				};
				double num10 = num5 * cos - num4 * sin;
				num4 = num4 * cos + num5 * sin;
				num5 = num10;
				intPoint = intPoint4;
				num6 = num9;
			}
			IntPoint intPoint5 = srcPoly[j];
			DoublePoint doublePoint7 = m_normals[j];
			double delta3 = m_delta;
			IntPoint intPoint6 = m_srcPoly[j];
			DoublePoint doublePoint8 = m_normals[j];
			double delta4 = m_delta;
			IntPoint intPoint7 = default;
			long x3;
			if (((!(doublePoint7.X * delta3 + (double)intPoint5.X < 0.0)) ? (doublePoint7.X * delta3 + (double)intPoint5.X + 0.5) : (doublePoint7.X * delta3 + (double)intPoint5.X + -0.5)) == double.PositiveInfinity)
			{
				x3 = long.MinValue;
			}
			else
			{
				double num11 = ((!(doublePoint7.X * delta3 + (double)intPoint5.X < 0.0)) ? (doublePoint7.X * delta3 + (double)intPoint5.X + 0.5) : (doublePoint7.X * delta3 + (double)intPoint5.X + -0.5));
				x3 = ((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue)));
			}
			long y2;
			if (((!(doublePoint8.Y * delta4 + (double)intPoint6.Y < 0.0)) ? (doublePoint8.Y * delta4 + (double)intPoint6.Y + 0.5) : (doublePoint8.Y * delta4 + (double)intPoint6.Y + -0.5)) == double.PositiveInfinity)
			{
				y2 = long.MinValue;
			}
			else
			{
				double num12 = ((!(doublePoint8.Y * delta4 + (double)intPoint6.Y < 0.0)) ? (doublePoint8.Y * delta4 + (double)intPoint6.Y + 0.5) : (doublePoint8.Y * delta4 + (double)intPoint6.Y + -0.5));
				y2 = ((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue)));
			}
			intPoint7 = new IntPoint(x3, y2);
			DoublePoint doublePoint9 = m_normals[j];
			DoublePoint doublePoint10 = m_normals[j];
			m_destPoly.Add(new IntPoint
			{
				N = j,
				X = intPoint7.X,
				Y = intPoint7.Y,
				D = 1L,
				NX = doublePoint9.X,
				NY = doublePoint10.Y
			});
		}
	}
}
