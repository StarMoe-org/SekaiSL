using UnityEngine;

namespace DG.Tweening.Plugins.Options
{
	public struct QuaternionOptions : IPlugOptions
	{
		internal global::DG.Tweening.RotateMode rotateMode;

		internal global::DG.Tweening.AxisConstraint axisConstraint;

		internal global::UnityEngine.Vector3 up;

		public void Reset()
		{
			rotateMode = global::DG.Tweening.RotateMode.Fast;
			axisConstraint = global::DG.Tweening.AxisConstraint.None;
			up = global::UnityEngine.Vector3.zero;
		}
	}
}
