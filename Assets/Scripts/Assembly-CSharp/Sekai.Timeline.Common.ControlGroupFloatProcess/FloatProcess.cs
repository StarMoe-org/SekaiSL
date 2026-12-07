using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.Extensions;
using Sekai.Timeline.Common.ArrangeOffset;
using Sekai.Timeline.Common.MoveOffset;
using Sekai.Timeline.Common.TimeSpan;
using UnityEngine;

namespace Sekai.Timeline.Common.ControlGroupFloatProcess
{
	[global::System.SerializableAttribute]
	public class FloatProcess : global::Sekai.Timeline.Common.IControlGroupProcess<float>, global::Sekai.Timeline.Common.ArrangeOffset.IArrangeOffset, global::Sekai.Timeline.Common.MoveOffset.IMoveOffset, global::Sekai.Timeline.Common.IDeepCopy<global::Sekai.Timeline.Common.ControlGroupFloatProcess.FloatProcess>
	{
		[global::UnityEngine.TooltipAttribute("適用する値のタイプ")]
		[global::UnityEngine.SerializeField]
		protected ValueType valueType;

		[global::UnityEngine.TooltipAttribute("適用する値のタイプがConstだった場合に使用する値")]
		[global::UnityEngine.SerializeField]
		protected float value;

		[global::UnityEngine.TooltipAttribute("適用する値のタイプがAnimationCurveだった場合に使用するカーブ")]
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.AnimationCurve curve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[global::UnityEngine.TooltipAttribute("適用する値のタイプがAnimationCurveだった場合にカーブを逆から適用するかどうか")]
		[global::UnityEngine.SerializeField]
		protected bool isInverse;

		[global::UnityEngine.TooltipAttribute("適用する値のタイプがAnimationCurveだった場合のカーブ適用位置の純粋なオフセット")]
		[global::UnityEngine.SerializeField]
		protected float offset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ArrangeOffsetの適用位置のタイプ")]
		protected global::Sekai.Timeline.Common.ArrangeOffset.ArrangeOffsetType arrangeOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("適用位置のタイプがArrangedByDivideの場合の、分割する1グループのサイズ")]
		protected int groupSize = 1;

		private global::System.Collections.Generic.List<float> _arrangeOffsets = new global::System.Collections.Generic.List<float>();

		[global::UnityEngine.TooltipAttribute("適用位置に付けるオフセットの時間変化のタイプ")]
		[global::UnityEngine.SerializeField]
		protected global::Sekai.Timeline.Common.MoveOffset.MoveOffsetType moveOffset;

		[global::UnityEngine.TooltipAttribute("時間的変化が1サイクルする間隔")]
		[global::UnityEngine.SerializeField]
		protected Sekai.Timeline.Common.TimeSpan.TimeSpan cycle = new Sekai.Timeline.Common.TimeSpan.TimeSpan();

		[global::UnityEngine.TooltipAttribute("適用位置のオフセットの分割数 1以下は分割せず滑らかなままだが2以上は分割される")]
		[global::UnityEngine.SerializeField]
		protected int divideAmount = 1;

		[global::UnityEngine.TooltipAttribute("OffsetTypeがBeginToEndの場合の、オフセットの開始値")]
		[global::UnityEngine.SerializeField]
		protected float begin;

		[global::UnityEngine.TooltipAttribute("OffsetTypeがBeginToEndの場合の、オフセットの終了値")]
		[global::UnityEngine.SerializeField]
		protected float end;

		[global::UnityEngine.TooltipAttribute("OffsetTypeがGraphの場合の、オフセット変化のグラフ")]
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.AnimationCurve graph = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		public ValueType ValueType => valueType;

		public float Value => value;

		public global::UnityEngine.AnimationCurve Curve => curve;

		public bool IsInverse => isInverse;

		public float BaseOffset => offset;

		public global::Sekai.Timeline.Common.ArrangeOffset.ArrangeOffsetType ArrangeOffsetType => arrangeOffset;

		public int DivideGroupSize => groupSize;

		public global::Sekai.Timeline.Common.MoveOffset.MoveOffsetType MoveOffsetType => moveOffset;

		public Sekai.Timeline.Common.TimeSpan.TimeSpan OffsetCycleTimeSpan => cycle;

		public int LoopApplyPositionDivideAmount => divideAmount;

		public float BeginOffset => begin;

		public float EndOffset => end;

		public global::UnityEngine.AnimationCurve GraphOffset => graph;

		public FloatProcess DeepCopy()
		{
			global::UnityEngine.AnimationCurve animationCurve = curve;
			global::UnityEngine.AnimationCurve animationCurve2 = ((animationCurve == null) ? null : new global::UnityEngine.AnimationCurve(animationCurve.keys));
			global::UnityEngine.AnimationCurve animationCurve3 = graph;
			global::UnityEngine.AnimationCurve animationCurve4 = ((animationCurve3 == null) ? null : new global::UnityEngine.AnimationCurve(animationCurve3.keys));
			FloatProcess floatProcess = new FloatProcess();
			floatProcess.valueType = valueType;
			float num = value;
			floatProcess.curve = animationCurve2;
			floatProcess.value = num;
			floatProcess.isInverse = isInverse;
			floatProcess.offset = offset;
			global::Sekai.Timeline.Common.ArrangeOffset.ArrangeOffsetType arrangeOffsetType = arrangeOffset;
			int num2 = groupSize;
			floatProcess.arrangeOffset = arrangeOffsetType;
			floatProcess.groupSize = num2;
			floatProcess.moveOffset = moveOffset;
			Sekai.Timeline.Common.TimeSpan.TimeSpan timeSpan = cycle;
			floatProcess.cycle = ((timeSpan == null) ? new Sekai.Timeline.Common.TimeSpan.TimeSpan() : timeSpan.DeepCopy());
			floatProcess.divideAmount = divideAmount;
			float num3 = begin;
			float num4 = end;
			floatProcess.begin = num3;
			floatProcess.end = num4;
			floatProcess.graph = animationCurve4;
			return floatProcess;
		}

		public void GetProcessResult(int groupCount, double loopedTime, global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<float> clipResult)
		{
			if (groupCount < 1 || loopedTime < 0.0 || rangeIndexes.IsNullOrEmpty())
			{
				return;
			}
			if (valueType != ValueType.Const)
			{
				global::System.Collections.Generic.List<float> arrangeOffsets = _arrangeOffsets;
				arrangeOffsets.Clear();
				global::Sekai.Timeline.Common.ArrangeOffset.ArrangeOffsetImpl.CalcOffsets(this, groupCount, rangeIndexes, arrangeOffsets);
				if (_arrangeOffsets.Count != rangeIndexes.Count)
				{
					return;
				}
				float num = global::Sekai.Timeline.Common.MoveOffset.MoveOffsetImpl.CalcOffset(this, (float)loopedTime);
				if (rangeIndexes.Count < 1)
				{
					return;
				}
				int num2 = 0;
				while (true)
				{
					float num3 = global::ReSekai.Decompiler.NativeImports.fmodf(num + _arrangeOffsets[num2] + offset + 1f, 1f);
					clipResult.Add(curve.Evaluate(isInverse ? (1f - num3) : num3));
					if (num2 + 1 >= rangeIndexes.Count)
					{
						break;
					}
					num2++;
				}
			}
			else
			{
				if (rangeIndexes.Count < 1)
				{
					return;
				}
				int num4 = 0;
				while (true)
				{
					clipResult.Add(value);
					if (num4 + 1 >= rangeIndexes.Count)
					{
						break;
					}
					num4++;
				}
			}
		}
	}
}
