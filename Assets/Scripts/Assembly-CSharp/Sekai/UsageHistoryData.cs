using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class UsageHistoryData
	{
		private static UsageHistoryData cache;

		[global::MessagePack.KeyAttribute("StampHistories")]
		public global::System.Collections.Generic.List<global::Sekai.UserStamp> StampHistories { get; set; }

		[global::MessagePack.KeyAttribute("CheerfulStampHistories")]
		public global::System.Collections.Generic.List<global::Sekai.UserStamp> CheerfulStampHistories { get; set; }

		

		private void Initialize()
		{
			if (StampHistories == null)
			{
				StampHistories = new global::System.Collections.Generic.List<global::Sekai.UserStamp>();
			}
			if (CheerfulStampHistories == null)
			{
				CheerfulStampHistories = new global::System.Collections.Generic.List<global::Sekai.UserStamp>();
			}
			
		}

		public static UsageHistoryData LoadFromStorage()
		{
			UsageHistoryData usageHistoryData = cache;
			if (usageHistoryData == null)
			{
				UsageHistoryData usageHistoryData2 = PersistentDataUtility.Load<UsageHistoryData>();
				if (usageHistoryData2 == null)
				{
					usageHistoryData2 = new UsageHistoryData();
				}
				cache = usageHistoryData2;
				usageHistoryData = cache;
			}
			usageHistoryData.Initialize();
			return cache;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(UsageHistoryData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
