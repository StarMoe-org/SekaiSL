using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;


namespace Sekai
{
	public class CardDetailViewDataBase : CardViewDataBase
	{
		public new MasterSkill MasterSkill { get; set; }

		public MasterCardEpisodeModel MasterCardEpisodeFirst { get; set; }

		public MasterCardEpisodeModel MasterCardEpisodeLast { get; set; }

		public UserCardEpisodeModel UserCardEpisodeFirst { get; set; }

		public UserCardEpisodeModel UserCardEpisodeLast { get; set; }

		public new global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAnother3dmvCutIn> MasterAnother3dmvCutIns { get; private set; }

		public int Unit { get; set; }

		public int CardExp { get; set; }

		public int CardExpNeedNowLv { get; set; }

		public int CardExpNeedNextLv { get; set; }

		public int SkillExp { get; set; }

		public int SkillExpNeedNowLv { get; set; }

		public int SkillExpNeedNextLv { get; set; }

		public bool ExistEpisode { get; set; }

		public string EpisodeNameFirst { get; set; }

		public string EpisodeNameLast { get; set; }

		public bool IsLockEpisodeFirst { get; set; }

		public bool IsLockEpisodeLast { get; set; }

		public bool IsUnreadEpisodeFirst { get; set; }

		public bool IsUnreadEpisodeLast { get; set; }

		public bool BackupIllustNormal { get; set; }

		public bool HasAnother3dmvCutin
		{
			get
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAnother3dmvCutIn> enumerable = MasterAnother3dmvCutIns;
				if (enumerable == null)
				{
					return false;
				}
				return enumerable.Count() > 0;
			}
		}

		protected CardDetailViewDataBase()
		{
		}

		public CardDetailViewDataBase(UserCard userCard)
			: base(userCard)
		{
		}

		public CardDetailViewDataBase(UserResource resource)
			: base(resource)
		{
		}

		

