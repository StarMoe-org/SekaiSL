using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class MasterCollaborationModeModel
	{
		private global::Sekai.ApiData.MasterCollaborationMode _master;

		public string RhythmGameAssetBundleName { get; }

		public string OutGameAssetBundleName { get; }

		public MasterCollaborationModeModel([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterCollaborationMode master)
		{
			_master = master;
			RhythmGameAssetBundleName = AssetBundleNames.GetMusicCollaborationRhythmGameAssetBundleName(_master.assetbundleName);
			OutGameAssetBundleName = AssetBundleNames.GetMusicCollaborationOutGameAssetBundleName(_master.assetbundleName);
		}
	}
}
