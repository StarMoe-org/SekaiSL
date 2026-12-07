using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public static class ResultUtility
	{
		private const string ScoreRankImageName = "txt_scoreRank_{0}";

		private const string ScoreRankLineImageName = "txt_scoreRank_line_{0}";

		public static async global::Cysharp.Threading.Tasks.UniTask CheckNewUserAchievements(int musicId, MusicDifficulty musicDifficulty, UserMusicAchievement[] newAchievements, UserMusicAchievement[] allAchievements)
		{
			UserMusicAchievement[] array = newAchievements;
			if (array == null)
			{
				array = new UserMusicAchievement[0];
			}
			if (array.Length != 0)
			{
				bool isComplete = false;
				MusicAchievementsDialog musicAchievementsDialog = ScreenManager.Instance.Show1ButtonDialog<MusicAchievementsDialog>(DialogType.MusicAchievementsDialog, () =>
				{
					isComplete = true;
				});
				musicAchievementsDialog.OnStartRewordDialog = () =>
				{
					ShowMusicAchieveRewardDialog(newAchievements);
				};
				await musicAchievementsDialog.AddNewAchievements(musicId, newAchievements, allAchievements, musicDifficulty);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isComplete);
			}
		}

		public static void ShowMusicAchieveRewardDialog(UserMusicAchievement[] newUserMusicAchievements)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			if (newUserMusicAchievements.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserMusicAchievement userMusicAchievement = newUserMusicAchievements[(nint)num];
					int musicAchievementRewardId = GetMusicAchievementRewardId(userMusicAchievement.musicAchievementId, userMusicAchievement.musicId);
					if (musicAchievementRewardId != -1)
					{
						list.AddRange(global::Sekai.Utility.ResourceBoxUtility.GetResourcesByViewType(musicAchievementRewardId, "music_achievement"));
					}
					if (num2 + 1 >= newUserMusicAchievements.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				UIUtility.ShowRewardDialog(list.ToArray(), null, null);
			}
			else
			{
				UIUtility.ShowRewardDialog(list.ToArray(), null, null);
			}
		}

		public static int GetMusicAchievementRewardId(int masterMusicAchievementId, int musicId)
		{
			MasterMusicAchievement[] musicAchievements = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId).musicAchievements;
			int num = musicAchievements.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				MasterMusicAchievement masterMusicAchievement;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					masterMusicAchievement = musicAchievements[(nint)num3];
					if (masterMusicAchievement.id == masterMusicAchievementId)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return -1;
				}
				return masterMusicAchievement.resourceBoxId;
			}
			return -1;
		}

		public static ScoreRank CalcScoreRank(int score, LiveBootDataBase bootData = null)
		{
			LiveBootDataBase liveBootDataBase = ((bootData == null) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData : bootData);
			return MusicUtility.ScoreRankStrToEnum((liveBootDataBase.LiveScoreMode == LiveScoreMode.Technical) ? MusicUtility.GetTechnicalScoreRankStr(score, liveBootDataBase) : MusicUtility.GetScoreRankStr(score, liveBootDataBase.MusicData.Score));
		}

		public static MasterLiveClearVoiceModel CreateLiveClearVoice(MasterGameCharacter gameCharacter, UnitType unitType, LiveClearVoiceType liveClearVoiceType)
		{
			MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(gameCharacter.id, unitType);
			global::Sekai.ApiData.MasterLiveClearVoice[] masterLiveClearVoice = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveClearVoice(masterGameCharacterUnit.id, liveClearVoiceType, isNextGrade: true);
			if (masterLiveClearVoice != null && masterLiveClearVoice.Length != 0)
			{
				return new MasterLiveClearVoiceModel((liveClearVoiceType == LiveClearVoiceType.over_rank_c) ? masterLiveClearVoice.OrderBy((global::Sekai.ApiData.MasterLiveClearVoice data) => global::System.Guid.NewGuid()).FirstOrDefault() : masterLiveClearVoice[0]);
			}
			global::CP.LogUtility.LogError($"MasterLiveClearVoice is null or empty > CharacterUnitId : {masterGameCharacterUnit.id}, LiveCleatVoiceType : {liveClearVoiceType}, IsNextGrade : true");
			return null;
		}

		public static LiveClearVoiceType GetLiveClearVoiceType(ScoreRank scoreRank, bool isAllPerfect, bool isFullCombo)
		{
			if (!isAllPerfect && !isFullCombo)
			{
				return GetLiveResult3DModelClearVoiceType(scoreRank);
			}
			return isAllPerfect ? LiveClearVoiceType.full_perfect : LiveClearVoiceType.full_combo;
		}

		private static LiveClearVoiceType GetLiveResult3DModelClearVoiceType(ScoreRank scoreRank)
		{
			if ((uint)scoreRank >= 4u)
			{
				if (scoreRank != ScoreRank.D)
				{
					global::CP.LogUtility.LogError($"スコアランクが不正です > {scoreRank}");
				}
				return LiveClearVoiceType.rank_d;
			}
			return LiveClearVoiceType.over_rank_c;
		}

		public static global::System.Collections.Generic.List<int> GetUnreadPlayedCutInVoiceGroupIds(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterInGameCutInCharactersModel> playedInGameCutIns, UserLiveCharacterArchiveVoiceModel userArchiveVoice)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			
			
			global::System.Collections.Generic.IReadOnlyList<string> cutInVoiceTypes = list;
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> dictionary = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterArchiveVoices()?.Where((global::Sekai.ApiData.MasterCharacterArchiveVoice voice) => cutInVoiceTypes.Contains(voice.characterArchiveVoiceType)).GroupBy((global::Sekai.ApiData.MasterCharacterArchiveVoice voice) => voice.externalId).ToDictionary((global::System.Linq.IGrouping<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> voiceGroup) => voiceGroup.Key, (global::System.Linq.IGrouping<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> voiceGroup) => voiceGroup.Select((global::Sekai.ApiData.MasterCharacterArchiveVoice voice) => voice.groupId).ToList());
			if (dictionary == null)
			{
				dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
			}
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			foreach (MasterInGameCutInCharactersModel playedInGameCutIn in playedInGameCutIns)
			{
				MasterInGameCutInCharactersModel.InGameCutInCharacterType cutInType = playedInGameCutIn.CutInType;
				if (cutInType != MasterInGameCutInCharactersModel.InGameCutInCharacterType.normal)
				{
					if ((uint)(cutInType + -1) > 1u)
					{
						global::CP.LogUtility.LogError($"不正なカットインタイプです > {cutInType}");
					}
					else
					{
						list2.AddRange(GetUnreadPlayedPairCutInVoiceGroupIds(dictionary, userArchiveVoice, playedInGameCutIn));
					}
				}
				else
				{
					list2.AddRange(GetUnreadPlayedNormalCutInVoiceGroupIds(userArchiveVoice, playedInGameCutIn));
				}
			}
			return list2.Distinct().ToList();
		}

		private static global::System.Collections.Generic.List<int> GetUnreadPlayedNormalCutInVoiceGroupIds(UserLiveCharacterArchiveVoiceModel userArchiveVoice, MasterInGameCutInCharactersModel cutIn)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			MasterCharacterArchiveVoiceModel masterCharacterArchiveVoiceModel = new MasterCharacterArchiveVoiceModel(cutIn.FirstCharacterArchiveVoiceId);
			if (masterCharacterArchiveVoiceModel.ExistsMaster && !userArchiveVoice.IsAlreadyRead(masterCharacterArchiveVoiceModel))
			{
				list.Add(masterCharacterArchiveVoiceModel.GroupId);
			}
			MasterCharacterArchiveVoiceModel masterCharacterArchiveVoiceModel2 = new MasterCharacterArchiveVoiceModel(cutIn.SecondCharacterArchiveVoiceId);
			if (masterCharacterArchiveVoiceModel2.ExistsMaster)
			{
				if (userArchiveVoice.IsAlreadyRead(masterCharacterArchiveVoiceModel2))
				{
					return list;
				}
				list.Add(masterCharacterArchiveVoiceModel2.GroupId);
			}
			return list;
		}

		private static global::System.Collections.Generic.List<int> GetUnreadPlayedPairCutInVoiceGroupIds(global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.List<int>> archiveVoices, UserLiveCharacterArchiveVoiceModel userArchiveVoice, MasterInGameCutInCharactersModel cutIn)
		{
			bool flag = archiveVoices.ContainsKey(cutIn.Id);
			int id = cutIn.Id;
			if (flag)
			{
				return archiveVoices[id].Where((int voice) => !userArchiveVoice.IsAlreadyRead(voice)).ToList();
			}
			global::CP.LogUtility.LogError($"カットインに対応したMasterCharacterArchiveVoiceが存在しません > {id}");
			return new global::System.Collections.Generic.List<int>();
		}

		public static string GetScoreRankImageName(ScoreRank rank)
		{
			return $"txt_scoreRank_{rank.ToString().ToLower()}";
		}

		public static string GetScoreRankLineImageName(ScoreRank rank)
		{
			return $"txt_scoreRank_line_{rank.ToString().ToLower()}";
		}

		public static bool CheckLiveClear(ScoreRank rank)
		{
			return rank != ScoreRank.D;
		}

		private static bool CheckLiveClear(ScoreRankType type)
		{
			return type != ScoreRankType.rank_d;
		}

		public static global::UnityEngine.Color GetScoreRankColor(ScoreRank rank)
		{
			float r;
			float g;
			float b;
			float a;
			if (!((uint)rank > 4u))
			{
				switch (rank)
				{
				case ScoreRank.C:
					break;
				case ScoreRank.B:
					r = ColorUtility.RANK_COLOR_B.r;
					g = ColorUtility.RANK_COLOR_B.g;
					b = ColorUtility.RANK_COLOR_B.b;
					a = ColorUtility.RANK_COLOR_B.a;
					return new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					};
				case ScoreRank.A:
					r = ColorUtility.RANK_COLOR_A.r;
					g = ColorUtility.RANK_COLOR_A.g;
					b = ColorUtility.RANK_COLOR_A.b;
					a = ColorUtility.RANK_COLOR_A.a;
					return new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					};
				default:
					r = ColorUtility.RANK_COLOR_S.r;
					g = ColorUtility.RANK_COLOR_S.g;
					b = ColorUtility.RANK_COLOR_S.b;
					a = ColorUtility.RANK_COLOR_S.a;
					return new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					};
				case ScoreRank.D:
					goto IL_0157;
				}
				r = ColorUtility.RANK_COLOR_C.r;
				g = ColorUtility.RANK_COLOR_C.g;
				b = ColorUtility.RANK_COLOR_C.b;
				a = ColorUtility.RANK_COLOR_C.a;
				return new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
			IL_0157:
			r = ColorUtility.RANK_COLOR_D.r;
			g = ColorUtility.RANK_COLOR_D.g;
			b = ColorUtility.RANK_COLOR_D.b;
			a = ColorUtility.RANK_COLOR_D.a;
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		public static void ShowCharacterRankUpRewardDialog(int characterId, int currentRank, int afterRank, global::System.Action OnFinishedCharacterRankUpReward)
		{
			global::System.Collections.Generic.List<int> masterChallengeLiveSlotReleaseLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveSlotReleaseLevels(characterId);
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::System.Collections.Generic.List<global::Sekai.UserResource> list2 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			foreach (MasterCharacterRank item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRanks().Where((MasterCharacterRank x) =>
				{
					if (x.characterId == characterId)
					{
						int num9 = currentRank;
						int characterRank2 = x.characterRank;
						if (num9 >= characterRank2)
						{
							return false;
						}
						return characterRank2 <= afterRank;
					}
					return false;
				}).ToArray()
				orderby x.characterRank
				select x)
			{
				int characterRank = item.characterRank;
				if (characterRank == 1)
				{
					continue;
				}
				if (masterChallengeLiveSlotReleaseLevels.Contains(characterRank))
				{
					list.Add(new UserResource(0, "challenge_slot", 1, 0));
				}
				int[] rewardResourceBoxIds = item.rewardResourceBoxIds;
				if (rewardResourceBoxIds.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						int id = rewardResourceBoxIds[(nint)num];
						MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("character_rank_reward", id);
						if (masterResourceBox.IsExistDetails())
						{
							ResourceBoxDetail[] details = masterResourceBox.details;
							if (details.Length >= 1)
							{
								long num2 = 0L;
								while (true)
								{
									list.Add(new UserResource(details[(nint)num2]));
									if (num2 + 1L >= details.Length)
									{
										break;
									}
									num2++;
								}
							}
						}
						if (num + 1L >= rewardResourceBoxIds.Length)
						{
							break;
						}
						num++;
					}
				}
				CharacterRankAchieveResource[] characterRankAchieveResources = item.characterRankAchieveResources;
				if (characterRankAchieveResources.Length < 1)
				{
					continue;
				}
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					UserResource[] resources = characterRankAchieveResources[(nint)num3].resources;
					int num5 = resources.Length;
					if (num5 >= 1)
					{
						long num6 = 0L;
						uint num7 = (uint)num5;
						while (true)
						{
							if ((uint)num6 >= num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							list.Add(resources[(nint)num6]);
							int num8 = resources.Length;
							if (num6 + 1L >= num8)
							{
								break;
							}
							num6++;
							num7 = (uint)num8;
						}
					}
					if (num4 + 1 >= characterRankAchieveResources.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			UIUtility.ShowRewardDialog(list.ToArray(), null, OnFinishedCharacterRankUpReward);
		}

		public static void ShowNewReleaseConditionDialog(global::System.Action onFinished)
		{
			UserReleaseCondition[] newReleaseConditions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.newReleaseConditions;
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveCharacter> list = new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveCharacter>();
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>();
			if (newReleaseConditions == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserReleaseCondition> list3 = newReleaseConditions.ToList();
			if (newReleaseConditions.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					UserReleaseCondition userReleaseCondition = newReleaseConditions[(nint)num];
					foreach (MasterChallengeLiveCharacter value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveCharacterMap().Values)
					{
						if (value.releaseConditionId == userReleaseCondition.releaseConditionId)
						{
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(value.orReleaseConditionId) == null)
							{
								list.Add(value);
							}
							if (list3.Contains(userReleaseCondition))
							{
								bool flag = list3.Remove(userReleaseCondition);
							}
						}
						foreach (MasterChallengeLiveDeck masterChallengeLiveDeck in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveDecks(value.characterId))
						{
							if (masterChallengeLiveDeck.releaseConditionId == userReleaseCondition.releaseConditionId)
							{
								list2.Add(masterChallengeLiveDeck);
								if (list3.Contains(userReleaseCondition))
								{
									bool flag2 = list3.Remove(userReleaseCondition);
								}
							}
						}
					}
					if (num + 1L >= newReleaseConditions.Length)
					{
						break;
					}
					num++;
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.newReleaseConditions = list3.ToArray();
		}

		public static DialogBase ShowDifficultyUnlockSubWindow(global::System.Action onFinish = null)
		{
			MasterTopic[] unreadTopics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics("music_difficulty");
			MusicDifficultyUnlockSubWindowDialog musicDifficultyUnlockSubWindowDialog;
			if (unreadTopics.IsNullOrEmpty())
			{
				musicDifficultyUnlockSubWindowDialog = null;
			}
			else
			{
				MasterTopic masterTopic = unreadTopics[0];
				MasterMusicDifficulty masterMusicDifficulty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficulty(masterTopic.topicTypeId);
				if (masterMusicDifficulty != null)
				{
					musicDifficultyUnlockSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<MusicDifficultyUnlockSubWindowDialog>(null, onFinish, allowCloseExternal: true, DialogType.MusicDifficultyUnlockSubWindowDialog);
					musicDifficultyUnlockSubWindowDialog.Setup(masterMusicDifficulty);
					UIUtility.ExecuteTopicAPI(masterTopic);
				}
				else
				{
					musicDifficultyUnlockSubWindowDialog = null;
				}
			}
			return musicDifficultyUnlockSubWindowDialog;
		}

		public static DialogBase ShowRankUpDialog(int beforeRank, int afterRank, int beforeBoost, int afterBoost, global::System.Action onFinish = null)
		{
			RankUpDialog rankUpDialog = ScreenManager.Instance.ShowDialog<RankUpDialog>(DialogType.RankUpDialog);
			rankUpDialog.OnClose += () =>
			{
				onFinish?.Invoke();
			};
			rankUpDialog.Setup(beforeRank, afterRank, beforeBoost, afterBoost);
			return rankUpDialog;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.DialogBase> ShowBondsRankUpDialog(int characterId1, int characterId2, int beforeRank, int afterRank, global::System.Action onFinish = null)
		{
			BondRankUpDialog rankupDialog = ScreenManager.Instance.ShowSubWindowDialog<BondRankUpDialog>(null, () =>
			{
				onFinish?.Invoke();
			}, allowCloseExternal: true, DialogType.BondRankUpDialog);
			await rankupDialog.Setup(characterId1, characterId2, beforeRank, afterRank);
			return rankupDialog;
		}

		public static LiveBootDataBase GetLastLiveBootData()
		{
			FreeLiveBootData freeLiveBootData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData;
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			if (freeLiveBootData != null)
			{
				return instance.FreeLiveBootData;
			}
			
			UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			
			ChallengeLiveBootData challengeLiveBootData = instance2.ChallengeLiveBootData;
			UserDataManager instance3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			if (challengeLiveBootData != null)
			{
				return instance3.ChallengeLiveBootData;
			}
			
			UserDataManager instance4 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			
			
			return null;
		}
	}
}
