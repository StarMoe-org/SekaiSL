using DG.Tweening;

namespace Sekai.Extensions
{
	public static class DoTweenExtention
	{
		public static void SafeKill(this global::DG.Tweening.Tweener tweener, bool callOnComplete)
		{
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill(callOnComplete);
			}
		}
	}
}
