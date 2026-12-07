using UnityEngine;

namespace Sekai
{
	public class AreaObjectStaticView : global::UnityEngine.MonoBehaviour
	{
		public class ViewContainer
		{
			public ColorFader Fader { get; set; }

			public global::UnityEngine.GameObject ContainerObj { get; set; }

			public ICustomSpriteRenderer[] MainSprites { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject containerParent;

		private ViewContainer viewContainer;

		public bool IsInitializedView => viewContainer != null;

		protected void Awake()
		{
		}

		protected void Start()
		{
		}

		public void Create(global::UnityEngine.GameObject conentRoot)
		{
			containerParent = conentRoot;
			SetUp();
		}

		public void SetUp()
		{
			AddViewContainer(containerParent.transform);
		}

		private void AddViewContainer(global::UnityEngine.Transform findTrans)
		{
			if (findTrans != null)
			{
				this.viewContainer = new ViewContainer();
				this.viewContainer.ContainerObj = findTrans.gameObject;
				ViewContainer viewContainer = this.viewContainer;
				viewContainer.Fader = viewContainer.ContainerObj.GetComponent<ColorFader>();
				this.viewContainer.MainSprites = findTrans.GetComponentsInChildren<ICustomSpriteRenderer>();
			}
		}

		public void SetDrawOrder(int orderInLayer)
		{
			ViewContainer viewContainer = this.viewContainer;
			if (viewContainer == null)
			{
				return;
			}
			ICustomSpriteRenderer[] mainSprites = viewContainer.MainSprites;
			if (mainSprites.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				mainSprites[(nint)num].SetOrderInLayerOfGroup(orderInLayer);
				if (num2 + 1 >= mainSprites.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
