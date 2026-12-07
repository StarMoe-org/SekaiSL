using System;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaFreeResource
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("gachaBehaviorType")]
		public string gachaBehaviorType;

		[global::MessagePack.KeyAttribute("lastSpinAt")]
		public ulong lastSpinAt;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime LastSpinAt => TimeUtility.TimestampToDateTime(lastSpinAt);
	}
}
