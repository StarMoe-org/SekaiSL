using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class Clipper : ClipperBase
	{
		internal enum NodeType
		{
			ntAny,
			ntOpen,
			ntClosed
		}

		public const int ioReverseSolution = 1;

		public const int ioStrictlySimple = 2;

		public const int ioPreserveCollinear = 4;

		private ClipType m_ClipType;

		private Maxima m_Maxima;

		private TEdge m_SortedEdges;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntersectNode> m_IntersectList;

		private global::System.Collections.Generic.IComparer<global::UnityEngine.Rendering.Universal.IntersectNode> m_IntersectNodeComparer;

		private bool m_ExecuteLocked;

		private PolyFillType m_ClipFillType;

		private PolyFillType m_SubjFillType;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> m_Joins;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> m_GhostJoins;

		private bool m_UsingPolyTree;

		public int LastIndex { get; set; }

		public bool ReverseSolution { get; set; }

		public bool StrictlySimple { get; set; }

		public Clipper(int InitOptions = 0)
		{
			m_Scanbeam = null;
			m_Maxima = null;
			m_ActiveEdges = null;
			m_SortedEdges = null;
			m_IntersectList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntersectNode>();
			m_IntersectNodeComparer = new MyIntersectNodeSort();
			m_ExecuteLocked = false;
			m_UsingPolyTree = false;
			m_PolyOuts = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec>();
			m_Joins = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join>();
			m_GhostJoins = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join>();
			ReverseSolution = (InitOptions & 1) != 0;
			StrictlySimple = (((uint)InitOptions >> 1) & 1) != 0;
			PreserveCollinear = (((uint)InitOptions >> 2) & 1) != 0;
		}

		private void InsertMaxima(long X)
		{
			Maxima maxima = new Maxima();
			maxima.X = X;
			Maxima maxima2 = m_Maxima;
			if (maxima2 != null)
			{
				if (maxima2.X > X)
				{
					maxima.Next = maxima2;
					maxima.Prev = null;
					m_Maxima = maxima;
					return;
				}
				Maxima next;
				while (true)
				{
					next = maxima2.Next;
					if (next == null || next.X > X)
					{
						break;
					}
					maxima2 = next;
				}
				if (maxima2.X != X)
				{
					maxima.Next = next;
					maxima.Prev = maxima2;
					Maxima next2 = maxima2.Next;
					if (next2 != null)
					{
						next2.Prev = maxima;
					}
					maxima2.Next = maxima;
				}
			}
			else
			{
				m_Maxima = maxima;
				m_Maxima.Next = null;
				m_Maxima.Prev = null;
			}
		}

		public bool Execute(ClipType clipType, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> solution, PolyFillType FillType = PolyFillType.pftEvenOdd)
		{
			return Execute(clipType, solution, FillType, FillType);
		}

		public bool Execute(ClipType clipType, PolyTree polytree, PolyFillType FillType = PolyFillType.pftEvenOdd)
		{
			return Execute(clipType, polytree, FillType, FillType);
		}

		public bool Execute(ClipType clipType, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> solution, PolyFillType subjFillType, PolyFillType clipFillType)
		{
			bool result;
			if (m_ExecuteLocked)
			{
				result = false;
			}
			else
			{
				if (m_HasOpenPaths)
				{
					throw new ClipperException("Error: PolyTree struct is needed for open path clipping.");
				}
				m_ExecuteLocked = true;
				int count = solution.Count;
				solution.Clear();
				m_ClipFillType = clipFillType;
				m_SubjFillType = subjFillType;
				m_ClipType = clipType;
				m_UsingPolyTree = false;
				try
				{
					result = false;
					bool flag = ExecuteInternal();
					if (!flag)
					{
						result = flag;
					}
					else
					{
						result = true;
						BuildResult(solution);
						result = flag;
					}
				}
				finally
				{
					DisposeAllPolyPts();
					m_ExecuteLocked = false;
				}
			}
			return result;
		}

		public bool Execute(ClipType clipType, PolyTree polytree, PolyFillType subjFillType, PolyFillType clipFillType)
		{
			bool result;
			if (m_ExecuteLocked)
			{
				result = false;
			}
			else
			{
				m_ClipFillType = clipFillType;
				m_SubjFillType = subjFillType;
				m_ClipType = clipType;
				m_ExecuteLocked = true;
				m_UsingPolyTree = true;
				try
				{
					result = false;
					bool flag = ExecuteInternal();
					if (!flag)
					{
						result = flag;
					}
					else
					{
						result = true;
						BuildResult2(polytree);
						result = flag;
					}
				}
				finally
				{
					DisposeAllPolyPts();
					m_ExecuteLocked = false;
				}
			}
			return result;
		}

		internal void FixHoleLinkage(OutRec outRec)
		{
			OutRec firstLeft = outRec.FirstLeft;
			if (firstLeft == null)
			{
				return;
			}
			bool isHole = outRec.IsHole;
			bool isHole2 = firstLeft.IsHole;
			if (isHole != isHole2 && firstLeft.Pts != null)
			{
				return;
			}
			while (isHole == isHole2 || firstLeft.Pts == null)
			{
				firstLeft = firstLeft.FirstLeft;
				if (firstLeft == null)
				{
					outRec.FirstLeft = null;
					return;
				}
				isHole2 = firstLeft.IsHole;
			}
			outRec.FirstLeft = firstLeft;
		}

		private bool ExecuteInternal()
		{
			try
			{
				Reset();
				m_SortedEdges = null;
				m_Maxima = null;
				Scanbeam scanbeam = m_Scanbeam;
				if (scanbeam == null)
				{
					return false;
				}
				long y = scanbeam.Y;
				m_Scanbeam = scanbeam.Next;
				InsertLocalMinimaIntoAEL(y);
				while (true)
				{
					Scanbeam scanbeam2 = m_Scanbeam;
					long num;
					if (scanbeam2 != null)
					{
						num = scanbeam2.Y;
						m_Scanbeam = scanbeam2.Next;
					}
					else
					{
						if (m_CurrentLM == null)
						{
							break;
						}
						num = 0L;
					}
					ProcessHorizontals();
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> ghostJoins = m_GhostJoins;
					int count = ghostJoins.Count;
					ghostJoins.Clear();
					if (!ProcessIntersections(num))
					{
						return false;
					}
					ProcessEdgesAtTopOfScanbeam(num);
					InsertLocalMinimaIntoAEL(num);
				}
				foreach (OutRec polyOut in m_PolyOuts)
				{
					OutPt pts = polyOut.Pts;
					if (pts != null && !polyOut.IsOpen)
					{
						bool isHole = polyOut.IsHole;
						if ((ReverseSolution ^ isHole) == Area(pts) > 0.0)
						{
							ReversePolyPtLinks(polyOut.Pts);
						}
					}
				}
				JoinCommonEdges();
				foreach (OutRec polyOut2 in m_PolyOuts)
				{
					if (polyOut2.Pts != null)
					{
						if (polyOut2.IsOpen)
						{
							FixupOutPolyline(polyOut2);
						}
						else
						{
							FixupOutPolygon(polyOut2);
						}
					}
				}
				if (!StrictlySimple)
				{
					return true;
				}
				DoSimplePolygons();
				return true;
			}
			finally
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> joins = m_Joins;
				int count2 = joins.Count;
				joins.Clear();
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> ghostJoins2 = m_GhostJoins;
				int count3 = ghostJoins2.Count;
				ghostJoins2.Clear();
			}
		}

		private void DisposeAllPolyPts()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts = m_PolyOuts;
			for (int num = 0; num < polyOuts.Count; num++)
			{
				DisposeOutRec(num);
				polyOuts = m_PolyOuts;
			}
			polyOuts.Clear();
		}

		private void AddJoin(OutPt Op1, OutPt Op2, IntPoint OffPt)
		{
			Join obj = new Join();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> joins = m_Joins;
			obj.OutPt1 = Op1;
			obj.OutPt2 = Op2;
			obj.OffPt = OffPt;
			joins.Add(obj);
		}

		private void AddGhostJoin(OutPt Op, IntPoint OffPt)
		{
			Join obj = new Join();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> ghostJoins = m_GhostJoins;
			obj.OutPt1 = Op;
			obj.OffPt = OffPt;
			ghostJoins.Add(obj);
		}

		private void InsertLocalMinimaIntoAEL(long botY)
		{
			if (!PopLocalMinima(botY, out var current))
			{
				return;
			}
			LocalMinima localMinima = current;
			while (true)
			{
				TEdge leftBound = localMinima.LeftBound;
				TEdge rightBound = localMinima.RightBound;
				OutPt outPt2;
				if (leftBound != null)
				{
					InsertEdgeIntoAEL(leftBound, null);
					if (rightBound == null)
					{
						SetWindingCount(leftBound);
						if (IsContributing(leftBound))
						{
							OutPt outPt = AddOutPt(leftBound, leftBound.Bot);
						}
						InsertScanbeam(leftBound.Top.Y);
						goto IL_0a57;
					}
					InsertEdgeIntoAEL(rightBound, leftBound);
					SetWindingCount(leftBound);
					int windCnt = leftBound.WindCnt;
					int windCnt2 = leftBound.WindCnt2;
					rightBound.WindCnt = windCnt;
					rightBound.WindCnt2 = windCnt2;
					outPt2 = ((!IsContributing(leftBound)) ? null : AddLocalMinPoly(leftBound, rightBound, leftBound.Bot));
					InsertScanbeam(leftBound.Top.Y);
				}
				else
				{
					InsertEdgeIntoAEL(rightBound, null);
					SetWindingCount(rightBound);
					if (IsContributing(rightBound))
					{
						outPt2 = AddOutPt(rightBound, rightBound.Bot);
					}
					else
					{
						if (rightBound == null)
						{
							goto IL_0a57;
						}
						outPt2 = null;
					}
				}
				if (rightBound.Delta.Y != 0L)
				{
					InsertScanbeam(rightBound.Top.Y);
					if (leftBound != null)
					{
						goto IL_0329;
					}
				}
				else
				{
					TEdge nextInLML = rightBound.NextInLML;
					if (nextInLML != null)
					{
						InsertScanbeam(nextInLML.Top.Y);
					}
					AddEdgeToSEL(rightBound);
					if (leftBound != null)
					{
						goto IL_0329;
					}
				}
				IL_0a57:
				if (!PopLocalMinima(botY, out var current2))
				{
					break;
				}
				localMinima = current2;
				continue;
				IL_0329:
				if (outPt2 != null && rightBound.Delta.Y == 0L)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> ghostJoins = m_GhostJoins;
					int count = ghostJoins.Count;
					if (count >= 1 && rightBound.WindDelta != 0 && count >= 1)
					{
						int num = 0;
						while (true)
						{
							Join obj = ghostJoins[num];
							OutPt outPt3 = obj.OutPt1;
							long x = outPt3.Pt.X;
							long x2 = obj.OffPt.X;
							long x3 = rightBound.Bot.X;
							long x4 = rightBound.Top.X;
							if (((x <= x2) ? x : x2) < ((x3 <= x4) ? x4 : x3) && ((x3 <= x4) ? x3 : x4) < ((x <= x2) ? x2 : x))
							{
								AddJoin(outPt3, outPt2, obj.OffPt);
							}
							ghostJoins = m_GhostJoins;
							if (num + 1 >= ghostJoins.Count)
							{
								break;
							}
							num++;
						}
					}
				}
				if ((uint)leftBound.OutIdx >> 31 << 31 == 0)
				{
					TEdge prevInAEL = leftBound.PrevInAEL;
					if (prevInAEL != null && prevInAEL.Curr.X == leftBound.Bot.X && (uint)prevInAEL.OutIdx >> 31 << 31 == 0 && ClipperBase.SlopesEqual(prevInAEL.Curr, prevInAEL.Top, leftBound.Curr, leftBound.Top, m_UseFullRange) && leftBound.WindDelta != 0)
					{
						TEdge prevInAEL2 = leftBound.PrevInAEL;
						if (prevInAEL2.WindDelta != 0)
						{
							AddJoin(outPt2, AddOutPt(prevInAEL2, leftBound.Bot), leftBound.Top);
						}
					}
				}
				if (leftBound.NextInAEL != rightBound)
				{
					if ((uint)rightBound.OutIdx >> 31 << 31 == 0)
					{
						TEdge prevInAEL3 = rightBound.PrevInAEL;
						if ((uint)prevInAEL3.OutIdx >> 31 << 31 == 0 && ClipperBase.SlopesEqual(prevInAEL3.Curr, prevInAEL3.Top, rightBound.Curr, rightBound.Top, m_UseFullRange) && rightBound.WindDelta != 0)
						{
							TEdge prevInAEL4 = rightBound.PrevInAEL;
							if (prevInAEL4.WindDelta != 0)
							{
								AddJoin(outPt2, AddOutPt(prevInAEL4, rightBound.Bot), rightBound.Top);
							}
						}
					}
					TEdge nextInAEL = leftBound.NextInAEL;
					if (nextInAEL != null && nextInAEL != rightBound)
					{
						IntersectEdges(rightBound, nextInAEL, leftBound.Curr);
						TEdge nextInAEL2 = nextInAEL.NextInAEL;
						if (nextInAEL2 != rightBound)
						{
							do
							{
								IntersectEdges(rightBound, nextInAEL2, leftBound.Curr);
								nextInAEL2 = nextInAEL2.NextInAEL;
							}
							while (nextInAEL2 != rightBound);
						}
					}
				}
				goto IL_0a57;
			}
		}

		private void InsertEdgeIntoAEL(TEdge edge, TEdge startEdge)
		{
			TEdge activeEdges = m_ActiveEdges;
			TEdge tEdge;
			TEdge referenceHolder = default;
			ref TEdge reference = ref referenceHolder;
			TEdge reference2Holder = default;
			ref TEdge reference2 = ref reference2Holder;
			if (activeEdges != null)
			{
				if (startEdge != null)
				{
					tEdge = startEdge;
					goto IL_00c1;
				}
				if (!E2InsertsBeforeE1(activeEdges, edge))
				{
					reference = ref m_ActiveEdges;
					tEdge = reference;
					goto IL_00c1;
				}
				edge.PrevInAEL = null;
				edge.NextInAEL = m_ActiveEdges;
				m_ActiveEdges.PrevInAEL = edge;
				reference2 = ref m_ActiveEdges;
			}
			else
			{
				edge.PrevInAEL = null;
				edge.NextInAEL = null;
				reference2 = ref m_ActiveEdges;
			}
			reference2 = edge;
			return;
			IL_00c1:
			TEdge nextInAEL = tEdge.NextInAEL;
			TEdge nextInAEL2;
			if (nextInAEL == null)
			{
				nextInAEL2 = null;
			}
			else
			{
				if (!E2InsertsBeforeE1(nextInAEL, edge))
				{
					reference = ref tEdge.NextInAEL;
					tEdge = reference;
					goto IL_00c1;
				}
				nextInAEL2 = tEdge.NextInAEL;
			}
			edge.NextInAEL = nextInAEL2;
			TEdge nextInAEL3 = tEdge.NextInAEL;
			if (nextInAEL3 != null)
			{
				nextInAEL3.PrevInAEL = edge;
			}
			edge.PrevInAEL = tEdge;
			reference2 = ref tEdge.NextInAEL;
			reference2 = edge;
			return;
		}

		private bool E2InsertsBeforeE1(TEdge e1, TEdge e2)
		{
			long x = e2.Curr.X;
			long x2 = e1.Curr.X;
			if (x != x2)
			{
				return x < x2;
			}
			long y = e2.Top.Y;
			long y2 = e1.Top.Y;
			if (y > y2)
			{
				return e2.Top.X < TopX(e1, y);
			}
			return e1.Top.X > TopX(e2, y2);
		}

		private bool IsEvenOddFillType(TEdge edge)
		{
			return ((edge.PolyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType) == PolyFillType.pftEvenOdd;
		}

		private bool IsEvenOddAltFillType(TEdge edge)
		{
			return ((edge.PolyTyp != PolyType.ptSubject) ? m_SubjFillType : m_ClipFillType) == PolyFillType.pftEvenOdd;
		}

		private bool IsContributing(TEdge edge)
		{
			PolyType polyTyp = edge.PolyTyp;
			PolyFillType polyFillType = ((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType);
			PolyFillType polyFillType2 = ((polyTyp != PolyType.ptSubject) ? m_SubjFillType : m_ClipFillType);
			int num;
			if (polyFillType != PolyFillType.pftPositive)
			{
				if (polyFillType != PolyFillType.pftNonZero)
				{
					if (polyFillType == PolyFillType.pftEvenOdd)
					{
						if (edge.WindDelta == 0)
						{
							num = edge.WindCnt;
							goto IL_0169;
						}
					}
					else if (edge.WindCnt != -1)
					{
						return false;
					}
					goto IL_0188;
				}
				int windCnt = edge.WindCnt;
				num = ((windCnt < 0) ? (-windCnt) : windCnt);
			}
			else
			{
				num = edge.WindCnt;
			}
			goto IL_0169;
			IL_0188:
			ClipType clipType = m_ClipType;
			if ((uint)clipType <= 3u)
			{
				switch (clipType)
				{
				case ClipType.ctXor:
					if (edge.WindDelta == 0)
					{
						goto case ClipType.ctUnion;
					}
					return true;
				case ClipType.ctDifference:
					if (edge.PolyTyp != PolyType.ptSubject)
					{
						break;
					}
					goto case ClipType.ctUnion;
				case ClipType.ctUnion:
					if ((uint)polyFillType2 >= 2u)
					{
						int windCnt2 = edge.WindCnt2;
						if (polyFillType2 == PolyFillType.pftPositive)
						{
							return windCnt2 < 1;
						}
						return (uint)windCnt2 >> 31 == 0;
					}
					return edge.WindCnt2 == 0;
				}
				if ((uint)polyFillType2 >= 2u)
				{
					int windCnt3 = edge.WindCnt2;
					if (polyFillType2 != PolyFillType.pftPositive)
					{
						return (uint)windCnt3 >> 31 != 0;
					}
					return windCnt3 > 0;
				}
				return edge.WindCnt2 != 0;
			}
			return true;
			IL_0169:
			if (num == 1)
			{
				goto IL_0188;
			}
			return false;
		}

		private void SetWindingCount(TEdge edge)
		{
			TEdge prevInAEL = edge.PrevInAEL;
			int num;
			TEdge tEdge;
			if (prevInAEL != null)
			{
				PolyType polyTyp = edge.PolyTyp;
				int windDelta;
				while (true)
				{
					if (prevInAEL.PolyTyp == polyTyp)
					{
						windDelta = prevInAEL.WindDelta;
						if (windDelta != 0)
						{
							break;
						}
					}
					prevInAEL = prevInAEL.PrevInAEL;
					if (prevInAEL == null)
					{
						goto IL_0538;
					}
				}
				int windDelta2 = edge.WindDelta;
				int windCnt;
				if (windDelta2 != 0)
				{
					if (((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType) == PolyFillType.pftEvenOdd)
					{
						edge.WindCnt = windDelta2;
					}
					else
					{
						windCnt = prevInAEL.WindCnt;
						if ((uint)(windCnt * windDelta) >> 31 << 31 != 0)
						{
							goto IL_02b5;
						}
						edge.WindCnt = windCnt + ((windDelta2 * windDelta >= 0) ? windDelta2 : 0);
					}
				}
				else if (m_ClipType == ClipType.ctUnion)
				{
					if (((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType) != PolyFillType.pftEvenOdd)
					{
						windCnt = prevInAEL.WindCnt;
						if ((uint)(windCnt * windDelta) >> 31 << 31 != 0)
						{
							goto IL_02b5;
						}
						edge.WindCnt = ((windCnt >= 0) ? 1 : (-1)) + windCnt;
					}
					else
					{
						TEdge prevInAEL2 = prevInAEL.PrevInAEL;
						bool flag;
						if (prevInAEL2 != null)
						{
							flag = true;
							do
							{
								if (prevInAEL2.PolyTyp == polyTyp)
								{
									flag = flag != (prevInAEL2.WindDelta != 0);
								}
								prevInAEL2 = prevInAEL2.PrevInAEL;
							}
							while (prevInAEL2 != null);
						}
						else
						{
							flag = true;
						}
						edge.WindCnt = ((!flag) ? 1 : 0) & 1;
					}
				}
				else
				{
					edge.WindCnt = 1;
				}
				IL_04e3:
				num = (edge.WindCnt2 = prevInAEL.WindCnt2);
				tEdge = prevInAEL.NextInAEL;
				goto IL_05f7;
				IL_02b5:
				if ((uint)((windCnt < 0) ? (-windCnt) : windCnt) < 2u)
				{
					int windDelta3 = edge.WindDelta;
					edge.WindCnt = ((windDelta3 == 0) ? 1 : windDelta3);
				}
				else
				{
					int windDelta4 = edge.WindDelta;
					int windDelta5 = prevInAEL.WindDelta;
					edge.WindCnt = prevInAEL.WindCnt + ((windDelta4 * windDelta5 >= 0) ? windDelta4 : 0);
				}
				goto IL_04e3;
			}
			IL_0538:
			int num2 = edge.WindDelta;
			if (num2 == 0)
			{
				num2 = ((((edge.PolyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType) != PolyFillType.pftNegative) ? 1 : (-1));
			}
			edge.WindCnt = num2;
			edge.WindCnt2 = 0;
			tEdge = m_ActiveEdges;
			num = 0;
			IL_05f7:
			if (((edge.PolyTyp != PolyType.ptSubject) ? m_SubjFillType : m_ClipFillType) == PolyFillType.pftEvenOdd)
			{
				bool flag2 = tEdge != edge;
				while (flag2)
				{
					if (tEdge.WindDelta != 0)
					{
						edge.WindCnt2 = ((num == 0) ? 1 : 0) & 1;
						num = ((num == 0) ? 1 : 0) & 1;
					}
					tEdge = tEdge.NextInAEL;
					flag2 = tEdge != edge;
				}
			}
			else
			{
				if (tEdge == edge)
				{
					return;
				}
				while (true)
				{
					int windDelta6 = tEdge.WindDelta;
					edge.WindCnt2 = windDelta6 + num;
					tEdge = tEdge.NextInAEL;
					if (tEdge == edge)
					{
						break;
					}
					num = windDelta6 + num;
				}
			}
		}

		private void AddEdgeToSEL(TEdge edge)
		{
			TEdge sortedEdges = m_SortedEdges;
			if (sortedEdges != null)
			{
				edge.NextInSEL = sortedEdges;
				edge.PrevInSEL = null;
				m_SortedEdges.PrevInSEL = edge;
				m_SortedEdges = edge;
			}
			else
			{
				m_SortedEdges = edge;
				edge.PrevInSEL = null;
				edge.NextInSEL = null;
			}
		}

		internal bool PopEdgeFromSEL(out TEdge e)
		{
			e = m_SortedEdges;
			TEdge tEdge = e;
			if (tEdge != null)
			{
				m_SortedEdges = tEdge.NextInSEL;
				TEdge sortedEdges = m_SortedEdges;
				if (sortedEdges != null)
				{
					sortedEdges.PrevInSEL = null;
				}
				tEdge.NextInSEL = null;
				tEdge.PrevInSEL = null;
			}
			return tEdge != null;
		}

		private void CopyAELToSEL()
		{
			TEdge tEdge = (m_SortedEdges = m_ActiveEdges);
			if (tEdge != null)
			{
				do
				{
					tEdge.PrevInSEL = tEdge.PrevInAEL;
					tEdge.NextInSEL = tEdge.NextInAEL;
					tEdge = tEdge.NextInAEL;
				}
				while (tEdge != null);
			}
		}

		private void SwapPositionsInSEL(TEdge edge1, TEdge edge2)
		{
			TEdge nextInSEL = edge1.NextInSEL;
			if (nextInSEL == null && edge1.PrevInSEL == null)
			{
				return;
			}
			TEdge nextInSEL2 = edge2.NextInSEL;
			if (nextInSEL2 != null)
			{
				if (nextInSEL != edge2)
				{
					goto IL_00e5;
				}
				nextInSEL2.PrevInSEL = edge1;
			}
			else
			{
				if (edge2.PrevInSEL == null)
				{
					return;
				}
				if (nextInSEL != edge2)
				{
					goto IL_00e5;
				}
			}
			TEdge prevInSEL = edge1.PrevInSEL;
			if (prevInSEL != null)
			{
				prevInSEL.NextInSEL = edge2;
			}
			edge2.PrevInSEL = prevInSEL;
			edge2.NextInSEL = edge1;
			edge1.PrevInSEL = edge2;
			edge1.NextInSEL = nextInSEL2;
			IL_034f:
			if (edge1.PrevInSEL != null)
			{
				if (edge2.PrevInSEL == null)
				{
					m_SortedEdges = edge2;
				}
			}
			else
			{
				m_SortedEdges = edge1;
			}
			return;
			IL_00e5:
			if (nextInSEL2 != edge1)
			{
				TEdge prevInSEL2 = edge1.PrevInSEL;
				edge1.NextInSEL = nextInSEL2;
				TEdge nextInSEL3 = edge1.NextInSEL;
				if (nextInSEL3 != null)
				{
					nextInSEL3.PrevInSEL = edge1;
				}
				edge1.PrevInSEL = edge2.PrevInSEL;
				TEdge prevInSEL3 = edge1.PrevInSEL;
				if (prevInSEL3 != null)
				{
					prevInSEL3.NextInSEL = edge1;
				}
				edge2.NextInSEL = nextInSEL;
				TEdge nextInSEL4 = edge2.NextInSEL;
				if (nextInSEL4 != null)
				{
					nextInSEL4.PrevInSEL = edge2;
				}
				edge2.PrevInSEL = prevInSEL2;
				TEdge prevInSEL4 = edge2.PrevInSEL;
				if (prevInSEL4 != null)
				{
					prevInSEL4.NextInSEL = edge2;
				}
			}
			else
			{
				if (nextInSEL != null)
				{
					nextInSEL.PrevInSEL = edge2;
				}
				TEdge prevInSEL5 = edge2.PrevInSEL;
				if (prevInSEL5 != null)
				{
					prevInSEL5.NextInSEL = edge1;
				}
				edge1.PrevInSEL = prevInSEL5;
				edge1.NextInSEL = edge2;
				edge2.PrevInSEL = edge1;
				edge2.NextInSEL = nextInSEL;
			}
			goto IL_034f;
		}

		private void AddLocalMaxPoly(TEdge e1, TEdge e2, IntPoint pt)
		{
			OutPt outPt = AddOutPt(e1, pt);
			if (e2.WindDelta == 0)
			{
				OutPt outPt2 = AddOutPt(e2, pt);
			}
			int outIdx = e1.OutIdx;
			int outIdx2 = e2.OutIdx;
			if (outIdx == outIdx2)
			{
				e1.OutIdx = -1;
				e2.OutIdx = -1;
				return;
			}
			TEdge e3;
			TEdge e4;
			if (outIdx < outIdx2)
			{
				e3 = e1;
				e4 = e2;
			}
			else
			{
				e3 = e2;
				e4 = e1;
			}
			AppendPolygon(e3, e4);
		}

		private OutPt AddLocalMinPoly(TEdge e1, TEdge e2, IntPoint pt)
		{
			OutPt outPt;
			EdgeSide side;
			EdgeSide side2;
			TEdge tEdge;
			TEdge tEdge2;
			if (e2.Delta.Y != 0L)
			{
				if (e1.Dx > e2.Dx)
				{
					outPt = AddOutPt(e1, pt);
					e2.OutIdx = e1.OutIdx;
					side = EdgeSide.esLeft;
					side2 = EdgeSide.esRight;
					tEdge = e1;
					tEdge2 = e2;
				}
				else
				{
					outPt = AddOutPt(e2, pt);
					e1.OutIdx = e2.OutIdx;
					side = EdgeSide.esRight;
					side2 = EdgeSide.esLeft;
					tEdge = e2;
					tEdge2 = e1;
				}
			}
			else
			{
				outPt = AddOutPt(e1, pt);
				e2.OutIdx = e1.OutIdx;
				side = EdgeSide.esLeft;
				side2 = EdgeSide.esRight;
				tEdge = e1;
				tEdge2 = e2;
			}
			e1.Side = side;
			e2.Side = side2;
			TEdge tEdge3 = ((tEdge.PrevInAEL != tEdge2) ? tEdge.PrevInAEL : tEdge2.PrevInAEL);
			if (tEdge3 != null && (uint)tEdge3.OutIdx >> 31 << 31 == 0 && tEdge3.Top.Y < pt.Y && tEdge.Top.Y < pt.Y)
			{
				long num = TopX(tEdge3, pt.Y);
				if (num == TopX(tEdge, pt.Y) && tEdge.WindDelta != 0 && tEdge3.WindDelta != 0 && ClipperBase.SlopesEqual(pt2: tEdge3.Top, pt4: tEdge.Top, UseFullRange: m_UseFullRange, pt1: new IntPoint
				{
					N = -1L,
					X = num,
					Y = pt.Y
				}, pt3: new IntPoint
				{
					N = -1L,
					X = num,
					Y = pt.Y
				}))
				{
					AddJoin(outPt, AddOutPt(tEdge3, pt), tEdge.Top);
				}
			}
			return outPt;
		}

		private OutPt AddOutPt(TEdge e, IntPoint pt)
		{
			int outIdx = e.OutIdx;
			OutPt outPt;
			if ((uint)outIdx >> 31 << 31 == 0)
			{
				OutRec outRec = m_PolyOuts[outIdx];
				OutPt pts = outRec.Pts;
				EdgeSide side = e.Side;
				if (side != EdgeSide.esLeft)
				{
					outPt = pts.Prev;
					long x = outPt.Pt.X;
					if (pt.X == x)
					{
						long y = outPt.Pt.Y;
						if (pt.Y == y)
						{
							return outPt;
						}
					}
				}
				else
				{
					long x2 = pts.Pt.X;
					if (pt.X == x2)
					{
						long y2 = pts.Pt.Y;
						if (pt.Y == y2)
						{
							outPt = pts;
							return outPt;
						}
					}
				}
				outPt = new OutPt();
				outPt.Idx = outRec.Idx;
				outPt.Pt = pt;
				outPt.Next = pts;
				outPt.Prev = pts.Prev;
				outPt.Prev.Next = outPt;
				pts.Prev = outPt;
				if (side == EdgeSide.esLeft)
				{
					outRec.Pts = outPt;
				}
			}
			else
			{
				OutRec outRec2 = CreateOutRec();
				outRec2.IsOpen = e.WindDelta == 0;
				outPt = (outRec2.Pts = new OutPt());
				outPt.Idx = outRec2.Idx;
				outPt.Next = outPt;
				outPt.Pt = pt;
				outPt.Prev = outPt;
				if (!outRec2.IsOpen)
				{
					SetHoleState(e, outRec2);
				}
				e.OutIdx = outRec2.Idx;
			}
			return outPt;
		}

		private OutPt GetLastOutPt(TEdge e)
		{
			OutRec outRec = m_PolyOuts[e.OutIdx];
			EdgeSide side = e.Side;
			OutPt outPt = outRec.Pts;
			if (side != EdgeSide.esLeft)
			{
				outPt = outPt.Prev;
			}
			return outPt;
		}

		internal void SwapPoints(ref IntPoint pt1, ref IntPoint pt2)
		{
			IntPoint intPoint = pt1;
			pt1 = pt2;
			pt2 = intPoint;
		}

		private bool HorzSegmentsOverlap(long seg1a, long seg1b, long seg2a, long seg2b)
		{
			return ((seg1a <= seg1b) ? seg1a : seg1b) < ((seg2a <= seg2b) ? seg2b : seg2a) && ((seg2a <= seg2b) ? seg2a : seg2b) < ((seg1a <= seg1b) ? seg1b : seg1a);
		}

		private void SetHoleState(TEdge e, OutRec outRec)
		{
			TEdge prevInAEL = e.PrevInAEL;
			if (prevInAEL != null)
			{
				TEdge tEdge = null;
				do
				{
					int outIdx = prevInAEL.OutIdx;
					if ((uint)outIdx >> 31 << 31 == 0 && prevInAEL.WindDelta != 0)
					{
						tEdge = ((tEdge != null) ? ((tEdge.OutIdx != outIdx) ? tEdge : null) : prevInAEL);
					}
					prevInAEL = prevInAEL.PrevInAEL;
				}
				while (prevInAEL != null);
				if (tEdge == null)
				{
					outRec.FirstLeft = null;
					outRec.IsHole = false;
				}
				else
				{
					outRec.FirstLeft = m_PolyOuts[tEdge.OutIdx];
					outRec.IsHole = (byte)(sbyte)((outRec.FirstLeft.IsHole ? 1u : 0u) ^ 1u) != 0;
				}
			}
			else
			{
				outRec.FirstLeft = null;
				outRec.IsHole = false;
			}
		}

		private double GetDx(IntPoint pt1, IntPoint pt2)
		{
			if (pt2.Y == pt1.Y)
			{
				return -3.4E+38;
			}
			return (double)(pt2.X - pt1.X) / (double)(pt2.Y - pt1.Y);
		}

		private bool FirstIsBottomPt(OutPt btmPt1, OutPt btmPt2)
		{
			OutPt outPt = btmPt1;
			long x;
			long y;
			long x2;
			long y2;
			do
			{
				outPt = outPt.Prev;
				x = outPt.Pt.X;
				y = outPt.Pt.Y;
				x2 = btmPt1.Pt.X;
				y2 = btmPt1.Pt.Y;
			}
			while (outPt != btmPt1 && x == x2 && y == y2);
			double value = ((y != y2) ? ((double)(x - x2) / (double)(y - y2)) : (-3.4E+38));
			OutPt outPt2 = btmPt1;
			long x3;
			long y3;
			long x4;
			long y4;
			do
			{
				outPt2 = outPt2.Next;
				x3 = outPt2.Pt.X;
				y3 = outPt2.Pt.Y;
				x4 = btmPt1.Pt.X;
				y4 = btmPt1.Pt.Y;
			}
			while (outPt2 != btmPt1 && x3 == x4 && y3 == y4);
			double value2 = ((y3 != y4) ? ((double)(x3 - x4) / (double)(y3 - y4)) : (-3.4E+38));
			OutPt outPt3 = btmPt2;
			long x5;
			long y5;
			long x6;
			long y6;
			do
			{
				outPt3 = outPt3.Prev;
				x5 = outPt3.Pt.X;
				y5 = outPt3.Pt.Y;
				x6 = btmPt2.Pt.X;
				y6 = btmPt2.Pt.Y;
			}
			while (outPt3 != btmPt2 && x5 == x6 && y5 == y6);
			double value3 = ((y5 != y6) ? ((double)(x5 - x6) / (double)(y5 - y6)) : (-3.4E+38));
			OutPt outPt4 = btmPt2;
			long x7;
			long y7;
			long x8;
			long y8;
			do
			{
				outPt4 = outPt4.Next;
				x7 = outPt4.Pt.X;
				y7 = outPt4.Pt.Y;
				x8 = btmPt2.Pt.X;
				y8 = btmPt2.Pt.Y;
			}
			while (outPt4 != btmPt2 && x7 == x8 && y7 == y8);
			double value4 = ((y7 != y8) ? ((double)(x7 - x8) / (double)(y7 - y8)) : (-3.4E+38));
			if (global::System.Math.Max(global::System.Math.Abs(value), global::System.Math.Abs(value2)) == global::System.Math.Max(global::System.Math.Abs(value3), global::System.Math.Abs(value4)) && global::System.Math.Min(global::System.Math.Abs(value), global::System.Math.Abs(value2)) == global::System.Math.Min(global::System.Math.Abs(value3), global::System.Math.Abs(value4)))
			{
				return Area(btmPt1) > 0.0;
			}
			if (global::System.Math.Abs(value) >= global::System.Math.Abs(value3) && global::System.Math.Abs(value) >= global::System.Math.Abs(value4))
			{
				return true;
			}
			return global::System.Math.Abs(value2) >= global::System.Math.Abs(value3) && global::System.Math.Abs(value2) >= global::System.Math.Abs(value4);
		}

		private OutPt GetBottomPt(OutPt pp)
		{
			OutPt next = pp.Next;
			OutPt outPt;
			if (next == pp)
			{
				outPt = pp;
			}
			else
			{
				outPt = pp;
				OutPt outPt2 = null;
				do
				{
					long y = next.Pt.Y;
					long y2 = outPt.Pt.Y;
					if (y > y2)
					{
						goto IL_0162;
					}
					if (y == y2)
					{
						long x = next.Pt.X;
						long x2 = outPt.Pt.X;
						if (x <= x2)
						{
							if (x < x2)
							{
								goto IL_0162;
							}
							if (next.Next != outPt)
							{
								outPt2 = ((next.Prev != outPt) ? next : outPt2);
							}
						}
					}
					IL_0175:
					next = next.Next;
					continue;
					IL_0162:
					outPt = next;
					outPt2 = null;
					goto IL_0175;
				}
				while (next != outPt);
				if (outPt2 != null && outPt2 != outPt)
				{
					OutPt outPt3 = outPt;
					bool flag;
					while (true)
					{
						flag = FirstIsBottomPt(outPt, outPt2);
						OutPt next2 = outPt2.Next;
						long num = ((!flag) ? outPt2.Pt.X : outPt3.Pt.X);
						if (next2.Pt.X != num || next2.Pt.Y != ((!flag) ? outPt2.Pt.Y : outPt3.Pt.Y))
						{
							do
							{
								next2 = next2.Next;
							}
							while (next2.Pt.X != num || next2.Pt.Y != ((!flag) ? outPt2.Pt.Y : outPt3.Pt.Y));
						}
						if (next2 == outPt)
						{
							break;
						}
						OutPt outPt4 = next2;
						outPt3 = ((!flag) ? outPt2 : outPt3);
						outPt2 = outPt4;
					}
					outPt = ((!flag) ? outPt2 : outPt3);
				}
			}
			return outPt;
		}

		private OutRec GetLowermostRec(OutRec outRec1, OutRec outRec2)
		{
			if (outRec1.BottomPt == null)
			{
				outRec1.BottomPt = GetBottomPt(outRec1.Pts);
			}
			OutPt bottomPt = outRec2.BottomPt;
			if (bottomPt == null)
			{
				outRec2.BottomPt = GetBottomPt(outRec2.Pts);
				bottomPt = outRec2.BottomPt;
			}
			OutPt bottomPt2 = outRec1.BottomPt;
			long y = bottomPt2.Pt.Y;
			long y2 = bottomPt.Pt.Y;
			if (y > y2)
			{
				return outRec1;
			}
			if (y >= y2)
			{
				long x = bottomPt2.Pt.X;
				long x2 = bottomPt.Pt.X;
				if (x < x2)
				{
					return outRec1;
				}
				if (x > x2)
				{
					return outRec2;
				}
				if (bottomPt2.Next == bottomPt2)
				{
					return outRec2;
				}
				if (bottomPt.Next == bottomPt)
				{
					return outRec1;
				}
				return (!FirstIsBottomPt(bottomPt2, bottomPt)) ? outRec2 : outRec1;
			}
			return outRec2;
		}

		private bool OutRec1RightOfOutRec2(OutRec outRec1, OutRec outRec2)
		{
			OutRec outRec3 = outRec1;
			while (true)
			{
				outRec3 = outRec3.FirstLeft;
				if (outRec3 == outRec2)
				{
					break;
				}
				if (outRec3 != null)
				{
					continue;
				}
				return outRec3 == outRec2;
			}
			return outRec3 == outRec2;
		}

		private OutRec GetOutRec(int idx)
		{
			OutRec outRec;
			for (outRec = m_PolyOuts[idx]; outRec != m_PolyOuts[outRec.Idx]; outRec = m_PolyOuts[outRec.Idx])
			{
			}
			return outRec;
		}

		private void AppendPolygon(TEdge e1, TEdge e2)
		{
			OutRec outRec = m_PolyOuts[e1.OutIdx];
			OutRec outRec2 = m_PolyOuts[e2.OutIdx];
			OutRec outRec3 = outRec;
			do
			{
				outRec3 = outRec3.FirstLeft;
			}
			while (outRec3 != outRec2 && outRec3 != null);
			OutRec outRec5;
			if (outRec3 != outRec2)
			{
				OutRec outRec4 = outRec2;
				do
				{
					outRec4 = outRec4.FirstLeft;
				}
				while (outRec4 != outRec && outRec4 != null);
				outRec5 = ((outRec4 == outRec) ? outRec : GetLowermostRec(outRec, outRec2));
			}
			else
			{
				outRec5 = outRec2;
			}
			OutPt pts = outRec.Pts;
			OutPt prev = pts.Prev;
			OutPt pts2 = outRec2.Pts;
			OutPt prev2 = pts2.Prev;
			EdgeSide side = e1.Side;
			EdgeSide side2 = e2.Side;
			if (side != EdgeSide.esLeft)
			{
				if (side2 == EdgeSide.esRight)
				{
					ReversePolyPtLinks(pts2);
					prev.Next = prev2;
					prev2.Prev = prev;
					pts2.Next = pts;
					pts.Prev = pts2;
				}
				else
				{
					prev.Next = pts2;
					pts2.Prev = prev;
					pts.Prev = prev2;
					prev2.Next = pts;
				}
			}
			else if (side2 != EdgeSide.esLeft)
			{
				prev2.Next = pts;
				pts.Prev = prev2;
				pts2.Prev = prev;
				prev.Next = pts2;
				outRec.Pts = pts2;
			}
			else
			{
				ReversePolyPtLinks(pts2);
				pts2.Next = pts;
				pts.Prev = pts2;
				prev.Next = prev2;
				prev2.Prev = prev;
				outRec.Pts = prev2;
			}
			outRec.BottomPt = null;
			if (outRec5 == outRec2)
			{
				OutRec firstLeft = outRec2.FirstLeft;
				if (firstLeft != outRec)
				{
					outRec.FirstLeft = firstLeft;
				}
				outRec.IsHole = outRec2.IsHole;
			}
			outRec2.Pts = null;
			outRec2.BottomPt = null;
			outRec2.FirstLeft = outRec;
			int outIdx = e1.OutIdx;
			int outIdx2 = e2.OutIdx;
			e1.OutIdx = -1;
			e2.OutIdx = -1;
			TEdge tEdge = m_ActiveEdges;
			if (tEdge != null)
			{
				do
				{
					if (tEdge.OutIdx != outIdx2)
					{
						tEdge = tEdge.NextInAEL;
						continue;
					}
					tEdge.OutIdx = outIdx;
					tEdge.Side = e1.Side;
					break;
				}
				while (tEdge != null);
			}
			outRec2.Idx = outRec.Idx;
		}

		private void ReversePolyPtLinks(OutPt pp)
		{
			if (pp == null)
			{
				return;
			}
			OutPt outPt = pp;
			while (true)
			{
				OutPt next = outPt.Next;
				outPt.Next = outPt.Prev;
				outPt.Prev = next;
				if (next == pp)
				{
					break;
				}
				outPt = next;
			}
		}

		private static void SwapSides(TEdge edge1, TEdge edge2)
		{
			EdgeSide side = edge2.Side;
			EdgeSide side2 = edge1.Side;
			edge1.Side = side;
			edge2.Side = side2;
		}

		private static void SwapPolyIndexes(TEdge edge1, TEdge edge2)
		{
			int outIdx = edge2.OutIdx;
			int outIdx2 = edge1.OutIdx;
			edge1.OutIdx = outIdx;
			edge2.OutIdx = outIdx2;
		}

		private void IntersectEdges(TEdge e1, TEdge e2, IntPoint pt)
		{
			int outIdx = e1.OutIdx;
			int outIdx2 = e2.OutIdx;
			int windDelta = e1.WindDelta;
			int windDelta2 = e2.WindDelta;
			if (windDelta != 0)
			{
				PolyType polyTyp = e1.PolyTyp;
				PolyType polyTyp2 = e2.PolyTyp;
				if (windDelta2 != 0)
				{
					PolyFillType polyFillType2;
					if (polyTyp == polyTyp2)
					{
						PolyFillType polyFillType = ((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType);
						int windCnt = e1.WindCnt;
						if (polyFillType != PolyFillType.pftEvenOdd)
						{
							e1.WindCnt = ((windCnt + windDelta2 == 0) ? (-windCnt) : (windCnt + windDelta2));
							int windCnt2 = e2.WindCnt;
							e2.WindCnt = ((windCnt2 == windDelta) ? (0 - windCnt2) : (windCnt2 - windDelta));
							polyFillType2 = ((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType);
						}
						else
						{
							e1.WindCnt = e2.WindCnt;
							e2.WindCnt = windCnt;
							polyFillType2 = ((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType);
						}
					}
					else
					{
						int windCnt3 = e1.WindCnt2;
						e1.WindCnt2 = ((((polyTyp2 != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType) != PolyFillType.pftEvenOdd) ? (windCnt3 + windDelta2) : (((windCnt3 == 0) ? 1 : 0) & 1));
						PolyFillType polyFillType3 = ((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType);
						int windCnt4 = e2.WindCnt2;
						e2.WindCnt2 = ((polyFillType3 == PolyFillType.pftEvenOdd) ? (((windCnt4 == 0) ? 1 : 0) & 1) : (windCnt4 - windDelta));
						polyFillType2 = ((polyTyp != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType);
					}
					PolyFillType polyFillType4 = ((polyTyp != PolyType.ptSubject) ? m_SubjFillType : m_ClipFillType);
					PolyFillType polyFillType5 = ((polyTyp2 != PolyType.ptSubject) ? m_ClipFillType : m_SubjFillType);
					PolyFillType polyFillType6 = ((polyTyp2 != PolyType.ptSubject) ? m_SubjFillType : m_ClipFillType);
					int num;
					switch (polyFillType2)
					{
					case PolyFillType.pftPositive:
						num = e1.WindCnt;
						break;
					default:
					{
						int windCnt5 = e1.WindCnt;
						num = ((windCnt5 < 0) ? (-windCnt5) : windCnt5);
						break;
					}
					case PolyFillType.pftNegative:
						num = 0 - e1.WindCnt;
						break;
					}
					int num2;
					switch (polyFillType5)
					{
					case PolyFillType.pftPositive:
						num2 = e2.WindCnt;
						break;
					default:
					{
						int windCnt6 = e2.WindCnt;
						num2 = ((windCnt6 < 0) ? (-windCnt6) : windCnt6);
						break;
					}
					case PolyFillType.pftNegative:
						num2 = 0 - e2.WindCnt;
						break;
					}
					if (!((uint)outIdx2 >> 31 != 0 || (uint)outIdx >> 31 != 0))
					{
						if ((uint)(num2 | num) <= 1u)
						{
							if (e1.PolyTyp != e2.PolyTyp && m_ClipType != ClipType.ctXor)
							{
								AddLocalMaxPoly(e1, e2, pt);
								return;
							}
							OutPt outPt = AddOutPt(e1, pt);
							OutPt outPt2 = AddOutPt(e2, pt);
							SwapSides(e1, e2);
							SwapPolyIndexes(e1, e2);
						}
						else
						{
							AddLocalMaxPoly(e1, e2, pt);
						}
					}
					else if ((uint)outIdx >> 31 << 31 == 0)
					{
						if ((uint)num2 <= 1u)
						{
							OutPt outPt3 = AddOutPt(e1, pt);
							SwapSides(e1, e2);
							SwapPolyIndexes(e1, e2);
						}
					}
					else if ((uint)outIdx2 >> 31 << 31 == 0)
					{
						if ((uint)num <= 1u)
						{
							OutPt outPt4 = AddOutPt(e2, pt);
							SwapSides(e1, e2);
							SwapPolyIndexes(e1, e2);
						}
					}
					else
					{
						if ((uint)(num | num2) > 1u)
						{
							return;
						}
						int num3;
						switch (polyFillType4)
						{
						case PolyFillType.pftPositive:
							num3 = e1.WindCnt2;
							break;
						default:
						{
							int windCnt7 = e1.WindCnt2;
							num3 = ((windCnt7 < 0) ? (-windCnt7) : windCnt7);
							break;
						}
						case PolyFillType.pftNegative:
							num3 = 0 - e1.WindCnt2;
							break;
						}
						int num4;
						switch (polyFillType6)
						{
						case PolyFillType.pftPositive:
							num4 = e2.WindCnt2;
							break;
						default:
						{
							int windCnt8 = e2.WindCnt2;
							num4 = ((windCnt8 < 0) ? (-windCnt8) : windCnt8);
							break;
						}
						case PolyFillType.pftNegative:
							num4 = 0 - e2.WindCnt2;
							break;
						}
						PolyType polyTyp3 = e1.PolyTyp;
						if (polyTyp3 == e2.PolyTyp)
						{
							if (num == 1 && num2 == 1)
							{
								ClipType clipType = m_ClipType;
								if ((uint)clipType > 3u)
								{
									return;
								}
								switch (clipType)
								{
								case ClipType.ctXor:
								{
									OutPt outPt7 = AddLocalMinPoly(e1, e2, pt);
									break;
								}
								case ClipType.ctDifference:
									if ((num4 >= 1 && num3 >= 1 && polyTyp3 == PolyType.ptClip) || (polyTyp3 == PolyType.ptSubject && num3 <= 0 && num4 <= 0))
									{
										OutPt outPt6 = AddLocalMinPoly(e1, e2, pt);
									}
									break;
								case ClipType.ctUnion:
									if (num3 <= 0 && num4 <= 0)
									{
										OutPt outPt8 = AddLocalMinPoly(e1, e2, pt);
									}
									break;
								default:
									if (num3 >= 1 && num4 >= 1)
									{
										OutPt outPt5 = AddLocalMinPoly(e1, e2, pt);
									}
									break;
								}
							}
							else
							{
								SwapSides(e1, e2);
							}
						}
						else
						{
							OutPt outPt9 = AddLocalMinPoly(e1, e2, pt);
						}
					}
					return;
				}
				if (polyTyp != polyTyp2)
				{
					goto IL_0d0c;
				}
			}
			else
			{
				if (windDelta2 == 0)
				{
					return;
				}
				if (e1.PolyTyp != e2.PolyTyp)
				{
					int windCnt9 = e2.WindCnt;
					if (((windCnt9 < 0) ? (-windCnt9) : windCnt9) != 1 || (m_ClipType == ClipType.ctUnion && e2.WindCnt2 != 0))
					{
						goto IL_0d0c;
					}
					OutPt outPt10 = AddOutPt(e1, pt);
					if ((uint)outIdx >> 31 << 31 == 0)
					{
						goto IL_0fbf;
					}
					return;
				}
			}
			if (windDelta == windDelta2 || m_ClipType != ClipType.ctUnion)
			{
				return;
			}
			if (windDelta != 0)
			{
				if ((uint)outIdx >> 31 << 31 != 0)
				{
					return;
				}
				OutPt outPt11 = AddOutPt(e2, pt);
				if ((uint)outIdx2 >> 31 << 31 == 0)
				{
					goto IL_0f1b;
				}
				return;
			}
			if ((uint)outIdx2 >> 31 << 31 != 0)
			{
				return;
			}
			OutPt outPt12 = AddOutPt(e1, pt);
			if ((uint)outIdx >> 31 << 31 == 0)
			{
				goto IL_0fbf;
			}
			return;
			IL_0d0c:
			if (e2.WindDelta != 0)
			{
				return;
			}
			int windCnt10 = e1.WindCnt;
			if (((windCnt10 < 0) ? (-windCnt10) : windCnt10) != 1 || (m_ClipType == ClipType.ctUnion && e1.WindCnt2 != 0))
			{
				return;
			}
			OutPt outPt13 = AddOutPt(e2, pt);
			if ((uint)outIdx2 >> 31 << 31 != 0)
			{
				return;
			}
			IL_0f1b:
			e2.OutIdx = -1;
			return;
			IL_0fbf:
			e1.OutIdx = -1;
		}

		private void DeleteFromSEL(TEdge e)
		{
			TEdge nextInSEL = e.NextInSEL;
			TEdge prevInSEL = e.PrevInSEL;
			if (prevInSEL != null || nextInSEL != null || e == m_SortedEdges)
			{
				if (prevInSEL != null)
				{
					prevInSEL.NextInSEL = nextInSEL;
				}
				else
				{
					m_SortedEdges = nextInSEL;
				}
				if (nextInSEL != null)
				{
					nextInSEL.PrevInSEL = prevInSEL;
				}
				e.NextInSEL = null;
				e.PrevInSEL = null;
			}
		}

		private void ProcessHorizontals()
		{
			TEdge e;
			while (PopEdgeFromSEL(out e))
			{
				ProcessHorizontal(e);
			}
		}

		private void GetHorzDirection(TEdge HorzEdge, out Direction Dir, out long Left, out long Right)
		{
			long x = HorzEdge.Top.X;
			long x2 = HorzEdge.Bot.X;
			Left = ((x2 >= x) ? x : x2);
			Right = ((x2 >= x) ? HorzEdge.Bot.X : HorzEdge.Top.X);
			Dir = (Direction)(((x2 < x) ? 1 : 0) & 1);
		}

		private void ProcessHorizontal(TEdge horzEdge)
		{
			long x = horzEdge.Bot.X;
			long x2 = horzEdge.Top.X;
			int windDelta = horzEdge.WindDelta;
			TEdge tEdge = horzEdge;
			TEdge tEdge2;
			while (true)
			{
				TEdge nextInLML = tEdge.NextInLML;
				if (nextInLML != null)
				{
					if (nextInLML.Delta.Y == 0L)
					{
						tEdge = nextInLML;
						continue;
					}
					tEdge2 = null;
					break;
				}
				tEdge2 = GetMaximaPair(tEdge);
				break;
			}
			Maxima maxima = m_Maxima;
			Maxima maxima2;
			if (maxima != null)
			{
				if (x < x2)
				{
					long x3 = horzEdge.Bot.X;
					while (true)
					{
						long x4 = maxima.X;
						if (x4 <= x3)
						{
							maxima = maxima.Next;
							if (maxima != null)
							{
								continue;
							}
							maxima2 = null;
							break;
						}
						maxima2 = ((x4 >= tEdge.Top.X) ? null : maxima);
						break;
					}
				}
				else
				{
					while (true)
					{
						Maxima next = maxima.Next;
						if (next != null)
						{
							if (next.X < horzEdge.Bot.X)
							{
								maxima = next;
								continue;
							}
							maxima2 = ((maxima.X <= tEdge.Top.X) ? null : maxima);
							break;
						}
						maxima2 = ((maxima.X <= tEdge.Top.X) ? null : maxima);
						break;
					}
				}
			}
			else
			{
				maxima2 = null;
			}
			TEdge prevInAEL = horzEdge.PrevInAEL;
			TEdge nextInAEL = horzEdge.NextInAEL;
			bool flag = x < x2;
			long num = ((x >= x2) ? x : x2);
			long num2 = ((x >= x2) ? x2 : x);
			OutPt outPt = null;
			TEdge tEdge3 = horzEdge;
			long num3 = num2;
			long num4 = num;
			TEdge e = horzEdge;
			bool flag2 = flag;
			while (true)
			{
				if (((!flag2) ? prevInAEL : nextInAEL) != null)
				{
					TEdge tEdge4 = ((!flag2) ? prevInAEL : nextInAEL);
					while (true)
					{
						if (maxima2 == null)
						{
							maxima2 = null;
						}
						else if (flag2)
						{
							while (true)
							{
								long x5 = maxima2.X;
								if (x5 >= tEdge4.Curr.X)
								{
									break;
								}
								if (e == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (windDelta != 0 && (uint)e.OutIdx >> 31 << 31 == 0)
								{
									long y = e.Bot.Y;
									OutPt outPt2 = AddOutPt(e, new IntPoint
									{
										N = -1L,
										X = x5,
										Y = y
									});
								}
								maxima2 = maxima2.Next;
								if (maxima2 != null)
								{
									continue;
								}
								maxima2 = null;
								break;
							}
						}
						else
						{
							while (true)
							{
								long x6 = maxima2.X;
								if (x6 <= tEdge4.Curr.X)
								{
									break;
								}
								if (e == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (windDelta != 0 && (uint)e.OutIdx >> 31 << 31 == 0)
								{
									long y2 = e.Bot.Y;
									OutPt outPt3 = AddOutPt(e, new IntPoint
									{
										N = -1L,
										X = x6,
										Y = y2
									});
								}
								maxima2 = maxima2.Prev;
								if (maxima2 == null)
								{
									maxima2 = null;
									break;
								}
							}
						}
						long x7 = tEdge4.Curr.X;
						if (flag2)
						{
							if (x7 > num4)
							{
								break;
							}
						}
						else if (x7 < num3)
						{
							break;
						}
						if (x7 == e.Top.X)
						{
							TEdge nextInLML2 = e.NextInLML;
							if (nextInLML2 != null && tEdge4.Dx < nextInLML2.Dx)
							{
								break;
							}
						}
						if (windDelta != 0 && (uint)e.OutIdx >> 31 << 31 == 0)
						{
							outPt = AddOutPt(e, tEdge4.Curr);
							TEdge tEdge5 = m_SortedEdges;
							if (tEdge5 != null)
							{
								do
								{
									if ((uint)tEdge5.OutIdx >> 31 << 31 == 0)
									{
										long x8 = e.Bot.X;
										long x9 = e.Top.X;
										long x10 = tEdge5.Bot.X;
										long x11 = tEdge5.Top.X;
										if (((x8 <= x9) ? x8 : x9) < ((x10 <= x11) ? x11 : x10) && ((x10 <= x11) ? x10 : x11) < ((x8 <= x9) ? x9 : x8))
										{
											AddJoin(GetLastOutPt(tEdge5), outPt, tEdge5.Top);
										}
									}
									tEdge5 = tEdge5.NextInSEL;
								}
								while (tEdge5 != null);
							}
							AddGhostJoin(outPt, e.Bot);
						}
						if (tEdge3 == tEdge && tEdge4 == tEdge2)
						{
							if ((uint)e.OutIdx >> 31 << 31 == 0)
							{
								AddLocalMaxPoly(e, tEdge2, e.Top);
							}
							DeleteFromAEL(e);
							DeleteFromAEL(tEdge2);
							return;
						}
						long x12 = tEdge4.Curr.X;
						long y3 = e.Curr.Y;
						if (flag2)
						{
							IntersectEdges(e, tEdge4, new IntPoint
							{
								N = -1L,
								X = x12,
								Y = y3
							});
							TEdge tEdge6 = ((!flag2) ? tEdge4.PrevInAEL : tEdge4.NextInAEL);
							SwapPositionsInAEL(e, tEdge4);
							if (tEdge6 == null)
							{
								break;
							}
							tEdge4 = tEdge6;
						}
						else
						{
							IntersectEdges(tEdge4, e, new IntPoint
							{
								N = -1L,
								X = x12,
								Y = y3
							});
							TEdge tEdge7 = ((!flag2) ? tEdge4.PrevInAEL : tEdge4.NextInAEL);
							SwapPositionsInAEL(e, tEdge4);
							if (tEdge7 == null)
							{
								break;
							}
							tEdge4 = tEdge7;
						}
					}
					tEdge3 = e;
				}
				TEdge nextInLML3 = tEdge3.NextInLML;
				if (nextInLML3 == null || nextInLML3.Delta.Y != 0L)
				{
					break;
				}
				UpdateEdgeIntoAEL(ref e);
				if ((uint)e.OutIdx >> 31 << 31 == 0)
				{
					OutPt outPt4 = AddOutPt(e, e.Bot);
					long x13 = e.Bot.X;
					long x14 = e.Top.X;
					prevInAEL = e.PrevInAEL;
					nextInAEL = e.NextInAEL;
					bool flag3 = x13 < x14;
					long num5 = ((x13 >= x14) ? x13 : x14);
					long num6 = ((x13 >= x14) ? x14 : x13);
					tEdge3 = e;
					num3 = num6;
					num4 = num5;
					flag2 = flag3;
				}
				else
				{
					long x15 = e.Bot.X;
					long x16 = e.Top.X;
					prevInAEL = e.PrevInAEL;
					nextInAEL = e.NextInAEL;
					bool flag4 = x15 < x16;
					long num7 = ((x15 >= x16) ? x15 : x16);
					long num8 = ((x15 >= x16) ? x16 : x15);
					tEdge3 = e;
					num3 = num8;
					num4 = num7;
					flag2 = flag4;
				}
			}
			if (outPt == null && (uint)tEdge3.OutIdx >> 31 << 31 == 0)
			{
				OutPt lastOutPt = GetLastOutPt(tEdge3);
				TEdge tEdge8 = m_SortedEdges;
				if (tEdge8 != null)
				{
					do
					{
						if ((uint)tEdge8.OutIdx >> 31 << 31 == 0)
						{
							long x17 = e.Bot.X;
							long x18 = e.Top.X;
							long x19 = tEdge8.Bot.X;
							long x20 = tEdge8.Top.X;
							if (((x17 <= x18) ? x17 : x18) < ((x19 <= x20) ? x20 : x19) && ((x19 <= x20) ? x19 : x20) < ((x17 <= x18) ? x18 : x17))
							{
								AddJoin(GetLastOutPt(tEdge8), lastOutPt, tEdge8.Top);
							}
						}
						tEdge8 = tEdge8.NextInSEL;
					}
					while (tEdge8 != null);
					AddGhostJoin(lastOutPt, e.Top);
					tEdge3 = e;
				}
				else
				{
					AddGhostJoin(lastOutPt, e.Top);
					tEdge3 = e;
				}
			}
			TEdge nextInLML4 = tEdge3.NextInLML;
			int outIdx = tEdge3.OutIdx;
			if (nextInLML4 != null)
			{
				if ((uint)outIdx >> 31 << 31 == 0)
				{
					OutPt op = AddOutPt(tEdge3, tEdge3.Top);
					UpdateEdgeIntoAEL(ref e);
					if (e.WindDelta == 0)
					{
						return;
					}
					TEdge nextInAEL2 = e.NextInAEL;
					TEdge prevInAEL2 = e.PrevInAEL;
					if (prevInAEL2 != null && prevInAEL2.Curr.X == e.Bot.X)
					{
						long y4 = prevInAEL2.Curr.Y;
						if (y4 == e.Bot.Y && prevInAEL2.WindDelta != 0 && (uint)prevInAEL2.OutIdx >> 31 << 31 == 0 && y4 > prevInAEL2.Top.Y && ClipperBase.SlopesEqual(e, prevInAEL2, m_UseFullRange))
						{
							AddJoin(op, AddOutPt(prevInAEL2, e.Bot), e.Top);
							return;
						}
					}
					if (nextInAEL2 != null && nextInAEL2.Curr.X == e.Bot.X)
					{
						long y5 = nextInAEL2.Curr.Y;
						if (y5 == e.Bot.Y && nextInAEL2.WindDelta != 0 && (uint)nextInAEL2.OutIdx >> 31 << 31 == 0 && y5 > nextInAEL2.Top.Y && ClipperBase.SlopesEqual(e, nextInAEL2, m_UseFullRange))
						{
							AddJoin(op, AddOutPt(nextInAEL2, e.Bot), e.Top);
						}
					}
				}
				else
				{
					UpdateEdgeIntoAEL(ref e);
				}
			}
			else
			{
				if ((uint)outIdx >> 31 << 31 == 0)
				{
					OutPt outPt5 = AddOutPt(tEdge3, tEdge3.Top);
					tEdge3 = e;
				}
				DeleteFromAEL(tEdge3);
			}
		}

		private TEdge GetNextInAEL(TEdge e, Direction Direction)
		{
			return (Direction != Direction.dLeftToRight) ? e.PrevInAEL : e.NextInAEL;
		}

		private bool IsMinima(TEdge e)
		{
			if (e != null)
			{
				if (e.Prev.NextInLML == e)
				{
					return false;
				}
				return e.Next.NextInLML != e;
			}
			return false;
		}

		private bool IsMaxima(TEdge e, double Y)
		{
			if (e != null)
			{
				if ((double)e.Top.Y != Y)
				{
					return false;
				}
				return e.NextInLML == null;
			}
			return false;
		}

		private bool IsIntermediate(TEdge e, double Y)
		{
			if ((double)e.Top.Y == Y)
			{
				return e.NextInLML != null;
			}
			return false;
		}

		internal TEdge GetMaximaPair(TEdge e)
		{
			TEdge tEdge = e.Next;
			long x = tEdge.Top.X;
			long x2 = e.Top.X;
			long y = e.Top.Y;
			if (x != x2 || tEdge.Top.Y != y || tEdge.NextInLML != null)
			{
				TEdge prev = e.Prev;
				tEdge = ((prev.Top.X != x2) ? null : ((prev.Top.Y == y) ? ((prev.NextInLML != null) ? null : prev) : null));
			}
			return tEdge;
		}

		internal TEdge GetMaximaPairEx(TEdge e)
		{
			TEdge maximaPair = GetMaximaPair(e);
			if (maximaPair == null)
			{
				return null;
			}
			if (maximaPair.OutIdx != -2)
			{
				if (maximaPair.NextInAEL != maximaPair.PrevInAEL)
				{
					return maximaPair;
				}
				if (maximaPair.Delta.Y != 0L)
				{
					return null;
				}
				return maximaPair;
			}
			return null;
		}

		private bool ProcessIntersections(long topY)
		{
			if (m_ActiveEdges != null)
			{
				try
				{
					BuildIntersectList(topY);
					switch (m_IntersectList.Count)
					{
					case 0:
						goto end_IL_0022;
					default:
						if (FixupIntersectionOrder())
						{
							break;
						}
						return false;
					case 1:
						break;
					}
					ProcessIntersectList();
					m_SortedEdges = null;
					return true;
					end_IL_0022:;
				}
				catch (global::System.Exception ex)
				{
					if (ex is object)
					{
						m_SortedEdges = null;
						m_IntersectList.Clear();
						throw new ClipperException("ProcessIntersections error");
					}
					throw ex;
				}
			}
			return true;
		}

		private void BuildIntersectList(long topY)
		{
			TEdge tEdge = m_ActiveEdges;
			if (tEdge == null)
			{
				return;
			}
			m_SortedEdges = tEdge;
			do
			{
				tEdge.PrevInSEL = tEdge.PrevInAEL;
				tEdge.NextInSEL = tEdge.NextInAEL;
				long x = TopX(tEdge, topY);
				tEdge.Curr.X = x;
				tEdge = tEdge.NextInAEL;
			}
			while (tEdge != null);
			while (true)
			{
				TEdge tEdge2 = m_SortedEdges;
				if (tEdge2 == null)
				{
					break;
				}
				bool flag = true;
				while (true)
				{
					TEdge nextInSEL = tEdge2.NextInSEL;
					if (nextInSEL == null)
					{
						break;
					}
					if (tEdge2.Curr.X <= nextInSEL.Curr.X)
					{
						tEdge2 = nextInSEL;
						continue;
					}
					IntersectPoint(tEdge2, nextInSEL, out var ip);
					IntPoint pt;
					if (ip.Y >= topY)
					{
						pt = ip;
					}
					else
					{
						long x2 = TopX(tEdge2, topY);
						pt = new IntPoint
						{
							N = -1L,
							X = x2,
							Y = topY
						};
					}
					IntersectNode intersectNode = new IntersectNode();
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntersectNode> intersectList = m_IntersectList;
					intersectNode.Edge1 = tEdge2;
					intersectNode.Edge2 = nextInSEL;
					intersectNode.Pt = pt;
					intersectList.Add(intersectNode);
					SwapPositionsInSEL(tEdge2, nextInSEL);
					flag = false;
				}
				TEdge prevInSEL = tEdge2.PrevInSEL;
				if (prevInSEL == null)
				{
					m_SortedEdges = null;
					return;
				}
				prevInSEL.NextInSEL = null;
				if (!flag)
				{
					continue;
				}
				m_SortedEdges = null;
				return;
			}
			m_SortedEdges = null;
		}

		private bool EdgesAdjacent(IntersectNode inode)
		{
			TEdge edge = inode.Edge1;
			TEdge nextInSEL = edge.NextInSEL;
			TEdge edge2 = inode.Edge2;
			if (nextInSEL != edge2)
			{
				return edge.PrevInSEL == edge2;
			}
			return true;
		}

		private static int IntersectNodeSort(IntersectNode node1, IntersectNode node2)
		{
			if (node1 == null)
			{
				throw new global::System.NullReferenceException();
			}
			return (int)node2.Pt.Y - (int)node1.Pt.Y;
		}

		private bool FixupIntersectionOrder()
		{
			m_IntersectList.Sort(m_IntersectNodeComparer);
			CopyAELToSEL();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntersectNode> intersectList = m_IntersectList;
			int count = intersectList.Count;
			bool flag;
			if (count >= 1)
			{
				int num = 0;
				int num2 = 1;
				flag = true;
				while (true)
				{
					if (!EdgesAdjacent(intersectList[num]))
					{
						int num3 = num2;
						while (num3 < count && !EdgesAdjacent(m_IntersectList[num3]))
						{
							num3++;
						}
						if (count == num3)
						{
							break;
						}
						IntersectNode value = m_IntersectList[num];
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntersectNode> intersectList2 = m_IntersectList;
						intersectList2[num] = intersectList2[num3];
						m_IntersectList[num3] = value;
					}
					IntersectNode intersectNode = m_IntersectList[num];
					SwapPositionsInSEL(intersectNode.Edge1, m_IntersectList[num].Edge2);
					if (num + 1 == count)
					{
						return num + 1 >= count;
					}
					intersectList = m_IntersectList;
					int num4 = num + 1;
					int num5 = num2 + 1;
					flag = num + 1 < count;
					num2 = num5;
					num = num4;
				}
			}
			else
			{
				flag = false;
			}
			return !flag;
		}

		private void ProcessIntersectList()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntersectNode> intersectList = m_IntersectList;
			for (int num = 0; num < intersectList.Count; num++)
			{
				IntersectNode intersectNode = intersectList[num];
				IntersectEdges(intersectNode.Edge1, intersectNode.Edge2, intersectNode.Pt);
				SwapPositionsInAEL(intersectNode.Edge1, intersectNode.Edge2);
				intersectList = m_IntersectList;
			}
			intersectList.Clear();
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

		private static long TopX(TEdge edge, long currentY)
		{
			if (edge.Top.Y == currentY)
			{
				return edge.Top.X;
			}
			long x = edge.Bot.X;
			long y = edge.Bot.Y;
			double dx = edge.Dx;
			long num;
			if (((!(dx * (double)(currentY - y) < 0.0)) ? (dx * (double)(currentY - y) + 0.5) : (dx * (double)(currentY - y) + -0.5)) == double.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				double num2 = ((!(dx * (double)(currentY - y) < 0.0)) ? (dx * (double)(currentY - y) + 0.5) : (dx * (double)(currentY - y) + -0.5));
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue)));
			}
			return num + x;
		}

		private void IntersectPoint(TEdge edge1, TEdge edge2, out IntPoint ip)
		{
			ip = default;
			long n = edge2.Curr.N;
			bool flag;
			int num2;
			if (n >= 1L)
			{
				int num = LastIndex;
				if (n >= num)
				{
					flag = true;
					num2 = 1;
				}
				else
				{
					long n2 = edge1.Curr.N;
					bool num3 = n2 < 1L || n2 >= num;
					num2 = (((n2 < 1L) ? 1 : 0) & 1) | (((n2 >= num) ? 1 : 0) & 1);
					flag = num3;
				}
			}
			else
			{
				flag = true;
				num2 = 1;
			}
			long n3 = edge1.Curr.N;
			long num4 = ((n3 > n) ? ((n + 1L != 0L && !flag) ? ((n3 <= 0L) ? 0L : (n3 + -1L)) : ((n + 1L != 0L) ? (-1L) : n3)) : ((n3 + 1L == 0L) ? ((n <= 0L) ? 0L : (n + -1L)) : ((num2 != 0) ? (-1L) : n)));
			ip.D = 2L;
			ip.N = ((num2 != 0) ? (-1L) : num4);
			double dx = edge1.Dx;
			double dx2 = edge2.Dx;
			if (dx != dx2)
			{
				if (edge1.Delta.X != 0L)
				{
					if (edge2.Delta.X != 0L)
					{
						long x = edge1.Bot.X;
						long y = edge1.Bot.Y;
						long x2 = edge2.Bot.X;
						long y2 = edge2.Bot.Y;
						long y3;
						if (((!(((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) < 0.0)) ? (((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) + 0.5) : (((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) + -0.5)) == double.PositiveInfinity)
						{
							y3 = long.MinValue;
						}
						else
						{
							double num5 = ((!(((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) < 0.0)) ? (((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) + 0.5) : (((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) + -0.5));
							y3 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue)));
						}
						ip.Y = y3;
						double dx3 = edge2.Dx;
						long num7;
						bool flag3;
						if (global::System.Math.Abs(dx) < global::System.Math.Abs(dx3))
						{
							double dx4 = edge1.Dx;
							bool flag2 = ((!((double)x - dx * (double)y + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx4 < 0.0)) ? ((double)x - dx * (double)y + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx4 + 0.5) : ((double)x - dx * (double)y + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx4 + -0.5)) == double.PositiveInfinity;
							double num6 = ((!((double)x - dx * (double)y + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx4 < 0.0)) ? ((double)x - dx * (double)y + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx4 + 0.5) : ((double)x - dx * (double)y + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx4 + -0.5));
							num7 = ((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue)));
							flag3 = flag2;
						}
						else
						{
							bool flag4 = ((!((double)x2 - dx2 * (double)y2 + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx3 < 0.0)) ? ((double)x2 - dx2 * (double)y2 + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx3 + 0.5) : ((double)x2 - dx2 * (double)y2 + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx3 + -0.5)) == double.PositiveInfinity;
							double num8 = ((!((double)x2 - dx2 * (double)y2 + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx3 < 0.0)) ? ((double)x2 - dx2 * (double)y2 + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx3 + 0.5) : ((double)x2 - dx2 * (double)y2 + ((double)x2 - dx2 * (double)y2 - ((double)x - dx * (double)y)) / (dx - dx2) * dx3 + -0.5));
							num7 = ((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue)));
							flag3 = flag4;
						}
						ip.X = ((!flag3) ? num7 : long.MinValue);
					}
					else
					{
						long num9 = (ip.X = edge2.Bot.X);
						long y4 = edge1.Delta.Y;
						long y5 = edge1.Bot.Y;
						if (y4 == 0L)
						{
							ip.Y = y5;
						}
						else
						{
							long x3 = edge1.Bot.X;
							double num10 = ((!((double)num9 / dx + ((double)y5 - (double)x3 / dx) < 0.0)) ? ((double)num9 / dx + ((double)y5 - (double)x3 / dx) + 0.5) : ((double)num9 / dx + ((double)y5 - (double)x3 / dx) + -0.5));
							long y6;
							if (num10 == double.PositiveInfinity)
							{
								y6 = long.MinValue;
							}
							else
							{
								double num11 = num10;
								y6 = ((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue)));
							}
							ip.Y = y6;
						}
					}
				}
				else
				{
					long num12 = (ip.X = edge1.Bot.X);
					long y7 = edge2.Delta.Y;
					long y8 = edge2.Bot.Y;
					if (y7 != 0L)
					{
						long x4 = edge2.Bot.X;
						double num10 = ((!((double)num12 / dx2 + ((double)y8 - (double)x4 / dx2) < 0.0)) ? ((double)num12 / dx2 + ((double)y8 - (double)x4 / dx2) + 0.5) : ((double)num12 / dx2 + ((double)y8 - (double)x4 / dx2) + -0.5));
						long y9;
						if (num10 == double.PositiveInfinity)
						{
							y9 = long.MinValue;
						}
						else
						{
							double num13 = num10;
							y9 = ((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue)));
						}
						ip.Y = y9;
					}
					else
					{
						ip.Y = y8;
					}
				}
				long y10 = ip.Y;
				long y11 = edge1.Top.Y;
				long y12 = edge2.Top.Y;
				if (y10 < y11 || y10 < y12)
				{
					ip.Y = ((y11 <= y12) ? edge2.Top.Y : edge1.Top.Y);
					double dx5 = edge1.Dx;
					double dx6 = edge2.Dx;
					ip.X = TopX(currentY: ip.Y, edge: (!(global::System.Math.Abs(dx5) < global::System.Math.Abs(dx6))) ? edge2 : edge1);
				}
				long y13 = ip.Y;
				long y14 = edge1.Curr.Y;
				if (y13 > y14)
				{
					ip.Y = y14;
					double dx7 = edge1.Dx;
					long y15 = ip.Y;
					double dx8 = edge2.Dx;
					ip.X = TopX((global::System.Math.Abs(dx7) > global::System.Math.Abs(dx8)) ? edge2 : edge1, y15);
				}
			}
			else
			{
				ip.X = TopX(edge1, ip.Y = edge1.Curr.Y);
			}
		}

		private void ProcessEdgesAtTopOfScanbeam(long topY)
		{
			TEdge tEdge = m_ActiveEdges;
			if (tEdge != null)
			{
				TEdge e = tEdge;
				while (true)
				{
					if ((double)tEdge.Top.Y == (double)topY && tEdge.NextInLML == null)
					{
						TEdge maximaPairEx = GetMaximaPairEx(tEdge);
						if (maximaPairEx == null || maximaPairEx.Delta.Y != 0L)
						{
							if (StrictlySimple)
							{
								InsertMaxima(e.Top.X);
							}
							TEdge prevInAEL = e.PrevInAEL;
							DoMaxima(e);
							tEdge = ((prevInAEL == null) ? m_ActiveEdges : prevInAEL.NextInAEL);
							goto IL_060c;
						}
						tEdge = e;
					}
					if ((double)tEdge.Top.Y == (double)topY)
					{
						TEdge nextInLML = tEdge.NextInLML;
						if (nextInLML != null && nextInLML.Delta.Y == 0L)
						{
							UpdateEdgeIntoAEL(ref e);
							if ((uint)e.OutIdx >> 31 << 31 == 0)
							{
								OutPt outPt = AddOutPt(e, e.Bot);
							}
							AddEdgeToSEL(e);
							goto IL_02e0;
						}
					}
					long x = TopX(tEdge, topY);
					tEdge.Curr.X = x;
					e.Curr.Y = topY;
					goto IL_02e0;
					IL_060c:
					if (tEdge == null)
					{
						break;
					}
					e = tEdge;
					continue;
					IL_02e0:
					if (StrictlySimple && (uint)e.OutIdx >> 31 << 31 == 0)
					{
						TEdge prevInAEL2 = e.PrevInAEL;
						if (prevInAEL2 != null && e.WindDelta != 0 && (uint)prevInAEL2.OutIdx >> 31 << 31 == 0)
						{
							long x2 = prevInAEL2.Curr.X;
							if (x2 == e.Curr.X && prevInAEL2.WindDelta != 0)
							{
								long n = e.Curr.N;
								long y = e.Curr.Y;
								long d = e.Curr.D;
								double nX = e.Curr.NX;
								double nY = e.Curr.NY;
								AddJoin(AddOutPt(prevInAEL2, new IntPoint
								{
									N = n,
									X = x2,
									Y = y,
									D = d,
									NX = nX,
									NY = nY
								}), AddOutPt(e, new IntPoint
								{
									N = n,
									X = x2,
									Y = y,
									D = d,
									NX = nX,
									NY = nY
								}), new IntPoint
								{
									N = n,
									X = x2,
									Y = y,
									D = d,
									NX = nX,
									NY = nY
								});
							}
						}
					}
					tEdge = e.NextInAEL;
					goto IL_060c;
				}
			}
			ProcessHorizontals();
			m_Maxima = null;
			for (TEdge e2 = m_ActiveEdges; e2 != null; e2 = e2.NextInAEL)
			{
				if ((double)e2.Top.Y != (double)topY || e2.NextInLML == null)
				{
					continue;
				}
				OutPt outPt2 = (((uint)e2.OutIdx >> 31 << 31 != 0) ? null : AddOutPt(e2, e2.Top));
				UpdateEdgeIntoAEL(ref e2);
				TEdge nextInAEL = e2.NextInAEL;
				TEdge prevInAEL3 = e2.PrevInAEL;
				if (prevInAEL3 != null && prevInAEL3.Curr.X == e2.Bot.X && outPt2 != null)
				{
					long y2 = prevInAEL3.Curr.Y;
					if (y2 == e2.Bot.Y && (uint)prevInAEL3.OutIdx >> 31 << 31 == 0 && y2 > prevInAEL3.Top.Y && ClipperBase.SlopesEqual(e2.Curr, e2.Top, prevInAEL3.Curr, prevInAEL3.Top, m_UseFullRange) && e2.WindDelta != 0 && prevInAEL3.WindDelta != 0)
					{
						AddJoin(outPt2, AddOutPt(prevInAEL3, e2.Bot), e2.Top);
						continue;
					}
				}
				if (nextInAEL != null && nextInAEL.Curr.X == e2.Bot.X && outPt2 != null)
				{
					long y3 = nextInAEL.Curr.Y;
					if (y3 == e2.Bot.Y && (uint)nextInAEL.OutIdx >> 31 << 31 == 0 && y3 > nextInAEL.Top.Y && ClipperBase.SlopesEqual(e2.Curr, e2.Top, nextInAEL.Curr, nextInAEL.Top, m_UseFullRange) && e2.WindDelta != 0 && nextInAEL.WindDelta != 0)
					{
						AddJoin(outPt2, AddOutPt(nextInAEL, e2.Bot), e2.Top);
					}
				}
			}
		}

		private void DoMaxima(TEdge e)
		{
			TEdge tEdge = GetMaximaPairEx(e);
			if (tEdge != null)
			{
				TEdge nextInAEL = e.NextInAEL;
				if (nextInAEL != null && nextInAEL != tEdge)
				{
					do
					{
						IntersectEdges(e, nextInAEL, e.Top);
						SwapPositionsInAEL(e, nextInAEL);
						nextInAEL = e.NextInAEL;
					}
					while (nextInAEL != null && nextInAEL != tEdge);
				}
				int outIdx = e.OutIdx;
				if (outIdx != -1)
				{
					if ((uint)outIdx >> 31 << 31 != 0)
					{
						goto IL_024d;
					}
					if ((uint)tEdge.OutIdx >> 31 << 31 != 0)
					{
						if (e.WindDelta != 0)
						{
							throw new ClipperException("DoMaxima error");
						}
						OutPt outPt = AddOutPt(e, e.Top);
						e.OutIdx = -1;
						goto IL_028a;
					}
					AddLocalMaxPoly(e, tEdge, e.Top);
					DeleteFromAEL(e);
				}
				else
				{
					if (tEdge.OutIdx != -1)
					{
						goto IL_024d;
					}
					DeleteFromAEL(e);
				}
			}
			else
			{
				if ((uint)e.OutIdx >> 31 << 31 == 0)
				{
					OutPt outPt2 = AddOutPt(e, e.Top);
				}
				tEdge = e;
			}
			goto IL_03a8;
			IL_024d:
			if (e.WindDelta != 0)
			{
				throw new ClipperException("DoMaxima error");
			}
			IL_028a:
			DeleteFromAEL(e);
			if ((uint)tEdge.OutIdx >> 31 << 31 == 0)
			{
				OutPt outPt3 = AddOutPt(tEdge, e.Top);
				tEdge.OutIdx = -1;
			}
			IL_03a8:
			DeleteFromAEL(tEdge);
		}

		public static void ReversePaths(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> polys)
		{
			foreach (global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> poly in polys)
			{
				poly.Reverse();
			}
		}

		public static bool Orientation(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> poly)
		{
			return Area(poly) >= 0.0;
		}

		private int PointCount(OutPt pts)
		{
			if (pts == null)
			{
				return 0;
			}
			OutPt outPt = pts;
			int num = 0;
			while (true)
			{
				outPt = outPt.Next;
				if (outPt == pts)
				{
					break;
				}
				num++;
			}
			return num + 1;
		}

		private void BuildResult(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> polyg)
		{
			int count = polyg.Count;
			polyg.Clear();
			polyg.Capacity = m_PolyOuts.Count;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts = m_PolyOuts;
			for (int num = 0; num < polyOuts.Count; num++)
			{
				OutPt pts = polyOuts[num].Pts;
				if (pts != null)
				{
					OutPt prev = pts.Prev;
					if (prev != null)
					{
						OutPt outPt = prev;
						int num2 = -1;
						int num3 = 1;
						while (true)
						{
							outPt = outPt.Next;
							if (outPt == prev)
							{
								break;
							}
							num2++;
							num3++;
						}
						if (num2 + 2 >= 2)
						{
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>(num2 + 2);
							IntPoint pt = prev.Pt;
							while (true)
							{
								list.Add(pt);
								prev = prev.Prev;
								if (num3 == 1)
								{
									break;
								}
								pt = prev.Pt;
								num3 += -1;
							}
							polyg.Add(list);
						}
					}
				}
				polyOuts = m_PolyOuts;
			}
		}

		private void BuildResult2(PolyTree polytree)
		{
			polytree.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts = m_PolyOuts;
			polytree.m_AllPolys.Capacity = polyOuts.Count;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts2 = m_PolyOuts;
			int num = 0;
			int count;
			while (true)
			{
				count = polyOuts2.Count;
				if (num >= count)
				{
					break;
				}
				OutRec outRec = polyOuts2[num];
				OutPt pts = outRec.Pts;
				int num3;
				if (pts != null)
				{
					OutPt outPt = pts;
					int num2 = 0;
					while (true)
					{
						outPt = outPt.Next;
						if (outPt == pts)
						{
							break;
						}
						num2++;
					}
					num3 = num2 + 1;
				}
				else
				{
					num3 = 0;
				}
				bool isOpen = outRec.IsOpen;
				if ((num3 >= 2 || !isOpen) && (num3 > 2 || isOpen))
				{
					this.FixHoleLinkage(outRec);
					PolyNode polyNode = new PolyNode();
					polytree.m_AllPolys.Add(polyNode);
					outRec.PolyNode = polyNode;
					polyNode.m_polygon.Capacity = num3;
					OutPt pts2 = outRec.Pts;
					if (pts2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (num3 >= 1)
					{
						OutPt prev = pts2.Prev;
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> polygon = polyNode.m_polygon;
						IntPoint pt = prev.Pt;
						while (true)
						{
							polygon.Add(pt);
							prev = prev.Prev;
							if (num3 == 1)
							{
								break;
							}
							polygon = polyNode.m_polygon;
							pt = prev.Pt;
							num3 += -1;
						}
					}
				}
				polyOuts2 = m_PolyOuts;
				num++;
			}
			polytree.m_Childs.Capacity = count;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts3 = m_PolyOuts;
			for (int num4 = 0; num4 < polyOuts3.Count; polyOuts3 = m_PolyOuts, num4++)
			{
				OutRec outRec2 = polyOuts3[num4];
				PolyNode polyNode2 = outRec2.PolyNode;
				if (polyNode2 == null)
				{
					continue;
				}
				PolyNode polyNode3;
				if (outRec2.IsOpen)
				{
					polyNode2.IsOpen = true;
				}
				else
				{
					OutRec firstLeft = outRec2.FirstLeft;
					if (firstLeft != null)
					{
						polyNode3 = firstLeft.PolyNode;
						if (polyNode3 != null)
						{
							goto IL_0459;
						}
					}
				}
				polyNode3 = polytree;
				IL_0459:
				polyNode3.AddChild(polyNode2);
			}
		}

		private void FixupOutPolyline(OutRec outrec)
		{
			OutPt outPt = outrec.Pts;
			OutPt outPt2 = outPt.Prev;
			while (outPt != outPt2)
			{
				OutPt next;
				while (true)
				{
					next = outPt.Next;
					outPt = next.Prev;
					if (next.Pt.X == outPt.Pt.X && next.Pt.Y == outPt.Pt.Y)
					{
						break;
					}
					if (next == outPt2)
					{
						goto IL_0162;
					}
					outPt = next;
				}
				outPt.Next = next.Next;
				next.Next.Prev = outPt;
				outPt2 = ((next != outPt2) ? outPt2 : outPt);
				continue;
				IL_0162:
				outPt = outPt2;
				break;
			}
			if (outPt == outPt.Prev)
			{
				outrec.Pts = null;
			}
		}

		private void FixupOutPolygon(OutRec outRec)
		{
			outRec.BottomPt = null;
			OutPt outPt = outRec.Pts;
			int num = ((!PreserveCollinear) ? (((!StrictlySimple) ? 1 : 0) & 1) : 0);
			OutPt outPt2 = null;
			while (true)
			{
				OutPt prev = outPt.Prev;
				if (prev == outPt)
				{
					break;
				}
				OutPt next = outPt.Next;
				if (prev == next)
				{
					outRec.Pts = null;
					return;
				}
				long x = next.Pt.X;
				long x2 = outPt.Pt.X;
				long y = outPt.Pt.Y;
				if ((x2 != x || y != next.Pt.Y) && (x2 != prev.Pt.X || y != prev.Pt.Y))
				{
					if (!ClipperBase.SlopesEqual(prev.Pt, outPt.Pt, next.Pt, m_UseFullRange))
					{
						goto IL_0484;
					}
					prev = outPt.Prev;
					if (num != 0)
					{
						next = outPt.Next;
					}
					else
					{
						next = outPt.Next;
						long x3 = prev.Pt.X;
						long y2 = prev.Pt.Y;
						long x4 = next.Pt.X;
						long y3 = next.Pt.Y;
						long x5 = outPt.Pt.X;
						long y4 = outPt.Pt.Y;
						if ((x3 != x4 || y2 != y3) && (x3 != x5 || y2 != y4) && (x4 != x5 || y3 != y4))
						{
							bool flag2;
							bool flag3;
							if (x3 == x4)
							{
								bool flag = y4 <= y2;
								flag2 = y4 >= y3;
								flag3 = flag;
							}
							else
							{
								bool flag4 = x5 <= x3;
								flag2 = x5 >= x4;
								flag3 = flag4;
							}
							if (flag3 != !flag2)
							{
								goto IL_0484;
							}
						}
					}
				}
				prev.Next = next;
				outPt.Next.Prev = outPt.Prev;
				OutPt outPt3 = outPt.Prev;
				outPt2 = null;
				IL_04d1:
				if (outPt3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				outPt = outPt3;
				continue;
				IL_0484:
				if (outPt != outPt2)
				{
					outPt3 = outPt.Next;
					outPt2 = ((outPt2 != null) ? outPt2 : outPt);
					goto IL_04d1;
				}
				outRec.Pts = outPt2;
				return;
			}
			outRec.Pts = null;
		}

		private OutPt DupOutPt(OutPt outPt, bool InsertAfter)
		{
			OutPt outPt2 = new OutPt();
			outPt2.Pt = outPt.Pt;
			outPt2.Idx = outPt.Idx;
			if (InsertAfter)
			{
				outPt2.Next = outPt.Next;
				outPt2.Prev = outPt;
				outPt.Next.Prev = outPt2;
				outPt.Next = outPt2;
				return outPt2;
			}
			outPt2.Prev = outPt.Prev;
			outPt2.Next = outPt;
			outPt.Prev.Next = outPt2;
			outPt.Prev = outPt2;
			return outPt2;
		}

		private bool GetOverlap(long a1, long a2, long b1, long b2, out long Left, out long Right)
		{
			long val;
			long val2;
			if (a1 < a2)
			{
				if (b1 < b2)
				{
					Left = global::System.Math.Max(a1, b1);
					val = a2;
					val2 = b2;
				}
				else
				{
					Left = global::System.Math.Max(a1, b2);
					val = a2;
					val2 = b1;
				}
			}
			else if (b1 < b2)
			{
				Left = global::System.Math.Max(a2, b1);
				val = a1;
				val2 = b2;
			}
			else
			{
				Left = global::System.Math.Max(a2, b2);
				val = a1;
				val2 = b1;
			}
			long num = (Right = global::System.Math.Min(val, val2));
			return Left < num;
		}

		private bool JoinHorz(OutPt op1, OutPt op1b, OutPt op2, OutPt op2b, IntPoint Pt, bool DiscardLeft)
		{
			OutPt outPt6 = default;
			OutPt outPt5 = default;
			long x = op1.Pt.X;
			long x2 = op1b.Pt.X;
			long x3 = op2.Pt.X;
			long x4 = op2b.Pt.X;
			if (x > x2 == x3 > x4)
			{
				goto IL_0922;
			}
			OutPt outPt;
			OutPt outPt2;
			OutPt outPt3;
			if (x > x2)
			{
				outPt = op1;
				OutPt next;
				while (true)
				{
					next = outPt.Next;
					long x5 = next.Pt.X;
					if (x5 < Pt.X || x5 > outPt.Pt.X || next.Pt.Y != Pt.Y)
					{
						break;
					}
					outPt = next;
				}
				if (!DiscardLeft)
				{
					outPt = ((outPt.Pt.X != Pt.X) ? next : outPt);
				}
				outPt2 = DupOutPt(outPt, DiscardLeft);
				if (outPt2.Pt.X == Pt.X)
				{
					if (outPt2.Pt.Y == Pt.Y)
					{
						goto IL_0436;
					}
					outPt2.Pt = Pt;
					outPt3 = DupOutPt(outPt2, DiscardLeft);
				}
				else
				{
					outPt2.Pt = Pt;
					outPt3 = DupOutPt(outPt2, DiscardLeft);
				}
			}
			else
			{
				outPt = op1;
				OutPt next2;
				while (true)
				{
					next2 = outPt.Next;
					long x6 = next2.Pt.X;
					if (x6 > Pt.X || x6 < outPt.Pt.X || next2.Pt.Y != Pt.Y)
					{
						break;
					}
					outPt = next2;
				}
				if (DiscardLeft)
				{
					outPt = ((outPt.Pt.X != Pt.X) ? next2 : outPt);
				}
				outPt2 = DupOutPt(outPt, !DiscardLeft);
				if (outPt2.Pt.X == Pt.X)
				{
					if (outPt2.Pt.Y == Pt.Y)
					{
						goto IL_0436;
					}
					outPt2.Pt = Pt;
					outPt3 = DupOutPt(outPt2, !DiscardLeft);
				}
				else
				{
					outPt2.Pt = Pt;
					outPt3 = DupOutPt(outPt2, !DiscardLeft);
				}
			}
			goto IL_047d;
			IL_0838:
			OutPt outPt4 = outPt5;
			outPt5 = outPt6;
			goto IL_087f;
			IL_0436:
			outPt3 = outPt2;
			outPt2 = outPt;
			goto IL_047d;
			IL_0922:
			return (x > x2) ^ (x3 > x4);
			IL_087f:
			if (x > x2 != DiscardLeft)
			{
				outPt2.Prev = outPt5;
				outPt5.Next = outPt2;
				outPt3.Next = outPt4;
				outPt4.Prev = outPt3;
			}
			else
			{
				outPt2.Next = outPt5;
				outPt5.Prev = outPt2;
				outPt3.Prev = outPt4;
				outPt4.Next = outPt3;
			}
			goto IL_0922;
			IL_047d:
			if (x3 > x4)
			{
				outPt6 = op2;
				OutPt next3;
				while (true)
				{
					next3 = outPt6.Next;
					long x7 = next3.Pt.X;
					if (x7 < Pt.X || x7 > outPt6.Pt.X || next3.Pt.Y != Pt.Y)
					{
						break;
					}
					outPt6 = next3;
				}
				if (!DiscardLeft)
				{
					outPt6 = ((outPt6.Pt.X != Pt.X) ? next3 : outPt6);
				}
				outPt5 = DupOutPt(outPt6, DiscardLeft);
				if (outPt5.Pt.X == Pt.X)
				{
					if (outPt5.Pt.Y == Pt.Y)
					{
						goto IL_0838;
					}
					outPt5.Pt = Pt;
					outPt4 = DupOutPt(outPt5, DiscardLeft);
				}
				else
				{
					outPt5.Pt = Pt;
					outPt4 = DupOutPt(outPt5, DiscardLeft);
				}
			}
			else
			{
				outPt6 = op2;
				OutPt next4;
				while (true)
				{
					next4 = outPt6.Next;
					long x8 = next4.Pt.X;
					if (x8 > Pt.X || x8 < outPt6.Pt.X || next4.Pt.Y != Pt.Y)
					{
						break;
					}
					outPt6 = next4;
				}
				if (DiscardLeft)
				{
					outPt6 = ((outPt6.Pt.X != Pt.X) ? next4 : outPt6);
				}
				outPt5 = DupOutPt(outPt6, !DiscardLeft);
				if (outPt5.Pt.X == Pt.X)
				{
					if (outPt5.Pt.Y == Pt.Y)
					{
						goto IL_0838;
					}
					outPt5.Pt = Pt;
					outPt4 = DupOutPt(outPt5, !DiscardLeft);
				}
				else
				{
					outPt5.Pt = Pt;
					outPt4 = DupOutPt(outPt5, !DiscardLeft);
				}
			}
			goto IL_087f;
		}

		private bool JoinPoints(Join j, OutRec outRec1, OutRec outRec2)
		{
			int num2 = default;
			OutPt outPt11 = default;
			OutPt outPt = j.OutPt1;
			OutPt outPt2 = j.OutPt2;
			long y = outPt.Pt.Y;
			OutPt outPt10;
			int num;
			bool flag2;
			if (y == j.OffPt.Y)
			{
				long x = j.OffPt.X;
				OutPt outPt3;
				if (x != outPt.Pt.X)
				{
					outPt3 = outPt;
				}
				else if (x != outPt2.Pt.X)
				{
					outPt3 = outPt;
				}
				else
				{
					if (y == outPt2.Pt.Y)
					{
						if (outRec1 == outRec2)
						{
							OutPt outPt4 = outPt;
							do
							{
								outPt4 = outPt4.Next;
								if (outPt4 == outPt)
								{
									outPt4 = outPt;
									break;
								}
							}
							while (outPt4.Pt.X == x && outPt4.Pt.Y == y);
							long y2 = outPt4.Pt.Y;
							OutPt outPt5 = outPt2;
							do
							{
								outPt5 = outPt5.Next;
								if (outPt5 == outPt2)
								{
									outPt5 = outPt2;
									break;
								}
							}
							while (outPt5.Pt.X == x && outPt5.Pt.Y == y);
							if (y2 > y != outPt5.Pt.Y > y)
							{
								if (y2 > y)
								{
									OutPt outPt6 = DupOutPt(outPt, InsertAfter: false);
									OutPt outPt7 = DupOutPt(outPt2, InsertAfter: true);
									outPt.Prev = outPt2;
									outPt2.Next = outPt;
									outPt6.Next = outPt7;
									outPt7.Prev = outPt6;
									j.OutPt1 = outPt;
									j.OutPt2 = outPt6;
								}
								else
								{
									OutPt outPt6 = DupOutPt(outPt, InsertAfter: true);
									OutPt outPt8 = DupOutPt(outPt2, InsertAfter: false);
									outPt.Next = outPt2;
									outPt2.Prev = outPt;
									outPt6.Prev = outPt8;
									outPt8.Next = outPt6;
									j.OutPt1 = outPt;
									j.OutPt2 = outPt6;
								}
								return true;
							}
						}
						return false;
					}
					outPt3 = outPt;
				}
				while (true)
				{
					OutPt prev = outPt3.Prev;
					if (prev.Pt.Y != y || prev == outPt || prev == outPt2)
					{
						break;
					}
					outPt3 = prev;
				}
				OutPt next;
				while (true)
				{
					next = outPt.Next;
					if (next.Pt.Y != y || next == outPt3 || next == outPt2)
					{
						break;
					}
					outPt = next;
				}
				if (next == outPt3)
				{
					return false;
				}
				if (next == outPt2)
				{
					return false;
				}
				OutPt outPt9 = outPt2;
				while (true)
				{
					OutPt prev2 = outPt9.Prev;
					if (prev2.Pt.Y != outPt9.Pt.Y || prev2 == outPt2 || prev2 == outPt)
					{
						break;
					}
					outPt9 = prev2;
				}
				OutPt next2;
				while (true)
				{
					next2 = outPt2.Next;
					if (next2.Pt.Y != outPt2.Pt.Y || next2 == outPt9 || next2 == outPt3)
					{
						break;
					}
					outPt2 = next2;
				}
				if (next2 == outPt9)
				{
					return false;
				}
				if (next2 == outPt3)
				{
					return false;
				}
				if (GetOverlap(outPt3.Pt.X, outPt.Pt.X, outPt9.Pt.X, outPt2.Pt.X, out var Left, out var Right))
				{
					long x2 = outPt3.Pt.X;
					IntPoint pt;
					bool flag;
					if (x2 >= Left && x2 <= Right)
					{
						pt = outPt3.Pt;
						flag = x2 <= outPt.Pt.X;
					}
					else
					{
						long x3 = outPt9.Pt.X;
						if (x3 >= Left && x3 <= Right)
						{
							pt = outPt9.Pt;
							flag = x3 <= outPt2.Pt.X;
						}
						else
						{
							long x4 = outPt.Pt.X;
							if (x4 >= Left && x4 <= Right)
							{
								pt = outPt.Pt;
								flag = x4 <= x2;
							}
							else
							{
								pt = outPt2.Pt;
								flag = outPt2.Pt.X <= x3;
							}
						}
					}
					j.OutPt1 = outPt3;
					j.OutPt2 = outPt9;
					return JoinHorz(outPt3, outPt, outPt9, outPt2, pt, !flag);
				}
			}
			else
			{
				outPt10 = outPt.Next;
				long x5 = outPt.Pt.X;
				long y3;
				while (true)
				{
					y3 = outPt10.Pt.Y;
					if (outPt10 == outPt || y3 != y || outPt10.Pt.X != x5)
					{
						break;
					}
					outPt10 = outPt10.Next;
					if (outPt10 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				if (y3 <= y)
				{
					if (ClipperBase.SlopesEqual(outPt.Pt, outPt10.Pt, j.OffPt, m_UseFullRange))
					{
						num = 0;
						flag2 = true;
						goto IL_0bce;
					}
					outPt10 = outPt;
				}
				else
				{
					outPt10 = outPt;
				}
				long y4;
				long y5;
				do
				{
					outPt10 = outPt10.Prev;
					y4 = outPt10.Pt.Y;
					y5 = outPt.Pt.Y;
				}
				while (outPt10 != outPt && outPt10.Pt.X == outPt.Pt.X && y4 == y5);
				if (y4 <= y5)
				{
					if (ClipperBase.SlopesEqual(outPt.Pt, outPt10.Pt, j.OffPt, m_UseFullRange))
					{
						num = 1;
						flag2 = false;
						goto IL_0bce;
					}
					return false;
				}
			}
			return false;
			IL_0e8f:
			if (outPt10 == outPt11)
			{
				return false;
			}
			if (outPt10 == outPt)
			{
				return false;
			}
			if (outPt11 == outPt2)
			{
				return false;
			}
			if (outRec1 == outRec2 && num == num2)
			{
				return false;
			}
			if (flag2)
			{
				OutPt outPt6 = DupOutPt(outPt, InsertAfter: true);
				OutPt outPt8 = DupOutPt(outPt2, InsertAfter: false);
				outPt.Next = outPt2;
				outPt2.Prev = outPt;
				outPt6.Prev = outPt8;
				outPt8.Next = outPt6;
				j.OutPt1 = outPt;
				j.OutPt2 = outPt6;
				return true;
			}
			OutPt outPt12 = DupOutPt(outPt, InsertAfter: false);
			OutPt outPt13 = DupOutPt(outPt2, InsertAfter: true);
			outPt.Prev = outPt2;
			outPt2.Next = outPt;
			outPt12.Next = outPt13;
			outPt13.Prev = outPt12;
			j.OutPt1 = outPt;
			j.OutPt2 = outPt12;
			return true;
			IL_0bce:
			outPt11 = outPt2.Next;
			long x6 = outPt2.Pt.X;
			long y6 = outPt2.Pt.Y;
			long y7;
			while (true)
			{
				y7 = outPt11.Pt.Y;
				if (outPt11 == outPt2 || outPt11.Pt.X != x6 || y7 != y6)
				{
					break;
				}
				outPt11 = outPt11.Next;
				if (outPt11 == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			if (y7 <= y6)
			{
				if (ClipperBase.SlopesEqual(outPt2.Pt, outPt11.Pt, j.OffPt, m_UseFullRange))
				{
					num2 = 0;
					goto IL_0e8f;
				}
				outPt11 = outPt2;
			}
			else
			{
				outPt11 = outPt2;
			}
			long y8;
			long y9;
			do
			{
				outPt11 = outPt11.Prev;
				y8 = outPt11.Pt.Y;
				y9 = outPt2.Pt.Y;
			}
			while (outPt11 != outPt2 && outPt11.Pt.X == outPt2.Pt.X && y8 == y9);
			if (y8 > y9 || !ClipperBase.SlopesEqual(outPt2.Pt, outPt11.Pt, j.OffPt, m_UseFullRange))
			{
				return false;
			}
			num2 = 1;
			goto IL_0e8f;
		}

		public static int PointInPolygon(IntPoint pt, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path)
		{
			int count = path.Count;
			int num;
			if (count >= 3)
			{
				IntPoint intPoint = path[0];
				long y = intPoint.Y;
				long x = intPoint.X;
				num = 0;
				long num2 = x;
				long num3 = y;
				int num4 = 1;
				while (true)
				{
					IntPoint intPoint2 = path[(count != num4) ? num4 : 0];
					if (intPoint2.Y == pt.Y)
					{
						if (intPoint2.X == pt.X)
						{
							num = -1;
							break;
						}
						if (num3 == intPoint2.Y && intPoint2.X > pt.X == num2 < pt.X)
						{
							num = -1;
							break;
						}
					}
					if (num3 >= pt.Y == intPoint2.Y < pt.Y)
					{
						if (num2 < pt.X)
						{
							if (intPoint2.X > pt.X)
							{
								goto IL_0259;
							}
						}
						else
						{
							if (intPoint2.X <= pt.X)
							{
								goto IL_0259;
							}
							num = 1 - num;
						}
					}
					IL_03a7:
					if (num4 + 1 > count)
					{
						break;
					}
					int num5 = num4 + 1;
					long y2 = intPoint2.Y;
					num2 = intPoint2.X;
					num3 = y2;
					num4 = num5;
					continue;
					IL_0259:
					if ((double)(intPoint2.Y - pt.Y) * (double)(num2 - pt.X) - (double)(num3 - pt.Y) * (double)(intPoint2.X - pt.X) == 0.0)
					{
						num = -1;
						break;
					}
					num = ((!((intPoint2.Y > num3) ^ !((double)(intPoint2.Y - pt.Y) * (double)(num2 - pt.X) - (double)(num3 - pt.Y) * (double)(intPoint2.X - pt.X) > 0.0))) ? num : (1 - num));
					goto IL_03a7;
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		private static int PointInPolygon(IntPoint pt, OutPt op)
		{
			long num = op.Pt.X;
			long num2 = op.Pt.Y;
			OutPt outPt = op;
			int num3 = 0;
			while (true)
			{
				outPt = outPt.Next;
				long x = outPt.Pt.X;
				long y = outPt.Pt.Y;
				if (y == pt.Y)
				{
					if (x == pt.X)
					{
						num3 = -1;
						break;
					}
					if (num2 == pt.Y && num < pt.X == x > pt.X)
					{
						num3 = -1;
						break;
					}
				}
				if (num2 >= pt.Y == y < pt.Y)
				{
					if (num < pt.X)
					{
						if (x > pt.X)
						{
							goto IL_01ee;
						}
					}
					else
					{
						if (x <= pt.X)
						{
							goto IL_01ee;
						}
						num3 = 1 - num3;
					}
				}
				IL_0323:
				if (outPt == op)
				{
					break;
				}
				num2 = y;
				num = x;
				continue;
				IL_01ee:
				if ((double)(num - pt.X) * (double)(y - pt.Y) - (double)(num2 - pt.Y) * (double)(x - pt.X) == 0.0)
				{
					num3 = -1;
					break;
				}
				num3 = ((!((y > num2) ^ !((double)(num - pt.X) * (double)(y - pt.Y) - (double)(num2 - pt.Y) * (double)(x - pt.X) > 0.0))) ? num3 : (1 - num3));
				goto IL_0323;
			}
			return num3;
		}

		private static bool Poly2ContainsPoly1(OutPt outPt1, OutPt outPt2)
		{
			int num = PointInPolygon(outPt1.Pt, outPt2);
			if ((uint)num >> 31 << 31 != 0)
			{
				OutPt outPt3 = outPt1;
				do
				{
					outPt3 = outPt3.Next;
					if (outPt3 == outPt1)
					{
						return true;
					}
					num = PointInPolygon(outPt3.Pt, outPt2);
				}
				while ((uint)num >> 31 << 31 != 0);
				return num != 0;
			}
			return num != 0;
		}

		private void FixupFirstLefts1(OutRec OldOutRec, OutRec NewOutRec)
		{
			foreach (OutRec polyOut in m_PolyOuts)
			{
				OutRec outRec = polyOut.FirstLeft;
				if (outRec == null)
				{
					outRec = null;
				}
				else if (outRec.Pts == null)
				{
					outRec = outRec.FirstLeft;
					if (outRec == null)
					{
						outRec = null;
					}
					else if (outRec.Pts == null)
					{
						outRec = outRec.FirstLeft;
						if (outRec == null)
						{
							outRec = null;
						}
						else if (outRec.Pts == null)
						{
							outRec = outRec.FirstLeft;
							if (outRec == null)
							{
								outRec = null;
							}
							else if (outRec.Pts == null)
							{
								outRec = outRec.FirstLeft;
								if (outRec == null)
								{
									outRec = null;
								}
								else if (outRec.Pts == null)
								{
									outRec = outRec.FirstLeft;
									if (outRec == null)
									{
										outRec = null;
									}
									else if (outRec.Pts == null)
									{
										outRec = outRec.FirstLeft;
										if (outRec == null)
										{
											outRec = null;
										}
										else if (outRec.Pts == null)
										{
											outRec = outRec.FirstLeft;
											if (outRec == null)
											{
												outRec = null;
											}
											else if (outRec.Pts == null)
											{
												outRec = outRec.FirstLeft;
												if (outRec == null)
												{
													outRec = null;
												}
												else if (outRec.Pts == null)
												{
													outRec = outRec.FirstLeft;
													if (outRec == null)
													{
														outRec = null;
													}
													else if (outRec.Pts == null)
													{
														outRec = outRec.FirstLeft;
														if (outRec == null)
														{
															outRec = null;
														}
														else if (outRec.Pts == null)
														{
															outRec = outRec.FirstLeft;
															if (outRec == null)
															{
																outRec = null;
															}
															else if (outRec.Pts == null)
															{
																outRec = outRec.FirstLeft;
																if (outRec == null)
																{
																	outRec = null;
																}
																else if (outRec.Pts == null)
																{
																	outRec = outRec.FirstLeft;
																	if (outRec == null)
																	{
																		outRec = null;
																	}
																	else if (outRec.Pts == null)
																	{
																		outRec = outRec.FirstLeft;
																		if (outRec == null)
																		{
																			outRec = null;
																		}
																		else if (outRec.Pts == null)
																		{
																			outRec = outRec.FirstLeft;
																			if (outRec == null)
																			{
																				outRec = null;
																			}
																			else if (outRec.Pts == null)
																			{
																				outRec = outRec.FirstLeft;
																				if (outRec == null)
																				{
																					outRec = null;
																				}
																				else
																				{
																					while (outRec.Pts == null)
																					{
																						outRec = outRec.FirstLeft;
																						if (outRec == null)
																						{
																							outRec = null;
																							break;
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				if (outRec == OldOutRec)
				{
					OutPt pts = polyOut.Pts;
					if (pts != null && Poly2ContainsPoly1(pts, NewOutRec.Pts))
					{
						polyOut.FirstLeft = NewOutRec;
					}
				}
			}
		}

		private void FixupFirstLefts2(OutRec innerOutRec, OutRec outerOutRec)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts = m_PolyOuts;
			OutRec firstLeft = outerOutRec.FirstLeft;
			foreach (OutRec item in polyOuts)
			{
				OutPt pts = item.Pts;
				if (pts == null || item == outerOutRec || item == innerOutRec)
				{
					continue;
				}
				OutRec outRec = item.FirstLeft;
				if (outRec == null)
				{
					outRec = null;
				}
				else if (outRec.Pts == null)
				{
					outRec = outRec.FirstLeft;
					if (outRec == null)
					{
						outRec = null;
					}
					else if (outRec.Pts == null)
					{
						outRec = outRec.FirstLeft;
						if (outRec == null)
						{
							outRec = null;
						}
						else if (outRec.Pts == null)
						{
							outRec = outRec.FirstLeft;
							if (outRec == null)
							{
								outRec = null;
							}
							else if (outRec.Pts == null)
							{
								outRec = outRec.FirstLeft;
								if (outRec == null)
								{
									outRec = null;
								}
								else if (outRec.Pts == null)
								{
									outRec = outRec.FirstLeft;
									if (outRec == null)
									{
										outRec = null;
									}
									else if (outRec.Pts == null)
									{
										outRec = outRec.FirstLeft;
										if (outRec == null)
										{
											outRec = null;
										}
										else if (outRec.Pts == null)
										{
											outRec = outRec.FirstLeft;
											if (outRec == null)
											{
												outRec = null;
											}
											else if (outRec.Pts == null)
											{
												outRec = outRec.FirstLeft;
												if (outRec == null)
												{
													outRec = null;
												}
												else if (outRec.Pts == null)
												{
													outRec = outRec.FirstLeft;
													if (outRec == null)
													{
														outRec = null;
													}
													else if (outRec.Pts == null)
													{
														outRec = outRec.FirstLeft;
														if (outRec == null)
														{
															outRec = null;
														}
														else if (outRec.Pts == null)
														{
															outRec = outRec.FirstLeft;
															if (outRec == null)
															{
																outRec = null;
															}
															else if (outRec.Pts == null)
															{
																outRec = outRec.FirstLeft;
																if (outRec == null)
																{
																	outRec = null;
																}
																else if (outRec.Pts == null)
																{
																	outRec = outRec.FirstLeft;
																	if (outRec == null)
																	{
																		outRec = null;
																	}
																	else if (outRec.Pts == null)
																	{
																		outRec = outRec.FirstLeft;
																		if (outRec == null)
																		{
																			outRec = null;
																		}
																		else if (outRec.Pts == null)
																		{
																			outRec = outRec.FirstLeft;
																			if (outRec == null)
																			{
																				outRec = null;
																			}
																			else if (outRec.Pts == null)
																			{
																				outRec = outRec.FirstLeft;
																				if (outRec == null)
																				{
																					outRec = null;
																				}
																				else
																				{
																					while (outRec.Pts == null)
																					{
																						outRec = outRec.FirstLeft;
																						if (outRec == null)
																						{
																							outRec = null;
																							break;
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				if (outRec != outerOutRec && outRec != firstLeft && outRec != innerOutRec)
				{
					continue;
				}
				if (Poly2ContainsPoly1(pts, innerOutRec.Pts))
				{
					item.FirstLeft = innerOutRec;
					continue;
				}
				if (Poly2ContainsPoly1(item.Pts, outerOutRec.Pts))
				{
					item.FirstLeft = outerOutRec;
					continue;
				}
				OutRec firstLeft2 = item.FirstLeft;
				if (firstLeft2 == innerOutRec || firstLeft2 == outerOutRec)
				{
					item.FirstLeft = firstLeft;
				}
			}
		}

		private void FixupFirstLefts3(OutRec OldOutRec, OutRec NewOutRec)
		{
			foreach (OutRec polyOut in m_PolyOuts)
			{
				OutRec outRec = polyOut.FirstLeft;
				if (outRec == null)
				{
					outRec = null;
				}
				else if (outRec.Pts == null)
				{
					outRec = outRec.FirstLeft;
					if (outRec == null)
					{
						outRec = null;
					}
					else if (outRec.Pts == null)
					{
						outRec = outRec.FirstLeft;
						if (outRec == null)
						{
							outRec = null;
						}
						else if (outRec.Pts == null)
						{
							outRec = outRec.FirstLeft;
							if (outRec == null)
							{
								outRec = null;
							}
							else if (outRec.Pts == null)
							{
								outRec = outRec.FirstLeft;
								if (outRec == null)
								{
									outRec = null;
								}
								else if (outRec.Pts == null)
								{
									outRec = outRec.FirstLeft;
									if (outRec == null)
									{
										outRec = null;
									}
									else if (outRec.Pts == null)
									{
										outRec = outRec.FirstLeft;
										if (outRec == null)
										{
											outRec = null;
										}
										else if (outRec.Pts == null)
										{
											outRec = outRec.FirstLeft;
											if (outRec == null)
											{
												outRec = null;
											}
											else if (outRec.Pts == null)
											{
												outRec = outRec.FirstLeft;
												if (outRec == null)
												{
													outRec = null;
												}
												else if (outRec.Pts == null)
												{
													outRec = outRec.FirstLeft;
													if (outRec == null)
													{
														outRec = null;
													}
													else if (outRec.Pts == null)
													{
														outRec = outRec.FirstLeft;
														if (outRec == null)
														{
															outRec = null;
														}
														else if (outRec.Pts == null)
														{
															outRec = outRec.FirstLeft;
															if (outRec == null)
															{
																outRec = null;
															}
															else if (outRec.Pts == null)
															{
																outRec = outRec.FirstLeft;
																if (outRec == null)
																{
																	outRec = null;
																}
																else if (outRec.Pts == null)
																{
																	outRec = outRec.FirstLeft;
																	if (outRec == null)
																	{
																		outRec = null;
																	}
																	else if (outRec.Pts == null)
																	{
																		outRec = outRec.FirstLeft;
																		if (outRec == null)
																		{
																			outRec = null;
																		}
																		else if (outRec.Pts == null)
																		{
																			outRec = outRec.FirstLeft;
																			if (outRec == null)
																			{
																				outRec = null;
																			}
																			else if (outRec.Pts == null)
																			{
																				outRec = outRec.FirstLeft;
																				if (outRec == null)
																				{
																					outRec = null;
																				}
																				else
																				{
																					while (outRec.Pts == null)
																					{
																						outRec = outRec.FirstLeft;
																						if (outRec == null)
																						{
																							outRec = null;
																							break;
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				if (outRec == OldOutRec && polyOut.Pts != null)
				{
					polyOut.FirstLeft = NewOutRec;
				}
			}
		}

		private static OutRec ParseFirstLeft(OutRec FirstLeft)
		{
			if (FirstLeft != null)
			{
				OutRec outRec = FirstLeft;
				do
				{
					if (outRec.Pts != null)
					{
						return outRec;
					}
					outRec = outRec.FirstLeft;
				}
				while (outRec != null);
				return null;
			}
			return null;
		}

		private void JoinCommonEdges()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Join> joins = m_Joins;
			for (int num = 0; num < joins.Count; joins = m_Joins, num++)
			{
				Join obj = joins[num];
				OutRec outRec = GetOutRec(obj.OutPt1.Idx);
				OutRec outRec2 = GetOutRec(obj.OutPt2.Idx);
				if (outRec.Pts == null || outRec2.Pts == null || outRec.IsOpen || outRec2.IsOpen)
				{
					continue;
				}
				if (outRec != outRec2)
				{
					OutRec outRec3 = outRec;
					do
					{
						outRec3 = outRec3.FirstLeft;
					}
					while (outRec3 != outRec2 && outRec3 != null);
					OutRec outRec4;
					if (outRec3 == outRec2)
					{
						outRec4 = outRec2;
					}
					else
					{
						OutRec outRec5 = outRec2;
						do
						{
							outRec5 = outRec5.FirstLeft;
						}
						while (outRec5 != outRec && outRec5 != null);
						outRec4 = ((outRec5 != outRec) ? GetLowermostRec(outRec, outRec2) : outRec);
					}
					if (JoinPoints(obj, outRec, outRec2))
					{
						outRec2.Pts = null;
						outRec2.BottomPt = null;
						outRec2.Idx = outRec.Idx;
						outRec.IsHole = outRec4.IsHole;
						if (outRec4 == outRec2)
						{
							outRec.FirstLeft = outRec2.FirstLeft;
						}
						outRec2.FirstLeft = outRec;
						if (m_UsingPolyTree)
						{
							FixupFirstLefts3(outRec2, outRec);
						}
					}
				}
				else
				{
					if (!JoinPoints(obj, outRec, outRec))
					{
						continue;
					}
					outRec.Pts = obj.OutPt1;
					outRec.BottomPt = null;
					OutRec outRec6 = CreateOutRec();
					outRec6.Pts = obj.OutPt2;
					UpdateOutPtIdxs(outRec6);
					OutPt pts2;
					if (Poly2ContainsPoly1(outRec6.Pts, outRec.Pts))
					{
						bool isHole = outRec.IsHole;
						outRec6.FirstLeft = outRec;
						outRec6.IsHole = (byte)(sbyte)((isHole ? 1u : 0u) ^ 1u) != 0;
						if (m_UsingPolyTree)
						{
							FixupFirstLefts2(outRec6, outRec);
						}
						OutPt pts = outRec6.Pts;
						bool isHole2 = outRec6.IsHole;
						if ((ReverseSolution ^ isHole2) != Area(pts) > 0.0)
						{
							continue;
						}
						pts2 = outRec6.Pts;
					}
					else
					{
						bool flag = Poly2ContainsPoly1(outRec.Pts, outRec6.Pts);
						bool flag2 = (outRec6.IsHole = outRec.IsHole);
						if (!flag)
						{
							outRec6.FirstLeft = outRec.FirstLeft;
							if (m_UsingPolyTree)
							{
								FixupFirstLefts1(outRec, outRec6);
							}
							continue;
						}
						OutRec firstLeft = outRec.FirstLeft;
						outRec.IsHole = (byte)(sbyte)((flag2 ? 1u : 0u) ^ 1u) != 0;
						outRec6.FirstLeft = firstLeft;
						outRec.FirstLeft = outRec6;
						if (m_UsingPolyTree)
						{
							FixupFirstLefts2(outRec, outRec6);
						}
						OutPt pts3 = outRec.Pts;
						bool isHole3 = outRec.IsHole;
						if ((ReverseSolution ^ isHole3) != Area(pts3) > 0.0)
						{
							continue;
						}
						pts2 = outRec.Pts;
					}
					ReversePolyPtLinks(pts2);
				}
			}
		}

		private void UpdateOutPtIdxs(OutRec outrec)
		{
			OutPt pts = outrec.Pts;
			OutPt outPt = pts;
			do
			{
				outPt.Idx = outrec.Idx;
				outPt = outPt.Prev;
			}
			while (outPt != pts);
		}

		private void DoSimplePolygons()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.OutRec> polyOuts = m_PolyOuts;
			for (int num = 0; num < polyOuts.Count; num++)
			{
				OutRec outRec = polyOuts[num];
				OutPt outPt = outRec.Pts;
				if (outPt != null && !outRec.IsOpen)
				{
					OutPt outPt2 = outPt;
					while (true)
					{
						OutPt outPt3 = outPt.Next;
						if (outPt3 != outPt2)
						{
							do
							{
								if (outPt.Pt.X == outPt3.Pt.X && outPt.Pt.Y == outPt3.Pt.Y && outPt3.Next != outPt)
								{
									OutPt prev = outPt3.Prev;
									if (prev != outPt)
									{
										OutPt prev2 = outPt.Prev;
										outPt.Prev = prev;
										prev.Next = outPt;
										outPt3.Prev = prev2;
										prev2.Next = outPt3;
										outRec.Pts = outPt;
										OutRec outRec2 = CreateOutRec();
										outRec2.Pts = outPt3;
										UpdateOutPtIdxs(outRec2);
										OutRec outerOutRec;
										if (Poly2ContainsPoly1(outRec2.Pts, outRec.Pts))
										{
											bool isHole = outRec.IsHole;
											outRec2.FirstLeft = outRec;
											outRec2.IsHole = (byte)(sbyte)((isHole ? 1u : 0u) ^ 1u) != 0;
											if (m_UsingPolyTree)
											{
												outerOutRec = outRec;
												FixupFirstLefts2(outRec2, outerOutRec);
												outPt3 = outPt;
												goto IL_043c;
											}
											outPt3 = outPt;
										}
										else
										{
											bool flag = Poly2ContainsPoly1(outRec.Pts, outRec2.Pts);
											bool flag2 = (outRec2.IsHole = outRec.IsHole);
											if (flag)
											{
												OutRec firstLeft = outRec.FirstLeft;
												outRec.IsHole = (byte)(sbyte)((flag2 ? 1u : 0u) ^ 1u) != 0;
												outRec2.FirstLeft = firstLeft;
												outRec.FirstLeft = outRec2;
												if (m_UsingPolyTree)
												{
													outerOutRec = outRec2;
													outRec2 = outRec;
													FixupFirstLefts2(outRec2, outerOutRec);
													outPt3 = outPt;
													goto IL_043c;
												}
												outPt3 = outPt;
											}
											else
											{
												outRec2.FirstLeft = outRec.FirstLeft;
												if (m_UsingPolyTree)
												{
													FixupFirstLefts1(outRec, outRec2);
													outPt3 = outPt;
													goto IL_043c;
												}
												outPt3 = outPt;
											}
										}
									}
								}
								IL_043c:
								outPt3 = outPt3.Next;
								outPt2 = outRec.Pts;
							}
							while (outPt3 != outPt2);
							outPt3 = outPt.Next;
						}
						if (outPt3 == outPt2)
						{
							break;
						}
						outPt = outPt3;
					}
				}
				polyOuts = m_PolyOuts;
			}
		}

		public static double Area(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> poly)
		{
			int count = poly.Count;
			if (count < 3)
			{
				return 0.0;
			}
			int index = count + -1;
			int num = 0;
			double num2 = 0.0;
			IntPoint intPoint;
			IntPoint intPoint2;
			IntPoint intPoint3;
			IntPoint intPoint4;
			while (true)
			{
				intPoint = poly[index];
				intPoint2 = poly[num];
				intPoint3 = poly[index];
				intPoint4 = poly[num];
				if (count == num + 1)
				{
					break;
				}
				int num3 = num;
				int num4 = num + 1;
				num2 += ((double)intPoint.X + (double)intPoint2.X) * ((double)intPoint3.Y - (double)intPoint4.Y);
				num = num4;
				index = num3;
			}
			return (num2 + ((double)intPoint.X + (double)intPoint2.X) * ((double)intPoint3.Y - (double)intPoint4.Y)) * -0.5;
		}

		internal double Area(OutRec outRec)
		{
			return Area(outRec.Pts);
		}

		internal double Area(OutPt op)
		{
			if (op == null)
			{
				return 0.0;
			}
			OutPt outPt = op;
			double num = 0.0;
			long x;
			long y;
			long x2;
			long y2;
			while (true)
			{
				OutPt prev = outPt.Prev;
				x = prev.Pt.X;
				y = prev.Pt.Y;
				x2 = outPt.Pt.X;
				y2 = outPt.Pt.Y;
				outPt = outPt.Next;
				if (outPt == op)
				{
					break;
				}
				num += (double)(x2 + x) * (double)(y - y2);
			}
			return (num + (double)(x2 + x) * (double)(y - y2)) * 0.5;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> SimplifyPolygon(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> poly, PolyFillType fillType = PolyFillType.pftEvenOdd)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			Clipper clipper = new Clipper();
			clipper.StrictlySimple = true;
			bool flag = clipper.AddPath(poly, PolyType.ptSubject, Closed: true);
			bool flag2 = clipper.Execute(ClipType.ctUnion, list, fillType, fillType);
			return list;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> SimplifyPolygons(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> polys, PolyFillType fillType = PolyFillType.pftEvenOdd)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			Clipper clipper = new Clipper();
			clipper.StrictlySimple = true;
			bool flag = clipper.AddPaths(polys, PolyType.ptSubject, closed: true);
			bool flag2 = clipper.Execute(ClipType.ctUnion, list, fillType, fillType);
			return list;
		}

		private static double DistanceSqrd(IntPoint pt1, IntPoint pt2)
		{
			return ((double)pt1.X - (double)pt2.X) * ((double)pt1.X - (double)pt2.X) + ((double)pt1.Y - (double)pt2.Y) * ((double)pt1.Y - (double)pt2.Y);
		}

		private static double DistanceFromLineSqrd(IntPoint pt, IntPoint ln1, IntPoint ln2)
		{
			return ((double)(ln1.Y - ln2.Y) * (double)pt.X + (double)(ln2.X - ln1.X) * (double)pt.Y - ((double)(ln1.Y - ln2.Y) * (double)ln1.X + (double)ln1.Y * (double)(ln2.X - ln1.X))) * ((double)(ln1.Y - ln2.Y) * (double)pt.X + (double)(ln2.X - ln1.X) * (double)pt.Y - ((double)(ln1.Y - ln2.Y) * (double)ln1.X + (double)ln1.Y * (double)(ln2.X - ln1.X))) / ((double)(ln1.Y - ln2.Y) * (double)(ln1.Y - ln2.Y) + (double)(ln2.X - ln1.X) * (double)(ln2.X - ln1.X));
		}

		private static bool SlopesNearCollinear(IntPoint pt1, IntPoint pt2, IntPoint pt3, double distSqrd)
		{
			double num3;
			double num4;
			double num5;
			if ((ulong)((pt1.X - pt2.X < 0L) ? (-(pt1.X - pt2.X)) : (pt1.X - pt2.X)) > (ulong)((pt1.Y - pt2.Y < 0L) ? (-(pt1.Y - pt2.Y)) : (pt1.Y - pt2.Y)))
			{
				if (pt2.X >= pt1.X != pt3.X > pt1.X)
				{
					double num = ((double)pt1.Y * (double)(pt3.X - pt2.X) + (double)pt1.X * (double)(pt2.Y - pt3.Y) - ((double)pt2.Y * (double)(pt3.X - pt2.X) + (double)pt2.X * (double)(pt2.Y - pt3.Y))) * ((double)pt1.Y * (double)(pt3.X - pt2.X) + (double)pt1.X * (double)(pt2.Y - pt3.Y) - ((double)pt2.Y * (double)(pt3.X - pt2.X) + (double)pt2.X * (double)(pt2.Y - pt3.Y)));
					double num2 = (double)(pt3.X - pt2.X) * (double)(pt3.X - pt2.X);
					num3 = (double)(pt2.Y - pt3.Y) * (double)(pt2.Y - pt3.Y);
					num4 = num2;
					num5 = num;
				}
				else if (pt2.X <= pt1.X != pt3.X > pt2.X)
				{
					double num6 = ((double)pt2.Y * (double)(pt3.X - pt1.X) + (double)pt2.X * (double)(pt1.Y - pt3.Y) - ((double)pt1.Y * (double)(pt3.X - pt1.X) + (double)pt1.X * (double)(pt1.Y - pt3.Y))) * ((double)pt2.Y * (double)(pt3.X - pt1.X) + (double)pt2.X * (double)(pt1.Y - pt3.Y) - ((double)pt1.Y * (double)(pt3.X - pt1.X) + (double)pt1.X * (double)(pt1.Y - pt3.Y)));
					double num7 = (double)(pt3.X - pt1.X) * (double)(pt3.X - pt1.X);
					num3 = (double)(pt1.Y - pt3.Y) * (double)(pt1.Y - pt3.Y);
					num4 = num7;
					num5 = num6;
				}
				else
				{
					double num8 = ((double)(pt1.Y - pt2.Y) * (double)pt3.X + (double)(pt2.X - pt1.X) * (double)pt3.Y - ((double)(pt1.Y - pt2.Y) * (double)pt1.X + (double)pt1.Y * (double)(pt2.X - pt1.X))) * ((double)(pt1.Y - pt2.Y) * (double)pt3.X + (double)(pt2.X - pt1.X) * (double)pt3.Y - ((double)(pt1.Y - pt2.Y) * (double)pt1.X + (double)pt1.Y * (double)(pt2.X - pt1.X)));
					double num9 = (double)(pt1.Y - pt2.Y) * (double)(pt1.Y - pt2.Y);
					num3 = (double)(pt2.X - pt1.X) * (double)(pt2.X - pt1.X);
					num4 = num9;
					num5 = num8;
				}
			}
			else
			{
				double num12;
				double num13;
				if (pt1.Y <= pt2.Y != pt1.Y < pt3.Y)
				{
					double num10 = (double)(pt2.Y - pt3.Y) * (double)pt1.X + (double)pt1.Y * (double)(pt3.X - pt2.X) - ((double)(pt2.Y - pt3.Y) * (double)pt2.X + (double)pt2.Y * (double)(pt3.X - pt2.X));
					double num11 = (double)(pt2.Y - pt3.Y) * (double)(pt2.Y - pt3.Y);
					num12 = pt3.X - pt2.X;
					num4 = num11;
					num13 = num10;
				}
				else
				{
					double num17;
					double num18;
					long num19;
					double num20;
					if (pt1.Y >= pt2.Y != pt2.Y < pt3.Y)
					{
						double num14 = pt1.Y - pt3.Y;
						long x = pt2.X;
						double num15 = pt2.Y;
						double num16 = pt3.X - pt1.X;
						num17 = (double)(pt1.Y - pt3.Y) * (double)pt1.X + (double)pt1.Y * (double)(pt3.X - pt1.X);
						num12 = num16;
						num18 = num15;
						num19 = x;
						num20 = num14;
					}
					else
					{
						double num21 = pt1.Y - pt2.Y;
						long x2 = pt3.X;
						double num22 = pt3.Y;
						double num23 = pt2.X - pt1.X;
						num17 = (double)(pt1.Y - pt2.Y) * (double)pt1.X + (double)pt1.Y * (double)(pt2.X - pt1.X);
						num12 = num23;
						num18 = num22;
						num19 = x2;
						num20 = num21;
					}
					num13 = num20 * (double)num19 + num18 * num12 - num17;
					num4 = num20 * num20;
				}
				num5 = num13 * num13;
				num3 = num12 * num12;
			}
			return num5 / (num4 + num3) < distSqrd;
		}

		private static bool PointsAreClose(IntPoint pt1, IntPoint pt2, double distSqrd)
		{
			return ((double)pt1.X - (double)pt2.X) * ((double)pt1.X - (double)pt2.X) + ((double)pt1.Y - (double)pt2.Y) * ((double)pt1.Y - (double)pt2.Y) <= distSqrd;
		}

		private static OutPt ExcludeOp(OutPt op)
		{
			OutPt prev = op.Prev;
			prev.Next = op.Next;
			op.Next.Prev = prev;
			prev.Idx = 0;
			return prev;
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> CleanPolygon(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path, double distance = 1.415)
		{
			int num = path.Count;
			if (num != 0)
			{
				OutPt[] array = new OutPt[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						OutPt outPt = new OutPt();
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (outPt != null && !(outPt is OutPt))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num2] = outPt;
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
					if (num >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							array[(nint)num3].Pt = path[num4];
							int num5 = array.Length;
							if ((uint)num4 >= (uint)num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)((num4 + 1 != num) ? (num4 + 1) : 0) >= (uint)num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							OutPt outPt2 = array[(nint)num3];
							if (outPt2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							outPt2.Next = array[(num4 + 1 != num) ? (num4 + 1) : 0];
							OutPt outPt3 = array[(nint)num3];
							outPt3.Next.Prev = outPt3;
							array[(nint)num3].Idx = 0;
							if (num4 + 1 == num)
							{
								break;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
					}
				}
				OutPt outPt4 = array[0];
				while (outPt4.Idx == 0)
				{
					OutPt next = outPt4.Next;
					OutPt prev = outPt4.Prev;
					if (next == prev)
					{
						break;
					}
					long x = prev.Pt.X;
					long y = prev.Pt.Y;
					long x2 = outPt4.Pt.X;
					long y2 = outPt4.Pt.Y;
					int num6;
					if (!(((double)x2 - (double)x) * ((double)x2 - (double)x) + ((double)y2 - (double)y) * ((double)y2 - (double)y) <= distance * distance))
					{
						long x3 = next.Pt.X;
						long y3 = next.Pt.Y;
						if (((double)x - (double)x3) * ((double)x - (double)x3) + ((double)y - (double)y3) * ((double)y - (double)y3) <= distance * distance)
						{
							OutPt outPt5 = ExcludeOp(next);
							num6 = -2;
							goto IL_0566;
						}
						if (!SlopesNearCollinear(prev.Pt, outPt4.Pt, next.Pt, distance * distance))
						{
							outPt4.Idx = 1;
							outPt4 = outPt4.Next;
							continue;
						}
					}
					num6 = -1;
					IL_0566:
					outPt4 = ExcludeOp(outPt4);
					num += num6;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>((num > 2) ? num : 0);
				if (((num > 2) ? num : 0) < 1)
				{
					return list;
				}
				int num7 = ((num > 2) ? num : 0);
				while (true)
				{
					list.Add(outPt4.Pt);
					outPt4 = outPt4.Next;
					if (num7 == 1)
					{
						break;
					}
					num7 += -1;
				}
				return list;
			}
			return new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> CleanPolygons(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> polys, double distance = 1.415)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>(polys.Count);
			if (polys.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(CleanPolygon(polys[num], distance));
					if (num + 1 >= polys.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		internal static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> Minkowski(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> pattern, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path, bool IsSum, bool IsClosed)
		{
			int count = path.Count;
			int count2 = pattern.Count;
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>(count);
			if (IsSum)
			{
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>(count2);
						foreach (IntPoint item in pattern)
						{
							IntPoint intPoint = path[num];
							IntPoint intPoint2 = path[num];
							list2.Add(new IntPoint
							{
								N = -1L,
								X = intPoint.X + item.X,
								Y = intPoint2.Y + item.Y
							});
						}
						list.Add(list2);
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
				}
			}
			else if (count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>(count2);
					foreach (IntPoint item2 in pattern)
					{
						IntPoint intPoint3 = path[num2];
						IntPoint intPoint4 = path[num2];
						list3.Add(new IntPoint
						{
							N = -1L,
							X = intPoint3.X - item2.X,
							Y = intPoint4.Y - item2.Y
						});
					}
					list.Add(list3);
					if (num2 + 1 == count)
					{
						break;
					}
					num2++;
				}
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list4 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>((count + (IsClosed ? 1 : 0)) * (count2 + 1));
			if (count + (IsClosed ? 1 : 0) + -1 >= 1)
			{
				int num3 = 0;
				while (true)
				{
					if (count2 >= 1)
					{
						int num4 = 1;
						while (true)
						{
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list5 = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>(4);
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							int num5 = num3;
							int num6 = num3;
							int num7 = count;
							int num8 = num6;
							list5.Add(list[num5 - num7 switch
							{
								0 => 0, 
								-1 => -num8, 
								_ => num8 / num7, 
							} * count][num4 + -1]);
							int num9 = num3 + 1;
							int num10 = num3 + 1;
							int num11 = count;
							int num12 = num10;
							list5.Add(list[num9 - num11 switch
							{
								0 => 0, 
								-1 => -num12, 
								_ => num12 / num11, 
							} * count][num4 + -1]);
							int num13 = num3 + 1;
							int num14 = num3 + 1;
							int num15 = count;
							int num16 = num14;
							list5.Add(list[num13 - num15 switch
							{
								0 => 0, 
								-1 => -num16, 
								_ => num16 / num15, 
							} * count][(0 - count2 + num4 != 0) ? num4 : 0]);
							int num17 = num3;
							int num18 = num3;
							int num19 = count;
							int num20 = num18;
							list5.Add(list[num17 - num19 switch
							{
								0 => 0, 
								-1 => -num20, 
								_ => num20 / num19, 
							} * count][(0 - count2 + num4 != 0) ? num4 : 0]);
							if (!(Area(list5) >= 0.0))
							{
								list5.Reverse();
							}
							list4.Add(list5);
							if (0 - count2 + (num4 + 1) == 1)
							{
								break;
							}
							num4++;
						}
					}
					if (num3 + 1 == count + (IsClosed ? 1 : 0) + -1)
					{
						break;
					}
					num3++;
				}
				return list4;
			}
			return list4;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> MinkowskiSum(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> pattern, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path, bool pathIsClosed)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = Minkowski(pattern, path, IsSum: true, pathIsClosed);
			Clipper clipper = new Clipper();
			bool flag = clipper.AddPaths(list, PolyType.ptSubject, closed: true);
			bool flag2 = clipper.Execute(ClipType.ctUnion, list, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
			return list;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> TranslatePath(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path, IntPoint delta)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>(path.Count);
			if (path.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					IntPoint intPoint = path[num];
					IntPoint intPoint2 = path[num];
					list.Add(new IntPoint
					{
						N = -1L,
						X = delta.X + intPoint.X,
						Y = delta.Y + intPoint2.Y
					});
					if (num + 1 >= path.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> MinkowskiSum(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> pattern, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> paths, bool pathIsClosed)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			Clipper clipper = new Clipper();
			bool flag3;
			if (paths.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					bool flag = clipper.AddPaths(Minkowski(pattern, paths[num], IsSum: true, pathIsClosed), PolyType.ptSubject, closed: true);
					if (pathIsClosed)
					{
						bool flag2 = clipper.AddPath(TranslatePath(paths[num], pattern[0]), PolyType.ptClip, Closed: true);
					}
					if (num + 1 >= paths.Count)
					{
						break;
					}
					num++;
				}
				flag3 = clipper.Execute(ClipType.ctUnion, list, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
				return list;
			}
			flag3 = clipper.Execute(ClipType.ctUnion, list, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
			return list;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> MinkowskiDiff(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> poly1, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> poly2)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = Minkowski(poly1, poly2, IsSum: false, IsClosed: true);
			Clipper clipper = new Clipper();
			bool flag = clipper.AddPaths(list, PolyType.ptSubject, closed: true);
			bool flag2 = clipper.Execute(ClipType.ctUnion, list, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
			return list;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> PolyTreeToPaths(PolyTree polytree)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			list.Capacity = polytree.Total;
			AddPolyNodeToPaths(polytree, NodeType.ntAny, list);
			return list;
		}

		internal static void AddPolyNodeToPaths(PolyNode polynode, NodeType nt, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> paths)
		{
			bool flag;
			switch (nt)
			{
			case NodeType.ntOpen:
				return;
			case NodeType.ntClosed:
				flag = !polynode.IsOpen;
				break;
			default:
				flag = true;
				break;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> polygon = polynode.m_polygon;
			int count = polygon.Count;
			if (flag && count > 0)
			{
				paths.Add(polygon);
			}
			foreach (PolyNode child in polynode.m_Childs)
			{
				AddPolyNodeToPaths(child, nt, paths);
			}
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> OpenPathsFromPolyTree(PolyTree polytree)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			list.Capacity = polytree.ChildCount;
			if (polytree.ChildCount >= 1)
			{
				int num = 0;
				while (true)
				{
					if (polytree.m_Childs[num].IsOpen)
					{
						list.Add(polytree.m_Childs[num].m_polygon);
					}
					if (num + 1 >= polytree.ChildCount)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> ClosedPathsFromPolyTree(PolyTree polytree)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			list.Capacity = polytree.Total;
			AddPolyNodeToPaths(polytree, NodeType.ntClosed, list);
			return list;
		}
	}
}
