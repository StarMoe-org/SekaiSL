using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.UI
{
	public class CostumeShopColorSelectView : CostumeShopViewBase
	{
		private const float LONG_PRESS_THURESHOLD_TIME = 0.1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform colorRoot;

		[global::UnityEngine.SerializeField]
		protected ListView colorListView;

		[global::UnityEngine.SerializeField]
		private CustomButton[] closeButtons;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject designerContent;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh designerName;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform windowRoot;

		

		private float longPressedTime;

		

		public global::System.Action OnClose;

		private global::System.Threading.CancellationTokenSource cts;

		

		

		

		public void CancelCheckTapSource()
		{
			cts?.Cancel();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid CheckTapAsync(global::System.Threading.CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				if (global::UnityEngine.Input.GetMouseButtonDown(0))
				{
					global::UnityEngine.Vector2 pos = global::UnityEngine.Input.GetTouch(0).position;
					while (!global::UnityEngine.Input.GetMouseButtonUp(0))
					{
						longPressedTime += global::UnityEngine.Time.deltaTime;
						await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
						if (!token.IsCancellationRequested)
						{
							continue;
						}
						longPressedTime = 0f;
						return;
					}
					global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
					float x = pos.x;
					float y = pos.y;
					global::UnityEngine.Ray ray = main.ScreenPointToRay(new global::UnityEngine.Vector3
					{
						x = x,
						y = y
					});
					global::UnityEngine.RaycastHit2D raycastHit2D = global::UnityEngine.Physics2D.Raycast(new global::UnityEngine.Vector2
					{
						x = ray.origin.x,
						y = ray.origin.y
					}, new global::UnityEngine.Vector2
					{
						x = ray.direction.x,
						y = ray.direction.y
					});
					if (raycastHit2D.collider != null && raycastHit2D.collider.gameObject.GetInstanceID() == windowRoot.gameObject.GetInstanceID())
					{
						longPressedTime = 0f;
					}
					else
					{
						float num = longPressedTime;
						longPressedTime = 0f;
						if (!(num >= 0.1f))
						{
							cts?.Cancel();
							OnClose?.Invoke();
						}
					}
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			}
		}

		

		private void SetDesigner(global::Sekai.MasterCostume3DShopItem item)
		{
			string designer = global::Sekai.CostumeUtility.GetDesigner(item);
			bool flag = string.IsNullOrEmpty(designer);
			designerContent.SetActive(!flag);
			if (!flag)
			{
				designerName.SetText(designer);
			}
		}

		public void SetContentPosition(global::UnityEngine.Vector2 pos)
		{
			colorListView.SetContentPosition(pos);
		}

		private void OnInstantiateColorCell(ListViewItem item)
		{
			
		}

		private void OnSetupColorCell(ListViewItem item, int index)
		{
			
		}

		public override void OnStart()
		{
			global::Sekai.HeaderUtility.HideHeader();
			global::DG.Tweening.Tweener tweener = colorRoot.DOAnchorPos(global::UnityEngine.Vector2.zero, 0.2f).SetEase(global::DG.Tweening.Ease.OutCirc);
			colorRoot.gameObject.SetActive(value: true);
			cts = new global::System.Threading.CancellationTokenSource();
			CheckTapAsync(cts.Token).Forget();
		}

		public override void OnExit()
		{
			global::Sekai.HeaderUtility.ShowHeader();
			global::UnityEngine.RectTransform target = colorRoot;
			float x = changeStepXRange;
			float y = changeStepYRange;
			global::DG.Tweening.Tweener tweener = target.DOAnchorPos(new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			}, 0.2f).SetEase(global::DG.Tweening.Ease.OutCirc).OnComplete(() =>
			{
				colorRoot.gameObject.SetActive(value: false);
			});
			cts?.Cancel();
		}

		

		public void ResetSelected()
		{
			colorListView.OnExcuteAllCell((ListViewItem item, int index) =>
			{
				(item as global::Sekai.ChangeLiveCostumeColorCell).IsSelected = false;
			});
		}
	}
}
