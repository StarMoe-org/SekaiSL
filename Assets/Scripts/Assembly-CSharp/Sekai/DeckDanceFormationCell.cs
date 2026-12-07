using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckDanceFormationCell : global::UnityEngine.MonoBehaviour
	{
		private readonly global::UnityEngine.Vector2[][] formationPointPositions;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject joinDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject notJoinDisplay;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage formationPointImage1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage formationPointImage2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage formationPointImage3;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage formationPointImage4;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage formationPointImage5;

		public void SetDancerCount(int dancerCount)
		{
			formationPointImage1.gameObject.SetActive(dancerCount > 0);
			formationPointImage2.gameObject.SetActive(dancerCount > 1);
			formationPointImage3.gameObject.SetActive(dancerCount > 2);
			formationPointImage4.gameObject.SetActive(dancerCount > 3);
			formationPointImage5.gameObject.SetActive(dancerCount > 4);
			if ((uint)(dancerCount + -1) > 4u)
			{
				return;
			}
			global::UnityEngine.RectTransform rectTransform;
			float y;
			float x;
			switch (dancerCount + -1)
			{
			case 4:
			{
				formationPointImage1.rectTransform.anchoredPosition = formationPointPositions[4][0];
				global::UnityEngine.RectTransform rectTransform2 = formationPointImage2.rectTransform;
				global::UnityEngine.Vector2[] array3 = formationPointPositions[4];
				int num = array3.Length;
				rectTransform2.anchoredPosition = array3[1];
				global::UnityEngine.RectTransform rectTransform3 = formationPointImage3.rectTransform;
				global::UnityEngine.Vector2[] array4 = formationPointPositions[4];
				int num2 = array4.Length;
				rectTransform3.anchoredPosition = array4[2];
				global::UnityEngine.RectTransform rectTransform4 = formationPointImage4.rectTransform;
				global::UnityEngine.Vector2[] array5 = formationPointPositions[4];
				int num3 = array5.Length;
				rectTransform4.anchoredPosition = array5[3];
				rectTransform = formationPointImage5.rectTransform;
				global::UnityEngine.Vector2[] array6 = formationPointPositions[4];
				if (4u >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (rectTransform is null)
				{
					throw new global::System.NullReferenceException();
				}
				y = array6[4].y;
				x = array6[4].x;
				break;
			}
			case 3:
			{
				formationPointImage1.rectTransform.anchoredPosition = formationPointPositions[3][0];
				global::UnityEngine.RectTransform rectTransform6 = formationPointImage2.rectTransform;
				global::UnityEngine.Vector2[] array9 = formationPointPositions[3];
				int num5 = array9.Length;
				rectTransform6.anchoredPosition = array9[1];
				global::UnityEngine.RectTransform rectTransform7 = formationPointImage3.rectTransform;
				global::UnityEngine.Vector2[] array10 = formationPointPositions[3];
				int num6 = array10.Length;
				rectTransform7.anchoredPosition = array10[2];
				rectTransform = formationPointImage4.rectTransform;
				global::UnityEngine.Vector2[] array11 = formationPointPositions[3];
				if (3u >= (uint)array11.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (rectTransform is null)
				{
					throw new global::System.NullReferenceException();
				}
				y = array11[3].y;
				x = array11[3].x;
				break;
			}
			case 2:
			{
				formationPointImage1.rectTransform.anchoredPosition = formationPointPositions[2][0];
				global::UnityEngine.RectTransform rectTransform5 = formationPointImage2.rectTransform;
				global::UnityEngine.Vector2[] array7 = formationPointPositions[2];
				int num4 = array7.Length;
				rectTransform5.anchoredPosition = array7[1];
				rectTransform = formationPointImage3.rectTransform;
				global::UnityEngine.Vector2[] array8 = formationPointPositions[2];
				if (2u >= (uint)array8.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (rectTransform is null)
				{
					throw new global::System.NullReferenceException();
				}
				y = array8[2].y;
				x = array8[2].x;
				break;
			}
			case 1:
			{
				formationPointImage1.rectTransform.anchoredPosition = formationPointPositions[1][0];
				rectTransform = formationPointImage2.rectTransform;
				global::UnityEngine.Vector2[] array2 = formationPointPositions[1];
				if (1u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (rectTransform is null)
				{
					throw new global::System.NullReferenceException();
				}
				y = array2[1].y;
				x = array2[1].x;
				break;
			}
			default:
			{
				rectTransform = formationPointImage1.rectTransform;
				global::UnityEngine.Vector2[] array = formationPointPositions[0];
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (rectTransform is null)
				{
					throw new global::System.NullReferenceException();
				}
				y = array[0].y;
				x = array[0].x;
				break;
			}
			}
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public void SetJoin(bool isJoin)
		{
			joinDisplay.SetActive(isJoin);
			notJoinDisplay.SetActive(!isJoin);
		}

		public void SetFormationPoint(int pointIndex)
		{
			global::Sekai.UI.CustomImage customImage = formationPointImage1;
			global::UnityEngine.Color cOLOR_PINK = ColorUtility.COLOR_PINK;
			global::UnityEngine.Color cOLOR_NAVY = ColorUtility.COLOR_NAVY;
			customImage.color = ((pointIndex != 0) ? cOLOR_NAVY : cOLOR_PINK);
			global::Sekai.UI.CustomImage customImage2 = formationPointImage2;
			global::UnityEngine.Color cOLOR_PINK2 = ColorUtility.COLOR_PINK;
			global::UnityEngine.Color cOLOR_NAVY2 = ColorUtility.COLOR_NAVY;
			customImage2.color = ((pointIndex != 1) ? cOLOR_NAVY2 : cOLOR_PINK2);
			global::Sekai.UI.CustomImage customImage3 = formationPointImage3;
			global::UnityEngine.Color cOLOR_PINK3 = ColorUtility.COLOR_PINK;
			global::UnityEngine.Color cOLOR_NAVY3 = ColorUtility.COLOR_NAVY;
			customImage3.color = ((pointIndex != 2) ? cOLOR_NAVY3 : cOLOR_PINK3);
			global::Sekai.UI.CustomImage customImage4 = formationPointImage4;
			global::UnityEngine.Color cOLOR_PINK4 = ColorUtility.COLOR_PINK;
			global::UnityEngine.Color cOLOR_NAVY4 = ColorUtility.COLOR_NAVY;
			customImage4.color = ((pointIndex != 3) ? cOLOR_NAVY4 : cOLOR_PINK4);
			global::Sekai.UI.CustomImage customImage5 = formationPointImage5;
			global::UnityEngine.Color cOLOR_PINK5 = ColorUtility.COLOR_PINK;
			global::UnityEngine.Color cOLOR_NAVY5 = ColorUtility.COLOR_NAVY;
			customImage5.color = ((pointIndex != 4) ? cOLOR_NAVY5 : cOLOR_PINK5);
		}

		public DeckDanceFormationCell()
		{
			global::UnityEngine.Vector2[][] array = new global::UnityEngine.Vector2[5][]
			{
				new global::UnityEngine.Vector2[1] { global::UnityEngine.Vector2.zero },
				null,
				null,
				null,
				null
			};
			global::UnityEngine.Vector2[] array2 = new global::UnityEngine.Vector2[2];
			int num = array2.Length;
			array2[0] = new global::UnityEngine.Vector2
			{
				x = -18f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[1] = new global::UnityEngine.Vector2
			{
				x = 18f
			};
			array[1] = array2;
			global::UnityEngine.Vector2[] array3 = new global::UnityEngine.Vector2[3];
			int num2 = array3.Length;
			array3[0] = new global::UnityEngine.Vector2
			{
				y = -8f
			};
			if (num2 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[1] = new global::UnityEngine.Vector2
			{
				x = -28f,
				y = 8f
			};
			array3[2] = new global::UnityEngine.Vector2
			{
				x = 28f,
				y = 8f
			};
			array[2] = array3;
			global::UnityEngine.Vector2[] array4 = new global::UnityEngine.Vector2[4];
			int num3 = array4.Length;
			array4[0] = new global::UnityEngine.Vector2
			{
				x = -16f,
				y = -9f
			};
			if (num3 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array4[1] = new global::UnityEngine.Vector2
			{
				x = 16f,
				y = -9f
			};
			array4[2] = new global::UnityEngine.Vector2
			{
				x = -42f,
				y = 9f
			};
			if (num3 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array4[3] = new global::UnityEngine.Vector2
			{
				x = 42f,
				y = 9f
			};
			array[3] = array4;
			global::UnityEngine.Vector2[] array5 = new global::UnityEngine.Vector2[5];
			int num4 = array5.Length;
			array5[0] = new global::UnityEngine.Vector2
			{
				y = -17f
			};
			if (num4 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[1] = new global::UnityEngine.Vector2
			{
				x = -26f,
				y = -1f
			};
			array5[2] = new global::UnityEngine.Vector2
			{
				x = 26f,
				y = -1f
			};
			if (num4 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[3] = new global::UnityEngine.Vector2
			{
				x = -57f,
				y = 17f
			};
			array5[4] = new global::UnityEngine.Vector2
			{
				x = 57f,
				y = 17f
			};
			array[4] = array5;
			formationPointPositions = array;
		}
	}
}
