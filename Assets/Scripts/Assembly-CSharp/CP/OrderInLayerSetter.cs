using UnityEngine;

namespace CP
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Renderer))]
	[global::UnityEngine.ExecuteInEditMode]
	public class OrderInLayerSetter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string layerName = "Default";

		[global::UnityEngine.SerializeField]
		private int orderInLayer;

		public string LayerName
		{
			get
			{
				return layerName;
			}
			set
			{
				layerName = value;
				global::UnityEngine.Renderer[] components = GetComponents<global::UnityEngine.Renderer>();
				if (components.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					components[(nint)num].sortingLayerName = layerName;
					if (num2 + 1 >= components.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		public int OrderInLayer
		{
			get
			{
				return orderInLayer;
			}
			set
			{
				orderInLayer = value;
				global::UnityEngine.Renderer[] components = GetComponents<global::UnityEngine.Renderer>();
				if (components.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					components[(nint)num].sortingOrder = orderInLayer;
					if (num2 + 1 >= components.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		private void Awake()
		{
			LayerName = layerName;
			OrderInLayer = orderInLayer;
		}

		private void OnValidate()
		{
			LayerName = layerName;
			OrderInLayer = orderInLayer;
		}
	}
}
