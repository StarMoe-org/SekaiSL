using System;

namespace UnityEngine.Experimental.Rendering
{
	internal readonly struct XRView
	{
		internal readonly global::UnityEngine.Matrix4x4 projMatrix;

		internal readonly global::UnityEngine.Matrix4x4 viewMatrix;

		internal readonly global::UnityEngine.Rect viewport;

		internal readonly global::UnityEngine.Mesh occlusionMesh;

		internal readonly int textureArraySlice;

		internal readonly global::UnityEngine.Vector2 eyeCenterUV;

		internal XRView(global::UnityEngine.Matrix4x4 projMatrix, global::UnityEngine.Matrix4x4 viewMatrix, global::UnityEngine.Rect viewport, global::UnityEngine.Mesh occlusionMesh, int textureArraySlice)
		{
			this.projMatrix = projMatrix;
			this.occlusionMesh = occlusionMesh;
			this.viewport = viewport;
			this.viewMatrix = viewMatrix;
			this.textureArraySlice = textureArraySlice;
			eyeCenterUV = ComputeEyeCenterUV(projMatrix);
		}

		private static global::UnityEngine.Vector2 ComputeEyeCenterUV(global::UnityEngine.Matrix4x4 proj)
		{
			global::UnityEngine.FrustumPlanes decomposeProjection = ((global::UnityEngine.Matrix4x4)proj).decomposeProjection;
			return new global::UnityEngine.Vector2
			{
				x = global::System.Math.Abs(decomposeProjection.left) / (global::System.Math.Abs(decomposeProjection.left) + global::System.Math.Abs(decomposeProjection.right)),
				y = global::System.Math.Abs(decomposeProjection.top) / (global::System.Math.Abs(decomposeProjection.bottom) + global::System.Math.Abs(decomposeProjection.top))
			};
		}
	}
}
