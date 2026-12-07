using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ModuleMaintenanceResponse
	{
		[global::MessagePack.KeyAttribute("moduleMaintenanceType")]
		public string moduleMaintenanceType;

		[global::MessagePack.KeyAttribute("isOngoing")]
		public bool isOngoing;
	}
}
