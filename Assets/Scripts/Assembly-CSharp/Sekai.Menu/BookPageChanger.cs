using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using CP.Attribute;
using Sekai.UI;
using Sekai.UI.Book;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Menu
{
	public class BookPageChanger : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.Book.BookView bookView;

		[global::CP.Attribute.EnumFlagsAttribute]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.PageChanger.ChangeMode changeMode = global::Sekai.UI.PageChanger.ChangeMode.AutoInterval | global::Sekai.UI.PageChanger.ChangeMode.Swipe;

		[global::UnityEngine.SerializeField]
		private bool useScreenDpi;

		[global::UnityEngine.SerializeField]
		private float movementRatio = 0.015f;

		[global::UnityEngine.SerializeField]
		private float snapPower = 50f;

		private float autoIntervalCnt;

		private bool isPause;

		private float currentDragPos;

		private float prevDragPos;

		private int prevDragPageIndex;

		private bool enableDrag;

		public global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> inputLogs = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>>();

		private global::UnityEngine.RectTransform bookViewParent;

		private global::UnityEngine.Vector2 imageSize;

		private bool isHalf;

		private bool addBefore;

		private bool isIgnoreInput;

		private const int CanPageMoveCount = 1;

		public global::System.Action<global::Sekai.UI.Book.BookView, float> OnSetCurrentPage { get; set; }

		public global::System.Action<float> OnChangePageCell { get; set; }

		public global::System.Action OnClick { get; set; }

		public int ViewCount => bookView.ViewCount;

		public int CurrentPage
		{
			get
			{
				double num = global::System.Math.Round(bookView.CurrentPageIndex, 0, global::System.MidpointRounding.AwayFromZero);
				int result;
				if (num == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num2 = num;
					result = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public float CurrentPosition => bookView.CurrentPosition;

		public void Setup(PamphletBuildData buildData)
		{
			Setup(buildData.ImageList, buildData.IsHalf, buildData.IsCanClose, buildData.DefaultPage);
		}

		public void Setup(global::System.Collections.Generic.List<global::UnityEngine.Texture> textures, bool isHalf = false, bool isCanClose = true, int defaultPage = 0)
		{
			global::Sekai.UI.Book.BookView bookView = this.bookView;
			this.isHalf = isHalf;
			bookViewParent = bookView.transform.parent.GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.RectTransform rectTransform = bookViewParent;
			global::Sekai.UI.Book.BookView bookView2 = this.bookView;
			global::UnityEngine.Rect rect = rectTransform.rect;
			bookView2.Setup(textures, isHalf, isCanClose, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			int count = textures.Count;
			gameObject.SetActive(count != 0);
			if (count != 0)
			{
				int width = textures[0].width;
				int height = textures[0].height;
				imageSize = new global::UnityEngine.Vector2
				{
					x = width,
					y = height
				};
				SetPage(defaultPage);
			}
		}

		private void SetPage(int pageIndex)
		{
			bookViewParent.anchoredPosition = default;
			if ((byte)(sbyte)((byte)changeMode & (byte)1) != (byte)0)
			{
				autoIntervalCnt = 0f;
				isPause = false;
			}
			bookView.OnPageChanged = () =>
			{
				global::CP.SystemUtility.SafeCallback(OnChangePageCell, bookView.CurrentPageIndex);
			};
			bookView.CurrentPageIndex = pageIndex;
		}

		private void InitByMode()
		{
			if ((byte)(sbyte)((byte)changeMode & (byte)1) != (byte)0)
			{
				autoIntervalCnt = 0f;
				isPause = false;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Next()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_GAUGE_SLIDER_UP");
			global::Sekai.UI.Book.BookView bookView = this.bookView;
			bool flag = isHalf;
			float currentPageIndex = bookView.CurrentPageIndex;
			float pageAnim;
			if (!(currentPageIndex + (flag ? (-1f) : 1f) >= 0f))
			{
				if ((((double)(currentPageIndex + (flag ? (-1f) : 1f)) != global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f))) ? ((double)(currentPageIndex + (flag ? (-1f) : 1f)) - global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f))) : (((double)(currentPageIndex + (flag ? (-1f) : 1f)) == 0.0) ? ((double)(currentPageIndex + (flag ? (-1f) : 1f))) : ((!((double)(currentPageIndex + (flag ? (-1f) : 1f)) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					float num = -1f;
					double num2 = global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f));
					pageAnim = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f)) + num) : ((float)global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f))));
				}
				else
				{
					pageAnim = (float)global::System.Math.Ceiling(currentPageIndex + (flag ? (-1f) : 1f) + -0.5f);
				}
			}
			else if ((((double)(currentPageIndex + (flag ? (-1f) : 1f)) != global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f))) ? ((double)(currentPageIndex + (flag ? (-1f) : 1f)) - global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f))) : (((double)(currentPageIndex + (flag ? (-1f) : 1f)) == 0.0) ? ((double)(currentPageIndex + (flag ? (-1f) : 1f))) : ((!((double)(currentPageIndex + (flag ? (-1f) : 1f)) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				float num = 1f;
				double num3 = global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f));
				pageAnim = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f)) + num) : ((float)global::System.Math.Truncate(currentPageIndex + (flag ? (-1f) : 1f))));
			}
			else
			{
				pageAnim = (float)global::System.Math.Floor(currentPageIndex + (flag ? (-1f) : 1f) + 0.5f);
			}
			bookView.SetPageAnim(pageAnim);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Prev()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_GAUGE_SLIDER_DOWN");
			global::Sekai.UI.Book.BookView bookView = this.bookView;
			bool flag = isHalf;
			float currentPageIndex = bookView.CurrentPageIndex;
			float pageAnim;
			if (!(currentPageIndex + (flag ? 1f : (-1f)) >= 0f))
			{
				if ((((double)(currentPageIndex + (flag ? 1f : (-1f))) != global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)))) ? ((double)(currentPageIndex + (flag ? 1f : (-1f))) - global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)))) : (((double)(currentPageIndex + (flag ? 1f : (-1f))) == 0.0) ? ((double)(currentPageIndex + (flag ? 1f : (-1f)))) : ((!((double)(currentPageIndex + (flag ? 1f : (-1f))) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					float num = -1f;
					double num2 = global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)));
					pageAnim = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f))) + num) : ((float)global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)))));
				}
				else
				{
					pageAnim = (float)global::System.Math.Ceiling(currentPageIndex + (flag ? 1f : (-1f)) + -0.5f);
				}
			}
			else if ((((double)(currentPageIndex + (flag ? 1f : (-1f))) != global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)))) ? ((double)(currentPageIndex + (flag ? 1f : (-1f))) - global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)))) : (((double)(currentPageIndex + (flag ? 1f : (-1f))) == 0.0) ? ((double)(currentPageIndex + (flag ? 1f : (-1f)))) : ((!((double)(currentPageIndex + (flag ? 1f : (-1f))) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				float num = 1f;
				double num3 = global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)));
				pageAnim = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f))) + num) : ((float)global::System.Math.Truncate(currentPageIndex + (flag ? 1f : (-1f)))));
			}
			else
			{
				pageAnim = (float)global::System.Math.Floor(currentPageIndex + (flag ? 1f : (-1f)) + 0.5f);
			}
			bookView.SetPageAnim(pageAnim);
		}

		private void InitAutoInterval()
		{
			autoIntervalCnt = 0f;
			isPause = false;
		}

		private void OnInputAction(global::UnityEngine.EventSystems.PointerEventData eventData, bool isInputEnd)
		{
			bool flag = useScreenDpi;
			global::UnityEngine.Vector2 vector = CalcMoveValue(eventData, isInputEnd);
			float y;
			float x2;
			if (!flag)
			{
				float x = vector.x;
				y = vector.y;
				x2 = x;
			}
			else
			{
				float num = movementRatio;
				float dpi = global::UnityEngine.Screen.dpi;
				float num2 = vector.x * num * dpi / 2.54f;
				y = vector.y * num * dpi / 2.54f;
				x2 = num2;
			}
			OnMove(new global::UnityEngine.Vector2
			{
				x = x2,
				y = y
			});
		}

		private global::UnityEngine.Vector2 CalcMoveValue(global::UnityEngine.EventSystems.PointerEventData eventData, bool isInputEnd)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> list = inputLogs;
			int num = 0;
			float y2;
			float x2;
			while (true)
			{
				if (num < list.Count)
				{
					global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2> item = list[num];
					if (item.Key != eventData)
					{
						list = inputLogs;
						num++;
						continue;
					}
					global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> list2 = inputLogs;
					float x = eventData.position.x;
					float y = eventData.position.y;
					bool flag = list2.Remove(item);
					if (isInputEnd)
					{
						float num2 = item.Value.x - x;
						y2 = item.Value.y - y;
						x2 = num2;
						break;
					}
					global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> list3 = inputLogs;
					global::UnityEngine.Vector2 position = eventData.position;
					global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2> keyValuePair = default;
					list3.Add(new global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>(eventData, position));
					float num3 = item.Value.x - x;
					y2 = item.Value.y - y;
					x2 = num3;
					break;
				}
				if (!isInputEnd)
				{
					global::UnityEngine.Vector2 position2 = eventData.position;
					global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2> keyValuePair2 = default;
					list.Add(new global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>(eventData, position2));
				}
				x2 = global::UnityEngine.Vector2.zero.x;
				y2 = global::UnityEngine.Vector2.zero.y;
				break;
			}
			return new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			};
		}

		private void OnMove(global::UnityEngine.Vector2 move)
		{
			float x = global::UnityEngine.Vector2.zero.x;
			if (move.x == x)
			{
				float y = global::UnityEngine.Vector2.zero.y;
				if (move.y == y)
				{
					return;
				}
			}
			if (bookViewParent.localScale.x < 1.05f)
			{
				if (inputLogs.Count != 1)
				{
					global::UnityEngine.RectTransform rectTransform = bookViewParent;
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x - move.x,
						y = anchoredPosition.y - move.y
					};
				}
				else
				{
					global::Sekai.UI.Book.BookView bookView = this.bookView;
					bool flag = isHalf;
					int width = global::UnityEngine.Screen.width;
					bookView.AddCurrentPageIndex((flag ? (-move.x) : move.x) / (float)width);
				}
			}
			else
			{
				global::UnityEngine.RectTransform rectTransform = bookViewParent;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x - move.x,
					y = anchoredPosition.y - move.y
				};
			}
			global::UnityEngine.Vector3 localScale = bookViewParent.localScale;
			float x2 = imageSize.x;
			global::UnityEngine.RectTransform rectTransform2 = bookViewParent;
			float x3;
			float y2;
			if (x2 * (localScale.x + -1f) * 0.5f < 0f)
			{
				x3 = global::UnityEngine.Vector2.zero.x;
				y2 = global::UnityEngine.Vector2.zero.y;
			}
			else
			{
				if (global::System.Math.Abs(rectTransform2.anchoredPosition.x) > x2 * (localScale.x + -1f) * 0.5f)
				{
					global::UnityEngine.Vector2 anchoredPosition2 = bookViewParent.anchoredPosition;
					global::UnityEngine.RectTransform rectTransform3 = bookViewParent;
					global::UnityEngine.Vector2 anchoredPosition3 = rectTransform3.anchoredPosition;
					rectTransform3.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = ((!(anchoredPosition2.x > 0f)) ? (-(x2 * (localScale.x + -1f) * 0.5f)) : (x2 * (localScale.x + -1f) * 0.5f)),
						y = anchoredPosition3.y
					};
				}
				global::UnityEngine.Vector3 localScale2 = bookViewParent.localScale;
				global::UnityEngine.RectTransform rectTransform4 = bookViewParent;
				float y3 = imageSize.y;
				if (!(global::System.Math.Abs(rectTransform4.anchoredPosition.y) > y3 * (localScale2.y + -1f) * 0.5f))
				{
					return;
				}
				global::UnityEngine.Vector2 anchoredPosition4 = bookViewParent.anchoredPosition;
				rectTransform2 = bookViewParent;
				global::UnityEngine.Vector2 anchoredPosition5 = rectTransform2.anchoredPosition;
				if (anchoredPosition4.y > 0f)
				{
					float x4 = anchoredPosition5.x;
					y2 = y3 * (localScale2.y + -1f) * 0.5f;
					x3 = x4;
				}
				else
				{
					float x5 = anchoredPosition5.x;
					y2 = -(y3 * (localScale2.y + -1f) * 0.5f);
					x3 = x5;
				}
			}
			rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x3,
				y = y2
			};
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			float x = eventData.pressPosition.x;
			float y = eventData.pressPosition.y;
			float x2 = eventData.position.x;
			float y2 = eventData.position.y;
			int pixelDragThreshold = global::UnityEngine.EventSystems.EventSystem.current.pixelDragThreshold;
			if (!((float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y - y2) * (y - y2) + 0f) > (float)pixelDragThreshold))
			{
				OnClick?.Invoke();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!isIgnoreInput)
			{
				OnInputAction(eventData, isInputEnd: false);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!isIgnoreInput)
			{
				OnInputAction(eventData, isInputEnd: false);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			bool flag = isHalf;
			global::UnityEngine.Vector2 vector = CalcMoveValue(eventData, isInputEnd: true);
			int width = global::UnityEngine.Screen.width;
			float num = snapPower;
			float num2;
			if (!useScreenDpi)
			{
				num2 = num * ((flag ? (-vector.x) : vector.x) / (float)width);
			}
			else
			{
				float dpi = global::UnityEngine.Screen.dpi;
				num2 = num * ((flag ? (-vector.x) : vector.x) / (float)width) * (dpi / 2.54f);
			}
			if (bookViewParent.localScale.x > 1.05f)
			{
				return;
			}
			if (num2 < -0.5f)
			{
				num2 = -0.5f;
			}
			else if (num2 > 0.5f)
			{
				num2 = 0.5f;
			}
			global::Sekai.UI.Book.BookView bookView = this.bookView;
			float currentPageIndex = bookView.CurrentPageIndex;
			float pageAnim;
			if (!(num2 + currentPageIndex >= 0f))
			{
				if ((((double)(num2 + currentPageIndex) != global::System.Math.Truncate(num2 + currentPageIndex)) ? ((double)(num2 + currentPageIndex) - global::System.Math.Truncate(num2 + currentPageIndex)) : (((double)(num2 + currentPageIndex) == 0.0) ? ((double)(num2 + currentPageIndex)) : ((!((double)(num2 + currentPageIndex) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					float num3 = -1f;
					double num4 = global::System.Math.Truncate(num2 + currentPageIndex);
					pageAnim = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(num2 + currentPageIndex) + num3) : ((float)global::System.Math.Truncate(num2 + currentPageIndex)));
				}
				else
				{
					pageAnim = (float)global::System.Math.Ceiling(num2 + currentPageIndex + -0.5f);
				}
			}
			else if ((((double)(num2 + currentPageIndex) != global::System.Math.Truncate(num2 + currentPageIndex)) ? ((double)(num2 + currentPageIndex) - global::System.Math.Truncate(num2 + currentPageIndex)) : (((double)(num2 + currentPageIndex) == 0.0) ? ((double)(num2 + currentPageIndex)) : ((!((double)(num2 + currentPageIndex) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				float num3 = 1f;
				double num5 = global::System.Math.Truncate(num2 + currentPageIndex);
				pageAnim = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(num2 + currentPageIndex) + num3) : ((float)global::System.Math.Truncate(num2 + currentPageIndex)));
			}
			else
			{
				pageAnim = (float)global::System.Math.Floor(num2 + currentPageIndex + 0.5f);
			}
			bookView.SetPageAnim(pageAnim);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPinchScale(global::Sekai.PointerGestureData data)
		{
			if (data.NormalizeDeltaScale == 0f)
			{
				return;
			}
			global::UnityEngine.RectTransform rectTransform = bookViewParent;
			global::UnityEngine.Vector3 localScale = rectTransform.localScale;
			float deltaScale = data.DeltaScale;
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = localScale.x + deltaScale * 0.001f,
				y = localScale.y + deltaScale * 0.001f,
				z = localScale.z + 0f
			};
			float pamphletPinchOutMinScale = global::Sekai.ClientConfig.Inventory.PamphletPinchOutMinScale;
			global::UnityEngine.Vector3 localScale2 = bookViewParent.localScale;
			global::UnityEngine.RectTransform rectTransform2 = bookViewParent;
			float x;
			float y;
			if (pamphletPinchOutMinScale > localScale2.x)
			{
				x = global::Sekai.ClientConfig.Inventory.PamphletPinchOutMinScale;
				y = global::Sekai.ClientConfig.Inventory.PamphletPinchOutMinScale;
			}
			else
			{
				global::UnityEngine.Vector3 localScale3 = rectTransform2.localScale;
				float pamphletPinchOutMaxScale = global::Sekai.ClientConfig.Inventory.PamphletPinchOutMaxScale;
				if (!(localScale3.x > pamphletPinchOutMaxScale))
				{
					return;
				}
				rectTransform2 = bookViewParent;
				x = global::Sekai.ClientConfig.Inventory.PamphletPinchOutMaxScale;
				y = global::Sekai.ClientConfig.Inventory.PamphletPinchOutMaxScale;
			}
			rectTransform2.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = 1f
			};
		}

		public void SetPageAnim(float value)
		{
			bookView.SetPageAnim(value);
		}

		public void Release()
		{
			bookView.Release();
		}
	}
}
