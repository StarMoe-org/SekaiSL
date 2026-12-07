using UnityEngine;

namespace CP
{
	public interface ISingletonMonoBehaviour
	{
		global::UnityEngine.MonoBehaviour MonoBehaviour { get; }

		void SetupInstance();

		void OnFinalize();
	}
}
