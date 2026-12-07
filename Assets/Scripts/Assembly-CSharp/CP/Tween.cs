using System;
using CP.Easing;

namespace CP
{
	public abstract class Tween
	{
		public delegate void Callback();

		protected TweenState state;

		public float delay;

		public float duration;

		protected float deltaTime;

		public global::CP.Easing.EasingFunction easingFunction;

		public global::CP.Easing.EasingMode easingMode;

		public TweenBasicCallbackAttachment callbackAttachment;

		public TweenState State => state;

		public Tween()
		{
			easingFunction = global::CP.Easing.EasingFunction.Liner;
			easingMode = global::CP.Easing.EasingMode.EaseInOut;
		}

		public virtual void Start()
		{
			state = TweenState.Running;
			InitParameters();
			UpdateValue(global::CP.Easing.EasingUtils.Get(easingFunction, easingMode)(0f));
			TweenProcessor.Add(this);
			OnStart();
			OnValueChanged();
			if (delay == 0f && duration == 0f)
			{
				CompleteInternal();
			}
		}

		public virtual void Update(float deltaTime)
		{
			if (!(deltaTime <= 0f) && state == TweenState.Running)
			{
				float num = this.deltaTime;
				float num2 = delay;
				this.deltaTime = num + deltaTime;
				if (num + deltaTime > num2)
				{
					global::CP.Easing.EaseFunc easeFunc = global::CP.Easing.EasingUtils.Get(easingFunction, easingMode);
					float num3 = duration;
					float num4 = this.deltaTime;
					float num5 = delay;
					float num6 = (num4 - num5) / num3;
					float num7 = 1f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					UpdateValue(easeFunc((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8)))))));
					OnValueChanged();
				}
				OnUpdate();
				float num11 = delay;
				float num12 = duration;
				if (this.deltaTime >= num11 + num12)
				{
					CompleteInternal();
				}
			}
		}

		public virtual void Resume()
		{
			if (state == TweenState.Suspend)
			{
				state = TweenState.Running;
				OnResume();
			}
		}

		public virtual void Suspend()
		{
			if (state == TweenState.Running)
			{
				state = TweenState.Suspend;
				OnSuspend();
			}
		}

		public virtual void Complete()
		{
			TweenState tweenState = state;
			if (tweenState != TweenState.None && tweenState != TweenState.Done)
			{
				state = TweenState.Done;
				UpdateValue(global::CP.Easing.EasingUtils.Get(easingFunction, easingMode)(1f));
				OnComplete();
			}
		}

		protected virtual void CompleteInternal()
		{
			TweenState tweenState = state;
			if (tweenState != TweenState.None && tweenState != TweenState.Done)
			{
				state = TweenState.Done;
				OnComplete();
			}
		}

		public virtual void Kill()
		{
			TweenState tweenState = state;
			if (tweenState != TweenState.None && tweenState != TweenState.Done)
			{
				state = TweenState.Done;
				OnKill();
			}
		}

		public Tween UseBasicCallback()
		{
			if (callbackAttachment == null)
			{
				callbackAttachment = new TweenBasicCallbackAttachment();
			}
			return this;
		}

		public Tween SetEasing(global::CP.Easing.EasingFunction function, global::CP.Easing.EasingMode mode)
		{
			easingFunction = function;
			easingMode = mode;
			return this;
		}

		protected virtual void InitParameters()
		{
			deltaTime = 0f;
		}

		protected virtual void OnStart()
		{
			callbackAttachment?.onStart?.Invoke();
		}

		protected virtual void OnUpdate()
		{
			callbackAttachment?.onUpdate?.Invoke();
		}

		protected virtual void OnResume()
		{
			callbackAttachment?.onResume?.Invoke();
		}

		protected virtual void OnSuspend()
		{
			callbackAttachment?.onSuspend?.Invoke();
		}

		protected virtual void OnComplete()
		{
			callbackAttachment?.onComplete?.Invoke();
		}

		protected virtual void OnKill()
		{
			callbackAttachment?.onKill?.Invoke();
		}

		protected abstract void OnValueChanged();

		protected abstract void UpdateValue(float progress);
	}
}
