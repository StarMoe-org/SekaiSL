using System;
using CP;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Text Mesh")]
	public class CustomTextMesh : global::TMPro.TextMeshProUGUI, ICustomText
	{
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string _fontAssetResourcePath;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string _materialPresetResourcePath;

		[global::UnityEngine.SerializeField]
		private bool useWordingKey = true;

		[global::UnityEngine.SerializeField]
		protected string wordingKey;

		[global::UnityEngine.SerializeField]
		protected uint maxValueUpToAutoSize;

		[global::UnityEngine.SerializeField]
		protected bool enableWidthScaleFit;

		private float originalScaleX = 1f;

		private bool isOriginalScaleXInitialized;

		private float lastRectWidth;

		private const float RECT_WIDTH_CHANGE_THRESHOLD = 0.01f;

		private string lastText;

		private object[] formatArgs;

		public string Text => text;

		public global::UnityEngine.RectTransform RectTransform => rectTransform;

		public float PreferredHeight => preferredHeight;

		public float FontSize
		{
			get
			{
				return m_fontSize;
			}
			set
			{
				fontSize = value;
			}
		}

		public string WordingKey
		{
			get
			{
				return wordingKey;
			}
			set
			{
				wordingKey = value;
			}
		}

		public bool UseWordingKey
		{
			get
			{
				return useWordingKey;
			}
			set
			{
				useWordingKey = value;
			}
		}

		private void ApplyAssetBundleFontSettings()
		{
			ApplyFontAsset();
			ApplyMaterialPreset();
		}

		private void ApplyFontAsset()
		{
			if (string.IsNullOrEmpty(_fontAssetResourcePath))
			{
				return;
			}
			global::TMPro.TMP_FontAsset tMP_FontAsset = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>(_fontAssetResourcePath);
			if (tMP_FontAsset == null)
			{
				object[] array = new object[2] { _fontAssetResourcePath, null };
				string hierarchyPath = global::CP.GameObjectUtility.GetHierarchyPath(transform);
				if (hierarchyPath != null)
				{
					array[1] = hierarchyPath;
					global::CP.LogUtility.LogError("FontAssetのロードに失敗しました path:{0} [{1}]", array);
				}
				else
				{
					array[1] = hierarchyPath;
					global::CP.LogUtility.LogError("FontAssetのロードに失敗しました path:{0} [{1}]", array);
				}
			}
			else
			{
				font = tMP_FontAsset;
			}
		}

		private void ApplyMaterialPreset()
		{
			if (string.IsNullOrEmpty(_materialPresetResourcePath))
			{
				return;
			}
			global::UnityEngine.Material material = global::UnityEngine.Resources.Load<global::UnityEngine.Material>(_materialPresetResourcePath);
			if (material == null)
			{
				object[] array = new object[2] { _materialPresetResourcePath, null };
				string hierarchyPath = global::CP.GameObjectUtility.GetHierarchyPath(transform);
				if (hierarchyPath != null)
				{
					array[1] = hierarchyPath;
					global::CP.LogUtility.LogError("MaterialPresetのロードに失敗しました path:{0} [{1}]", array);
				}
				else
				{
					array[1] = hierarchyPath;
					global::CP.LogUtility.LogError("MaterialPresetのロードに失敗しました path:{0} [{1}]", array);
				}
			}
			else
			{
				fontSharedMaterial = material;
			}
		}

		protected override void Start()
		{
			base.Start();
			InitializeOriginalScaleX();
			if (enableWidthScaleFit)
			{
				lastRectWidth = rectTransform.rect.width;
			}
			UpdateWordingText();
			ApplyFontAsset();
			ApplyMaterialPreset();
		}

		private void InitializeOriginalScaleX()
		{
			if (!isOriginalScaleXInitialized)
			{
				originalScaleX = rectTransform.localScale.x;
				isOriginalScaleXInitialized = true;
			}
		}

		public void UpdateWordingText()
		{
			if (useWordingKey && wordingKey != string.Empty)
			{
				object[] array = formatArgs;
				string format = global::Sekai.WordingManager.Get(wordingKey);
				if (array != null)
				{
					text = string.Format(format, formatArgs);
				}
				else
				{
					text = format;
				}
			}
		}

		public void SetWordingKey(string key)
		{
			wordingKey = key;
			formatArgs = null;
		}

		public void SetWordingText(string key)
		{
			wordingKey = key;
			formatArgs = null;
			UpdateWordingText();
		}

		public void SetWordingKey(string key, params object[] args)
		{
			wordingKey = key;
			formatArgs = args;
		}

		public void SetWordingText(string key, params object[] args)
		{
			wordingKey = key;
			formatArgs = args;
			UpdateWordingText();
		}

		public void SetDefaultFontDB()
		{
			font = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB SDF_Base");
		}

		public void SetDefaultFontEB()
		{
			font = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Base");
		}

		public new void SetText(string value, bool breakSpace = false)
		{
			text = ((!breakSpace) ? global::Sekai.UITextUtility.ChangeNonBreakingSpace(value) : value);
		}

		public void SetNumericReplaceIfExceedsThreshold(int value, int threshold, string replacement, bool breakSpace = false)
		{
			SetText((value <= threshold) ? ((int)value).ToString() : replacement, breakSpace);
		}

		public void SetActive(bool value)
		{
			enabled = value;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void SetMaterialOutlineColor(global::UnityEngine.Color newColor)
		{
			outlineColor = newColor;
		}

		public void UpdateMaxValueUpToAutoSize()
		{
			int length = this.text.Length;
			uint num = maxValueUpToAutoSize;
			bool flag = m_enableAutoSizing;
			bool enable;
			bool flag2;
			if (length > num)
			{
				if (!flag)
				{
					fontSizeMax = m_fontSize;
					string text = this.text.Substring(0, (int)maxValueUpToAutoSize);
					string text2 = this.text.Substring((int)maxValueUpToAutoSize);
					this.text = text;
					ForceMeshUpdate();
					global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
					this.text = text + text2;
				}
				enable = false;
				flag2 = true;
			}
			else
			{
				if (flag)
				{
					fontSize = m_fontSizeMax;
				}
				enable = true;
				flag2 = false;
			}
			EnableParentContentSizeFitter(enable);
			enableAutoSizing = flag2;
		}

		private void EnableParentContentSizeFitter(bool enable)
		{
			global::UnityEngine.UI.ContentSizeFitter componentInParent = GetComponentInParent<global::UnityEngine.UI.ContentSizeFitter>();
			if (componentInParent != null)
			{
				componentInParent.enabled = enable;
			}
		}

		public void ForceRebuildLayout()
		{
			ForceMeshUpdate();
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		}

		private float GetTextWidth()
		{
			float num;
			if (string.IsNullOrEmpty(text))
			{
				num = 0f;
			}
			else
			{
				global::UnityEngine.Vector3 localScale = rectTransform.localScale;
				float x = originalScaleX;
				rectTransform.localScale = new global::UnityEngine.Vector3
				{
					x = x,
					y = localScale.y,
					z = localScale.z
				};
				ForceMeshUpdate();
				global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
				num = preferredWidth;
				if (num <= 0f)
				{
					global::UnityEngine.Bounds bounds = textBounds;
					if (bounds.extents.x + bounds.extents.x > 0f)
					{
						global::UnityEngine.Bounds bounds2 = textBounds;
						num = bounds2.extents.x + bounds2.extents.x;
						rectTransform.localScale = localScale;
					}
					else
					{
						global::UnityEngine.Vector2 preferredValues = GetPreferredValues(text);
						if (!(preferredValues.x > 0f))
						{
							rectTransform.localScale = localScale;
						}
						else
						{
							num = preferredValues.x;
							rectTransform.localScale = localScale;
						}
					}
				}
				else
				{
					rectTransform.localScale = localScale;
				}
			}
			return num;
		}

		private void ResetScaleX(global::UnityEngine.Vector3 currentScale)
		{
			float num = originalScaleX;
			if (currentScale.x != num)
			{
				rectTransform.localScale = new global::UnityEngine.Vector3
				{
					x = num,
					y = currentScale.y,
					z = currentScale.z
				};
			}
		}

		private float CalculateScaleX(float textWidth, float rectWidth)
		{
			float num = originalScaleX;
			if (textWidth > rectWidth)
			{
				num = rectWidth / textWidth * num;
			}
			return num;
		}

		private bool IsWidthScaleFitEnabled()
		{
			return enableWidthScaleFit;
		}

		private bool IsValidRectWidth(float rectWidth)
		{
			return rectWidth > 0f;
		}

		private void UpdateWidthScaleFit()
		{
			InitializeOriginalScaleX();
			global::UnityEngine.Vector3 localScale = rectTransform.localScale;
			if (enableWidthScaleFit)
			{
				global::UnityEngine.Rect rect = rectTransform.rect;
				if (!(rect.width > 0f) || string.IsNullOrEmpty(text))
				{
					return;
				}
				float textWidth = GetTextWidth();
				if (!(textWidth <= 0f))
				{
					float num = originalScaleX;
					if (textWidth > rect.width)
					{
						num = rect.width / textWidth * num;
					}
					rectTransform.localScale = new global::UnityEngine.Vector3
					{
						x = num,
						y = localScale.y,
						z = localScale.z
					};
				}
			}
			else
			{
				ResetScaleX(localScale);
			}
		}

		private bool IsTextChanged()
		{
			return text != lastText;
		}

		private bool IsRectSizeChanged(float currentRectWidth)
		{
			return global::System.Math.Abs(currentRectWidth - lastRectWidth) > 0.01f;
		}

		private bool ShouldUpdateAutoSize(bool textChanged)
		{
			return maxValueUpToAutoSize != 0 && textChanged;
		}

		private bool ShouldUpdateWidthScaleFit(bool textChanged, bool rectSizeChanged)
		{
			bool flag = enableWidthScaleFit;
			return (textChanged || rectSizeChanged) && flag;
		}

		private void UpdateLastText()
		{
			lastText = text;
		}

		private void UpdateLastRectWidth(float currentRectWidth)
		{
			lastRectWidth = currentRectWidth;
		}

		private void LateUpdate()
		{
			bool flag = text != lastText;
			if (flag && maxValueUpToAutoSize != 0)
			{
				UpdateMaxValueUpToAutoSize();
			}
			if (enableWidthScaleFit)
			{
				global::UnityEngine.Rect rect = rectTransform.rect;
				float num = lastRectWidth;
				if (enableWidthScaleFit && (flag || global::System.Math.Abs(rect.width - num) > 0.01f))
				{
					UpdateWidthScaleFit();
				}
				if (global::System.Math.Abs(rect.width - num) > 0.01f)
				{
					lastRectWidth = rect.width;
				}
				if (flag)
				{
					lastText = text;
				}
			}
			else if (flag)
			{
				UpdateWidthScaleFit();
				lastText = text;
			}
		}
	}
}
