using System;
using DG.Tweening;

using Sekai.Extensions;



using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class RoomIdJoinContent : global::UnityEngine.MonoBehaviour
	{
		public enum Type
		{
			MultiLive,
			CheerfulLive,
			VirtualLive
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh selectedNumber;

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton joinButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton backSpaceButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		private global::System.Action<string> onClickJoin;

		private IRoomIdJoinable joiner;

		private int maxDigit;

		private global::System.Action _onStartJoinRoom;

		private global::System.Action _onJoinRoom;

		

		private const int MULTI_LIVE_MAX_DIGIT = 5;

		private const int VIRTUAL_LIVE_MAX_DIGIT = 6;

		

		private void OnClickNumberButton(int number)
		{
			AddNumber(number);
		}

		private void OnClickBackSpace()
		{
			DeleteNumber();
		}

		private void AddNumber(int number)
		{
			if (selectedNumber.text.Length < maxDigit)
			{
				selectedNumber.text += (int)number;
				global::Sekai.UI.CustomTextMesh customTextMesh = selectedNumber;
				backSpaceButton.enabled = customTextMesh.text.Length != 0;
				global::Sekai.UI.CustomTextMesh customTextMesh2 = selectedNumber;
				global::Sekai.UI.CustomButton customButton = joinButton;
				string text = customTextMesh2.text;
				int num = maxDigit;
				customButton.enabled = text.Length == num;
			}
		}

		private void DeleteNumber()
		{
			if (selectedNumber.text.Length >= 1)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = selectedNumber;
				customTextMesh.text = customTextMesh.text.Remove(selectedNumber.text.Length + -1);
				global::Sekai.UI.CustomTextMesh customTextMesh2 = selectedNumber;
				backSpaceButton.enabled = customTextMesh2.text.Length != 0;
				global::Sekai.UI.CustomTextMesh customTextMesh3 = selectedNumber;
				global::Sekai.UI.CustomButton customButton = joinButton;
				string text = customTextMesh3.text;
				int num = maxDigit;
				customButton.enabled = text.Length == num;
			}
		}

		private void OnEnable()
		{
			PlayOpenAnimation();
		}

		private void OnClickJoin()
		{
			if (selectedNumber.text.Length == maxDigit)
			{
				int roomNumber = int.Parse(selectedNumber.text);
				
				_onStartJoinRoom?.Invoke();
			}
		}

		private void OnJoinRoom()
		{
			_onJoinRoom?.Invoke();
		}

		

		private void OnProgress(IRoomIdJoinable.ProgressReason reason)
		{
		}

		public void PlayOpenAnimation()
		{
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = 2f,
				y = 2f,
				z = 2f
			};
			canvasGroup.alpha = 0f;
			global::DG.Tweening.Tweener tweener = transform.DOScale(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = 1f
			}, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic);
			canvasGroup.DOFade(1f, 0.2f);
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
}
