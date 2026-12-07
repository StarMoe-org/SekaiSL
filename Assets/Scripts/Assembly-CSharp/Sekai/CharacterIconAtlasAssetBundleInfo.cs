using System.Linq;
using CP;

namespace Sekai
{
	public class CharacterIconAtlasAssetBundleInfo
	{
		private const string ATLAS_FILE_NAME = "CharacterIconAtlas";

		public string AtlasAssetBundleName { get; }

		public string AtlasFileName => "CharacterIconAtlas";

		public static CharacterIconAtlasAssetBundleInfo[] CreateCharacterIconAtlasAssetBundleInfos(MasterVirtualLiveCharacter[] virtualLiveCharacters)
		{
			return (from character2d in (from character in virtualLiveCharacters
					where character.IsRelateSubGameCharacter
					select new Character2DModel(character.subGameCharacter2dId) into character2d
					where character2d.Exist && character2d.IsUseCharacterIconAssetBundle
					select character2d).Distinct((Character2DModel character2d) => character2d.CharacterIconAssetBundleName)
				select new CharacterIconAtlasAssetBundleInfo(character2d)).ToArray();
		}

		public CharacterIconAtlasAssetBundleInfo(Character2DModel character2d)
		{
			AtlasAssetBundleName = AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(character2d.CharacterIconAssetBundleName);
		}
	}
}
