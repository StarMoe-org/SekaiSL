using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace CP.Timeline
{
	public class LoopWaitTimeline : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private bool trigger;

		public double TriggerInvokedOffesetTime { get; set; }

		public bool Trigger
		{
			get
			{
				return trigger;
			}
			set
			{
				bool flag = trigger;
				trigger = value;
				if (flag != value && value)
				{
					this.OnTrigger?.Invoke();
				}
			}
		}

		public event global::System.Action OnTrigger;

		public void AddTrigger(global::System.Action callback)
		{
			global::System.Action action = this.OnTrigger;
			if (action != null)
			{
				if (!action.GetInvocationList().Contains(callback))
				{
					OnTrigger += callback;
				}
			}
			else
			{
				OnTrigger += callback;
			}
		}

		public void RemoveTrigger(global::System.Action callback)
		{
			global::System.Action action = this.OnTrigger;
			if (action != null && action.GetInvocationList().Contains(callback))
			{
				OnTrigger -= callback;
			}
		}
	}
}
