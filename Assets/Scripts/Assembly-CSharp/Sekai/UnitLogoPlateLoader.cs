using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UnitLogoPlateLoader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UnitType unitType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage targetImage;

		public UnitType UnitType
		{
			get
			{
				return unitType;
			}
			set
			{
				unitType = value;
			}
		}

		public global::UnityEngine.UI.RawImage TargetImage => targetImage;

		private static string GetPath(UnitType unitType)
		{
			return "Common/UnitLogoPlate/chr_tl_" + unitType;
		}

		private void LoadForRuntime()
		{
			if (targetImage == null)
			{
				targetImage = GetComponent<global::UnityEngine.UI.RawImage>();
				if (targetImage == null)
				{
					return;
				}
			}
			if (unitType != UnitType.none)
			{
				targetImage.texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadResource<global::UnityEngine.Texture2D>(GetPath(unitType));
			}
		}

		public void Load(UnitType unit)
		{
			unitType = unit;
			LoadForRuntime();
		}
	}
}
