using CP;

namespace Sekai
{
	public sealed class MasterSystemLive2DModel
	{
		internal readonly MasterSystemLive2D _master;

		public int Id => _master.id;

		public int CharacterId => _master.characterId;

		public UnitType Unit { get; }

		public string Serif => _master.serif;

		public string AssetBundleName => _master.assetbundleName;

		public string VoiceCueName => _master.voice;

		public string Motion => _master.motion;

		public string Expression => _master.expression;

		public long PublishedAt => _master.publishedAt;

		public long ClosedAt => _master.closedAt;

		public int Weight => _master.weight;

		public int SpecialSeasonId => _master.specialSeasonId;

		public MasterSystemLive2DModel(MasterSystemLive2D master)
		{
			if (master != null)
			{
				_master = master;
				Unit = master.UnitType;
			}
			else
			{
				global::CP.LogUtility.LogError("MasterSystemLive2Dがnullです");
			}
		}
	}
}
