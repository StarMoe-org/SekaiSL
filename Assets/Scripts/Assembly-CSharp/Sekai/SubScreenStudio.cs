using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class SubScreenStudio : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform contentRoot;

		protected global::UnityEngine.UI.CanvasScaler canvasScaler;

		protected global::UnityEngine.GameObject attachObject;

		protected IScreenInOutAnim screenAnim;

		protected virtual void Awake()
		{
			global::UnityEngine.UI.CanvasScaler component = ScreenManager.Instance.GetComponent<global::UnityEngine.UI.CanvasScaler>();
			canvasScaler = GetComponent<global::UnityEngine.UI.CanvasScaler>();
			canvasScaler.referenceResolution = component.referenceResolution;
			canvasScaler.matchWidthOrHeight = component.matchWidthOrHeight;
		}

		public virtual void Initialize()
		{
		}

		public virtual void AttachObject(global::UnityEngine.GameObject attachObject)
		{
			bool flag = this.attachObject == null;
			this.attachObject = attachObject;
			this.attachObject.transform.parent = contentRoot;
			if (!flag)
			{
				return;
			}
			global::UnityEngine.Canvas[] componentsInChildren = attachObject.GetComponentsInChildren<global::UnityEngine.Canvas>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].gameObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer("UI"), needSetChildren: false);
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Enable()
		{
			gameObject.SetActive(value: true);
		}

		public void Disable()
		{
			gameObject.SetActive(value: false);
		}

		public void Destroy()
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}

		public void FadeIn()
		{
			screenAnim = CreateAlphaAnimation(0f, 1f, includeChild: true);
			screenAnim.Play(null);
		}

		public void FadeOut()
		{
			screenAnim = CreateAlphaAnimation(1f, 0f, includeChild: true);
			screenAnim.Play(null);
		}

		private IScreenInOutAnim CreateAlphaAnimation(float start, float target, bool includeChild)
		{
			ScreenAlphaInOut component = contentRoot.gameObject.GetComponent<ScreenAlphaInOut>();
			if (component == null)
			{
				ScreenAlphaInOut screenAlphaInOut = contentRoot.gameObject.AddComponent<ScreenAlphaInOut>();
				screenAlphaInOut.Setup(contentRoot.gameObject);
				screenAlphaInOut.IncludeChild = includeChild;
				screenAlphaInOut.SetValue(start, target);
				return screenAlphaInOut;
			}
			component.Setup(contentRoot.gameObject);
			component.IncludeChild = includeChild;
			component.SetValue(start, target);
			return component;
		}
	}
}
