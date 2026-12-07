using System;
using UnityEngine;

namespace Sekai
{
	public sealed class EventSystemFlickController : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action onRightFlick;

		public global::System.Action onLeftFlick;

		public global::System.Action onUpFlick;

		public global::System.Action onDownFlick;

		[global::UnityEngine.SerializeField]
		private float _posDiffThreshold = 100f;

		private global::UnityEngine.Vector2 startPos = global::UnityEngine.Vector2.zero;

		private global::UnityEngine.Vector2 currentPos = global::UnityEngine.Vector2.zero;

		private bool isPrepared;

		private void Update()
		{
			FlickJudgmentProcess();
		}

		private void FlickJudgmentProcess()
		{
			if (global::UnityEngine.Input.GetMouseButtonDown(0))
			{
				global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
				startPos = new global::UnityEngine.Vector2
				{
					x = mousePosition.x,
					y = mousePosition.y
				};
				isPrepared = true;
			}
			float y;
			float num;
			if (global::UnityEngine.Input.GetMouseButton(0))
			{
				global::UnityEngine.Vector3 mousePosition2 = global::UnityEngine.Input.mousePosition;
				currentPos = new global::UnityEngine.Vector2
				{
					x = mousePosition2.x,
					y = mousePosition2.y
				};
				float x = mousePosition2.x;
				y = mousePosition2.y;
				num = x;
			}
			else
			{
				num = currentPos.x;
				y = currentPos.y;
			}
			float x2 = startPos.x;
			float y2 = startPos.y;
			float posDiffThreshold = _posDiffThreshold;
			global::System.Action action;
			if (global::System.Math.Abs(num - x2) > global::System.Math.Abs(y - y2))
			{
				if (num - x2 >= posDiffThreshold && isPrepared)
				{
					action = onRightFlick;
				}
				else
				{
					if (!(num - x2 <= -posDiffThreshold) || !isPrepared)
					{
						return;
					}
					action = onLeftFlick;
				}
			}
			else if (y - y2 >= posDiffThreshold && isPrepared)
			{
				action = onUpFlick;
			}
			else
			{
				if (!(y - y2 <= -posDiffThreshold) || !isPrepared)
				{
					return;
				}
				action = onDownFlick;
			}
			isPrepared = false;
			action?.Invoke();
		}

		private void RightFlick()
		{
			onRightFlick?.Invoke();
		}

		private void LeftFlick()
		{
			onLeftFlick?.Invoke();
		}

		private void UpFlick()
		{
			onUpFlick?.Invoke();
		}

		private void DownFlick()
		{
			onDownFlick?.Invoke();
		}
	}
}
