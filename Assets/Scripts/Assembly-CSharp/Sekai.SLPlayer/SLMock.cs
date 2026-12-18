using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The account SekaiSL runs with (no server): every song and vocal owned, and one deck of five fully grown cards. The
	/// live's score and skills come from the deck (LiveDeckData).
	/// Shape follows SekaiMV's MVMock.
	/// </summary>
	public static class SLMock
	{
		public const long MockUserId = 1000000000000001L;

		public const int DeckId = 1;

		/// <summary>The deck's cards and their power ("cardId:power ..."), for the remote control.</summary>
		public static string DeckInfo { get; private set; } = string.Empty;

		/// <summary>The deck's cards, leader first.</summary>
		public static int[] DeckCardIds { get; private set; } = new int[0];

		/// <summary>Which of <see cref="DeckCardIds"/> show their trained picture.</summary>
		public static bool[] DeckTrained { get; private set; } = new bool[0];

		/// <summary>The deck's own total power (sum of the cards' CardUtility.GetTotalPower), what 卡组 uses without a power set.</summary>
		public static int DeckPower { get; private set; }

		/// <summary>The skills of the strongest deck's members, leader first (what a 卡组 slot without a chosen skill keeps).</summary>
		public static int[] StrongestSkills { get; private set; } = new int[0];

		/// <summary>The skill and skill level of each member of the deck the live plays with, leader first.</summary>
		public static int[] DeckSkills { get; private set; } = new int[0];

		public static int[] DeckLevels { get; private set; } = new int[0];

		/// <summary>The skill a member uses: the trained skill of a card that switches when it shows trained (LiveDeckMember.UseDoubleSkill).</summary>
		public static int SkillOf(UserCard u)
		{
			MasterCard card = M.GetMasterCard(u.cardId);
			return card.HasSpecialTrainingSkill && u.defaultImage == "special_training" ? card.specialTrainingSkillId.Value : card.skillId;
		}

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>The SLDeck.Version the account was built with.</summary>
		private static int deckVersion = -1;

		/// <summary>Builds the account again when the 卡组 settings changed since (before a live).</summary>
		public static void Refresh()
		{
			if (deckVersion != SLDeck.Version) Use();
		}

		/// <summary>Builds the account from the loaded master data and hands it to UserDataManager.</summary>
		public static void Use()
		{
			deckVersion = SLDeck.Version;
			SuiteUser s = Build();
			Normalize(s);
			Users.UpdateAll(s);
			// The game's clock is the server's (TimeUtility.GetCurrentTimestamp = last server date + time since): without one it reads 1970.
			M.SaveSystemData(new SystemResponse { serverDate = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
		}

		private static SuiteUser Build()
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var s = new SuiteUser();
			Dictionary<CardRarityType, MasterCardRarity> rarities = M.GetMasterCardRarityMap();
			List<MasterCard> all = M.GetMasterCardMap().Values.OrderBy(c => c.id).ToList();
			// The deck the normal score is played with: of every character's fully grown 4-star cards (trained, top level, master
			// rank 5, skill level max, side stories read) the strongest, then the five strongest of those, as the game's
			// CardUtility.GetTotalPower counts them. The leader is the strongest card.
			UserCard Grown(MasterCard mc)
			{
				rarities.TryGetValue(mc.RarityType, out MasterCardRarity r);
				bool trainable = mc.RarityType == CardRarityType.rarity_4 || mc.RarityType == CardRarityType.rarity_3;
				return new UserCard
				{
					userId = MockUserId,
					cardId = mc.id,
					level = r == null ? 1 : trainable && r.trainingMaxLevel > 0 ? r.trainingMaxLevel : r.maxLevel,
					skillLevel = r == null ? 1 : Math.Max(1, r.maxSkillLevel),
					masterRank = 5,
					specialTrainingStatus = trainable ? "done" : "not_doing",
					defaultImage = trainable ? "special_training" : "original",
					createdAt = now,
					episodes = (M.GetMasterCardEpisodeByCardId(mc.id) ?? new List<MasterCardEpisode>())
						.Select(e => new UserCardEpisode { cardEpisodeId = e.id, scenarioStatus = "already_read", scenarioStatusReasons = new string[0] }).ToArray()
				};
			}
			List<UserCard> deckCards = all.Where(c => c.RarityType == CardRarityType.rarity_4)
				.Select(c => (card: c, user: Grown(c)))
				.Select(x => (x.card, x.user, power: CardUtility.GetTotalPower(x.card, x.user)))
				.GroupBy(x => x.card.characterId)
				.Select(g => g.OrderByDescending(x => x.power).ThenByDescending(x => x.card.id).First())
				.OrderByDescending(x => x.power).ThenBy(x => x.card.characterId)
				.Take(5).Select(x => x.user).ToList();
			if (deckCards.Count < 5)
			{
				// Master data without 4-star cards (never in the game's data): the first card of each of the first five characters.
				deckCards = all.GroupBy(c => c.characterId).OrderBy(g => g.Key).Take(5).Select(g => Grown(g.First())).ToList();
			}
			StrongestSkills = deckCards.Select(SkillOf).ToArray();
			deckCards = ApplyDeckSettings(deckCards, Grown);
			DeckPower = deckCards.Sum(u => CardUtility.GetTotalPower(M.GetMasterCard(u.cardId), u));
			DeckSkills = deckCards.Select(SkillOf).ToArray();
			DeckLevels = deckCards.Select(u => u.skillLevel).ToArray();
			s.userCards = deckCards.ToArray();
			DeckInfo = string.Join(" ", deckCards.Select(u => u.cardId + ":" + CardUtility.GetTotalPower(M.GetMasterCard(u.cardId), u) + ":skill" + SkillOf(u) + "/" + u.skillLevel));
			List<UserCard> deck = deckCards;
			DeckCardIds = deck.Select(u => u.cardId).ToArray();
			DeckTrained = deck.Select(u => u.defaultImage == "special_training").ToArray();
			int Member(int i) => i < deck.Count ? deck[i].cardId : 0;
			s.userRegistration = new UserRegistration { userId = MockUserId, platform = "android", registeredAt = (ulong)now };
			s.userGamedata = new UserGamedata { userId = MockUserId, name = "SekaiSL", deck = DeckId, rank = 1 };
			s.userProfile = new UserProfile { word = string.Empty, profileImageType = "leader", twitterId = string.Empty };
			// The header (added by the editor scene, hidden there) shows the account's crystals.
			s.userChargedCurrency = new ChargedCurrency { paid = 0, free = 0, paidUnitPrices = new List<UserGamedata.PaidUnitPrice>() };
			s.userDecks = new[]
			{
				new UserDeck
				{
					userId = MockUserId, deckId = DeckId, name = "1", leader = Member(0), subLeader = Member(1),
					member1 = Member(0), member2 = Member(1), member3 = Member(2), member4 = Member(3), member5 = Member(4)
				}
			};
			s.userCharacters = M.GetMasterGameCharacterList().Select(c => new UserCharacter { userId = MockUserId, characterId = c.id, characterRank = 1 }).ToArray();
			s.userMusics = M.GetMasterMusicAllMap().Keys.Select(id => new UserMusic { musicId = id }).ToArray();
			// Every vocal owned, covers included: MusicUtility.IsOwnedMusicVocal reads this list.
			s.userMusicVocals = (M.GetMasterMusicVocalAll() ?? new MasterMusicVocal[0])
				.Select(v => new UserMusicVocal { musicId = v.musicId, musicVocalId = v.id }).ToList();
			return s;
		}

		/// <summary>
		/// The 卡组 settings (SLDeck) on the strongest deck: a member whose card lacks its skill (the chosen one, or the default
		/// 分卡) is replaced by a card that has it (its trained skill shown trained, its own skill untrained for cards that
		/// switch), and each member's skill level set.
		/// </summary>
		private static List<UserCard> ApplyDeckSettings(List<UserCard> strongest, Func<MasterCard, UserCard> grown)
		{
			SLDeck.Settings set = SLDeck.Current;
			var deck = new List<UserCard>(strongest);
			// Members whose card already has their skill keep it (and its character); the others get a card that has it.
			bool Keeps(int i) => i >= SLDeck.Members || SLDeck.SkillOf(i) == 0 || SkillOf(deck[i]) == SLDeck.SkillOf(i);
			var taken = new HashSet<int>(Enumerable.Range(0, deck.Count).Where(Keeps).Select(i => deck[i].cardId));
			var characters = new HashSet<int>(taken.Select(id => M.GetMasterCard(id).characterId));
			for (int i = 0; i < deck.Count && i < SLDeck.Members; i++)
			{
				int skillId = SLDeck.SkillOf(i);
				MasterCard card = M.GetMasterCard(deck[i].cardId);
				if (!Keeps(i))
				{
					MasterCard with = SLDeck.CardWith(skillId, taken, characters);
					if (with != null)
					{
						card = with;
						deck[i] = grown(with);
						if (with.HasSpecialTrainingSkill && with.specialTrainingSkillId != skillId) deck[i].defaultImage = "original";
					}
					taken.Add(card.id);
					characters.Add(card.characterId);
				}
				MasterSkill skill = M.GetMasterSkill(SkillOf(deck[i]));
				int max = SLDeck.MaxLevel(skill);
				deck[i].skillLevel = set.Levels[i] > 0 ? Mathf.Min(set.Levels[i], max) : Mathf.Min(deck[i].skillLevel, max);
			}
			return deck;
		}

		/// <summary>The server sends [] for an empty list, never null; some managers only build their maps from a non-null array.</summary>
		private static void Normalize(SuiteUser s)
		{
			foreach (System.Reflection.FieldInfo field in typeof(SuiteUser).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public))
			{
				if (field.FieldType.IsArray && field.GetValue(s) == null)
				{
					field.SetValue(s, Array.CreateInstance(field.FieldType.GetElementType(), 0));
				}
			}
		}
	}
}
