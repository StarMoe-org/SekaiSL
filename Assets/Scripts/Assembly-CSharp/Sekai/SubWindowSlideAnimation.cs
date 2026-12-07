using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.SubWindow;
using UnityEngine;

namespace Sekai
{
	public class SubWindowSlideAnimation : SubWindowAnimationBase
	{
		[global::System.SerializableAttribute]
		private enum SlideType
		{
			WindowAll,
			ContentOnly
		}

		[global::UnityEngine.SerializeField]
		private SubWindowComponent subWindowComponent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 slideOffset;

		[global::UnityEngine.SerializeField]
		private SlideType slideType;

		private ScreenSlideInOut slideInOut;

		private global::UnityEngine.Vector2 SlideSize
		{
			get
			{
				float y;
				float num;
				switch (slideType)
				{
				case SlideType.WindowAll:
				{
					global::UnityEngine.Vector2 contentSize = subWindowComponent.WindowSize;
					float x2 = contentSize.x;
					y = contentSize.y;
					num = x2;
					break;
				}
				default:
					num = global::UnityEngine.Vector2.zero.x;
					y = global::UnityEngine.Vector2.zero.y;
					break;
				case SlideType.ContentOnly:
				{
					global::UnityEngine.Vector2 contentSize = subWindowComponent.ContentSize;
					float x = contentSize.x;
					y = contentSize.y;
					num = x;
					break;
				}
				}
				float x3 = slideOffset.x;
				float y2 = slideOffset.y;
				return new global::UnityEngine.Vector2
				{
					x = num + x3,
					y = y + y2
				};
			}
		}

		public override void InitializeAnimation()
		{
			slideInOut = this.subWindowComponent.gameObject.AddComponent<ScreenSlideInOut>();
			SubWindowComponent subWindowComponent = this.subWindowComponent;
			slideInOut.Setup(subWindowComponent.gameObject);
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OpenAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.SubWindow.WindowType getWindowType = subWindowComponent.GetWindowType;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			float y;
			float x;
			if (getWindowType != global::Sekai.SubWindow.WindowType.Left)
			{
				if (getWindowType != global::Sekai.SubWindow.WindowType.Right)
				{
					if (getWindowType != global::Sekai.SubWindow.WindowType.Bottom)
					{
						return;
					}
					global::UnityEngine.Vector2 slideSize = SlideSize;
					y = -slideSize.y;
					x = 0f;
					goto IL_012c;
				}
				x = SlideSize.x;
			}
			else
			{
				x = -SlideSize.x;
			}
			y = 0f;
			IL_012c:
			slideInOut.SetVector(new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			}, zero);
			await slideInOut.Play();
		}

		public override async global::Cysharp.Threading.Tasks.UniTask CloseAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			global::UnityEngine.Vector2 closeTarget = GetCloseTarget();
			slideInOut.SetVector(new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			}, new global::UnityEngine.Vector3
			{
				x = closeTarget.x,
				y = closeTarget.y
			});
			await slideInOut.Play();
		}

		public override void CloseImmediately()
		{
			global::UnityEngine.Transform transform = subWindowComponent.gameObject.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			if (!(rectTransform == null))
			{
				rectTransform.anchoredPosition = GetCloseTarget();
			}
		}

		private global::UnityEngine.Vector2 GetCloseTarget()
		{
			float x;
			float y;
			switch (subWindowComponent.GetWindowType)
			{
			case global::Sekai.SubWindow.WindowType.Left:
				x = -SlideSize.x;
				y = 0f;
				break;
			default:
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
				break;
			case global::Sekai.SubWindow.WindowType.Right:
				x = SlideSize.x;
				y = 0f;
				break;
			case global::Sekai.SubWindow.WindowType.Bottom:
			{
				global::UnityEngine.Vector2 slideSize = SlideSize;
				y = -slideSize.y;
				x = 0f;
				break;
			}
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public override void Complete()
		{
			if (!(slideInOut == null))
			{
				slideInOut.Complete();
			}
		}
	}
}
