using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Rendering;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	public class UIBlurLayerManager : global::UnityEngine.MonoBehaviour
	{
		public enum Mode
		{
			None = -1,
			OnShot,
			Always
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Canvas canvas;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage image;

		private global::System.Threading.CancellationToken cancellationToken;

		private Mode captureMode;

		public Mode CaptureMode
		{
			get
			{
				return captureMode;
			}
			set
			{
				if (captureMode != value)
				{
					global::Sekai.UI.CustomImage customImage = image;
					captureMode = value;
					if (customImage.enabled)
					{
						Enable();
					}
				}
			}
		}

		public bool BlurExecuting { get; set; } = global::Sekai.Rendering.SekaiUIEffectSettings.Blur.IsActive;

		public bool IsEnabledBlurImage => image.enabled;

		public bool IsBlurExecuting => global::Sekai.Rendering.SekaiUIEffectSettings.Blur.IsActive;

		private void Awake()
		{
			image.enabled = false;
			cancellationToken = gameObject.GetCancellationTokenOnDestroy();
		}

		public void SetCanvas(global::UnityEngine.Canvas canvas)
		{
			this.canvas.CopyFrom(canvas);
		}

		public void Enable()
		{
			global::Sekai.Rendering.SekaiUIBlurParameter blur = global::Sekai.Rendering.SekaiUIEffectSettings.Blur;
			if (blur != null)
			{
				StartBlurCaptureAsync(blur, cancellationToken).Forget();
			}
		}

		public void Disable()
		{
			global::Sekai.Rendering.SekaiUIBlurParameter blur = global::Sekai.Rendering.SekaiUIEffectSettings.Blur;
			if (blur != null)
			{
				blur.IsActive = false;
				image.enabled = false;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid StartBlurCaptureAsync(global::Sekai.Rendering.SekaiUIBlurParameter blur, global::System.Threading.CancellationToken cts)
		{
			cts.ThrowIfCancellationRequested();
			image.enabled = true;
			blur.IsActive = true;
			if (captureMode == Mode.OnShot)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame(this, cts);
				blur.IsActive = false;
			}
		}

		private void EndBlurCapture(global::Sekai.Rendering.SekaiUIBlurParameter blur)
		{
			blur.IsActive = false;
		}
	}
}
