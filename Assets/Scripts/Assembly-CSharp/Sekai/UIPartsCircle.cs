using UnityEngine;

namespace Sekai
{
	public class UIPartsCircle : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer[] circleRenderers;

		[global::UnityEngine.SerializeField]
		private float alpha;

		private global::UnityEngine.Color color;

		public void SetUp(global::UnityEngine.Color color)
		{
			global::UnityEngine.MeshRenderer[] array = circleRenderers;
			this.color = color;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].material.color = color;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Update()
		{
			float a = color.a;
			float num = alpha;
			if (a == num)
			{
				return;
			}
			global::UnityEngine.MeshRenderer[] array = circleRenderers;
			color.a = num;
			if (array.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Material[] materials = array[(nint)num2].materials;
				if (materials.Length >= 1)
				{
					long num4 = 0L;
					int num5 = 0;
					while (true)
					{
						materials[(nint)num4].SetColor("_TintColor", color);
						if (num5 + 1 >= materials.Length)
						{
							break;
						}
						num4 = (uint)(num5 + 1);
						num5++;
					}
				}
				if (num3 + 1 >= array.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}
	}
}
