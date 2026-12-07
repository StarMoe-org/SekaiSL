using Beebyte.Obfuscator;
using CP;

using UnityEngine;

namespace Sekai
{
	public class AreaObjectAreaItemView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private AreaSpriteRenderer[] bodySprites;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		[global::UnityEngine.SerializeField]
		private AreaObjectOriginPosition originPosition;

		private ColorFader colorFader;

		private string currentAnimationName = string.Empty;

		private float currentAnimationTime;

		private global::CP.OrderInLayerSetter[] renderOrders;

		private int drawOrder;

		public int DrawOrder => drawOrder;

		public AreaObjectOriginPosition OriginPosition => originPosition;

		public ColorFader ColorFader => colorFader;

		private void Awake()
		{
			renderOrders = transform.GetComponentsInChildren<global::CP.OrderInLayerSetter>();
			currentAnimationName = string.Empty;
			colorFader = null;
		}

		public void Initialize()
		{
			this.colorFader = gameObject.GetComponent<ColorFader>();
			if (this.colorFader == null)
			{
				this.colorFader = gameObject.AddComponent<ColorFader>();
			}
			this.colorFader.DefaultColor = ColorUtility.WHITE_ALPHA_1;
			ColorFader colorFader = this.colorFader;
			colorFader.IncludeChildren = true;
			colorFader.Initialize();
		}

		public void OnEnable()
		{
			if (animator != null)
			{
				animator.Play(currentAnimationName, 0, currentAnimationTime);
			}
		}

		public void OnDisable()
		{
			if (animator != null)
			{
				currentAnimationTime = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void SpawnAnimationLanding()
		{
		}

		public void PlayAnimation(string animationName, float normalizedStartTime, bool isLoop)
		{
			currentAnimationName = animationName;
			if (animator != null)
			{
				global::UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.loop)
				{
					if (!currentAnimatorStateInfo.IsName(animationName))
					{
						animator.Play(animationName, 0, normalizedStartTime);
					}
				}
				else
				{
					animator.Play(animationName, 0, normalizedStartTime);
				}
			}
			
			
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				
				
				
				num++;
				num2++;
			}
		}

		public void PauseAnimation()
		{
			if (animator != null)
			{
				animator.speed = 0f;
			}
			
			
			
			
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				
				
				num2++;
				num3++;
			}
		}

		public void ResumuAnimation(float timeScale = 1f)
		{
			if (animator != null)
			{
				animator.speed = timeScale;
			}
			
			
			
			
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				
				
				num2++;
				num3++;
			}
		}

		public void SetDrawOrder(int orderInLayer)
		{
			AreaSpriteRenderer[] array = bodySprites;
			drawOrder = orderInLayer;
			if (array != null && array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].SetOrderInLayerOfGroup(orderInLayer);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			
			
			global::CP.OrderInLayerSetter[] array3 = renderOrders;
			if (array3 == null)
			{
				return;
			}
			int num5 = array3.Length;
			if (num5 == 0 || num5 < 1)
			{
				return;
			}
			long num6 = 0L;
			int num7 = 0;
			while (true)
			{
				array3[(nint)num6].OrderInLayer = orderInLayer;
				if (num7 + 1 >= array3.Length)
				{
					break;
				}
				num6++;
				num7++;
			}
		}
	}
}
