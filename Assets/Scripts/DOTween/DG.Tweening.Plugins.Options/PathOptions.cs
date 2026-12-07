using UnityEngine;

namespace DG.Tweening.Plugins.Options
{
	public struct PathOptions : IPlugOptions
	{
		public global::DG.Tweening.PathMode mode;

		public OrientType orientType;

		public global::DG.Tweening.AxisConstraint lockPositionAxis;

		public global::DG.Tweening.AxisConstraint lockRotationAxis;

		public bool isClosedPath;

		public global::UnityEngine.Vector3 lookAtPosition;

		public global::UnityEngine.Transform lookAtTransform;

		public float lookAhead;

		public bool hasCustomForwardDirection;

		public global::UnityEngine.Quaternion forward;

		public bool useLocalPosition;

		public global::UnityEngine.Transform parent;

		public bool isRigidbody;

		internal global::UnityEngine.Quaternion startupRot;

		internal float startupZRot;

		public void Reset()
		{
			mode = global::DG.Tweening.PathMode.Ignore;
			orientType = OrientType.None;
			lockPositionAxis = global::DG.Tweening.AxisConstraint.None;
			lockRotationAxis = global::DG.Tweening.AxisConstraint.None;
			isClosedPath = false;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			lookAtTransform = null;
			lookAtPosition = zero;
			lookAhead = 0f;
			hasCustomForwardDirection = false;
			global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
			parent = null;
			useLocalPosition = false;
			forward = identity;
			global::UnityEngine.Quaternion identity2 = global::UnityEngine.Quaternion.identity;
			startupZRot = 0f;
			startupRot = identity2;
		}
	}
}
