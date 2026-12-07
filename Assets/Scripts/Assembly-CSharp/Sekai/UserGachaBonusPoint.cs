using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaBonusPoint
	{
		public const float POINT_MAX = 100f;

		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gachaBonusPoint")]
		public float gachaBonusPoint;

		[global::MessagePack.KeyAttribute("totalGachaBonusPoint")]
		public float totalGachaBonusPoint;

		public UserGachaBonusPoint(int gachaId)
		{
			gachaBonusPoint = 0f;
			totalGachaBonusPoint = 0f;
			this.gachaId = gachaId;
		}
	}
}
