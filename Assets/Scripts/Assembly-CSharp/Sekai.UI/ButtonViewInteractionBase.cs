using UnityEngine;

namespace Sekai.UI
{
	public abstract class ButtonViewInteractionBase : global::UnityEngine.MonoBehaviour
	{
		private const float FADE_IN_TIME = 0.1f;

		private const float FADE_OUT_TIME = 0.4f;

		protected virtual float FadeInTime => 0.1f;

		protected virtual float FadeOutTime => 0.4f;

		public virtual void OnButtonViewEnabled()
		{
		}

		public virtual void OnButtonViewDisabled()
		{
		}

		public virtual void OnPressed()
		{
		}

		public virtual void OnReleased()
		{
		}

		public virtual void KillFadeTween()
		{
		}

		public virtual void ResetInteraction()
		{
		}
	}
}
