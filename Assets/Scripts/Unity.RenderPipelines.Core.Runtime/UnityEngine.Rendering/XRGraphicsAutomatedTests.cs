using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public static class XRGraphicsAutomatedTests
	{
		private static bool activatedFromCommandLine => false;

		public static bool enabled { get; } = false;

		public static bool running = false;

		internal static void OverrideLayout(global::UnityEngine.Experimental.Rendering.XRLayout layout, global::UnityEngine.Camera camera)
		{
			if (!enabled || !running)
			{
				return;
			}
			global::UnityEngine.Matrix4x4 projectionMatrix = camera.projectionMatrix;
			global::UnityEngine.Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
			if (!camera.TryGetCullingParameters(stereoAware: false, out var cullingParameters))
			{
				return;
			}
			ScriptableCullingParameters cullingParams = cullingParameters;
			cullingParams.stereoProjectionMatrix = projectionMatrix;
			cullingParams.stereoViewMatrix = worldToCameraMatrix;
			cullingParams.stereoSeparationDistance = 0f;
			global::System.Collections.Generic.List<(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass)> activePasses = layout.GetActivePasses();
			if (activePasses.Count < 1)
			{
				return;
			}
			global::UnityEngine.Experimental.Rendering.XRView xRView = default;
			int num = 0;
			while (true)
			{
				(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass) tuple = activePasses[num];
				int cullingPassId = tuple.Item2.cullingPassId;
				tuple.Item2.AssignCullingParams(cullingPassId, cullingParams);
				if (tuple.Item2.viewCount >= 1)
				{
					int num2 = 0;
					while (true)
					{
						int count = activePasses.Count;
						global::UnityEngine.Matrix4x4 projMatrix;
						global::UnityEngine.Matrix4x4 viewMatrix;
						if ((num != 0 || count != 2) && (num2 != 0 || count != 1))
						{
							projMatrix = projectionMatrix;
							viewMatrix = worldToCameraMatrix;
						}
						else
						{
							global::UnityEngine.FrustumPlanes decomposeProjection = ((global::UnityEngine.Matrix4x4)projectionMatrix).decomposeProjection;
							projMatrix = global::UnityEngine.Matrix4x4.Frustum(new global::UnityEngine.FrustumPlanes
							{
								left = decomposeProjection.left * 0.44f,
								right = decomposeProjection.right * 0.88f,
								bottom = decomposeProjection.bottom * 0.33f,
								top = decomposeProjection.top * 0.11f,
								zNear = decomposeProjection.zNear,
								zFar = decomposeProjection.zFar
							});
							viewMatrix = worldToCameraMatrix * global::UnityEngine.Matrix4x4.Translate(new global::UnityEngine.Vector3
							{
								x = 0.34f,
								y = 0.25f,
								z = -0.08f
							});
						}
						xRView = new global::UnityEngine.Experimental.Rendering.XRView(projMatrix, viewMatrix, tuple.Item2.GetViewport(num2), null, tuple.Item2.GetTextureArraySlice(num2));
						tuple.Item2.AssignView(num2, xRView);
						if (num2 + 1 >= tuple.Item2.viewCount)
						{
							break;
						}
						num2++;
					}
				}
				if (num + 1 >= activePasses.Count)
				{
					break;
				}
				num++;
			}
		}
	}
}
