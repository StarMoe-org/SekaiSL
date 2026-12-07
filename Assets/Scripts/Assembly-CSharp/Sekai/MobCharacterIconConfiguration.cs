using UnityEngine.U2D;

namespace Sekai
{
	public sealed class MobCharacterIconConfiguration : IUIPartsCharacterIconConfiguration
	{
		private readonly UIPartsCharacterIcon.Size _iconSize;

		int IUIPartsCharacterIconConfiguration.Character2DId => 0;

		string IUIPartsCharacterIconConfiguration.IconSpriteName => "chr_ts_mob";

		UIPartsCharacterIcon.Size IUIPartsCharacterIconConfiguration.IconSize => _iconSize;

		bool IUIPartsCharacterIconConfiguration.UseAssetBundle => false;

		global::UnityEngine.U2D.SpriteAtlas IUIPartsCharacterIconConfiguration.CharacterIconAtlas => null;

		public MobCharacterIconConfiguration(UIPartsCharacterIcon.Size iconSize)
		{
			_iconSize = iconSize;
		}
	}
}
