using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnNotePreviewClickEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }

		public global::UnityEngine.EventSystems.PointerEventData PointerEventData { get; set; }
	}
}
