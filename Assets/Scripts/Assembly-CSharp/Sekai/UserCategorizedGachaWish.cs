using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCategorizedGachaWish
	{
		[global::MessagePack.KeyAttribute("gachaDetailId")]
		public int gachaDetailId;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("categorizedWishType")]
		public string categorizedWishType;

		
	}
}
