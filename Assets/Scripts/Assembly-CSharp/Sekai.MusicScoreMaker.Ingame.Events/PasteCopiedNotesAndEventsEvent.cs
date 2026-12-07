using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class PasteCopiedNotesAndEventsEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::UnityEngine.EventSystems.PointerEventData PointerEventData { get; set; }
	}
}
