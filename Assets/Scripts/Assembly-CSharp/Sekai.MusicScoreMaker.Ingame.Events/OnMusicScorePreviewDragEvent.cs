using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnMusicScorePreviewDragEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::UnityEngine.EventSystems.PointerEventData EventData { get; set; }
	}
}
