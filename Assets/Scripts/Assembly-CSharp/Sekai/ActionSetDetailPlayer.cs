using System.Linq;

namespace Sekai
{
	public class ActionSetDetailPlayer
	{
		public enum PathOptionEffectState
		{
			Ready,
			Executing,
			Executed
		}

		public int ActionSetId { get; set; }

		public ActionSetDetail Detail { get; set; }

		public AreaObjectCharacter Chara { get; set; }

		public int CurrentPathIndex { get; set; }

		public float TimeProgress { get; set; }

		public PathOptionEffectState BalloonState { get; set; }

		public PathOptionEffectState EmoteState { get; set; }

		public float BeforeTimeProgress { get; set; }

		public ActionSetController Controller { get; set; }

		public bool IsFinish { get; set; }

		public bool GetShowNewIcon()
		{
			UseActionSetPlanData useActionSetPlanData = Controller.Plans.FirstOrDefault((UseActionSetPlanData plan) => plan.ActionSetId == ActionSetId);
			sbyte b = ((useActionSetPlanData != null && useActionSetPlanData.UserActionSet.status == "unread") ? ((sbyte)1) : ((sbyte)0));
			ActionSetPlayer actionSetPlayer = Controller.CurrentPlayers.Values.FirstOrDefault((ActionSetPlayer currentPlayer) => currentPlayer.Data.ActionSetId == ActionSetId);
			return (byte)(sbyte)(((actionSetPlayer != null && actionSetPlayer.UserActionSet.status == "unread") ? 1u : 0u) | (uint)(byte)b) != 0;
		}
	}
}
