using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct CameraInfo
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool hasCameraDecoration;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool useSubCamera;

		

		[global::UnityEngine.SerializeField]
		private bool isRenderManyCharacter;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int subCameraCustomWidth;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int subCameraCustomHeight;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private PropCameraFovType propCameraFovType;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private float propCameraFixedFov;

		public bool HasCameraDecoration => hasCameraDecoration;

		public bool UseSubCamera => useSubCamera;

		

		public bool IsRenderManyCharacter => isRenderManyCharacter;

		public int SubCameraCustomWidth => subCameraCustomWidth;

		public int SubCameraCustomHeight => subCameraCustomHeight;

		public PropCameraFovType PropCameraFovType => propCameraFovType;

		public float PropCameraFixedFov => propCameraFixedFov;
	}
}
