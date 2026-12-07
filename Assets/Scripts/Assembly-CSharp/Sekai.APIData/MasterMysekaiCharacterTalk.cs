using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using JetBrains.Annotations;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalk : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const int INVALID_ID = 0;

		[global::MessagePack.IgnoreMemberAttribute]
		private bool? _isCommonSomeCharacterTalkCache;

		[global::MessagePack.IgnoreMemberAttribute]
		private int[] _appearanceCharacterUnitIds;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiGameCharacterUnitGroupId")]
		public int mysekaiGameCharacterUnitGroupId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditionGroupId")]
		public int mysekaiCharacterTalkConditionGroupId;

		[global::MessagePack.KeyAttribute("mysekaiSiteGroupId")]
		public int mysekaiSiteGroupId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTermId")]
		public int mysekaiCharacterTalkTermId;

		[global::MessagePack.KeyAttribute("characterArchiveMysekaiCharacterTalkGroupId")]
		public int characterArchiveMysekaiCharacterTalkGroupId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("lua")]
		public string lua;

		[global::MessagePack.KeyAttribute("isEnabledForMulti")]
		public bool isEnabledForMulti;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsFixtureActionTalk
		{
			get
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = GetMysekaiCharacterTalkConditions();
				if (mysekaiCharacterTalkConditions != null)
				{
					if (mysekaiCharacterTalkConditions.Count() < 1)
					{
						return false;
					}
					int num = 0;
					
					while (true)
					{
						
						
						if (num + 1 >= mysekaiCharacterTalkConditions.Count())
						{
							break;
						}
						num++;
					}
					
				}
				return false;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsCommonSomeCharacterTalk
		{
			get
			{
				if (!((bool?)_isCommonSomeCharacterTalkCache).HasValue)
				{
					bool value = DecideIsCommonSomeCharacterTalk();
					bool? flag = null;
					_isCommonSomeCharacterTalkCache = value;
				}
				return _isCommonSomeCharacterTalkCache.Value;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public string CharacterNames => (from unitIId in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(mysekaiGameCharacterUnitGroupId).GameCharacterUnitIds
			where unitIId != 0
			select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(unitIId) into unit
			select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(unit.gameCharacterId) into gameCharacter
			select gameCharacter.FullName).Aggregate((string current, string name) => current + ", " + name);

		

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] AppearanceCharacterUnitIds
		{
			get
			{
				int[] array = _appearanceCharacterUnitIds;
				if (array == null)
				{
					array = (_appearanceCharacterUnitIds = CreateAppearanceCharacterUnitIds());
				}
				return array;
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> GetMysekaiCharacterTalkConditions()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> mysekaiCharacterTalkConditionGroup = GetMysekaiCharacterTalkConditionGroup();
			if (mysekaiCharacterTalkConditionGroup != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition>();
				{
					foreach (MasterMysekaiCharacterTalkConditionGroup item in mysekaiCharacterTalkConditionGroup)
					{
						MasterMysekaiCharacterTalkCondition mysekaiCharacterTalkCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkCondition(item.mysekaiCharacterTalkConditionId);
						if (mysekaiCharacterTalkCondition != null)
						{
							list.Add(mysekaiCharacterTalkCondition);
						}
						else
						{
							global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"mysekaiCharacterTalkConditionId:{item.mysekaiCharacterTalkConditionId}に紐づくMasterMysekaiCharacterTalkConditionが存在しませんでした");
						}
					}
					return list;
				}
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MasterMysekaiCharacterTalk:{id}のmysekaiCharacterTalkConditionGroupId:{mysekaiCharacterTalkConditionGroupId}に紐づくGetMysekaiCharacterTalkConditionGroupが存在しませんでした");
			return null;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> GetMysekaiCharacterTalkConditionGroup()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkConditionGroup(mysekaiCharacterTalkConditionGroupId);
		}

		public MasterMysekaiGameCharacterUnitGroup GetMysekaiGameCharacterUnitGroup()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(mysekaiGameCharacterUnitGroupId);
		}

		public MasterMysekaiSiteGroup[] GetMasterMysekaiSiteGroup()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteGroup(mysekaiSiteGroupId);
		}

		public MasterMysekaiCharacterTalkTerm GetMasterMysekaiCharacterTalkTerm()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTerm(mysekaiCharacterTalkTermId);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MasterMysekaiCharacterTalkTweet GetMasterMysekaiCharacterTalkTweet()
		{
			MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreAction = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreAction(id);
			if (masterMysekaiCharacterTalkPreAction != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkTweetId);
			}
			return null;
		}

		public bool ExistsCharacter(int character2DId)
		{
			int[] appearanceCharacterUnitIds = AppearanceCharacterUnitIds;
			int num = appearanceCharacterUnitIds.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				if (global::Sekai.CharacterUtility.ConvertGameCharacterUnitToCharacter2D(appearanceCharacterUnitIds[(nint)num2]).characterId == character2DId)
				{
					return result;
				}
				num3 = appearanceCharacterUnitIds.Length;
				if (num2 + 1L >= num3)
				{
					break;
				}
				long num4 = num2 + 1L;
				result = num2 + 1L < num3;
				num2 = num4;
			}
			return num2 + 1L < num3;
		}

		private bool DecideIsCommonSomeCharacterTalk()
		{
			if (!IsFixtureActionTalk)
			{
				MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = GetMysekaiGameCharacterUnitGroup();
				if (mysekaiGameCharacterUnitGroup == null)
				{
					return false;
				}
				if ((uint)(mysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds.Length + -2) > 3u)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().Any((MasterMysekaiCharacterTalkSomeCharacterTalk someCharacterTalk) => someCharacterTalk.mysekaiCharacterTalkId == id);
			}
			return false;
		}

		public MasterMysekaiFixture[] GetReactiveFixtureList()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = GetMysekaiCharacterTalkConditions();
			if (mysekaiCharacterTalkConditions != null)
			{
				
				
				
			}
			return new MasterMysekaiFixture[0];
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private int[] CreateAppearanceCharacterUnitIds()
		{
			MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = GetMysekaiGameCharacterUnitGroup();
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			int gameCharacterUnitId = mysekaiGameCharacterUnitGroup.gameCharacterUnitId1;
			if (gameCharacterUnitId != 0)
			{
				list.Add(gameCharacterUnitId);
			}
			int gameCharacterUnitId2 = mysekaiGameCharacterUnitGroup.gameCharacterUnitId2;
			if (gameCharacterUnitId2 != 0)
			{
				list.Add(gameCharacterUnitId2);
			}
			int gameCharacterUnitId3 = mysekaiGameCharacterUnitGroup.gameCharacterUnitId3;
			if (gameCharacterUnitId3 != 0)
			{
				list.Add(gameCharacterUnitId3);
			}
			int gameCharacterUnitId4 = mysekaiGameCharacterUnitGroup.gameCharacterUnitId4;
			if (gameCharacterUnitId4 != 0)
			{
				list.Add(gameCharacterUnitId4);
			}
			int gameCharacterUnitId5 = mysekaiGameCharacterUnitGroup.gameCharacterUnitId5;
			if (gameCharacterUnitId5 != 0)
			{
				list.Add(gameCharacterUnitId5);
			}
			return list.ToArray();
		}
	}
}
