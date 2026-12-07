namespace UnityEngine.Rendering.Universal
{
	public static class SekaiCameraExtensions
	{
		public static SekaiAdditionalCameraData GetSekaiAdditionalCameraData(this global::UnityEngine.Camera camera)
		{
			global::UnityEngine.GameObject gameObject = camera.gameObject;
			if (gameObject.TryGetComponent<SekaiAdditionalCameraData>(out var component))
			{
				return component;
			}
			return gameObject.AddComponent<SekaiAdditionalCameraData>();
		}
	}
}
