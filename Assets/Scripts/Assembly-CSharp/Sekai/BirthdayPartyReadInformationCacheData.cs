using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class BirthdayPartyReadInformationCacheData
	{
		private static BirthdayPartyReadInformationCacheData _cache;

		[global::MessagePack.KeyAttribute("readIdList")]
		public global::System.Collections.Generic.List<int> readIdList { get; set; } = new global::System.Collections.Generic.List<int>();

		public static BirthdayPartyReadInformationCacheData LoadFromStorage()
		{
			BirthdayPartyReadInformationCacheData cache = _cache;
			if (cache == null)
			{
				BirthdayPartyReadInformationCacheData birthdayPartyReadInformationCacheData = PersistentDataUtility.Load<BirthdayPartyReadInformationCacheData>();
				if (birthdayPartyReadInformationCacheData == null)
				{
					birthdayPartyReadInformationCacheData = new BirthdayPartyReadInformationCacheData();
				}
				_cache = birthdayPartyReadInformationCacheData;
				cache = _cache;
			}
			return cache;
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<BirthdayPartyReadInformationCacheData>();
			_cache = null;
		}

		public static void SaveToStorage(BirthdayPartyReadInformationCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			_cache = data;
		}
	}
}
