namespace UnityEngine.Rendering.Universal
{
	public struct RenderingData
	{
		internal global::UnityEngine.Rendering.CommandBuffer commandBuffer;

		public global::UnityEngine.Rendering.CullingResults cullResults;

		public CameraData cameraData;

		public LightData lightData;

		public ShadowData shadowData;

		public PostProcessingData postProcessingData;

		public bool supportsDynamicBatching;

		public global::UnityEngine.Rendering.PerObjectData perObjectData;

		public bool postProcessingEnabled;
	}
}
