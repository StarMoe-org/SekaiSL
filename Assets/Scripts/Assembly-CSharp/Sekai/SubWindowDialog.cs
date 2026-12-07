using System;
using System.Threading;
using Beebyte.Obfuscator;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SubWindowDialog : DialogBase
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh messageBodyText;

		[global::UnityEngine.SerializeField]
		protected SubWindowComponent subWindowComponent;

		[global::UnityEngine.SerializeField]
		protected SubWindowAnimationBase animation;

		protected bool isDisplayed;

		private global::System.Action onClose;

		public override bool EnableBlur => false;

		protected bool IsMessageEmpty => string.IsNullOrEmpty(messageBodyText.Text);

		public virtual void Initialize(string messageBody, global::System.Action onClose, bool allowCloseExternal)
		{
			Initialize(DialogSize.Manual, allowCloseExternal);
			SetMessageBodyText(messageBody);
			SubWindowComponent subWindowComponent = this.subWindowComponent;
			subWindowComponent.SetCallback(CloseProcess);
			subWindowComponent.SetBackPanel();
			this.onClose = onClose;
		}

		public void SetOpenSE(OpenSE openSE)
		{
			base.openSE = openSE;
		}

		protected void SetMessageBodyText(string messageBody)
		{
			if (!(messageBodyText == null))
			{
				messageBodyText.SetText(messageBody);
			}
		}

		protected override void InitializeAnimation()
		{
			if (animation != null)
			{
				animation.InitializeAnimation();
			}
			if (fillCover != null)
			{
				fillCover.FillColor = ColorUtility.BLACK_ALPHA_0;
			}
		}

		protected override void OpenAnimation()
		{
			OpenAnimationAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OpenAnimationAsync()
		{
			await ShowAsync();
			OnFinishOpenAnimation();
		}

		protected override void CloseAnimation()
		{
			CloseAnimationAsync(gameObject.GetCancellationTokenOnDestroy()).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask CloseAnimationAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await HideAsync(ct);
			ct.ThrowIfCancellationRequested();
			Destroy();
		}

		public virtual void Show()
		{
			ShowAsync().Forget();
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask ShowAsync()
		{
			isDisplayed = true;
			SetCanvasGroup(isActive: true);
			if (animation != null)
			{
				await animation.OpenAnimation();
			}
		}

		public virtual void Hide()
		{
			HideAsync().Forget();
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask HideAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			isDisplayed = false;
			SetCanvasGroup(isActive: false);
			if (animation != null)
			{
				await animation.CloseAnimation(ct);
			}
		}

		public void HideImmediately()
		{
			isDisplayed = false;
			SetCanvasGroup(isActive: false);
			if (animation != null)
			{
				animation.CloseImmediately();
			}
		}

		protected void SetDisplayed(bool isActive)
		{
			isDisplayed = isActive;
			SetCanvasGroup(isActive);
		}

		protected virtual void SetCanvasGroup(bool isActive)
		{
			canvasGroup.interactable = isActive;
			canvasGroup.blocksRaycasts = isActive;
		}

		protected override void OnCloseExternal()
		{
			base.OnCloseExternal();
			CloseProcess();
		}

		protected override void OnHardwareBackKeyProcess()
		{
			CloseProcess();
		}

		protected virtual void CloseProcess()
		{
			Close();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			onClose?.Invoke();
			base.Close();
		}
	}
}
