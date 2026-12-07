using System;
using UnityEngine;

namespace Sekai
{
	public class TweenTargetUnityUI : ITweenTargetComponent
	{
		private global::UnityEngine.RectTransform transform;

		public bool IsExist => transform != null;

		public global::UnityEngine.Vector3 LocalPosition
		{
			get
			{
				return transform.anchoredPosition3D;
			}
			set
			{
				transform.anchoredPosition3D = value;
			}
		}

		public global::UnityEngine.Vector3 LocalRotation
		{
			get
			{
				global::UnityEngine.Vector3 vector = transform.localRotation.eulerAngles;
				return vector;
			}
			set
			{
				transform.localRotation = global::UnityEngine.Quaternion.Euler(value.x, value.y, value.z);
			}
		}

		public global::UnityEngine.Vector3 LocalScale
		{
			get
			{
				return transform.localScale;
			}
			set
			{
				transform.localScale = value;
			}
		}

		public global::UnityEngine.Color Color { get; set; }

		public float Alpha { get; set; }

		public void Initialize(global::UnityEngine.GameObject targetObject)
		{
			transform = targetObject.GetComponent<global::UnityEngine.RectTransform>();
		}
	}
}
