using System;
using UnityEngine;
using uPalette.Runtime.Core.Model;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core
{
	[global::System.SerializableAttribute]
	public sealed class PaletteStore : global::UnityEngine.ScriptableObject
	{
		private static PaletteStore _instance;

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.Model.ColorPalette _colorPalette = new global::uPalette.Runtime.Core.Model.ColorPalette();

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.Model.GradientPalette _gradientPalette = new global::uPalette.Runtime.Core.Model.GradientPalette();

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.Model.CharacterStylePalette _characterStylePalette = new global::uPalette.Runtime.Core.Model.CharacterStylePalette();

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.Model.CharacterStyleTMPPalette _characterStyleTMPPalette = new global::uPalette.Runtime.Core.Model.CharacterStyleTMPPalette();

		[global::UnityEngine.SerializeField]
		private MissingEntryErrorLevel _missingEntryErrorLevel = MissingEntryErrorLevel.Warning;

		public global::uPalette.Runtime.Core.Model.Palette<global::UnityEngine.Color> ColorPalette => _colorPalette;

		public global::uPalette.Runtime.Core.Model.Palette<global::UnityEngine.Gradient> GradientPalette => _gradientPalette;

		public global::uPalette.Runtime.Core.Model.Palette<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle> CharacterStylePalette => _characterStylePalette;

		public global::uPalette.Runtime.Core.Model.Palette<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP> CharacterStyleTMPPalette => _characterStyleTMPPalette;

		public MissingEntryErrorLevel MissingEntryErrorLevel
		{
			get
			{
				return _missingEntryErrorLevel;
			}
			set
			{
				_missingEntryErrorLevel = value;
			}
		}

		public static PaletteStore Instance
		{
			get
			{
				if (_instance == null)
				{
#if UNITY_EDITOR
					_instance = LoadEditorAsset();
#else
					_instance = global::UnityEngine.ScriptableObject.CreateInstance<PaletteStore>();
#endif
				}
				return _instance;
			}
		}

		private void OnEnable()
		{
#if !UNITY_EDITOR
			_instance = this;
#endif
		}

#if UNITY_EDITOR
    private static PaletteStore LoadEditorAsset()
    {
        foreach (string guid in global::UnityEditor.AssetDatabase.FindAssets("t:PaletteStore", new[] { "Assets" }))
        {
            string path = global::UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            var store = global::UnityEditor.AssetDatabase.LoadAssetAtPath<PaletteStore>(path);
            if (store != null) return store;
        }
        return null;
    }
#endif
	}
}
