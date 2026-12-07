namespace Sekai.ApiData
{
	public interface IMasterMysekaiGateSkin
	{
		int Id { get; }

		global::Sekai.UnitType Unit { get; }

		string Name { get; }

		string AssetBundleName { get; }
	}
}
