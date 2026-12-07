using System.Collections.Generic;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiLightManager
	{
		private static readonly global::System.Collections.Generic.List<global::Sekai.Rendering.Mysekai.MysekaiLight> _lights = new global::System.Collections.Generic.List<global::Sekai.Rendering.Mysekai.MysekaiLight>();

		public static void ClearCache()
		{
			global::System.Collections.Generic.List<global::Sekai.Rendering.Mysekai.MysekaiLight> lights = _lights;
			int count = lights.Count;
			lights.Clear();
		}

		public static MysekaiAreaLight TryGetActiveAreaLight()
		{
			MysekaiAreaLight mysekaiAreaLight;
			using (global::System.Collections.Generic.List<global::Sekai.Rendering.Mysekai.MysekaiLight>.Enumerator enumerator = _lights.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						mysekaiAreaLight = null;
						break;
					}
					MysekaiLight current = enumerator.Current;
					if (!(current == null) && current.gameObject.activeSelf && current.enabled && current is MysekaiAreaLight)
					{
						mysekaiAreaLight = current as MysekaiAreaLight;
						if (mysekaiAreaLight.IsCastShadowActive)
						{
							break;
						}
					}
				}
			}
			return mysekaiAreaLight;
		}

		public static void TryAdd(MysekaiLight light)
		{
			if (!_lights.Contains(light))
			{
				_lights.Add(light);
			}
		}

		public static void Remove(MysekaiLight light)
		{
			if (_lights.Contains(light))
			{
				_lights.Remove(light);
			}
		}
	}
}
