using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterHonor : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public enum HonorType
		{
			@default,
			rank_match_grade
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("honorRarity")]
		public string honorRarity;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("levels")]
		public MasterHonorLevel[] levels;

		[global::MessagePack.KeyAttribute("honorTypeId")]
		public int honorTypeId;

		[global::MessagePack.KeyAttribute("honorMissionType")]
		public string honorMissionType;

		

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistsBonus
		{
			get
			{
				MasterHonorLevel[] array = levels;
				if (array != null)
				{
					int num = array.Length;
					if (num == 0)
					{
						return false;
					}
					if (num < 1)
					{
						return false;
					}
					long num2 = 0L;
					int num3 = 0;
					int bonus;
					while (true)
					{
						bonus = array[(nint)num2].bonus;
						if (num + -1 == num3)
						{
							break;
						}
						if (bonus < 1)
						{
							num2 = (uint)(num3 + 1);
							num3++;
							continue;
						}
						return bonus > 0;
					}
					return bonus > 0;
				}
				return false;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistsLevels
		{
			get
			{
				MasterHonorLevel[] array = levels;
				if (array != null)
				{
					return array.Length > 1;
				}
				return false;
			}
		}

		public int GetBonus(int level)
		{
			if (ExistsBonus)
			{
				MasterHonorLevel[] array = levels;
				int num = array.Length;
				if (num < 1)
				{
					return 0;
				}
				long num2 = 0L;
				int num3 = 0;
				MasterHonorLevel masterHonorLevel;
				while (true)
				{
					masterHonorLevel = array[(nint)num2];
					if (masterHonorLevel.level == level)
					{
						break;
					}
					if (num3 + 1 < num)
					{
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					return 0;
				}
				return masterHonorLevel.bonus;
			}
			return 0;
		}

		public string GetLevelDescription(int level)
		{
			string text = levels.FirstOrDefault((MasterHonorLevel x) => x.level == level)?.description;
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}

		public bool IsLiveMasterHonor()
		{
			
		 return default; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = honorRarity;
			honorRarity = ((text == null) ? null : string.Intern(text));
		}
	}
}
