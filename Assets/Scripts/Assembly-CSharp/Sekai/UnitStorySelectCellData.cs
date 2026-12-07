using System;
using System.Collections.Generic;
using System.Linq;
using CP.Extensions;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public class UnitStorySelectCellData : AbstractStorySelectCellData
	{
		public MasterUnitStoryChapter UnitStoryChapter { get; }

		public MasterUnitStoryEpisodeGroup UnitStoryEpisodeGroup { get; }

		public override int StoryId => UnitStoryEpisodeGroup.id;

		public override string Summary => UnitStoryEpisodeGroup.outline.ChangeNonBreakingSpace();

		public override string BannerAssetBundleName => AssetBundleNames.GetUnitStoryScreenImageName(UnitStoryEpisodeGroup.assetbundleName);

		public override string BannerFileName => "banner_unit_story";

		public override string CharaAssetBundleName => AssetBundleNames.GetStoryTitleImageName(UnitStoryEpisodeGroup.assetbundleName);

		public override string CharaFileName => "story_title_image";

		public override string LogoAssetBundleName => AssetBundleNames.GetUnitStoryScreenImageName(UnitStoryEpisodeGroup.assetbundleName);

		public override string LogoFileName => "logo_unit_story";

		public override string BackgroundBundleName => AssetBundleNames.GetStoryBackgroundName(UnitStoryEpisodeGroup.assetbundleName);

		public override string BackgroundFileName => "background";

		public override string BgmBundleName => AssetBundleNames.GetUnitStoryBGMAssetBundleName(UnitStoryEpisodeGroup.assetbundleName);

		public override string BgmName => AssetBundleNames.GetUnitStoryBGMName(UnitStoryEpisodeGroup);

		public override bool NeedsCheckUnread => true;

		public UnitStorySelectCellData(MasterUnitStoryChapter unitStoryChapter, MasterUnitStoryEpisodeGroup unitStoryEpisodeGroup, global::System.Action onDecideCallback)
			: base(unitStoryChapter, showsInHolding: false, onDecideCallback)
		{
			UnitStoryChapter = unitStoryChapter;
			UnitStoryEpisodeGroup = unitStoryEpisodeGroup;
			IsKeyStory = unitStoryEpisodeGroup.IsKeyStory;
			UnitType = unitStoryEpisodeGroup.UnitType;
		}

		

		

		public override bool IsFiltered(UnitType unitType)
		{
			switch (unitType)
			{
			default:
				if (UnitType == unitType)
				{
					return true;
				}
				return UnitStoryEpisodeGroup.EpisodeCategoryToUnitType == unitType;
			case UnitType.any:
				return true;
			case UnitType.none:
				return false;
			}
		}

		public override int GetHashCode()
		{
			int hashCode = MasterStory.GetHashCode();
			return UnitStoryEpisodeGroup.GetHashCode() ^ hashCode;
		}

		protected override bool EqualsProcess(IStorySelectCellData other)
		{
			if (other != null)
			{
				if (!(other is UnitStorySelectCellData))
				{
					return false;
				}
				UnitStorySelectCellData unitStorySelectCellData = other as UnitStorySelectCellData;
				UnitStorySelectCellData unitStorySelectCellData2 = unitStorySelectCellData;
				if (!MasterStory.Equals(((IStorySelectCellData)unitStorySelectCellData).MasterStory))
				{
					return false;
				}
				MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = UnitStoryEpisodeGroup;
				MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup2 = unitStorySelectCellData2.UnitStoryEpisodeGroup;
				return masterUnitStoryEpisodeGroup.id == masterUnitStoryEpisodeGroup2.id;
			}
			return false;
		}
	}
}
