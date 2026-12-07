using CP.Extensions;
using UnityEngine;

namespace Sekai.Core.Live
{
	[global::UnityEngine.ExecuteAlways]
	public class CopyTransform : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string parentNodeName;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform target;

		private bool isInitialized;

		private void Start()
		{
			Setup();
		}

		public void Setup()
		{
			if (target != null)
			{
				isInitialized = true;
			}
			else if (!parentNodeName.IsNullOrEmpty())
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find(parentNodeName);
				if (gameObject != null)
				{
					isInitialized = true;
					target = gameObject.transform;
				}
			}
		}

		private void LateUpdate()
		{
			if (!global::UnityEngine.Application.isPlaying || isInitialized)
			{
				transform.SetPositionAndRotation(target.position, target.rotation);
			}
		}
	}
}