		protected override void SetupCardIdDataExtensions()
		{
			MasterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(MasterCard.skillId);
			if (MasterSkill != null)
			{
				MasterAnother3dmvCutIns = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAnother3DMVCutInsByCardId(CardId);
				return;
			}
			object[] array = new object[2] { CardId, null };
			object obj = MasterCard.skillId;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("Not found Master Card Skill. cardId.{0} skillId.{1}", array);
			}
			else
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("Not found Master Card Skill. cardId.{0} skillId.{1}", array);
			}
		}

		protected override void SetupUserCardDataExtensions(bool updatedUserCard = true)
		{
			UserCard userCard = UserCard;
			if (userCard != null)
			{
				CardExp = userCard.totalExp;
				SkillExp = userCard.totalSkillExp;
				bool flag = userCard.episodes.IsNullOrEmpty();
				ExistEpisode = !flag;
				if (!flag)
				{
					UserCardEpisode[] episodes = UserCard.episodes;
					if (episodes.Length == 2)
					{
						MasterCardEpisodeFirst = new MasterCardEpisodeModel(episodes[0].cardEpisodeId);
						object[] array;
						UserCardEpisode userCardEpisode;
						if (MasterCardEpisodeFirst != null)
						{
							MasterCardEpisodeLast = new MasterCardEpisodeModel(UserCard.episodes[1].cardEpisodeId);
							if (MasterCardEpisodeLast != null)
							{
								UserCardEpisodeFirst = new UserCardEpisodeModel(UserCard.episodes[0]);
								UserCardEpisodeModel userCardEpisodeModel = UserCardEpisodeFirst;
								IsLockEpisodeFirst = userCardEpisodeModel.IsLockedScenario;
								
								UserCard userCard2 = UserCard;
								
								UserCardEpisodeLast = new UserCardEpisodeModel(userCard2.episodes[1]);
								UserCardEpisodeModel userCardEpisodeModel2 = UserCardEpisodeLast;
								IsLockEpisodeLast = userCardEpisodeModel2.IsLockedScenario;
								
								goto IL_0949;
							}
							array = new object[2];
							object obj = UserCard.cardId;
							if (obj != null && !(obj is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[0] = obj;
							userCardEpisode = UserCard.episodes[1];
						}
						else
						{
							array = new object[2];
							object obj2 = UserCard.cardId;
							if (obj2 != null && !(obj2 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[0] = obj2;
							userCardEpisode = UserCard.episodes[0];
						}
						object obj3 = userCardEpisode.cardEpisodeId;
						string formatMessage;
						if (obj3 != null)
						{
							if (((!array.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[1] = obj3;
							formatMessage = "Not found Master Card Episode. cardId.{0} cardEpisodeId.{1}";
						}
						else
						{
							array[1] = obj3;
							formatMessage = "Not found Master Card Episode. cardId.{0} cardEpisodeId.{1}";
						}
						global::CP.LogUtility.LogError(formatMessage, array);
					}
					else
					{
						object[] array = new object[2] { UserCard.cardId, null };
						object obj4 = UserCard.episodes.Length;
						if (obj4 != null)
						{
							array[1] = obj4;
							global::CP.LogUtility.LogError("User Card episodes.Length is different. cardId.{0} episodes.Length{1}", array);
						}
						else
						{
							array[1] = obj4;
							global::CP.LogUtility.LogError("User Card episodes.Length is different. cardId.{0} episodes.Length{1}", array);
						}
					}
					return;
				}
			}
			else
			{
				CardExp = 0;
				SkillExp = 0;
				global::System.Collections.Generic.List<global::Sekai.MasterCardEpisode> masterCardEpisodeByCardId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisodeByCardId(CardId);
				MasterCardEpisodeModel masterCardEpisodeModel;
				if (masterCardEpisodeByCardId != null)
				{
					MasterCardEpisode masterCardEpisode = masterCardEpisodeByCardId.FirstOrDefault();
					masterCardEpisodeModel = ((masterCardEpisode != null) ? new MasterCardEpisodeModel(masterCardEpisode) : null);
				}
				else
				{
					masterCardEpisodeModel = null;
				}
				MasterCardEpisodeFirst = masterCardEpisodeModel;
				global::System.Collections.Generic.List<global::Sekai.MasterCardEpisode> masterCardEpisodeByCardId2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisodeByCardId(CardId);
				MasterCardEpisodeModel masterCardEpisodeModel2;
				if (masterCardEpisodeByCardId2 != null)
				{
					MasterCardEpisode masterCardEpisode2 = masterCardEpisodeByCardId2.LastOrDefault();
					masterCardEpisodeModel2 = ((masterCardEpisode2 != null) ? new MasterCardEpisodeModel(masterCardEpisode2) : null);
				}
				else
				{
					masterCardEpisodeModel2 = null;
				}
				MasterCardEpisodeLast = masterCardEpisodeModel2;
				UserCardEpisodeFirst = new UserCardEpisodeModel(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(CardId)?.UserCardEpisodeFirst());
				UserCardEpisodeLast = new UserCardEpisodeModel(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(CardId)?.UserCardEpisodeSecond());
				if (MasterCardEpisodeFirst != null)
				{
					MasterCardEpisodeModel masterCardEpisodeModel3 = MasterCardEpisodeLast;
					ExistEpisode = masterCardEpisodeModel3 != null;
					if (masterCardEpisodeModel3 != null)
					{
						IsLockEpisodeFirst = true;
						IsLockEpisodeLast = true;
						IsUnreadEpisodeFirst = true;
						IsUnreadEpisodeLast = true;
					}
				}
				else
				{
					ExistEpisode = false;
				}
			}
			IL_0949:
			int cardLvMax = CardUtility.GetCardLvMax(MasterCard.RarityType, IsTraining);
			int lv = Lv;
			CardExpNeedNowLv = CardUtility.GetNeedsCardLvUpExp(lv);
			int needsCardLvUpExp = CardUtility.GetNeedsCardLvUpExp((lv + 1 < cardLvMax) ? (lv + 1) : cardLvMax);
			MasterCard masterCard = MasterCard;
			CardExpNeedNextLv = needsCardLvUpExp;
			int skillLvMax = CardUtility.GetSkillLvMax(masterCard);
			int skillLv = SkillLv;
			int needsSkillLvUpExp = CardUtility.GetNeedsSkillLvUpExp(MasterCard, skillLv);
			MasterCard masterCard2 = MasterCard;
			SkillExpNeedNowLv = needsSkillLvUpExp;
			int needsSkillLvUpExp2 = CardUtility.GetNeedsSkillLvUpExp(masterCard2, (skillLv + 1 < skillLvMax) ? (skillLv + 1) : skillLvMax);
			bool flag2 = ExistEpisode;
			SkillExpNeedNextLv = needsSkillLvUpExp2;
			if (flag2)
			{
				EpisodeNameFirst = MasterCardEpisodeFirst?.Title;
				EpisodeNameLast = MasterCardEpisodeLast?.Title;
			}
			BackupIllustNormal = IsIllustNormal;
		}
	}
}
