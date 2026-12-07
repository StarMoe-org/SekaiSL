using System.Collections.Generic;
using CP;

namespace Sekai
{
	public class UserDeckModel
	{
		private UserDeck _userData;

		public long UserId => _userData?.userId ?? 0L;

		public int DeckId => _userData?.deckId ?? 0;

		public string Name
		{
			get
			{
				string text = _userData?.name;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public int Leader => _userData?.leader ?? 0;

		public int SubLeader => _userData?.subLeader ?? 0;

		public int Member1 => _userData?.member1 ?? 0;

		public int Member2 => _userData?.member2 ?? 0;

		public int Member3 => _userData?.member3 ?? 0;

		public int Member4 => _userData?.member4 ?? 0;

		public int Member5 => _userData?.member5 ?? 0;

		public bool IsExists => _userData != null;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> MasterGameCharacterUnits { get; }

		public UserDeckModel(UserDeck userData)
		{
			_userData = userData;
			MasterGameCharacterUnits = GetMasterGameCharacterUnits();
		}

		public UserDeckModel(int deckId)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.FirstOrDefault((UserDeck x) => x.deckId == deckId))
		{
		}

		public bool IsContainsCharacter(MasterCharacter2D masterCharacter2D)
		{
			return MasterGameCharacterUnits.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterGameCharacterUnit> x) => masterCharacter2D.characterId == x.Key && x.Value.UnitType == masterCharacter2D.UnitType);
		}

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> GetMasterGameCharacterUnits()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>();
			MasterGameCharacterUnit masterGameCharacterUnit = GetMasterGameCharacterUnit(_userData?.member1 ?? 0);
			if (masterGameCharacterUnit != null)
			{
				dictionary.Add(masterGameCharacterUnit.gameCharacterId, masterGameCharacterUnit);
			}
			MasterGameCharacterUnit masterGameCharacterUnit2 = GetMasterGameCharacterUnit(_userData?.member2 ?? 0);
			if (masterGameCharacterUnit2 != null)
			{
				dictionary.Add(masterGameCharacterUnit2.gameCharacterId, masterGameCharacterUnit2);
			}
			MasterGameCharacterUnit masterGameCharacterUnit3 = GetMasterGameCharacterUnit(_userData?.member3 ?? 0);
			if (masterGameCharacterUnit3 != null)
			{
				dictionary.Add(masterGameCharacterUnit3.gameCharacterId, masterGameCharacterUnit3);
			}
			MasterGameCharacterUnit masterGameCharacterUnit4 = GetMasterGameCharacterUnit(_userData?.member4 ?? 0);
			if (masterGameCharacterUnit4 != null)
			{
				dictionary.Add(masterGameCharacterUnit4.gameCharacterId, masterGameCharacterUnit4);
			}
			MasterGameCharacterUnit masterGameCharacterUnit5 = GetMasterGameCharacterUnit(_userData?.member5 ?? 0);
			if (masterGameCharacterUnit5 != null)
			{
				dictionary.Add(masterGameCharacterUnit5.gameCharacterId, masterGameCharacterUnit5);
			}
			return dictionary;
		}

		private MasterGameCharacterUnit GetMasterGameCharacterUnit(int member)
		{
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(member);
			if (masterCard != null)
			{
				UnitType unitType = masterCard.SupportUnitType;
				if (unitType == UnitType.none)
				{
					unitType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId)?.UnitType ?? UnitType.none;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(masterCard.characterId, unitType);
			}
			return null;
		}
	}
}
