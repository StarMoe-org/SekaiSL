using System;
using CP;


using UnityEngine;

namespace Sekai
{
	public class AreaObjectAreaDecorationView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private AreaObjectOriginPosition originPosition;

		private ColorFader colorFader;

		private global::CP.OrderInLayerSetter[] renderOrders;

		private int drawOrder;

		

		private global::UnityEngine.Renderer[] spineRenderers;

		private int[] sortingOrderOffsets;

		public int DrawOrder => drawOrder;

		public AreaObjectOriginPosition OriginPosition => originPosition;

		public ColorFader ColorFader => colorFader;

		private void Awake()
		{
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
			bool flag = colorFader.Initialize();
			renderOrders = transform.GetComponentsInChildren<global::CP.OrderInLayerSetter>();
			
			
			
			
			int num = 0;
			long num2 = 0L;
			
			InitializeAnimation();
		}

		private void InitializeAnimation()
		{
			
			
			
		}

		public void PlayAnimation(string animationName, bool isLoop)
		{
			
			
			long num = 4L;
			
		}

		public void PauseAnimation()
		{
			
			
			long num = 4L;
			
		}

		public void ResumeAnimation(float timeScale = 1f)
		{
			
			
			long num = 4L;
			
		}

		public void SetDrawOrder(int orderInLayer)
		{
			global::UnityEngine.Renderer[] array = spineRenderers;
			drawOrder = orderInLayer;
			if (array != null)
			{
				for (long num = 0L; num < array.Length; num++)
				{
					if (array[(nint)num] != null)
					{
						global::UnityEngine.Renderer[] array2 = spineRenderers;
						if ((uint)num >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int[] array3 = sortingOrderOffsets;
						if ((uint)num >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Renderer renderer = array2[(nint)num];
						if (renderer is null)
						{
							throw new global::System.NullReferenceException();
						}
						renderer.sortingOrder = array3[(nint)num] + orderInLayer;
					}
					array = spineRenderers;
				}
			}
			global::CP.OrderInLayerSetter[] array4 = renderOrders;
			if (array4 != null)
			{
				int num2 = 0;
				long num3 = 0L;
				while (num2 < array4.Length)
				{
					array4[(nint)num3].OrderInLayer = orderInLayer;
					array4 = renderOrders;
					num2++;
					num3++;
				}
			}
		}
	}
}
