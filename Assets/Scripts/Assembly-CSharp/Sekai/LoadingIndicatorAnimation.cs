using UnityEngine;

namespace Sekai
{
	public class LoadingIndicatorAnimation : global::UnityEngine.MonoBehaviour
	{
		public enum State
		{
			Loading,
			Complete
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		private State currentState;

		public void PlayAnimation(float progress)
		{
			if (currentState != (State)(((progress > 0.98f) ? 1 : 0) & 1))
			{
				animator.Play((!(progress > 0.98f)) ? "clip_UIPartsDownloadIndicator" : "clip_UIPartsDownloadIndicator_complete");
				currentState = (State)(((progress > 0.98f) ? 1 : 0) & 1);
			}
		}
	}
}
