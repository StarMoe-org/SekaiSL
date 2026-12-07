using System;
using System.Collections.Generic;
using System.Diagnostics;
using CP;
using Sekai.Rendering.Utility.System;
using Sekai.Scripts.Live.CutIn;
using UnityEngine;

namespace Sekai.Core.Live.Component
{
	[global::UnityEngine.ExecuteAlways]
	public class CutInController : global::UnityEngine.MonoBehaviour
	{
		private struct CutInTimeSpan
		{
			public double Start;

			public double End;

			public CutInTimeSpan(double start, double end)
			{
				this.Start = start;
				this.End = end;
			}

			public bool Contains(double x)
			{
				if (!(Start <= x))
				{
					return false;
				}
				return End > x;
			}
		}

		public enum PlayerType
		{
			Main,
			CutIn
		}

		

		

		private global::Sekai.Core.Live.CutInClip _currentCutIn;

		private bool[] _isUseSubCameraArray;

		public static CutInController Instance { get; private set; }

		private global::Sekai.Scripts.Live.CutIn.CutInTransition Transition => global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance;

		private bool IsRegisteredTimeline
		{
			get
			{
				
				return false;
			}
		}

		private void Awake()
		{
			Setup();
		}

		private void OnEnable()
		{
			Setup();
		}

		private void Setup()
		{
			Instance = this;
		}

		

		

		public void BeginCutIn(global::Sekai.Core.Live.CutInClip clip, double time)
		{
			SetTransition(new global::UnityEngine.Color
			{
				a = 1f
			}, 0f);
			if (!IsRegisteredTimeline)
			{
				return;
			}
			OnSuppressSpringBoneUpdate(PlayerType.CutIn, offscreenSimulate: false, clip.CutinIndex);
			
			
			{
				
			}
		}

		public void EndCutIn(double time)
		{
			SetTransition(new global::UnityEngine.Color
			{
				a = 1f
			}, 0f);
			if (IsRegisteredTimeline)
			{
				OnSuppressSpringBoneUpdate(PlayerType.Main, offscreenSimulate: false);
				
				
				global::Sekai.Core.Live.CutInClip currentCutIn = _currentCutIn;
				
				
				_currentCutIn = null;
			}
		}

		public void OnSuppressSpringBoneUpdate(PlayerType playerType, bool offscreenSimulate, int id = -1)
		{
			
			
			if (offscreenSimulate)
			{
				
			}
		}

		public void OnUpdateCutIn(double globalTime, global::Sekai.Core.Live.CutInClip clip)
		{
			float entryTransitionInDuration = clip.EntryTransitionInDuration;
			float entryTransitionOutDuration = clip.EntryTransitionOutDuration;
			double start = clip.Start;
			double duration = clip.Duration;
			float exitTransitionInDuration = clip.ExitTransitionInDuration;
			float exitTransitionOutDuration = clip.ExitTransitionOutDuration;
			float r;
			float g;
			float b;
			float a;
			double num;
			if (globalTime - start >= (double)(-entryTransitionInDuration) && globalTime - start < 0.0)
			{
				r = clip.EntryTransitionColor.r;
				g = clip.EntryTransitionColor.g;
				b = clip.EntryTransitionColor.b;
				a = clip.EntryTransitionColor.a;
				num = (globalTime - start - (double)(-entryTransitionInDuration)) / (0.0 - (double)(-entryTransitionInDuration)) + 0.0;
			}
			else if (globalTime - start >= 0.0 && globalTime - start < (double)entryTransitionOutDuration)
			{
				r = clip.EntryTransitionColor.r;
				g = clip.EntryTransitionColor.g;
				b = clip.EntryTransitionColor.b;
				a = clip.EntryTransitionColor.a;
				num = 1.0 - (globalTime - start) / (double)entryTransitionOutDuration;
			}
			else if (duration - (double)exitTransitionInDuration <= globalTime - start && duration > globalTime - start)
			{
				r = clip.ExitTransitionColor.r;
				g = clip.ExitTransitionColor.g;
				b = clip.ExitTransitionColor.b;
				a = clip.ExitTransitionColor.a;
				num = (globalTime - start - (duration - (double)exitTransitionInDuration)) / (duration - (duration - (double)exitTransitionInDuration)) + 0.0;
			}
			else if (duration <= globalTime - start)
			{
				if (!(duration + (double)exitTransitionOutDuration > globalTime - start))
				{
					r = 0f;
					g = 0f;
					b = 0f;
					a = 1f;
					num = 0.0;
				}
				else
				{
					r = clip.ExitTransitionColor.r;
					g = clip.ExitTransitionColor.g;
					b = clip.ExitTransitionColor.b;
					a = clip.ExitTransitionColor.a;
					num = 1.0 - (globalTime - start - duration) / (duration + (double)exitTransitionOutDuration - duration);
				}
			}
			else
			{
				r = 0f;
				g = 0f;
				b = 0f;
				a = 1f;
				num = 0.0;
			}
			SetTransition(new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			}, (float)num);
		}

		[global::System.Diagnostics.ConditionalAttribute("PROJECT_3D")]
		public void ClearTransitionColor()
		{
			if (!global::UnityEngine.Application.isPlaying)
			{
				global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.Color = new global::UnityEngine.Color
				{
					a = 1f
				};
				global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.Transition = 0f;
			}
		}

		private double Remap(double x, double a, double b, double c, double d)
		{
			return (x - a) / (b - a) * (d - c) + c;
		}

		private void SetTransition(global::UnityEngine.Color color, float alpha)
		{
			global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.Color = color;
			global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.Transition = alpha;
		}

		public void SetIsUseSubCameraArray(bool[] isUseArray)
		{
			_isUseSubCameraArray = isUseArray;
		}
	}
}
