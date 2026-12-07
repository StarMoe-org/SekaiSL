using System;
using CP;

namespace Sekai
{
	public class MasterStampModel
	{
		public enum Type
		{
			illustration,
			non_character_illustration,
			text,
			cheerful_carnival_message
		}

		private int[] _characterIds;

		private MasterStamp _master;

		public int Id => _master.id;

		public int Seq => _master.seq;

		public Type StampType { get; }

		public string Name => _master.name;

		public string AssetBundleName => _master.assetbundleName;

		public string BalloonAssetBundleName => _master.balloonAssetbundleName;

		public int CharacterId1 => _master.characterId1;

		public int CharacterId2 => _master.characterId2;

		public int CharacterId3 => _master.characterId3;

		public int CharacterId4 => _master.characterId4;

		public int CharacterId5 => _master.characterId5;

		public int GameCharacterUnitId => _master.gameCharacterUnitId;

		public long ArchivePublishedAt => _master.archivePublishedAt;

		public ArchiveDisplayType StampArchiveDisplayType { get; }

		public string Description => _master.description;

		public bool IsExist => _master != null;

		public bool IsIllustration => StampType == Type.illustration;

		public bool IsNoCharacterIllustration => StampType == Type.non_character_illustration;

		public bool IsTextType => (uint)(StampType + -1) < 2u;

		public bool IsCheerfulCarnivalMessage => StampType == Type.cheerful_carnival_message;

		public int[] CharacterIds
		{
			get
			{
				int[] array = _characterIds;
				if (array == null)
				{
					array = new int[5];
					MasterStamp master = _master;
					int num = array.Length;
					array[0] = master.characterId1;
					if (num == 1)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[1] = master.characterId2;
					array[2] = master.characterId3;
					if (num == 3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[3] = master.characterId4;
					array[4] = master.characterId5;
					_characterIds = array;
				}
				return array;
			}
		}

		public MasterStampModel(MasterStamp masterStamp)
		{
			if (masterStamp != null)
			{
				_master = masterStamp;
				StampType = ConvertStampType();
				StampArchiveDisplayType = ConvertArchiveDisplayType();
			}
			else
			{
				global::CP.LogUtility.LogError("MasterStampが存在しません");
			}
		}

		public MasterStampModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(id))
		{
		}

		private Type ConvertStampType()
		{
			if (global::System.Enum.TryParse<Type>(_master.stampType, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _master.stampType);
			return Type.illustration;
		}

		private ArchiveDisplayType ConvertArchiveDisplayType()
		{
			if (global::System.Enum.TryParse<ArchiveDisplayType>(_master.archiveDisplayType, out var result))
			{
				return result;
			}
			string archiveDisplayType = _master.archiveDisplayType;
			if (archiveDisplayType != null)
			{
				global::CP.LogUtility.LogError("不正なタグ種別です > " + archiveDisplayType);
			}
			return ArchiveDisplayType.normal;
		}
	}
}
