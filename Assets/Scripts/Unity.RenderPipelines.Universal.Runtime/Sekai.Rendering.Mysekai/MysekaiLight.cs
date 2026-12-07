using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	[global::UnityEngine.ExecuteAlways]
	public abstract class MysekaiLight : global::UnityEngine.MonoBehaviour
	{
		private void Awake()
		{
			MysekaiLightManager.TryAdd(this);
		}

		private void OnEnable()
		{
			MysekaiLightManager.TryAdd(this);
		}

		private void OnDestroy()
		{
			MysekaiLightManager.Remove(this);
		}
	}
}
