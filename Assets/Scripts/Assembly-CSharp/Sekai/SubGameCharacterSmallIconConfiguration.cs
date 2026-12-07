using CP;
using UnityEngine.U2D;

namespace Sekai
{
	public sealed class SubGameCharacterSmallIconConfiguration : IUIPartsSmallCharacterIconConfiguration
	{
		private readonly Character2DModel _character2D;

		private readonly global::UnityEngine.U2D.SpriteAtlas _characterIconAtlas;

		private readonly string _iconSpriteName;

		bool IUIPartsSmallCharacterIconConfiguration.UseAssetBundle => _character2D.IsUseCharacterIconAssetBundle;

		global::UnityEngine.U2D.SpriteAtlas IUIPartsSmallCharacterIconConfiguration.CharacterIconAtlas => _characterIconAtlas;

		string IUIPartsSmallCharacterIconConfiguration.IconSpriteName => _iconSpriteName;

		public SubGameCharacterSmallIconConfiguration(Character2DModel character2D, global::UnityEngine.U2D.SpriteAtlas characterIconAtlas)
		{
			MasterSubGameCharacter masterSubGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSubGameCharacter(character2D.CharacterId);
			if (masterSubGameCharacter != null)
			{
				_character2D = character2D;
				_characterIconAtlas = characterIconAtlas;
				_iconSpriteName = $"chr_ts_90_sub_{masterSubGameCharacter.id}";
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterSubGameCharacterが存在しません > {character2D.CharacterId}");
			}
		}
	}
}
