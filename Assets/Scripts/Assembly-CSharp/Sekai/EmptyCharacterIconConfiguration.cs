using UnityEngine.U2D;

namespace Sekai
{
	public sealed class EmptyCharacterIconConfiguration : IUIPartsCharacterIconConfiguration
	{
		public const string EmptyIconName = "chr_ts_empty";

		private readonly UIPartsCharacterIcon.Size _iconSize;

		int IUIPartsCharacterIconConfiguration.Character2DId => 0;

		string IUIPartsCharacterIconConfiguration.IconSpriteName => "chr_ts_empty";

		UIPartsCharacterIcon.Size IUIPartsCharacterIconConfiguration.IconSize => _iconSize;

		bool IUIPartsCharacterIconConfiguration.UseAssetBundle => false;

		global::UnityEngine.U2D.SpriteAtlas IUIPartsCharacterIconConfiguration.CharacterIconAtlas => null;

		public EmptyCharacterIconConfiguration(UIPartsCharacterIcon.Size iconSize)
		{
			_iconSize = iconSize;
		}
	}
}
