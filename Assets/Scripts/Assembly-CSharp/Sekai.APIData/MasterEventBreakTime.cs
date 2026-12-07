using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventBreakTime
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("initialPoint")]
		public int initialPoint;

		[global::MessagePack.KeyAttribute("maxPoint")]
		public int maxPoint;

		[global::MessagePack.KeyAttribute("notificationBorderPoint")]
		public int notificationBorderPoint;

		[global::MessagePack.KeyAttribute("gaugeDisplayBorderPoint")]
		public int gaugeDisplayBorderPoint;

		[global::MessagePack.KeyAttribute("pointsPerMusicSecond")]
		public int pointsPerMusicSecond;

		[global::MessagePack.KeyAttribute("musicOffsetSeconds")]
		public int musicOffsetSeconds;

		[global::MessagePack.KeyAttribute("decreaseMinutes")]
		public int decreaseMinutes;

		[global::MessagePack.KeyAttribute("decreasePoint")]
		public int decreasePoint;

		[global::MessagePack.KeyAttribute("requiredIntervalMinutes")]
		public int requiredIntervalMinutes;
	}
}
