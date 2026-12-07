using System.Collections.Generic;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBondsHonor
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("bondsGroupId")]
		public int bondsGroupId;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId1")]
		public int gameCharacterUnitId1;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId2")]
		public int gameCharacterUnitId2;

		[global::MessagePack.KeyAttribute("honorRarity")]
		public string honorRarity;

		[global::MessagePack.KeyAttribute("levels")]
		public global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorLevel> levels;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("configurableUnitVirtualSinger")]
		public bool configurableUnitVirtualSinger;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistLevels
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorLevel> list = levels;
				if (list != null)
				{
					return list.Count > 0;
				}
				return false;
			}
		}

		public string GetLevelDescription(int level)
		{
			string text = levels.FirstOrDefault((MasterBondsHonorLevel x) => x.level == level)?.description;
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}
	}
}
