using UnityEngine.U2D;

namespace Sekai
{
	public interface IUIPartsSmallCharacterIconConfiguration
	{
		string IconSpriteName { get; }

		bool UseAssetBundle { get; }

		global::UnityEngine.U2D.SpriteAtlas CharacterIconAtlas { get; }
	}
}
