using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class AreaExpUnitCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public UnitUpdateExpResult UnitExpResult { get; set; }

			public global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> Characters { get; set; }
		}

		[global::UnityEngine.SerializeField]
		protected AreaExpUnitInformationSetter unitInfoSetter;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform expElemetRoot;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject elementPrefab;

		[global::UnityEngine.SerializeField]
		protected TweenScale contentTweenScale;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve gaugeAnimationCurve;

		protected ViewData data;

		protected int addExp;

		protected global::UnityEngine.RectTransform rectTransform;

		protected global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement> elements;

		private global::UnityEngine.MonoBehaviour executor;

		private int unitLevelMax;

		private int animCurrentExp;

		private int animCurrentLv;

		private global::System.Collections.IEnumerator gaugeAnimationCoroutine;

		private global::System.Action onFinishedAnimation;

		public ViewData Data => data;

		public void Setup(ViewData viewData)
		{
			executor = ScreenManager.Instance;
			rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			data = viewData;
			UpdateExpResult expResult = data.UnitExpResult.expResult;
			int beforeTotalExp = expResult.beforeTotalExp;
			addExp = expResult.afterTotalExp - beforeTotalExp;
			int lvMax = LevelUtility.GetLvMax("unit");
			ViewData viewData2 = data;
			unitLevelMax = lvMax;
			UnitUpdateExpResult unitExpResult = viewData2.UnitExpResult;
			UpdateExpResult expResult2 = unitExpResult.expResult;
			int beforeTotalExp2 = expResult2.beforeTotalExp;
			AreaExpUnitInformationSetter areaExpUnitInformationSetter = unitInfoSetter;
			animCurrentExp = beforeTotalExp2;
			animCurrentLv = expResult2.beforeLevel;
			areaExpUnitInformationSetter.SetupStatus(unitExpResult.UnitType, animCurrentLv, animCurrentExp);
			ClearElements();
			global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> characters = data.Characters;
			if (characters != null)
			{
				for (int num = 0; num < characters.Count; num++)
				{
					if (characters[num] != null)
					{
						AreaExpUnitExpElement areaExpUnitExpElement = global::CP.GameObjectUtility.Instantiate<AreaExpUnitExpElement>(elementPrefab, expElemetRoot);
						global::UnityEngine.RectTransform component = areaExpUnitExpElement.GetComponent<global::UnityEngine.RectTransform>();
						global::UnityEngine.Vector2 anchoredPosition = component.anchoredPosition;
						component.anchoredPosition = new global::UnityEngine.Vector2
						{
							x = (float)num * 84f,
							y = anchoredPosition.y
						};
						global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> characters2 = data.Characters;
						int count = characters2.Count;
						MasterGameCharacter masterGameCharacter = characters2[num];
						areaExpUnitExpElement.Setup(masterGameCharacter.id, (num == count + -1) ? addExp : 0, num);
						elements.Add(areaExpUnitExpElement);
					}
					characters = data.Characters;
				}
			}
			rectTransform.localScale = global::UnityEngine.Vector3.zero;
			gaugeAnimationCoroutine = null;
		}

		public void Play(global::System.Action onFinished)
		{
			executor.StartCoroutine(PlayCore(onFinished));
		}

		private global::System.Collections.IEnumerator PlayCore(global::System.Action onFinished)
		{
			rectTransform.DOScale(1f, 0.2f);
			yield return executor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.1f));
			global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement>.Enumerator enumerator = elements.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					((global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement>.Enumerator)enumerator).Current.Show();
					yield return executor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.1f));
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		public void AbsorbExp(global::System.Action onFinished)
		{
			executor.StartCoroutine(AbsoluteExpCore(onFinished));
		}

		private global::System.Collections.IEnumerator AbsoluteExpCore(global::System.Action onFinished)
		{
			onFinishedAnimation = onFinished;
			bool isFinishExp = false;
			foreach (AreaExpUnitExpElement element in elements)
			{
				if (element.Exp >= 0f)
				{
					element.CloseExp(() =>
					{
						isFinishExp = true;
					});
				}
			}
			while (!isFinishExp)
			{
				yield return null;
			}
			global::UnityEngine.Vector2 targetPos = new global::UnityEngine.Vector2
			{
				x = -144f,
				y = -20f
			};
			global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement>.Enumerator enumerator2 = elements.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					((global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement>.Enumerator)enumerator2).Current.PlayAddExpAnimation(targetPos, OnFinishElementExpAnimation);
					yield return StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.1f));
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		private void OnFinishElementExpAnimation()
		{
			contentTweenScale.Play(TweenBase.PlayDirection.Forward);
			if (gaugeAnimationCoroutine == null)
			{
				gaugeAnimationCoroutine = AnimateGauge();
				StartCoroutine(gaugeAnimationCoroutine);
			}
		}

		private global::System.Collections.IEnumerator AnimateGauge()
		{
			float targetTime = 0.5f;
			float time = 0f;
			float num = 0f;
			float num2 = 0.5f;
			do
			{
				float num3 = gaugeAnimationCurve.Evaluate(num / num2);
				UpdateExpResult expResult = data.UnitExpResult.expResult;
				int beforeTotalExp = expResult.beforeTotalExp;
				int afterTotalExp = expResult.afterTotalExp;
				AreaExpUnitCell areaExpUnitCell = this;
				float num8;
				if (!(num3 < 0f))
				{
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				int num9;
				if (num8 * ((float)afterTotalExp - (float)beforeTotalExp) + (float)beforeTotalExp == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num14;
					if (!(num3 < 0f))
					{
						float num10 = 1f;
						float num11 = num3;
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
					}
					else
					{
						num14 = 0f;
					}
					float num15 = num14 * ((float)afterTotalExp - (float)beforeTotalExp) + (float)beforeTotalExp;
					num9 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
				}
				areaExpUnitCell.animCurrentExp = num9;
				int lvMax = unitLevelMax;
				float num20;
				if (!(num3 < 0f))
				{
					float num16 = 1f;
					float num17 = num3;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				int exp;
				if (num20 * ((float)afterTotalExp - (float)beforeTotalExp) + (float)beforeTotalExp == float.PositiveInfinity)
				{
					exp = int.MinValue;
				}
				else
				{
					float num25;
					if (!(num3 < 0f))
					{
						float num21 = 1f;
						float num22 = num3;
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
						uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
					}
					else
					{
						num25 = 0f;
					}
					float num26 = num25 * ((float)afterTotalExp - (float)beforeTotalExp) + (float)beforeTotalExp;
					exp = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
				}
				int lvFromExp = LevelUtility.GetLvFromExp("unit", lvMax, exp);
				ViewData viewData = data;
				animCurrentLv = lvFromExp;
				UnitUpdateExpResult unitExpResult = viewData.UnitExpResult;
				unitInfoSetter.SetupStatus(unitExpResult.UnitType, animCurrentLv, animCurrentExp);
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
				num2 = targetTime;
				num = time;
			}
			while (num < num2);
			UnitUpdateExpResult unitExpResult2 = data.UnitExpResult;
			AreaExpUnitInformationSetter areaExpUnitInformationSetter = unitInfoSetter;
			UnitType unitType = unitExpResult2.UnitType;
			UpdateExpResult expResult2 = data.UnitExpResult.expResult;
			areaExpUnitInformationSetter.SetupStatus(unitType, expResult2.afterLevel, expResult2.afterTotalExp);
			global::CP.SystemUtility.SafeCallback(onFinishedAnimation);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close(global::System.Action onFinished)
		{
			rectTransform.DOScale(0f, 0.2f).OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		private void ClearElements()
		{
			global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement> list = elements;
			if (list != null)
			{
				foreach (AreaExpUnitExpElement item in list)
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
				global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement> list2 = elements;
				int count = list2.Count;
				list2.Clear();
			}
			else
			{
				elements = new global::System.Collections.Generic.List<global::Sekai.AreaExpUnitExpElement>();
			}
		}
	}
}
