using UnityEngine;

namespace Sekai.UI
{
	public class FontSetter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FontType _fontType;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _targetTextMesh;

		private void Awake()
		{
			Apply();
		}

		private void Apply()
		{
			global::Sekai.FontType fontType = _fontType;
			switch (fontType)
			{
			case global::Sekai.FontType.DB:
				_targetTextMesh.SetDefaultFontDB();
				break;
			default:
				global::UnityEngine.Debug.LogError($"invalid font type {fontType}");
				break;
			case global::Sekai.FontType.EB:
				_targetTextMesh.SetDefaultFontEB();
				break;
			}
		}
	}
}
