using System.Collections.Generic;
using System.Linq;


namespace Sekai
{
	public class MCData : BaseVirtualLiveData
	{
		

		public MCData(MasterVirtualLiveSetlist setlist)
		{
			Setlist = setlist;
		}

		public override void Setup()
		{
			
			
			
			
			MusicVocals = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
		}

		public override global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			{
				bool flag = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerSeBundleName("mc_common"));
				
				
				
				
				
				
				
				
				
				
				
			}
			return hashSet.ToList();
		}
	}
}
