using System;
using UnityEngine;
using uPalette.Runtime.Core.Model;
using uPalette.Runtime.Foundation.TinyRx;

namespace uPalette.Runtime.Core.Synchronizer
{
	[global::UnityEngine.ExecuteAlways]
	public abstract class ValueSynchronizerBase<T> : global::UnityEngine.MonoBehaviour
	{
		private readonly global::uPalette.Runtime.Foundation.TinyRx.CompositeDisposable _observingDisposables = new global::uPalette.Runtime.Foundation.TinyRx.CompositeDisposable();

		public abstract global::uPalette.Runtime.Core.EntryId EntryId { get; }

		protected virtual void OnEnable()
		{
			StartObserving();
		}

		protected virtual void OnDisable()
		{
			_observingDisposables?.Clear();
		}

		internal abstract global::uPalette.Runtime.Core.Model.Palette<T> GetPalette(global::uPalette.Runtime.Core.PaletteStore store);

		public void SetEntryId(string entryId)
		{
			_observingDisposables?.Clear();
			EntryId.Value = entryId;
			StartObserving();
		}

		internal void StartObserving()
		{
			if (string.IsNullOrEmpty(EntryId.Value))
			{
				return;
			}
			global::uPalette.Runtime.Core.PaletteStore instance = global::uPalette.Runtime.Core.PaletteStore.Instance;
			if (!(instance == null))
			{
				if (!GetPalette(instance).TryGetActiveValue(EntryId.Value, out var value))
				{
					string message = GetType().FullName + " tried to get Entry (ID: " + EntryId.Value + "), but could not find it.";
					global::uPalette.Runtime.Core.MissingEntryErrorLevel missingEntryErrorLevel = instance.MissingEntryErrorLevel;
					global::System.Exception ex;
					if ((uint)missingEntryErrorLevel <= 3u)
					{
						switch (missingEntryErrorLevel)
						{
						default:
							return;
						case global::uPalette.Runtime.Core.MissingEntryErrorLevel.None:
							return;
						case global::uPalette.Runtime.Core.MissingEntryErrorLevel.Exception:
							break;
						case global::uPalette.Runtime.Core.MissingEntryErrorLevel.Error:
							global::UnityEngine.Debug.LogError(message);
							return;
						case global::uPalette.Runtime.Core.MissingEntryErrorLevel.Warning:
							global::UnityEngine.Debug.LogWarning(message);
							return;
						}
						ex = new global::System.Exception(message);
					}
					else
					{
						ex = new global::System.ArgumentOutOfRangeException();
					}
					throw ex;
				}
				global::uPalette.Runtime.Foundation.TinyRx.ObservableImplExtensions.Subscribe(onNext: (T x) =>
				{
					OnValueChanged(x);
				}, self: value).DisposeWith(_observingDisposables);
				OnValueChanged(value.Value);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning(GetType().FullName + " tried to get Entry (ID: " + EntryId.Value + "), but PaletteStore was not found.");
			}
		}

		protected abstract void OnValueChanged(T value);

		internal void StopObserving()
		{
			_observingDisposables?.Clear();
		}
	}
}
