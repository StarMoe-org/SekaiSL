using UnityEngine;

namespace Sekai
{
	public class SceneTransitionLoadingIndicator : global::UnityEngine.MonoBehaviour
	{
		private void Awake()
		{
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}
}
