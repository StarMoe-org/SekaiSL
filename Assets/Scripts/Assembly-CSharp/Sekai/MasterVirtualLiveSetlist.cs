using System.Collections.Generic;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveSetlist
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("virtualLiveSetlistType")]
		public string virtualLiveSetlistType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("virtualLiveStageId")]
		public int? virtualLiveStageId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int? musicVocalId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int? musicId;

		[global::MessagePack.KeyAttribute("musicVideoDataId")]
		public int? musicVideoDataId;

		[global::MessagePack.KeyAttribute("character3dId1")]
		public int? character3dId1;

		[global::MessagePack.KeyAttribute("character3dId2")]
		public int? character3dId2;

		[global::MessagePack.KeyAttribute("character3dId3")]
		public int? character3dId3;

		[global::MessagePack.KeyAttribute("character3dId4")]
		public int? character3dId4;

		[global::MessagePack.KeyAttribute("character3dId5")]
		public int? character3dId5;

		[global::MessagePack.KeyAttribute("character3dId6")]
		public int? character3dId6;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] Character3dIds
		{
			get
			{
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				if (((int?)character3dId1).HasValue)
				{
					list.Add(character3dId1.Value);
				}
				if (((int?)character3dId2).HasValue)
				{
					list.Add(character3dId2.Value);
				}
				if (((int?)character3dId3).HasValue)
				{
					list.Add(character3dId3.Value);
				}
				if (((int?)character3dId4).HasValue)
				{
					list.Add(character3dId4.Value);
				}
				if (((int?)character3dId5).HasValue)
				{
					list.Add(character3dId5.Value);
				}
				if (((int?)character3dId6).HasValue)
				{
					list.Add(character3dId6.Value);
				}
				return list.ToArray();
			}
		}
	}
}
