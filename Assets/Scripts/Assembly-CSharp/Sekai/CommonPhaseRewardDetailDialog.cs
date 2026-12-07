using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class CommonPhaseRewardDetailDialog : Common1ButtonDialog
	{
		private const int ANOTHER_3D_MV_CUTIN_RANK = 2;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform _listViewContentsRoot;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.VerticalLayoutGroup _contentLayoutGroup;

		[global::UnityEngine.SerializeField]
		protected UIPartsRewardListCell _rankCellPrefab;

		protected global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell> _rewardCells = new global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell>();

		public void Setup(int charaId)
		{
			string text = WordingManager.Get("WORD_CHARACTER_RANK");
			string commonMaterialThumbnailName = AssetBundleNames.GetCommonMaterialThumbnailName();
			string itemName = WordingManager.Get("WORD_CHALLENGE_LIVE_SLOT") + "+1";
			global::System.Collections.Generic.List<int> masterChallengeLiveSlotReleaseLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveSlotReleaseLevels(charaId);
			UserCharacter character = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(charaId);
			MasterCharacterRank[] array = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRanks()
				where x.characterId == charaId
				orderby x.characterRank
				select x).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterCharacterRank masterCharacterRank = array[(nint)num];
					if (masterCharacterRank.characterRank != 1)
					{
						UIPartsRewardListCell uIPartsRewardListCell = global::CP.GameObjectUtility.Instantiate<UIPartsRewardListCell>(_rankCellPrefab.gameObject, _listViewContentsRoot);
						string title = text + masterCharacterRank.characterRank;
						int characterRank = masterCharacterRank.characterRank;
						int characterRank2 = character.characterRank;
						SetupChallengeSlotReward(uIPartsRewardListCell, masterChallengeLiveSlotReleaseLevels, commonMaterialThumbnailName, itemName, characterRank, title, characterRank <= characterRank2);
						SetupCharacterRankAchieveResource(uIPartsRewardListCell, masterCharacterRank.characterRankAchieveResources, title, characterRank <= characterRank2);
						SetupRewardResources(uIPartsRewardListCell, masterCharacterRank.rewardResourceBoxIds, title, characterRank <= characterRank2);
						_rewardCells.Add(uIPartsRewardListCell);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				SetFocusCell();
			}
			else
			{
				SetFocusCell();
			}
		}

		public void Setup(int mainCharacterId, int partnerCharacterId)
		{
			MasterBond masterBond = BondsUtility.FindMasterBondPair(mainCharacterId, partnerCharacterId);
			UserBonds userBond = BondsUtility.GetUserBond(masterBond.groupId);
			global::System.Collections.Generic.List<global::Sekai.MasterBondsReward> masterBondRewards = BondsUtility.GetMasterBondRewards(masterBond.groupId);
			string text = WordingManager.Get("WORD_BOND_RANK");
			string commonMaterialThumbnailName = AssetBundleNames.GetCommonMaterialThumbnailName();
			string inGameVoiceFileName = AssetBundleNames.GetInGameVoiceFileName();
			foreach (int item in from x in masterBondRewards.Select((MasterBondsReward x) => x.rank).Distinct()
				orderby x
				select x)
			{
				if ((uint)item >= 2u)
				{
					UIPartsRewardListCell uIPartsRewardListCell = global::CP.GameObjectUtility.Instantiate<UIPartsRewardListCell>(_rankCellPrefab.gameObject, _listViewContentsRoot);
					global::System.Collections.Generic.List<global::Sekai.MasterBondsReward> masterBondRewards2 = BondsUtility.GetMasterBondRewards(masterBond.groupId, item);
					string title = text + item;
					int num = userBond?.rank ?? 1;
					SetupBondsRewards(uIPartsRewardListCell, masterBondRewards2, commonMaterialThumbnailName, inGameVoiceFileName, title, item <= num);
					_rewardCells.Add(uIPartsRewardListCell);
				}
			}
			SetFocusCell();
		}

		public void Setup(CardViewDataBase viewData)
		{
			MasterMasterLesson[] source = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLesson()
				where x.CardRarityType == viewData.MasterCard.RarityType
				select x).ToArray();
			global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward> masterMasterLessonReward = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLessonReward(viewData.CardId);
			string text = WordingManager.Get("WORD_MASTER_RANK");
			foreach (MasterMasterLesson ml in source.OrderBy((MasterMasterLesson x) => x.masterRank))
			{
				UIPartsRewardListCell uIPartsRewardListCell = global::CP.GameObjectUtility.Instantiate<UIPartsRewardListCell>(_rankCellPrefab.gameObject, _listViewContentsRoot);
				string title = text + ml.masterRank;
				CardViewDataBase cardViewDataBase = viewData;
				UserCard userCard = cardViewDataBase.UserCard;
				MasterMasterLesson masterMasterLesson = ml;
				MasterCard masterCard = cardViewDataBase.MasterCard;
				int masterRank = userCard.masterRank;
				int masterRank2 = masterMasterLesson.masterRank;
				SetupMasterTrainingRankUpReleaseRewards(uIPartsRewardListCell, masterCard.masterLessonAchieveResources.Where((MasterMasterLessonAchieveResource x) =>
				{
					MasterMasterLesson masterMasterLesson2 = ml;
					return x.masterRank == masterMasterLesson2.masterRank;
				}).ToArray(), title, masterRank >= masterRank2);
				SetupMasterTrainingRankUpRewards(uIPartsRewardListCell, ml, masterMasterLessonReward, title, masterRank >= masterRank2);
				SetupMasterTrainingAnotherCutInReward(uIPartsRewardListCell, ml, viewData.CardId, title, masterRank >= masterRank2);
				SetupMasterTrainingStrengthRewards(uIPartsRewardListCell, ml, title, masterRank >= masterRank2);
				_rewardCells.Add(uIPartsRewardListCell);
			}
			SetFocusCell();
		}

		public void Setup(int gachaId, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[] masters)
		{
			string text = WordingManager.Get("WORD_GACHA_BONUS");
			string gachaItemThumbnailName = AssetBundleNames.GetGachaItemThumbnailName();
			UserGachaBonusPoint gachaBonusPoint = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetGachaBonusPoint(gachaId);
			int num = masters.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					UIPartsRewardListCell rankCellPrefab = _rankCellPrefab;
					if (rankCellPrefab is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup masterGachaBonusItemReceivableRewardGroup = masters[(nint)num3];
					UIPartsRewardListCell uIPartsRewardListCell = global::CP.GameObjectUtility.Instantiate<UIPartsRewardListCell>(rankCellPrefab.gameObject, _listViewContentsRoot);
					string title = text + masterGachaBonusItemReceivableRewardGroup.gachaBonusBorderPoint;
					float num5;
					bool flag;
					if (gachaBonusPoint != null)
					{
						float gachaBonusPoint2 = gachaBonusPoint.gachaBonusPoint;
						float? num4 = null;
						num4 = gachaBonusPoint2;
						bool hasValue = num4.HasValue;
						num5 = num4.GetValueOrDefault();
						flag = hasValue;
					}
					else
					{
						flag = false;
						num5 = 0f;
					}
					int gachaBonusBorderPoint = masterGachaBonusItemReceivableRewardGroup.gachaBonusBorderPoint;
					
					uIPartsRewardListCell.CreateCell("gacha_bonus_item_receivable_reward", masterGachaBonusItemReceivableRewardGroup.resourceBoxId, title, flag && num5 >= (float)gachaBonusBorderPoint);
					_rewardCells.Add(uIPartsRewardListCell);
					num = masters.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				SetFocusCell();
			}
			else
			{
				SetFocusCell();
			}
		}

		private void SetupChallengeSlotReward(UIPartsRewardListCell rankObj, global::System.Collections.Generic.List<int> slotReleaseLevel, string assetBundleName, string itemName, int characterRank, string title, bool isShowGetIcon)
		{
			if (slotReleaseLevel.Contains(characterRank))
			{
				rankObj.CreateCell(assetBundleName, "slot", itemName, title, isShowGetIcon);
			}
		}

		private void SetupCharacterRankAchieveResource(UIPartsRewardListCell rankObj, CharacterRankAchieveResource[] achieveResources, string title, bool isShowGetIcon)
		{
			if (achieveResources.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserResource[] resources = achieveResources[(nint)num].resources;
				int num3 = resources.Length;
				if (num3 >= 1)
				{
					long num4 = 0L;
					uint num5 = (uint)num3;
					while (true)
					{
						if ((uint)num4 >= num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (rankObj is null)
						{
							throw new global::System.NullReferenceException();
						}
						rankObj.CreateCell(resources[(nint)num4], title, isShowGetIcon);
						int num6 = resources.Length;
						if (num4 + 1L >= num6)
						{
							break;
						}
						num4++;
						num5 = (uint)num6;
					}
				}
				if (num2 + 1 >= achieveResources.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupRewardResources(UIPartsRewardListCell rankObj, int[] resourceBoxIds, string title, bool isShowGetIcon)
		{
			int num = resourceBoxIds.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (rankObj is null)
				{
					throw new global::System.NullReferenceException();
				}
				rankObj.CreateCell("character_rank_reward", resourceBoxIds[(nint)num2], title, isShowGetIcon);
				int num4 = resourceBoxIds.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void SetupBondsRewards(UIPartsRewardListCell rankObj, global::System.Collections.Generic.List<global::Sekai.MasterBondsReward> rewards, string assetBundleName, string fileName, string title, bool isShowGetIcon)
		{
			foreach (MasterBondsReward reward in rewards)
			{
				
				rankObj.CreateCell("bonds_reward", reward.resourceBoxId, title, isShowGetIcon);
			}
		}

		private void SetupMasterTrainingRankUpReleaseRewards(UIPartsRewardListCell rankObj, MasterMasterLessonAchieveResource[] resources, string title, bool isShowGetIcon)
		{
			if (resources.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserResource[] resources2 = resources[(nint)num].resources;
				int num3 = resources2.Length;
				if (num3 >= 1)
				{
					long num4 = 0L;
					uint num5 = (uint)num3;
					while (true)
					{
						if ((uint)num4 >= num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (rankObj is null)
						{
							throw new global::System.NullReferenceException();
						}
						rankObj.CreateCell(resources2[(nint)num4], title, isShowGetIcon);
						int num6 = resources2.Length;
						if (num4 + 1L >= num6)
						{
							break;
						}
						num4++;
						num5 = (uint)num6;
					}
				}
				if (num2 + 1 >= resources.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupMasterTrainingRankUpRewards(UIPartsRewardListCell rankObj, MasterMasterLesson master, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward> masterRewards, string title, bool isShowGetIcon)
		{
			if (masterRewards == null)
			{
				return;
			}
			foreach (MasterMasterLessonReward item in masterRewards.Where((MasterMasterLessonReward x) =>
			{
				MasterMasterLesson masterMasterLesson = master;
				return x.masterRank == masterMasterLesson.masterRank;
			}))
			{
				rankObj.CreateCell("master_lesson_reward", item.resourceBoxId, title, isShowGetIcon);
			}
		}

		private void SetupMasterTrainingAnotherCutInReward(UIPartsRewardListCell rankObj, MasterMasterLesson master, int cardId, string title, bool isShowGetIcon)
		{
			if (master.masterRank != 2)
			{
				return;
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAnother3dmvCutIn> another3DMVCutInsByCardId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAnother3DMVCutInsByCardId(cardId);
			if (another3DMVCutInsByCardId == null)
			{
				return;
			}
			MasterAnother3dmvCutIn masterAnother3dmvCutIn = another3DMVCutInsByCardId.FirstOrDefault();
			if (masterAnother3dmvCutIn != null)
			{
				int id = masterAnother3dmvCutIn.id;
				int? num = null;
				num = id;
				if (num.GetValueOrDefault() != 0)
				{
					UserResource userResource = new UserResource();
					userResource.resourceType = "another_cut_in";
					userResource.resourceId = num.GetValueOrDefault();
					rankObj.CreateCell(userResource, title, isShowGetIcon);
				}
			}
		}

		private void SetupMasterTrainingStrengthRewards(UIPartsRewardListCell rankObj, MasterMasterLesson master, string title, bool isShowGetIcon)
		{
			int power1BonusFixed = master.power1BonusFixed;
			if (master.power2BonusFixed + power1BonusFixed + master.power3BonusFixed >= 1)
			{
				UserResource userResource = new UserResource();
				userResource.resourceType = "total_power";
				int power1BonusFixed2 = master.power1BonusFixed;
				userResource.resourceId = master.power2BonusFixed + power1BonusFixed2 + master.power3BonusFixed;
				rankObj.CreateCell(userResource, title, isShowGetIcon);
			}
		}

		protected void SetFocusCell()
		{
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_listViewContentsRoot);
			global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell>.Enumerator enumerator = _rewardCells.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					UIPartsRewardListCell current = enumerator.Current;
					if (!current.IsGetEnable)
					{
						break;
					}
					num += current.CellHeight + _contentLayoutGroup.spacing;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::UnityEngine.Vector2 anchoredPosition = _listViewContentsRoot.anchoredPosition;
			global::UnityEngine.UI.VerticalLayoutGroup contentLayoutGroup = _contentLayoutGroup;
			global::UnityEngine.RectTransform listViewContentsRoot = _listViewContentsRoot;
			float spacing = contentLayoutGroup.spacing;
			global::UnityEngine.Vector2 offsetMin = listViewContentsRoot.offsetMin;
			_listViewContentsRoot.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = ((num + spacing >= -offsetMin.y) ? (-offsetMin.y) : (anchoredPosition.y + (num + spacing)))
			};
		}

		private void OnDestroy()
		{
			foreach (UIPartsRewardListCell rewardCell in _rewardCells)
			{
				if (!(rewardCell == null))
				{
					UnityEngine.Object.Destroy(rewardCell.gameObject);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell> rewardCells = _rewardCells;
			int count = rewardCells.Count;
			rewardCells.Clear();
		}
	}
}
