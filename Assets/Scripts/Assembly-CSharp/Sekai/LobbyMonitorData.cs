using CP;

namespace Sekai
{
	public class LobbyMonitorData
	{
		public MasterMusicVocal MusicVocal { get; private set; }

		public MusicCategory Category { get; private set; }

		public LobbyMonitorData(int musicVocalId, MusicCategory category)
		{
			Category = category;
			MusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(musicVocalId);
		}
	}
}
