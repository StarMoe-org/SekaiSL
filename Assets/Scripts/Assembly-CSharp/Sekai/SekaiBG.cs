using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SekaiBG : global::UnityEngine.MonoBehaviour
	{
		public enum Status
		{
			None,
			Showing,
			Show,
			Closing
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage background;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem triParticle;

		private global::System.Action onFinishShow;

		private global::System.Action onShowUI;

		private global::System.Action onFinisHidden;

		private Status status;

		public bool IsActive => status != Status.None;

		public bool IsDuringTransition
		{
			get
			{
				Status status = this.status;
				if (status == Status.Showing)
				{
					return true;
				}
				return status == Status.Closing;
			}
		}

		public Status CurrentStatus => status;

		public void Initialize()
		{
			float x = ScreenManager.Instance.ContentSize.x;
			ScreenManager instance = ScreenManager.Instance;
			global::Sekai.UI.CustomRawImage customRawImage = background;
			float y = instance.ContentSize.y;
			global::UnityEngine.Vector2 sizeDelta = customRawImage.rectTransform.sizeDelta;
			global::UnityEngine.Vector2 sizeDelta2 = background.rectTransform.sizeDelta;
			float num;
			if (!(x / y > sizeDelta.x / sizeDelta2.y))
			{
				num = 1f;
			}
			else
			{
				ScreenManager instance2 = ScreenManager.Instance;
				global::Sekai.UI.CustomRawImage customRawImage2 = background;
				num = instance2.ContentSize.x / customRawImage2.rectTransform.sizeDelta.x;
			}
			if (background != null)
			{
				background.transform.localScale = new global::UnityEngine.Vector3
				{
					x = num,
					y = num,
					z = 1f
				};
			}
			gameObject.SetActive(value: false);
			status = Status.None;
		}

		public void Transition()
		{
		}

		public void Destroy()
		{
		}

		private void OnFinishedLoadBG(AssetBundleLoader loader)
		{
		}

		public void Show(global::System.Action onFinished, global::System.Action onShowUI)
		{
			status = Status.Showing;
			onFinishShow = onFinished;
			transform.localPosition = global::UnityEngine.Vector3.zero;
			this.onShowUI = onShowUI;
			gameObject.SetActive(value: true);
			this.onShowUI?.Invoke();
			global::System.Action action = onFinishShow;
			status = Status.Show;
			action?.Invoke();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnShowUI()
		{
			onShowUI?.Invoke();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFinishShow()
		{
			global::System.Action action = onFinishShow;
			status = Status.Show;
			action?.Invoke();
		}

		public void Hidden(global::System.Action onFinished)
		{
			status = Status.Closing;
			transform.localPosition = global::UnityEngine.Vector3.zero;
			onFinisHidden = onFinished;
			onFinisHidden?.Invoke();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFinishHidden()
		{
			status = Status.None;
			gameObject.SetActive(value: false);
			onFinisHidden?.Invoke();
		}
	}
}
