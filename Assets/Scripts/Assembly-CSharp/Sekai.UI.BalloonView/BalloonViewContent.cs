using UnityEngine;

namespace Sekai.UI.BalloonView
{
	public abstract class BalloonViewContent<T> : global::UnityEngine.MonoBehaviour, IBalloonViewContent where T : BalloonViewData
	{
		protected T data;

		public void SetData(T data)
		{
			this.data = data;
		}

		public virtual void Setup()
		{
			SetContent();
		}

		protected abstract void SetContent();

		public abstract void Close();
	}
}
