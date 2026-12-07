using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class LoadingBackgroundViewBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _backgroundImage;

		protected global::UnityEngine.Texture2D _backgroundTexture2D;

		protected abstract string BackgroundImagePath { get; }

		public void Setup()
		{
			Load();
			SetImage();
		}

		public virtual void Unload()
		{
			_backgroundImage.texture = null;
			global::UnityEngine.Resources.UnloadAsset(_backgroundTexture2D);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		protected virtual void SetImage()
		{
			_backgroundImage.texture = _backgroundTexture2D;
		}

		protected virtual void Load()
		{
			_backgroundTexture2D = global::UnityEngine.Resources.Load<global::UnityEngine.Texture2D>(BackgroundImagePath);
		}
	}
}
