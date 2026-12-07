using UnityEngine;

namespace Sekai
{
	public interface ITweenTargetComponent
	{
		global::UnityEngine.Vector3 LocalPosition { get; set; }

		global::UnityEngine.Vector3 LocalRotation { get; set; }

		global::UnityEngine.Vector3 LocalScale { get; set; }

		global::UnityEngine.Color Color { get; set; }

		float Alpha { get; set; }

		bool IsExist { get; }

		void Initialize(global::UnityEngine.GameObject targetObject);
	}
}
