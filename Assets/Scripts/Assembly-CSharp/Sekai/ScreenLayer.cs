using System;
using System.Collections;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayer : global::UnityEngine.MonoBehaviour, IBlurTarget
	{
		public enum State
		{
			None,
			Booting,
			InitComponent,
			Starting,
			Playing,
			Exiting,
			Exit
		}

		public enum InsertDirection
		{
			Forward,
			Back
		}

		public enum WillExitBehaviourStatus
		{
			None,
			OK,
			Cancel
		}

		public class BootArgBase
		{
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera layerCamera;

		private bool isBootDone;

		private bool isExitDone;

		private bool isManualExit;

		private IScreenInOutAnim screenAnim;

		private ScreenInAnimType inAnimType;

		private ScreenOutAnimType outAnimType;

		private bool isReverseStartAnimation;

		private bool isReverseExitAnimation;

		protected global::UnityEngine.GameObject screenRootObject;

		protected global::UnityEngine.GameObject componentRootObject;

		protected ScreenLayerData screenData;

		protected State state;

		public virtual bool EnableBlur => true;

		public global::UnityEngine.Camera LayerCamera => layerCamera;

		public WillExitBehaviourStatus WillExitBehaviour { get; protected internal set; }

		public State ScreenLayerState => state;

		public InsertDirection ScreenInsertDirection { get; set; }

		public object LayerStackObject { get; set; }

		protected virtual void OnInitComponent()
		{
		}

		protected virtual void OnFinishStartAnimation()
		{
		}

		protected virtual void OnScreenStart()
		{
		}

		protected virtual void OnExitStart()
		{
		}

		protected virtual void OnExited()
		{
		}

		protected virtual void OnExitScene()
		{
		}

		public virtual object GetStackObject()
		{
			return null;
		}

		protected virtual void Awake()
		{
			screenRootObject = gameObject;
			if (transform.childCount >= 1)
			{
				componentRootObject = transform.GetChild(0).gameObject;
			}
		}

		protected virtual void OnBoot(BootArgBase bootData)
		{
			isBootDone = true;
		}

		protected virtual void ReceiveBootData<T>(T bootData)
		{
		}

		protected void HideComponentRoot()
		{
			global::UnityEngine.Transform transform = base.transform;
			for (int num = 0; num < transform.childCount; num++)
			{
				base.transform.GetChild(num).gameObject.SetActive(value: false);
				transform = base.transform;
			}
		}

		protected void ShowComponentRoot()
		{
			global::UnityEngine.Transform transform = base.transform;
			for (int num = 0; num < transform.childCount; num++)
			{
				base.transform.GetChild(num).gameObject.SetActive(value: true);
				transform = base.transform;
			}
		}

		public global::System.Collections.IEnumerator OnScreenLayerBoot(ScreenLayerData screenData, BootArgBase bootArg = null)
		{
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.DisableTapScreen(this);
			}
			state = State.Booting;
			this.screenData = screenData;
			inAnimType = screenData.StartAnimationType;
			ScreenOutAnimType exitAnimationType = screenData.ExitAnimationType;
			isReverseStartAnimation = false;
			isReverseExitAnimation = false;
			isBootDone = false;
			outAnimType = exitAnimationType;
			HideComponentRoot();
			BootArgBase bootData;
			if (bootArg == null)
			{
				bootData = null;
			}
			else
			{
				ReceiveBootData(bootArg);
				bootData = bootArg;
			}
			OnBoot(bootData);
			while (!isBootDone)
			{
				yield return null;
			}
		}

		public void ChangeStartAnimationType(ScreenInAnimType animType)
		{
			inAnimType = animType;
		}

		public void ChangeExitAnimationType(ScreenOutAnimType animType)
		{
			outAnimType = animType;
		}

		public void ReverseStartAnimationType()
		{
			ScreenInAnimType screenInAnimType = inAnimType;
			if ((uint)(screenInAnimType + -1) <= 3u)
			{
				inAnimType = ((screenInAnimType + -1 == ScreenInAnimType.None) ? ScreenInAnimType.SlideIn_Right : ((screenInAnimType + -1 == ScreenInAnimType.SlideIn_Left) ? ScreenInAnimType.SlideIn_Left : ((screenInAnimType + -1 != ScreenInAnimType.SlideIn_Right) ? ScreenInAnimType.SlideIn_Top : ScreenInAnimType.SlideIn_Bottom)));
			}
			isReverseStartAnimation = true;
		}

		public void ReverseExitAnimationType()
		{
			ScreenOutAnimType screenOutAnimType = outAnimType;
			if ((uint)(screenOutAnimType + -1) <= 3u)
			{
				outAnimType = ((screenOutAnimType + -1 == ScreenOutAnimType.None) ? ScreenOutAnimType.SlideOut_Right : ((screenOutAnimType + -1 == ScreenOutAnimType.SlideOut_Left) ? ScreenOutAnimType.SlideOut_Left : ((screenOutAnimType + -1 != ScreenOutAnimType.SlideOut_Right) ? ScreenOutAnimType.SlideOut_Top : ScreenOutAnimType.SlideOut_Bottom)));
			}
			isReverseExitAnimation = true;
		}

		public void OnScreenLayerInitComponent()
		{
			state = State.InitComponent;
			WillExitBehaviour = WillExitBehaviourStatus.None;
			ShowComponentRoot();
			OnInitComponent();
			PlayStartAnimation();
		}

		public void OnScreenLayerStart()
		{
			OnScreenStart();
		}

		protected virtual void PlayStartAnimation()
		{
			state = State.Starting;
			DestroyScreenAnimation();
			ScreenInAnimType screenInAnimType = inAnimType;
			if ((uint)screenInAnimType <= 8u)
			{
				float x;
				float y;
				switch (screenInAnimType)
				{
				case ScreenInAnimType.MaskIn:
				{
					bool flag = isReverseStartAnimation;
					ScreenLayerData screenLayerData = screenData;
					global::UnityEngine.Texture2D maskTexture;
					global::UnityEngine.Rect uv;
					if (flag)
					{
						if (!screenLayerData.MaskInHaveDirection)
						{
							maskTexture = screenLayerData.MaskInTexture;
							uv = screenLayerData.MaskInUV;
						}
						else
						{
							maskTexture = screenLayerData.MaskOutTexture;
							uv = screenLayerData.MaskOutUV;
						}
					}
					else
					{
						maskTexture = screenLayerData.MaskInTexture;
						uv = screenLayerData.MaskInUV;
					}
					screenAnim = CreateMaskAnimation(0f, 1f, maskTexture, uv);
					break;
				}
				case ScreenInAnimType.ScaleIn:
					screenAnim = CreateScaleAnimation(global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.one);
					break;
				case ScreenInAnimType.AlphaIn:
					screenAnim = CreateAlphaAnimation(0f, 1f, screenData.IncludeChildCanvasForAlphaTransiton);
					break;
				case ScreenInAnimType.SlideIn_Bottom:
				{
					float y2 = ScreenManager.Instance.ContentSize.y;
					float num = -1.2f;
					x = 0f;
					y = y2 * num;
					goto IL_0377;
				}
				case ScreenInAnimType.SlideIn_Top:
				{
					float y2 = ScreenManager.Instance.ContentSize.y;
					float num = 1.2f;
					x = 0f;
					y = y2 * num;
					goto IL_0377;
				}
				case ScreenInAnimType.SlideIn_Right:
					x = ScreenManager.Instance.ContentSize.x * 1.2f;
					y = 0f;
					screenAnim = CreateSlideAnimation(target: global::UnityEngine.Vector3.zero, start: new global::UnityEngine.Vector3
					{
						x = x,
						y = y
					});
					break;
				case ScreenInAnimType.SlideIn_Left:
					x = ScreenManager.Instance.ContentSize.x * -1.2f;
					y = 0f;
					goto IL_0377;
				default:
					{
						screenAnim = null;
						break;
					}
					IL_0377:
					screenAnim = CreateSlideAnimation(target: global::UnityEngine.Vector3.zero, start: new global::UnityEngine.Vector3
					{
						x = x,
						y = y
					});
					break;
				}
			}
			IScreenInOutAnim screenInOutAnim = screenAnim;
			if (screenInOutAnim != null)
			{
				screenInOutAnim.Play(OnFinishStartAnim);
			}
			else
			{
				OnFinishStartAnim();
			}
		}

		protected void StartAnimationDone()
		{
			OnFinishStartAnim();
		}

		private void OnFinishStartAnim()
		{
			state = State.Playing;
			DestroyScreenAnimation();
			OnFinishStartAnimation();
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.EnableTapScreen(this);
			}
		}

		private IScreenInOutAnim CreateSlideAnimation(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 target)
		{
			ScreenSlideInOut screenSlideInOut = screenRootObject.AddComponent<ScreenSlideInOut>();
			screenSlideInOut.Setup(screenRootObject);
			screenSlideInOut.SetVector(start, target);
			return screenSlideInOut;
		}

		protected IScreenInOutAnim CreateSlideAnimation(global::UnityEngine.GameObject targetObject, global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 target)
		{
			ScreenSlideInOut component = targetObject.GetComponent<ScreenSlideInOut>();
			if (component == null)
			{
				ScreenSlideInOut screenSlideInOut = targetObject.AddComponent<ScreenSlideInOut>();
				screenSlideInOut.Setup(targetObject);
				screenSlideInOut.SetVector(start, target);
				return screenSlideInOut;
			}
			component.Setup(targetObject);
			component.SetVector(start, target);
			return component;
		}

		private IScreenInOutAnim CreateAlphaAnimation(float start, float target, bool includeChild)
		{
			ScreenAlphaInOut screenAlphaInOut = screenRootObject.AddComponent<ScreenAlphaInOut>();
			screenAlphaInOut.Setup(screenRootObject);
			screenAlphaInOut.IncludeChild = includeChild;
			screenAlphaInOut.SetValue(start, target);
			return screenAlphaInOut;
		}

		private IScreenInOutAnim CreateScaleAnimation(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 target)
		{
			ScreenScaleInOut screenScaleInOut = screenRootObject.AddComponent<ScreenScaleInOut>();
			screenScaleInOut.Setup(screenRootObject);
			screenScaleInOut.SetVector(start, target);
			return screenScaleInOut;
		}

		private IScreenInOutAnim CreateMaskAnimation(float start, float target, global::UnityEngine.Texture2D maskTexture, global::UnityEngine.Rect uv)
		{
			ScreenMaskInOut screenMaskInOut = screenRootObject.AddComponent<ScreenMaskInOut>();
			screenMaskInOut.Setup(screenRootObject, maskTexture, uv);
			screenMaskInOut.SetValue(start, target);
			return screenMaskInOut;
		}

		public virtual void OnWillExit()
		{
			WillExitBehaviour = WillExitBehaviourStatus.OK;
		}

		public global::System.Collections.IEnumerator OnScreenLayerExitStart()
		{
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.DisableTapScreen(this);
			}
			isExitDone = false;
			isManualExit = false;
			state = State.Exiting;
			OnExitStart();
			PlayExitAnimation();
			while (!isExitDone)
			{
				yield return null;
			}
		}

		protected void ExitModeManual()
		{
			isManualExit = true;
		}

		protected void ExitModeAuto()
		{
			isManualExit = false;
		}

		protected virtual void PlayExitAnimation()
		{
			DestroyScreenAnimation();
			ScreenOutAnimType screenOutAnimType = outAnimType;
			if ((uint)screenOutAnimType <= 8u)
			{
				float z2;
				float y2;
				float x3;
				float x4;
				float y3;
				switch (screenOutAnimType)
				{
				case ScreenOutAnimType.Original:
					screenAnim = null;
					isManualExit = true;
					break;
				case ScreenOutAnimType.MaskOut:
				{
					bool flag = isReverseExitAnimation;
					ScreenLayerData screenLayerData = screenData;
					global::UnityEngine.Texture2D maskTexture;
					global::UnityEngine.Rect uv;
					if (flag)
					{
						if (!screenLayerData.MaskOutHaveDirection)
						{
							maskTexture = screenLayerData.MaskOutTexture;
							uv = screenLayerData.MaskOutUV;
						}
						else
						{
							maskTexture = screenLayerData.MaskInTexture;
							uv = screenLayerData.MaskInUV;
						}
					}
					else
					{
						maskTexture = screenLayerData.MaskOutTexture;
						uv = screenLayerData.MaskOutUV;
					}
					screenAnim = CreateMaskAnimation(1f, 0f, maskTexture, uv);
					break;
				}
				case ScreenOutAnimType.ScaleOut:
					screenAnim = CreateScaleAnimation(screenRootObject.transform.localScale, global::UnityEngine.Vector3.zero);
					break;
				case ScreenOutAnimType.AlphaOut:
					screenAnim = CreateAlphaAnimation(1f, 0f, screenData.IncludeChildCanvasForAlphaTransiton);
					break;
				case ScreenOutAnimType.SlideOut_Bottom:
				{
					global::UnityEngine.Vector3 localPosition4 = screenRootObject.transform.localPosition;
					float y5 = ScreenManager.Instance.ContentSize.y;
					float x7 = localPosition4.x;
					float y7 = localPosition4.y;
					float z5 = localPosition4.z;
					float num2 = -1.2f;
					z2 = z5;
					y2 = y7;
					x3 = x7;
					x4 = 0f;
					y3 = y5 * num2;
					goto IL_04f3;
				}
				case ScreenOutAnimType.SlideOut_Top:
				{
					global::UnityEngine.Vector3 localPosition3 = screenRootObject.transform.localPosition;
					float y5 = ScreenManager.Instance.ContentSize.y;
					float x6 = localPosition3.x;
					float y6 = localPosition3.y;
					float z4 = localPosition3.z;
					float num2 = 1.2f;
					z2 = z4;
					y2 = y6;
					x3 = x6;
					x4 = 0f;
					y3 = y5 * num2;
					goto IL_04f3;
				}
				case ScreenOutAnimType.SlideOut_Right:
				{
					global::UnityEngine.Vector3 localPosition2 = screenRootObject.transform.localPosition;
					float x = ScreenManager.Instance.ContentSize.x;
					float x5 = localPosition2.x;
					float y4 = localPosition2.y;
					float z3 = localPosition2.z;
					float num = 1.2f;
					z2 = z3;
					y2 = y4;
					x3 = x5;
					x4 = x * num;
					y3 = 0f;
					screenAnim = CreateSlideAnimation(new global::UnityEngine.Vector3
					{
						x = x3,
						y = y2,
						z = z2
					}, new global::UnityEngine.Vector3
					{
						x = x4,
						y = y3
					});
					break;
				}
				case ScreenOutAnimType.SlideOut_Left:
				{
					global::UnityEngine.Vector3 localPosition = screenRootObject.transform.localPosition;
					float x = ScreenManager.Instance.ContentSize.x;
					float x2 = localPosition.x;
					float y = localPosition.y;
					float z = localPosition.z;
					float num = -1.2f;
					z2 = z;
					y2 = y;
					x3 = x2;
					x4 = x * num;
					y3 = 0f;
					goto IL_04f3;
				}
				default:
					{
						screenAnim = null;
						if (!isManualExit)
						{
							isExitDone = true;
						}
						break;
					}
					IL_04f3:
					screenAnim = CreateSlideAnimation(new global::UnityEngine.Vector3
					{
						x = x3,
						y = y2,
						z = z2
					}, new global::UnityEngine.Vector3
					{
						x = x4,
						y = y3
					});
					break;
				}
			}
			IScreenInOutAnim screenInOutAnim = screenAnim;
			if (screenInOutAnim != null)
			{
				screenInOutAnim.Play(OnFinishExitAnim);
			}
			else
			{
				OnFinishExitAnim();
			}
		}

		protected void ExitAnimationDone()
		{
			OnFinishExitAnim();
		}

		private void OnFinishExitAnim()
		{
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.EnableTapScreen(this);
			}
			DestroyScreenAnimation();
			if (!isManualExit)
			{
				isExitDone = true;
			}
		}

		public void OnScreenLayerExited()
		{
			state = State.Exit;
			OnExited();
		}

		private void DestroyScreenAnimation()
		{
			IScreenInOutAnim screenInOutAnim = screenAnim;
			if (screenInOutAnim == null)
			{
				return;
			}
			screenInOutAnim.Destory();
			IScreenInOutAnim screenInOutAnim2 = screenAnim;
			if (screenInOutAnim2 != null)
			{
				bool flag = screenInOutAnim2 is ScreenInOutAnimBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				ScreenInOutAnimBase screenInOutAnimBase = screenInOutAnim2 as ScreenInOutAnimBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			UnityEngine.Object.Destroy(screenInOutAnim2 as ScreenInOutAnimBase);
			screenAnim = null;
		}

		protected void ScreenBootDone()
		{
			isBootDone = true;
		}

		protected void ScreenExitDone()
		{
			isExitDone = true;
		}

		protected internal void ScreenWillExitDone(WillExitBehaviourStatus status = WillExitBehaviourStatus.OK)
		{
			WillExitBehaviour = status;
		}

		public void OnScreenLayerExitScene()
		{
			OnExitScene();
		}
	}
}
