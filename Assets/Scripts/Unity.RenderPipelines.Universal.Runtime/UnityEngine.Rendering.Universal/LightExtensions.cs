namespace UnityEngine.Rendering.Universal
{
	public static class LightExtensions
	{
		public static UniversalAdditionalLightData GetUniversalAdditionalLightData(this global::UnityEngine.Light light)
		{
			global::UnityEngine.GameObject gameObject = light.gameObject;
			if (gameObject.TryGetComponent<UniversalAdditionalLightData>(out var component))
			{
				return component;
			}
			return gameObject.AddComponent<UniversalAdditionalLightData>();
		}
	}
}
