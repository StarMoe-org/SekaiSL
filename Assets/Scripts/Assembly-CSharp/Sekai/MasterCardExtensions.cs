using CP;

namespace Sekai
{
	public static class MasterCardExtensions
	{
		public static bool HasUserCard(this MasterCard self)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(self.id) != null;
		}
	}
}
