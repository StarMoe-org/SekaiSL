using UnityEngine;

namespace Sekai.Live
{
	public class LiveBundleBuildData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private float judgmentOffsetX;

		[global::UnityEngine.SerializeField]
		private float judgmentOffsetY;

		[global::UnityEngine.SerializeField]
		private int longNoteComboBeat;

		[global::UnityEngine.SerializeField]
		private int life;

		[global::UnityEngine.SerializeField]
		private int maxLife;

		[global::UnityEngine.SerializeField]
		private int dyingLife;

		[global::UnityEngine.SerializeField]
		private float cutinDelayTime;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ノーマルノーツ、ロングノーツ終点")]
		private float normalNoteOffsetX;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("フリック開始、フリック終点")]
		private float flickNoteOffsetX;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ノングノーツ開始")]
		private float longNoteOffsetX;

		[global::UnityEngine.SerializeField]
		private float flickDistance = 1f;

		private readonly float initLaneOffsetX = 1.25f;

		public float JudgmentOffsetX => judgmentOffsetX;

		public float JudgmentOffsetY => judgmentOffsetY;

		public int LongNoteComboBeat => longNoteComboBeat;

		public int Life => life;

		public int MaxLife => maxLife;

		public int DyingLife => dyingLife;

		public int CutinDelayTime
		{
			get
			{
				float num = cutinDelayTime;
				int result;
				if (num * 1000f == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num2 = num * 1000f;
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public float NormalNoteOffsetX
		{
			get
			{
				float num = normalNoteOffsetX;
				float num2 = normalNoteOffsetX;
				float num3 = initLaneOffsetX;
				return (num <= 0f) ? num3 : num2;
			}
			set
			{
				normalNoteOffsetX = value;
			}
		}

		public float FlickNoteOffsetX
		{
			get
			{
				float num = flickNoteOffsetX;
				float num2 = flickNoteOffsetX;
				float num3 = initLaneOffsetX;
				return (num <= 0f) ? num3 : num2;
			}
			set
			{
				flickNoteOffsetX = value;
			}
		}

		public float LongNoteOffsetX
		{
			get
			{
				float num = longNoteOffsetX;
				float num2 = longNoteOffsetX;
				float num3 = initLaneOffsetX;
				return (num <= 0f) ? num3 : num2;
			}
			set
			{
				longNoteOffsetX = value;
			}
		}

		public float FlickDistance
		{
			get
			{
				return flickDistance;
			}
			set
			{
				flickDistance = value;
			}
		}
	}
}
