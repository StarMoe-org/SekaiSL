using System;
using System.Linq;
using CP;
using EasingCore;
using Sekai.Extensions;
using Sekai.FancyScrollView;
using Sekai.FancyScrollView.ScrollRect;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UnitIconFancyScroll 
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform windowRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bgCoverButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cellPrefab;

		

		public global::System.Action OnClose;

		

		protected  global::UnityEngine.GameObject CellPrefab => cellPrefab;

		public bool IsOpen { get; protected set; }

		protected  void Initialize()
		{
			
			
		}

		

		public void Open()
		{
			IsOpen = true;
			
			ChangeStateParam(isOpen: true);
		}

		public void ScrollImmediate(int index)
		{
			
			
			
			
		}

		public int FindIndex(int colorId)
		{
			
			
		 return default; }

		

		private void OnClick(int index)
		{
			
			
			
			
			
			
		}

		protected  void UpdatePosition(float position)
		{
			
			
			
			
			int num2;
			{
				
				
			}
			
			int num5;
			{
				
				
			}
			
			
			
			int num18;
			{
				
				int num20;
				{
					
					
				}
				
				int num23;
				{
					
					
				}
				
				
				
				
			}
			
			
			
			
			
		}

		public bool IsInAreaWindowRect(global::UnityEngine.Vector2 localPointerPos, global::UnityEngine.Canvas canvas)
		{
			global::UnityEngine.Vector3 vector = canvas.transform.InverseTransformPoint(windowRect.position);
			global::UnityEngine.Rect rect = windowRect.rect;
			return localPointerPos.y - vector.y <= rect.height + rect.y;
		}

		public virtual void Close()
		{
			IsOpen = false;
			OnCompleteCloseTween();
			bgCoverButton.gameObject.SetActive(value: false);
			OnClose?.Invoke();
		}

		private void OnCompleteOpenTween()
		{
			ChangeStateParam(isOpen: true);
		}

		private void OnCompleteCloseTween()
		{
			
			ChangeStateParam(isOpen: false);
		}

		private void ChangeStateParam(bool isOpen)
		{
			bgCoverButton.enabled = isOpen;
			bgCoverButton.gameObject.SetActive(isOpen);
		}
	}
}
