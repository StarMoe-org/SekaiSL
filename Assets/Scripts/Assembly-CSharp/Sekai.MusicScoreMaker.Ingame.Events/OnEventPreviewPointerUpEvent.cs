using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnEventPreviewPointerUpEvent : MusicScoreMakerDispatcherEventBase
	{
		public int Id { get; set; }

		public global::UnityEngine.EventSystems.PointerEventData PointerEventData { get; set; }

		public bool IsLongPress { get; set; }

		public bool IsDragging { get; set; }
	}
}
