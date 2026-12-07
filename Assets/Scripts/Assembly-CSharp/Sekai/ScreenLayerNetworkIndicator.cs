using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerNetworkIndicator : ScreenLayer
	{
		public enum DisplayType
		{
			Landscape,
			Portrait
		}

		public enum LoadingMode
		{
			Loading,
			Downloading
		}

		[global::UnityEngine.SerializeField]
		private UIPartsGauge dlGauge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject downloadContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject loadingContent;

		[global::UnityEngine.SerializeField]
		private UIPartsFillCover fillCover;

		protected global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, int> holdingObjects;

		private float periodTimer;

		private int periodPat;

		private global::System.Text.StringBuilder noticeLabelBuilder;

		private global::System.Threading.CancellationTokenSource cts;

		public static DisplayType CurrentDisplayType { get; set; }

		protected override void Awake()
		{
			base.Awake();
			holdingObjects = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Object, int>();
			noticeLabelBuilder = new global::System.Text.StringBuilder();
			CurrentDisplayType = DisplayType.Landscape;
			fillCover.gameObject.SetActive(value: false);
		}

		public void ShowCover()
		{
			fillCover.gameObject.SetActive(value: true);
		}

		public void HideCover()
		{
			fillCover.gameObject.SetActive(value: false);
		}

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			periodTimer = 0f;
			periodPat = 0;
			SetLoadingMode(LoadingMode.Loading);
			dlGauge.Setup(0f, 1f);
		}

		private void SetLoadingMode(LoadingMode loadingMode)
		{
			global::UnityEngine.GameObject gameObject;
			bool active;
			switch (loadingMode)
			{
			default:
				return;
			case LoadingMode.Loading:
				downloadContent.SetActive(value: false);
				gameObject = loadingContent;
				active = true;
				break;
			case LoadingMode.Downloading:
				downloadContent.SetActive(value: true);
				gameObject = loadingContent;
				active = false;
				break;
			}
			gameObject.SetActive(active);
		}

		public void UpdateDisplayType()
		{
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
			fillCover.gameObject.SetActive(value: false);
		}

		protected override void OnExitScene()
		{
		}

		public void Hold(UnityEngine.Object holdObject)
		{
			if (!holdingObjects.ContainsKey(holdObject))
			{
				holdingObjects.Add(holdObject, 1);
			}
		}

		public async void Release(UnityEngine.Object holdObject)
		{
			if (!holdingObjects.ContainsKey(holdObject))
			{
				return;
			}
			holdingObjects.Remove(holdObject);
			if (holdingObjects.Count > 0)
			{
				return;
			}
			cts = new global::System.Threading.CancellationTokenSource();
			try
			{
				await ExitScreen(cts.Token);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.OperationCanceledException))
				{
					throw ex;
				}
				global::UnityEngine.Debug.Log("画面の終了処理がキャンセルされました");
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = cts;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Dispose();
				cts = null;
			}
		}

		public async void ForceRelease()
		{
			holdingObjects.Clear();
			cts = new global::System.Threading.CancellationTokenSource();
			try
			{
				await ExitScreen(cts.Token);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.OperationCanceledException))
				{
					throw ex;
				}
				global::UnityEngine.Debug.Log("画面の終了処理がキャンセルされました");
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = cts;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Dispose();
				cts = null;
			}
		}

		protected virtual async global::Cysharp.Threading.Tasks.UniTask ExitScreen(global::System.Threading.CancellationToken cancel)
		{
			while (state != State.Playing)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancel);
			}
			ScreenManager.Instance.RemoveScreen(MenuScreenType.NetworkIndicator);
		}

		private void Update()
		{
			float num = periodTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			periodTimer = num + deltaTime;
			if (num + deltaTime >= 0.3f)
			{
				int num2 = periodPat;
				periodTimer = 0f;
				periodPat = ((num2 & 3) + 1) & 3;
			}
			noticeLabelBuilder.Length = 0;
			if (periodPat < 1)
			{
				return;
			}
			int num3 = 0;
			while (true)
			{
				global::System.Text.StringBuilder stringBuilder = noticeLabelBuilder.Append('.');
				if (num3 + 1 >= periodPat)
				{
					break;
				}
				num3++;
			}
		}

		public void UpdateDownloadProgress(float progress)
		{
			SetLoadingMode(LoadingMode.Downloading);
			UpdateProgressGauge(progress, 1f);
		}

		public void UpdateProgressGauge(float currentVal, float maxVal)
		{
			float now;
			if (maxVal == 0f)
			{
				now = 0f;
			}
			else if (currentVal / maxVal < 0f)
			{
				now = 0f;
			}
			else
			{
				float num = currentVal / maxVal;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				now = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			dlGauge.Setup(now, 1f);
		}

		public void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = cts;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				cts.Dispose();
				cts = null;
			}
		}
	}
}
