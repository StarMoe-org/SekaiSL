namespace Sekai.Live.Model
{
	public class LiveSEAssetBundleModel
	{
		public string AssetBundleName { get; }

		public LiveSEAssetBundleModel(global::Sekai.LiveMusicData.CollaborationModeState collaborationModeState, global::Sekai.MasterCollaborationModeModel collaborationMode)
		{
			AssetBundleName = ((collaborationModeState != global::Sekai.LiveMusicData.CollaborationModeState.On || collaborationMode == null) ? global::Sekai.AssetBundleNames.GetLiveNoteSeAssetPathName(global::Sekai.Live.LiveConfig.NoteSeName) : collaborationMode.RhythmGameAssetBundleName);
		}
	}
}
