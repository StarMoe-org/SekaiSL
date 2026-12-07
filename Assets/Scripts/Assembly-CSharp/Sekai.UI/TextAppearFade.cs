using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(CustomTextMesh))]
	public class TextAppearFade : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private float textWait = 0.125f;

		private CustomTextMesh textMesh;

		private global::UnityEngine.Color32 baseColor;

		public void Initialize(string message)
		{
			textMesh = GetComponent<CustomTextMesh>();
			textMesh.text = message;
			baseColor = textMesh.color;
			HideAll();
		}

		public void ShowAll()
		{
			Reset();
			global::TMPro.TMP_CharacterInfo[] characterInfo = textMesh.textInfo.characterInfo;
			int num = characterInfo.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ChangeColor(characterInfo[(nint)num2], byte.MaxValue);
				int num4 = characterInfo.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		public void HideAll()
		{
			Reset();
			global::TMPro.TMP_CharacterInfo[] characterInfo = textMesh.textInfo.characterInfo;
			int num = characterInfo.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ChangeColor(characterInfo[(nint)num2], 0);
				int num4 = characterInfo.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Play(global::System.Threading.CancellationTokenSource cancellationTokenSource)
		{
			HideAll();
			global::TMPro.TMP_CharacterInfo[] characterInfo = textMesh.textInfo.characterInfo;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				global::TMPro.TMP_CharacterInfo[] array = characterInfo;
				int num4 = array.Length;
				if (num2 >= num4)
				{
					return;
				}
				if ((uint)num2 >= (uint)num4)
				{
					break;
				}
				global::TMPro.TMP_CharacterInfo characterInfo2 = array[(nint)num3];
				float waitTime = 0f;
				float num5 = 0f;
				while (true)
				{
					float num6 = textWait;
					if (!(num5 < num6))
					{
						break;
					}
					global::TMPro.TMP_CharacterInfo characterInfo3 = characterInfo2;
					TextAppearFade textAppearFade = this;
					float num7 = num5 / num6 * 255f;
					textAppearFade.ChangeColor(characterInfo3, (byte)(((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) & 0xFF));
					await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationTokenSource.Token);
					float num8 = waitTime;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					waitTime = num8 + deltaTime;
					num5 = num8 + deltaTime;
				}
				ChangeColor(characterInfo2, byte.MaxValue);
				int num9 = num;
				num = num9 + 1;
				num2 = num9 + 1;
				num3 = (uint)(num9 + 1);
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeOutAll(float duration)
		{
			await textMesh.DOFade(0f, duration).ToAwaiter();
		}

		private void ChangeColor(global::TMPro.TMP_CharacterInfo characterInfo, byte alpha)
		{
			if (!characterInfo.isVisible)
			{
				return;
			}
			global::UnityEngine.Color32[] colors = textMesh.textInfo.meshInfo[characterInfo.materialReferenceIndex].colors32;
			baseColor.a = alpha;
			int num = characterInfo.vertexIndex;
			long num2 = 0L;
			while (true)
			{
				int num3 = colors.Length;
				if ((uint)((uint)characterInfo.vertexIndex + num2) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				colors[num] = baseColor;
				if (num2 + 1L == 4L)
				{
					break;
				}
				num2++;
				num++;
			}
			textMesh.UpdateVertexData(global::TMPro.TMP_VertexDataUpdateFlags.Colors32);
		}

		private void Reset()
		{
			textMesh.ForceMeshUpdate();
			textMesh.alpha = 1f;
		}
	}
}
