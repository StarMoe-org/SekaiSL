using UnityEngine;

namespace Sekai
{
	public class TweenTargetCanvasAlpha : ITweenTargetComponent
	{
		private global::UnityEngine.CanvasGroup canvasGroup;

		public bool IsExist => canvasGroup != null;

		public global::UnityEngine.Vector3 LocalPosition { get; set; }

		public global::UnityEngine.Vector3 LocalRotation { get; set; }

		public global::UnityEngine.Vector3 LocalScale { get; set; }

		public global::UnityEngine.Color Color { get; set; }

		public float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				if (canvasGroup != null)
				{
					canvasGroup.alpha = value;
				}
			}
		}

		public void Initialize(global::UnityEngine.GameObject targetObject)
		{
			canvasGroup = targetObject.GetComponent<global::UnityEngine.CanvasGroup>();
		}
	}
}
