using Sekai.MusicScoreMaker.Ingame.Models;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnNotePreviewPointerUpEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }

		public global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition NoteTapPosition { get; set; }

		public global::UnityEngine.EventSystems.PointerEventData PointerEventData { get; set; }

		public bool IsLongPress { get; set; }

		public bool IsDragging { get; set; }
	}
}
