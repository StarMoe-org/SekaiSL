using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DialogBase : global::UnityEngine.MonoBehaviour, IBlurTarget
	{
		public enum OpenSE
		{
			Default,
			Reward,
			CostumeCreate,
			RankUp,
			CoicesOpen,
			SubWindowOpen,
			MysekaiRecycling,
			MysekaiGetBlueprint,
			None
		}

		public enum CloseBehavior
		{
			Destroy,
			Sleep
		}

		protected const float DIALOG_OPEN_DURATION = 0.125f;

		protected const string BACKGROUND_COVER_PREFAB_PATH = "UI/UIParts/UIPartsDialogFillCover";

		[global::UnityEngine.SerializeField]
		protected DialogHeader header;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton closeButton;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject windowObject;

		[global::UnityEngine.SerializeField]
		private bool needBackgroundCover = true;

		[global::UnityEngine.SerializeField]
		protected OpenSE openSE;

		[global::UnityEngine.SerializeField]
		protected CloseBehavior closeBehavior;

		protected UIPartsFillCover fillCover;

		protected global::UnityEngine.CanvasGroup canvasGroup;

		protected DialogState currentState;

		private bool _allowCloseExternal = true;

		protected string[] seArray = new string[9] { "SE_UI_DIALOG_OPEN", "SE_REWARD_DIALOG_OPEN", "SE_UI_COSTUME_RESULT", "SE_RANKUP", "SE_UI_CHOICES_OPEN", "SE_SUBWINDOW_OPEN", "se_recycling", "se_get_blueprint", "end of enum, unused" };

		public virtual bool EnableBlur => true;

		public DialogHeader Header => header;

		public global::UnityEngine.GameObject WindowRoot => windowObject;

		public DialogState CurrentState => currentState;

		public bool IsChain { get; set; }

		public event global::System.Action OnClose;

		public event global::System.Action OnOpen;

		public event global::System.Action OnOpenPreprocess;

		protected virtual void Awake()
		{
			AwakeProcess();
		}

		internal void AwakeProcess()
		{
			canvasGroup = GetComponent<global::UnityEngine.CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = gameObject.AddComponent<global::UnityEngine.CanvasGroup>();
			}
			canvasGroup.interactable = true;
			SetupBackgroundGrayoutCover();
			InitializeAnimation();
			currentState = DialogState.Instantiated;
			this.OnClose = null;
			this.OnOpen = null;
		}

		protected void SyncLayerParentObject()
		{
			global::CP.GameObjectUtility.ChangeLayer(gameObject, transform.parent.gameObject.layer, true);
		}

		protected void ToFront()
		{
			transform.SetAsLastSibling();
		}

		protected void OpenPreprocess()
		{
			SyncLayerParentObject();
			ToFront();
			SetActiveBackground(isActive: true);
			SetupTab();
			this.OnOpenPreprocess?.Invoke();
		}

		private void SetupTab()
		{
			UIPartsDialogTabGroup componentInChildren = GetComponentInChildren<UIPartsDialogTabGroup>();
			if (!(componentInChildren == null))
			{
				componentInChildren.Setup();
			}
		}

		public virtual void OpenFromChain()
		{
			Open();
		}

		public void Wakeup()
		{
			gameObject.SetActive(value: true);
			AwakeProcess();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void Open()
		{
			OpenPreprocess();
			OpenAnimation();
			OpenSE openSE = this.openSE;
			currentState = DialogState.PlayOpenAnimation;
			if (openSE != OpenSE.None)
			{
				SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				string[] array = seArray;
				OpenSE openSE2 = this.openSE;
				int num = array.Length;
				instance.PlaySEOneShot(array[(int)openSE2]);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void Close()
		{
			currentState = DialogState.PlayCloseAnimation;
			CloseAnimation();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void CloseKeepObject()
		{
			CloseAnimationNotMyselfDestroy();
			global::System.Action action = this.OnClose;
			currentState = DialogState.PlayCloseAnimation;
			action?.Invoke();
		}

		protected virtual void InitializeAnimation()
		{
			windowObject.transform.localScale = global::UnityEngine.Vector3.zero;
		}

		protected virtual void OpenAnimation()
		{
			global::DG.Tweening.Tweener tweener = windowObject.transform.DOScale(1f, 0.125f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(OnFinishOpenAnimation);
			if (fillCover != null)
			{
				fillCover.Fader.Play(ColorUtility.COLOR_BASE_DBL_ALPHA_30, 0f, 0.024999999f);
			}
		}

		protected virtual void CloseAnimation()
		{
			global::DG.Tweening.Tweener tweener = windowObject.transform.DOScale(0f, 0.125f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(Destroy);
			if (fillCover != null)
			{
				fillCover.Fader.Play(ColorUtility.BLACK_ALPHA_0, 0f, 0.024999999f);
			}
		}

		protected virtual void CloseAnimationNotMyselfDestroy()
		{
			global::UnityEngine.Debug.Log("オブジェクトの確認:" + windowObject.name);
			global::DG.Tweening.Tweener tweener = windowObject.transform.DOScale(0f, 0.125f).SetEase(global::DG.Tweening.Ease.Linear);
			if (fillCover != null)
			{
				fillCover.Fader.Play(ColorUtility.BLACK_ALPHA_0, 0f, 0.024999999f);
			}
		}

		private void DisableAllColliders()
		{
			if (canvasGroup != null)
			{
				canvasGroup.interactable = false;
			}
		}

		public void Initialize(DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			SetupDialogSize(dialogSize);
			SetActiveBackground(isActive: false);
			currentState = DialogState.Initialized;
			SetCloseExternal(allowCloseExternal);
		}

		public void Initialize(string titleKey, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			if (!string.IsNullOrEmpty(titleKey) && header != null)
			{
				header.Title.SetWordingText(titleKey);
			}
			SetupDialogSize(dialogSize);
			SetActiveBackground(isActive: false);
			currentState = DialogState.Initialized;
			SetCloseExternal(allowCloseExternal);
		}

		protected virtual void OnClosed()
		{
		}

		private void SetupDialogSize(DialogSize dialogSize)
		{
			if (dialogSize == DialogSize.Manual)
			{
				return;
			}
			string text;
			string text2;
			if (windowObject == null)
			{
				text = name;
				text2 = " windowObject is null";
			}
			else
			{
				DialogSetting component = windowObject.GetComponent<DialogSetting>();
				if (!(component == null))
				{
					component.SetSize(dialogSize);
					return;
				}
				text = name;
				text2 = " DialogSetting is null";
			}
			global::CP.LogUtility.LogError("Dialog : " + text + text2);
		}

		private void SetCloseExternal(bool allowCloseExternal)
		{
			_allowCloseExternal = allowCloseExternal;
			bool flag = closeButton != null;
			if (allowCloseExternal)
			{
				if (flag)
				{
					closeButton.SetActive(isActive: true);
					closeButton.onClick.RemoveAllListeners();
					closeButton.onClick.AddListener(() =>
					{
						if (currentState == DialogState.Show)
						{
							OnCloseExternal();
						}
					});
				}
				if (fillCover != null)
				{
					fillCover.CloseButton.onClick.RemoveAllListeners();
				}
			}
			else if (flag)
			{
				closeButton.SetActive(isActive: false);
			}
		}

		private void AttachCloseExternalListener()
		{
			if (fillCover == null || !_allowCloseExternal)
			{
				return;
			}
			fillCover.CloseButton.onClick.AddListener(() =>
			{
				if (currentState == DialogState.Show)
				{
					OnCloseExternal();
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
				}
			});
		}

		private bool IfNeedCloseExternal()
		{
			DialogState dialogState = currentState;
			if (dialogState == DialogState.Show)
			{
				OnCloseExternal();
			}
			return dialogState == DialogState.Show;
		}

		protected virtual void OnCloseExternal()
		{
		}

		public void ChangeWindowSize(float width, float height, float messageLabelY, float buttonPositionY)
		{
			windowObject.transform.GetComponent<global::UnityEngine.RectTransform>().sizeDelta = new global::UnityEngine.Vector2
			{
				x = width,
				y = height
			};
		}

		protected virtual void OnFinishOpenAnimation()
		{
			currentState = DialogState.Show;
			try
			{
				OnFinishOpenAnimationCallback();
				if (ScreenManager.ExistsInstance)
				{
					global::UnityEngine.GameObject gameObject = transform.parent.gameObject;
					global::UnityEngine.GameObject layerObject = ScreenManager.Instance.GetLayerObject(DisplayLayerType.Layer_Overlay);
					if (gameObject != null && gameObject.Equals(layerObject))
					{
						ScreenManager.Instance.EnableTapScreenForce();
					}
				}
				global::System.Collections.IEnumerator enumerator = global::CP.SystemUtility.DelayCall(ScreenManager.Instance, AttachCloseExternalListener, 0.1f);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected virtual void OnFinishOpenAnimationCallback()
		{
			global::CP.SystemUtility.SafeCallback(this.OnOpen);
		}

		protected void DestroyMyself()
		{
			DisableAllColliders();
			OnFinishCloseAnimationCallback();
			OnClosed();
			currentState = DialogState.Closed;
			UnityEngine.Object.Destroy(gameObject);
		}

		protected void SleepMyself()
		{
			DisableAllColliders();
			OnFinishCloseAnimationCallback();
			OnClosed();
			currentState = DialogState.Closed;
			gameObject.SetActive(value: false);
		}

		public void Destroy()
		{
			switch (closeBehavior)
			{
			case CloseBehavior.Destroy:
				DestroyMyself();
				break;
			case CloseBehavior.Sleep:
				SleepMyself();
				break;
			}
		}

		private void ExitProcess()
		{
			DisableAllColliders();
			OnFinishCloseAnimationCallback();
			OnClosed();
			currentState = DialogState.Closed;
		}

		protected virtual void OnFinishCloseAnimationCallback()
		{
			global::CP.SystemUtility.SafeCallback(this.OnClose);
		}

		protected void SetActiveBackground(bool isActive)
		{
			if (fillCover != null)
			{
				fillCover.gameObject.SetActive(isActive);
			}
		}

		protected void SetupBackgroundGrayoutCover()
		{
			if (needBackgroundCover && fillCover == null)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsDialogFillCover");
				if (gameObject != null)
				{
					fillCover = global::CP.GameObjectUtility.Instantiate<UIPartsFillCover>(gameObject, transform, "fillCover");
					fillCover.transform.SetAsFirstSibling();
					fillCover.FillColor = ColorUtility.BLACK_ALPHA_0;
				}
			}
		}

		public void DestroyCover()
		{
			if (fillCover != null)
			{
				fillCover.gameObject.SetActive(value: false);
				fillCover = null;
			}
		}

		public void DisableCloseExternalOnly()
		{
			if (fillCover != null)
			{
				fillCover.CloseButton.interactable = false;
			}
		}

		protected virtual void Update()
		{
		}

		protected virtual void OnHardwareBackKeyProcess()
		{
		}

		public void ExecuteBackKeyProcess()
		{
			OnHardwareBackKeyProcess();
		}
	}
}
