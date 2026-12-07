using System;
using CP;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsLoadingCircle : global::UnityEngine.MonoBehaviour
	{
		public enum ColorType
		{
			Green,
			Gray,
			White,
			LightGray
		}

		[global::UnityEngine.SerializeField]
		private TweenScale[] circleTweens;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] circleImages;

		[global::UnityEngine.SerializeField]
		private ColorType colorType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		public TweenBase.BehaviourType TweenBehaviour
		{
			set
			{
				TweenScale[] array = circleTweens;
				int num = array.Length;
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2].Behaviour = value;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
		}

		public bool Enable
		{
			set
			{
				canvasGroup.alpha = ((!value) ? 0f : 1f);
			}
		}

		private void Start()
		{
			UpdateView();
		}

		private void OnValidate()
		{
			UpdateView();
		}

		private void UpdateView()
		{
			ColorType colorType = this.colorType;
			global::UnityEngine.Color color = PaletteUtility.GetColor(((uint)colorType > 3u) ? global::uPalette.Generated.ColorEntry.base_wh : (colorType switch
			{
				ColorType.Green => global::uPalette.Generated.ColorEntry.base_gn, 
				ColorType.Gray => global::uPalette.Generated.ColorEntry.base_dbl, 
				ColorType.White => global::uPalette.Generated.ColorEntry.base_wh, 
				_ => global::uPalette.Generated.ColorEntry.base_gr, 
			}));
			global::Sekai.UI.CustomImage[] array = circleImages;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.UI.CustomImage customImage = array[(nint)num];
				customImage.SpriteName = "bg_base_circle_h96_wh";
				customImage.color = color;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetReferenceTween(UIPartsLoadingCircle masterTween)
		{
			TweenScale[] array = circleTweens;
			TweenScale[] array2 = masterTween.circleTweens;
			int num = array.Length;
			if (num == array2.Length)
			{
				if (num < 1)
				{
					return;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					TweenScale tweenScale = array[(nint)num3];
					tweenScale.Behaviour = TweenBase.BehaviourType.Reference;
					tweenScale.ReferenceTween = masterTween.circleTweens[(nint)num3];
					array = circleTweens;
					num = array.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				object[] array3 = new object[2] { circleTweens.Length, null };
				object obj = masterTween.circleTweens.Length;
				if (obj != null)
				{
					array3[1] = obj;
					global::CP.LogUtility.LogError("Tweenの数が合わない. this.Length.{0} master.Length.{1}", array3);
				}
				else
				{
					array3[1] = obj;
					global::CP.LogUtility.LogError("Tweenの数が合わない. this.Length.{0} master.Length.{1}", array3);
				}
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
