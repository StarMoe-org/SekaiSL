using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	internal class MeshGizmo : global::System.IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass10_0
		{
			public MeshGizmo _003C_003E4__this;

			public global::UnityEngine.Color color;
		}

		public static readonly int vertexCountPerCube = 24;

		public global::UnityEngine.Mesh mesh;

		private global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices;

		private global::System.Collections.Generic.List<int> indices;

		private global::System.Collections.Generic.List<global::UnityEngine.Color> colors;

		private global::UnityEngine.Material wireMaterial;

		private global::UnityEngine.Material dottedWireMaterial;

		private global::UnityEngine.Material solidMaterial;

		public MeshGizmo(int capacity = 0)
		{
			vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(capacity);
			indices = new global::System.Collections.Generic.List<int>(capacity);
			colors = new global::System.Collections.Generic.List<global::UnityEngine.Color>(capacity);
			mesh = new global::UnityEngine.Mesh
			{
				indexFormat = IndexFormat.UInt32,
				hideFlags = global::UnityEngine.HideFlags.HideAndDontSave
			};
		}

		public void Clear()
		{
			vertices.Clear();
			indices.Clear();
			colors.Clear();
		}

		public void AddWireCube(global::UnityEngine.Vector3 center, global::UnityEngine.Vector3 size, global::UnityEngine.Color color)
		{
			_003C_003Ec__DisplayClass10_0 obj = new _003C_003Ec__DisplayClass10_0
			{
				_003C_003E4__this = this,
				color = color
			};
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y + size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x - size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
			_003CAddWireCube_003Eg__AddEdge_007C10_0(new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z + size.z * 0.5f
			}, new global::UnityEngine.Vector3
			{
				x = center.x + size.x * 0.5f,
				y = center.y - size.y * 0.5f,
				z = center.z - size.z * 0.5f
			}, ref obj);
		}

		private void DrawMesh(global::UnityEngine.Matrix4x4 trs, global::UnityEngine.Material mat, global::UnityEngine.MeshTopology topology, CompareFunction depthTest, string gizmoName)
		{
			mesh.Clear();
			mesh.SetVertices(vertices);
			mesh.SetColors(colors);
			mesh.SetIndices(indices, topology, 0);
			mat.SetFloat("_HandleZTest", (float)depthTest);
			CommandBuffer commandBuffer = CommandBufferPool.Get((gizmoName != null) ? gizmoName : "Mesh Gizmo Rendering");
			commandBuffer.DrawMesh(mesh, trs, mat, 0, 0);
			global::UnityEngine.Graphics.ExecuteCommandBuffer(commandBuffer);
		}

		public void RenderWireframe(global::UnityEngine.Matrix4x4 trs, CompareFunction depthTest = CompareFunction.LessEqual, string gizmoName = null)
		{
			DrawMesh(trs, wireMaterial, global::UnityEngine.MeshTopology.Lines, depthTest, gizmoName);
		}

		public void Dispose()
		{
			CoreUtils.Destroy(mesh);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CAddWireCube_003Eg__AddEdge_007C10_0(global::UnityEngine.Vector3 p1, global::UnityEngine.Vector3 p2, ref _003C_003Ec__DisplayClass10_0 P_2)
		{
			vertices.Add(p1);
			vertices.Add(p2);
			global::System.Collections.Generic.List<int> list = indices;
			list.Add(list.Count);
			global::System.Collections.Generic.List<int> list2 = indices;
			list2.Add(list2.Count);
			colors.Add(P_2.color);
			colors.Add(P_2.color);
		}
	}
}
