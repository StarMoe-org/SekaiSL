using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal static class MeshUtils
	{
		public abstract class Pooled<T> where T : Pooled<T>, new()
		{
			private static global::System.Collections.Generic.Stack<T> _stack;

			public abstract void Reset();

			public virtual void OnFree()
			{
			}

			public static T Create()
			{
				if (_stack != null)
				{
					if (_stack.Count < 1)
					{
						return new T();
					}
					return _stack.Pop();
				}
				return new T();
			}

			public void Free()
			{
				OnFree();
				Reset();
				if (_stack == null)
				{
					_stack = new global::System.Collections.Generic.Stack<T>();
				}
				global::System.Collections.Generic.Stack<T> stack = _stack;
				if (stack == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(this is T item))
				{
					throw new global::System.InvalidCastException();
				}
				stack.Push(item);
			}
		}

		public class Vertex : Pooled<Vertex>
		{
			internal Vertex _prev;

			internal Vertex _next;

			internal Edge _anEdge;

			internal Vec3 _coords;

			internal float _s;

			internal float _t;

			internal PQHandle _pqHandle;

			internal int _n;

			internal object _data;

			public override void Reset()
			{
				_next = null;
				_prev = null;
				_anEdge = null;
				Vec3 zero = Vec3.Zero;
				_data = null;
				_pqHandle._handle = 0;
				_n = 0;
				_coords = zero;
				_s = 0f;
				_t = 0f;
			}
		}

		public class Face : Pooled<Face>
		{
			internal Face _prev;

			internal Face _next;

			internal Edge _anEdge;

			internal Face _trail;

			internal int _n;

			internal bool _marked;

			internal bool _inside;

			internal int VertsCount
			{
				get
				{
					Edge anEdge = _anEdge;
					Edge edge = anEdge;
					int num = 0;
					while (true)
					{
						edge = edge._Lnext;
						if (edge == anEdge)
						{
							break;
						}
						num++;
					}
					return num + 1;
				}
			}

			public override void Reset()
			{
				_next = null;
				_prev = null;
				_anEdge = null;
				_trail = null;
				_n = 0;
				_marked = false;
				_inside = false;
			}
		}

		public struct EdgePair
		{
			internal Edge _e;

			internal Edge _eSym;

			public static EdgePair Create()
			{
				Edge edge = Pooled<Edge>.Create();
				edge._pair = new EdgePair
				{
					_e = edge
				};
				Edge edge2 = Pooled<Edge>.Create();
				edge2._pair = new EdgePair
				{
					_e = edge,
					_eSym = edge2
				};
				return new EdgePair
				{
					_e = edge,
					_eSym = edge2
				};
			}

			public void Reset()
			{
				this = default;
			}
		}

		public class Edge : Pooled<Edge>
		{
			internal EdgePair _pair;

			internal Edge _next;

			internal Edge _Sym;

			internal Edge _Onext;

			internal Edge _Lnext;

			internal Vertex _Org;

			internal Face _Lface;

			internal Tess.ActiveRegion _activeRegion;

			internal int _winding;

			internal Face _Rface
			{
				get
				{
					return _Sym._Lface;
				}
				set
				{
					_Sym._Lface = value;
				}
			}

			internal Vertex _Dst
			{
				get
				{
					return _Sym._Org;
				}
				set
				{
					_Sym._Org = value;
				}
			}

			internal Edge _Oprev
			{
				get
				{
					return _Sym._Lnext;
				}
				set
				{
					_Sym._Lnext = value;
				}
			}

			internal Edge _Lprev
			{
				get
				{
					return _Onext._Sym;
				}
				set
				{
					_Onext._Sym = value;
				}
			}

			internal Edge _Dprev
			{
				get
				{
					return _Lnext._Sym;
				}
				set
				{
					_Lnext._Sym = value;
				}
			}

			internal Edge _Rprev
			{
				get
				{
					return _Sym._Onext;
				}
				set
				{
					_Sym._Onext = value;
				}
			}

			internal Edge _Dnext
			{
				get
				{
					return _Sym._Onext._Sym;
				}
				set
				{
					_Sym._Onext._Sym = value;
				}
			}

			internal Edge _Rnext
			{
				get
				{
					return _Sym._Lnext._Sym;
				}
				set
				{
					_Sym._Lnext._Sym = value;
				}
			}

			internal static void EnsureFirst(ref Edge e)
			{
				Edge edge = e;
				if (edge == edge._pair._eSym)
				{
					e = edge._Sym;
				}
			}

			public override void Reset()
			{
				_pair = default;
				_Lnext = null;
				_Onext = null;
				_Sym = null;
				_next = null;
				_Org = null;
				_Lface = null;
				_activeRegion = null;
				_winding = 0;
			}
		}

		public const int Undef = -1;

		public static Edge MakeEdge(Edge eNext)
		{
			EdgePair edgePair = EdgePair.Create();
			Edge e = eNext;
			Edge.EnsureFirst(ref e);
			Edge next = e._Sym._next;
			edgePair._eSym._next = next;
			next._Sym._next = edgePair._e;
			edgePair._e._next = e;
			e._Sym._next = edgePair._eSym;
			edgePair._e._Sym = edgePair._eSym;
			edgePair._e._Onext = edgePair._e;
			edgePair._e._Lnext = edgePair._eSym;
			edgePair._e._Org = null;
			edgePair._e._Lface = null;
			edgePair._e._winding = 0;
			edgePair._e._activeRegion = null;
			edgePair._eSym._Sym = edgePair._e;
			edgePair._eSym._Onext = edgePair._eSym;
			edgePair._eSym._Lnext = edgePair._e;
			edgePair._eSym._Org = null;
			edgePair._eSym._Lface = null;
			edgePair._eSym._activeRegion = null;
			edgePair._eSym._winding = 0;
			return edgePair._e;
		}

		public static void Splice(Edge a, Edge b)
		{
			Edge onext = a._Onext;
			Edge onext2 = b._Onext;
			onext._Sym._Lnext = b;
			onext2._Sym._Lnext = a;
			a._Onext = onext2;
			b._Onext = onext;
		}

		public static void MakeVertex(Edge eOrig, Vertex vNext)
		{
			Vertex vertex = Pooled<Vertex>.Create();
			(vertex._prev = vNext._prev)._next = vertex;
			vertex._next = vNext;
			vNext._prev = vertex;
			vertex._anEdge = eOrig;
			Edge edge = eOrig;
			do
			{
				edge._Org = vertex;
				edge = edge._Onext;
			}
			while (edge != eOrig);
		}

		public static void MakeFace(Edge eOrig, Face fNext)
		{
			Face face = Pooled<Face>.Create();
			(face._prev = fNext._prev)._next = face;
			face._next = fNext;
			fNext._prev = face;
			face._anEdge = eOrig;
			face._trail = null;
			face._marked = false;
			face._inside = fNext._inside;
			Edge edge = eOrig;
			do
			{
				edge._Lface = face;
				edge = edge._Lnext;
			}
			while (edge != eOrig);
		}

		public static void KillEdge(Edge eDel)
		{
			Edge e = eDel;
			Edge.EnsureFirst(ref e);
			Edge sym = e._Sym;
			Edge next = e._next;
			(next._Sym._next = sym._next)._Sym._next = next;
			e.Free();
		}

		public static void KillVertex(Vertex vDel, Vertex newOrg)
		{
			Edge anEdge = vDel._anEdge;
			Edge edge = anEdge;
			do
			{
				edge._Org = newOrg;
				edge = edge._Onext;
			}
			while (edge != anEdge);
			Vertex next = vDel._next;
			(next._prev = vDel._prev)._next = next;
			vDel.Free();
		}

		public static void KillFace(Face fDel, Face newLFace)
		{
			Edge anEdge = fDel._anEdge;
			Edge edge = anEdge;
			do
			{
				edge._Lface = newLFace;
				edge = edge._Lnext;
			}
			while (edge != anEdge);
			Face next = fDel._next;
			(next._prev = fDel._prev)._next = next;
			fDel.Free();
		}

		public static float FaceArea(Face f)
		{
			Edge anEdge = f._anEdge;
			Edge edge = anEdge;
			float num = 0f;
			float s;
			float t;
			float s2;
			float t2;
			while (true)
			{
				Vertex org = edge._Org;
				Vertex org2 = edge._Sym._Org;
				s = org._s;
				t = org._t;
				s2 = org2._s;
				t2 = org2._t;
				edge = edge._Lnext;
				if (edge == anEdge)
				{
					break;
				}
				num += (s - s2) * (t + t2);
			}
			return num + (s - s2) * (t + t2);
		}
	}
}
