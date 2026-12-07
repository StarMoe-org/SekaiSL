using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class ClipperBase
	{
		internal const double horizontal = -3.4E+38;

		internal const int Skip = -2;

		internal const int Unassigned = -1;

		internal const double tolerance = 1E-20;

		public const long loRange = 1073741823L;

		public const long hiRange = 4611686018427387903L;

		internal LocalMinima m_MinimaList;

		internal LocalMinima m_CurrentLM;

		internal global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge>> m_edges = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge>>();

		internal Scanbeam m_Scanbeam;

		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> m_PolyOuts;

		internal TEdge m_ActiveEdges;

		internal bool m_UseFullRange;

		internal bool m_HasOpenPaths;

		public bool PreserveCollinear { get; set; }

		internal static bool near_zero(double val)
		{
			return val > -1E-20 && val < 1E-20;
		}

		public void Swap(ref long val1, ref long val2)
		{
			long num = val2;
			long num2 = val1;
			val1 = num;
			val2 = num2;
		}

		internal static bool IsHorizontal(TEdge e)
		{
			return e.Delta.Y == 0L;
		}

		internal bool PointIsVertex(IntPoint pt, OutPt pp)
		{
			OutPt outPt = pp;
			long x;
			long y;
			while (true)
			{
				x = outPt.Pt.X;
				y = outPt.Pt.Y;
				if (x == pt.X && y == pt.Y)
				{
					break;
				}
				outPt = outPt.Next;
				if (outPt != pp)
				{
					continue;
				}
				return x == pt.X && y == pt.Y;
			}
			return x == pt.X && y == pt.Y;
		}

		internal bool PointOnLineSegment(IntPoint pt, IntPoint linePt1, IntPoint linePt2, bool UseFullRange)
		{
			if (UseFullRange)
			{
				if ((pt.X == linePt1.X && pt.Y == linePt1.Y) || (pt.X == linePt2.X && pt.Y == linePt2.Y))
				{
					return true;
				}
				if (pt.X <= linePt1.X != pt.X < linePt2.X && pt.Y <= linePt1.Y != pt.Y < linePt2.Y)
				{
					return Int128.Int128Mul(pt.X - linePt1.X, linePt2.Y - linePt1.Y) == Int128.Int128Mul(linePt2.X - linePt1.X, pt.Y - linePt1.Y);
				}
			}
			else
			{
				if ((pt.X == linePt1.X && pt.Y == linePt1.Y) || (pt.X == linePt2.X && pt.Y == linePt2.Y))
				{
					return true;
				}
				if (pt.X <= linePt1.X != pt.X < linePt2.X && pt.Y <= linePt1.Y != pt.Y < linePt2.Y)
				{
					return (linePt2.Y - linePt1.Y) * (pt.X - linePt1.X) == (pt.Y - linePt1.Y) * (linePt2.X - linePt1.X);
				}
			}
			return false;
		}

		internal bool PointOnPolygon(IntPoint pt, OutPt pp, bool UseFullRange)
		{
			bool flag = PointOnLineSegment(pt, pp.Pt, pp.Next.Pt, UseFullRange);
			if (!flag)
			{
				OutPt outPt = pp;
				do
				{
					outPt = outPt.Next;
					if (outPt == pp)
					{
						return flag;
					}
					flag = PointOnLineSegment(pt, outPt.Pt, outPt.Next.Pt, UseFullRange);
				}
				while (!flag);
				return flag;
			}
			return flag;
		}

		internal static bool SlopesEqual(TEdge e1, TEdge e2, bool UseFullRange)
		{
			long y = e1.Delta.Y;
			long x = e2.Delta.X;
			if (UseFullRange)
			{
				return Int128.Int128Mul(y, x) == Int128.Int128Mul(e1.Delta.X, e2.Delta.Y);
			}
			long x2 = e1.Delta.X;
			return x * y == e2.Delta.Y * x2;
		}

		internal static bool SlopesEqual(IntPoint pt1, IntPoint pt2, IntPoint pt3, bool UseFullRange)
		{
			if (UseFullRange)
			{
				return Int128.Int128Mul(pt1.Y - pt2.Y, pt2.X - pt3.X) == Int128.Int128Mul(pt1.X - pt2.X, pt2.Y - pt3.Y);
			}
			return (pt2.Y - pt3.Y) * (pt2.X - pt1.X) == (pt2.X - pt3.X) * (pt2.Y - pt1.Y);
		}

		internal static bool SlopesEqual(IntPoint pt1, IntPoint pt2, IntPoint pt3, IntPoint pt4, bool UseFullRange)
		{
			if (UseFullRange)
			{
				return Int128.Int128Mul(pt1.Y - pt2.Y, pt3.X - pt4.X) == Int128.Int128Mul(pt1.X - pt2.X, pt3.Y - pt4.Y);
			}
			return (pt3.Y - pt4.Y) * (pt2.X - pt1.X) == (pt3.X - pt4.X) * (pt2.Y - pt1.Y);
		}

		internal ClipperBase()
		{
			m_MinimaList = null;
			m_CurrentLM = null;
			m_UseFullRange = false;
			m_HasOpenPaths = false;
		}

		public virtual void Clear()
		{
			DisposeLocalMinimaList();
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge>> edges = m_edges;
			for (int num = 0; num < edges.Count; num++)
			{
				int num2 = 0;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge> list2;
				while (true)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge> list = edges[num];
					global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge>> edges2 = m_edges;
					int count = list.Count;
					list2 = edges2[num];
					if (num2 >= count)
					{
						break;
					}
					list2[num2] = null;
					edges = m_edges;
					num2++;
				}
				int count2 = list2.Count;
				list2.Clear();
				edges = m_edges;
			}
			edges.Clear();
			m_UseFullRange = false;
			m_HasOpenPaths = false;
		}

		private void DisposeLocalMinimaList()
		{
			LocalMinima minimaList = m_MinimaList;
			if (minimaList != null)
			{
				do
				{
					LocalMinima next = minimaList.Next;
					m_MinimaList = null;
					m_MinimaList = next;
					minimaList = m_MinimaList;
				}
				while (minimaList != null);
				m_CurrentLM = null;
			}
			else
			{
				m_CurrentLM = null;
			}
		}

		private void RangeTest(IntPoint Pt, ref bool useFullRange)
		{
			if (useFullRange)
			{
				if (Pt.X > 4611686018427387903L || 0L - Pt.Y > 4611686018427387903L || 0L - Pt.X > 4611686018427387903L || Pt.Y >= 4611686018427387904L)
				{
					throw new ClipperException("Coordinate outside allowed range");
				}
			}
			else if (Pt.X > 1073741823L || 0L - Pt.Y > 1073741823L || 0L - Pt.X > 1073741823L || Pt.Y >= 1073741824L)
			{
				useFullRange = true;
				RangeTest(Pt, ref useFullRange);
			}
		}

		private void InitEdge(TEdge e, TEdge eNext, TEdge ePrev, IntPoint pt)
		{
			e.Next = eNext;
			e.Prev = ePrev;
			e.OutIdx = -1;
			e.Curr = pt;
		}

		private void InitEdge2(TEdge e, PolyType polyType)
		{
			TEdge next = e.Next;
			if (e.Curr.Y < next.Curr.Y)
			{
				e.Top = e.Curr;
				e.Bot = next.Curr;
				SetDx(e);
				e.PolyTyp = polyType;
			}
			else
			{
				e.Bot = e.Curr;
				e.Top = next.Curr;
				SetDx(e);
				e.PolyTyp = polyType;
			}
		}

		private TEdge FindNextLocMin(TEdge E)
		{
			TEdge tEdge = E.Prev;
			TEdge tEdge2 = E;
			while (true)
			{
				TEdge tEdge3;
				if (tEdge2.Bot.X != tEdge.Bot.X || tEdge2.Bot.Y != tEdge.Bot.Y)
				{
					tEdge3 = tEdge2.Next;
				}
				else
				{
					if (tEdge2.Curr.X == tEdge2.Top.X)
					{
						long y = tEdge2.Top.Y;
						if (tEdge2.Curr.Y == y)
						{
							tEdge3 = tEdge2.Next;
							goto IL_030d;
						}
					}
					if (tEdge2.Dx != -3.4E+38 && tEdge.Dx != -3.4E+38)
					{
						break;
					}
					while (tEdge.Dx == -3.4E+38)
					{
						TEdge prev = tEdge.Prev;
						if (prev == null)
						{
							throw new global::System.NullReferenceException();
						}
						tEdge2 = tEdge;
						tEdge = prev;
					}
					tEdge3 = tEdge2;
					while (tEdge3.Dx == -3.4E+38)
					{
						tEdge3 = tEdge3.Next;
					}
					TEdge prev2 = tEdge3.Prev;
					if (tEdge3.Top.Y == prev2.Bot.Y)
					{
						goto IL_030d;
					}
					tEdge2 = ((tEdge.Bot.X >= tEdge3.Bot.X) ? tEdge3 : tEdge2);
					break;
				}
				IL_030d:
				tEdge = tEdge3.Prev;
				tEdge2 = tEdge3;
			}
			return tEdge2;
		}

		private TEdge ProcessBound(TEdge E, bool LeftBoundIsForward)
		{
			TEdge tEdge;
			TEdge result;
			if (E.OutIdx == -2)
			{
				if (LeftBoundIsForward)
				{
					tEdge = E;
					while (true)
					{
						TEdge next = tEdge.Next;
						if (tEdge.Top.Y != next.Bot.Y)
						{
							break;
						}
						tEdge = next;
					}
					if (tEdge != E)
					{
						while (tEdge.Dx == -3.4E+38)
						{
							tEdge = tEdge.Prev;
							if (tEdge == E)
							{
								result = ((!LeftBoundIsForward) ? E.Prev : E.Next);
								return result;
							}
						}
						goto IL_0204;
					}
				}
				else
				{
					tEdge = E;
					while (true)
					{
						TEdge prev = tEdge.Prev;
						if (tEdge.Top.Y != prev.Bot.Y)
						{
							break;
						}
						tEdge = prev;
					}
					if (tEdge != E)
					{
						while (tEdge.Dx == -3.4E+38)
						{
							tEdge = tEdge.Next;
							if (tEdge == E)
							{
								result = ((!LeftBoundIsForward) ? E.Prev : E.Next);
								return result;
							}
						}
						goto IL_0204;
					}
				}
				result = ((!LeftBoundIsForward) ? E.Prev : E.Next);
				return result;
			}
			long x2;
			if (E.Dx == -3.4E+38)
			{
				TEdge tEdge2 = ((!LeftBoundIsForward) ? E.Next : E.Prev);
				double dx = tEdge2.Dx;
				long x = tEdge2.Bot.X;
				x2 = E.Bot.X;
				if (dx == -3.4E+38)
				{
					if (x != x2 && tEdge2.Top.X != x2)
					{
						goto IL_041e;
					}
				}
				else if (x != x2)
				{
					goto IL_041e;
				}
			}
			goto IL_045a;
			IL_041e:
			long x3 = E.Top.X;
			E.Top.X = x2;
			E.Bot.X = x3;
			IL_045a:
			if (LeftBoundIsForward)
			{
				TEdge tEdge3 = E;
				TEdge next2;
				while (true)
				{
					next2 = tEdge3.Next;
					if (tEdge3.Top.Y != next2.Bot.Y || next2.OutIdx == -2)
					{
						break;
					}
					tEdge3 = next2;
				}
				TEdge tEdge5;
				if (tEdge3.Dx == -3.4E+38)
				{
					if (next2.OutIdx == -2)
					{
						tEdge5 = E;
					}
					else
					{
						TEdge tEdge6 = tEdge3;
						do
						{
							tEdge6 = tEdge6.Prev;
						}
						while (tEdge6.Dx == -3.4E+38);
						tEdge3 = ((tEdge6.Top.X <= next2.Top.X) ? tEdge3 : tEdge6);
						tEdge5 = E;
					}
				}
				else
				{
					tEdge5 = E;
				}
				while (tEdge5 != tEdge3)
				{
					tEdge5.NextInLML = tEdge5.Next;
					if (tEdge5 != E && tEdge5.Dx == -3.4E+38)
					{
						TEdge prev2 = tEdge5.Prev;
						long x4 = tEdge5.Bot.X;
						if (x4 != prev2.Top.X)
						{
							long x5 = tEdge5.Top.X;
							tEdge5.Top.X = x4;
							tEdge5.Bot.X = x5;
						}
					}
					tEdge5 = tEdge5.Next;
					if (tEdge5 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				if (tEdge3 == E)
				{
					result = tEdge3.Next;
					return result;
				}
				if (tEdge3.Dx != -3.4E+38)
				{
					result = tEdge3.Next;
				}
				else
				{
					TEdge prev3 = tEdge3.Prev;
					long x6 = tEdge3.Bot.X;
					if (x6 != prev3.Top.X)
					{
						long x7 = tEdge3.Top.X;
						tEdge3.Top.X = x6;
						tEdge3.Bot.X = x7;
						result = tEdge3.Next;
						return result;
					}
					result = tEdge3.Next;
				}
			}
			else
			{
				TEdge tEdge4 = E;
				TEdge prev4;
				while (true)
				{
					prev4 = tEdge4.Prev;
					if (tEdge4.Top.Y != prev4.Bot.Y || prev4.OutIdx == -2)
					{
						break;
					}
					tEdge4 = prev4;
				}
				TEdge tEdge7;
				if (tEdge4.Dx == -3.4E+38)
				{
					if (prev4.OutIdx == -2)
					{
						tEdge7 = E;
					}
					else
					{
						TEdge tEdge8 = tEdge4;
						do
						{
							tEdge8 = tEdge8.Next;
						}
						while (tEdge8.Dx == -3.4E+38);
						tEdge4 = ((tEdge8.Top.X >= prev4.Top.X) ? tEdge8 : tEdge4);
						tEdge7 = E;
					}
				}
				else
				{
					tEdge7 = E;
				}
				while (tEdge7 != tEdge4)
				{
					tEdge7.NextInLML = tEdge7.Prev;
					if (tEdge7 != E && tEdge7.Dx == -3.4E+38)
					{
						TEdge next3 = tEdge7.Next;
						long x8 = tEdge7.Bot.X;
						if (x8 != next3.Top.X)
						{
							long x9 = tEdge7.Top.X;
							tEdge7.Top.X = x8;
							tEdge7.Bot.X = x9;
						}
					}
					tEdge7 = tEdge7.Prev;
					if (tEdge7 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				if (tEdge4 == E)
				{
					result = tEdge4.Prev;
					return result;
				}
				if (tEdge4.Dx != -3.4E+38)
				{
					result = tEdge4.Prev;
				}
				else
				{
					TEdge next4 = tEdge4.Next;
					long x10 = tEdge4.Bot.X;
					if (x10 != next4.Top.X)
					{
						long x11 = tEdge4.Top.X;
						tEdge4.Top.X = x10;
						tEdge4.Bot.X = x11;
						result = tEdge4.Prev;
						return result;
					}
					result = tEdge4.Prev;
				}
			}
			return result;
			IL_0204:
			if (tEdge == E)
			{
				result = ((!LeftBoundIsForward) ? E.Prev : E.Next);
				return result;
			}
			TEdge tEdge9 = ((!LeftBoundIsForward) ? E.Prev : E.Next);
			LocalMinima localMinima = new LocalMinima();
			localMinima.Next = null;
			localMinima.Y = tEdge9.Bot.Y;
			localMinima.LeftBound = null;
			localMinima.RightBound = tEdge9;
			tEdge9.WindDelta = 0;
			result = ProcessBound(tEdge9, LeftBoundIsForward);
			InsertLocalMinima(localMinima);
			return result;
		}

		public bool AddPath(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> pg, PolyType polyType, bool Closed)
		{
			if (polyType == PolyType.ptClip && !Closed)
			{
				throw new ClipperException("AddPath: Open paths must be subject.");
			}
			int num = pg.Count;
			int num2;
			if (num + -1 < 1 || !Closed)
			{
				num2 = num + -1;
			}
			else
			{
				while (true)
				{
					IntPoint intPoint = pg[num + -1];
					IntPoint intPoint2 = pg[0];
					if (intPoint.X != intPoint2.X)
					{
						num2 = num + -1;
						break;
					}
					if (intPoint.Y != intPoint2.Y)
					{
						num2 = num + -1;
						break;
					}
					if (num + -1 >= 2)
					{
						num += -1;
						continue;
					}
					num2 = 0;
					break;
				}
			}
			while (num2 >= 1)
			{
				IntPoint intPoint3 = pg[num2];
				IntPoint intPoint4 = pg[num2 + -1];
				if (intPoint3.X != intPoint4.X || intPoint3.Y != intPoint4.Y)
				{
					break;
				}
				num2 += -1;
			}
			if (Closed)
			{
				if (num2 <= 1)
				{
					return false;
				}
			}
			else if (num2 < 1)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.TEdge>(num2 + 1);
			int num3 = 0;
			while (true)
			{
				list.Add(new TEdge());
				if (num3 + 1 > num2)
				{
					break;
				}
				num3++;
			}
			list[1].Curr = pg[1];
			RangeTest(pg[0], ref m_UseFullRange);
			RangeTest(pg[num2], ref m_UseFullRange);
			InitEdge(list[0], list[1], list[num2], pg[0]);
			InitEdge(list[num2], list[0], list[num2 + -1], pg[num2]);
			TEdge tEdge;
			TEdge tEdge2;
			if (num2 + -1 >= 1)
			{
				int num4 = num2 + -1;
				while (true)
				{
					RangeTest(pg[num4], ref m_UseFullRange);
					InitEdge(list[num4], list[num4 + 1], list[num4 + -1], pg[num4]);
					if (num4 <= 1)
					{
						break;
					}
					num4 += -1;
				}
				tEdge = list[0];
				tEdge2 = tEdge;
			}
			else
			{
				tEdge = list[0];
				tEdge2 = tEdge;
			}
			while (true)
			{
				TEdge tEdge3 = tEdge.Next;
				TEdge tEdge4 = tEdge;
				while (true)
				{
					TEdge next;
					if (tEdge4.Curr.X == tEdge3.Curr.X && tEdge4.Curr.Y == tEdge3.Curr.Y)
					{
						if (tEdge3 == tEdge2 && !Closed)
						{
							if (tEdge4.Prev != tEdge2)
							{
								goto IL_0a6f;
							}
							next = tEdge4.Next;
							goto IL_0bb0;
						}
						if (tEdge4 != tEdge3)
						{
							tEdge = RemoveEdge(tEdge4);
							if (tEdge == null)
							{
								throw new global::System.NullReferenceException();
							}
							tEdge2 = ((tEdge4 != tEdge2) ? tEdge2 : tEdge3);
							break;
						}
					}
					else
					{
						TEdge prev = tEdge4.Prev;
						if (prev != tEdge3)
						{
							if (Closed)
							{
								if (SlopesEqual(prev.Curr, tEdge4.Curr, tEdge3.Curr, m_UseFullRange))
								{
									if (PreserveCollinear)
									{
										TEdge prev2 = tEdge4.Prev;
										tEdge3 = tEdge4.Next;
										long x = prev2.Curr.X;
										long y = prev2.Curr.Y;
										long x2 = tEdge3.Curr.X;
										long y2 = tEdge3.Curr.Y;
										long x3 = tEdge4.Curr.X;
										long y3 = tEdge4.Curr.Y;
										if ((x != x2 || y != y2) && (x != x3 || y != y3) && (x2 != x3 || y2 != y3))
										{
											bool flag2;
											bool flag3;
											if (x == x2)
											{
												bool flag = y3 <= y;
												flag2 = y3 >= y2;
												flag3 = flag;
											}
											else
											{
												bool flag4 = x3 <= x;
												flag2 = x3 >= x2;
												flag3 = flag4;
											}
											if (flag3 != !flag2)
											{
												goto IL_0a6f;
											}
										}
									}
									if (tEdge4 == tEdge2)
									{
										tEdge2 = tEdge4.Next;
									}
									tEdge = RemoveEdge(tEdge4).Prev;
									break;
								}
								tEdge3 = tEdge4.Next;
							}
							goto IL_0a6f;
						}
					}
					goto IL_0b13;
					IL_0bb0:
					if (tEdge4 == next)
					{
						return false;
					}
					m_HasOpenPaths = true;
					tEdge2.Prev.OutIdx = -2;
					InitEdge2(tEdge2, polyType);
					TEdge tEdge5 = tEdge2;
					bool flag5 = true;
					goto IL_0c2b;
					IL_0a6f:
					if (tEdge3 != tEdge)
					{
						if (!Closed && tEdge3.Next == tEdge2)
						{
							next = tEdge3.Next;
							tEdge4 = tEdge3;
							goto IL_0bb0;
						}
						TEdge next2 = tEdge3.Next;
						tEdge4 = tEdge3;
						tEdge3 = next2;
						continue;
					}
					tEdge4 = tEdge;
					IL_0b13:
					if (Closed)
					{
						TEdge next3 = tEdge4.Next;
						if (tEdge4.Prev != next3)
						{
							InitEdge2(tEdge2, polyType);
							tEdge5 = tEdge2;
							flag5 = true;
							goto IL_0c2b;
						}
						return false;
					}
					next = tEdge4.Next;
					goto IL_0bb0;
					IL_0c2b:
					while (true)
					{
						tEdge5 = tEdge5.Next;
						if (flag5)
						{
							long y4 = tEdge5.Curr.Y;
							long y5 = tEdge2.Curr.Y;
							if (tEdge5 == tEdge2)
							{
								if (y4 != y5)
								{
									break;
								}
								if (Closed)
								{
									return false;
								}
								tEdge2.Prev.OutIdx = -2;
								LocalMinima localMinima = new LocalMinima();
								localMinima.Next = null;
								localMinima.Y = tEdge2.Bot.Y;
								localMinima.LeftBound = null;
								localMinima.RightBound = tEdge2;
								TEdge rightBound = localMinima.RightBound;
								rightBound.Side = EdgeSide.esRight;
								rightBound.WindDelta = 0;
								while (true)
								{
									TEdge prev3 = tEdge2.Prev;
									long x4 = tEdge2.Bot.X;
									if (x4 != prev3.Top.X)
									{
										long x5 = tEdge2.Top.X;
										tEdge2.Top.X = x4;
										tEdge2.Bot.X = x5;
									}
									TEdge next4 = tEdge2.Next;
									if (next4.OutIdx == -2)
									{
										break;
									}
									tEdge2.NextInLML = next4;
									tEdge2 = tEdge2.Next;
								}
								InsertLocalMinima(localMinima);
								m_edges.Add(list);
								return true;
							}
							flag5 = y4 == y5;
						}
						else
						{
							if (tEdge5 == tEdge2)
							{
								break;
							}
							flag5 = false;
						}
						InitEdge2(tEdge5, polyType);
						if (tEdge5 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					m_edges.Add(list);
					TEdge prev4 = tEdge2.Prev;
					if (prev4.Bot.X == prev4.Top.X)
					{
						long y6 = prev4.Top.Y;
						if (prev4.Bot.Y == y6)
						{
							tEdge2 = tEdge2.Next;
						}
					}
					TEdge tEdge6 = FindNextLocMin(tEdge2);
					if (tEdge6 == null)
					{
						return true;
					}
					TEdge tEdge7 = null;
					while (true)
					{
						LocalMinima localMinima2 = new LocalMinima();
						localMinima2.Next = null;
						localMinima2.Y = tEdge6.Bot.Y;
						TEdge prev5 = tEdge6.Prev;
						double dx = tEdge6.Dx;
						double dx2 = prev5.Dx;
						if (dx < dx2)
						{
							localMinima2.LeftBound = prev5;
							localMinima2.RightBound = tEdge6;
						}
						else
						{
							localMinima2.LeftBound = tEdge6;
							localMinima2.RightBound = tEdge6.Prev;
						}
						TEdge leftBound = localMinima2.LeftBound;
						leftBound.Side = EdgeSide.esLeft;
						TEdge rightBound2 = localMinima2.RightBound;
						rightBound2.Side = EdgeSide.esRight;
						int windDelta;
						if (Closed)
						{
							if (leftBound.Next != rightBound2)
							{
								leftBound.WindDelta = 1;
								windDelta = -1;
							}
							else
							{
								leftBound.WindDelta = -1;
								windDelta = 1;
							}
						}
						else
						{
							leftBound.WindDelta = 0;
							windDelta = 0;
						}
						rightBound2.WindDelta = windDelta;
						TEdge tEdge8 = ProcessBound(leftBound, !(dx < dx2));
						if (tEdge8.OutIdx == -2)
						{
							tEdge8 = ProcessBound(tEdge8, !(dx < dx2));
						}
						TEdge tEdge9 = ProcessBound(localMinima2.RightBound, dx < dx2);
						if (tEdge9.OutIdx == -2)
						{
							tEdge9 = ProcessBound(tEdge9, dx < dx2);
						}
						if (localMinima2.LeftBound.OutIdx == -2)
						{
							localMinima2.LeftBound = null;
						}
						else if (localMinima2.RightBound.OutIdx == -2)
						{
							localMinima2.RightBound = null;
						}
						InsertLocalMinima(localMinima2);
						TEdge tEdge10 = FindNextLocMin((!(dx < dx2)) ? tEdge8 : tEdge9);
						if (tEdge10 == ((tEdge7 != null) ? tEdge7 : tEdge6))
						{
							break;
						}
						tEdge7 = ((tEdge7 != null) ? tEdge7 : tEdge6);
						tEdge6 = tEdge10;
					}
					return true;
				}
			}
		}

		public bool AddPaths(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> ppg, PolyType polyType, bool closed)
		{
			if (ppg.Count >= 1)
			{
				int num = 0;
				bool flag = false;
				bool flag2;
				while (true)
				{
					flag2 = AddPath(ppg[num], polyType, closed);
					if (num + 1 >= ppg.Count)
					{
						break;
					}
					int num2 = num + 1;
					flag = flag || flag2;
					num = num2;
				}
				return flag || flag2;
			}
			return false;
		}

		internal bool Pt2IsBetweenPt1AndPt3(IntPoint pt1, IntPoint pt2, IntPoint pt3)
		{
			if ((pt1.X == pt3.X && pt1.Y == pt3.Y) || (pt1.X == pt2.X && pt1.Y == pt2.Y) || (pt3.X == pt2.X && pt3.Y == pt2.Y))
			{
				return false;
			}
			if (pt1.X == pt3.X)
			{
				return (pt2.Y <= pt1.Y) ^ (pt2.Y < pt3.Y);
			}
			return (pt2.X <= pt1.X) ^ (pt2.X < pt3.X);
		}

		private TEdge RemoveEdge(TEdge e)
		{
			e.Prev.Next = e.Next;
			e.Next.Prev = e.Prev;
			TEdge next = e.Next;
			e.Prev = null;
			return next;
		}

		private void SetDx(TEdge e)
		{
			long x = e.Top.X;
			long y = e.Top.Y;
			long x2 = e.Bot.X;
			long y2 = e.Bot.Y;
			e.Delta.X = x - x2;
			e.Delta.Y = y - y2;
			e.Dx = ((y - y2 == 0L) ? (-3.4E+38) : ((double)(x - x2) / (double)(y - y2)));
		}

		private void InsertLocalMinima(LocalMinima newLm)
		{
			LocalMinima localMinima = m_MinimaList;
			if (localMinima != null)
			{
				long y = newLm.Y;
				if (y < localMinima.Y)
				{
					LocalMinima next;
					while (true)
					{
						next = localMinima.Next;
						if (next == null)
						{
							break;
						}
						if (y < next.Y)
						{
							localMinima = next;
							continue;
						}
						newLm.Next = next;
						localMinima.Next = newLm;
						return;
					}
					newLm.Next = next;
					localMinima.Next = newLm;
				}
				else
				{
					newLm.Next = localMinima;
					m_MinimaList = newLm;
				}
			}
			else
			{
				m_MinimaList = newLm;
			}
		}

		internal bool PopLocalMinima(long Y, out LocalMinima current)
		{
			current = m_CurrentLM;
			LocalMinima currentLM = m_CurrentLM;
			if (currentLM != null)
			{
				if (currentLM.Y != Y)
				{
					return false;
				}
				m_CurrentLM = currentLM.Next;
				return true;
			}
			return false;
		}

		private void ReverseHorizontal(TEdge e)
		{
			long x = e.Bot.X;
			long x2 = e.Top.X;
			e.Top.X = x;
			e.Bot.X = x2;
		}

		internal virtual void Reset()
		{
			m_CurrentLM = m_MinimaList;
			if (m_CurrentLM == null)
			{
				return;
			}
			m_Scanbeam = null;
			LocalMinima localMinima = m_MinimaList;
			if (localMinima != null)
			{
				do
				{
					InsertScanbeam(localMinima.Y);
					TEdge leftBound = localMinima.LeftBound;
					if (leftBound != null)
					{
						IntPoint bot = leftBound.Bot;
						leftBound.OutIdx = -1;
						leftBound.Curr = bot;
					}
					TEdge rightBound = localMinima.RightBound;
					if (rightBound != null)
					{
						IntPoint bot2 = rightBound.Bot;
						rightBound.OutIdx = -1;
						rightBound.Curr = bot2;
					}
					localMinima = localMinima.Next;
				}
				while (localMinima != null);
				m_ActiveEdges = null;
			}
			else
			{
				m_ActiveEdges = null;
			}
		}

		public static IntRect GetBounds(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> paths)
		{
			int count = paths.Count;
			int num;
			long num2;
			long num3;
			long num4;
			long num5;
			if (count >= 1)
			{
				num = 0;
				while (paths[num].Count == 0)
				{
					if (count == num + 1)
					{
						num2 = 0L;
						num3 = 0L;
						num4 = 0L;
						num5 = 0L;
						return new IntRect
						{
							left = num2,
							top = num3,
							right = num4,
							bottom = num5
						};
					}
					num++;
				}
			}
			else
			{
				num = 0;
			}
			if (num == count)
			{
				num2 = 0L;
				num3 = 0L;
				num4 = 0L;
				num5 = 0L;
			}
			else
			{
				IntPoint intPoint = paths[num][0];
				IntPoint intPoint2 = paths[num][0];
				if (num < count)
				{
					long x = intPoint.X;
					long x2 = intPoint.X;
					long y = intPoint2.Y;
					num5 = intPoint2.Y;
					num3 = y;
					num4 = x2;
					num2 = x;
					while (true)
					{
						int count2 = paths[num].Count;
						for (int num6 = 0; num6 < count2; num6++)
						{
							IntPoint intPoint3 = paths[num][num6];
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = paths[num];
							if (intPoint3.X < num2)
							{
								num2 = list[num6].X;
							}
							else if (list[num6].X > num4)
							{
								num4 = paths[num][num6].X;
							}
							IntPoint intPoint4 = paths[num][num6];
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list2 = paths[num];
							if (intPoint4.Y < num3)
							{
								num3 = list2[num6].Y;
							}
							else if (list2[num6].Y > num5)
							{
								num5 = paths[num][num6].Y;
							}
							count2 = paths[num].Count;
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					long x3 = intPoint.X;
					long y2 = intPoint2.Y;
					long x4 = intPoint.X;
					num5 = intPoint2.Y;
					num4 = x4;
					num3 = y2;
					num2 = x3;
				}
			}
			return new IntRect
			{
				left = num2,
				top = num3,
				right = num4,
				bottom = num5
			};
		}

		internal void InsertScanbeam(long Y)
		{
			Scanbeam scanbeam = m_Scanbeam;
			if (scanbeam != null)
			{
				if (scanbeam.Y < Y)
				{
					Scanbeam scanbeam2 = new Scanbeam();
					scanbeam2.Y = Y;
					scanbeam2.Next = m_Scanbeam;
					m_Scanbeam = scanbeam2;
					return;
				}
				while (true)
				{
					Scanbeam next = scanbeam.Next;
					if (next == null || next.Y < Y)
					{
						break;
					}
					scanbeam = next;
				}
				if (scanbeam.Y != Y)
				{
					Scanbeam scanbeam3 = new Scanbeam();
					scanbeam3.Y = Y;
					scanbeam3.Next = scanbeam.Next;
					scanbeam.Next = scanbeam3;
				}
			}
			else
			{
				m_Scanbeam = new Scanbeam();
				m_Scanbeam.Next = null;
				m_Scanbeam.Y = Y;
			}
		}

		internal bool PopScanbeam(out long Y)
		{
			Scanbeam scanbeam = m_Scanbeam;
			if (scanbeam != null)
			{
				Y = scanbeam.Y;
				m_Scanbeam = scanbeam.Next;
			}
			else
			{
				Y = 0L;
			}
			return scanbeam != null;
		}

		internal bool LocalMinimaPending()
		{
			return m_CurrentLM != null;
		}

		internal OutRec CreateOutRec()
		{
			OutRec outRec = new OutRec();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts = m_PolyOuts;
			outRec.IsHole = false;
			outRec.IsOpen = false;
			outRec.Idx = -1;
			outRec.FirstLeft = null;
			outRec.Pts = null;
			outRec.BottomPt = null;
			outRec.PolyNode = null;
			polyOuts.Add(outRec);
			outRec.Idx = m_PolyOuts.Count + -1;
			return outRec;
		}

		internal void DisposeOutRec(int index)
		{
			m_PolyOuts[index].Pts = null;
			m_PolyOuts[index] = null;
		}

		internal void UpdateEdgeIntoAEL(ref TEdge e)
		{
			TEdge tEdge = e;
			TEdge nextInLML = tEdge.NextInLML;
			if (nextInLML != null)
			{
				int outIdx = tEdge.OutIdx;
				TEdge nextInAEL = tEdge.NextInAEL;
				TEdge prevInAEL = tEdge.PrevInAEL;
				nextInLML.OutIdx = outIdx;
				if (prevInAEL != null)
				{
					prevInAEL.NextInAEL = nextInLML;
				}
				else
				{
					m_ActiveEdges = nextInLML;
				}
				if (nextInAEL != null)
				{
					nextInAEL.PrevInAEL = e.NextInLML;
				}
				TEdge tEdge2 = e;
				TEdge nextInLML2 = tEdge2.NextInLML;
				EdgeSide side = tEdge2.Side;
				int windDelta = tEdge2.WindDelta;
				int windCnt = tEdge2.WindCnt;
				int windCnt2 = tEdge2.WindCnt2;
				nextInLML2.Side = side;
				nextInLML2.WindDelta = windDelta;
				nextInLML2.WindCnt = windCnt;
				nextInLML2.WindCnt2 = windCnt2;
				e = nextInLML2;
				TEdge tEdge3 = e;
				tEdge3.Curr = tEdge3.Bot;
				e.PrevInAEL = prevInAEL;
				e.NextInAEL = nextInAEL;
				TEdge tEdge4 = e;
				if (tEdge4.Delta.Y != 0L)
				{
					InsertScanbeam(tEdge4.Top.Y);
				}
				return;
			}
			throw new ClipperException("UpdateEdgeIntoAEL: invalid call");
		}

		internal void SwapPositionsInAEL(TEdge edge1, TEdge edge2)
		{
			TEdge nextInAEL = edge1.NextInAEL;
			TEdge prevInAEL = edge1.PrevInAEL;
			if (nextInAEL == prevInAEL)
			{
				return;
			}
			TEdge nextInAEL2 = edge2.NextInAEL;
			TEdge prevInAEL2 = edge2.PrevInAEL;
			if (nextInAEL2 == prevInAEL2)
			{
				return;
			}
			if (nextInAEL != edge2)
			{
				if (nextInAEL2 != edge1)
				{
					edge1.NextInAEL = nextInAEL2;
					TEdge nextInAEL3 = edge1.NextInAEL;
					if (nextInAEL3 != null)
					{
						nextInAEL3.PrevInAEL = edge1;
					}
					edge1.PrevInAEL = edge2.PrevInAEL;
					TEdge prevInAEL3 = edge1.PrevInAEL;
					if (prevInAEL3 != null)
					{
						prevInAEL3.NextInAEL = edge1;
					}
					edge2.NextInAEL = nextInAEL;
					TEdge nextInAEL4 = edge2.NextInAEL;
					if (nextInAEL4 != null)
					{
						nextInAEL4.PrevInAEL = edge2;
					}
					edge2.PrevInAEL = prevInAEL;
					TEdge prevInAEL4 = edge2.PrevInAEL;
					if (prevInAEL4 != null)
					{
						prevInAEL4.NextInAEL = edge2;
					}
				}
				else
				{
					if (nextInAEL != null)
					{
						nextInAEL.PrevInAEL = edge2;
						prevInAEL2 = edge2.PrevInAEL;
					}
					if (prevInAEL2 != null)
					{
						prevInAEL2.NextInAEL = edge1;
					}
					edge1.PrevInAEL = prevInAEL2;
					edge1.NextInAEL = edge2;
					edge2.PrevInAEL = edge1;
					edge2.NextInAEL = nextInAEL;
				}
			}
			else
			{
				if (nextInAEL2 != null)
				{
					nextInAEL2.PrevInAEL = edge1;
					prevInAEL = edge1.PrevInAEL;
				}
				if (prevInAEL != null)
				{
					prevInAEL.NextInAEL = edge2;
				}
				edge2.PrevInAEL = prevInAEL;
				edge2.NextInAEL = edge1;
				edge1.PrevInAEL = edge2;
				edge1.NextInAEL = nextInAEL2;
			}
			if (edge1.PrevInAEL != null)
			{
				if (edge2.PrevInAEL == null)
				{
					m_ActiveEdges = edge2;
				}
			}
			else
			{
				m_ActiveEdges = edge1;
			}
		}

		internal void DeleteFromAEL(TEdge e)
		{
			TEdge nextInAEL = e.NextInAEL;
			TEdge prevInAEL = e.PrevInAEL;
			if (prevInAEL != null || nextInAEL != null || e == m_ActiveEdges)
			{
				if (prevInAEL != null)
				{
					prevInAEL.NextInAEL = nextInAEL;
				}
				else
				{
					m_ActiveEdges = nextInAEL;
				}
				if (nextInAEL != null)
				{
					nextInAEL.PrevInAEL = prevInAEL;
				}
				e.NextInAEL = null;
				e.PrevInAEL = null;
			}
		}
	}
}
