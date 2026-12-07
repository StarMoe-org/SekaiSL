using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.Extensions;
using Sekai.Timeline.Common.ArrangeOffset;
using Sekai.Timeline.Common.MoveOffset;
using Sekai.Timeline.Common.TimeSpan;
using UnityEngine;

namespace Sekai.Timeline.Common.ControlGroupColorProcess
{
	[global::System.SerializableAttribute]
	public class ColorProcess : global::Sekai.Timeline.Common.IControlGroupProcess<global::UnityEngine.Color>, global::Sekai.Timeline.Common.ArrangeOffset.IArrangeOffset, global::Sekai.Timeline.Common.MoveOffset.IMoveOffset, global::Sekai.Timeline.Common.IDeepCopy<global::Sekai.Timeline.Common.ControlGroupColorProcess.ColorProcess>
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("適用する色のタイプ")]
		protected ColorType colorType;

		[global::UnityEngine.TooltipAttribute("適用する色のタイプがColorだった場合に使用する色")]
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.TooltipAttribute("適用する色のタイプがGradientだった場合に使用するグラデーション")]
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Gradient gradient = new global::UnityEngine.Gradient();

		[global::UnityEngine.TooltipAttribute("適用する色のタイプがGradientだった場合にグラデーションを逆から適用するかどうか")]
		[global::UnityEngine.SerializeField]
		protected bool isInverse;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("適用する色のタイプがGradientだった場合のグラデーション適用位置の純粋なオフセット")]
		protected float offset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ArrangeOffsetの適用位置のタイプ")]
		protected global::Sekai.Timeline.Common.ArrangeOffset.ArrangeOffsetType arrangeOffset;

		[global::UnityEngine.TooltipAttribute("適用位置のタイプがArrangedByDivideの場合の、分割する1グループのサイズ")]
		[global::UnityEngine.SerializeField]
		protected int groupSize = 1;

		private global::System.Collections.Generic.List<float> _arrangeOffsets = new global::System.Collections.Generic.List<float>();

		[global::UnityEngine.TooltipAttribute("適用位置に付けるオフセットの時間変化のタイプ")]
		[global::UnityEngine.SerializeField]
		protected global::Sekai.Timeline.Common.MoveOffset.MoveOffsetType moveOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("時間的変化が1サイクルする間隔")]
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

		public ColorType ColorType => colorType;

		public global::UnityEngine.Color Color => color;

		public global::UnityEngine.Gradient Gradient => gradient;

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

		public ColorProcess DeepCopy()
		{
			global::UnityEngine.Gradient gradient;
			if (this.gradient != null)
			{
				gradient = new global::UnityEngine.Gradient();
				gradient.SetKeys(this.gradient.colorKeys, this.gradient.alphaKeys);
			}
			else
			{
				gradient = null;
			}
			global::UnityEngine.AnimationCurve animationCurve = graph;
			global::UnityEngine.AnimationCurve animationCurve2 = ((animationCurve == null) ? null : new global::UnityEngine.AnimationCurve(animationCurve.keys));
			ColorProcess colorProcess = new ColorProcess();
			colorProcess.colorType = colorType;
			global::UnityEngine.Color color = this.color;
			colorProcess.gradient = gradient;
			colorProcess.color = color;
			colorProcess.isInverse = isInverse;
			colorProcess.offset = offset;
			global::Sekai.Timeline.Common.ArrangeOffset.ArrangeOffsetType arrangeOffsetType = arrangeOffset;
			int num = groupSize;
			colorProcess.arrangeOffset = arrangeOffsetType;
			colorProcess.groupSize = num;
			colorProcess.moveOffset = moveOffset;
			Sekai.Timeline.Common.TimeSpan.TimeSpan timeSpan = cycle;
			colorProcess.cycle = ((timeSpan == null) ? new Sekai.Timeline.Common.TimeSpan.TimeSpan() : timeSpan.DeepCopy());
			colorProcess.divideAmount = divideAmount;
			float num2 = begin;
			float num3 = end;
			colorProcess.begin = num2;
			colorProcess.end = num3;
			colorProcess.graph = animationCurve2;
			return colorProcess;
		}

		public void GetProcessResult(int groupCount, double loopedTime, global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<global::UnityEngine.Color> clipResult)
		{
			if (groupCount < 1 || loopedTime < 0.0 || rangeIndexes.IsNullOrEmpty())
			{
				return;
			}
			if (colorType != ColorType.Color)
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
					clipResult.Add(gradient.Evaluate(isInverse ? (1f - num3) : num3));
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
					clipResult.Add(color);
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
