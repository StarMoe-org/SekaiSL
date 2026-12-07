using CP;

namespace Sekai
{
	public sealed class MasterLoginBonusLive2DModel
	{
		internal readonly MasterLoginBonusLive2D _master;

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

		public MasterLoginBonusLive2DModel(int id)
		{
			MasterLoginBonusLive2D loginBonusSystemLive2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetLoginBonusSystemLive2D(id);
			if (loginBonusSystemLive2D != null)
			{
				_master = loginBonusSystemLive2D;
				Unit = loginBonusSystemLive2D.UnitType;
			}
			else
			{
				global::CP.LogUtility.LogError("MasterLoginBonusLive2Dがnullです");
			}
		}
	}
}
