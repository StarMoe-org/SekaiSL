using System;
using UnityEngine.UI;

namespace Sekai.Extensions
{
	public static class ButtonExtensions
	{
		public static void RemoveAllAndAddListener(this global::UnityEngine.UI.Button self, global::System.Action onClick)
		{
			self.RemoveAllListeners();
			self.onClick.AddListener(() =>
			{
				onClick?.Invoke();
			});
		}

		public static void RemoveAllListeners(this global::UnityEngine.UI.Button self)
		{
			self.onClick.RemoveAllListeners();
		}
	}
}
