using System;
using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public static class BondsUtility
	{
		public struct BondsHonorStruct
		{
			public int honorId;

			public int level;

			public int wordId;

			public bool isFullSize;

			public bool isReverse;

			public bool useUnitVirtualSinger;

			
		}

		public enum SetupType
		{
			Any,
			LoginBonus,
			Bond,
			BondRankUp
		}

		public static string GetCharacterIconAssetBundleName(int gameCharacterUnitId)
		{
			return $"bonds_honor/character/chr_sd_{gameCharacterUnitId:00}_01";
		}

		public static MasterBondsHonorWord GetMasterHonorWord(int bondsWordId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonorWord(bondsWordId);
		}

		public static MasterBondsHonor GetMasterBondsHonor(int bondsHonorId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(bondsHonorId);
		}

		public static MasterBondsHonor[] FindMasterBondsHonors(int bondsGroupId)
		{
			return (from value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.bondsHonors
				where value.Value.bondsGroupId == bondsGroupId
				select value.Value).ToArray();
		}

		public static MasterBondsHonorWord[] FindMasterBondsHonorWords(int bondsGroupId)
		{
			return (from value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.BondsHonorWords
				where value.Value.bondsGroupId == bondsGroupId
				select value.Value into x
				orderby x.seq
				select x).ToArray();
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorWord> FindMasterBondsHonorWordsHasUser(int bondsGroupId)
		{
			MasterBondsHonorWord[] array = FindMasterBondsHonorWords(bondsGroupId);
			global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorWord> list = new global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorWord>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					MasterBondsHonorWord masterBondsHonorWord = array[(nint)num];
					if (instance.userBondsHonorWords.TryGetValue(masterBondsHonorWord.id, out var _))
					{
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(array[(nint)num]);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return list;
			}
			return list;
		}

		public static MasterBondsHonor[] GetMasterHonors(int bondGroupId)
		{
			return (from bondHonor in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.bondsHonors
				where bondHonor.Value.bondsGroupId == bondGroupId
				select bondHonor.Value).ToArray();
		}

		public static int GetLvMax(MasterBond bond)
		{
			UserCharacter character = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(bond.characterId1);
			UserCharacter character2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(bond.characterId2);
			int lvMax = LevelUtility.GetLvMax("bonds");
			int[] array = new int[3];
			int num = array.Length;
			int num2 = (array[0] = character.characterRank);
			int num3 = (array[1] = character2.characterRank);
			array[2] = lvMax;
			if (num >= 2)
			{
				if ((long)(uint)num == 2L)
				{
					return (num3 >= num2) ? num2 : num3;
				}
				long num4 = (uint)num + -2L;
				int num5 = ((num3 >= num2) ? num2 : num3);
				long num6 = num4;
				long num7 = 0L;
				int num8;
				while (true)
				{
					num8 = array[(nint)(num7 + 2L)];
					if (num6 == 1L)
					{
						break;
					}
					long num9 = num7 + 1L;
					long num10 = num6 + -1L;
					num5 = ((num8 >= num5) ? num5 : num8);
					num6 = num10;
					num7 = num9;
				}
				return (num8 >= num5) ? num5 : num8;
			}
			return num2;
		}

		public static int GetLvFromExp(int lvMax, int exp)
		{
			int num = 0;
			while (true)
			{
				if ((lvMax & ~((int)((uint)lvMax >> 31 << 31) >> 31)) == num)
				{
					num = lvMax;
					break;
				}
				if (GetNeedsLvUpExp(num + 1) > exp)
				{
					break;
				}
				num++;
			}
			return num;
		}

		public static int GetNeedsLvUpExp(int lv)
		{
			MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("bonds", lv);
			if (masterLevel != null)
			{
				return masterLevel.totalExp;
			}
			object[] array = new object[2];
			string text;
			if ("bonds" != null)
			{
				if (!("bonds" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text = "bonds";
			}
			else
			{
				text = null;
			}
			array[0] = text;
			object obj2 = lv;
			if (obj2 != null)
			{
				array[1] = obj2;
				global::CP.LogUtility.LogError("MasterLevelがない. type.{0} lv.{1}", array);
				return 0;
			}
			array[1] = obj2;
			global::CP.LogUtility.LogError("MasterLevelがない. type.{0} lv.{1}", array);
			return 0;
		}

		public static MasterBond FindMasterBondPair(int characterId1, int characterId2)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondAll.ContainsKey(characterId1))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondAll[characterId1].ContainsKey(characterId2))
				{
					return null;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondAll[characterId1][characterId2];
			}
			return null;
		}

		public static UserBonds GetUserBond(int masterBondGroupId)
		{
			UserBonds[] userBonds = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.BondList.userBonds;
			int num = userBonds.Length;
			UserBonds userBonds2;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					userBonds2 = userBonds[(nint)num3];
					if (userBonds2.bondsGroupId == masterBondGroupId)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					userBonds2 = null;
					break;
				}
			}
			else
			{
				userBonds2 = null;
			}
			return userBonds2;
		}

		public static MasterBond GetMasterBond(int characterId1, int bondsGroupId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondAll[characterId1].GetEnumerator();
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current.Value == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_00b8;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_00b8:
				if (enumerator.Current.Value.groupId != bondsGroupId)
				{
					continue;
				}
				((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>.Enumerator)enumerator).Dispose();
				return enumerator.Current.Value;
			}
			global::CP.LogUtility.LogError($"UserDataManager.Instance.BondListにcharacterId1:{characterId1} groupId:{bondsGroupId}がない.");
			return null;
		}

		public static MasterBondsReward GetMasterBondReward(int masterBondGroupId, int rank)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterBondsReward> item in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondRewardAll)
			{
				if (item.Value == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (item.Value.bondsGroupId != masterBondGroupId || item.Value.rank != rank)
				{
					continue;
				}
				return item.Value;
			}
			return null;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterBondsReward> GetMasterBondRewards(int masterBondGroupId, int rank)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondRewardAll.Values.Where((MasterBondsReward x) => x.bondsGroupId == masterBondGroupId && x.rank == rank).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterBondsReward> GetMasterBondRewards(int masterBondGroupId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondRewardAll.Values.Where((MasterBondsReward x) => x.bondsGroupId == masterBondGroupId).ToList();
		}

		public static MasterLevel GetBondsRankMax()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevelMap()["bonds"].Values.OrderByDescending((MasterLevel x) => x.level).First();
		}

		public static global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor userBondsHonor, global::Sekai.MasterBondsHonor masterBondsHonor)>> GetUserBondHonors()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> userBondsHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors;
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)>>(userBondsHonors.Count);
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserBondsHonor> item in userBondsHonors)
			{
				MasterBondsHonor masterBondsHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(item.Value.bondsHonorId);
				global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)> list;
				if (dictionary.TryGetValue(masterBondsHonor.bondsGroupId, out var value))
				{
					list = value;
				}
				else
				{
					list = new global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)>();
					dictionary.Add(masterBondsHonor.bondsGroupId, list);
				}
				(UserBondsHonor, MasterBondsHonor) tuple = default;
				list.Add((item.Value, masterBondsHonor));
			}
			return dictionary;
		}

		public static BondsHonorRaityAndSizeSelectDialog OpenBondsHonorRarityAndSizeSelectDialog(int bondsGroupId, bool useSizeSelector, global::System.Action<global::Sekai.BondsUtility.BondsHonorStruct> onSelected)
		{
			BondsHonorRaityAndSizeSelectDialog bondsHonorRaityAndSizeSelectDialog = ScreenManager.Instance.Show2ButtonDialog<BondsHonorRaityAndSizeSelectDialog>(DialogType.BondsHonorRaityAndSizeSelectDialog, null, null);
			
			bondsHonorRaityAndSizeSelectDialog.OnSelected = onSelected;
			bondsHonorRaityAndSizeSelectDialog.ChangeDecideButtonSE("SE_UI_LAYER_ADD");
			return bondsHonorRaityAndSizeSelectDialog;
		}

		public static UnitType[] GenerateViewUnitType(int[] characterIds)
		{
			UnitType[] array = new UnitType[2]
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterIds[0]).UnitType,
				UnitType.none
			};
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			if (1u >= (uint)characterIds.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			MasterGameCharacter masterGameCharacter = instance.GetMasterGameCharacter(characterIds[1]);
			if (masterGameCharacter == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (1u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			UnitType unitType = array[0];
			UnitType unitType2 = (array[1] = masterGameCharacter.UnitType);
			if (unitType == UnitType.piapro)
			{
				array[0] = unitType2;
			}
			else if (unitType2 == UnitType.piapro)
			{
				array[1] = unitType;
			}
			return array;
		}

		public static bool HasHonorWord(int honorWordId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonorWords.ContainsKey(honorWordId);
		}

		public static bool HasBondsHonor(int masterBondsHonorId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors.ContainsKey(masterBondsHonorId);
		}

		public static string GetBondHonorRewardName(MasterBondsHonor bondsHonor, int level)
		{
			
		 return default; }

		public static string GetBondHonorWordRewardName(MasterBondsHonorWord bondsHonor)
		{
			return string.Format(WordingManager.Get("WORD_HONOR_WORD_GET_HOLDER"), bondsHonor.name);
		}

		
	}
}
