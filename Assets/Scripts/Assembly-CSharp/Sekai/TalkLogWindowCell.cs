using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public class TalkLogWindowCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			private const UIPartsCharacterIcon.Size IconSize = UIPartsCharacterIcon.Size.L;

			public int Character2dId { get; set; }

			public string ViewName { get; set; }

			public string VoiceId { get; set; }

			public string BodyText { get; set; }

			public int BookmarkSequenceId { get; set; }

			public IUIPartsCharacterIconConfiguration CharacterIconConfiguration { get; }

			public ViewData(int character2dId, string viewName, string voiceId, string bodyText, int bookmarkSequenceId)
			{
				Character2dId = character2dId;
				ViewName = viewName;
				VoiceId = voiceId;
				BodyText = bodyText;
				BookmarkSequenceId = bookmarkSequenceId;
				int num = Character2dId;
				if (num != 0)
				{
					Character2DModel character2DModel = new Character2DModel(num);
					CharacterIconConfiguration = UIPartsCharacterIconConfigurationFactory.Create(character2DModel, UIPartsCharacterIcon.Size.L, AreaTimeType.Current, character2DModel.IsUseCharacterIconAssetBundle ? LoadCharacterIconAtlas(character2DModel) : null);
				}
				else
				{
					CharacterIconConfiguration = new MobCharacterIconConfiguration(UIPartsCharacterIcon.Size.L);
				}
			}

			private global::UnityEngine.U2D.SpriteAtlas LoadCharacterIconAtlas(Character2DModel character2D)
			{
				CharacterIconAtlasAssetBundleInfo characterIconAtlasAssetBundleInfo = new CharacterIconAtlasAssetBundleInfo(character2D);
				return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.U2D.SpriteAtlas>(characterIconAtlasAssetBundleInfo.AtlasAssetBundleName, characterIconAtlasAssetBundleInfo.AtlasFileName);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh bodyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh bodyOutlineText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage balloonBackground;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton voiceButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject iconStop;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject iconPlay;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh characterNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh characterNameOutlineText;

		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon characterIcon;

		private global::UnityEngine.Vector2 contentSize = global::UnityEngine.Vector2.zero;

		private ViewData data;

		private uint voicePlayBackId;

		public void Setup(ViewData data)
		{
			this.data = data;
			bodyText.text = data.BodyText;
			characterNameText.text = data.ViewName;
			UpdateBodyOutlineText();
			UpdateNameOutlineText();
			characterIcon.Setup(data.CharacterIconConfiguration);
			bool flag = string.IsNullOrEmpty(data.VoiceId);
			voiceButton.gameObject.SetActive(!flag);
			voicePlayBackId = 0u;
			bool flag2 = string.IsNullOrEmpty(data.VoiceId);
			global::UnityEngine.GameObject gameObject = voiceButton.gameObject;
			if (flag2)
			{
				gameObject.SetActive(value: false);
			}
			else
			{
				gameObject.SetActive(value: true);
				voiceButton.onClick.RemoveAllListeners();
				voiceButton.onClick.AddListener(OnClickVoiceButton);
			}
			UpdateVoiceIcon();
		}

		public void UpdateView()
		{
			ViewData viewData = data;
			characterIcon.Setup(viewData.CharacterIconConfiguration);
		}

		private void OnClickVoiceButton()
		{
			uint num = voicePlayBackId;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
			voicePlayBackId = ((num == 0) ? global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(data.VoiceId, 1f, null, OnFinishVoice) : 0u);
			UpdateVoiceIcon();
		}

		private void OnFinishVoice()
		{
			voicePlayBackId = 0u;
			UpdateVoiceIcon();
		}

		private void UpdateVoiceIcon()
		{
			if (!(iconPlay == null) && !(iconStop == null))
			{
				global::UnityEngine.GameObject gameObject = iconPlay;
				uint num = voicePlayBackId;
				global::UnityEngine.GameObject gameObject2 = gameObject.gameObject;
				global::UnityEngine.GameObject gameObject3;
				bool active;
				if (num != 0)
				{
					gameObject2.SetActive(value: false);
					gameObject3 = iconStop.gameObject;
					active = true;
				}
				else
				{
					gameObject2.SetActive(value: true);
					gameObject3 = iconStop.gameObject;
					active = false;
				}
				gameObject3.SetActive(active);
			}
		}

		private void UpdateBodyOutlineText()
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = bodyText;
			bodyOutlineText.text = customTextMesh.text;
		}

		private void UpdateNameOutlineText()
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = characterNameText;
			characterNameOutlineText.text = customTextMesh.text;
		}
	}
}
