using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai;
using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class EventBreakTimeController : global::UnityEngine.MonoBehaviour
	{
		private const float BALLOON_UPDATE_INTERVAL = 1f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsEventBreakTimeGauge _gauge;

		private EventBreakTimeModel _model;

		private bool _isModelInitialized;

		private bool _isUpdateEnabled;

		private float _lastBalloonUpdateTime;

		private EventBreakTimeDisplayMode _displayMode;

		public void Initialize(bool useInfoButton = false, bool useAnimation = true, EventBreakTimeDisplayMode displayMode = EventBreakTimeDisplayMode.ShowOnBorderReached)
		{
			if (EventBreakTimeUtility.IsSetEventBreakTimeMaster())
			{
				if (!InitializeModel())
				{
					HideGauge(useAnimation);
					_isUpdateEnabled = false;
				}
				else
				{
					_displayMode = displayMode;
					SetupGaugeView(useInfoButton, useAnimation);
				}
			}
			else
			{
				HideGauge(useAnimation);
				_isUpdateEnabled = false;
			}
		}

		public void StopUpdate()
		{
			_isUpdateEnabled = false;
		}

		public void HideGauge(bool useAnimation = false)
		{
			if (_gauge != null)
			{
				_gauge.Hide(useAnimation);
			}
		}

		private void ShowGauge(bool useAnimation = true)
		{
			if (_gauge != null)
			{
				_gauge.Show(useAnimation);
			}
		}

		public void ShowGaugeWithRefresh(bool useAnimation, bool useEffect)
		{
			if (_isModelInitialized && EventBreakTimeUtility.IsSetEventBreakTimeMaster())
			{
				_model.Refresh();
				_isUpdateEnabled = true;
				ShowGauge(useAnimation);
				if (useEffect)
				{
					_gauge.ShowBlinkEffect();
				}
			}
		}

		private void Update()
		{
			if (_isUpdateEnabled)
			{
				if (EventBreakTimeUtility.IsSetEventBreakTimeMaster())
				{
					UpdateBreakTimeData();
					UpdateBalloonIfNeeded();
				}
				else
				{
					HideGauge(useAnimation: true);
					_isUpdateEnabled = false;
				}
			}
		}

		private bool InitializeModel()
		{
			EventBreakTimeModel model = _model;
			if (model == null)
			{
				_model = new EventBreakTimeModel();
				model = _model;
			}
			if (_isModelInitialized = model.Initialize())
			{
				return true;
			}
			global::CP.LogUtility.LogError("[EventBreakTimeController] EventBreakTimeModel初期化失敗");
			return _isModelInitialized;
		}

		private void SetupDisplaySettings(EventBreakTimeDisplayMode displayMode)
		{
			_displayMode = displayMode;
		}

		private void SetupGaugeView(bool useInfoButton, bool useAnimation)
		{
			EventBreakTimeDisplayMode displayMode = _displayMode;
			EventBreakTimeModel model = _model;
			_isUpdateEnabled = displayMode != EventBreakTimeDisplayMode.DeferredShow;
			EventBreakTimeViewData viewData = model.CreateViewData();
			bool flag = DetermineInitialVisibility();
			global::Sekai.UI.UIPartsEventBreakTimeGauge gauge = _gauge;
			EventBreakTimeGaugeSetupConfig eventBreakTimeGaugeSetupConfig = new EventBreakTimeGaugeSetupConfig();
			eventBreakTimeGaugeSetupConfig.ViewData = viewData;
			eventBreakTimeGaugeSetupConfig.UseInfoButton = useInfoButton;
			eventBreakTimeGaugeSetupConfig.UseAnimation = useAnimation;
			eventBreakTimeGaugeSetupConfig.OnGaugeClickedCallback = GetLatestViewData;
			eventBreakTimeGaugeSetupConfig.ShouldShow = flag;
			gauge.SetupView(eventBreakTimeGaugeSetupConfig);
			if (!flag)
			{
				HideGauge();
			}
		}

		private bool DetermineInitialVisibility()
		{
			if (!IsMysekaiTutorial())
			{
				if (!EventBreakTimeUtility.IsSetEventBreakTimeMaster())
				{
					return false;
				}
				return _displayMode switch
				{
					EventBreakTimeDisplayMode.DeferredShow => false, 
					EventBreakTimeDisplayMode.AlwaysShow => true, 
					_ => _model.HasReachedGaugeDisplayBorder(), 
				};
			}
			return false;
		}

		private void UpdateBreakTimeData()
		{
			if (!_isModelInitialized)
			{
				return;
			}
			_model.Refresh();
			bool flag = _model.ProcessDecrease();
			bool flag2 = _model.DetectPointChange();
			if (flag)
			{
				if (global::UnityEngine.Application.internetReachability == global::UnityEngine.NetworkReachability.NotReachable)
				{
					return;
				}
				FetchLatestBreakTimeDataFromServer().Forget();
			}
			else if (flag2)
			{
				UpdateView();
			}
			HandleAutoDisplayToggle();
		}

		private async global::Cysharp.Threading.Tasks.UniTask FetchLatestBreakTimeDataFromServer()
		{
			global::Sekai.Service.EventBreakTimeDataService eventBreakTimeDataService = new global::Sekai.Service.EventBreakTimeDataService();
			try
			{
				await eventBreakTimeDataService.LoadEventBreakTimeData();
				_model.Refresh();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				UpdateView();
			}
		}

		private void UpdateBalloonIfNeeded()
		{
			if (!(_gauge == null) && !(global::UnityEngine.Time.time - _lastBalloonUpdateTime < 1f))
			{
				float time = global::UnityEngine.Time.time;
				EventBreakTimeModel model = _model;
				_lastBalloonUpdateTime = time;
				model.Refresh();
				UpdateView();
			}
		}

		private void HandleAutoDisplayToggle()
		{
			if (!IsMysekaiTutorial() && _displayMode == EventBreakTimeDisplayMode.ShowOnBorderReached && _model.UpdateGaugeDisplayBorderState())
			{
				if (_model.IsCurrentlyOverGaugeDisplayBorder())
				{
					ShowGauge();
				}
				else
				{
					HideGauge(useAnimation: true);
				}
			}
		}

		private void UpdateView()
		{
			if (_gauge != null)
			{
				EventBreakTimeViewData viewData = _model.CreateViewData();
				_gauge.UpdateView(viewData);
			}
		}

		private EventBreakTimeViewData GetLatestViewData()
		{
			if (_isModelInitialized)
			{
				_model.Refresh();
				return _model.CreateViewData();
			}
			return null;
		}

		private bool ShouldShowGauge()
		{
			if (IsMysekaiTutorial())
			{
				return false;
			}
			if (_displayMode == EventBreakTimeDisplayMode.AlwaysShow)
			{
				return true;
			}
			return _model.HasReachedNotificationBorder();
		}

		private bool IsMysekaiTutorial()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == SceneManager.Scene.Mysekai)
			{
				
			}
			return false;
		}

		private void ShowNotification()
		{
			
			
		}
	}
}
