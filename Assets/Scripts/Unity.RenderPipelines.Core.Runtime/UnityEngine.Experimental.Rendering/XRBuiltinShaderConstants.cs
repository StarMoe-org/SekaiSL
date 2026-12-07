using System;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	public static class XRBuiltinShaderConstants
	{
		public static readonly int unity_StereoCameraProjection = global::UnityEngine.Shader.PropertyToID("unity_StereoCameraProjection");

		public static readonly int unity_StereoCameraInvProjection = global::UnityEngine.Shader.PropertyToID("unity_StereoCameraInvProjection");

		public static readonly int unity_StereoMatrixV = global::UnityEngine.Shader.PropertyToID("unity_StereoMatrixV");

		public static readonly int unity_StereoMatrixInvV = global::UnityEngine.Shader.PropertyToID("unity_StereoMatrixInvV");

		public static readonly int unity_StereoMatrixP = global::UnityEngine.Shader.PropertyToID("unity_StereoMatrixP");

		public static readonly int unity_StereoMatrixInvP = global::UnityEngine.Shader.PropertyToID("unity_StereoMatrixInvP");

		public static readonly int unity_StereoMatrixVP = global::UnityEngine.Shader.PropertyToID("unity_StereoMatrixVP");

		public static readonly int unity_StereoMatrixInvVP = global::UnityEngine.Shader.PropertyToID("unity_StereoMatrixInvVP");

		public static readonly int unity_StereoWorldSpaceCameraPos = global::UnityEngine.Shader.PropertyToID("unity_StereoWorldSpaceCameraPos");

		private static global::UnityEngine.Matrix4x4[] s_cameraProjMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Matrix4x4[] s_invCameraProjMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Matrix4x4[] s_viewMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Matrix4x4[] s_invViewMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Matrix4x4[] s_projMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Matrix4x4[] s_invProjMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Matrix4x4[] s_viewProjMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Matrix4x4[] s_invViewProjMatrix = new global::UnityEngine.Matrix4x4[2];

		private static global::UnityEngine.Vector4[] s_worldSpaceCameraPos = new global::UnityEngine.Vector4[2];

		public static void UpdateBuiltinShaderConstants(global::UnityEngine.Matrix4x4 viewMatrix, global::UnityEngine.Matrix4x4 projMatrix, bool renderIntoTexture, int viewIndex)
		{
			global::UnityEngine.Matrix4x4[] array = s_cameraProjMatrix;
			int num = array.Length;
			array[viewIndex] = projMatrix;
			global::UnityEngine.Matrix4x4[] array2 = s_viewMatrix;
			int num2 = array2.Length;
			array2[viewIndex] = viewMatrix;
			global::UnityEngine.Matrix4x4[] array3 = s_cameraProjMatrix;
			int num3 = array3.Length;
			global::UnityEngine.Matrix4x4 proj = array3[viewIndex];
			global::UnityEngine.Matrix4x4[] array4 = s_projMatrix;
			global::UnityEngine.Matrix4x4 gPUProjectionMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(proj, renderIntoTexture);
			int num4 = array4.Length;
			array4[viewIndex] = gPUProjectionMatrix;
			global::UnityEngine.Matrix4x4[] array5 = s_projMatrix;
			int num5 = array5.Length;
			global::UnityEngine.Matrix4x4 matrix4x = array5[viewIndex];
			global::UnityEngine.Matrix4x4[] array6 = s_viewProjMatrix;
			global::UnityEngine.Matrix4x4[] array7 = s_viewMatrix;
			int num6 = array7.Length;
			global::UnityEngine.Matrix4x4 matrix4x2 = matrix4x * array7[viewIndex];
			int num7 = array6.Length;
			array6[viewIndex] = matrix4x2;
			global::UnityEngine.Matrix4x4[] array8 = s_cameraProjMatrix;
			int num8 = array8.Length;
			global::UnityEngine.Matrix4x4 m = array8[viewIndex];
			global::UnityEngine.Matrix4x4[] array9 = s_invCameraProjMatrix;
			global::UnityEngine.Matrix4x4 matrix4x3 = global::UnityEngine.Matrix4x4.Inverse(m);
			int num9 = array9.Length;
			array9[viewIndex] = matrix4x3;
			global::UnityEngine.Matrix4x4[] array10 = s_viewMatrix;
			int num10 = array10.Length;
			global::UnityEngine.Matrix4x4 m2 = array10[viewIndex];
			global::UnityEngine.Matrix4x4[] array11 = s_invViewMatrix;
			global::UnityEngine.Matrix4x4 matrix4x4 = global::UnityEngine.Matrix4x4.Inverse(m2);
			int num11 = array11.Length;
			array11[viewIndex] = matrix4x4;
			global::UnityEngine.Matrix4x4[] array12 = s_projMatrix;
			int num12 = array12.Length;
			global::UnityEngine.Matrix4x4 m3 = array12[viewIndex];
			global::UnityEngine.Matrix4x4[] array13 = s_invProjMatrix;
			global::UnityEngine.Matrix4x4 matrix4x5 = global::UnityEngine.Matrix4x4.Inverse(m3);
			int num13 = array13.Length;
			array13[viewIndex] = matrix4x5;
			global::UnityEngine.Matrix4x4[] array14 = s_viewProjMatrix;
			int num14 = array14.Length;
			global::UnityEngine.Matrix4x4 m4 = array14[viewIndex];
			global::UnityEngine.Matrix4x4[] array15 = s_invViewProjMatrix;
			global::UnityEngine.Matrix4x4 matrix4x6 = global::UnityEngine.Matrix4x4.Inverse(m4);
			int num15 = array15.Length;
			array15[viewIndex] = matrix4x6;
			global::UnityEngine.Matrix4x4[] array16 = s_invViewMatrix;
			if ((uint)viewIndex >= (uint)array16.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			s_worldSpaceCameraPos[viewIndex] = array16[viewIndex].GetColumn(3);
		}

		public static void SetBuiltinShaderConstants(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			cmd.SetGlobalMatrixArray(unity_StereoCameraProjection, s_cameraProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoCameraInvProjection, s_invCameraProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixV, s_viewMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixInvV, s_invViewMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixP, s_projMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixInvP, s_invProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixVP, s_viewProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixInvVP, s_invViewProjMatrix);
			cmd.SetGlobalVectorArray(unity_StereoWorldSpaceCameraPos, s_worldSpaceCameraPos);
		}

		public static void Update(XRPass xrPass, global::UnityEngine.Rendering.CommandBuffer cmd, bool renderIntoTexture)
		{
			if (xrPass.viewCount < 1)
			{
				return;
			}
			cmd.SetViewProjectionMatrices(xrPass.GetViewMatrix(), xrPass.GetProjMatrix());
			if (xrPass.viewCount < 2)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (num * 64L + 32L != 160L)
			{
				global::UnityEngine.Matrix4x4[] array = s_cameraProjMatrix;
				global::UnityEngine.Matrix4x4 projMatrix = xrPass.GetProjMatrix(num2);
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num] = projMatrix;
				global::UnityEngine.Matrix4x4[] array2 = s_viewMatrix;
				global::UnityEngine.Matrix4x4 viewMatrix = xrPass.GetViewMatrix(num2);
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num] = viewMatrix;
				global::UnityEngine.Matrix4x4[] array3 = s_cameraProjMatrix;
				if ((uint)num >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Matrix4x4 proj = array3[(nint)num];
				global::UnityEngine.Matrix4x4[] array4 = s_projMatrix;
				global::UnityEngine.Matrix4x4 gPUProjectionMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(proj, renderIntoTexture);
				if ((uint)num >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array4[(nint)num] = gPUProjectionMatrix;
				global::UnityEngine.Matrix4x4[] array5 = s_projMatrix;
				if ((uint)num >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Matrix4x4 matrix4x = array5[(nint)num];
				global::UnityEngine.Matrix4x4[] array6 = s_viewProjMatrix;
				global::UnityEngine.Matrix4x4[] array7 = s_viewMatrix;
				if ((uint)num >= (uint)array7.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Matrix4x4 matrix4x2 = matrix4x * array7[(nint)num];
				if ((uint)num >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array6[(nint)num] = matrix4x2;
				global::UnityEngine.Matrix4x4[] array8 = s_cameraProjMatrix;
				if ((uint)num >= (uint)array8.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Matrix4x4 m = array8[(nint)num];
				global::UnityEngine.Matrix4x4[] array9 = s_invCameraProjMatrix;
				global::UnityEngine.Matrix4x4 matrix4x3 = global::UnityEngine.Matrix4x4.Inverse(m);
				if ((uint)num >= (uint)array9.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array9[(nint)num] = matrix4x3;
				global::UnityEngine.Matrix4x4[] array10 = s_viewMatrix;
				if ((uint)num >= (uint)array10.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Matrix4x4 m2 = array10[(nint)num];
				global::UnityEngine.Matrix4x4[] array11 = s_invViewMatrix;
				global::UnityEngine.Matrix4x4 matrix4x4 = global::UnityEngine.Matrix4x4.Inverse(m2);
				if ((uint)num >= (uint)array11.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array11[(nint)num] = matrix4x4;
				global::UnityEngine.Matrix4x4[] array12 = s_projMatrix;
				if ((uint)num >= (uint)array12.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Matrix4x4 m3 = array12[(nint)num];
				global::UnityEngine.Matrix4x4[] array13 = s_invProjMatrix;
				global::UnityEngine.Matrix4x4 matrix4x5 = global::UnityEngine.Matrix4x4.Inverse(m3);
				if ((uint)num >= (uint)array13.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array13[(nint)num] = matrix4x5;
				global::UnityEngine.Matrix4x4[] array14 = s_viewProjMatrix;
				if ((uint)num >= (uint)array14.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Matrix4x4 m4 = array14[(nint)num];
				global::UnityEngine.Matrix4x4[] array15 = s_invViewProjMatrix;
				global::UnityEngine.Matrix4x4 matrix4x6 = global::UnityEngine.Matrix4x4.Inverse(m4);
				if ((uint)num >= (uint)array15.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array15[(nint)num] = matrix4x6;
				global::UnityEngine.Matrix4x4[] array16 = s_invViewMatrix;
				if ((uint)num >= (uint)array16.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				s_worldSpaceCameraPos[(nint)num] = array16[(nint)num].GetColumn(3);
				num++;
				num2++;
			}
			cmd.SetGlobalMatrixArray(unity_StereoCameraProjection, s_cameraProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoCameraInvProjection, s_invCameraProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixV, s_viewMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixInvV, s_invViewMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixP, s_projMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixInvP, s_invProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixVP, s_viewProjMatrix);
			cmd.SetGlobalMatrixArray(unity_StereoMatrixInvVP, s_invViewProjMatrix);
			cmd.SetGlobalVectorArray(unity_StereoWorldSpaceCameraPos, s_worldSpaceCameraPos);
		}
	}
}
