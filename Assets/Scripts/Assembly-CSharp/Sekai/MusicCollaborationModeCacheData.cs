using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public sealed class MusicCollaborationModeCacheData
	{
		[global::MessagePack.KeyAttribute("collaborationModeState")]
		public LiveMusicData.CollaborationModeState collaborationModeState;

		public static MusicCollaborationModeCacheData LoadFromStorage()
		{
			MusicCollaborationModeCacheData musicCollaborationModeCacheData = PersistentDataUtility.Load<MusicCollaborationModeCacheData>();
			if (musicCollaborationModeCacheData == null)
			{
				musicCollaborationModeCacheData = new MusicCollaborationModeCacheData();
			}
			return musicCollaborationModeCacheData;
		}

		public static void SaveToStorage(MusicCollaborationModeCacheData data)
		{
			PersistentDataUtility.Save(data);
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<MusicCollaborationModeCacheData>();
		}

		public MusicCollaborationModeCacheData()
		{
			collaborationModeState = LiveMusicData.CollaborationModeState.On;
		}
	}
}
