using UnityEngine;

namespace Sekai
{
	public interface IAreaObjectAreaChange
	{
		int NextAreaId { get; }

		global::UnityEngine.Vector3 NextAreaCameraPosition { get; }

		global::UnityEngine.Vector3 WorldPosition { get; }

		global::UnityEngine.Vector2 Size { get; }
	}
}
