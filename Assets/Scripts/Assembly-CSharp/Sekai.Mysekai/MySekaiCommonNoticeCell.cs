using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class MySekaiCommonNoticeCell : global::UnityEngine.MonoBehaviour, ISlideNoticeCell
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh messageText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader iconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconAtlasImage;

		private string _seName;

		public void Setup(NoticeViewDataBase viewDataBase)
		{
			if (viewDataBase != null && viewDataBase is MySekaiCommonNoticeViewData && viewDataBase is MySekaiCommonNoticeViewData mySekaiCommonNoticeViewData)
			{
				messageText.text = mySekaiCommonNoticeViewData.Description;
				global::uPalette.Generated.ColorEntry textColor = mySekaiCommonNoticeViewData.TextColor;
				messageText.color = global::Sekai.PaletteUtility.GetColor(textColor);
				_seName = mySekaiCommonNoticeViewData.SeName;
				if (string.IsNullOrEmpty(mySekaiCommonNoticeViewData.AtlasName))
				{
					LoadItemImage(mySekaiCommonNoticeViewData).Forget();
				}
				else
				{
					LoadFromAtlas(mySekaiCommonNoticeViewData);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadItemImage(MySekaiCommonNoticeViewData viewData)
		{
			if (iconLoader != null)
			{
				iconLoader.gameObject.SetActive(value: true);
			}
			if (iconAtlasImage != null)
			{
				iconAtlasImage.gameObject.SetActive(value: false);
			}
			iconLoader.RawImage.color = global::Sekai.PaletteUtility.GetColor(viewData.ImageColor);
			global::UnityEngine.Vector2 imageSize = viewData.ImageSize;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			if (!((imageSize.x - zero.x) * (imageSize.x - zero.x) + (imageSize.y - zero.y) * (imageSize.y - zero.y) < 9.9999994E-11f))
			{
				iconLoader.RawImage.rectTransform.sizeDelta = viewData.ImageSize;
			}
			_seName = viewData.SeName;
			await iconLoader.LoadAsync(viewData.ImageAssetBundleName, viewData.ImageResourceName);
		}

		private void LoadFromAtlas(MySekaiCommonNoticeViewData viewData)
		{
			global::UnityEngine.U2D.SpriteAtlas spriteAtlas = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadResource<global::UnityEngine.U2D.SpriteAtlas>("Common/Atlas/CommonAtlas");
			object[] args;
			string formatMessage;
			if (spriteAtlas == null)
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "[MySekaiCommonNoticeCell] CommonAtlas is null";
			}
			else
			{
				if (iconAtlasImage != null)
				{
					iconAtlasImage.gameObject.SetActive(value: true);
				}
				if (iconLoader != null)
				{
					iconLoader.gameObject.SetActive(value: false);
				}
				if (iconAtlasImage != null)
				{
					iconAtlasImage.Atlas = spriteAtlas;
					iconAtlasImage.SpriteName = viewData.ImageResourceName;
					global::uPalette.Generated.ColorEntry imageColor = viewData.ImageColor;
					iconAtlasImage.color = global::Sekai.PaletteUtility.GetColor(imageColor);
					global::UnityEngine.Vector2 imageSize = viewData.ImageSize;
					global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
					if (!((imageSize.x - zero.x) * (imageSize.x - zero.x) + (imageSize.y - zero.y) * (imageSize.y - zero.y) < 9.9999994E-11f))
					{
						iconAtlasImage.rectTransform.sizeDelta = viewData.ImageSize;
					}
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "[MySekaiCommonNoticeCell] iconAtlasImageがPrefabに設定されていません。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public void Open()
		{
			if (!string.IsNullOrEmpty(_seName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(_seName);
			}
		}

		public void Close()
		{
		}

		public void Sleep()
		{
			gameObject.SetActive(value: false);
		}

		public void Wakeup()
		{
			gameObject.SetActive(value: true);
		}
	}
}
