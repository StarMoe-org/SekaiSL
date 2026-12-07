using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LiveModeButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton changeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh modeText;

		private int index;

		private LiveSettingData settings;

		private bool isUpdated;

		private bool selectableSettingMode;

		private MasterMusicAll musicAll;

		private int lastMusicVocalId;

		private bool isMode2DVocalSpecificOnly;

		private global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> modes = new global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType>();

		private void Awake()
		{
			changeButton.onClick.AddListener(() =>
			{
				UpdateMode();
			});
		}

		public void SetupLiveMode(MasterMusicAll musicAll, bool isCheckParameter = false, int musicVocalId = 0)
		{
			InitializeLiveMode(musicAll, isCheckParameter, musicVocalId);
		}

		public void Setup(MasterMusicAll musicAll, bool isMVOnly, int musicVocalId = 0, bool shouldKeepDisplayMode = false)
		{
			InitializeMode(musicAll, isMVOnly, musicVocalId, shouldKeepDisplayMode);
		}

		private void InitializeLiveMode(MasterMusicAll nextMusicAll, bool isCheckParameter, int musicVocalId = 0)
		{
			if (CanSkipReSetup(nextMusicAll, musicVocalId, LiveSettingData.LoadFromStorage(), isCheckParameter))
			{
				return;
			}
			bool flag = ShouldKeepDisplayMode(nextMusicAll, musicVocalId, isCheckParameter);
			LiveSettingData.LiveModeType liveModeType = ((!flag) ? LiveSettingData.LiveModeType.Low : modes[index]);
			bool flag2 = isUpdated;
			musicAll = nextMusicAll;
			lastMusicVocalId = musicVocalId;
			isUpdated = false;
			settings = LiveSettingData.LoadFromStorage();
			BuildAvailableModes(nextMusicAll, musicVocalId, includesLow: true);
			RefreshChangeButtonEnabled();
			LiveSettingData liveSettingData = settings;
			selectableSettingMode = modes.Contains(liveSettingData.LiveMode);
			if (!flag)
			{
				liveModeType = settings.LiveMode;
			}
			LiveSettingData.LiveModeType baseMode = liveModeType;
			int num;
			if (modes.Contains(liveModeType))
			{
				num = (index = modes.FindIndex((LiveSettingData.LiveModeType x) => baseMode == x));
				if (flag)
				{
					isUpdated = flag2;
				}
			}
			else
			{
				LiveSettingData.LiveModeType priorityMode = LiveSettingData.LiveModeType.Low;
				LiveSettingData.LiveModeType liveModeType2 = baseMode;
				LiveSettingData.LiveModeType priorityMode2;
				if ((uint)liveModeType2 < 2u)
				{
					priorityMode2 = (priorityMode = LiveSettingData.LiveModeType.Mode2D);
				}
				else if (liveModeType2 == LiveSettingData.LiveModeType.Mode2D || liveModeType2 == LiveSettingData.LiveModeType.OriginalMV)
				{
					priorityMode2 = (priorityMode = LiveSettingData.LiveModeType.Low);
				}
				else
				{
					object[] array = new object[1];
					object obj = baseMode;
					if (obj != null)
					{
						array[0] = obj;
						global::CP.LogUtility.LogError("ここには来ない想定. mode.{0}", array);
						priorityMode2 = priorityMode;
					}
					else
					{
						array[0] = obj;
						global::CP.LogUtility.LogError("ここには来ない想定. mode.{0}", array);
						priorityMode2 = priorityMode;
					}
				}
				bool flag3 = CanSelectPriorityMode(priorityMode2);
				num = (index = modes.FindIndex((!flag3) ? ((global::System.Predicate<global::Sekai.LiveSettingData.LiveModeType>)((LiveSettingData.LiveModeType x) => x == LiveSettingData.LiveModeType.Low)) : ((global::System.Predicate<global::Sekai.LiveSettingData.LiveModeType>)((LiveSettingData.LiveModeType x) => priorityMode == x))));
			}
			LiveSettingData.LiveModeType mode = modes[num];
			modeText.SetWordingText(LiveSettingData.GetLiveModeTextKey(mode));
		}

		private void InitializeMode(MasterMusicAll musicAll, bool isMvOnly, int musicVocalId = 0, bool shouldKeepDisplayMode = false)
		{
			LiveSettingData.LiveModeType? displayMode = GetDisplayModeOrNull();
			this.musicAll = musicAll;
			isUpdated = false;
			settings = LiveSettingData.LoadFromStorage();
			if (isMvOnly)
			{
				BuildAvailableModes(musicAll, musicVocalId, includesLow: false);
				if (modes.Count != 0)
				{
					RefreshChangeButtonEnabled();
					LiveSettingData liveSettingData = settings;
					selectableSettingMode = modes.Contains(liveSettingData.LiveMode);
					int num;
					if (CanRestoreDisplayMode(shouldKeepDisplayMode, displayMode))
					{
						num = modes.FindIndex((LiveSettingData.LiveModeType x) => displayMode.Value == x);
					}
					else if (selectableSettingMode)
					{
						num = modes.FindIndex((LiveSettingData.LiveModeType x) => settings.LiveMode == x);
					}
					else
					{
						LiveSettingData.LiveModeType priorityMode = GetPriorityLiveModeType(musicAll.music);
						int num2 = modes.FindIndex((LiveSettingData.LiveModeType x) => priorityMode == x);
						num = num2 & ~((int)((uint)num2 >> 31 << 31) >> 31);
					}
					global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> list = modes;
					index = num;
					LiveSettingData.LiveModeType mode = list[num];
					modeText.SetWordingText(LiveSettingData.GetLiveModeTextKey(mode));
					return;
				}
				MasterMusic music = musicAll.music;
				modeText.SetWordingText(LiveSettingData.GetLiveModeTextKey(GetPriorityLiveModeType(music)));
			}
			else
			{
				modes.Clear();
			}
			changeButton.enabled = false;
		}

		private LiveSettingData.LiveModeType? GetDisplayModeOrNull()
		{
			int num = index;
			LiveSettingData.LiveModeType? result;
			if ((uint)num >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> list = modes;
				if (num >= list.Count)
				{
					result = null;
				}
				else
				{
					LiveSettingData.LiveModeType value = list[num];
					result = null;
					result = value;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		private bool CanRestoreDisplayMode(bool shouldKeepDisplayMode, LiveSettingData.LiveModeType? displayMode)
		{
			if (!displayMode.HasValue)
			{
				return false;
			}
			if (!shouldKeepDisplayMode)
			{
				return false;
			}
			return modes.Contains(((LiveSettingData.LiveModeType?)displayMode).Value);
		}

		private bool CanSkipReSetup(MasterMusicAll nextMusicAll, int musicVocalId, LiveSettingData nextSettings, bool isCheckParameter)
		{
			if (isCheckParameter)
			{
				MasterMusicAll masterMusicAll = musicAll;
				if (masterMusicAll == null)
				{
					return false;
				}
				if (masterMusicAll.id != nextMusicAll.id)
				{
					return false;
				}
				if (lastMusicVocalId != musicVocalId)
				{
					return false;
				}
				LiveSettingData liveSettingData = settings;
				if (liveSettingData == null)
				{
					return false;
				}
				return liveSettingData.LiveMode == nextSettings.LiveMode;
			}
			return false;
		}

		private bool ShouldKeepDisplayMode(MasterMusicAll nextMusicAll, int musicVocalId, bool isCheckParameter)
		{
			if (isCheckParameter)
			{
				MasterMusicAll masterMusicAll = musicAll;
				if (masterMusicAll == null)
				{
					return false;
				}
				if (masterMusicAll.id != nextMusicAll.id)
				{
					return false;
				}
				if (lastMusicVocalId == musicVocalId)
				{
					return false;
				}
				return modes.Count > 0;
			}
			return false;
		}

		private bool IsSameMusic(MasterMusicAll nextMusicAll)
		{
			MasterMusicAll masterMusicAll = musicAll;
			if (masterMusicAll != null)
			{
				return masterMusicAll.id == nextMusicAll.id;
			}
			return false;
		}

		private bool IsSameVocal(int musicVocalId)
		{
			return lastMusicVocalId == musicVocalId;
		}

		private bool IsSameLiveMode(LiveSettingData nextSettings)
		{
			LiveSettingData liveSettingData = settings;
			if (liveSettingData != null)
			{
				return liveSettingData.LiveMode == nextSettings.LiveMode;
			}
			return false;
		}

		private void BuildAvailableModes(MasterMusicAll targetMusicAll, int musicVocalId, bool includesLow)
		{
			global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> list = modes;
			list.Clear();
			isMode2DVocalSpecificOnly = false;
			if (includesLow)
			{
				list.Add(LiveSettingData.LiveModeType.Low);
			}
			MusicCategory[] categories = targetMusicAll.music.Categories;
			if (categories.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					switch (categories[(nint)num])
					{
					case MusicCategory.mv:
					{
						LiveSettingData liveSettingData = settings;
						global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> list2 = modes;
						if (liveSettingData.QualityType != MVQualityType.Default)
						{
							if (!list2.Contains(LiveSettingData.LiveModeType.High3D))
							{
								modes.Add(LiveSettingData.LiveModeType.High3D);
							}
						}
						else if (!list2.Contains(LiveSettingData.LiveModeType.Default3D))
						{
							modes.Add(LiveSettingData.LiveModeType.Default3D);
						}
						break;
					}
					case MusicCategory.mv_2d:
						if (MusicUtility.HasCommonMusicCategory(targetMusicAll.music.id, MusicCategory.mv_2d) && !modes.Contains(LiveSettingData.LiveModeType.Mode2D))
						{
							modes.Add(LiveSettingData.LiveModeType.Mode2D);
						}
						break;
					case MusicCategory.original:
						if (!modes.Contains(LiveSettingData.LiveModeType.OriginalMV))
						{
							modes.Add(LiveSettingData.LiveModeType.OriginalMV);
						}
						break;
					}
					if (num + 1L >= categories.Length)
					{
						break;
					}
					num++;
				}
			}
			if (musicVocalId >= 1 && !modes.Contains(LiveSettingData.LiveModeType.Mode2D) && MusicUtility.HasVocalSpecificMusicCategory(targetMusicAll.music.id, musicVocalId, MusicCategory.mv_2d))
			{
				modes.Add(LiveSettingData.LiveModeType.Mode2D);
				isMode2DVocalSpecificOnly = true;
			}
			modes = modes.OrderBy((LiveSettingData.LiveModeType x) => (int)x).ToList();
		}

		private bool CanSelectPriorityMode(LiveSettingData.LiveModeType priorityMode)
		{
			bool flag = modes.Contains(priorityMode);
			if (priorityMode == LiveSettingData.LiveModeType.Mode2D && flag)
			{
				flag = !isMode2DVocalSpecificOnly;
			}
			return flag;
		}

		private LiveSettingData.LiveModeType GetPriorityLiveModeType(MasterMusic masterMusic)
		{
			if (masterMusic.Categories.Contains(MusicCategory.mv))
			{
				return LiveSettingData.LiveModeType.Default3D;
			}
			return (!masterMusic.Categories.Contains(MusicCategory.mv_2d)) ? LiveSettingData.LiveModeType.OriginalMV : LiveSettingData.LiveModeType.Mode2D;
		}

		private void UpdateMode()
		{
			int num = index;
			global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> list = modes;
			index = num + 1;
			int count = list.Count;
			int num2 = num + 1;
			int num3 = num + 1;
			int num4 = count;
			int num5 = num3;
			index = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * count;
			int num6 = num + 1;
			int num7 = num + 1;
			int num8 = count;
			int num9 = num7;
			LiveSettingData.LiveModeType mode = list[num6 - num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			} * count];
			modeText.SetWordingText(LiveSettingData.GetLiveModeTextKey(mode));
			isUpdated = true;
		}

		public void SelectLiveMode(LiveSettingData.LiveModeType liveModeType)
		{
			LiveSettingData.LiveModeType liveModeType2 = liveModeType;
			if (modes.Contains(liveModeType))
			{
				int num = modes.FindIndex((LiveSettingData.LiveModeType liveModeType3) => liveModeType2 == liveModeType3);
				global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> list = modes;
				index = num;
				LiveSettingData.LiveModeType mode = list[num];
				modeText.SetWordingText(LiveSettingData.GetLiveModeTextKey(mode));
				isUpdated = true;
			}
		}

		public void SetChangeButtonEnabled(bool enabled)
		{
			changeButton.enabled = enabled;
		}

		public void RefreshChangeButtonEnabled()
		{
			global::System.Collections.Generic.List<global::Sekai.LiveSettingData.LiveModeType> list = modes;
			changeButton.enabled = list.Count > 1;
		}

		public LiveSettingData.LiveModeType SaveChanges()
		{
			LiveSettingData.LiveModeType liveModeType = modes[index];
			if (isUpdated)
			{
				isUpdated = false;
				if (liveModeType == LiveSettingData.LiveModeType.OriginalMV)
				{
					return liveModeType;
				}
				if (!selectableSettingMode)
				{
					return liveModeType;
				}
				
				settings = LiveSettingData.LoadFromStorage();
				LiveSettingData liveSettingData = settings;
				liveSettingData.LiveMode = liveModeType;
				LiveSettingData.SaveToStorage(liveSettingData);
			}
			return liveModeType;
		}

		public LiveSettingData.LiveModeType Get()
		{
			return modes[index];
		}
	}
}
