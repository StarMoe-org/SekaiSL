using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCharacterIcon : global::Sekai.UI.ListViewItem
	{
		public enum Size
		{
			S,
			SM,
			M,
			L,
			WorldMap,
			AreaExp,
			Shop,
			GachaMemberDetail,
			Manual
		}

		public enum ViewMode
		{
			Character,
			Mob,
			Direct
		}

		private readonly global::UnityEngine.Vector3 SIZE_S;

		private readonly global::UnityEngine.Vector3 SIZE_SM;

		private readonly global::UnityEngine.Vector3 SIZE_M;

		private readonly global::UnityEngine.Vector3 SIZE_L;

		private readonly global::UnityEngine.Vector3 SIZE_SHOP;

		private readonly global::UnityEngine.Vector3 SIZE_WORLDMAP;

		private readonly global::UnityEngine.Vector3 SIZE_AREAEXP;

		private readonly global::UnityEngine.Vector3 SIZE_GACHAMEMBERDETAIL;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _assetBundleIconImage;

		[global::UnityEngine.SerializeField]
		private int characterId;

		[global::UnityEngine.SerializeField]
		private Size iconSize;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject grayMaskObj;

		private ViewMode viewMode;

		private AreaTimeType _areaTimeType;

		private IUIPartsCharacterIconConfiguration _configuration;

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

		public Size IconSize
		{
			get
			{
				return iconSize;
			}
			set
			{
				iconSize = value;
				UpdateSize();
			}
		}

		public void Setup(IUIPartsCharacterIconConfiguration configuration)
		{
			_configuration = configuration;
			frameImage.enabled = false;
			characterId = _configuration.Character2DId;
			SetupIconSprite();
			iconSize = _configuration.IconSize;
			UpdateSize();
		}

		public void ApplySerializeFieldIconSettings()
		{
			UpdateIcon();
			UpdateSize();
		}

		[global::System.ObsoleteAttribute("Use Setup(IUIPartsCharacterIconConfiguration configuration)")]
		public void Setup(int characterId, Size size)
		{
			frameImage.enabled = false;
			viewMode = ViewMode.Character;
			this.characterId = characterId;
			UpdateIcon();
			iconSize = size;
			UpdateSize();
			_areaTimeType = AreaTimeType.Current;
		}

		[global::System.ObsoleteAttribute("Use Setup(IUIPartsCharacterIconConfiguration configuration)")]
		public void Setup(int characterId, global::UnityEngine.Color color)
		{
			viewMode = ViewMode.Character;
			this.characterId = characterId;
			UpdateIcon();
			Setup(color);
		}

		[global::System.ObsoleteAttribute("Use Setup(IUIPartsCharacterIconConfiguration configuration)")]
		public void Setup(int characterId, Size size, global::UnityEngine.Color color)
		{
			Setup(characterId, size);
			Setup(color);
		}

		[global::System.ObsoleteAttribute("Use Setup(IUIPartsCharacterIconConfiguration configuration)")]
		public void Setup(int characterId, Size size, SupportUnitType supportUnitType, UnitType unitType)
		{
			_areaTimeType = AreaTimeType.Current;
			if (supportUnitType == SupportUnitType.full)
			{
				frameImage.enabled = false;
				global::Sekai.UI.CustomImage customImage;
				string spriteName;
				if ((uint)(unitType + -2) <= 4u)
				{
					this.characterId = characterId;
					viewMode = ViewMode.Direct;
					customImage = iconImage;
					spriteName = GameCharacterIconConfiguration.GetGameCharacterMikuIconName(characterId, unitType, AreaTimeType.Current);
				}
				else
				{
					viewMode = ViewMode.Character;
					this.characterId = characterId;
					customImage = iconImage;
					spriteName = GameCharacterIconConfiguration.GetGameCharacterIconName(characterId, AreaTimeType.Current);
				}
				customImage.SpriteName = spriteName;
				iconSize = size;
				UpdateSize();
				_areaTimeType = AreaTimeType.Current;
			}
			else
			{
				Setup(characterId, size);
			}
		}

		public void Empty()
		{
			iconImage.SpriteName = "chr_ts_empty";
		}

		public void Mob()
		{
			global::Sekai.UI.CustomImage customImage = iconImage;
			viewMode = ViewMode.Mob;
			customImage.SpriteName = "chr_ts_mob";
		}

		public void Mob(Size size)
		{
			Mob();
			iconSize = size;
			UpdateSize();
		}

		private void Awake()
		{
			iconImage.SetActive(active: true);
			HideAssetBundleIconImage();
		}

		protected internal void UpdateIcon()
		{
			switch (viewMode)
			{
			case ViewMode.Character:
			{
				int num = characterId;
				if (num != 0)
				{
					iconImage.SpriteName = GameCharacterIconConfiguration.GetGameCharacterIconName(num, _areaTimeType);
				}
				else
				{
					Empty();
				}
				break;
			}
			case ViewMode.Mob:
				Mob();
				break;
			}
		}

		internal void UpdateSize()
		{
			Size size = iconSize;
			if ((uint)size > 7u)
			{
				return;
			}
			global::UnityEngine.Transform transform;
			float z;
			float x;
			float y;
			switch (size)
			{
			case Size.GachaMemberDetail:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_GACHAMEMBERDETAIL.z;
				x = SIZE_GACHAMEMBERDETAIL.x;
				y = SIZE_GACHAMEMBERDETAIL.y;
				break;
			case Size.Shop:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_SHOP.z;
				x = SIZE_SHOP.x;
				y = SIZE_SHOP.y;
				break;
			case Size.AreaExp:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_AREAEXP.z;
				x = SIZE_AREAEXP.x;
				y = SIZE_AREAEXP.y;
				break;
			case Size.WorldMap:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_WORLDMAP.z;
				x = SIZE_WORLDMAP.x;
				y = SIZE_WORLDMAP.y;
				break;
			case Size.L:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_L.z;
				x = SIZE_L.x;
				y = SIZE_L.y;
				break;
			case Size.M:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_M.z;
				x = SIZE_M.x;
				y = SIZE_M.y;
				break;
			case Size.SM:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_SM.z;
				x = SIZE_SM.x;
				y = SIZE_SM.y;
				break;
			default:
				transform = base.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				z = SIZE_S.z;
				x = SIZE_S.x;
				y = SIZE_S.y;
				break;
			}
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public void SetGrayMask(bool flag)
		{
			grayMaskObj.SetActive(flag);
		}

		private void Setup(int characterId)
		{
			viewMode = ViewMode.Character;
			this.characterId = characterId;
			UpdateIcon();
		}

		private void Setup(global::UnityEngine.Color color)
		{
			frameImage.enabled = true;
			frameImage.color = color;
		}

		private void Setup(Size size)
		{
			iconSize = size;
			UpdateSize();
		}

		private void SetAreaTimeType(AreaTimeType areaTimeType)
		{
			_areaTimeType = areaTimeType;
		}

		private void SetupIconSprite()
		{
			bool useAssetBundle = _configuration.UseAssetBundle;
			global::Sekai.UI.CustomImage customImage = iconImage;
			if (useAssetBundle)
			{
				customImage.Hide();
				ShowAssetBundleIconImage();
				SetAssetBundleIcon();
			}
			else
			{
				customImage.Show();
				IUIPartsCharacterIconConfiguration configuration = _configuration;
				iconImage.SpriteName = configuration.IconSpriteName;
				HideAssetBundleIconImage();
			}
		}

		private void SetAssetBundleIcon()
		{
			if (!(_assetBundleIconImage == null))
			{
				IUIPartsCharacterIconConfiguration configuration = _configuration;
				_assetBundleIconImage.Atlas = configuration.CharacterIconAtlas;
				IUIPartsCharacterIconConfiguration configuration2 = _configuration;
				_assetBundleIconImage.SpriteName = configuration2.IconSpriteName;
			}
		}

		private void ShowAssetBundleIconImage()
		{
			if (!(_assetBundleIconImage == null))
			{
				_assetBundleIconImage.Show();
			}
		}

		public void HideAssetBundleIconImage()
		{
			if (!(_assetBundleIconImage == null))
			{
				_assetBundleIconImage.Hide();
			}
		}

		public UIPartsCharacterIcon()
		{
			SIZE_M.z = 1f;
			SIZE_S.x = 0.3f;
			SIZE_S.y = 0.3f;
			SIZE_S.z = 1f;
			SIZE_SM.x = 0.5f;
			SIZE_SM.y = 0.5f;
			SIZE_SM.z = 1f;
			SIZE_M.x = 0.6718f;
			SIZE_M.y = 0.6718f;
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			SIZE_SHOP.x = 0.4f;
			SIZE_SHOP.y = 0.4f;
			SIZE_SHOP.z = 1f;
			SIZE_WORLDMAP.x = 0.62f;
			SIZE_WORLDMAP.y = 0.62f;
			SIZE_WORLDMAP.z = 1f;
			SIZE_AREAEXP.x = 0.54f;
			SIZE_AREAEXP.y = 0.54f;
			SIZE_L = one;
			SIZE_AREAEXP.z = 1f;
			SIZE_GACHAMEMBERDETAIL.x = 0.6875f;
			SIZE_GACHAMEMBERDETAIL.y = 0.6875f;
			SIZE_GACHAMEMBERDETAIL.z = 1f;
		}
	}
}
