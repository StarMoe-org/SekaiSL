using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class UIPartsToggleBase : global::UnityEngine.MonoBehaviour
	{
		public enum State
		{
			Disable,
			Off,
			On
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.SeType _seToggleOn = global::Sekai.UI.SeType.Decide;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.SeType _seToggleOff = global::Sekai.UI.SeType.Cancel;

		private State currentState;

		public global::System.Action OnToggleOn;

		public global::System.Action OnToggleOff;

		public State ToggleState => currentState;

		public virtual void Setup(State state = State.Disable)
		{
			currentState = state;
			UpdateView(state);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClick()
		{
			State state = currentState;
			if (state != State.Disable)
			{
				global::Sekai.UI.SeType se;
				switch (state)
				{
				default:
					return;
				case State.Off:
					ToggleOn();
					se = _seToggleOn;
					break;
				case State.On:
					ToggleOff();
					se = _seToggleOff;
					break;
				}
				global::Sekai.UI.CustomSelectableDefine.PlaySE(se, string.Empty);
			}
			else
			{
				ToggleDisable();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
			}
		}

		public void ToggleOn()
		{
			global::System.Action onToggleOn = OnToggleOn;
			currentState = State.On;
			State state;
			if (onToggleOn == null)
			{
				state = State.On;
			}
			else
			{
				onToggleOn();
				state = currentState;
			}
			UpdateView(state);
		}

		public void ToggleOff()
		{
			global::System.Action onToggleOff = OnToggleOff;
			currentState = State.Off;
			State state;
			if (onToggleOff == null)
			{
				state = State.Off;
			}
			else
			{
				onToggleOff();
				state = currentState;
			}
			UpdateView(state);
		}

		public void ToggleDisable()
		{
			if (currentState == State.On)
			{
				global::System.Action onToggleOff = OnToggleOff;
				if (onToggleOff == null)
				{
					currentState = State.Disable;
					UpdateView(State.Disable);
					return;
				}
				onToggleOff();
			}
			currentState = State.Disable;
			UpdateView(State.Disable);
		}

		protected abstract void UpdateView(State state);
	}
}
