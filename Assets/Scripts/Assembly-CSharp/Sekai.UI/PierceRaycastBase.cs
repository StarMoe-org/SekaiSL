using CP;
using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(global::CP.ClickDetector))]
	public abstract class PierceRaycastBase : global::UnityEngine.MonoBehaviour
	{
		private PierceRaycastExecutor executor;

		protected PierceRaycastExecutor Executor
		{
			get
			{
				PierceRaycastExecutor pierceRaycastExecutor = executor;
				if (pierceRaycastExecutor == null)
				{
					executor = new PierceRaycastExecutor(gameObject);
					pierceRaycastExecutor = executor;
				}
				return pierceRaycastExecutor;
			}
		}

		public void SetIgnores(global::UnityEngine.GameObject[] ignores)
		{
			Executor.SetIgnores(ignores);
		}
	}
}
