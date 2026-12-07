namespace UnityEngine.Rendering
{
	public static class RTHandleExtension
	{
		public static void SetRenderTexture(this RTHandle rth, global::UnityEngine.RenderTexture texture)
		{
			rth.m_Name = texture.name;
			rth.SetRenderTexture(texture);
		}
	}
}
