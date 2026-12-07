using System.Collections.Generic;
using CP;
using Sekai.Extensions;

namespace Sekai
{
	public class Live2dViewerUtility
	{
		public static readonly float DefaultAnchoredPositionX = -530f;

		public static readonly float BondRankUpLeftAnchoredPositionX = -680f;

		public static readonly float BondRankUpRightAnchoredPositionX = 680f;

		public static readonly float BondsLeftAnchoredPositionX = -620f;

		public static readonly float BondsRightAnchoredPositionX = 620f;

		public static readonly float CharacterRankMissionAnchoredPositionX = -600f;

		public static readonly MenuScreenType[] usedScreenTypes = new MenuScreenType[11]
		{
			MenuScreenType.MemberTop,
			MenuScreenType.LiveTop,
			MenuScreenType.MultiRoomSelect,
			MenuScreenType.CharacterRankMission,
			MenuScreenType.VirtualLiveSelect,
			MenuScreenType.NormalLoginBonus,
			MenuScreenType.CheerfulCarnivalRoomSelect,
			MenuScreenType.BondRankUp,
			MenuScreenType.Bonds,
			MenuScreenType.CharacterContentsSelect,
			MenuScreenType.MusicScoreMakerTop
		};

		public static readonly MenuScreenType[] visibledTalkWindowScreenTypes = new MenuScreenType[10]
		{
			MenuScreenType.MemberTop,
			MenuScreenType.LiveTop,
			MenuScreenType.MultiRoomSelect,
			MenuScreenType.VirtualLiveSelect,
			MenuScreenType.NormalLoginBonus,
			MenuScreenType.CheerfulCarnivalRoomSelect,
			MenuScreenType.BondRankUp,
			MenuScreenType.Bonds,
			MenuScreenType.CharacterContentsSelect,
			MenuScreenType.MusicScoreMakerTop
		};

		public static float GetViewPosition(MenuScreenType screenType, int index = 0)
		{
			switch (screenType)
			{
			case MenuScreenType.CharacterRankMission:
				return CharacterRankMissionAnchoredPositionX;
			default:
				return DefaultAnchoredPositionX;
			case MenuScreenType.Bonds:
				if (index != 0)
				{
					return BondsRightAnchoredPositionX;
				}
				return BondsLeftAnchoredPositionX;
			case MenuScreenType.BondRankUp:
				if (index != 0)
				{
					return BondRankUpRightAnchoredPositionX;
				}
				return BondRankUpLeftAnchoredPositionX;
			}
		}

		public static bool IsUsedScreenType(MenuScreenType screenType)
		{
			return usedScreenTypes.Any((MenuScreenType st) => screenType == st);
		}

		

		

		

		

		
	}
}
