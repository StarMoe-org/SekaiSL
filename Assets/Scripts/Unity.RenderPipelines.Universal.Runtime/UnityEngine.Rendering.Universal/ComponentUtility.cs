namespace UnityEngine.Rendering.Universal
{
	public static class ComponentUtility
	{
		public static bool IsUniversalCamera(global::UnityEngine.Camera camera)
		{
			return camera.GetComponent<UniversalAdditionalCameraData>() != null;
		}

		public static bool IsUniversalLight(global::UnityEngine.Light light)
		{
			return light.GetComponent<UniversalAdditionalLightData>() != null;
		}
	}
}
