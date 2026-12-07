using System;
using Sekai.FancyScrollView.ScrollRect;
using UnityEngine;

namespace Sekai.FancyScrollView
{
	public class CharacterIconFancyScroll : CustomFancyScrollView<global::Sekai.SDGameCharacterIconConfiguration, global::Sekai.FancyScrollView.ScrollRect.Context>
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cellPrefab;

		protected override global::UnityEngine.GameObject CellPrefab => cellPrefab;

		protected override void Initialize()
		{
			base.Initialize();
			onUpdateSelection = OnUpdateSelection;
			Context.OnCellClicked = SelectCell;
		}

		public void SetOnUpdateSelectionCallback(global::System.Action onUpdateSelectionCallback)
		{
			global::System.Delegate obj = global::System.Delegate.Combine(onUpdateSelection, (global::System.Action<int>)((int _) =>
			{
				onUpdateSelectionCallback();
			}));
			if (obj is not null)
			{
				if (!(obj is global::System.Action<int> action))
				{
					throw new global::System.InvalidCastException();
				}
				onUpdateSelection = action;
				if (!(obj is global::System.Action<int>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onUpdateSelection = null;
			}
		}

		private void OnUpdateSelection(int index)
		{
			Context.SelectedIndex = index;
		}

		public override void SelectCell(int index)
		{
			global::Sekai.FancyScrollView.ScrollRect.Context context = Context;
			if (context.SelectedIndex != index)
			{
				context.SelectedIndex = index;
				base.SelectCell(index);
			}
		}
	}
}
