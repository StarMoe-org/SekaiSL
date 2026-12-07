using UnityEngine;

namespace CP
{
	public class DestroyAtTime : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("秒数後にGameObjectをデリートします")]
		private float deleteAtTime = 1f;

		private float currentTime;

		public void Setup(float deleteTime)
		{
			currentTime = 0f;
			deleteAtTime = deleteTime;
		}

		private void Update()
		{
			float num = deleteAtTime;
			float num2 = currentTime;
			if (num2 > num)
			{
				global::UnityEngine.Object.Destroy(gameObject);
				num2 = currentTime;
			}
			currentTime = num2 + global::UnityEngine.Time.deltaTime;
		}
	}
}
