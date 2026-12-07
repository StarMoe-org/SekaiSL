using System;

namespace UnityEngine.Rendering.Universal.Internal
{
	public static class NormalReconstruction
	{
		private static readonly int s_NormalReconstructionMatrixID = global::UnityEngine.Shader.PropertyToID("_NormalReconstructionMatrix");

		private static global::UnityEngine.Matrix4x4[] s_NormalReconstructionMatrix = new global::UnityEngine.Matrix4x4[2];

		public static void SetupProperties(global::UnityEngine.Rendering.CommandBuffer cmd, in global::UnityEngine.Rendering.Universal.CameraData cameraData)
		{
			long num = ((!cameraData.xr.enabled) ? 1L : (cameraData.xr.singlePassEnabled ? 2L : 1L));
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				global::UnityEngine.Matrix4x4 viewMatrix = cameraData.GetViewMatrix(num2);
				global::UnityEngine.Matrix4x4 projectionMatrix = cameraData.GetProjectionMatrix(num2);
				global::UnityEngine.Matrix4x4[] array = s_NormalReconstructionMatrix;
				global::UnityEngine.Matrix4x4 matrix4x = projectionMatrix * viewMatrix;
				if ((uint)num3 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num3] = matrix4x;
				viewMatrix.SetColumn(3, new global::UnityEngine.Vector4
				{
					w = 1f
				});
				global::UnityEngine.Matrix4x4 inverse = (projectionMatrix * viewMatrix).inverse;
				global::UnityEngine.Matrix4x4[] array2 = s_NormalReconstructionMatrix;
				if ((uint)num3 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num3] = inverse;
				if (num == num3 + 1L)
				{
					break;
				}
				num2++;
				num3++;
			}
			cmd.SetGlobalMatrixArray(s_NormalReconstructionMatrixID, s_NormalReconstructionMatrix);
		}
	}
}
