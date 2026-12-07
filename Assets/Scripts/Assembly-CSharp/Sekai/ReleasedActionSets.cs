using System.Linq;
using CP;

namespace Sekai
{
	public sealed class ReleasedActionSets
	{
		internal readonly MasterActionSet _actionSet;

		internal readonly MasterAreaModel _area;

		public bool IsValid
		{
			get
			{
				if (_actionSet != null)
				{
					return _area != null;
				}
				return false;
			}
		}

		public bool IsPublishingArea { get; }

		public string AreaName => _area.DisplayName;

		public int ReleasedActionSetCount { get; }

		public static ReleasedActionSets[] CreateReleasedActionSets(int[] releasedActionSetIds, long currentTime)
		{
			return (from actionSetId in releasedActionSetIds
				select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(actionSetId) into actionSet
				where actionSet != null
				group actionSet by actionSet.areaId into sameAreaActionSets
				select new ReleasedActionSets(sameAreaActionSets.Select((MasterActionSet actionSet) => actionSet.id).ToArray(), currentTime) into releasedActionSets
				where releasedActionSets._actionSet != null && releasedActionSets._area != null && releasedActionSets.IsPublishingArea
				select releasedActionSets).ToArray();
		}

		public ReleasedActionSets(int[] releasedActionSetIds, long currentTime)
		{
			if (releasedActionSetIds != null)
			{
				ReleasedActionSetCount = releasedActionSetIds.Length;
				int num = releasedActionSetIds.First();
				_actionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(num);
				if (_actionSet != null)
				{
					MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(_actionSet.areaId);
					if (masterArea != null)
					{
						_area = new MasterAreaModel(masterArea);
						IsPublishingArea = (_area.StartAt == 0L && _area.EndAt == 0L) || TimeUtility.IsWithinTime(currentTime, _area.StartAt, _area.EndAt);
					}
					else
					{
						global::CP.LogUtility.LogError($"エリア会話が紐づくエリアのマスタが存在しません > areaId : {_actionSet.areaId}");
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"エリア会話が存在しません > actionSetId : {num}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("解放されたエリア会話が存在しません");
			}
		}
	}
}
