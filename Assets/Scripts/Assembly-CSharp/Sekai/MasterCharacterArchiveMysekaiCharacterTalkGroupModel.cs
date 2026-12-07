using CP;
using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai
{
	public class MasterCharacterArchiveMysekaiCharacterTalkGroupModel
	{
		private readonly global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup _master;

		public int Id => _master.id;

		public int Seq => _master.seq;

		public ArchiveDisplayType DisplayType { get; }

		public int CharacterArchiveMysekaiCharacterTalkGroupTagId => _master.characterArchiveMysekaiCharacterTalkGroupTagId;

		public MasterCharacterArchiveMysekaiCharacterTalkGroupModel([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup master)
		{
			_master = master;
			DisplayType = global::CP.TextUtility.StringToEnum(_master.archiveDisplayType, ArchiveDisplayType.normal);
		}
	}
}
