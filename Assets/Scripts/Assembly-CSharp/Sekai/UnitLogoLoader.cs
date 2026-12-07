using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UnitLogoLoader : global::UnityEngine.MonoBehaviour
	{
		public enum LoadTiming
		{
			PreLoad,
			Awake,
			OnEnable,
			Manual
		}

		public enum Size
		{
			S,
			L,
			Manual
		}

		public enum Shape
		{
			Outline,
			NotOutline
		}

		[global::UnityEngine.SerializeField]
		private UnitType unitType;

		[global::UnityEngine.SerializeField]
		private Size size;

		[global::UnityEngine.SerializeField]
		private Shape shape;

		[global::UnityEngine.SerializeField]
		private LoadTiming timing;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage targetImage;

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, string> UnitNameDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, string>
		{
			{
				UnitType.piapro,
				"01_vs"
			},
			{
				UnitType.light_sound,
				"02_ln"
			},
			{
				UnitType.idol,
				"03_mj"
			},
			{
				UnitType.street,
				"04_vb"
			},
			{
				UnitType.theme_park,
				"05_ws"
			},
			{
				UnitType.school_refusal,
				"06_25"
			}
		};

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

		public Size LogoSize
		{
			get
			{
				return size;
			}
			set
			{
				size = value;
			}
		}

		public Shape LogoShape
		{
			get
			{
				return shape;
			}
			set
			{
				shape = value;
			}
		}

		public LoadTiming Timing
		{
			get
			{
				return timing;
			}
			set
			{
				timing = value;
			}
		}

		public global::UnityEngine.UI.RawImage TargetImage => targetImage;

		private static string GetSOutlinePath(UnitType unitType)
		{
			return "Common/LogoS_Outline/logo_unit_s_outline_" + UnitNameDictionary[unitType];
		}

		private void Awake()
		{
			if (timing == LoadTiming.Awake)
			{
				LoadForRuntime();
			}
		}

		private void OnEnable()
		{
			if (timing == LoadTiming.OnEnable)
			{
				LoadForRuntime();
			}
		}

		internal void LoadForRuntime()
		{
			if (targetImage == null)
			{
				targetImage = GetComponent<global::UnityEngine.UI.RawImage>();
				if (targetImage == null)
				{
					return;
				}
			}
			if (unitType == UnitType.none)
			{
				return;
			}
			switch (size)
			{
			case Size.S:
				targetImage.texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadResource<global::UnityEngine.Texture2D>(GetSOutlinePath(unitType));
				break;
			case Size.L:
			{
				Shape shape = this.shape;
				global::UnityEngine.UI.RawImage rawImage;
				AssetManager instance;
				object arg;
				string format;
				if (shape != Shape.NotOutline)
				{
					if (shape != Shape.Outline)
					{
						break;
					}
					rawImage = targetImage;
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
					arg = unitType;
					format = "Common/LogoL_Outline/logo_{0}";
				}
				else
				{
					rawImage = targetImage;
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
					arg = unitType;
					format = "Common/LogoL/logo_{0}";
				}
				rawImage.texture = instance.LoadResource<global::UnityEngine.Texture2D>(string.Format(format, arg));
				break;
			}
			}
			targetImage.SetNativeSize();
		}

		public void Load(UnitType unit, Size size = Size.S, Shape shape = Shape.Outline)
		{
			unitType = unit;
			this.size = size;
			this.shape = shape;
			LoadForRuntime();
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
