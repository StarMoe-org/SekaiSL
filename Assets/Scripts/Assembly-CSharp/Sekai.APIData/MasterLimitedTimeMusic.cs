using System;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterLimitedTimeMusic
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("collaborationModeId")]
		public int collaborationModeId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartAt
		{
			get
			{
				long ticks = startAt;
				global::System.DateTime dateTime = default;
				return new global::System.DateTime(ticks);
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndAt
		{
			get
			{
				long ticks = endAt;
				global::System.DateTime dateTime = default;
				return new global::System.DateTime(ticks);
			}
		}
	}
}
