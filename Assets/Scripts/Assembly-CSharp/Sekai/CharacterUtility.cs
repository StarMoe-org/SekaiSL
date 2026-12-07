using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CriWare;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class CharacterUtility
	{
		public const string SPINE_FLIP_MODEL_SUFFIX = "_r";

		public const string SYSTEM_VOICE_PREFIX_PRACTICE = "practice";

		public const string SYSTEM_VOICE_PREFIX_TRAINING = "training";

		public const string SYSTEM_VOICE_PREFIX_LIVE_RESULT_CLEAR = "result_clear";

		public const string SYSTEM_VOICE_PREFIX_LIVE_RESULT_FAILED = "result_failed";

		public const int MIKU_CHARACTER_ID = 21;

		public static bool IsEnabledFlipDisplay(Character2DModel character2D)
		{
			return character2D.CharacterType switch
			{
				Character2DModel.Character2DType.game_character => IsEnabledGameCharacterFlipDisplay(character2D.CharacterId), 
				Character2DModel.Character2DType.sub_game_character => character2D.IsEnabledFlipDisplay, 
				_ => true, 
			};
		}

		private static bool IsEnabledGameCharacterFlipDisplay(int gameCharacterId)
		{
			MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(gameCharacterId);
			if (masterGameCharacter != null)
			{
				return masterGameCharacter.UnitType != UnitType.piapro;
			}
			return true;
		}

		public static string LoadSystemVoice(MasterGameCharacter character, MasterCard card)
		{
			return LoadSystemVoice(character, card.supportUnit);
		}

		public static string LoadSystemVoice(MasterGameCharacter character, string supportUnit)
		{
			string text;
			if (OutGameController.Instance.LocalSettings.IsAdditionalVoice)
			{
				try
				{
					string unit = (((uint)character.SupportUnitType > 1u) ? character.unit : ((supportUnit == "none") ? character.unit : supportUnit));
					MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D("game_character", character.id, unit, isNextGrade: false);
					if (masterCharacter2D != null)
					{
						text = AssetBundleNames.GetSystemVoiceBundleName(masterCharacter2D.assetName);
						bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(text);
						return text;
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					text = string.Empty;
					return text;
				}
			}
			text = string.Empty;
			return text;
		}

		public static void PlaySystemVoice(string voiceFileName, global::System.Action onFinished, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			if (OutGameController.Instance.LocalSettings.IsAdditionalVoice)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(voiceFileName, 1f, onPlay, onFinished);
			}
			else
			{
				onFinished?.Invoke();
			}
		}

		public static void PlaySystemVoice(MasterGameCharacter character, string unit, string prefix, int no, global::System.Action onFinished, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			if (OutGameController.Instance.LocalSettings.IsAdditionalVoice)
			{
				string voiceName = GetVoiceName(character, unit, prefix, no);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(voiceName, 1f, onPlay, onFinished);
			}
			else
			{
				onFinished?.Invoke();
			}
		}

		private static string GetVoiceName(MasterGameCharacter character, string unit, string prefix, int no)
		{
			SupportUnitType supportUnitType = character.SupportUnitType;
			if ((uint)supportUnitType >= 1u && (uint)(supportUnitType + -1) <= 1u)
			{
				string text = ((unit == "none") ? UnitType.piapro.ToString() : unit);
				object[] array = new object[4] { prefix, character.id, text, null };
				object obj = no;
				if (obj != null)
				{
					array[3] = obj;
					return string.Format("system_{0}_{1:D3}_{2}_{3:D3}", array);
				}
				array[3] = obj;
				return string.Format("system_{0}_{1:D3}_{2}_{3:D3}", array);
			}
			return $"system_{prefix}_{character.id:D3}_{no:D3}";
		}

		public static MasterGameCharacter GetMasterGameCharacter(int charaId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(charaId);
		}

		public static MasterCharacter2D ConvertGameCharacterUnitToCharacter2D(int characterUnitId)
		{
			MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterUnitId);
			if (masterGameCharacterUnit != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D("game_character", masterGameCharacterUnit.gameCharacterId, masterGameCharacterUnit.unit);
			}
			return null;
		}

		public static (int gameCharacterId, UnitType unitType) ParseGameCharacterUnitIdOf(int gameCharacterUnitId)
		{
			int item = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GameCharacterUnitId2GameCharacterId(gameCharacterUnitId);
			UnitType item2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GameCharacterUnitId2UnitType(gameCharacterUnitId);
			(int, UnitType) tuple = default;
			return (gameCharacterId: item, unitType: item2);
		}

		public static global::UnityEngine.Color GetCharacterUnitColor(int gameCharacterUnitId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(gameCharacterUnitId).Color;
		}

		public static UnitType GetCharacterUnitType(int gameCharacterUnitId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(gameCharacterUnitId).UnitType;
		}

		public static global::System.Collections.Generic.List<int> GetAllCharacterIds()
		{
			global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> masterGameCharacterList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList();
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(masterGameCharacterList.Count);
			if (masterGameCharacterList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(masterGameCharacterList[num].id);
					if (num + 1 >= masterGameCharacterList.Count)
					{
						break;
					}
					num++;
				}
			}
			list.Sort((int a, int b) => a - b);
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.UnitType> GetUnitTypesFrom(global::System.Collections.Generic.List<int> characterIds)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> masterGameCharacterList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList();
			global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::System.Collections.Generic.List<int>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::System.Collections.Generic.List<int>>();
			global::System.Collections.Generic.List<global::Sekai.UnitType> list2;
			global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::System.Collections.Generic.List<int>>.Enumerator enumerator;
			if (masterGameCharacterList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.List<int> list;
					if (dictionary.TryGetValue(masterGameCharacterList[num].UnitType, out var value))
					{
						list = value;
					}
					else
					{
						list = new global::System.Collections.Generic.List<int>();
						dictionary.Add(masterGameCharacterList[num].UnitType, list);
					}
					list.Add(masterGameCharacterList[num].id);
					if (num + 1 >= masterGameCharacterList.Count)
					{
						break;
					}
					num++;
				}
				list2 = new global::System.Collections.Generic.List<global::Sekai.UnitType>(dictionary.Count);
				enumerator = dictionary.GetEnumerator();
			}
			else
			{
				list2 = new global::System.Collections.Generic.List<global::Sekai.UnitType>(dictionary.Count);
				enumerator = dictionary.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<global::Sekai.UnitType, global::System.Collections.Generic.List<int>> current = enumerator.Current;
					int num2 = 0;
					while (true)
					{
						if (num2 < current.Value.Count)
						{
							if (!characterIds.Contains(current.Value[num2]))
							{
								break;
							}
							num2++;
							continue;
						}
						list2.Add(current.Key);
						break;
					}
				}
				return list2;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static UnitType FilterTypeToUnitType(CardList.FilterUnit filterUnit)
		{
			if ((uint)(filterUnit + -1) < 6u)
			{
				return (filterUnit + -1 == CardList.FilterUnit.All) ? UnitType.light_sound : ((filterUnit + -1 == CardList.FilterUnit.Unit1) ? UnitType.idol : ((filterUnit + -1 == CardList.FilterUnit.Unit2) ? UnitType.street : ((filterUnit + -1 == CardList.FilterUnit.Unit3) ? UnitType.theme_park : ((filterUnit + -1 != CardList.FilterUnit.Unit4) ? UnitType.piapro : UnitType.school_refusal))));
			}
			object[] array = new object[1];
			object obj = filterUnit;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("不明なfilterUnit（ユニット） name.{0}", array);
				return UnitType.none;
			}
			array[0] = obj;
			global::CP.LogUtility.LogError("不明なfilterUnit（ユニット） name.{0}", array);
			return UnitType.none;
		}

		public static CardList.FilterUnit UnitTypeToFilterType(UnitType unitType)
		{
			if ((uint)(unitType + -1) < 6u)
			{
				return (unitType + -1 == UnitType.none) ? CardList.FilterUnit.Unit6 : ((unitType + -1 == UnitType.piapro) ? CardList.FilterUnit.Unit1 : ((unitType + -1 == UnitType.theme_park) ? CardList.FilterUnit.Unit2 : ((unitType + -1 == UnitType.idol) ? CardList.FilterUnit.Unit3 : ((unitType + -1 != UnitType.street) ? CardList.FilterUnit.Unit5 : CardList.FilterUnit.Unit4))));
			}
			object[] array = new object[1];
			object obj = unitType;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("不明なunitType name.{0}", array);
				return CardList.FilterUnit.All;
			}
			array[0] = obj;
			global::CP.LogUtility.LogError("不明なunitType name.{0}", array);
			return CardList.FilterUnit.All;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> GetUnitCharacters(UnitType unitType)
		{
			return (from character in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
				where character.UnitType == unitType
				orderby character.id
				select character).ToList();
		}

		public static MasterGameCharacterUnit GetMasterCharacterUnitId(int characterId, UnitType unitType)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterId, unitType);
		}

		public static int GetMasterCharacterId(int characterUnitId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterUnitId)?.gameCharacterId ?? 0;
		}

		public static bool IsMiku(int characterId)
		{
			return characterId == 21;
		}

		public static string GetMikuCharacterIconSuffix(UnitType unitType)
		{
			if ((uint)(unitType + -2) <= 4u)
			{
				return unitType switch
				{
					UnitType.theme_park => "_5", 
					UnitType.idol => "_3", 
					UnitType.street => "_4", 
					UnitType.light_sound => "_2", 
					_ => "_6", 
				};
			}
			return "";
		}

		public static int[] UncheckedCharacterIdsToCheckedCharacterIds(int[] uncheckedCharacterIds)
		{
			int[] array = (from character in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
				select character.id).ToArray();
			if (uncheckedCharacterIds.IsNullOrEmpty())
			{
				return array;
			}
			return array.Where((int id) => !uncheckedCharacterIds.Contains(id)).ToArray();
		}

		public static int[] UncheckedCharacterUnitIdsToCheckedCharacterUnitIds(int[] uncheckedCharacterIds)
		{
			int[] array = (from character in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterGameCharacterUnit()
				select character.id).ToArray();
			if (uncheckedCharacterIds.IsNullOrEmpty())
			{
				return array;
			}
			return array.Where((int id) => !uncheckedCharacterIds.Contains(id)).ToArray();
		}

		public static int[] CheckedCharacterIdsToUnCheckedCharacterIds(int[] checkedCharacterIds)
		{
			return (from character in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
				select character.id into id
				where !checkedCharacterIds.Contains(id)
				select id).ToArray();
		}

		public static int[] CheckedCharacterUnitIdsToUnCheckedCharacterUnitIds(int[] checkedCharacterUnitIds)
		{
			return (from character in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterGameCharacterUnit()
				select character.id into id
				where !checkedCharacterUnitIds.Contains(id)
				select id).ToArray();
		}

		public static CardList.FilterUnit GetFilterUnit(int gameCharacterId)
		{
			MasterGameCharacter masterGameCharacter = GetMasterGameCharacter(gameCharacterId);
			if (masterGameCharacter != null)
			{
				return UnitTypeToFilterType(masterGameCharacter.UnitType);
			}
			return CardList.FilterUnit.All;
		}

		public static string GetCharacterFullName(int gameCharacterId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(gameCharacterId).FullName;
		}

		public static string GetCharacterName(int gameCharacterUnitId)
		{
			(int, UnitType) tuple = ParseGameCharacterUnitIdOf(gameCharacterUnitId);
			return GetCharacterName(tuple.Item1, tuple.Item2);
		}

		public static string GetCharacterName(int gameCharacterId, UnitType unitType)
		{
			string characterFullName = GetCharacterFullName(gameCharacterId);
			if (IsSekaiVirtualSinger(gameCharacterId, unitType))
			{
				return characterFullName + "[" + UnitUtility.GetName(unitType) + "]";
			}
			return characterFullName;
		}

		public static bool IsSekaiVirtualSinger(int gameCharacterId, UnitType unitType)
		{
			MasterGameCharacterUnit masterCharacterUnitId = GetMasterCharacterUnitId(gameCharacterId, unitType);
			if (masterCharacterUnitId != null)
			{
				MasterGameCharacter masterGameCharacter = GetMasterGameCharacter(masterCharacterUnitId.gameCharacterId);
				if (masterGameCharacter != null)
				{
					if (masterGameCharacter.UnitType != UnitType.piapro)
					{
						return false;
					}
					return (uint)(masterCharacterUnitId.UnitType + -2) < 5u;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"gameCharacterId:{masterCharacterUnitId.gameCharacterId}に紐づくMasterGameCharacterが存在しませんでした.");
				return false;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"gameCharacterId:{gameCharacterId}, unitType:{unitType.ToString()}に紐づくMasterGameCharacterUnitが存在しませんでした.");
			return false;
		}
	}
}
