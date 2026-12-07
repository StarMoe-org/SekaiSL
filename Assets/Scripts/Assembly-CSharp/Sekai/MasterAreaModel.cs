using CP;

namespace Sekai
{
	public class MasterAreaModel
	{
		public enum AreaType
		{
			spirit_world,
			reality_world
		}

		public readonly MasterArea Master;

		public int Id => Master.id;

		public int Seq => Master.seq;

		public string AssetBundleName => Master.assetbundleName;

		public string areaType => Master.areaType;

		public AreaType Type { get; }

		public AreaViewType ViewType => Master.ViewType;

		public string Name => Master.name;

		public string SubName => Master.subName;

		public string Name2 => Master.name2;

		public string DisplayName => AreaUtility.GetAreaName(Master);

		public int ReleaseConditionId => Master.releaseConditionId;

		public int EvolveReleaseConditionId1 => Master.evolveReleaseConditionId1;

		public int EvolveReleaseConditionId2 => Master.evolveReleaseConditionId2;

		public string Label => Master.label;

		public long StartAt => Master.startAt;

		public long EndAt => Master.endAt;

		public bool IsBaseArea => Master.isBaseArea;

		public int GroupId => Master.groupId;

		public DisplayTimelineType DisplayTimelineType => Master.DisplayTimelineType;

		public AdditionalAreaType AdditionalAreaType => Master.AdditionalAreaType;

		public bool IsOutOfRing => Master.AdditionalAreaType == AdditionalAreaType.out_of_ring;

		public bool IsCenterOfRing => Master.AdditionalAreaType == AdditionalAreaType.center_of_ring;

		public bool IsOnRing
		{
			get
			{
				if (IsOutOfRing)
				{
					return false;
				}
				return !IsCenterOfRing;
			}
		}

		public bool IsCollaborationRealityWorld
		{
			get
			{
				if (Type == AreaType.reality_world)
				{
					if (Master.AdditionalAreaType != AdditionalAreaType.collaboration)
					{
						return false;
					}
					MasterArea master = Master;
					if (master.startAt < 1L)
					{
						return false;
					}
					return master.endAt > 0L;
				}
				return false;
			}
		}

		public MasterAreaModel SubAreaModel { get; }

		public bool HasSubArea => SubAreaModel != null;

		public bool IsLimitedArea
		{
			get
			{
				MasterArea master = Master;
				if (master.startAt >= 1L)
				{
					return master.endAt > 0L;
				}
				return false;
			}
		}

		public bool IsAreaEvolved => AreaUtility.IsAreaEvolved(Master);

		public bool ShouldShowLimitedView
		{
			get
			{
				MasterArea master = Master;
				if (master.startAt >= 1L)
				{
					if (master.endAt < 1L)
					{
						return false;
					}
					return master.AdditionalAreaType != AdditionalAreaType.out_of_ring;
				}
				return false;
			}
		}

		public bool IsWithinTime(long currentTime)
		{
			MasterArea master = Master;
			return TimeUtility.IsWithinTime(currentTime, master.startAt, master.endAt);
		}

		public MasterAreaModel(MasterArea master)
		{
			Master = master;
			if (master != null)
			{
				AreaType areaType = global::CP.TextUtility.StringToEnum(Master.areaType, AreaType.spirit_world);
				MasterArea master2 = Master;
				Type = areaType;
				if (master2.isBaseArea)
				{
					MasterArea masterArea = AreaUtility.GetGroupAreas(master2.id).FirstOrDefault();
					if (masterArea != null)
					{
						SubAreaModel = new MasterAreaModel(masterArea);
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"masterAreaがnull: {Master}");
			}
		}
	}
}
