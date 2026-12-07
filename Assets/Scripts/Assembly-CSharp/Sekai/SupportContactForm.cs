using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SupportContactForm : global::UnityEngine.MonoBehaviour
	{
		public enum Type
		{
			GameSystem,
			PaidItem,
			Opinion,
			Inherit,
			Message
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private SupportContactGameSystem _gameSystemPage;

		

		[global::UnityEngine.SerializeField]
		private SupportContactOpinion _opinionPage;

		

		[global::UnityEngine.SerializeField]
		private SupportContactMessage _messagePage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _scrollRect;

		private global::System.Action<string, string> _onReadySendMail;

		public void Initialize(Type type, global::System.Action<string, string> onReadySendMail)
		{
			_onReadySendMail = onReadySendMail;
			_gameSystemPage.Hide();
			
			_opinionPage.Hide();
			
			_messagePage.Hide();
			global::UnityEngine.Vector2 sizeDelta = _rectTransform.sizeDelta;
			float x;
			if ((uint)type <= 4u)
			{
				switch (type)
				{
				case Type.Message:
					_messagePage.Show();
					_messagePage.Initialize(OnSucceededValidation);
					x = 1260f;
					break;
				case Type.Inherit:
					
					
					x = 1360f;
					break;
				case Type.Opinion:
					_opinionPage.Show();
					_opinionPage.Initialize(OnSucceededValidation);
					x = 1260f;
					break;
				case Type.PaidItem:
					
					
					x = 1260f;
					break;
				default:
					_gameSystemPage.Show();
					_gameSystemPage.Initialize(OnSucceededValidation);
					x = 1260f;
					break;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"不正な問い合わせフォーム種別です > {type}");
				x = sizeDelta.x;
			}
			_rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x,
				y = sizeDelta.y
			};
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			_scrollRect.verticalNormalizedPosition = 1f;
			_scrollRect.SetLayoutVertical();
		}

		private void OnSucceededValidation(string pageTitle, string contents)
		{
			_onReadySendMail?.Invoke(pageTitle, contents);
		}
	}
}
