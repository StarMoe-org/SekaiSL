using System;
using System.Collections.Generic;
using System.Linq;
using CP;


namespace Sekai
{
	public class CutinData
	{
		public enum CutinType
		{
			Combo,
			Outstanding
		}

		public int Id { get; private set; }

		public string UserId { get; private set; }

		public MasterInGameCutInCharactersModel Master { get; private set; }

		public int CharacterId1 { get; private set; }

		public int CharacterId2 { get; private set; }

		public CutinCardData MainCard { get; private set; }

		public CutinCardData SubCard { get; private set; }

		public CutinType Type { get; private set; }

		private CutinData()
		{
		}

		public global::System.Collections.Generic.List<string> GetAssetBundleNames()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			bool flag = hashSet.Add(MainCard.AssetBundle);
			bool flag2 = hashSet.Add(AssetBundleNames.GetLiveCutinVoiceAssetBundleName(MainCard.VoiceAsset));
			bool flag3 = hashSet.Add(SubCard.AssetBundle);
			bool flag4 = hashSet.Add(AssetBundleNames.GetLiveCutinVoiceAssetBundleName(SubCard.VoiceAsset));
			return hashSet.ToList();
		}

		

		

		
	}
}
