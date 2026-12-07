using System.Collections.Generic;

namespace Sekai.UI
{
	public interface IMissionView
	{
		bool HasMission { get; }

		void CreateMissionList();

		global::System.Collections.Generic.List<int> GetReceivableMissionAll(ref global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> receiveItemList);

		void Refresh();

		void SetActive(bool value);
	}
}
