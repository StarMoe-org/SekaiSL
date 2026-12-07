using Sekai.MusicScoreMaker.Ingame.Models;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnExpandInputDragEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition NoteTapPosition { get; set; }

		public global::UnityEngine.EventSystems.PointerEventData PointerEventData { get; set; }

		public global::UnityEngine.Vector2 PressPosition { get; set; }
	}
}
