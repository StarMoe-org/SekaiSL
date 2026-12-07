using Beebyte.Obfuscator;
using MessagePack;
using UnityEngine;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AccountDeviceIdData
	{
		private static readonly string SAVE_PATH_BASE = $"{(global::UnityEngine.Application.persistentDataPath)}/adi";

		[global::MessagePack.KeyAttribute("DeviceId")]
		public string DeviceId { get; set; }

		public AccountDeviceIdData()
		{
			DeviceId = string.Empty;
		}

		public static AccountDeviceIdData LoadFromStorage()
		{
			AccountDeviceIdData accountDeviceIdData = PersistentDataUtility.LoadFromCustomPath<AccountDeviceIdData>(SAVE_PATH_BASE);
			if (accountDeviceIdData == null)
			{
				accountDeviceIdData = new AccountDeviceIdData();
			}
			return accountDeviceIdData;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(AccountDeviceIdData data)
		{
			PersistentDataUtility.SaveToCustomPath(data, SAVE_PATH_BASE);
		}

		public static void Delete()
		{
			PersistentDataUtility.DeleteFromCustomPath<AccountDeviceIdData>(SAVE_PATH_BASE);
		}
	}
}
