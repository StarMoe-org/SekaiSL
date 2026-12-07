namespace UnityEngine.Rendering
{
	public static class XRUtils
	{
		public static void DrawOcclusionMesh(CommandBuffer cmd, global::UnityEngine.Camera camera, bool stereoEnabled = true)
		{
			if (XRGraphics.enabled && camera.stereoEnabled && stereoEnabled)
			{
				cmd.DrawOcclusionMesh(new global::UnityEngine.RectInt(0, 0, camera.pixelWidth, camera.pixelHeight));
			}
		}
	}
}
