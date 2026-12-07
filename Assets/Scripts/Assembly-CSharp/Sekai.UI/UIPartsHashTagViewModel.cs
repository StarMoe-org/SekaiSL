using System;
using Sekai.ApiData;

namespace Sekai.UI
{
	public sealed class UIPartsHashTagViewModel : global::System.IDisposable
	{
		public readonly int TagId;

		public readonly string TagName;

		public readonly bool IsHighlighted;

		internal global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> _onSelect;

		public bool IsSelectable => _onSelect != null;

		public UIPartsHashTagViewModel(global::Sekai.ApiData.MasterMysekaiFixtureTag masterMysekaiFixtureTag, bool isHighlighted, global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> onSelect)
		{
			TagId = masterMysekaiFixtureTag.id;
			TagName = masterMysekaiFixtureTag.name;
			_onSelect = onSelect;
			IsHighlighted = isHighlighted;
		}

		public void InvokeOnSelect()
		{
			_onSelect?.Invoke(this);
		}

		public void Dispose()
		{
			_onSelect = null;
		}
	}
}
