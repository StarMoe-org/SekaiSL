using System;
using UnityEngine;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ActionSetPath
	{
		public enum ActionType
		{
			Enter,
			Move,
			Stay,
			Exit,
			HideStay
		}

		public ActionType Type;

		public global::UnityEngine.Vector2 CellPosition;

		public int WaitActionSetId;

		public int WaitCharacterId;

		public int WaitPathIndex;

		public float OneCellMoveTick;

		public float DurationTick;

		public AreaObjectCharacter.CharacterDirection Direction;

		public string MotionName;

		public float TickToPlayProgress;

		public short ActionDataIndex;

		public short BalloonIndex;

		public short EmoteIndex;

		public short AreaItemIndex;
	}
}
