using UnityEngine;

namespace Sekai.UI
{
	public class TouchEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private TouchTapEffect tapEffect;

		[global::UnityEngine.SerializeField]
		private TouchLongTapEffect longTapEffect;

		[global::UnityEngine.SerializeField]
		private TouchFollowEffect followEffect;

		public void PlayTapEffect(global::UnityEngine.Vector3 worldPos)
		{
			UpdatePosition(tapEffect.Root, worldPos);
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			tapEffect.StartEffect();
			followEffect.StopEffect();
			longTapEffect.StopEffect();
		}

		public void StopTapEffect()
		{
			tapEffect.StopEffect();
			gameObject.SetActive(value: false);
		}

		public void StartFollowEffect(global::UnityEngine.Vector3 worldPos)
		{
			UpdatePosition(followEffect.Root, worldPos);
			followEffect.StartEffect();
		}

		public void EndFollowEffect()
		{
			followEffect.EndEffect();
		}

		private void StopFollowEffect()
		{
			followEffect.StopEffect();
		}

		public bool CountLongTap()
		{
			return longTapEffect.CountLongTap();
		}

		public void StartLongTapEffect(global::UnityEngine.Vector3 worldPos)
		{
			UpdatePosition(followEffect.Root, worldPos);
			longTapEffect.StartEffect();
		}

		public void EndLongTapEffect()
		{
			longTapEffect.EndEffect();
		}

		private void StopLongTapEffect()
		{
			longTapEffect.StopEffect();
		}

		private void UpdatePosition(global::UnityEngine.Transform root, global::UnityEngine.Vector3 worldPos)
		{
			root.position = worldPos;
			global::UnityEngine.Vector3 localPosition = root.localPosition;
			root.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition.y
			};
		}
	}
}
