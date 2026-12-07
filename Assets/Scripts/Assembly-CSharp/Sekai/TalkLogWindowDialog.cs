using System;
using System.Collections.Generic;
using CP;
using CriWare;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class TalkLogWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect customScrollRect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutGroup layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter contentSizeFitter;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform cellRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cellPrefab;

		private global::System.Collections.Generic.List<global::Sekai.TalkLogWindowCell> _cells;

		private TalkLogWindowCell voicePlaingCell;

		private global::CriWare.CriAtomExPlayback? voicePlayback;

		private global::System.Collections.Generic.List<global::Sekai.TalkLogWindowCell.ViewData> cellDataList;

		private global::UnityEngine.Vector2 cellPutPosition;

		private global::UnityEngine.Vector2 scrollRectArea;

		private global::System.Action onClose;

		public void Initialize(global::System.Action onClose)
		{
			this.onClose = onClose;
			base.Initialize(string.Empty, null, allowCloseExternal: true);
			ResetCells();
		}

		public void ResetCells()
		{
			if (cellDataList == null)
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.TalkLogWindowCell.ViewData>();
			}
			global::CP.GameObjectUtility.DestroyInTransform(cellRoot);
			global::System.Collections.Generic.List<global::Sekai.TalkLogWindowCell> cells = _cells;
			if (cells == null)
			{
				_cells = new global::System.Collections.Generic.List<global::Sekai.TalkLogWindowCell>();
				cells = _cells;
			}
			int count = cells.Count;
			cells.Clear();
		}

		public override void Open()
		{
			OpenPreprocess();
			currentState = DialogState.Show;
			HideImmediately();
			OnFinishOpenAnimationCallback();
		}

		public override void Show()
		{
			base.Show();
			UpdateCellView();
			ShowLatestLog();
		}

		private void UpdateCellView()
		{
			_cells.ForEach((TalkLogWindowCell cell) =>
			{
				cell.UpdateView();
			});
		}

		private void ShowLatestLog()
		{
			layoutGroup.CalculateLayoutInputVertical();
			layoutGroup.SetLayoutVertical();
			contentSizeFitter.SetLayoutVertical();
			customScrollRect.verticalNormalizedPosition = 0f;
		}

		protected override void CloseProcess()
		{
			onClose?.Invoke();
			Hide();
		}

		public void AddLog(int character2dId, string viewName, string textBody, string voiceId, int bookmarkSequenceId)
		{
			TalkLogWindowCell.ViewData viewData = new TalkLogWindowCell.ViewData(character2dId, viewName, voiceId, textBody, bookmarkSequenceId);
			cellDataList.Add(viewData);
			TalkLogWindowCell talkLogWindowCell = global::CP.GameObjectUtility.Instantiate<TalkLogWindowCell>(cellPrefab, cellRoot);
			talkLogWindowCell.Setup(viewData);
			_cells.Add(talkLogWindowCell);
		}

		private void OnClickVoice(TalkLogWindowCell cell)
		{
			uint playBackId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice("cueName");
			voicePlayback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(playBackId);
		}

		public void CloseImmediately()
		{
			DestroyMyself();
		}
	}
}
