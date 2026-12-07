using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public class WorldMapBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform characterRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform backyardRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage backgroundImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newBadge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform bar;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform inverseBar;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> icons;

		private global::UnityEngine.Vector2 iconSize = new global::UnityEngine.Vector2
		{
			x = 84f,
			y = 84f
		};

		private global::UnityEngine.Vector2 backgroundSize = global::UnityEngine.Vector2.zero;

		private int[] nextCharacterIds;

		private bool nextIsNew;

		private void Awake()
		{
			Initialize();
		}

		private void Initialize()
		{
			if (icons == null)
			{
				icons = new global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon>();
				global::UnityEngine.Vector2 sizeDelta = backgroundImage.rectTransform.sizeDelta;
				global::UnityEngine.CanvasGroup canvasGroup = this.canvasGroup;
				backgroundSize.y = sizeDelta.y;
				canvasGroup.alpha = 1f;
				inverseBar.gameObject.SetActive(value: false);
			}
		}

		public void ChangeTo(int[] characterIds, bool isNew)
		{
			nextCharacterIds = characterIds;
			nextIsNew = isNew;
			((global::DG.Tweening.Tweener)global::DG.Tweening.DOTween.To(() => canvasGroup.alpha, (float a) =>
			{
				canvasGroup.alpha = a;
			}, 0f, 0.2f)).OnComplete((global::DG.Tweening.TweenCallback)OnFinishFadeOut);
		}

		private void OnFinishFadeOut()
		{
			Setup(nextCharacterIds, nextIsNew).Forget();
			global::DG.Tweening.DOTween.To(() => canvasGroup.alpha, (float a) =>
			{
				canvasGroup.alpha = a;
			}, 1f, 0.2f);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int[] areaCharacterIds, bool isNew)
		{
			Initialize();
			if (areaCharacterIds == null || areaCharacterIds.Length == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.IUIPartsCharacterIconConfiguration> iconConfigurations = (from character2DId in areaCharacterIds
				select new Character2DModel(character2DId) into character
				where character.CharacterType != Character2DModel.Character2DType.sub_game_character
				select UIPartsCharacterIconConfigurationFactory.Create(character, UIPartsCharacterIcon.Size.WorldMap, AreaTimeType.Current) into iUIPartsCharacterIconConfiguration
				where iUIPartsCharacterIconConfiguration != null
				select iUIPartsCharacterIconConfiguration).ToList();
			iconConfigurations.AddRange(await CreateSubGameCharacterIconConfigurations(areaCharacterIds));
			int count = iconConfigurations.Count;
			float x = iconSize.x;
			global::Sekai.UI.CustomImage customImage = backgroundImage;
			backgroundSize.x = x * (float)count + 36f;
			customImage.rectTransform.sizeDelta = backgroundSize;
			characterRoot.sizeDelta = backgroundSize;
			global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> list = icons;
			global::System.Collections.Generic.List<global::Sekai.IUIPartsCharacterIconConfiguration> list2 = iconConfigurations;
			int num = list.Count + -1;
			int count2;
			while (true)
			{
				count2 = list2.Count;
				if (num + 1 >= count2)
				{
					break;
				}
				UIPartsCharacterIcon uIPartsCharacterIcon = global::CP.GameObjectUtility.Instantiate<UIPartsCharacterIcon>(characterIconPrefab, backyardRoot);
				uIPartsCharacterIcon.IconSize = UIPartsCharacterIcon.Size.WorldMap;
				uIPartsCharacterIcon.GetComponent<global::UnityEngine.RectTransform>().sizeDelta = iconSize;
				icons.Add(uIPartsCharacterIcon);
				list2 = iconConfigurations;
				num++;
			}
			int num2;
			if (count2 >= 1)
			{
				num2 = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> list3 = icons;
					int count3 = list3.Count;
					if (count2 <= count3)
					{
						UIPartsCharacterIcon uIPartsCharacterIcon2 = list3[num2];
						uIPartsCharacterIcon2.transform.SetParent(characterRoot);
						uIPartsCharacterIcon2.Setup(iconConfigurations[num2]);
						count2 = iconConfigurations.Count;
						if (num2 + 1 < count2)
						{
							num2++;
							continue;
						}
						num2++;
						break;
					}
					global::CP.LogUtility.LogError($"アイコン設定情報の個数がアイコン数を超えています > icon count : {count3}, configuration count : {iconConfigurations.Count}");
					break;
				}
			}
			else
			{
				num2 = 0;
			}
			global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> list4 = icons;
			while (num2 < list4.Count)
			{
				list4[num2].transform.SetParent(backyardRoot);
				list4 = icons;
				num2++;
			}
			newBadge.SetActive(isNew);
		}

		public void SetupRealityCollaboWorldView()
		{
			bar.gameObject.SetActive(value: false);
			inverseBar.gameObject.SetActive(value: true);
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = -32f,
				y = -76f
			};
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.IUIPartsCharacterIconConfiguration>> CreateSubGameCharacterIconConfigurations(int[] areaCharacterIds)
		{
			global::System.Collections.Generic.List<global::Sekai.IUIPartsCharacterIconConfiguration> iconConfigurations = new global::System.Collections.Generic.List<global::Sekai.IUIPartsCharacterIconConfiguration>();
			int i = 0;
			int num = 0;
			long num2 = 0L;
			while (num < areaCharacterIds.Length)
			{
				Character2DModel character2D = new Character2DModel(areaCharacterIds[(nint)num2]);
				Character2DModel character2DModel = character2D;
				if (character2DModel.CharacterType == Character2DModel.Character2DType.sub_game_character)
				{
					global::UnityEngine.U2D.SpriteAtlas spriteAtlas = await AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.U2D.SpriteAtlas>(AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(character2DModel.CharacterIconAssetBundleName), "CharacterIconAtlas");
					bool flag = spriteAtlas == null;
					Character2DModel character2DModel2 = character2D;
					if (flag)
					{
						global::CP.LogUtility.LogError("atlasがロードできません " + character2DModel2.CharacterIconAssetBundleName);
					}
					else
					{
						iconConfigurations.Add(UIPartsCharacterIconConfigurationFactory.Create(character2DModel2, UIPartsCharacterIcon.Size.WorldMap, AreaTimeType.Current, spriteAtlas));
					}
				}
				int num3 = i;
				i = num3 + 1;
				num = num3 + 1;
				num2 = (uint)(num3 + 1);
			}
			return iconConfigurations;
		}
	}
}
