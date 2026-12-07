using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class StampViewLocalSetting
	{
		private static StampViewLocalSetting cache;

		[global::MessagePack.KeyAttribute("ScreenStampSetting")]
		public StampLocalSetting ScreenStampSetting { get; set; }

		[global::MessagePack.KeyAttribute("MultiLiveStampSetting")]
		public StampLocalSetting MultiLiveStampSetting { get; set; }

		[global::MessagePack.KeyAttribute("VirtualLiveStampSetting")]
		public StampLocalSetting VirtualLiveStampSetting { get; set; }

		[global::MessagePack.KeyAttribute("CustomProfileStampSetting")]
		public StampLocalSetting CustomProfileStampSetting { get; set; }

		public StampViewLocalSetting()
		{
			ScreenStampSetting = new StampLocalSetting();
			MultiLiveStampSetting = new StampLocalSetting();
			VirtualLiveStampSetting = new StampLocalSetting();
			CustomProfileStampSetting = new StampLocalSetting();
		}

		public static StampViewLocalSetting LoadFromStorage()
		{
			StampViewLocalSetting stampViewLocalSetting = cache;
			if (stampViewLocalSetting == null)
			{
				StampViewLocalSetting stampViewLocalSetting2 = PersistentDataUtility.Load<StampViewLocalSetting>();
				if (stampViewLocalSetting2 == null)
				{
					stampViewLocalSetting2 = new StampViewLocalSetting();
				}
				stampViewLocalSetting2.SetDefaultValueIfNeeded();
				cache = stampViewLocalSetting2;
				stampViewLocalSetting = cache;
			}
			return stampViewLocalSetting;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(StampViewLocalSetting data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<StampViewLocalSetting>();
			DeleteCache();
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		private void SetDefaultValueIfNeeded()
		{
			if (ScreenStampSetting == null)
			{
				ScreenStampSetting = new StampLocalSetting();
			}
			if (MultiLiveStampSetting == null)
			{
				MultiLiveStampSetting = new StampLocalSetting();
			}
			if (VirtualLiveStampSetting == null)
			{
				VirtualLiveStampSetting = new StampLocalSetting();
			}
			if (CustomProfileStampSetting == null)
			{
				CustomProfileStampSetting = new StampLocalSetting();
			}
		}
	}
}
