using System.Linq;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPaidVirtualLive
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLivePart")]
		public int virtualLivePart;

		[global::MessagePack.KeyAttribute("paidVirtualLiveType")]
		public string paidVirtualLiveType;

		[global::MessagePack.KeyAttribute("iconAssetbundleName")]
		public string iconAssetbundleName;

		[global::MessagePack.KeyAttribute("backgroundAssetbundleName")]
		public string backgroundAssetbundleName;

		[global::MessagePack.KeyAttribute("units")]
		public string[] units;

		[global::MessagePack.KeyAttribute("isTheater")]
		public bool isTheater;

		

		public UnitType[] GetPaidVirtualLiveUnitTypes()
		{
			return units.Select((string unit) => global::CP.TextUtility.StringToEnum(unit, UnitType.none)).ToArray();
		}
	}
}
