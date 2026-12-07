using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Extensions;



namespace Sekai
{
	public class BaseVirtualLiveData
	{
		public MasterVirtualLiveSetlist Setlist { get; protected set; }

		

		public int[] Character3dIds { get; protected set; } = new int[0];

		

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVocal> MusicVocals { get; protected set; }

		public virtual void Setup()
		{
		}

		public virtual global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList()
		{
			return new global::System.Collections.Generic.HashSet<string>().ToList();
		}

		public int[] GetCharacterIds()
		{
			if (Character3dIds != null)
			{
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				int[] array = Character3dIds;
				for (long num = 0L; num < array.Length; num++)
				{
					int id = array[(nint)num];
					MasterCharacter3D character3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(id);
					MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(character3D.characterId, character3D.unit.TryGetEnum<UnitType>());
					list.Add(masterGameCharacterUnit.id);
					int id2 = masterGameCharacterUnit.id;
					int gameCharacterId = masterGameCharacterUnit.gameCharacterId;
					if (id2 != gameCharacterId)
					{
						list.Add(gameCharacterId);
					}
					array = Character3dIds;
				}
				return list.ToArray();
			}
			return null;
		}

		protected void LogError(string error)
		{
			global::CP.LogUtility.LogError($"[Setlist ID={Setlist?.id ?? (-1)}] {error}");
		}
	}
}
