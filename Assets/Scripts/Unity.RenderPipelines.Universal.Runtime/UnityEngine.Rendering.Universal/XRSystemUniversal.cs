using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.XR;

namespace UnityEngine.Rendering.Universal
{
	internal static class XRSystemUniversal
	{
		private static global::UnityEngine.Matrix4x4[] s_projMatrix = new global::UnityEngine.Matrix4x4[2];

		internal static void BeginLateLatching(global::UnityEngine.Camera camera, XRPassUniversal xrPass)
		{
			global::UnityEngine.XR.XRDisplaySubsystem activeDisplay = global::UnityEngine.Experimental.Rendering.XRSystem.GetActiveDisplay();
			if (activeDisplay != null && xrPass.viewCount == 2)
			{
				activeDisplay.BeginRecordingIfLateLatched(camera);
				xrPass.isLateLatchEnabled = true;
			}
		}

		internal static void EndLateLatching(global::UnityEngine.Camera camera, XRPassUniversal xrPass)
		{
			global::UnityEngine.XR.XRDisplaySubsystem activeDisplay = global::UnityEngine.Experimental.Rendering.XRSystem.GetActiveDisplay();
			if (activeDisplay != null && xrPass.isLateLatchEnabled)
			{
				activeDisplay.EndRecordingIfLateLatched(camera);
				xrPass.isLateLatchEnabled = false;
			}
		}

		internal static void UnmarkShaderProperties(global::UnityEngine.Rendering.CommandBuffer cmd, XRPassUniversal xrPass)
		{
			if (xrPass.isLateLatchEnabled && xrPass.hasMarkedLateLatch)
			{
				cmd.UnmarkLateLatchMatrix(global::UnityEngine.Rendering.CameraLateLatchMatrixType.View);
				cmd.UnmarkLateLatchMatrix(global::UnityEngine.Rendering.CameraLateLatchMatrixType.InverseView);
				cmd.UnmarkLateLatchMatrix(global::UnityEngine.Rendering.CameraLateLatchMatrixType.ViewProjection);
				cmd.UnmarkLateLatchMatrix(global::UnityEngine.Rendering.CameraLateLatchMatrixType.InverseViewProjection);
				xrPass.hasMarkedLateLatch = false;
			}
		}

		internal static void MarkShaderProperties(global::UnityEngine.Rendering.CommandBuffer cmd, XRPassUniversal xrPass, bool renderIntoTexture)
		{
			if (!xrPass.isLateLatchEnabled || !xrPass.canMarkLateLatch)
			{
				return;
			}
			cmd.MarkLateLatchMatrixShaderPropertyID(global::UnityEngine.Rendering.CameraLateLatchMatrixType.View, global::UnityEngine.Experimental.Rendering.XRBuiltinShaderConstants.unity_StereoMatrixV);
			cmd.MarkLateLatchMatrixShaderPropertyID(global::UnityEngine.Rendering.CameraLateLatchMatrixType.InverseView, global::UnityEngine.Experimental.Rendering.XRBuiltinShaderConstants.unity_StereoMatrixInvV);
			cmd.MarkLateLatchMatrixShaderPropertyID(global::UnityEngine.Rendering.CameraLateLatchMatrixType.ViewProjection, global::UnityEngine.Experimental.Rendering.XRBuiltinShaderConstants.unity_StereoMatrixVP);
			cmd.MarkLateLatchMatrixShaderPropertyID(global::UnityEngine.Rendering.CameraLateLatchMatrixType.InverseViewProjection, global::UnityEngine.Experimental.Rendering.XRBuiltinShaderConstants.unity_StereoMatrixInvVP);
			long num = 0L;
			int num2 = 0;
			global::UnityEngine.Matrix4x4[] array;
			while (true)
			{
				array = s_projMatrix;
				if (num * 64L + 32L == 160L)
				{
					break;
				}
				global::UnityEngine.Matrix4x4 gPUProjectionMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(xrPass.GetProjMatrix(num2), renderIntoTexture);
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num] = gPUProjectionMatrix;
				num++;
				num2++;
			}
			cmd.SetLateLatchProjectionMatrices(array);
			xrPass.hasMarkedLateLatch = true;
		}
	}
}
