using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	public abstract class ControlGroupBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> groupTargets = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

		public global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.GameObject> GroupTargets => groupTargets;
	}
}
