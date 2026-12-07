using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class TextUpdateClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private new int duration = 5;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private string text;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int textOverwriteModeIndex;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int countStartNum;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int countLimitNum = 100;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool isLoop;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int digit = 1;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private TextUpdateTrack parentTrack;

		public int Duration
		{
			get
			{
				return duration;
			}
			set
			{
				duration = value;
			}
		}

		public string Text
		{
			get
			{
				return text;
			}
			set
			{
				text = value;
			}
		}

		public int TextOverwriteModeIndex
		{
			get
			{
				return textOverwriteModeIndex;
			}
			set
			{
				textOverwriteModeIndex = value;
			}
		}

		public int CountStartNum
		{
			get
			{
				return countStartNum;
			}
			set
			{
				countStartNum = value;
			}
		}

		public int CountLimitNum
		{
			get
			{
				return countLimitNum;
			}
			set
			{
				countLimitNum = value;
			}
		}

		public bool IsLoop
		{
			get
			{
				return isLoop;
			}
			set
			{
				isLoop = value;
			}
		}

		public int Digit
		{
			get
			{
				return digit;
			}
			set
			{
				digit = value;
			}
		}

		public TextUpdateTrack ParentTrack
		{
			get
			{
				return parentTrack;
			}
			set
			{
				parentTrack = value;
			}
		}

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.SpeedMultiplier;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph);
		}
	}
}
