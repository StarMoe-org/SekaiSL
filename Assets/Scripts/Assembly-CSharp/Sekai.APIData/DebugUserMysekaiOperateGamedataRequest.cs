using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiOperateGamedataRequest
	{
		[global::MessagePack.KeyAttribute("debugUserMysekaiOperateGamedataType")]
		public string debugUserMysekaiOperateGamedataType;

		[global::MessagePack.KeyAttribute("level")]
		public int level;
	}
}
