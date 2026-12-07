using UnityEngine;

namespace Sekai
{
	public interface IAreaObjectWorldTree : IAreaObject
	{
		int WorldTreeId { get; }

		global::UnityEngine.Transform Transform { get; }

		global::UnityEngine.Vector2 TalkBalloonOffset { get; }
	}
}
