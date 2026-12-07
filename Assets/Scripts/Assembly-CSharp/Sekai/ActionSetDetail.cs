using System;
using System.Collections.Generic;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ActionSetDetail
	{
		public enum ActionPlayType
		{
			Once,
			Loop
		}

		public enum ReactionType
		{
			None,
			Scenario,
			Shop
		}

		public int AreaCharacterId;

		public int Costume2dGroupId;

		public AreaObjectCharacter.CharacterDirection InitDirection;

		public ReactionType Reaction;

		public string ReactionTypeBelongId;

		public ActionPlayType PlayType;

		public float TotalTick;

		public global::System.Collections.Generic.List<global::Sekai.ActionSetPath> ActionPaths;

		public global::System.Collections.Generic.List<global::Sekai.ActionSetBalloon> Balloons;

		public global::System.Collections.Generic.List<global::Sekai.ActionSetEmote> Emotes;

		public global::System.Collections.Generic.List<global::Sekai.ActionSetAreaItem> SyncAreaItems;
	}
}
