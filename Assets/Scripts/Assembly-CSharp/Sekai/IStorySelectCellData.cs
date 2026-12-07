using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public interface IStorySelectCellData : global::System.IEquatable<global::Sekai.IStorySelectCellData>
	{
		IMasterStory MasterStory { get; }

		string Summary { get; }

		UnitType UnitType { get; }

		bool IsKeyStory { get; }

		bool ShowsInHolding { get; }

		int StoryId { get; }

		string BannerAssetBundleName { get; }

		string BannerFileName { get; }

		string CharaAssetBundleName { get; }

		string CharaFileName { get; }

		string LogoAssetBundleName { get; }

		string LogoFileName { get; }

		string BackgroundBundleName { get; }

		string BackgroundFileName { get; }

		string BgmBundleName { get; }

		string BgmName { get; }

		int DisplayOrder { get; }

		bool NeedsCheckUnread { get; }

		void OnDecideCallback();

		

		bool IsAppearCharacters(int[] charaIds);

		bool IsFiltered(UnitType unitType);
	}
}
