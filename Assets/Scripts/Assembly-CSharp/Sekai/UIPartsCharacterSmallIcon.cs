using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public class UIPartsCharacterSmallIcon : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _assetBundleIconImage;

		[global::UnityEngine.SerializeField]
		private int characterId;

		private string append;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.AreaTimeType, string> _characterGradeDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.AreaTimeType, string>
		{
			{
				AreaTimeType.Memory,
				"g1"
			},
			{
				AreaTimeType.Current,
				"g2"
			}
		};

		private AreaTimeType _areaTimeType;

		public int CharacterId
		{
			get
			{
				return characterId;
			}
			set
			{
				characterId = value;
				UpdateIcon();
			}
		}

		public void Setup(IUIPartsSmallCharacterIconConfiguration configuration)
		{
			if (configuration.UseAssetBundle)
			{
				SetAssetBundleIcon(configuration.CharacterIconAtlas, configuration.IconSpriteName);
				ShowAssetBundleIconImage();
				iconImage.SetActive(active: false);
			}
			else
			{
				iconImage.SpriteName = configuration.IconSpriteName;
				iconImage.SetActive(active: true);
				HideAssetBundleIconImage();
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void UpdateIcon()
		{
			HideAssetBundleIconImage();
			iconImage.SpriteName = GameCharacterSmallIconConfiguration.GetSmallCharacterIconSpriteName(characterId, append, _areaTimeType);
		}

		private void SetAssetBundleIcon(global::UnityEngine.U2D.SpriteAtlas atlas, string spriteName)
		{
			if (!(_assetBundleIconImage == null))
			{
				_assetBundleIconImage.Atlas = atlas;
				_assetBundleIconImage.SpriteName = spriteName;
			}
		}

		private void ShowAssetBundleIconImage()
		{
			if (!(_assetBundleIconImage == null))
			{
				_assetBundleIconImage.SetActive(active: true);
			}
		}

		private void HideAssetBundleIconImage()
		{
			if (!(_assetBundleIconImage == null))
			{
				_assetBundleIconImage.SetActive(active: false);
			}
		}
	}
}
