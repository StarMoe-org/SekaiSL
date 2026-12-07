using System;
using System.Linq;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BondExpDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private FixedSizeReuseScroller bondExpList;

		public static BondExpDialogViewData CreateBondExpDialogViewData(int leaderCharacterId, int[] characterIds, UserBondsUpdateExpResult[] bondsUpdateExpResults)
		{
			BondsUpdateExpResultViewData[] array = new BondsUpdateExpResultViewData[bondsUpdateExpResults.Length];
			if (bondsUpdateExpResults.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserBondsUpdateExpResult userBondsUpdateExpResult = bondsUpdateExpResults[(nint)num];
					BondsUpdateExpResultViewData bondsUpdateExpResultViewData = new BondsUpdateExpResultViewData(userBondsUpdateExpResult.bondsGroupId, userBondsUpdateExpResult.expResult);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!(bondsUpdateExpResultViewData is BondsUpdateExpResultViewData))
					{
						break;
					}
					array[(nint)num] = bondsUpdateExpResultViewData;
					if (num2 + 1 < bondsUpdateExpResults.Length)
					{
						num++;
						num2++;
						continue;
					}
					return new BondExpDialogViewData(array, leaderCharacterId, characterIds);
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			return new BondExpDialogViewData(array, leaderCharacterId, characterIds);
		}

		public static BondExpDialogViewData CreateBondExpDialogViewData(DeckView.DeckData data)
		{
			int[] characterIds = (from x in data.MemberDatas.Where((CardDeckCutOutViewDataBase x) =>
				{
					if (x.IsNot6thMember)
					{
						DeckView.DeckData deckData = data;
						return x.CardId != deckData.LeaderCardId;
					}
					return false;
				})
				select x.MasterCharacter?.id ?? 0).ToArray();
			UserBonds[] array = data.MemberDatas.Where((CardDeckCutOutViewDataBase x) =>
			{
				if (x.IsNot6thMember)
				{
					if (!x.ExistsCard())
					{
						return false;
					}
					DeckView.DeckData deckData = data;
					return x.CardId != deckData.LeaderCardId;
				}
				return false;
			}).Select((CardDeckCutOutViewDataBase x) =>
			{
				MasterGameCharacter masterCharacter = data.MemberDatas[0].MasterCharacter;
				MasterBond masterBond = BondsUtility.FindMasterBondPair(masterCharacter.id, x.MasterCharacter.id);
				UserBonds userBonds2 = BondsUtility.GetUserBond(masterBond.groupId);
				if (userBonds2 == null)
				{
					userBonds2 = new UserBonds
					{
						bondsGroupId = masterBond.groupId,
						rank = 1,
						exp = 0
					};
				}
				return userBonds2;
			}).ToArray();
			BondsUpdateExpResultViewData[] array2 = new BondsUpdateExpResultViewData[array.Length];
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					int needsLvUpExp = LevelUtility.GetNeedsLvUpExp("bonds", array[(nint)num].rank);
					UpdateExpResult updateExpResult = new UpdateExpResult();
					UserBonds userBonds = array[(nint)num];
					updateExpResult.afterLevel = (updateExpResult.beforeLevel = userBonds.rank);
					int num3 = (updateExpResult.afterExp = (updateExpResult.beforeExp = userBonds.exp));
					updateExpResult.beforeTotalExp = num3 + needsLvUpExp;
					updateExpResult.afterTotalExp = num3 + needsLvUpExp;
					BondsUpdateExpResultViewData bondsUpdateExpResultViewData = new BondsUpdateExpResultViewData(userBonds.bondsGroupId, updateExpResult);
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (bondsUpdateExpResultViewData is BondsUpdateExpResultViewData)
					{
						array2[(nint)num] = bondsUpdateExpResultViewData;
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num++;
						num2++;
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			return new BondExpDialogViewData(array2, data.MemberDatas[0].MasterCharacter.id, characterIds);
		}

		public void Setup(BondExpDialogViewData bondExpDialogViewData)
		{
			bondExpList.onUpdateItem.AddListener((int _dataIndex, int _itemIndex, global::UnityEngine.GameObject _obj) =>
			{
				global::Sekai.UI.ListViewItem component = _obj.GetComponent<global::Sekai.UI.ListViewItem>();
				BondResultExpCell bondResultExpCell = ((component is null) ? null : (component as BondResultExpCell));
				BondExpDialogViewData bondExpDialogViewData2 = bondExpDialogViewData;
				MasterBond master = BondsUtility.FindMasterBondPair(bondExpDialogViewData2.LeaderCharacterId, bondExpDialogViewData2.CharacterIds[_dataIndex]);
				BondExpDialogViewData bondExpDialogViewData3 = bondExpDialogViewData;
				UpdateExpResult expResult;
				int leaderCharacterId;
				int character2Id;
				MasterBond bond;
				if (master != null)
				{
					BondsUpdateExpResultViewData bondsUpdateExpResultViewData = bondExpDialogViewData3.BondsUpdateExpResultViewDataList.FirstOrDefault((BondsUpdateExpResultViewData v) =>
					{
						MasterBond masterBond = master;
						return v.BondsGroupId == masterBond.groupId;
					});
					BondExpDialogViewData bondExpDialogViewData4 = bondExpDialogViewData;
					int[] characterIds2 = bondExpDialogViewData4.CharacterIds;
					if ((uint)_dataIndex >= (uint)characterIds2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (bondsUpdateExpResultViewData != null)
					{
						expResult = bondsUpdateExpResultViewData.ExpResult;
						if (bondResultExpCell is null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						if (bondResultExpCell is null)
						{
							throw new global::System.NullReferenceException();
						}
						expResult = null;
					}
					leaderCharacterId = bondExpDialogViewData4.LeaderCharacterId;
					character2Id = characterIds2[_dataIndex];
					bond = master;
				}
				else
				{
					int[] characterIds3 = bondExpDialogViewData3.CharacterIds;
					if ((uint)_dataIndex >= (uint)characterIds3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (bondResultExpCell is null)
					{
						throw new global::System.NullReferenceException();
					}
					leaderCharacterId = bondExpDialogViewData3.LeaderCharacterId;
					character2Id = characterIds3[_dataIndex];
					expResult = null;
					bond = null;
				}
				bondResultExpCell.Setup(leaderCharacterId, character2Id, expResult, bond);
			});
			int[] characterIds = bondExpDialogViewData.CharacterIds;
			bondExpList.Refresh(characterIds.Length);
		}
	}
}
