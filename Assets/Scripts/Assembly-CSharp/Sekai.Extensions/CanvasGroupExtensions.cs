using UnityEngine;

namespace Sekai.Extensions
{
	public static class CanvasGroupExtensions
	{
		public static void ShowImmediate(this global::UnityEngine.CanvasGroup canvasGroup, bool blocksRaycasts = true, bool interactable = true)
		{
			canvasGroup.alpha = 1f;
			canvasGroup.blocksRaycasts = blocksRaycasts;
			canvasGroup.interactable = interactable;
		}
	}
}
