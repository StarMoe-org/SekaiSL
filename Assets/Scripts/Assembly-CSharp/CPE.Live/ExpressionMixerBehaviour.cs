using System;
using System.Collections.Generic;
using Sekai.Core;

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CPE.Live
{
	public class ExpressionMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		

		

		private ExpressionLipSyncExcludeShape _lipSyncExcludeShape;

		private global::System.Collections.Generic.Dictionary<int, (float, float)> _blendShapeWeights;

		private bool _isResetBlendShape;

		private global::UnityEngine.GameObject _bindingGameObject;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			
			
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			if (array == null || array.Length == 0)
			{
				return;
			}
			
			
			double time = Director.time;
			_blendShapeWeights.Clear();
			if (_isResetBlendShape)
			{
				
			}
			global::UnityEngine.Timeline.TimelineClip[] array2 = Clips;
			int num = 0;
			long num2 = 0L;
			bool flag = false;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = default;
			float num6 = default;
			bool isBlendShapeMute;
			while (true)
			{
				if (num < array2.Length)
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = array2[(nint)num2];
					ExpressionBehaviour behaviour = (timelineClip.asset as ExpressionClip).behaviour;
					float inputWeight = playable.GetInputWeight(num);
					if (!timelineClip.parentTrack.muted)
					{
						double start = timelineClip.start;
						double duration = timelineClip.duration;
						if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
						{
							global::System.Collections.Generic.List<global::CPE.Live.ExpressionPresetData.BlendShapeData>.Enumerator enumerator = behaviour.CharacterExpressionPresetData.expressionPresetData.BlendShapeDataProperty.GetEnumerator();
							while (true)
							{
								try
								{
									num5 = num3;
									num6 = num4;
									if (enumerator.MoveNext())
									{
										num5 = num3;
										num6 = num4;
										if (enumerator.Current == null)
										{
											throw new global::System.NullReferenceException();
										}
										float weight = enumerator.Current.Weight;
										global::System.Collections.Generic.Dictionary<int, (float, float)> blendShapeWeights = _blendShapeWeights;
										num5 = num3 + inputWeight * weight;
										num6 = inputWeight + num4;
										int blendShapeIndex = enumerator.Current.BlendShapeIndex;
										num5 = num3 + inputWeight * weight;
										num6 = inputWeight + num4;
										bool flag2 = blendShapeWeights.ContainsKey(blendShapeIndex);
										global::System.Collections.Generic.Dictionary<int, (float, float)> blendShapeWeights2 = _blendShapeWeights;
										int blendShapeIndex2 = enumerator.Current.BlendShapeIndex;
										if (flag2)
										{
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											(float, float) tuple = blendShapeWeights2[blendShapeIndex2];
											global::System.Collections.Generic.Dictionary<int, (float, float)> blendShapeWeights3 = _blendShapeWeights;
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											int blendShapeIndex3 = enumerator.Current.BlendShapeIndex;
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											(float, float) tuple2 = blendShapeWeights3[blendShapeIndex3];
											(float, float) tuple3 = default;
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											tuple3 = (num3 + inputWeight * weight + tuple.Item1, inputWeight + num4 + tuple2.Item2);
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											blendShapeWeights2[blendShapeIndex2] = tuple3;
										}
										else
										{
											(float, float) tuple4 = default;
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											tuple4 = (num3 + inputWeight * weight, inputWeight + num4);
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											num5 = num3 + inputWeight * weight;
											num6 = inputWeight + num4;
											blendShapeWeights2.Add(blendShapeIndex2, tuple4);
										}
										goto IL_063e;
									}
								}
								catch (global::System.Exception ex)
								{
									enumerator.Dispose();
									if (ex == null)
									{
										break;
									}
									throw;
								}
								enumerator.Dispose();
								num5 = num3;
								num6 = num4;
								break;
								IL_063e:
								num3 = 0f;
								num4 = 0f;
							}
							flag = true;
							num3 = num5;
							num4 = num6;
						}
						array2 = Clips;
						num2 = (uint)(num + 1);
						num++;
						continue;
					}
					isBlendShapeMute = false;
					break;
				}
				if (!flag)
				{
					isBlendShapeMute = false;
					break;
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, (float, float)> blendShapeWeight in _blendShapeWeights)
				{
					
				}
				if (_lipSyncExcludeShape != null)
				{
					_lipSyncExcludeShape.UpdateExclude();
				}
				isBlendShapeMute = true;
				break;
			}
			
		}

		private void SetupFromBindingObject()
		{
			if (Director == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TrackAsset parentTrack = Clips[0].parentTrack;
			ExpressionTrack expressionTrack = ((parentTrack is null) ? null : (parentTrack as ExpressionTrack));
			UnityEngine.Object genericBinding = Director.GetGenericBinding(expressionTrack);
			global::UnityEngine.GameObject gameObject = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
			if (!(gameObject == null) && !(gameObject == _bindingGameObject))
			{
				_bindingGameObject = gameObject;
				
				
			}
		}
	}
}
