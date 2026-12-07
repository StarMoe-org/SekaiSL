using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnEventPreviewDragEvent : MusicScoreMakerDispatcherEventBase
	{
		public int Id { get; set; }

		public global::UnityEngine.EventSystems.PointerEventData PointerEventData { get; set; }
	}
}
