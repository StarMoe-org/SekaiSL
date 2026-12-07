using System;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCardSupply
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("cardSupplyType")]
		public string cardSupplyType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.CardSupplyType CardSupplyType
		{
			get
			{
				object obj = global::System.Enum.Parse(typeof(global::Sekai.CardSupplyType), cardSupplyType);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				return (global::Sekai.CardSupplyType)obj;
			}
		}
	}
}
