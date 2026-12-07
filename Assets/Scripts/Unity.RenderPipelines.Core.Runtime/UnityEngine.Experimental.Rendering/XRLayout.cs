using System.Collections.Generic;
using System.Text;

namespace UnityEngine.Experimental.Rendering
{
	public class XRLayout
	{
		private readonly global::System.Collections.Generic.List<(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass)> m_ActivePasses = new global::System.Collections.Generic.List<(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass)>();

		public void AddCamera(global::UnityEngine.Camera camera, bool enableXR)
		{
			if (!(camera == null))
			{
				int num = (((camera.cameraType == global::UnityEngine.CameraType.Game) ? (camera.targetTexture == null) : (camera.cameraType == global::UnityEngine.CameraType.VR && camera.targetTexture == null)) ? 1 : 0);
				if (((XRSystem.displayActive ? 1 : 0) & ((enableXR ? 1 : 0) & num)) != 0)
				{
					XRSystem.SetDisplayZRange(camera.nearClipPlane, camera.farClipPlane);
					XRSystem.CreateDefaultLayout(camera);
				}
				else
				{
					AddPass(camera, XRSystem.emptyPass);
				}
			}
		}

		public void ReconfigurePass(XRPass xrPass, global::UnityEngine.Camera camera)
		{
			if (xrPass.viewCount >= 1)
			{
				XRSystem.ReconfigurePass(xrPass, camera);
				xrPass.UpdateCombinedOcclusionMesh();
			}
		}

		public global::System.Collections.Generic.List<(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass)> GetActivePasses()
		{
			return m_ActivePasses;
		}

		internal void AddPass(global::UnityEngine.Camera camera, XRPass xrPass)
		{
			xrPass.UpdateCombinedOcclusionMesh();
			global::System.Collections.Generic.List<(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass)> activePasses = m_ActivePasses;
			(global::UnityEngine.Camera, XRPass) tuple = default;
			activePasses.Add((camera, xrPass));
		}

		internal void Clear()
		{
			global::System.Collections.Generic.List<(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass)> activePasses = m_ActivePasses;
			int num = 0;
			int num2 = -1;
			while (true)
			{
				int count = activePasses.Count;
				if (count <= num)
				{
					break;
				}
				(global::UnityEngine.Camera, XRPass) tuple = activePasses[num2 + count];
				XRPass emptyPass = XRSystem.emptyPass;
				if (tuple.Item2 != emptyPass)
				{
					tuple.Item2.Release();
				}
				activePasses = m_ActivePasses;
				num++;
				num2 += -1;
			}
			activePasses.Clear();
		}

		internal void LogDebugInfo()
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendFormat("XRSystem setup for frame {0}, active: {1}", global::UnityEngine.Time.frameCount, XRSystem.displayActive);
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.AppendLine();
			global::System.Collections.Generic.List<(global::UnityEngine.Camera, global::UnityEngine.Experimental.Rendering.XRPass)> activePasses = m_ActivePasses;
			for (int num = 0; num < activePasses.Count; num++)
			{
				(global::UnityEngine.Camera, XRPass) tuple = activePasses[num];
				if (tuple.Item2.viewCount >= 1)
				{
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Rect viewport = tuple.Item2.GetViewport(num2);
						global::System.Text.StringBuilder stringBuilder4 = stringBuilder.AppendFormat("XR Pass {0} Cull {1} View {2} Slice {3} : {4} x {5}", tuple.Item2.multipassId, tuple.Item2.cullingPassId, num2, tuple.Item2.GetTextureArraySlice(num2), viewport.width, viewport.height);
						global::System.Text.StringBuilder stringBuilder5 = stringBuilder.AppendLine();
						if (num2 + 1 >= tuple.Item2.viewCount)
						{
							break;
						}
						num2++;
					}
				}
				activePasses = m_ActivePasses;
			}
			global::UnityEngine.Debug.Log(stringBuilder);
		}
	}
}
