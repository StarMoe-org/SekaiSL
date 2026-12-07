using System;
using UnityEngine;

namespace Sekai
{
	public class MasterMusicVideoCharacterModel
	{
		private readonly MasterMusicVideoCharacter _masterMusicVideoCharacter;

		public int Id => _masterMusicVideoCharacter.id;

		public int MusicId => _masterMusicVideoCharacter.musicId;

		public DefaultMusicType DefaultMusicType { get; }

		public int GameCharacterUnitId => _masterMusicVideoCharacter.gameCharacterUnitId;

		public int DancePriority => _masterMusicVideoCharacter.dancePriority;

		public int Seq => _masterMusicVideoCharacter.seq;

		public MasterMusicVideoCharacterModel(MasterMusicVideoCharacter masterMusicVideoCharacter)
		{
			if (masterMusicVideoCharacter != null)
			{
				_masterMusicVideoCharacter = masterMusicVideoCharacter;
				DefaultMusicType defaultMusicType;
				if (global::System.Enum.TryParse<DefaultMusicType>(_masterMusicVideoCharacter.defaultMusicType, out var result))
				{
					defaultMusicType = result;
				}
				else
				{
					global::UnityEngine.Debug.LogError("invalid default music type: " + _masterMusicVideoCharacter.defaultMusicType);
					defaultMusicType = DefaultMusicType.sekai;
				}
				DefaultMusicType = defaultMusicType;
			}
			else
			{
				global::UnityEngine.Debug.LogError("masterMusicVideoCharacter is null");
			}
		}
	}
}
