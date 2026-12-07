using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;

namespace Sekai
{
	public class EventStorySelectCellData : AbstractStorySelectCellData
	{
		public MasterEvent MasterEvent { get; }

		public override int StoryId => MasterStory.Id;

		public override string Summary => MasterStory.Title.ChangeNonBreakingSpace();

		public override string BannerAssetBundleName => AssetBundleNames.GetEventStoryScreenImageName(MasterStory.AssetbundleName);

		public override string BannerFileName => "banner_event_story";

		public override string CharaAssetBundleName => AssetBundleNames.GetEventStoryScreenImageName(MasterEvent.assetbundleName);

		public override string CharaFileName => "story_title";

		public override string LogoAssetBundleName => AssetBundleNames.GetEventLogoBundleName(MasterEvent.assetbundleName);

		public override string LogoFileName => "logo";

		public override string BackgroundBundleName => AssetBundleNames.GetEventStoryScreenImageName(MasterEvent.assetbundleName);

		public override string BackgroundFileName => "story_bg";

		public override string BgmBundleName => EventUtility.ConvertEventSoundBundleName(MasterEvent.bgmAssetbundleName);

		public override string BgmName => EventUtility.ConvertEventSoundName(MasterEvent.bgmAssetbundleName);

		public override bool NeedsCheckUnread => true;

		public EventStorySelectCellData(MasterEventStory masterEventStory, bool showsInHolding, global::System.Action onDecideCallback)
			: base(masterEventStory, showsInHolding, onDecideCallback)
		{
			MasterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(masterEventStory.eventId);
			global::System.Collections.Generic.List<global::Sekai.MasterEventStoryUnit> masterEventStoryUnitByStoryId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryUnitByStoryId(masterEventStory.id);
			if (!masterEventStoryUnitByStoryId.IsNullOrEmpty())
			{
				MasterEventStoryUnit masterEventStoryUnit = masterEventStoryUnitByStoryId.FirstOrDefault();
				IsKeyStory = masterEventStoryUnit.IsMainRelation;
				UnitType = masterEventStoryUnit.UnitType;
			}
		}

		public override bool IsFiltered(UnitType unitType)
		{
			if (unitType == UnitType.any)
			{
				return true;
			}
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			if (unitType != UnitType.none)
			{
				return instance.GetMasterEventStoryIdsByUnit(unitType).Contains(StoryId);
			}
			return instance.GetMasterEventStoryUnitByStoryId(StoryId).Any((MasterEventStoryUnit x) => x.EventStoryUnitRelation == EventStoryUnitRelation.sub && x.UnitType == UnitType.none);
		}

		

		
	}
}
