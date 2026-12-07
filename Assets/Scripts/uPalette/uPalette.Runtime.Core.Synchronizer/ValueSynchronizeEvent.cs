using UnityEngine;
using UnityEngine.Events;

namespace uPalette.Runtime.Core.Synchronizer
{
	[global::UnityEngine.ExecuteAlways]
	public abstract class ValueSynchronizeEvent<T> : ValueSynchronizerBase<T>
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent<T> _valueChanged;

		public global::UnityEngine.Events.UnityEvent<T> ValueChanged => _valueChanged;

		protected override void OnValueChanged(T value)
		{
			_valueChanged.Invoke(value);
		}
	}
}
