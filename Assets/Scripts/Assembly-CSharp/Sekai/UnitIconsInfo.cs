using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UnitIconsInfo : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class UnitIconInfo
		{
			public UnitType Unit;

			public string SpriteName;
		}

		[global::UnityEngine.SerializeField]
		private UnitIconInfo[] unitIconInfos;

		public void SetSprite(UnitType unitType, global::Sekai.UI.CustomImage customImage)
		{
			customImage.SpriteName = GetSpriteName(unitType);
			customImage.SetActive(active: true);
		}

		public string GetSpriteName(UnitType unitType)
		{
			UnitIconInfo[] array = unitIconInfos;
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				UnitIconInfo unitIconInfo;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					unitIconInfo = array[(nint)num3];
					if (unitIconInfo.Unit == unitType)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return string.Empty;
				}
				return unitIconInfo.SpriteName;
			}
			return string.Empty;
		}
	}
}
