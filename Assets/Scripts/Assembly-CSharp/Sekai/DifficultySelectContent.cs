using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DifficultySelectContent : global::UnityEngine.MonoBehaviour
	{
		private enum ViewMode
		{
			Default,
			Append
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon releaseConditionsBalloon;

		[global::UnityEngine.SerializeField]
		private DifficultySelect difficultySelect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _changeModeButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _changeModeEffectImagees;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] _viewRootList;

		private global::System.Action<global::Sekai.MusicDifficulty> onClickDifficulty;

		private global::System.Action<global::Sekai.MusicDifficulty> onClickChangeMusicScore;

		private MasterMusicAllModel masterMusicAllModel;

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> _selectedMusicScoreDic;

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> _selectableMusicScoreListDic;

		private ViewMode _viewMode;

		private MusicDifficulty _selectedDefaultDifficulty = MusicDifficulty.easy;

		private MusicDifficulty[] _allowedDifficulties;

		public global::System.Action<global::Sekai.MusicDifficulty> OnClickDifficulty
		{
			set
			{
				onClickDifficulty = value;
			}
		}

		public global::System.Action<global::Sekai.MusicDifficulty> OnClickChangeMusicScore
		{
			set
			{
				onClickChangeMusicScore = value;
			}
		}

		private void Awake()
		{
			global::Sekai.UI.CustomButton[] changeModeButtons = _changeModeButtons;
			if (changeModeButtons.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				changeModeButtons[(nint)num].RemoveAllAndAddListener(ChangeViewMode);
				if (num + 1L >= changeModeButtons.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Setup(int musicId, MusicDifficulty defaultDifficulty, MusicDifficulty[] allowedDifficulties = null, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectMusicScoreDic = null, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> selectableMusicScoreListDic = null)
		{
			masterMusicAllModel = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId));
			_allowedDifficulties = allowedDifficulties;
			difficultySelect.SetAllowedDifficulties(_allowedDifficulties);
			_selectedMusicScoreDic = selectMusicScoreDic;
			_selectableMusicScoreListDic = selectableMusicScoreListDic;
			releaseConditionsBalloon.Initialize();
			difficultySelect.OnClickDifficulty = (MusicDifficulty difficulty) =>
			{
				SetDefaultDifficulty(difficulty);
				onClickDifficulty(difficulty);
			};
			difficultySelect.OnClickChangeMusicScoreAction = (MusicDifficulty difficulty) =>
			{
				onClickChangeMusicScore?.Invoke(difficulty);
			};
			Refresh(defaultDifficulty);
		}

		public void SetupEmpty(MusicDifficulty musicDifficulty)
		{
			difficultySelect.SetupEmpty(musicDifficulty);
			difficultySelect.OnClickDifficulty = (MusicDifficulty difficulty) =>
			{
				SetDefaultDifficulty(difficulty);
				onClickDifficulty(difficulty);
			};
			SetActiveChangeModeButton(isActive: true);
		}

		public void SetupShuffleView(MusicDifficulty musicDifficulty)
		{
			difficultySelect.SetupEmpty(musicDifficulty, isSelectable: false);
			SetActiveChangeModeButton(isActive: false);
		}

		public void Refresh(MusicDifficulty defaultDifficulty)
		{
			MasterMusicAllModel masterMusicAllModel = this.masterMusicAllModel;
			if (masterMusicAllModel != null)
			{
				SetMusicData(masterMusicAllModel.Id, defaultDifficulty);
			}
			else
			{
				SetupEmpty(defaultDifficulty);
			}
			SetupViewMode(defaultDifficulty);
			ApplyAllowedDifficulties();
		}

		private void SetupViewMode(MusicDifficulty musicDifficulty)
		{
			if (musicDifficulty.IsAppend())
			{
				_viewMode = ViewMode.Append;
			}
			else
			{
				_viewMode = ViewMode.Default;
				SetDefaultDifficulty(musicDifficulty);
			}
			SetupViewRoot();
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> selectableMusicScoreListDic = _selectableMusicScoreListDic;
			bool flag2;
			if (selectableMusicScoreListDic != null)
			{
				bool flag = selectableMusicScoreListDic.TryGetValue(MusicDifficulty.append, out var value);
				flag2 = value != null && flag && value.Count > 0;
			}
			else
			{
				flag2 = false;
			}
			MasterMusicAllModel masterMusicAllModel = this.masterMusicAllModel;
			bool activeChangeModeButton;
			if (masterMusicAllModel != null)
			{
				bool existsAppend = masterMusicAllModel.ExistsAppend;
				MasterMusicAllModel masterMusicAllModel2 = this.masterMusicAllModel;
				activeChangeModeButton = (flag2 || existsAppend) && masterMusicAllModel2 != null && masterMusicAllModel2.MusicDifficultyCount > 1;
			}
			else
			{
				activeChangeModeButton = false;
			}
			SetActiveChangeModeButton(activeChangeModeButton);
		}

		private void SetActiveChangeModeButton(bool isActive)
		{
			global::Sekai.UI.CustomButton[] changeModeButtons = _changeModeButtons;
			if (changeModeButtons.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				changeModeButtons[(nint)num].SetActive(isActive);
				if (num2 + 1 >= changeModeButtons.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void ChangeViewMode()
		{
			MusicDifficulty musicDifficulty = masterMusicAllModel?.GetDefaultDifficulty() ?? MusicDifficulty.none;
			global::System.Exception ex;
			MusicDifficulty[] allowedDifficulties;
			switch (_viewMode)
			{
			case ViewMode.Append:
				musicDifficulty = _selectedDefaultDifficulty;
				ex = null;
				break;
			default:
				try
				{
					throw new global::System.ArgumentOutOfRangeException("_viewMode");
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					return;
				}
				finally
				{
					Refresh(musicDifficulty);
					allowedDifficulties = _allowedDifficulties;
					if (allowedDifficulties == null)
					{
						onClickDifficulty(musicDifficulty);
					}
					else if (allowedDifficulties.Contains(musicDifficulty))
					{
						onClickDifficulty(musicDifficulty);
					}
				}
			case ViewMode.Default:
				musicDifficulty = MusicDifficulty.append;
				ex = null;
				break;
			}
			Refresh(musicDifficulty);
			allowedDifficulties = _allowedDifficulties;
			if (allowedDifficulties != null)
			{
				if (allowedDifficulties.Contains(musicDifficulty))
				{
					onClickDifficulty(musicDifficulty);
				}
			}
			else
			{
				onClickDifficulty(musicDifficulty);
			}
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		private void SetupViewRoot()
		{
			global::UnityEngine.Transform[] viewRootList = _viewRootList;
			int num = 0;
			long num2 = 0L;
			while (num < viewRootList.Length)
			{
				global::UnityEngine.Transform transform = viewRootList[(nint)num2];
				ViewMode viewMode = _viewMode;
				transform.gameObject.SetActive(num == (int)viewMode);
				viewRootList = _viewRootList;
				num++;
				num2++;
			}
		}

		private void SetDefaultDifficulty(MusicDifficulty defaultDifficulty)
		{
			MusicDifficulty[] allowedDifficulties = _allowedDifficulties;
			if ((allowedDifficulties == null || allowedDifficulties.Contains(defaultDifficulty)) && !defaultDifficulty.IsAppend())
			{
				_selectedDefaultDifficulty = defaultDifficulty;
			}
		}

		private void SetMusicData(int musicId, MusicDifficulty defaultDifficulty)
		{
			difficultySelect.Setup(musicId, defaultDifficulty, _selectedMusicScoreDic, _selectableMusicScoreListDic);
			ApplyAllowedDifficulties();
		}

		public void ConfirmDifficulty(MusicDifficulty musicDifficulty)
		{
			difficultySelect.ConfirmDifficulty(musicDifficulty);
			SetEnabledChangeModeButton(changeModeEnabled: false);
		}

		public void ConfirmDifficulty(MusicDifficulty[] musicDifficulties)
		{
			difficultySelect.ConfirmDifficulty(musicDifficulties);
			SetEnabledChangeModeButton(changeModeEnabled: true);
		}

		public void SelectDifficulty(MusicDifficulty musicDifficulty)
		{
			difficultySelect.SelectDifficulty(musicDifficulty);
			SetEnabledChangeModeButton(changeModeEnabled: true);
		}

		private void ApplyAllowedDifficulties()
		{
			MusicDifficulty[] allowedDifficulties = _allowedDifficulties;
			if (allowedDifficulties != null)
			{
				difficultySelect.SetAllowedDifficulties(allowedDifficulties);
				difficultySelect.DisableDisallowed();
				SetEnabledChangeModeButton(changeModeEnabled: true);
			}
		}

		private void SetEnabledChangeModeButton(bool changeModeEnabled)
		{
			_changeModeButtons.ForEach((global::Sekai.UI.CustomButton x) =>
			{
				x.enabled = changeModeEnabled;
			});
			_changeModeEffectImagees.ForEach((global::Sekai.UI.CustomImage x) =>
			{
				x.enabled = changeModeEnabled;
			});
		}
	}
}
