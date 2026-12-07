using CP;
using UnityEngine;

namespace Sekai
{
	public class SceneEntryPoint : global::UnityEngine.MonoBehaviour
	{
		protected virtual void Awake()
		{
			WordingManager.Init();
			global::CP.SingletonManager.CreateInstance<SekaiSingletonManager>();
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.OnExitScene += ExitScene;
		}

		protected virtual void Start()
		{
		}

		protected virtual void ExitScene()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.OnExitScene -= ExitScene;
		}
	}
}
