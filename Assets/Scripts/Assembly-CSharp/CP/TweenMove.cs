using CP.Easing;
using UnityEngine;

namespace CP
{
	public class TweenMove : Tween
	{
		protected global::UnityEngine.Transform transform;

		public global::UnityEngine.Vector3 from;

		public global::UnityEngine.Vector3 to;

		protected global::UnityEngine.Vector3 value;

		public TweenMove(global::UnityEngine.Transform transform)
		{
			this.transform = transform;
		}

		public TweenMove Move(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float duration, float delay, global::CP.Easing.EasingFunction function, global::CP.Easing.EasingMode mode, bool autoStart = true)
		{
			this.from = from;
			this.to = to;
			base.delay = delay;
			base.duration = duration;
			easingFunction = function;
			easingMode = mode;
			if (autoStart)
			{
				Start();
			}
			return this;
		}

		public TweenMove Move(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float duration, float delay, bool autoStart = true)
		{
			this.from = from;
			this.to = to;
			base.delay = delay;
			base.duration = duration;
			if (autoStart)
			{
				Start();
			}
			return this;
		}

		public TweenMove MoveTo(global::UnityEngine.Vector3 to, float duration, float delay, global::CP.Easing.EasingFunction function, global::CP.Easing.EasingMode mode, bool autoStart = true)
		{
			from = transform.localPosition;
			this.to = to;
			base.delay = delay;
			base.duration = duration;
			easingFunction = function;
			easingMode = mode;
			if (autoStart)
			{
				Start();
			}
			return this;
		}

		public TweenMove MoveTo(global::UnityEngine.Vector3 to, float duration, float delay, bool autoStart = true)
		{
			from = transform.localPosition;
			this.to = to;
			base.delay = delay;
			base.duration = duration;
			if (autoStart)
			{
				Start();
			}
			return this;
		}

		public TweenMove MoveToX(float to, float duration, float delay, global::CP.Easing.EasingFunction function, global::CP.Easing.EasingMode mode, bool autoStart = true)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			return MoveTo(new global::UnityEngine.Vector3
			{
				x = to,
				y = localPosition.y,
				z = localPosition.z
			}, duration, delay, function, mode, autoStart);
		}

		public TweenMove MoveToX(float to, float duration, float delay, bool autoStart = true)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			return MoveTo(function: easingFunction, mode: easingMode, to: new global::UnityEngine.Vector3
			{
				x = to,
				y = localPosition.y,
				z = localPosition.z
			}, duration: duration, delay: delay, autoStart: autoStart);
		}

		public TweenMove MoveToY(float to, float duration, float delay, global::CP.Easing.EasingFunction function, global::CP.Easing.EasingMode mode, bool autoStart = true)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			return MoveTo(new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = to,
				z = localPosition.z
			}, duration, delay, function, mode, autoStart);
		}

		public TweenMove MoveToY(float to, float duration, float delay, bool autoStart = true)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			return MoveTo(function: easingFunction, mode: easingMode, to: new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = to,
				z = localPosition.z
			}, duration: duration, delay: delay, autoStart: autoStart);
		}

		public TweenMove MoveToZ(float to, float duration, float delay, global::CP.Easing.EasingFunction function, global::CP.Easing.EasingMode mode, bool autoStart = true)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			return MoveTo(new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition.y,
				z = to
			}, duration, delay, function, mode, autoStart);
		}

		public TweenMove MoveToZ(float to, float duration, float delay, bool autoStart = true)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			return MoveTo(function: easingFunction, mode: easingMode, to: new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition.y,
				z = to
			}, duration: duration, delay: delay, autoStart: autoStart);
		}

		protected override void OnValueChanged()
		{
			transform.localPosition = value;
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
