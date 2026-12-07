using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CharacterProfileContent : global::UnityEngine.MonoBehaviour
	{
		public enum AnimationType
		{
			Next,
			Prev
		}

		private const string CHARACTER_TRIM_BASE = "chr_trim_";

		private const string CHARACTER_LABEL_BASE = "chr_v_lb_";

		private const string CHARACTER_BG_BASE = "bg_";

		private readonly global::UnityEngine.Vector3 CHARACTER_IMAGE_POSITION;

		private readonly global::UnityEngine.Vector3 VSINGER_IMAGE_POSITION;

		[global::UnityEngine.SerializeField]
		private CharacterProfileBaseView characterProfileBaseView;

		[global::UnityEngine.SerializeField]
		private CharacterProfileBaseView vsProfileBaseView;

		[global::UnityEngine.SerializeField]
		private CharacterProfileUnitBaseView unitBaseView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader characterLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader nameLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader lineNameLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh cv;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh school;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh schoolYear;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh hobby;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh specialSkill;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh favoriteFood;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh hatedFood;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh weak;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh birthday;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh height;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterOnlyContentRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh introduction;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage profileStoryBase;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton storyButton;

		

		[global::UnityEngine.SerializeField]
		private UIPartsLogoThumbnail logoThumbnail;

		private APICoreParam episodeApiParam;

		private global::Sekai.Service.StoryDataService storyDataService;

		public MasterCharacterProfile masterCharacterProfile { get; private set; }

		public void Initialize()
		{
			
			storyDataService = new global::Sekai.Service.StoryDataService();
		}

		public void Setup(MasterCharacterProfile profile)
		{
			masterCharacterProfile = profile;
			MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(profile.characterId);
			global::UnityEngine.GameObject gameObject = characterOnlyContentRoot;
			UnitType unitType = masterGameCharacter.UnitType;
			gameObject.SetActive(unitType != UnitType.piapro);
			global::UnityEngine.Transform transform = characterLoader.transform;
			if (unitType == UnitType.piapro)
			{
				transform.localPosition = VSINGER_IMAGE_POSITION;
			}
			else
			{
				transform.localPosition = CHARACTER_IMAGE_POSITION;
				cv.text = profile.characterVoice;
				school.text = profile.school;
				schoolYear.text = profile.schoolYear;
				hobby.text = profile.hobby;
				specialSkill.text = profile.specialSkill;
				favoriteFood.text = profile.favoriteFood;
				hatedFood.text = profile.hatedFood;
				weak.text = profile.weak;
				string text = masterGameCharacter.UnitType.ToString();
			}
			SetupCharacterBaseView(profile.characterId, unitType == UnitType.piapro);
			unitBaseView.Setup(masterGameCharacter);
			characterLoader.LoadSync(AssetBundleNames.GetCharacterTrimAssetBundlelName(), "chr_trim_" + profile.characterId, () =>
			{
				characterLoader.GetComponent<global::Sekai.UI.CustomRawImage>().SetNativeSize();
			});
			nameLoader.LoadSync(AssetBundleNames.GetCharacterLabelVerticalAssetBundlelName(), "chr_v_lb_" + profile.characterId, () =>
			{
				nameLoader.GetComponent<global::Sekai.UI.CustomRawImage>().SetNativeSize();
			});
			lineNameLoader.LoadSync(AssetBundleNames.GetCharacterFullNameLineAssetBundleName(), AssetBundleNames.GetCharacterFullNameLineFileName(profile.characterId), () =>
			{
				lineNameLoader.GetComponent<global::Sekai.UI.CustomRawImage>().SetNativeSize();
			});
			birthday.text = profile.birthday;
			height.text = profile.height;
			string value = profile.introduction;
			introduction.text = value.ChangeNonBreakingSpace();
			logoThumbnail.Setup(masterGameCharacter.UnitType, LogoThumbnailSize.SmailOutline);
			UpdateStoryButtonState();
			
			storyButton.CustomButton.RemoveAllAndAddListener(OnClickStoryButton);
		}

		private void SetupCharacterBaseView(int characterId, bool isVSinger)
		{
			this.characterProfileBaseView.Hide();
			vsProfileBaseView.Hide();
			CharacterProfileBaseView characterProfileBaseView = ((!isVSinger) ? this.characterProfileBaseView : vsProfileBaseView);
			characterProfileBaseView.Setup(characterId);
			characterProfileBaseView.Show();
		}

		private void UpdateStoryButtonState()
		{
			
			
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickStoryButton()
		{
			ShowStoryDialog();
		}

		private async void ShowStoryDialog()
		{
			StoryReadConfirmDialog storyReadConfirmDialog = ScreenManager.Instance.Show1ButtonDialog<StoryReadConfirmDialog>(DialogType.StoryReadConfirmDialog, "WORD_EPISODE_READ", "MSG_EPISODE_READ_CONFIRM", "WORD_CANCEL", null);
			UserEpisodeStatus characterProfileEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterProfileEpisodeStatus(masterCharacterProfile.characterId);
			switch (await storyReadConfirmDialog.SetupAsync(characterProfileEpisodeStatus.StoryType, characterProfileEpisodeStatus.episodeId, masterCharacterProfile.scenarioId, AssetBundleNames.GetProfileStoryScenarioBundleName(), AssetBundleNames.GetProfileStoryVoiceBundleName(masterCharacterProfile.scenarioId), false))
			{
			case StoryReadConfirmDialog.ConfirmResult.WithVoice:
				PlayScenario(existsVoice: true);
				break;
			case StoryReadConfirmDialog.ConfirmResult.WithoutVoice:
				PlayScenario(existsVoice: false);
				break;
			}
		}

		private void PlayScenario(bool existsVoice)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.HideScreen();
			}
			bool isActiveWorldMap = false;
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Worldmap))
			{
				
				isActiveWorldMap = true;
			}
			ScreenManager.Instance.ActiveArea(isActive: false);
			ScreenManager.Instance.AddScreen(MenuScreenType.Scenario);
			ScreenManager.Instance.HideBackground(null, isPlayArea: false);
			ScreenManager.Instance.FadeOutLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			
			UserEpisodeStatus episodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterProfileEpisodeStatus(masterCharacterProfile.characterId);
			
			
			
			
			
			episodeApiParam = null;
			
		}

		private void OnExitStartScenario()
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.ShowScreen();
			}
			StartCoroutine(OnExitStartScenarioCore());
		}

		private global::System.Collections.IEnumerator OnExitStartScenarioCore()
		{
			ScreenManager.Instance.PlayArea();
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.Common);
			ScreenManager.Instance.FadeInLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			if (episodeApiParam != null)
			{
				APIManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance;
				while (instance.IsExecutingAPI(episodeApiParam.ApiID))
				{
					yield return null;
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance;
				}
			}
		}

		private void ExecuteEpisodeAPI()
		{
			
			
		}

		private void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
		{
			if (apiCore == null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		private void OnExitedScenario()
		{
			OnExitedScenarioCore();
		}

		private async void OnExitedScenarioCore()
		{
			if (episodeApiParam != null)
			{
				while (global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingAPI(episodeApiParam.ApiID))
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
			}
			
		}

		public void UnloadAssets()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(AssetBundleNames.GetCharacterTrimAssetBundlelName());
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(AssetBundleNames.GetCharacterLabelVerticalAssetBundlelName());
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(AssetBundleNames.GetUnitBackgroundAssetBundleName());
			
		}

		private void StoryEndLogCallBack(UserStoryLogSetting setting)
		{
			storyDataService.SendLog(setting).Forget();
		}

		public CharacterProfileContent()
		{
			CHARACTER_IMAGE_POSITION.x = -594f;
			CHARACTER_IMAGE_POSITION.y = -85f;
			CHARACTER_IMAGE_POSITION.z = 0f;
			VSINGER_IMAGE_POSITION.x = -300f;
			VSINGER_IMAGE_POSITION.y = -85f;
			VSINGER_IMAGE_POSITION.z = 0f;
		}
	}
}
