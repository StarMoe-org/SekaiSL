using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class GenericTabItem<TData> : ListViewItem, global::System.IDisposable where TData : GenericTabData
	{
		[global::UnityEngine.SerializeField]
		protected CustomButton _button;

		protected TData _data;

		private global::System.Action<int> _onSelected;

		private global::System.Func<int, bool> _isSelectedProvider;

		private bool _preventInteractionWhenSelected;

		protected bool IsSelected => _isSelectedProvider?.Invoke(currentIndex) ?? false;

		public void Setup(TData data, global::System.Action<int> onSelected, global::System.Func<int, bool> isSelectedProvider, bool preventInteractionWhenSelected = false)
		{
			_data = data;
			_onSelected = onSelected;
			_isSelectedProvider = isSelectedProvider;
			_preventInteractionWhenSelected = preventInteractionWhenSelected;
			_button.RemoveAllAndAddListener(OnClicked);
			OnSetupInternal();
		}

		protected virtual void OnSetupInternal()
		{
		}

		public void Refresh()
		{
			ApplySelected();
			TData data = _data;
			_button.enabled = data.IsEnabled;
			RefreshInternal();
		}

		public virtual void ApplySelected()
		{
			global::System.Func<int, bool> isSelectedProvider = _isSelectedProvider;
			_button.interactable = isSelectedProvider == null || !isSelectedProvider(currentIndex) || !_preventInteractionWhenSelected;
		}

		public virtual global::Cysharp.Threading.Tasks.UniTask OnSelectedAsync(global::System.Threading.CancellationToken ct)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public virtual global::Cysharp.Threading.Tasks.UniTask OnDeselectedAsync(global::System.Threading.CancellationToken ct)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		protected abstract void RefreshInternal();

		private void OnClicked()
		{
			_onSelected?.Invoke(currentIndex);
		}

		public void Dispose()
		{
			_onSelected = null;
			_button.RemoveAllListeners();
			DisposeInternal();
		}

		protected virtual void DisposeInternal()
		{
		}
	}
}
