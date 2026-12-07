using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnMusicScorePreviewPointerUpEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::UnityEngine.EventSystems.PointerEventData EventData { get; set; }

		public bool IsDragging { get; set; }

		public bool IsLongPress { get; set; }
	}
}
