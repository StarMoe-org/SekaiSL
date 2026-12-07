using System;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal class Tess
	{
		internal class ActiveRegion
		{
			internal MeshUtils.Edge _eUp;

			internal Dict<ActiveRegion>.Node _nodeUp;

			internal int _windingNumber;

			internal bool _inside;

			internal bool _sentinel;

			internal bool _dirty;

			internal bool _fixUpperEdge;
		}

		private Mesh _mesh;

		private Vec3 _normal;

		private Vec3 _sUnit;

		private Vec3 _tUnit;

		private float _bminX;

		private float _bminY;

		private float _bmaxX;

		private float _bmaxY;

		private WindingRule _windingRule;

		private Dict<ActiveRegion> _dict;

		private PriorityQueue<MeshUtils.Vertex> _pq;

		private MeshUtils.Vertex _event;

		private CombineCallback _combineCallback;

		private ContourVertex[] _vertices;

		private int _vertexCount;

		private int[] _elements;

		private int _elementCount;

		public float SUnitX = 1f;

		public float SUnitY;

		public float SentinelCoord = 4E+30f;

		public bool NoEmptyPolygons;

		public bool UsePooling;

		public Vec3 Normal
		{
			get
			{
				return _normal;
			}
			set
			{
				_normal = value;
			}
		}

		public ContourVertex[] Vertices => _vertices;

		public int VertexCount => _vertexCount;

		public int[] Elements => _elements;

		public int ElementCount => _elementCount;

		private ActiveRegion RegionBelow(ActiveRegion reg)
		{
			return reg._nodeUp._prev._key;
		}

		private ActiveRegion RegionAbove(ActiveRegion reg)
		{
			return reg._nodeUp._next._key;
		}

		private bool EdgeLeq(ActiveRegion reg1, ActiveRegion reg2)
		{
			MeshUtils.Edge eUp = reg1._eUp;
			MeshUtils.Edge sym = eUp._Sym;
			MeshUtils.Edge eUp2 = reg2._eUp;
			MeshUtils.Edge sym2 = eUp2._Sym;
			MeshUtils.Vertex org = sym._Org;
			MeshUtils.Vertex vertex = _event;
			MeshUtils.Vertex org2 = sym2._Org;
			if (org != vertex)
			{
				MeshUtils.Vertex org3 = eUp._Org;
				return !((org2 != vertex) ? (!(Geom.EdgeEval(org, vertex, org3) >= Geom.EdgeEval(eUp2._Sym._Org, _event, eUp2._Org))) : (!(Geom.EdgeSign(org, vertex, org3) >= 0f)));
			}
			if (org2 == vertex)
			{
				if (Geom.VertLeq(eUp._Org, eUp2._Org))
				{
					return Geom.EdgeSign(eUp2._Sym._Org, eUp._Org, eUp2._Org) <= 0f;
				}
				return Geom.EdgeSign(eUp._Sym._Org, eUp2._Org, eUp._Org) >= 0f;
			}
			return Geom.EdgeSign(org2, vertex, eUp2._Org) <= 0f;
		}

		private void DeleteRegion(ActiveRegion reg)
		{
			reg._eUp._activeRegion = null;
			_dict.Remove(reg._nodeUp);
		}

		private void FixUpperEdge(ActiveRegion reg, MeshUtils.Edge newEdge)
		{
			_mesh.Delete(reg._eUp);
			reg._fixUpperEdge = false;
			reg._eUp = newEdge;
			newEdge._activeRegion = reg;
		}

		private ActiveRegion TopLeftRegion(ActiveRegion reg)
		{
			MeshUtils.Vertex org = reg._eUp._Org;
			ActiveRegion activeRegion = reg;
			do
			{
				activeRegion = RegionAbove(activeRegion);
			}
			while (activeRegion._eUp._Org == org);
			if (activeRegion._fixUpperEdge)
			{
				Mesh mesh = _mesh;
				MeshUtils.Edge eUp = RegionBelow(activeRegion)._eUp;
				FixUpperEdge(activeRegion, mesh.Connect(eUp._Sym, activeRegion._eUp._Lnext));
				return RegionAbove(activeRegion);
			}
			return activeRegion;
		}

		private ActiveRegion TopRightRegion(ActiveRegion reg)
		{
			MeshUtils.Vertex org = reg._eUp._Sym._Org;
			ActiveRegion activeRegion = reg;
			do
			{
				activeRegion = RegionAbove(activeRegion);
			}
			while (activeRegion._eUp._Sym._Org == org);
			return activeRegion;
		}

		private ActiveRegion AddRegionBelow(ActiveRegion regAbove, MeshUtils.Edge eNewUp)
		{
			ActiveRegion activeRegion = new ActiveRegion();
			activeRegion._eUp = eNewUp;
			activeRegion._nodeUp = _dict.InsertBefore(regAbove._nodeUp, activeRegion);
			activeRegion._fixUpperEdge = false;
			activeRegion._sentinel = false;
			activeRegion._dirty = false;
			eNewUp._activeRegion = activeRegion;
			return activeRegion;
		}

		private void ComputeWinding(ActiveRegion reg)
		{
			ActiveRegion activeRegion = RegionAbove(reg);
			MeshUtils.Edge eUp = reg._eUp;
			int windingNumber = activeRegion._windingNumber;
			int winding = eUp._winding;
			reg._windingNumber = winding + windingNumber;
			reg._inside = Geom.IsWindingInside(_windingRule, winding + windingNumber);
		}

		private void FinishRegion(ActiveRegion reg)
		{
			MeshUtils.Edge eUp = reg._eUp;
			MeshUtils.Face lface = eUp._Lface;
			bool inside = reg._inside;
			lface._anEdge = eUp;
			lface._inside = inside;
			DeleteRegion(reg);
		}

		private MeshUtils.Edge FinishLeftRegions(ActiveRegion regFirst, ActiveRegion regLast)
		{
			MeshUtils.Edge eUp = regFirst._eUp;
			if (regFirst != regLast)
			{
				ActiveRegion activeRegion = regFirst;
				while (true)
				{
					activeRegion._fixUpperEdge = false;
					ActiveRegion activeRegion2 = RegionBelow(activeRegion);
					MeshUtils.Edge edge = activeRegion2._eUp;
					if (edge._Org != eUp._Org)
					{
						if (!activeRegion2._fixUpperEdge)
						{
							FinishRegion(activeRegion);
							break;
						}
						MeshUtils.Edge onext = eUp._Onext;
						edge = _mesh.Connect(onext._Sym, edge._Sym);
						FixUpperEdge(activeRegion2, edge);
					}
					if (eUp._Onext != edge)
					{
						MeshUtils.Edge sym = edge._Sym;
						_mesh.Splice(sym._Lnext, edge);
						_mesh.Splice(eUp, edge);
					}
					FinishRegion(activeRegion);
					eUp = activeRegion2._eUp;
					if (activeRegion2 == regLast)
					{
						break;
					}
					activeRegion = activeRegion2;
				}
			}
			return eUp;
		}

		private void AddRightEdges(ActiveRegion regUp, MeshUtils.Edge eFirst, MeshUtils.Edge eLast, MeshUtils.Edge eTopLeft, bool cleanUp)
		{
			MeshUtils.Edge edge = eFirst;
			do
			{
				ActiveRegion activeRegion = AddRegionBelow(regUp, edge._Sym);
				edge = edge._Onext;
			}
			while (edge != eLast);
			MeshUtils.Edge edge2 = ((eTopLeft == null) ? RegionBelow(regUp)._eUp._Sym._Onext : eTopLeft);
			ActiveRegion activeRegion2 = RegionBelow(regUp);
			MeshUtils.Edge eUp = activeRegion2._eUp;
			ActiveRegion activeRegion3 = regUp;
			bool flag = true;
			while (true)
			{
				MeshUtils.Edge sym = eUp._Sym;
				if (sym._Org != edge2._Org)
				{
					break;
				}
				if (sym._Onext != edge2)
				{
					MeshUtils.Edge sym2 = sym._Sym;
					_mesh.Splice(sym2._Lnext, sym);
					MeshUtils.Edge sym3 = edge2._Sym;
					_mesh.Splice(sym3._Lnext, sym);
				}
				int windingNumber = activeRegion3._windingNumber;
				int winding = sym._winding;
				activeRegion2._windingNumber = windingNumber - winding;
				activeRegion2._inside = Geom.IsWindingInside(_windingRule, windingNumber - winding);
				activeRegion3._dirty = true;
				if (!flag && CheckForRightSplice(activeRegion3))
				{
					Geom.AddWinding(sym, edge2);
					DeleteRegion(activeRegion3);
					_mesh.Delete(edge2);
				}
				ActiveRegion activeRegion4 = RegionBelow(activeRegion2);
				eUp = activeRegion4._eUp;
				edge2 = sym;
				activeRegion3 = activeRegion2;
				activeRegion2 = activeRegion4;
				flag = false;
			}
			activeRegion3._dirty = true;
			if (cleanUp)
			{
				WalkDirtyRegions(activeRegion3);
			}
		}

		private void SpliceMergeVertices(MeshUtils.Edge e1, MeshUtils.Edge e2)
		{
			_mesh.Splice(e1, e2);
		}

		private void VertexWeights(MeshUtils.Vertex isect, MeshUtils.Vertex org, MeshUtils.Vertex dst, out float w0, out float w1)
		{
			float num = Geom.VertL1dist(org, isect);
			float num2 = Geom.VertL1dist(dst, isect);
			w0 = num2 / (num + num2) * 0.5f;
			w1 = num / (num + num2) * 0.5f;
			float num3 = w0;
			float x = org._coords.X;
			float x2 = dst._coords.X;
			float x3 = isect._coords.X;
			float y = isect._coords.Y;
			isect._coords.X = x3 + (num3 * x + num / (num + num2) * 0.5f * x2);
			float num4 = w0;
			float y2 = org._coords.Y;
			float num5 = w1;
			float y3 = dst._coords.Y;
			isect._coords.Y = y + (num4 * y2 + num5 * y3);
			float num6 = w0;
			float z = org._coords.Z;
			float num7 = w1;
			float z2 = dst._coords.Z;
			float z3 = isect._coords.Z;
			isect._coords.Z = z3 + (num6 * z + num7 * z2);
		}

		private void GetIntersectData(MeshUtils.Vertex isect, MeshUtils.Vertex orgUp, MeshUtils.Vertex dstUp, MeshUtils.Vertex orgLo, MeshUtils.Vertex dstLo)
		{
			isect._coords = Vec3.Zero;
			VertexWeights(isect, orgUp, dstUp, out var w, out var w2);
			VertexWeights(isect, orgLo, dstLo, out var w3, out var w4);
			CombineCallback combineCallback = _combineCallback;
			if (combineCallback != null)
			{
				Vec3 coords = isect._coords;
				object[] data = new object[4] { orgUp._data, dstUp._data, orgLo._data, dstLo._data };
				float[] array = new float[4];
				int num = array.Length;
				array[0] = w;
				array[1] = w2;
				array[2] = w3;
				array[3] = w4;
				isect._data = combineCallback(coords, data, array);
			}
		}

		private bool CheckForRightSplice(ActiveRegion regUp)
		{
			ActiveRegion activeRegion = RegionBelow(regUp);
			MeshUtils.Edge eUp = regUp._eUp;
			MeshUtils.Edge eUp2 = activeRegion._eUp;
			if (Geom.VertLeq(eUp._Org, eUp2._Org))
			{
				if (!(Geom.EdgeSign(eUp2._Sym._Org, eUp._Org, eUp2._Org) > 0f))
				{
					if (Geom.VertEq(eUp._Org, eUp2._Org))
					{
						MeshUtils.Vertex org = eUp._Org;
						if (org != eUp2._Org)
						{
							_pq.Remove(org._pqHandle);
							goto IL_02ea;
						}
						return true;
					}
					MeshUtils.Edge edge = _mesh.SplitEdge(eUp2._Sym);
					MeshUtils.Edge sym = eUp2._Sym;
					_mesh.Splice(eUp, sym._Lnext);
					activeRegion._dirty = true;
					regUp._dirty = true;
					return true;
				}
			}
			else if (!(Geom.EdgeSign(eUp._Sym._Org, eUp2._Org, eUp._Org) < 0f))
			{
				ActiveRegion activeRegion2 = RegionAbove(regUp);
				regUp._dirty = true;
				activeRegion2._dirty = true;
				MeshUtils.Edge edge2 = _mesh.SplitEdge(eUp._Sym);
				goto IL_02ea;
			}
			return false;
			IL_02ea:
			MeshUtils.Edge sym2 = eUp2._Sym;
			_mesh.Splice(sym2._Lnext, eUp);
			return true;
		}

		private bool CheckForLeftSplice(ActiveRegion regUp)
		{
			ActiveRegion activeRegion = RegionBelow(regUp);
			MeshUtils.Edge eUp = regUp._eUp;
			MeshUtils.Edge sym = eUp._Sym;
			MeshUtils.Edge eUp2 = activeRegion._eUp;
			if (Geom.VertLeq(sym._Org, eUp2._Sym._Org))
			{
				MeshUtils.Edge sym2 = eUp._Sym;
				if (!(Geom.EdgeSign(sym2._Org, eUp2._Sym._Org, eUp._Org) < 0f))
				{
					ActiveRegion activeRegion2 = RegionAbove(regUp);
					regUp._dirty = true;
					activeRegion2._dirty = true;
					MeshUtils.Edge edge = _mesh.SplitEdge(eUp);
					_mesh.Splice(eUp2._Sym, edge);
					edge._Lface._inside = regUp._inside;
					return true;
				}
			}
			else
			{
				MeshUtils.Edge sym3 = eUp2._Sym;
				if (!(Geom.EdgeSign(sym3._Org, eUp._Sym._Org, eUp2._Org) > 0f))
				{
					activeRegion._dirty = true;
					regUp._dirty = true;
					MeshUtils.Edge edge2 = _mesh.SplitEdge(eUp2);
					_mesh.Splice(eUp._Lnext, eUp2._Sym);
					edge2._Sym._Lface._inside = regUp._inside;
					return true;
				}
			}
			return false;
		}

		private bool CheckForIntersect(ActiveRegion regUp)
		{
			ActiveRegion activeRegion = RegionBelow(regUp);
			MeshUtils.Edge eUp = regUp._eUp;
			MeshUtils.Edge eUp2 = activeRegion._eUp;
			MeshUtils.Edge sym = eUp._Sym;
			if (sym == null)
			{
				throw new global::System.NullReferenceException();
			}
			MeshUtils.Edge sym2 = eUp2._Sym;
			if (sym2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			MeshUtils.Vertex org = eUp._Org;
			MeshUtils.Vertex org2 = eUp2._Org;
			if (org != org2)
			{
				MeshUtils.Vertex org3 = sym._Org;
				MeshUtils.Vertex org4 = sym2._Org;
				if (global::System.Math.Min(org._t, org3._t) > global::System.Math.Max(org2._t, org4._t))
				{
					return false;
				}
				if (Geom.VertLeq(org, org2))
				{
					if (Geom.EdgeSign(org4, org, org2) > 0f)
					{
						return false;
					}
				}
				else if (Geom.EdgeSign(org3, org2, org) < 0f)
				{
					return false;
				}
				MeshUtils.Vertex vertex = MeshUtils.Pooled<MeshUtils.Vertex>.Create();
				Geom.EdgeIntersect(org3, org, org4, org2, vertex);
				if (Geom.VertLeq(vertex, _event))
				{
					MeshUtils.Vertex vertex2 = _event;
					float s = vertex2._s;
					float t = vertex2._t;
					vertex._s = s;
					vertex._t = t;
				}
				bool flag = Geom.VertLeq(org, org2);
				if (Geom.VertLeq((!flag) ? org2 : org, vertex))
				{
					if (vertex == null)
					{
						throw new global::System.NullReferenceException();
					}
					long num = (long)((!flag) ? ((uint)global::System.BitConverter.SingleToInt32Bits(org2._s) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(org2._t) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(org._s) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(org._t) << 32)));
					vertex._s = global::System.BitConverter.Int32BitsToSingle((int)(num & 0xFFFFFFFFL));
					vertex._t = global::System.BitConverter.Int32BitsToSingle((int)((ulong)num >> 32));
				}
				bool flag2;
				if (!Geom.VertEq(vertex, org))
				{
					if (Geom.VertEq(vertex, org2))
					{
						flag2 = CheckForRightSplice(regUp);
						return false;
					}
					if ((!Geom.VertEq(org3, _event) && Geom.EdgeSign(org3, _event, vertex) >= 0f) || (!Geom.VertEq(org4, _event) && Geom.EdgeSign(org4, _event, vertex) <= 0f))
					{
						MeshUtils.Vertex vertex3 = _event;
						ActiveRegion activeRegion3;
						if (org4 != vertex3)
						{
							if (org3 != vertex3)
							{
								MeshUtils.Vertex vertex4;
								if (!(Geom.EdgeSign(org3, vertex3, vertex) >= 0f))
								{
									vertex4 = _event;
								}
								else
								{
									ActiveRegion activeRegion2 = RegionAbove(regUp);
									regUp._dirty = true;
									activeRegion2._dirty = true;
									MeshUtils.Edge edge = _mesh.SplitEdge(eUp._Sym);
									vertex4 = _event;
									MeshUtils.Vertex org5 = eUp._Org;
									float s2 = vertex4._s;
									float t2 = vertex4._t;
									org5._s = s2;
									org5._t = t2;
								}
								if (!(Geom.EdgeSign(org4, vertex4, vertex) <= 0f))
								{
									return false;
								}
								activeRegion._dirty = true;
								regUp._dirty = true;
								MeshUtils.Edge edge2 = _mesh.SplitEdge(eUp2._Sym);
								MeshUtils.Vertex vertex5 = _event;
								MeshUtils.Vertex org6 = eUp2._Org;
								float s3 = vertex5._s;
								float t3 = vertex5._t;
								org6._s = s3;
								org6._t = t3;
								return false;
							}
							MeshUtils.Edge edge3 = _mesh.SplitEdge(eUp2._Sym);
							MeshUtils.Edge sym3 = eUp2._Sym;
							_mesh.Splice(eUp._Lnext, sym3._Lnext);
							activeRegion3 = TopRightRegion(regUp);
							MeshUtils.Edge sym4 = RegionBelow(activeRegion3)._eUp._Sym;
							MeshUtils.Edge lnext = eUp2._Sym._Lnext;
							MeshUtils.Edge onext = sym4._Onext;
							regUp._eUp = lnext;
							MeshUtils.Edge edge4 = FinishLeftRegions(regUp, null);
							AddRightEdges(activeRegion3, edge4._Onext, eUp._Sym._Onext, onext, true);
							return true;
						}
						MeshUtils.Edge edge5 = _mesh.SplitEdge(eUp._Sym);
						_mesh.Splice(eUp2._Sym, eUp);
						activeRegion3 = TopLeftRegion(regUp);
						MeshUtils.Edge eUp3 = RegionBelow(activeRegion3)._eUp;
						MeshUtils.Edge edge6 = FinishLeftRegions(RegionBelow(activeRegion3), activeRegion);
						AddRightEdges(activeRegion3, eUp3._Sym._Lnext, eUp3, eUp3, cleanUp: true);
						return true;
					}
					MeshUtils.Edge edge7 = _mesh.SplitEdge(eUp._Sym);
					MeshUtils.Edge edge8 = _mesh.SplitEdge(eUp2._Sym);
					MeshUtils.Edge sym5 = eUp2._Sym;
					_mesh.Splice(sym5._Lnext, eUp);
					MeshUtils.Vertex org7 = eUp._Org;
					float s4 = vertex._s;
					float t4 = vertex._t;
					org7._s = s4;
					org7._t = t4;
					org7._pqHandle = _pq.Insert(org7);
					PQHandle pqHandle = eUp._Org._pqHandle;
					int invalid = PQHandle.Invalid;
					if (pqHandle._handle != invalid)
					{
						GetIntersectData(eUp._Org, org, org3, org2, org4);
						ActiveRegion activeRegion4 = RegionAbove(regUp);
						activeRegion._dirty = true;
						regUp._dirty = true;
						activeRegion4._dirty = true;
						return false;
					}
					throw new global::System.InvalidOperationException("PQHandle should not be invalid");
				}
				flag2 = CheckForRightSplice(regUp);
				return false;
			}
			return false;
		}

		private void WalkDirtyRegions(ActiveRegion regUp)
		{
			ActiveRegion activeRegion = RegionBelow(regUp);
			bool dirty = activeRegion._dirty;
			ActiveRegion activeRegion2 = regUp;
			while (true)
			{
				ActiveRegion activeRegion3;
				MeshUtils.Edge eUp;
				MeshUtils.Edge eUp2;
				if (dirty)
				{
					activeRegion3 = RegionBelow(activeRegion);
				}
				else
				{
					if (!activeRegion2._dirty)
					{
						ActiveRegion activeRegion4 = RegionAbove(activeRegion2);
						if (activeRegion4 == null || !activeRegion4._dirty)
						{
							break;
						}
						activeRegion = activeRegion2;
						activeRegion2 = activeRegion4;
					}
					eUp = activeRegion2._eUp;
					activeRegion2._dirty = false;
					MeshUtils.Edge sym = eUp._Sym;
					eUp2 = activeRegion._eUp;
					MeshUtils.Edge sym2 = eUp2._Sym;
					if (sym._Org != sym2._Org && CheckForLeftSplice(activeRegion2))
					{
						if (activeRegion._fixUpperEdge)
						{
							DeleteRegion(activeRegion);
							_mesh.Delete(eUp2);
							activeRegion = RegionBelow(activeRegion2);
							eUp2 = activeRegion._eUp;
						}
						else if (activeRegion2._fixUpperEdge)
						{
							DeleteRegion(activeRegion2);
							_mesh.Delete(eUp);
							activeRegion2 = RegionAbove(activeRegion);
							eUp = activeRegion2._eUp;
						}
					}
					if (eUp._Org != eUp2._Org)
					{
						MeshUtils.Edge sym3 = eUp._Sym;
						MeshUtils.Edge sym4 = eUp2._Sym;
						MeshUtils.Vertex org = sym3._Org;
						MeshUtils.Vertex org2 = sym4._Org;
						if (org != org2 && !activeRegion2._fixUpperEdge && !activeRegion._fixUpperEdge)
						{
							MeshUtils.Vertex vertex = _event;
							if (org == vertex || org2 == vertex)
							{
								if (CheckForIntersect(activeRegion2))
								{
									break;
								}
								goto IL_03e8;
							}
						}
						bool flag = CheckForRightSplice(activeRegion2);
					}
					goto IL_03e8;
				}
				IL_04f7:
				dirty = activeRegion3._dirty;
				activeRegion2 = activeRegion;
				activeRegion = activeRegion3;
				continue;
				IL_03e8:
				if (eUp._Org != eUp2._Org)
				{
					activeRegion3 = activeRegion;
					activeRegion = activeRegion2;
				}
				else
				{
					MeshUtils.Edge sym5 = eUp._Sym;
					MeshUtils.Edge sym6 = eUp2._Sym;
					if (sym5._Org != sym6._Org)
					{
						activeRegion3 = activeRegion;
						activeRegion = activeRegion2;
					}
					else
					{
						Geom.AddWinding(eUp2, eUp);
						DeleteRegion(activeRegion2);
						_mesh.Delete(eUp);
						ActiveRegion activeRegion5 = RegionAbove(activeRegion);
						activeRegion3 = activeRegion;
						activeRegion = activeRegion5;
					}
				}
				goto IL_04f7;
			}
		}

		private void ConnectRightVertex(ActiveRegion regUp, MeshUtils.Edge eBottomLeft)
		{
			MeshUtils.Edge edge = eBottomLeft._Onext;
			ActiveRegion activeRegion = RegionBelow(regUp);
			MeshUtils.Edge edge2 = regUp._eUp;
			MeshUtils.Edge sym = edge2._Sym;
			MeshUtils.Edge eUp = activeRegion._eUp;
			MeshUtils.Edge sym2 = eUp._Sym;
			if (sym._Org != sym2._Org)
			{
				bool flag = CheckForIntersect(regUp);
			}
			bool flag2 = Geom.VertEq(edge2._Org, _event);
			ActiveRegion activeRegion2;
			if (!flag2)
			{
				activeRegion2 = regUp;
			}
			else
			{
				MeshUtils.Edge sym3 = edge._Sym;
				_mesh.Splice(sym3._Lnext, edge2);
				activeRegion2 = TopLeftRegion(regUp);
				edge = RegionBelow(activeRegion2)._eUp;
				MeshUtils.Edge edge3 = FinishLeftRegions(RegionBelow(activeRegion2), activeRegion);
			}
			if (Geom.VertEq(eUp._Org, _event))
			{
				MeshUtils.Edge sym4 = eUp._Sym;
				_mesh.Splice(eBottomLeft, sym4._Lnext);
				AddRightEdges(activeRegion2, FinishLeftRegions(activeRegion, null)._Onext, edge, edge, cleanUp: true);
				return;
			}
			if (flag2)
			{
				AddRightEdges(activeRegion2, eBottomLeft._Onext, edge, edge, cleanUp: true);
				return;
			}
			if (Geom.VertLeq(eUp._Org, edge2._Org))
			{
				edge2 = eUp._Sym._Lnext;
			}
			MeshUtils.Edge onext = eBottomLeft._Onext;
			MeshUtils.Edge edge4 = _mesh.Connect(onext._Sym, edge2);
			MeshUtils.Edge onext2 = edge4._Onext;
			AddRightEdges(activeRegion2, edge4, onext2, onext2, cleanUp: false);
			edge4._Sym._activeRegion._fixUpperEdge = true;
			WalkDirtyRegions(activeRegion2);
		}

		private void ConnectLeftDegenerate(ActiveRegion regUp, MeshUtils.Vertex vEvent)
		{
			MeshUtils.Edge eUp = regUp._eUp;
			if (!Geom.VertEq(eUp._Org, vEvent))
			{
				if (Geom.VertEq(eUp._Sym._Org, vEvent))
				{
					throw new global::System.InvalidOperationException("Vertices should have been merged before");
				}
				MeshUtils.Edge edge = _mesh.SplitEdge(eUp._Sym);
				if (regUp._fixUpperEdge)
				{
					_mesh.Delete(eUp._Onext);
					regUp._fixUpperEdge = false;
				}
				_mesh.Splice(vEvent._anEdge, eUp);
				SweepEvent(vEvent);
				return;
			}
			throw new global::System.InvalidOperationException("Vertices should have been merged before");
		}

		private void ConnectLeftVertex(MeshUtils.Vertex vEvent)
		{
			ActiveRegion activeRegion = new ActiveRegion();
			activeRegion._eUp = vEvent._anEdge._Sym;
			ActiveRegion key = _dict.Find(activeRegion)._key;
			ActiveRegion activeRegion2 = RegionBelow(key);
			if (activeRegion2 == null)
			{
				return;
			}
			MeshUtils.Edge eUp = key._eUp;
			MeshUtils.Edge sym = eUp._Sym;
			MeshUtils.Edge eUp2 = activeRegion2._eUp;
			if (Geom.EdgeSign(sym._Org, vEvent, eUp._Org) == 0f)
			{
				ConnectLeftDegenerate(key, vEvent);
				return;
			}
			MeshUtils.Edge sym2 = eUp2._Sym;
			bool flag = Geom.VertLeq(sym2._Org, eUp._Sym._Org);
			if (!key._inside && !((!flag) ? activeRegion2._fixUpperEdge : key._fixUpperEdge))
			{
				MeshUtils.Edge anEdge = vEvent._anEdge;
				AddRightEdges(key, anEdge, anEdge, null, cleanUp: true);
				return;
			}
			Mesh mesh = _mesh;
			MeshUtils.Edge edge;
			if (((!flag) ? activeRegion2 : key) != key)
			{
				edge = mesh.Connect(eUp2._Dnext, vEvent._anEdge)._Sym;
			}
			else
			{
				MeshUtils.Edge anEdge2 = vEvent._anEdge;
				edge = mesh.Connect(anEdge2._Sym, eUp._Lnext);
			}
			if ((!flag) ? activeRegion2._fixUpperEdge : key._fixUpperEdge)
			{
				FixUpperEdge((!flag) ? activeRegion2 : key, edge);
			}
			else
			{
				ComputeWinding(AddRegionBelow(key, edge));
			}
			SweepEvent(vEvent);
		}

		private void SweepEvent(MeshUtils.Vertex vEvent)
		{
			_event = vEvent;
			MeshUtils.Edge anEdge = vEvent._anEdge;
			MeshUtils.Edge edge = anEdge;
			ActiveRegion activeRegion;
			while (true)
			{
				activeRegion = edge._activeRegion;
				if (activeRegion != null)
				{
					break;
				}
				edge = edge._Onext;
				if (edge != anEdge)
				{
					continue;
				}
				ConnectLeftVertex(vEvent);
				return;
			}
			ActiveRegion activeRegion2 = TopLeftRegion(activeRegion);
			ActiveRegion activeRegion3 = RegionBelow(activeRegion2);
			MeshUtils.Edge eUp = activeRegion3._eUp;
			MeshUtils.Edge edge2 = FinishLeftRegions(activeRegion3, null);
			MeshUtils.Edge onext = edge2._Onext;
			if (onext != eUp)
			{
				AddRightEdges(activeRegion2, onext, eUp, eUp, cleanUp: true);
			}
			else
			{
				ConnectRightVertex(activeRegion2, edge2);
			}
		}

		private void AddSentinel(float smin, float smax, float t)
		{
			MeshUtils.Edge edge = _mesh.MakeEdge();
			MeshUtils.Vertex org = edge._Org;
			org._s = smax;
			org._t = t;
			MeshUtils.Vertex org2 = edge._Sym._Org;
			org2._s = smin;
			org2._t = t;
			_event = org2;
			ActiveRegion activeRegion = new ActiveRegion();
			activeRegion._eUp = edge;
			activeRegion._windingNumber = 0;
			activeRegion._inside = false;
			activeRegion._fixUpperEdge = false;
			activeRegion._sentinel = true;
			activeRegion._dirty = false;
			activeRegion._nodeUp = _dict.Insert(activeRegion);
		}

		private void InitEdgeDict()
		{
			_dict = new Dict<ActiveRegion>(EdgeLeq);
			float sentinelCoord = SentinelCoord;
			AddSentinel(-sentinelCoord, sentinelCoord, -sentinelCoord);
			float sentinelCoord2 = SentinelCoord;
			AddSentinel(-sentinelCoord2, sentinelCoord2, sentinelCoord2);
		}

		private void DoneEdgeDict()
		{
			Dict<ActiveRegion> dict = _dict;
			while (true)
			{
				ActiveRegion key = dict.Min()._key;
				if (key == null)
				{
					break;
				}
				DeleteRegion(key);
				dict = _dict;
			}
			_dict = null;
		}

		private void RemoveDegenerateEdges()
		{
			MeshUtils.Edge eHead = _mesh._eHead;
			MeshUtils.Edge edge = eHead._next;
			if (edge == eHead)
			{
				return;
			}
			while (true)
			{
				MeshUtils.Edge sym = edge._Sym;
				MeshUtils.Edge edge2 = edge._Lnext;
				MeshUtils.Vertex org = edge._Org;
				MeshUtils.Vertex org2 = sym._Org;
				MeshUtils.Edge next = edge._next;
				MeshUtils.Edge edge3;
				if (Geom.VertEq(org, org2) && edge._Lnext._Lnext != edge)
				{
					_mesh.Splice(edge2, edge);
					_mesh.Delete(edge);
					edge3 = edge2._Lnext;
				}
				else
				{
					edge3 = edge2;
					edge2 = edge;
				}
				MeshUtils.Edge lnext = edge3._Lnext;
				if (lnext == edge2)
				{
					if (edge3 != edge2)
					{
						if (edge3 == next || edge3 == next._Sym)
						{
							next = next._next;
						}
						_mesh.Delete(edge3);
					}
					if (edge2 == next || lnext == next._Sym)
					{
						next = next._next;
					}
					_mesh.Delete(edge2);
				}
				if (next == eHead)
				{
					break;
				}
				edge = next;
			}
		}

		private void InitPriorityQ()
		{
			MeshUtils.Vertex vHead = _mesh._vHead;
			MeshUtils.Vertex vertex = vHead;
			int num = 8;
			while (true)
			{
				vertex = vertex._next;
				if (vertex == vHead)
				{
					break;
				}
				if (vertex == null)
				{
					throw new global::System.NullReferenceException();
				}
				num++;
			}
			_pq = new PriorityQueue<MeshUtils.Vertex>(num, Geom.VertLeq);
			MeshUtils.Vertex vHead2 = _mesh._vHead;
			MeshUtils.Vertex vertex2 = vHead2;
			PriorityQueue<MeshUtils.Vertex> pq;
			while (true)
			{
				pq = _pq;
				vertex2 = vertex2._next;
				if (vertex2 == vHead2)
				{
					break;
				}
				PQHandle pQHandle = (vertex2._pqHandle = pq.Insert(vertex2));
				if (PQHandle.Invalid != pQHandle._handle)
				{
					continue;
				}
				throw new global::System.InvalidOperationException("PQHandle should not be invalid");
			}
			pq.Init();
		}

		private void DonePriorityQ()
		{
			_pq = null;
		}

		private void RemoveDegenerateFaces()
		{
			Mesh mesh = _mesh;
			MeshUtils.Face next = mesh._fHead._next;
			while (next != mesh._fHead)
			{
				MeshUtils.Edge anEdge = next._anEdge;
				MeshUtils.Edge lnext = anEdge._Lnext._Lnext;
				next = next._next;
				if (lnext == anEdge)
				{
					Geom.AddWinding(anEdge._Onext, anEdge);
					_mesh.Delete(anEdge);
					mesh = _mesh;
				}
			}
		}

		protected void ComputeInterior()
		{
			RemoveDegenerateEdges();
			InitPriorityQ();
			RemoveDegenerateFaces();
			InitEdgeDict();
			PriorityQueue<MeshUtils.Vertex> pq = _pq;
			while (true)
			{
				MeshUtils.Vertex vertex = pq.ExtractMin();
				if (vertex == null)
				{
					break;
				}
				while (true)
				{
					MeshUtils.Vertex vertex2 = _pq.Minimum();
					if (vertex2 == null || vertex2._s != vertex._s || vertex2._t != vertex._t)
					{
						break;
					}
					MeshUtils.Vertex vertex3 = _pq.ExtractMin();
					if (_mesh == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::System.Runtime.CompilerServices.Unsafe.As<Mesh>(vertex3).Splice(vertex._anEdge, vertex3._anEdge);
				}
				SweepEvent(vertex);
				pq = _pq;
			}
			DoneEdgeDict();
			_pq = null;
			RemoveDegenerateFaces();
		}

		public Tess()
		{
			_normal = Vec3.Zero;
			_mesh = null;
			_bmaxX = 0f;
			_bmaxY = 0f;
			_bminX = 0f;
			_bminY = 0f;
			_windingRule = WindingRule.EvenOdd;
			_vertices = null;
			_elements = null;
			_vertexCount = 0;
			_elementCount = 0;
		}

		private void ComputeNormal(ref Vec3 norm)
		{
			MeshUtils.Vertex next = _mesh._vHead._next;
			float[] array = new float[3];
			int num = array.Length;
			array[0] = next._coords.X;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = next._coords.Y;
			array[2] = next._coords.Z;
			MeshUtils.Vertex[] array2 = new MeshUtils.Vertex[3] { next, next, next };
			float[] array3 = new float[3];
			int num2 = array3.Length;
			array3[0] = next._coords.X;
			if (num2 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[1] = next._coords.Y;
			array3[2] = next._coords.Z;
			MeshUtils.Vertex[] array4 = new MeshUtils.Vertex[3] { next, next, next };
			Mesh mesh = _mesh;
			while (next != mesh._vHead)
			{
				int num3 = array.Length;
				float x = next._coords.X;
				if (x < array[0])
				{
					array[0] = x;
					array2[0] = next;
					num3 = array.Length;
				}
				if (1u >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y = next._coords.Y;
				if (y < array[1])
				{
					array[1] = y;
					array2[1] = next;
					num3 = array.Length;
				}
				if (2u >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float z = next._coords.Z;
				if (z < array[2])
				{
					array[2] = z;
					array2[2] = next;
				}
				int num4 = array3.Length;
				if (num4 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x2 = next._coords.X;
				if (x2 > array3[0])
				{
					array3[0] = x2;
					array4[0] = next;
					num4 = array3.Length;
				}
				if (1u >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y2 = next._coords.Y;
				if (y2 > array3[1])
				{
					array3[1] = y2;
					array4[1] = next;
					num4 = array3.Length;
				}
				if (2u >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float z2 = next._coords.Z;
				if (z2 > array3[2])
				{
					array3[2] = z2;
					array4[2] = next;
				}
				next = next._next;
				mesh = _mesh;
			}
			int num5 = array3.Length;
			if (1u >= (uint)num5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num6 = array.Length;
			if (1u >= (uint)num6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float num7 = array3[0];
			float num8 = array3[1];
			float num9 = array[0];
			float num10 = array[1];
			if ((uint)(((num8 - num10 > num7 - num9) ? 1 : 0) & 1) >= (uint)num5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(((num8 - num10 > num7 - num9) ? 1 : 0) & 1) >= (uint)num6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float num11 = array3[2];
			float num12 = array[2];
			float num13 = array3[(uint)(((num8 - num10 > num7 - num9) ? 1 : 0) & 1)];
			float num14 = array[(uint)(((num8 - num10 > num7 - num9) ? 1 : 0) & 1)];
			if ((uint)((!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2) >= (uint)num6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)((!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2) >= (uint)num5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (!(array[(!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2] >= array3[(!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2]))
			{
				int num15 = array2.Length;
				if ((uint)((!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2) >= (uint)num15)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num16 = array4.Length;
				if ((uint)((!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2) >= (uint)num16)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MeshUtils.Vertex vertex = array2[(!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2];
				if (vertex == null)
				{
					throw new global::System.NullReferenceException();
				}
				MeshUtils.Vertex vertex2 = array4[(!(num11 - num12 > num13 - num14)) ? (((num8 - num10 > num7 - num9) ? 1 : 0) & 1) : 2];
				if (vertex2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				Mesh mesh2 = _mesh;
				float x3 = vertex._coords.X;
				float y3 = vertex._coords.Y;
				float x4 = vertex2._coords.X;
				float y4 = vertex2._coords.Y;
				float z3 = vertex._coords.Z;
				float z4 = vertex2._coords.Z;
				MeshUtils.Vertex vertex3 = mesh2._vHead;
				float num17 = 0f;
				while (true)
				{
					vertex3 = vertex3._next;
					if (vertex3 == mesh2._vHead)
					{
						break;
					}
					float x5 = vertex3._coords.X;
					float y5 = vertex3._coords.Y;
					float x6 = vertex2._coords.X;
					float y6 = vertex2._coords.Y;
					float z5 = vertex3._coords.Z;
					float z6 = vertex2._coords.Z;
					if (((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) * ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) + (((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) * ((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) + ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)) * ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6))) > num17)
					{
						norm = new Vec3
						{
							X = (y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6),
							Y = (z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6),
							Z = (x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)
						};
						num17 = ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) * ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) + (((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) * ((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) + ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)) * ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)));
					}
					mesh2 = _mesh;
				}
				if (num17 <= 0f)
				{
					norm = Vec3.Zero;
					Vec3 v = new Vec3
					{
						X = x3 - x4,
						Y = y3 - y4,
						Z = z3 - z4
					};
					norm[Vec3.LongAxis(ref v)] = 1f;
				}
			}
			else
			{
				norm = new Vec3
				{
					Z = 1f
				};
			}
		}

		private void CheckOrientation()
		{
			Mesh mesh = _mesh;
			MeshUtils.Face face = mesh._fHead;
			float num = 0f;
			while (true)
			{
				face = face._next;
				if (face == mesh._fHead)
				{
					break;
				}
				if (face._anEdge._winding >= 1)
				{
					float num2 = MeshUtils.FaceArea(face);
					mesh = _mesh;
					num += num2;
				}
			}
			if (num < 0f)
			{
				MeshUtils.Vertex vHead = mesh._vHead;
				for (MeshUtils.Vertex next = vHead._next; next != vHead; next = next._next)
				{
					next._t = -next._t;
				}
				float x = _tUnit.X;
				float y = _tUnit.Y;
				float z = _tUnit.Z;
				_tUnit = new Vec3
				{
					X = -x,
					Y = -y,
					Z = -z
				};
			}
		}

		private void ProjectPolygon()
		{
			float x = _normal.X;
			float y = _normal.Y;
			Vec3 norm = _normal;
			float z = _normal.Z;
			int num;
			if (x == 0f)
			{
				if (y != 0f)
				{
					num = 0;
				}
				else if (z != 0f)
				{
					num = 0;
				}
				else
				{
					ComputeNormal(ref norm);
					_normal = norm;
					num = 1;
				}
			}
			else
			{
				num = 0;
			}
			int num2 = Vec3.LongAxis(ref norm);
			int num3 = num2 + 2;
			num3 -= ((int)((ulong)(num3 * 1431655766L) >> 32) + (int)((ulong)(num3 * 1431655766L) >> 63)) * 3;
			int num4 = num2 + 1;
			num4 -= ((int)((ulong)(num4 * 1431655766L) >> 32) + (int)((ulong)(num4 * 1431655766L) >> 63)) * 3;
			_sUnit[num2] = 0f;
			float sUnitX = SUnitX;
			_sUnit[num4] = sUnitX;
			float sUnitY = SUnitY;
			_sUnit[num3] = sUnitY;
			_tUnit[num2] = 0f;
			float num5 = norm[num2];
			float sUnitY2 = SUnitY;
			_tUnit[num4] = ((!(num5 > 0f)) ? sUnitY2 : (-sUnitY2));
			float num6 = norm[num2];
			float sUnitX2 = SUnitX;
			_tUnit[num3] = ((!(num6 > 0f)) ? (-sUnitX2) : sUnitX2);
			Mesh mesh = _mesh;
			MeshUtils.Vertex vertex = mesh._vHead;
			while (true)
			{
				vertex = vertex._next;
				if (vertex == mesh._vHead)
				{
					break;
				}
				mesh = _mesh;
				float x2 = vertex._coords.X;
				float y2 = vertex._coords.Y;
				float x3 = _sUnit.X;
				float y3 = _sUnit.Y;
				float z2 = vertex._coords.Z;
				vertex._s = x2 * x3 + y2 * y3 + z2 * _sUnit.Z;
				vertex._t = x2 * _tUnit.X + y2 * _tUnit.Y + z2 * _tUnit.Z;
			}
			if (num != 0)
			{
				CheckOrientation();
				mesh = _mesh;
			}
			MeshUtils.Vertex vHead = mesh._vHead;
			MeshUtils.Vertex next = vHead._next;
			if (next == vHead)
			{
				return;
			}
			bool flag = true;
			while (true)
			{
				float s = next._s;
				if (flag)
				{
					_bmaxX = s;
					_bminX = s;
					_bminY = (_bmaxY = next._t);
				}
				else
				{
					if (s < _bminX)
					{
						_bminX = s;
					}
					if (s > _bmaxX)
					{
						_bmaxX = s;
					}
					float t = next._t;
					if (t < _bminY)
					{
						_bminY = t;
					}
					if (t > _bmaxY)
					{
						_bmaxY = t;
					}
				}
				next = next._next;
				if (next == vHead)
				{
					break;
				}
				flag = false;
			}
		}

		private void TessellateMonoRegion(MeshUtils.Face face)
		{
			MeshUtils.Edge edge = face._anEdge;
			while (Geom.VertLeq(edge._Sym._Org, edge._Org))
			{
				edge = edge._Onext._Sym;
			}
			while (Geom.VertLeq(edge._Org, edge._Sym._Org))
			{
				edge = edge._Lnext;
			}
			MeshUtils.Edge onext = edge._Onext;
			while (true)
			{
				MeshUtils.Edge sym = onext._Sym;
				while (true)
				{
					if (edge._Lnext != sym)
					{
						if (Geom.VertLeq(edge._Sym._Org, sym._Org))
						{
							break;
						}
						if (sym._Lnext != edge)
						{
							do
							{
								if (!Geom.EdgeGoesRight(edge._Onext._Sym))
								{
									MeshUtils.Edge sym2 = edge._Sym;
									if (!(Geom.EdgeSign(sym2._Org, edge._Org, edge._Onext._Sym._Org) >= 0f))
									{
										break;
									}
								}
								MeshUtils.Edge onext2 = edge._Onext;
								edge = _mesh.Connect(edge, onext2._Sym)._Sym;
							}
							while (sym._Lnext != edge);
						}
						edge = edge._Lnext;
						continue;
					}
					while (true)
					{
						MeshUtils.Edge lnext = sym._Lnext;
						if (lnext._Lnext == edge)
						{
							break;
						}
						sym = _mesh.Connect(lnext, sym)._Sym;
					}
					return;
				}
				while (true)
				{
					MeshUtils.Edge lnext2 = sym._Lnext;
					if (lnext2 == edge)
					{
						break;
					}
					if (!Geom.EdgeGoesLeft(lnext2))
					{
						MeshUtils.Edge sym3 = sym._Sym;
						if (!(Geom.EdgeSign(sym._Org, sym3._Org, sym._Lnext._Sym._Org) <= 0f))
						{
							break;
						}
					}
					sym = _mesh.Connect(sym._Lnext, sym)._Sym;
				}
				onext = sym._Onext;
			}
		}

		private void TessellateInterior()
		{
			Mesh mesh = _mesh;
			MeshUtils.Face face = mesh._fHead._next;
			while (face != mesh._fHead)
			{
				bool inside = face._inside;
				MeshUtils.Face next = face._next;
				if (inside)
				{
					TessellateMonoRegion(face);
					mesh = _mesh;
				}
				face = next;
			}
		}

		private void DiscardExterior()
		{
			Mesh mesh = _mesh;
			MeshUtils.Face face = mesh._fHead._next;
			Mesh mesh2 = mesh;
			while (face != mesh2._fHead)
			{
				bool inside = face._inside;
				MeshUtils.Face next = face._next;
				if (!inside)
				{
					mesh.ZapFace(face);
					mesh2 = _mesh;
				}
				face = next;
			}
		}

		private void SetWindingNumber(int value, bool keepOnlyBoundary)
		{
			Mesh mesh = _mesh;
			MeshUtils.Edge edge = mesh._eHead._next;
			Mesh mesh2 = mesh;
			while (edge != mesh2._eHead)
			{
				MeshUtils.Face lface = edge._Sym._Lface;
				MeshUtils.Face lface2 = edge._Lface;
				bool inside = lface._inside;
				bool inside2 = lface2._inside;
				MeshUtils.Edge next = edge._next;
				if (inside == inside2)
				{
					if (keepOnlyBoundary)
					{
						mesh.Delete(edge);
						mesh2 = _mesh;
					}
					else
					{
						edge._winding = 0;
					}
				}
				else
				{
					edge._winding = (inside2 ? value : (0 - value));
				}
				edge = next;
			}
		}

		private int GetNeighbourFace(MeshUtils.Edge edge)
		{
			MeshUtils.Face lface = edge._Sym._Lface;
			if (lface != null)
			{
				if (!lface._inside)
				{
					return -1;
				}
				return lface._n;
			}
			return -1;
		}

		private void OutputPolymesh(ElementType elementType, int polySize)
		{
			if (((polySize <= 3) ? 3 : polySize) >= 4)
			{
				_mesh.MergeConvexFaces((polySize <= 3) ? 3 : polySize);
			}
			Mesh mesh = _mesh;
			MeshUtils.Vertex vHead = mesh._vHead;
			MeshUtils.Vertex next = vHead._next;
			MeshUtils.Face face;
			int num;
			int num2;
			if (next != vHead)
			{
				do
				{
					next._n = -1;
					next = next._next;
				}
				while (next != vHead);
				face = mesh._fHead;
				num = 0;
				num2 = 0;
			}
			else
			{
				face = mesh._fHead;
				num = 0;
				num2 = 0;
			}
			while (true)
			{
				face = face._next;
				if (face == mesh._fHead)
				{
					break;
				}
				bool inside = face._inside;
				face._n = -1;
				if (!(!inside || (NoEmptyPolygons && global::System.Math.Abs(MeshUtils.FaceArea(face)) < float.Epsilon)))
				{
					MeshUtils.Edge anEdge = face._anEdge;
					MeshUtils.Vertex org = anEdge._Org;
					MeshUtils.Edge lnext;
					MeshUtils.Vertex org2;
					if (org._n == -1)
					{
						org._n = num;
						lnext = anEdge._Lnext;
						if (lnext != anEdge)
						{
							org2 = lnext._Org;
							if (org2._n == -1)
							{
								num++;
							}
							else
							{
								lnext = lnext._Lnext;
								if (lnext == anEdge)
								{
									num++;
									goto IL_16a8;
								}
								org2 = lnext._Org;
								if (org2._n == -1)
								{
									num++;
								}
								else
								{
									lnext = lnext._Lnext;
									if (lnext == anEdge)
									{
										num++;
										goto IL_16a8;
									}
									org2 = lnext._Org;
									if (org2._n == -1)
									{
										num++;
									}
									else
									{
										lnext = lnext._Lnext;
										if (lnext == anEdge)
										{
											num++;
											goto IL_16a8;
										}
										org2 = lnext._Org;
										if (org2._n == -1)
										{
											num++;
										}
										else
										{
											lnext = lnext._Lnext;
											if (lnext == anEdge)
											{
												num++;
												goto IL_16a8;
											}
											org2 = lnext._Org;
											if (org2._n == -1)
											{
												num++;
											}
											else
											{
												lnext = lnext._Lnext;
												if (lnext == anEdge)
												{
													num++;
													goto IL_16a8;
												}
												org2 = lnext._Org;
												if (org2._n == -1)
												{
													num++;
												}
												else
												{
													lnext = lnext._Lnext;
													if (lnext == anEdge)
													{
														num++;
														goto IL_16a8;
													}
													org2 = lnext._Org;
													if (org2._n == -1)
													{
														num++;
													}
													else
													{
														lnext = lnext._Lnext;
														if (lnext == anEdge)
														{
															num++;
															goto IL_16a8;
														}
														org2 = lnext._Org;
														if (org2._n == -1)
														{
															num++;
														}
														else
														{
															lnext = lnext._Lnext;
															if (lnext == anEdge)
															{
																num++;
																goto IL_16a8;
															}
															org2 = lnext._Org;
															if (org2._n == -1)
															{
																num++;
															}
															else
															{
																lnext = lnext._Lnext;
																if (lnext == anEdge)
																{
																	num++;
																	goto IL_16a8;
																}
																org2 = lnext._Org;
																if (org2._n == -1)
																{
																	num++;
																}
																else
																{
																	lnext = lnext._Lnext;
																	if (lnext == anEdge)
																	{
																		num++;
																		goto IL_16a8;
																	}
																	org2 = lnext._Org;
																	if (org2._n == -1)
																	{
																		num++;
																	}
																	else
																	{
																		lnext = lnext._Lnext;
																		if (lnext == anEdge)
																		{
																			num++;
																			goto IL_16a8;
																		}
																		org2 = lnext._Org;
																		if (org2._n == -1)
																		{
																			num++;
																		}
																		else
																		{
																			lnext = lnext._Lnext;
																			if (lnext == anEdge)
																			{
																				num++;
																				goto IL_16a8;
																			}
																			org2 = lnext._Org;
																			if (org2._n == -1)
																			{
																				num++;
																			}
																			else
																			{
																				lnext = lnext._Lnext;
																				if (lnext == anEdge)
																				{
																					num++;
																					goto IL_16a8;
																				}
																				org2 = lnext._Org;
																				if (org2._n != -1)
																				{
																					num++;
																					goto IL_0f2d;
																				}
																				num++;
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
							goto IL_0f91;
						}
						num++;
					}
					else
					{
						lnext = anEdge._Lnext;
						if (lnext != anEdge)
						{
							org2 = lnext._Org;
							if (org2._n != -1)
							{
								lnext = lnext._Lnext;
								if (lnext == anEdge)
								{
									goto IL_16a8;
								}
								org2 = lnext._Org;
								if (org2._n != -1)
								{
									lnext = lnext._Lnext;
									if (lnext == anEdge)
									{
										goto IL_16a8;
									}
									org2 = lnext._Org;
									if (org2._n != -1)
									{
										lnext = lnext._Lnext;
										if (lnext == anEdge)
										{
											goto IL_16a8;
										}
										org2 = lnext._Org;
										if (org2._n != -1)
										{
											lnext = lnext._Lnext;
											if (lnext == anEdge)
											{
												goto IL_16a8;
											}
											org2 = lnext._Org;
											if (org2._n != -1)
											{
												lnext = lnext._Lnext;
												if (lnext == anEdge)
												{
													goto IL_16a8;
												}
												org2 = lnext._Org;
												if (org2._n != -1)
												{
													lnext = lnext._Lnext;
													if (lnext == anEdge)
													{
														goto IL_16a8;
													}
													org2 = lnext._Org;
													if (org2._n != -1)
													{
														lnext = lnext._Lnext;
														if (lnext == anEdge)
														{
															goto IL_16a8;
														}
														org2 = lnext._Org;
														if (org2._n != -1)
														{
															lnext = lnext._Lnext;
															if (lnext == anEdge)
															{
																goto IL_16a8;
															}
															org2 = lnext._Org;
															if (org2._n != -1)
															{
																lnext = lnext._Lnext;
																if (lnext == anEdge)
																{
																	goto IL_16a8;
																}
																org2 = lnext._Org;
																if (org2._n != -1)
																{
																	lnext = lnext._Lnext;
																	if (lnext == anEdge)
																	{
																		goto IL_16a8;
																	}
																	org2 = lnext._Org;
																	if (org2._n != -1)
																	{
																		lnext = lnext._Lnext;
																		if (lnext == anEdge)
																		{
																			goto IL_16a8;
																		}
																		org2 = lnext._Org;
																		if (org2._n != -1)
																		{
																			lnext = lnext._Lnext;
																			if (lnext == anEdge)
																			{
																				goto IL_16a8;
																			}
																			org2 = lnext._Org;
																			if (org2._n != -1)
																			{
																				lnext = lnext._Lnext;
																				if (lnext == anEdge)
																				{
																					goto IL_16a8;
																				}
																				org2 = lnext._Org;
																				if (org2._n != -1)
																				{
																					goto IL_0f2d;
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
							goto IL_0f91;
						}
					}
					IL_16a8:
					face._n = num2;
					num2++;
					goto IL_1727;
					IL_0f2d:
					while (true)
					{
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							break;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							goto IL_0f91;
						}
					}
					goto IL_16a8;
					IL_0f91:
					while (true)
					{
						org2._n = num;
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							break;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						lnext = lnext._Lnext;
						if (lnext == anEdge)
						{
							num++;
							goto IL_16a8;
						}
						org2 = lnext._Org;
						if (org2._n == -1)
						{
							num++;
							continue;
						}
						num++;
						goto IL_0f2d;
					}
					num++;
					goto IL_16a8;
				}
				IL_1727:
				mesh = _mesh;
				continue;
			}
			_elementCount = num2;
			_elements = new int[(num2 << (((elementType == ElementType.ConnectedPolygons) ? 1 : 0) & 1)) * ((polySize <= 3) ? 3 : polySize)];
			_vertexCount = num;
			_vertices = new ContourVertex[num];
			Mesh mesh2 = _mesh;
			MeshUtils.Vertex vertex = mesh2._vHead;
			while (true)
			{
				vertex = vertex._next;
				if (vertex == mesh2._vHead)
				{
					break;
				}
				int n = vertex._n;
				if (n != -1)
				{
					ContourVertex[] vertices = _vertices;
					Vec3 coords = vertex._coords;
					vertices[n].Position = coords;
					ContourVertex[] vertices2 = _vertices;
					int n2 = vertex._n;
					object data = vertex._data;
					vertices2[n2].Data = data;
					mesh2 = _mesh;
				}
			}
			MeshUtils.Face face2 = mesh2._fHead;
			int num3 = 0;
			while (true)
			{
				face2 = face2._next;
				if (face2 == mesh2._fHead)
				{
					break;
				}
				if (face2._inside && (!NoEmptyPolygons || !(global::System.Math.Abs(MeshUtils.FaceArea(face2)) < float.Epsilon)))
				{
					MeshUtils.Edge edge = face2._anEdge;
					MeshUtils.Edge edge2 = edge;
					int num4 = 0;
					int num5 = num3;
					int[] elements;
					int num6;
					while (true)
					{
						MeshUtils.Vertex org3 = edge2._Org;
						elements = _elements;
						num6 = elements.Length;
						elements[num3 + num4] = org3._n;
						edge2 = edge2._Lnext;
						if (edge2 == edge)
						{
							break;
						}
						num4++;
						num5++;
					}
					long num8;
					if (num4 + 1 < ((polySize <= 3) ? 3 : polySize))
					{
						int num7 = 0;
						while (true)
						{
							if (num5 + 1 - (((uint)(num5 + 1) <= (uint)num6) ? num6 : (num5 + 1)) + num7 == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							elements[num5 + 1 + num7] = -1;
							if (0 - ((polySize <= 3) ? 3 : polySize) + (num4 + 1) + (num7 + 1) == 0)
							{
								break;
							}
							num7++;
						}
						num8 = (uint)(num5 + 1 + (num7 + 1));
						num3 = num5 + 1 + (num7 + 1);
					}
					else
					{
						num8 = (uint)(num3 + (num4 + 1));
						num3 += num4 + 1;
					}
					if (elementType == ElementType.ConnectedPolygons)
					{
						int neighbourFace = GetNeighbourFace(edge);
						while (true)
						{
							elements[(nint)num8] = neighbourFace;
							edge = edge._Lnext;
							if (edge == face2._anEdge)
							{
								break;
							}
							elements = _elements;
							neighbourFace = GetNeighbourFace(edge);
							num8 = (uint)(num3 + 1);
							num3++;
						}
						if (num4 + 1 < ((polySize <= 3) ? 3 : polySize))
						{
							int[] elements2 = _elements;
							int num9 = 1;
							while (true)
							{
								elements2[num3 + num9] = -1;
								if (0 - ((polySize <= 3) ? 3 : polySize) + (num4 + 1) + (num9 + 1) == 1)
								{
									break;
								}
								num9++;
							}
							num3 += num9 + 1;
						}
						else
						{
							num3++;
						}
					}
				}
				mesh2 = _mesh;
			}
		}

		private void OutputContours()
		{
			Mesh mesh = _mesh;
			_vertexCount = 0;
			_elementCount = 0;
			MeshUtils.Face fHead = mesh._fHead;
			MeshUtils.Face next = fHead._next;
			long num3;
			if (next != fHead)
			{
				int num = 0;
				int num2 = 0;
				num3 = 0L;
				do
				{
					if (next._inside)
					{
						MeshUtils.Edge anEdge = next._anEdge;
						MeshUtils.Edge edge = anEdge;
						while (true)
						{
							if (edge != null)
							{
								edge = edge._Lnext;
								if (edge == anEdge)
								{
									break;
								}
								num2++;
								continue;
							}
							_vertexCount = num2 + 1;
							throw new global::System.NullReferenceException();
						}
						_vertexCount = num2 + 1;
						_elementCount = num + 1;
						num3 = (uint)(num + 1);
						num++;
						num2++;
					}
					next = next._next;
				}
				while (next != fHead);
			}
			else
			{
				num3 = 0L;
			}
			_elements = new int[(int)(num3 & 0x7FFFFFFFL) << 1];
			_vertices = new ContourVertex[_vertexCount];
			Mesh mesh2 = _mesh;
			MeshUtils.Face face = mesh2._fHead;
			long num4 = 0L;
			int num5 = 0;
			long num6 = 0L;
			int num7 = 0;
			int num8 = 0;
			while (true)
			{
				face = face._next;
				if (face == mesh2._fHead)
				{
					break;
				}
				if (!face._inside)
				{
					continue;
				}
				MeshUtils.Edge anEdge2 = face._anEdge;
				ContourVertex[] vertices = _vertices;
				Vec3 coords = anEdge2._Org._coords;
				vertices[(nint)num4].Position = coords;
				ContourVertex[] vertices2 = _vertices;
				object data = anEdge2._Org._data;
				vertices2[(nint)num4].Data = data;
				MeshUtils.Edge lnext = anEdge2._Lnext;
				int num9;
				if (lnext == anEdge2)
				{
					num9 = 1;
				}
				else
				{
					int num10 = 1;
					while (true)
					{
						ContourVertex[] vertices3 = _vertices;
						Vec3 coords2 = lnext._Org._coords;
						vertices3[num5 + num10].Position = coords2;
						ContourVertex[] vertices4 = _vertices;
						object data2 = lnext._Org._data;
						vertices4[num5 + num10].Data = data2;
						lnext = lnext._Lnext;
						if (lnext == anEdge2)
						{
							break;
						}
						num10++;
					}
					num9 = num10 + 1;
				}
				int[] elements = _elements;
				elements[(nint)num6] = num7;
				elements[num8 + 1] = num9;
				mesh2 = _mesh;
				num4 = (uint)(num5 + num9);
				num5 += num9;
				num6 = (uint)(num8 + 2);
				num7 += num9;
				num8 += 2;
			}
		}

		private float SignedArea(ContourVertex[] vertices)
		{
			int num = vertices.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				int num3 = 0;
				float num4 = 0f;
				float x;
				float y;
				float x2;
				float y2;
				while (true)
				{
					if ((uint)num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num5 = num3 + 1;
					int num6 = num3 + 1;
					int num7 = num;
					int num8 = num6;
					if ((uint)(num5 - num7 switch
					{
						0 => 0, 
						-1 => -num8, 
						_ => num8 / num7, 
					} * num) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					x = vertices[(nint)num2].Position.X;
					y = vertices[(nint)num2].Position.Y;
					int num9 = num3 + 1;
					int num10 = num3 + 1;
					int num11 = num;
					int num12 = num10;
					x2 = vertices[num9 - num11 switch
					{
						0 => 0, 
						-1 => -num12, 
						_ => num12 / num11, 
					} * num].Position.X;
					int num13 = num3 + 1;
					int num14 = num3 + 1;
					int num15 = num;
					int num16 = num14;
					y2 = vertices[num13 - num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					} * num].Position.Y;
					if (num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
					num4 = num4 + x * y2 - y * x2;
				}
				return (num4 + x * y2 - y * x2) * 0.5f;
			}
			return 0f;
		}

		public void AddContour(ContourVertex[] vertices)
		{
			AddContour(vertices, ContourOrientation.Original);
		}

		public void AddContour(ContourVertex[] vertices, ContourOrientation forceOrientation)
		{
			int num2;
			if (_mesh != null)
			{
				if (forceOrientation == ContourOrientation.Original)
				{
					num2 = 0;
					goto IL_010f;
				}
			}
			else
			{
				_mesh = new Mesh();
				if (forceOrientation == ContourOrientation.Original)
				{
					num2 = 0;
					goto IL_010f;
				}
			}
			float num = SignedArea(vertices);
			num2 = ((forceOrientation == ContourOrientation.Clockwise && num < 0f) ? 1 : (((forceOrientation == ContourOrientation.CounterClockwise && num > 0f) ? 1 : 0) & 1));
			IL_010f:
			if (vertices.Length < 1)
			{
				return;
			}
			MeshUtils.Edge edge = null;
			int num3 = 0;
			int num4 = -1;
			while (true)
			{
				if (edge != null)
				{
					MeshUtils.Edge edge2 = _mesh.SplitEdge(edge);
					edge = edge._Lnext;
				}
				else
				{
					edge = _mesh.MakeEdge();
					_mesh.Splice(edge, edge._Sym);
				}
				long num5;
				int num6;
				if (num2 == 0)
				{
					num5 = (uint)num3;
					num6 = num3;
				}
				else
				{
					int num7 = vertices.Length;
					num5 = (uint)(num4 + num7);
					num6 = num4 + num7;
				}
				edge._Org._coords = vertices[(nint)num5].Position;
				if ((uint)num6 >= (uint)vertices.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MeshUtils.Vertex org = edge._Org;
				if (org == null)
				{
					throw new global::System.NullReferenceException();
				}
				org._data = vertices[(nint)num5].Data;
				MeshUtils.Edge sym = edge._Sym;
				edge._winding = 1;
				sym._winding = -1;
				if (num3 + 1 >= vertices.Length)
				{
					break;
				}
				num3++;
				num4 += -1;
			}
			return;
		}

		public void Tessellate(WindingRule windingRule, ElementType elementType, int polySize)
		{
			Tessellate(windingRule, elementType, polySize, null);
		}

		public void Tessellate(WindingRule windingRule, ElementType elementType, int polySize, CombineCallback combineCallback)
		{
			_normal = Vec3.Zero;
			_vertices = null;
			_elements = null;
			_windingRule = windingRule;
			_combineCallback = combineCallback;
			if (_mesh != null)
			{
				ProjectPolygon();
				ComputeInterior();
				if (elementType == ElementType.BoundaryContours)
				{
					SetWindingNumber(1, keepOnlyBoundary: true);
					OutputContours();
				}
				else
				{
					TessellateInterior();
					OutputPolymesh(elementType, polySize);
				}
				if (UsePooling)
				{
					_mesh.Free();
				}
				_mesh = null;
			}
		}
	}
}
