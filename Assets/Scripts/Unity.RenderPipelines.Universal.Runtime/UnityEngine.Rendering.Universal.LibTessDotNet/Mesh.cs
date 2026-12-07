using System;
using System.Diagnostics;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal class Mesh : MeshUtils.Pooled<Mesh>
	{
		internal MeshUtils.Vertex _vHead;

		internal MeshUtils.Face _fHead;

		internal MeshUtils.Edge _eHead;

		internal MeshUtils.Edge _eHeadSym;

		public Mesh()
		{
			MeshUtils.Vertex vertex = (_vHead = MeshUtils.Pooled<MeshUtils.Vertex>.Create());
			MeshUtils.Face face = (_fHead = MeshUtils.Pooled<MeshUtils.Face>.Create());
			MeshUtils.EdgePair edgePair = MeshUtils.EdgePair.Create();
			_eHead = edgePair._e;
			_eHeadSym = edgePair._eSym;
			vertex._prev = vertex;
			vertex._next = vertex;
			vertex._anEdge = null;
			face._prev = face;
			face._next = face;
			face._anEdge = null;
			face._trail = null;
			face._marked = false;
			face._inside = false;
			edgePair._e._next = edgePair._e;
			edgePair._e._Sym = edgePair._eSym;
			edgePair._e._Onext = null;
			edgePair._e._Lnext = null;
			edgePair._e._Org = null;
			edgePair._e._Lface = null;
			edgePair._e._activeRegion = null;
			edgePair._e._winding = 0;
			edgePair._eSym._next = edgePair._eSym;
			edgePair._eSym._Sym = edgePair._e;
			edgePair._eSym._Onext = null;
			edgePair._eSym._Lnext = null;
			edgePair._eSym._Org = null;
			edgePair._eSym._Lface = null;
			edgePair._eSym._activeRegion = null;
			edgePair._eSym._winding = 0;
		}

		public override void Reset()
		{
			_vHead = null;
			_fHead = null;
			_eHeadSym = null;
			_eHead = null;
		}

		public override void OnFree()
		{
			MeshUtils.Face fHead = _fHead;
			MeshUtils.Face face = fHead._next;
			if (face != fHead)
			{
				while (true)
				{
					MeshUtils.Face next = face._next;
					face.Free();
					if (next == _fHead)
					{
						break;
					}
					face = next;
				}
			}
			MeshUtils.Vertex vHead = _vHead;
			MeshUtils.Vertex vertex = vHead._next;
			if (vertex != vHead)
			{
				while (true)
				{
					MeshUtils.Vertex next2 = vertex._next;
					vertex.Free();
					if (next2 == _vHead)
					{
						break;
					}
					vertex = next2;
				}
			}
			MeshUtils.Edge eHead = _eHead;
			MeshUtils.Edge edge = eHead._next;
			if (edge == eHead)
			{
				return;
			}
			while (true)
			{
				MeshUtils.Edge next3 = edge._next;
				edge.Free();
				if (next3 == _eHead)
				{
					break;
				}
				edge = next3;
			}
		}

		public MeshUtils.Edge MakeEdge()
		{
			MeshUtils.Edge edge = MeshUtils.MakeEdge(_eHead);
			MeshUtils.MakeVertex(edge, _vHead);
			MeshUtils.MakeVertex(edge._Sym, _vHead);
			MeshUtils.MakeFace(edge, _fHead);
			return edge;
		}

		public void Splice(MeshUtils.Edge eOrg, MeshUtils.Edge eDst)
		{
			if (eOrg != eDst)
			{
				MeshUtils.Vertex org = eDst._Org;
				MeshUtils.Vertex org2 = eOrg._Org;
				if (org != org2)
				{
					MeshUtils.KillVertex(org, org2);
				}
				MeshUtils.Face lface = eDst._Lface;
				MeshUtils.Face lface2 = eOrg._Lface;
				if (lface != lface2)
				{
					MeshUtils.KillFace(lface, lface2);
				}
				MeshUtils.Splice(eDst, eOrg);
				if (org == org2)
				{
					MeshUtils.MakeVertex(eDst, eOrg._Org);
					eOrg._Org._anEdge = eOrg;
				}
				if (lface == lface2)
				{
					MeshUtils.MakeFace(eDst, eOrg._Lface);
					eOrg._Lface._anEdge = eOrg;
				}
			}
		}

		public void Delete(MeshUtils.Edge eDel)
		{
			MeshUtils.Edge sym = eDel._Sym;
			MeshUtils.Face lface = eDel._Lface;
			MeshUtils.Face lface2 = sym._Lface;
			if (lface != lface2)
			{
				MeshUtils.KillFace(lface, lface2);
			}
			if (eDel._Onext != eDel)
			{
				MeshUtils.Edge sym2 = eDel._Sym;
				sym2._Lface._anEdge = sym2._Lnext;
				eDel._Org._anEdge = eDel._Onext;
				MeshUtils.Splice(eDel, eDel._Sym._Lnext);
				if (lface == lface2)
				{
					MeshUtils.MakeFace(eDel, eDel._Lface);
				}
			}
			else
			{
				MeshUtils.KillVertex(eDel._Org, null);
			}
			if (sym._Onext != sym)
			{
				MeshUtils.Edge sym3 = sym._Sym;
				eDel._Lface._anEdge = sym3._Lnext;
				sym._Org._anEdge = sym._Onext;
				MeshUtils.Splice(sym, sym._Sym._Lnext);
			}
			else
			{
				MeshUtils.KillVertex(sym._Org, null);
				MeshUtils.KillFace(sym._Lface, null);
			}
			MeshUtils.KillEdge(eDel);
		}

		public MeshUtils.Edge AddEdgeVertex(MeshUtils.Edge eOrg)
		{
			MeshUtils.Edge edge = MeshUtils.MakeEdge(eOrg);
			MeshUtils.Edge lnext = eOrg._Lnext;
			MeshUtils.Edge sym = edge._Sym;
			MeshUtils.Splice(edge, lnext);
			edge._Org = eOrg._Sym._Org;
			MeshUtils.MakeVertex(sym, edge._Org);
			edge._Lface = (sym._Lface = eOrg._Lface);
			return edge;
		}

		public MeshUtils.Edge SplitEdge(MeshUtils.Edge eOrg)
		{
			MeshUtils.Edge edge = AddEdgeVertex(eOrg);
			MeshUtils.Edge sym = eOrg._Sym;
			MeshUtils.Edge lnext = sym._Sym._Lnext;
			MeshUtils.Edge sym2 = edge._Sym;
			MeshUtils.Splice(sym, lnext);
			MeshUtils.Splice(eOrg._Sym, sym2);
			eOrg._Sym._Org = sym2._Org;
			MeshUtils.Edge sym3 = sym2._Sym;
			sym3._Org._anEdge = sym3;
			MeshUtils.Edge sym4 = eOrg._Sym;
			sym2._Sym._Lface = sym4._Lface;
			sym2._winding = eOrg._winding;
			MeshUtils.Edge sym5 = eOrg._Sym;
			sym2._Sym._winding = sym5._winding;
			return sym2;
		}

		public MeshUtils.Edge Connect(MeshUtils.Edge eOrg, MeshUtils.Edge eDst)
		{
			MeshUtils.Edge edge = MeshUtils.MakeEdge(eOrg);
			MeshUtils.Face lface = eDst._Lface;
			MeshUtils.Face lface2 = eOrg._Lface;
			MeshUtils.Edge sym = edge._Sym;
			if (lface != lface2)
			{
				MeshUtils.KillFace(lface, lface2);
			}
			MeshUtils.Splice(edge, eOrg._Lnext);
			MeshUtils.Splice(sym, eDst);
			edge._Org = eOrg._Sym._Org;
			sym._Org = eDst._Org;
			edge._Lface = (sym._Lface = eOrg._Lface);
			eOrg._Lface._anEdge = sym;
			if (lface == lface2)
			{
				MeshUtils.MakeFace(edge, eOrg._Lface);
			}
			return edge;
		}

		public void ZapFace(MeshUtils.Face fZap)
		{
			MeshUtils.Edge anEdge = fZap._anEdge;
			MeshUtils.Edge edge = anEdge._Lnext;
			while (true)
			{
				edge._Lface = null;
				MeshUtils.Edge lnext = edge._Lnext;
				if (edge._Sym._Lface == null)
				{
					MeshUtils.Edge onext = edge._Onext;
					MeshUtils.Vertex org = edge._Org;
					if (onext != edge)
					{
						org._anEdge = onext;
						MeshUtils.Splice(edge, edge._Sym._Lnext);
					}
					else
					{
						MeshUtils.KillVertex(org, null);
					}
					MeshUtils.Edge sym = edge._Sym;
					MeshUtils.Edge onext2 = sym._Onext;
					MeshUtils.Vertex org2 = sym._Org;
					if (onext2 != sym)
					{
						org2._anEdge = onext2;
						MeshUtils.Splice(sym, sym._Sym._Lnext);
					}
					else
					{
						MeshUtils.KillVertex(org2, null);
					}
					MeshUtils.KillEdge(edge);
				}
				if (edge == anEdge)
				{
					break;
				}
				edge = lnext;
			}
			MeshUtils.Face next = fZap._next;
			(next._prev = fZap._prev)._next = next;
			fZap.Free();
		}

		public void MergeConvexFaces(int maxVertsPerFace)
		{
			MeshUtils.Face fHead = _fHead;
			MeshUtils.Face next = fHead._next;
			if (next == fHead)
			{
				return;
			}
			do
			{
				if (next._inside)
				{
					MeshUtils.Edge edge = next._anEdge;
					MeshUtils.Vertex org = edge._Org;
					while (true)
					{
						MeshUtils.Edge lnext = edge._Lnext;
						MeshUtils.Edge sym = edge._Sym;
						MeshUtils.Edge edge2;
						if (sym == null)
						{
							edge2 = lnext;
						}
						else
						{
							MeshUtils.Face lface = sym._Lface;
							if (lface != null && lface._inside)
							{
								MeshUtils.Edge anEdge = next._anEdge;
								MeshUtils.Edge edge3 = anEdge;
								int num = -1;
								while (true)
								{
									edge3 = edge3._Lnext;
									if (edge3 == anEdge)
									{
										break;
									}
									num++;
								}
								MeshUtils.Edge anEdge2 = lface._anEdge;
								MeshUtils.Edge lnext2 = anEdge2._Lnext;
								int num2;
								if (lnext2 == anEdge2)
								{
									num2 = num + 1;
								}
								else
								{
									int num3 = num + 1;
									while (true)
									{
										lnext2 = lnext2._Lnext;
										if (lnext2 == anEdge2)
										{
											break;
										}
										num3++;
									}
									num2 = num3 + 1;
								}
								if (num2 <= maxVertsPerFace)
								{
									MeshUtils.Edge sym2 = edge._Onext._Sym;
									if (Geom.VertCCW(sym2._Org, edge._Org, sym._Lnext._Lnext._Org))
									{
										MeshUtils.Edge sym3 = sym._Onext._Sym;
										if (Geom.VertCCW(sym3._Org, sym._Org, edge._Lnext._Lnext._Org))
										{
											lnext = sym._Lnext;
											Delete(sym);
											goto IL_0397;
										}
									}
								}
							}
							edge2 = edge._Lnext;
						}
						if (edge2._Org == org)
						{
							break;
						}
						IL_0397:
						if (lnext == null)
						{
							throw new global::System.NullReferenceException();
						}
						edge = lnext;
					}
					fHead = _fHead;
				}
				next = next._next;
			}
			while (next != fHead);
		}

		[global::System.Diagnostics.ConditionalAttribute("DEBUG")]
		public void Check()
		{
			MeshUtils.Face fHead = _fHead;
			for (MeshUtils.Face next = fHead._next; next != fHead; next = next._next)
			{
				MeshUtils.Edge anEdge = next._anEdge;
				MeshUtils.Edge edge = anEdge;
				do
				{
					edge = edge._Lnext;
				}
				while (edge != anEdge);
			}
			MeshUtils.Vertex vHead = _vHead;
			for (MeshUtils.Vertex next2 = vHead._next; next2 != vHead; next2 = next2._next)
			{
				MeshUtils.Edge anEdge2 = next2._anEdge;
				MeshUtils.Edge edge2 = anEdge2;
				do
				{
					edge2 = edge2._Onext;
				}
				while (edge2 != anEdge2);
			}
			MeshUtils.Edge eHead = _eHead;
			MeshUtils.Edge edge3 = eHead;
			do
			{
				edge3 = edge3._next;
			}
			while (edge3 != eHead);
		}
	}
}
