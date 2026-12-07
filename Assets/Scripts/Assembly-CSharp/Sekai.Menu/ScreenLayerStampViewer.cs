using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Menu
{
	public class ScreenLayerStampViewer : global::Sekai.ScreenLayer
	{
		public class ViewData
		{
			public string assetBundleName;

			public string fileName;
		}

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureListener gestureListener;

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureHandler gestureHandler;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage stampImage;

		public global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> inputLogs = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>>();

		private DG.Tweening.Tween mainTween;

		private PamphletBuildData buildData;

		private ViewData data;

		private global::UnityEngine.Vector2 imageSize;

		private const int CanPageMoveCount = 1;

		public global::System.Action OnBackKey { get; set; }

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			ScreenBootDone();
			object bootArgObject = global::Sekai.ScreenManager.Instance.BootArgObject;
			if (bootArgObject != null)
			{
				if (!(bootArgObject is ViewData))
				{
					throw new global::System.InvalidCastException();
				}
				data = bootArgObject as ViewData;
			}
			else
			{
				data = null;
			}
			ViewData viewData = bootArgObject as ViewData;
		}

		protected override void OnInitComponent()
		{
			ViewData viewData = data;
			StartCoroutine(Initialize(viewData.assetBundleName, viewData.fileName));
		}

		private void OnClick()
		{
			global::Sekai.HeaderUtility.ShowHeader();
			global::Sekai.ScreenManager.Instance.BackUIScreen();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private global::System.Collections.IEnumerator Initialize(string assetBundleName, string fileName)
		{
			global::Sekai.HeaderUtility.SetDisplayHeader(screenData);
			stampImage.texture = null;
			global::Sekai.AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			global::UnityEngine.AssetBundle aB = loader.AB;
			if (aB is null)
			{
				yield break;
			}
			global::UnityEngine.AssetBundleRequest assetBundleRequest = aB.LoadAllAssetsAsync();
			if (assetBundleRequest != null)
			{
				yield return assetBundleRequest;
				UnityEngine.Object obj = loader.AB.LoadAsset(fileName);
				global::UnityEngine.Texture2D texture2D = ((obj is not null) ? (obj as global::UnityEngine.Texture2D) : null);
				if (!(texture2D == null))
				{
					stampImage.texture = texture2D;
					stampImage.SetNativeSize();
					int width = texture2D.width;
					int height = texture2D.height;
					global::Sekai.UI.CustomRawImage customRawImage = stampImage;
					imageSize = new global::UnityEngine.Vector2
					{
						x = width,
						y = height
					};
					global::UnityEngine.RectTransform rectTransform = customRawImage.rectTransform;
					float archiveStampPinchOutMaxScale = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
					float archiveStampPinchOutMaxScale2 = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
					rectTransform.localScale = new global::UnityEngine.Vector3
					{
						x = archiveStampPinchOutMaxScale,
						y = archiveStampPinchOutMaxScale2,
						z = 1f
					};
					gestureHandler.OnClickEvent.RemoveAllListeners();
					gestureHandler.OnClickEvent.AddListener(OnClick);
					gestureHandler.OnDragEvent.RemoveAllListeners();
					gestureHandler.OnDragEvent.AddListener(OnDrag);
					gestureHandler.OnEndDragEvent.RemoveAllListeners();
					gestureHandler.OnEndDragEvent.AddListener(OnEndDrag);
					gestureHandler.OnBeginDragEvent.RemoveAllListeners();
					gestureHandler.OnBeginDragEvent.AddListener(OnBeginDrag);
					gestureListener.AddGestureHandler(gestureHandler);
					gestureListener.OnPinchScale.RemoveAllListeners();
					gestureListener.OnPinchScale.AddListener(OnPinchScale);
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			CalcMoveValue(eventData, isInputEnd: false);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			CalcMoveValue(eventData, isInputEnd: false);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			CalcMoveValue(eventData, isInputEnd: true);
		}

		private void OnInputAction(global::UnityEngine.EventSystems.PointerEventData eventData, bool isInputEnd)
		{
			CalcMoveValue(eventData, isInputEnd);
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
		}

		private void OnPinchScale(global::Sekai.PointerGestureData data)
		{
			if (data.NormalizeDeltaScale == 0f)
			{
				return;
			}
			global::UnityEngine.RectTransform rectTransform = stampImage.rectTransform;
			global::UnityEngine.Vector3 localScale = rectTransform.localScale;
			float deltaScale = data.DeltaScale;
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = localScale.x + deltaScale * 0.001f,
				y = localScale.y + deltaScale * 0.001f,
				z = localScale.z + 0f
			};
			float archiveStampPinchOutMinScale = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMinScale;
			global::UnityEngine.Vector3 localScale2 = stampImage.rectTransform.localScale;
			global::UnityEngine.RectTransform rectTransform2 = stampImage.rectTransform;
			float x;
			float y;
			float z;
			if (archiveStampPinchOutMinScale > localScale2.x)
			{
				x = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMinScale;
				y = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMinScale;
				z = 1.5f;
			}
			else
			{
				global::UnityEngine.Vector3 localScale3 = rectTransform2.localScale;
				float archiveStampPinchOutMaxScale = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
				if (!(localScale3.x > archiveStampPinchOutMaxScale))
				{
					return;
				}
				rectTransform2 = stampImage.rectTransform;
				x = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
				y = global::Sekai.ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
				z = 1f;
			}
			rectTransform2.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public void TweenKill()
		{
			mainTween?.Kill();
			global::Sekai.HeaderUtility.ShowBackUIScreen();
		}

		private void Update()
		{
			if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Escape))
			{
				OnBackKey?.Invoke();
			}
		}
	}
}
