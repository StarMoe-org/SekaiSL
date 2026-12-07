using Sekai.MusicScoreMaker.Ingame.Models;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ShowSelectedObjectEditUIViewEvent : MusicScoreMakerDispatcherEventBase
	{
		public bool isShow { get; set; }

		public bool isMirror { get; set; }

		public bool isInvert { get; set; }

		public bool isChange { get; set; }

		public bool isCopy { get; set; }

		public bool isDelete { get; set; }

		public bool isLeftExpand { get; set; }

		public bool isRightExpand { get; set; }

		public bool isSelectAllConnectedNotes { get; set; }

		public global::UnityEngine.Vector2? anchoredPosition { get; set; }

		public global::UnityEngine.Vector2? sizeDelta { get; set; }

		public global::UnityEngine.RectTransform coordinateSpaceTransform { get; set; }

		public global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation { get; set; }
	}
}
