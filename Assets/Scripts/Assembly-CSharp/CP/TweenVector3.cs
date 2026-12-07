using UnityEngine;

namespace CP
{
	public class TweenVector3 : Tween
	{
		public delegate void ValueChangeCallback(global::UnityEngine.Vector3 value);

		public global::UnityEngine.Vector3 from;

		public global::UnityEngine.Vector3 to;

		protected global::UnityEngine.Vector3 value;

		public ValueChangeCallback onValueChanged;

		public TweenVector3()
		{
		}

		public TweenVector3(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float duration, float delay = 0f)
		{
			this.from = from;
			this.to = to;
			base.delay = delay;
			base.duration = duration;
		}

		public TweenVector3(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float duration, ValueChangeCallback onValueChanged, float delay = 0f)
		{
			this.onValueChanged = onValueChanged;
			this.from = from;
			this.to = to;
			base.duration = duration;
			base.delay = delay;
		}

		protected override void OnValueChanged()
		{
			onValueChanged?.Invoke(value);
		}

		protected override void UpdateValue(float progress)
		{
			float x = from.x;
			float y = from.y;
			float x2 = to.x;
			float y2 = to.y;
			float z = from.z;
			float z2 = to.z;
			value = new global::UnityEngine.Vector3
			{
				x = x + (x2 - x) * progress,
				y = y + (y2 - y) * progress,
				z = z + (z2 - z) * progress
			};
		}
	}
}
