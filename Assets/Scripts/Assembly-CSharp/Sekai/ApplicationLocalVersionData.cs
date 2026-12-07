using Beebyte.Obfuscator;
using MessagePack;
using UnityEngine;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ApplicationLocalVersionData
	{
		private const string PREF_KEY = "LOCAL_VERSION_DATA";

		[global::MessagePack.KeyAttribute("DataVersion")]
		public string DataVersion { get; set; }

		[global::MessagePack.KeyAttribute("AssetVersion")]
		public string AssetVersion { get; set; }

		[global::MessagePack.KeyAttribute("MultiPlayVersion")]
		public string MultiPlayVersion { get; set; }

		[global::MessagePack.KeyAttribute("AssetHash")]
		public string AssetHash { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public AppVersionResponse VersionResponse { get; set; }

		public ApplicationLocalVersionData()
		{
			DataVersion = string.Empty;
			AssetVersion = string.Empty;
			MultiPlayVersion = string.Empty;
			AssetHash = string.Empty;
			VersionResponse = new AppVersionResponse();
		}

		public static ApplicationLocalVersionData LoadFromStorage()
		{
			string raw = PlayerPrefs.GetString(PREF_KEY, string.Empty);
			var data = new ApplicationLocalVersionData();
			if (!string.IsNullOrEmpty(raw))
			{
				string[] parts = raw.Split('|');
				if (parts.Length >= 3)
				{
					data.DataVersion = parts[0];
					data.AssetVersion = parts[1];
					data.AssetHash = parts[2];
				}
			}
			return data;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(ApplicationLocalVersionData data)
		{
			if (data == null) return;
			PlayerPrefs.SetString(PREF_KEY, $"{data.DataVersion}|{data.AssetVersion}|{data.AssetHash}");
			PlayerPrefs.Save();
		}

		public static void Delete()
		{
			PlayerPrefs.DeleteKey(PREF_KEY);
			PlayerPrefs.Save();
		}
	}
}
