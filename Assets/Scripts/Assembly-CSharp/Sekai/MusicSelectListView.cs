using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public sealed class MusicSelectListView : global::Sekai.UI.RepeatListVew
	{
		private enum SelectMode
		{
			None,
			Drag,
			Click
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CExecuteShuffleAsync_003Ed__47<T> : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public T listViewItem;

			public MusicSelectListView _003C_003E4__this;

			public float power;

			public global::System.Threading.CancellationToken ct;

			internal MusicViewDataBase _003CtargetItem_003E5__2;

			internal float _003CtimeoutForSafety_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				try
				{
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = default;
					int num = _003C_003E1__state;
					MusicSelectListView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
					bool flag;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
						goto IL_042c;
					}
					if (num == 1)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
					}
					else
					{
						T val = listViewItem;
						if (val != null)
						{
							_003CtargetItem_003E5__2 = ((val is MusicViewDataBase) ? ((val as MusicViewDataBase) as MusicViewDataBase) : null);
							if (val is MusicViewDataBase)
							{
								MusicViewDataBase musicViewDataBase = (val as MusicViewDataBase) as MusicViewDataBase;
							}
						}
						else
						{
							_003CtargetItem_003E5__2 = null;
						}
						if (_003CtargetItem_003E5__2 != null)
						{
							if (CS_0024_003C_003E8__locals7.IsVertical())
							{
								global::Sekai.UI.CustomScrollRect scrollRect = CS_0024_003C_003E8__locals7.scrollRect;
								float y = power;
								scrollRect.velocity = new global::UnityEngine.Vector2
								{
									y = y
								};
								global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => CS_0024_003C_003E8__locals7.scrollRect.velocity.y > ClientConfig.SoloLive.ShuffleStopSpeed, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
								awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									flag = (uint)num >> 31 != 0;
									goto IL_042c;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							global::CP.LogUtility.LogError("対応していないスクロール方向です。");
						}
						else
						{
							global::CP.LogUtility.LogError(string.Format("{0}は{1}にキャストできません", listViewItem, "MusicViewDataBase"));
						}
						goto end_IL_0006;
					}
					IL_078d:
					awaiter.GetResult();
					if (!ct.IsCancellationRequested)
					{
						global::Sekai.UI.CustomScrollRect scrollRect2 = CS_0024_003C_003E8__locals7.scrollRect;
						float shuffleStopSpeed = ClientConfig.SoloLive.ShuffleStopSpeed;
						scrollRect2.velocity = new global::UnityEngine.Vector2
						{
							y = shuffleStopSpeed
						};
						goto IL_0460;
					}
					goto end_IL_0006;
					IL_042c:
					awaiter.GetResult();
					_003CtimeoutForSafety_003E5__3 = ClientConfig.SoloLive.ShuffleTimeout;
					IL_0460:
					while (_003CtimeoutForSafety_003E5__3 >= 0f && !ct.IsCancellationRequested)
					{
						_003CtimeoutForSafety_003E5__3 -= global::UnityEngine.Time.deltaTime;
						CS_0024_003C_003E8__locals7.RepeatPosition();
						global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem>.Enumerator enumerator = CS_0024_003C_003E8__locals7.listViewItems.GetEnumerator();
						MusicSelectListCell musicSelectListCell;
						try
						{
							while (true)
							{
								if (!enumerator.MoveNext())
								{
									musicSelectListCell = null;
									break;
								}
								global::Sekai.UI.ListViewItem current = enumerator.Current;
								if (current is not null && current is MusicSelectListCell)
								{
									musicSelectListCell = current as MusicSelectListCell;
									MusicViewDataBase viewData = musicSelectListCell.ViewData;
									MusicViewDataBase musicViewDataBase2 = _003CtargetItem_003E5__2;
									if (musicViewDataBase2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (viewData.SelectedId == musicViewDataBase2.SelectedId)
									{
										break;
									}
								}
							}
						}
						finally
						{
							if (flag)
							{
								enumerator.Dispose();
							}
						}
						if (!(musicSelectListCell == null))
						{
							CS_0024_003C_003E8__locals7.OnClickSelectedCell(musicSelectListCell);
							continue;
						}
						global::Cysharp.Threading.Tasks.UniTask task2 = global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
						awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
						if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							goto IL_078d;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003CtargetItem_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CtargetItem_003E5__2 = null;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private const float HIGHLIGHT_TWEEN_DELAY_SEC = 0f;

		private const float HIGHLIGHT_TWEEN_SEC = 0.1f;

		[global::UnityEngine.SerializeField]
		private float snapSelectedCellSpd = 2000f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material cellFadeAlphaMaterial;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material cellCoverFadeAlphaMaterial;

		[global::UnityEngine.SerializeField]
		private float cellFadeAlphaHeight;

		[global::UnityEngine.SerializeField]
		private float cellCoverFadeAlphaHeight;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup listCanvasGroup;

		private MusicSelectListCell highlightListViewItem;

		private MusicSelectListCell highlightUpperListViewItem;

		private int clickSelectedCellIndex;

		private SelectMode selectMode;

		private bool isSkipedHighlightTween;

		private bool isHighlightTween;

		private int centerDataIndex;

		private int _contentCenterIndex;

		public global::System.Action<global::Sekai.UI.ListViewItem> OnChangeCenterCell { get; set; }

		public global::System.Action OnListMovedCenterUnchanged { get; set; }

		public void SetUserInteractable(bool isInteractable)
		{
			listCanvasGroup.interactable = isInteractable;
			listCanvasGroup.blocksRaycasts = isInteractable;
		}

		private void Awake()
		{
		}

		protected override void Initialize()
		{
			base.Initialize();
			float x = ScreenManager.Instance.ContentSize.x;
			ScreenManager instance = ScreenManager.Instance;
			global::UnityEngine.RectTransform viewport = scrollRect.viewport;
			float y = instance.ContentSize.y;
			global::UnityEngine.Rect rect = viewport.rect;
			float y2 = ScreenManager.Instance.ContentSize.y;
			float num = cellFadeAlphaHeight;
			float y3 = ScreenManager.Instance.ContentSize.y;
			global::UnityEngine.Material material = cellFadeAlphaMaterial;
			float z = global::UnityEngine.Vector4.zero.z;
			float w = global::UnityEngine.Vector4.zero.w;
			material.SetVector(ShaderPropertyID.BORDER_ID, new global::UnityEngine.Vector4
			{
				x = (rect.height + rect.y) / y2 + 0.5f,
				y = (rect.height + rect.y) / y2 - num / y3 + 0.5f,
				z = z,
				w = w
			});
			cellFadeAlphaMaterial.SetVector(ShaderPropertyID.CONTENT_SIZE_ID, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			float num2 = cellCoverFadeAlphaHeight;
			float y4 = ScreenManager.Instance.ContentSize.y;
			global::UnityEngine.Material material2 = cellCoverFadeAlphaMaterial;
			int bORDER_ID = ShaderPropertyID.BORDER_ID;
			float z2 = global::UnityEngine.Vector4.zero.z;
			float w2 = global::UnityEngine.Vector4.zero.w;
			material2.SetVector(bORDER_ID, new global::UnityEngine.Vector4
			{
				x = (rect.height + rect.y) / y2 + 1f,
				y = (rect.height + rect.y) / y2 - num2 / y4 + 0.5f,
				z = z2,
				w = w2
			});
			cellCoverFadeAlphaMaterial.SetVector(ShaderPropertyID.CONTENT_SIZE_ID, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
		}

		private void CheckChangedCenterCell()
		{
			int contentCenterIndex = GetContentCenterIndex();
			int num = global::CP.MathUtility.Wrap(contentCenterIndex, 0, dataNum);
			if (num == centerDataIndex)
			{
				if (_contentCenterIndex != contentCenterIndex)
				{
					global::System.Action action = OnListMovedCenterUnchanged;
					_contentCenterIndex = contentCenterIndex;
					global::CP.SystemUtility.SafeCallback(action);
				}
				return;
			}
			centerDataIndex = num;
			_contentCenterIndex = contentCenterIndex;
			global::Sekai.UI.ListViewItem listViewItem = listViewItems.Find((global::Sekai.UI.ListViewItem t) => t.CurrentIndex == centerDataIndex);
			if (listViewItem == null)
			{
				object[] array = new object[2] { centerDataIndex, null };
				object obj = listViewItems.Count;
				if (obj != null)
				{
					array[1] = obj;
					global::CP.LogUtility.LogError("中央のセルが取得できない. centerDataIndex.{0} cell.Count.{1}", array);
				}
				else
				{
					array[1] = obj;
					global::CP.LogUtility.LogError("中央のセルが取得できない. centerDataIndex.{0} cell.Count.{1}", array);
				}
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(OnChangeCenterCell, listViewItem);
			}
		}

		protected override void ExecuteSnapStartAction()
		{
			base.ExecuteSnapStartAction();
			if (!isSkipedHighlightTween)
			{
				StartHighlightListViewItem((selectMode != SelectMode.Click) ? GetContentCenterIndex(currectSnapPosOffset) : clickSelectedCellIndex, skipTween: false, init: false);
			}
		}

		protected override void ExecuteSnapEndAction()
		{
			base.ExecuteSnapEndAction();
			if (selectMode == SelectMode.Drag)
			{
				RefreshListViewItemAll();
			}
			selectMode = SelectMode.None;
		}

		private void StartHighlightListViewItem(int targetDataIndex, bool skipTween, bool init = true)
		{
			isHighlightTween = true;
			InitHighlightListViewItem();
			string highlightListViewItemTweenId = GetHighlightListViewItemTweenId();
			int num = global::DG.Tweening.DOTween.Kill(highlightListViewItemTweenId);
			int listViewIndex = GetListViewIndex(targetDataIndex);
			global::Sekai.UI.ListViewItem listViewItem = listViewItems[listViewIndex];
			MusicSelectListCell targetListViewItem;
			if (listViewItem is not null)
			{
				targetListViewItem = listViewItem as MusicSelectListCell;
				if (listViewItem is MusicSelectListCell)
				{
					MusicSelectListCell musicSelectListCell = listViewItem as MusicSelectListCell;
				}
			}
			else
			{
				targetListViewItem = null;
			}
			if (targetListViewItem == null)
			{
				global::CP.LogUtility.LogError("リストビューアイテムがMusicSelectSingleListCellクラスでない");
				isHighlightTween = false;
				return;
			}
			global::UnityEngine.Transform transform = targetListViewItem.transform;
			global::UnityEngine.RectTransform targetListViewItemRect;
			if (transform is not null)
			{
				targetListViewItemRect = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				targetListViewItemRect = null;
			}
			MusicSelectListCell musicSelectListCell2 = targetListViewItem;
			float sizeX = musicSelectListCell2.SizeX;
			float sizeY = musicSelectListCell2.SizeY;
			global::UnityEngine.Vector2 initSizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeX,
				y = sizeY
			};
			global::UnityEngine.RectTransform rectTransform2 = targetListViewItemRect;
			float highlightSizeX = musicSelectListCell2.HighlightSizeX;
			float highlightSizeY = musicSelectListCell2.HighlightSizeY;
			global::UnityEngine.Vector2 initAnchoredPos = rectTransform2.anchoredPosition;
			int listViewIndex2 = GetListViewIndex(targetDataIndex + -1);
			global::Sekai.UI.ListViewItem listViewItem2 = listViewItems[listViewIndex2];
			MusicSelectListCell targetUpperListViewItem;
			if (listViewItem2 is not null)
			{
				targetUpperListViewItem = listViewItem2 as MusicSelectListCell;
				if (listViewItem2 is MusicSelectListCell)
				{
					MusicSelectListCell musicSelectListCell3 = listViewItem2 as MusicSelectListCell;
				}
			}
			else
			{
				targetUpperListViewItem = null;
			}
			if (skipTween)
			{
				UpdateHighlightTween(new global::UnityEngine.Vector2
				{
					x = highlightSizeX,
					y = highlightSizeY
				}, targetListViewItem, targetListViewItemRect, initSizeDelta, initAnchoredPos);
				targetListViewItem.ChangeHighlightDisplay(playAnimation: false);
				targetUpperListViewItem.VisibleUnderLine = false;
				isHighlightTween = false;
			}
			else
			{
				global::UnityEngine.Vector2 sizeDelta = initSizeDelta;
				global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t = global::DG.Tweening.DOTween.To(() => sizeDelta, (global::UnityEngine.Vector2 d) =>
				{
					sizeDelta = d;
					UpdateHighlightTween(d, targetListViewItem, targetListViewItemRect, initSizeDelta, initAnchoredPos);
				}, new global::UnityEngine.Vector2
				{
					x = highlightSizeX,
					y = highlightSizeY
				}, 0.1f);
				global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)highlightListViewItemTweenId);
				global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetDelay(0f);
				global::DG.Tweening.Tweener tweener3 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
				global::DG.Tweening.Tweener tweener4 = ((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)(() =>
				{
					targetListViewItem.ChangeHighlightDisplay();
					targetUpperListViewItem.VisibleUnderLine = false;
					isHighlightTween = false;
				}));
			}
			targetListViewItem.EnableSelfButton = false;
			highlightListViewItem = targetListViewItem;
			highlightUpperListViewItem = targetUpperListViewItem;
		}

		private void UpdateHighlightTween(global::UnityEngine.Vector2 sizeDelta, MusicSelectListCell targetListViewItem, global::UnityEngine.RectTransform targetListViewItemRect, global::UnityEngine.Vector2 initSizeDelta, global::UnityEngine.Vector2 initAnchoredPos)
		{
			targetListViewItemRect.sizeDelta = sizeDelta;
			targetListViewItemRect.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = initAnchoredPos.x - (sizeDelta.x - initSizeDelta.x) * 0.5f,
				y = initAnchoredPos.y + (sizeDelta.y - initSizeDelta.y) * 0.5f
			};
			if (IsHorizontal())
			{
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
				for (int num = 0; num < list.Count; list = listViewItems, num++)
				{
					global::Sekai.UI.ListViewItem listViewItem = list[num];
					if (!(listViewItem != targetListViewItem))
					{
						continue;
					}
					global::UnityEngine.Transform transform = listViewItem.transform;
					global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
					global::UnityEngine.Vector2 anchoredPosition2 = targetListViewItemRect.anchoredPosition;
					float num2;
					if (anchoredPosition.x > anchoredPosition2.x)
					{
						num2 = (sizeDelta.x - initSizeDelta.x) * 0.5f + 0f;
					}
					else
					{
						global::UnityEngine.Vector2 anchoredPosition3 = ((global::UnityEngine.RectTransform)transform).anchoredPosition;
						global::UnityEngine.Vector2 anchoredPosition4 = targetListViewItemRect.anchoredPosition;
						if (!(anchoredPosition3.x < anchoredPosition4.x))
						{
							continue;
						}
						num2 = 0f - (sizeDelta.x - initSizeDelta.x) * 0.5f;
					}
					float x = listViewItem.SettingAnchoredPosition.x;
					float y = listViewItem.SettingAnchoredPosition.y;
					((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
					{
						x = num2 + x,
						y = y
					};
				}
			}
			else
			{
				if (!IsVertical())
				{
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list2 = listViewItems;
				for (int num3 = 0; num3 < list2.Count; list2 = listViewItems, num3++)
				{
					global::Sekai.UI.ListViewItem listViewItem2 = list2[num3];
					if (!(listViewItem2 != targetListViewItem))
					{
						continue;
					}
					global::UnityEngine.Transform transform2 = listViewItem2.transform;
					global::UnityEngine.Vector2 anchoredPosition5 = (transform2 as global::UnityEngine.RectTransform).anchoredPosition;
					global::UnityEngine.Vector2 anchoredPosition6 = targetListViewItemRect.anchoredPosition;
					float num4;
					if (anchoredPosition5.y > anchoredPosition6.y)
					{
						num4 = (sizeDelta.y - initSizeDelta.y) * 0.5f + 0f;
					}
					else
					{
						global::UnityEngine.Vector2 anchoredPosition7 = ((global::UnityEngine.RectTransform)transform2).anchoredPosition;
						global::UnityEngine.Vector2 anchoredPosition8 = targetListViewItemRect.anchoredPosition;
						if (!(anchoredPosition7.y < anchoredPosition8.y))
						{
							continue;
						}
						num4 = 0f - (sizeDelta.y - initSizeDelta.y) * 0.5f;
					}
					float x2 = listViewItem2.SettingAnchoredPosition.x;
					float y2 = listViewItem2.SettingAnchoredPosition.y;
					((global::UnityEngine.RectTransform)transform2).anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x2,
						y = num4 + y2
					};
				}
			}
		}

		public void SkipHighlightTweenListViewItem()
		{
			StartHighlightListViewItem((selectMode != SelectMode.Click) ? GetContentCenterIndex(currectSnapPosOffset) : clickSelectedCellIndex, skipTween: true, init: false);
			isSkipedHighlightTween = true;
		}

		private void EndHighlightListViewItem()
		{
			InitHighlightListViewItem();
			int num = global::DG.Tweening.DOTween.Kill(GetHighlightListViewItemTweenId());
			RefreshListViewItemAll();
			isSkipedHighlightTween = false;
		}

		private void InitHighlightListViewItem()
		{
			if (highlightListViewItem != null)
			{
				highlightListViewItem.EnableSelfButton = true;
				highlightListViewItem.ChangeNotHighlightedDisplay();
				global::UnityEngine.Transform transform = highlightListViewItem.transform;
				MusicSelectListCell musicSelectListCell = highlightListViewItem;
				float sizeX = musicSelectListCell.SizeX;
				float sizeY = musicSelectListCell.SizeY;
				(transform as global::UnityEngine.RectTransform).sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeX,
					y = sizeY
				};
				highlightListViewItem = null;
				highlightUpperListViewItem.VisibleUnderLine = true;
				highlightUpperListViewItem = null;
			}
		}

		private string GetHighlightListViewItemTweenId()
		{
			return "highlight_" + GetInstanceID();
		}

		public int GetHighlightDataIndex()
		{
			if (selectMode == SelectMode.Click)
			{
				return clickSelectedCellIndex;
			}
			return GetContentCenterIndex(currectSnapPosOffset);
		}

		protected override void OnInstantiateCallback(global::Sekai.UI.ListViewItem listViewItem)
		{
			base.OnInstantiateCallback(listViewItem);
			global::System.Action<global::Sekai.MusicSelectListCell> onClickSelectedCellEvent = OnClickSelectedCell;
			if (listViewItem is null)
			{
				throw new global::System.NullReferenceException();
			}
			bool flag = listViewItem is MusicSelectListCell;
			if (!flag)
			{
				throw new global::System.InvalidCastException();
			}
			(listViewItem as MusicSelectListCell).OnClickSelectedCellEvent = onClickSelectedCellEvent;
			if (!flag)
			{
				throw new global::System.InvalidCastException();
			}
		}

		private void OnClickSelectedCell(MusicSelectListCell cell)
		{
			if (selectMode == SelectMode.None)
			{
				selectMode = SelectMode.Click;
				EndHighlightListViewItem();
				StartCoroutine(SnapSelectedCell(cell));
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnValueChangedListView(global::UnityEngine.Vector2 d)
		{
			base.OnValueChangedListView(d);
			CheckChangedCenterCell();
		}

		private global::System.Collections.IEnumerator SnapSelectedCell(MusicSelectListCell cell)
		{
			global::UnityEngine.RectOffset rectOffset = padding;
			float y = cell.SettingAnchoredPosition.y;
			int top = rectOffset.top;
			global::UnityEngine.RectOffset rectOffset2 = padding;
			float num = SnapTargetPosOffset;
			float y2 = offsetPosition.y;
			float num2 = oneViewItemSizeY;
			int num3 = columnCount;
			int top2 = rectOffset2.top;
			float num4 = SnapTargetPosOffset;
			MusicSelectListView musicSelectListView = this;
			int num5;
			if ((float)global::System.Math.Floor((num + (-y - (float)top) - y2) / num2) == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Floor((num + (-y - (float)top) - y2) / num2);
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			int num7 = num5 * num3;
			int num8 = num3;
			int num9 = num7;
			float targetPosY = musicSelectListView.GetSnapTargetPosY(num2 * (float)(num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			}) + (float)top2 - num4);
			global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			RepeatPosition();
			global::UnityEngine.Vector2 anchoredPosition2 = scrollRect.content.anchoredPosition;
			int top3 = padding.top;
			float num10 = SnapTargetPosOffset;
			float y3 = offsetPosition.y;
			float num11 = oneViewItemSizeY;
			float num12 = targetPosY;
			int num13 = columnCount;
			targetPosY = anchoredPosition2.y - anchoredPosition.y + num12;
			MusicSelectListView musicSelectListView2 = this;
			int num14;
			if ((float)global::System.Math.Floor((anchoredPosition2.y - anchoredPosition.y + (num10 + (-y - (float)top3) - y3)) / num11) == float.PositiveInfinity)
			{
				num14 = int.MinValue;
			}
			else
			{
				float num15 = (float)global::System.Math.Floor((anchoredPosition2.y - anchoredPosition.y + (num10 + (-y - (float)top3) - y3)) / num11);
				num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
			}
			musicSelectListView2.clickSelectedCellIndex = num14 * num13;
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			MusicSelectListView musicSelectListView3 = this;
			int num16;
			if ((float)global::System.Math.Floor((anchoredPosition2.y - anchoredPosition.y + (num10 + (-y - (float)top3) - y3)) / num11) == float.PositiveInfinity)
			{
				num16 = int.MinValue;
			}
			else
			{
				float num17 = (float)global::System.Math.Floor((anchoredPosition2.y - anchoredPosition.y + (num10 + (-y - (float)top3) - y3)) / num11);
				num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
			}
			global::Sekai.UI.ListViewItem listViewItem = list[musicSelectListView3.GetListViewIndex(num16 * num13)];
			MusicSelectListCell targetCell;
			if (listViewItem is not null)
			{
				targetCell = listViewItem as MusicSelectListCell;
				if (listViewItem is MusicSelectListCell)
				{
				}
			}
			else
			{
				targetCell = null;
			}
			global::UnityEngine.Transform transform = targetCell.transform;
			global::UnityEngine.RectTransform targetCellRect = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			MusicSelectListCell musicSelectListCell = targetCell;
			float sizeX = musicSelectListCell.SizeX;
			float sizeY = musicSelectListCell.SizeY;
			global::UnityEngine.RectTransform rectTransform = targetCellRect;
			global::UnityEngine.Vector2 initSizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeX,
				y = sizeY
			};
			float highlightSizeX = musicSelectListCell.HighlightSizeX;
			float highlightSizeY = musicSelectListCell.HighlightSizeY;
			global::UnityEngine.Vector2 endSizeDelta = new global::UnityEngine.Vector2
			{
				x = highlightSizeX,
				y = highlightSizeY
			};
			global::UnityEngine.Vector2 initAnchoredPos = rectTransform.anchoredPosition;
			ExecuteSnapStartAction();
			OnExecuteSnapStart?.Invoke();
			ResetScrollRectVelocity();
			global::UnityEngine.Vector2 anchoredPosition3 = scrollRect.content.anchoredPosition;
			float num18 = targetPosY;
			global::UnityEngine.Vector2 pos = anchoredPosition3;
			float deltaDir = ((!(num18 - anchoredPosition3.y > 0f)) ? (-1f) : 1f);
			float num19;
			while (true)
			{
				if (deltaDir > 0f)
				{
					float y4 = pos.y;
					num19 = targetPosY;
					if (!(y4 < num19))
					{
						break;
					}
					yield return null;
				}
				else
				{
					num19 = targetPosY;
					if (!(num19 < pos.y))
					{
						break;
					}
					yield return null;
				}
				float y5 = pos.y;
				float num20 = deltaDir;
				float num21 = snapSelectedCellSpd;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				pos.y = y5 + num20 * num21 * deltaTime;
				global::UnityEngine.RectTransform content = scrollRect.content;
				float x = pos.x;
				content.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = y5 + num20 * num21 * deltaTime
				};
				if (!isHighlightTween)
				{
					UpdateHighlightTween(endSizeDelta, targetCell, targetCellRect, initSizeDelta, initAnchoredPos);
				}
			}
			pos.y = num19;
			global::UnityEngine.RectTransform content2 = scrollRect.content;
			float x2 = pos.x;
			content2.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x2,
				y = num19
			};
			if (!isHighlightTween)
			{
				UpdateHighlightTween(endSizeDelta, targetCell, targetCellRect, initSizeDelta, initAnchoredPos);
			}
			ExecuteSnapEndAction();
			global::CP.SystemUtility.SafeCallback(OnExecuteSnapEnd);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (CanBeginDrag())
			{
				selectMode = SelectMode.Drag;
				base.OnBeginDrag(eventData);
				EndHighlightListViewItem();
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			base.OnPointerDown(pointerEventData);
			if (isResetedPositionCurrent)
			{
				SkipHighlightTweenListViewItem();
			}
		}

		private bool CanBeginDrag()
		{
			if (ScreenManager.Instance.CanTapByRootCanvas())
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount())
				{
					return false;
				}
				return selectMode == SelectMode.None;
			}
			return false;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask ExecuteShuffleAsync(float power = 100000f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (IsVertical())
			{
				global::Sekai.UI.CustomScrollRect customScrollRect = scrollRect;
				customScrollRect.velocity = new global::UnityEngine.Vector2
				{
					y = power
				};
				while (global::System.Math.Abs(scrollRect.velocity.y) >= 1000f)
				{
					if (ct.IsCancellationRequested)
					{
						return;
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
				StartSnap();
				while (global::System.Math.Abs(scrollRect.velocity.y) >= 5f && !ct.IsCancellationRequested)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
			}
			else
			{
				if (!IsHorizontal())
				{
					return;
				}
				global::Sekai.UI.CustomScrollRect customScrollRect2 = scrollRect;
				customScrollRect2.velocity = new global::UnityEngine.Vector2
				{
					x = power
				};
				while (global::System.Math.Abs(scrollRect.velocity.x) >= 1000f)
				{
					if (ct.IsCancellationRequested)
					{
						return;
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
				StartSnap();
				while (global::System.Math.Abs(scrollRect.velocity.x) >= 5f && !ct.IsCancellationRequested)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
			}
		}

		public void ResetScrollVelocity()
		{
			scrollRect.velocity = global::UnityEngine.Vector2.zero;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CExecuteShuffleAsync_003Ed__47<>))]
		public override global::Cysharp.Threading.Tasks.UniTask ExecuteShuffleAsync<T>(T listViewItem, float power = 100000f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_003CExecuteShuffleAsync_003Ed__47<T> obj = new _003CExecuteShuffleAsync_003Ed__47<T>
			{
				_003C_003E1__state = -1,
				listViewItem = listViewItem,
				_003C_003E4__this = this,
				power = power,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		public void UpdateTournamentBadgeActive()
		{
			foreach (global::Sekai.UI.ListViewItem listViewItem in listViewItems)
			{
				if (listViewItem is not null && listViewItem is MusicSelectListCell)
				{
					(listViewItem as MusicSelectListCell).UpdateTournamentBadgeActive();
				}
			}
		}

		public void SetMysekaiSettingBGM()
		{
			foreach (global::Sekai.UI.ListViewItem listViewItem in listViewItems)
			{
				if (listViewItem is not null && listViewItem is MusicSelectListCell)
				{
					(listViewItem as MusicSelectListCell).SetMysekaiSettingBGM();
				}
			}
		}
	}
}
