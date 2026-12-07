using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.AddComponentMenu("SRF/UI/Style Component")]
	public class StyleComponent : global::SRF.SRMonoBehaviour
	{
		private Style _activeStyle;

		private StyleRoot _cachedRoot;

		private global::UnityEngine.UI.Graphic _graphic;

		private bool _hasStarted;

		private global::UnityEngine.UI.Image _image;

		private global::UnityEngine.UI.Selectable _selectable;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("StyleKey")]
		[global::UnityEngine.HideInInspector]
		private string _styleKey;

		public bool IgnoreImage;

		public string StyleKey
		{
			get
			{
				return _styleKey;
			}
			set
			{
				_styleKey = value;
				Refresh(invalidateCache: false);
			}
		}

		private void Start()
		{
			Refresh(invalidateCache: true);
			_hasStarted = true;
		}

		private void OnEnable()
		{
			if (_hasStarted)
			{
				Refresh(invalidateCache: false);
			}
		}

		public void Refresh(bool invalidateCache)
		{
			if (!string.IsNullOrEmpty(_styleKey))
			{
				if (isActiveAndEnabled)
				{
					if (_cachedRoot == null || invalidateCache)
					{
						_cachedRoot = GetStyleRoot();
					}
					string message;
					if (_cachedRoot == null)
					{
						message = "[StyleComponent] No active StyleRoot object found in parents.";
					}
					else
					{
						Style style = _cachedRoot.GetStyle(_styleKey);
						if (style != null)
						{
							_activeStyle = style;
							ApplyStyle();
							return;
						}
						object[] array = new object[1];
						string styleKey = _styleKey;
						if (styleKey != null)
						{
							array[0] = styleKey;
							message = string.Format("[StyleComponent] Style not found ({0})", array);
						}
						else
						{
							array[0] = styleKey;
							message = string.Format("[StyleComponent] Style not found ({0})", array);
						}
					}
					global::UnityEngine.Debug.LogWarning(message, this);
					_activeStyle = null;
				}
				else
				{
					_cachedRoot = null;
				}
			}
			else
			{
				_activeStyle = null;
			}
		}

		private StyleRoot GetStyleRoot()
		{
			global::UnityEngine.Transform transform = CachedTransform;
			int num = 101;
			StyleRoot componentInParent;
			while (true)
			{
				componentInParent = transform.GetComponentInParent<StyleRoot>();
				if (componentInParent != null)
				{
					transform = componentInParent.CachedTransform.parent;
				}
				if (num != 1)
				{
					if (!(componentInParent != null))
					{
						break;
					}
					if (componentInParent.enabled)
					{
						return componentInParent;
					}
					if (!(transform != null))
					{
						break;
					}
					num += -1;
					continue;
				}
				global::UnityEngine.Debug.LogWarning("Breaking Loop");
				break;
			}
			return componentInParent;
		}

		private void ApplyStyle()
		{
			if (_activeStyle == null)
			{
				return;
			}
			if (_graphic == null)
			{
				_graphic = GetComponent<global::UnityEngine.UI.Graphic>();
			}
			if (_selectable == null)
			{
				_selectable = GetComponent<global::UnityEngine.UI.Selectable>();
			}
			if (_image == null)
			{
				_image = GetComponent<global::UnityEngine.UI.Image>();
			}
			if (!IgnoreImage && _image != null)
			{
				Style activeStyle = _activeStyle;
				_image.sprite = activeStyle.Image;
			}
			if (_selectable != null)
			{
				global::UnityEngine.UI.Selectable selectable = _selectable;
				global::UnityEngine.Color selectedColor = selectable.colors.selectedColor;
				Style activeStyle2 = _activeStyle;
				float fadeDuration = selectable.colors.fadeDuration;
				global::UnityEngine.Color normalColor = activeStyle2.NormalColor;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
				Style activeStyle3 = _activeStyle;
				global::UnityEngine.Color hoverColor = activeStyle3.HoverColor;
				global::UnityEngine.Color activeColor = activeStyle3.ActiveColor;
				global::UnityEngine.UI.Selectable selectable2 = _selectable;
				global::UnityEngine.Color disabledColor = activeStyle3.DisabledColor;
				if (selectable2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				selectable2.colors = new global::UnityEngine.UI.ColorBlock
				{
					normalColor = normalColor,
					highlightedColor = hoverColor,
					pressedColor = activeColor,
					selectedColor = selectedColor,
					disabledColor = disabledColor,
					colorMultiplier = 1f,
					fadeDuration = fadeDuration
				};
				if (_graphic != null)
				{
					_graphic.color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
				}
			}
			else if (_graphic != null)
			{
				Style activeStyle4 = _activeStyle;
				_graphic.color = activeStyle4.NormalColor;
			}
		}

		private void SRStyleDirty()
		{
			if (CachedGameObject.activeInHierarchy)
			{
				Refresh(invalidateCache: true);
			}
			else
			{
				_cachedRoot = null;
			}
		}
	}
}
