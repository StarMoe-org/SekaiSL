using System.Linq;
using Sekai.Extensions;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class MeshFlareParaMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Playables.PlayableDirector _director;

		

		private global::UnityEngine.Timeline.TimelineClip[] _targetClips;

		private MeshFlareParaClip[] _meshFlareParaClips;

		private MeshFlareParaTrack _meshFlareParaTrack;

		private global::UnityEngine.Color _currentColor;

		private MeshFlareParaClip.MeshBlendMode _currentMeshFlareParaBlendMode;

		private float _currentTheta;

		private global::UnityEngine.Vector2 _currentTiling;

		private bool _currentZTest;

		private bool _currentEnableMultiBlend;

		

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			
			MeshFlareParaClip[] meshFlareParaClips = _meshFlareParaClips;
			if (meshFlareParaClips == null)
			{
				return;
			}
			int num = meshFlareParaClips.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			bool flag = false;
			while (true)
			{
				MeshFlareParaClip meshFlareParaClip = meshFlareParaClips[(nint)num2];
				if (!(meshFlareParaClip == null) && playable.GetInputWeight(num3) > 0f)
				{
					UpdateClipParam((int)_meshFlareParaTrack.MeshFlareParaTrackOrder, meshFlareParaClip);
					if (num2 + 1L == (uint)num)
					{
						return;
					}
					flag = true;
				}
				else if (num2 + 1L == (uint)num)
				{
					break;
				}
				meshFlareParaClips = _meshFlareParaClips;
				num2++;
				num3++;
			}
			if (!flag)
			{
				MeshFlareParaTrack meshFlareParaTrack = _meshFlareParaTrack;
				
				MeshFlareParaTrack meshFlareParaTrack2 = _meshFlareParaTrack;
				
			}
		}

		private void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				_meshFlareParaClips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<MeshFlareParaClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceColorBlend[] blends = _meshFlareParaClips.Select((MeshFlareParaClip c) => c.MeshFlareParaColor).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector3Blend[] blends2 = _meshFlareParaClips.Select((MeshFlareParaClip c) => c.MeshFlareParaPosition).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends3 = _meshFlareParaClips.Select((MeshFlareParaClip c) => c.MeshFlareParaRadius).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends4 = _meshFlareParaClips.Select((MeshFlareParaClip c) => c.MeshFlareParaTheta).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends5 = _meshFlareParaClips.Select((MeshFlareParaClip c) => c.MeshFlareParaTiling).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector3>.Setup(blends2, clips);
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends3, clips);
				bool flag4 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends4, clips);
				global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends5, clips);
			}
		}

		private void UpdateClipParam(int order, MeshFlareParaClip meshFlareParaClip)
		{
			{
				
			}
			global::UnityEngine.Playables.PlayableDirector director = _director;
			global::UnityEngine.Color color = meshFlareParaClip.MeshFlareParaColor.CalcBlend(director.time);
			if (_currentColor.r.Equals(color.r))
			{
				if (!_currentColor.g.Equals(color.g))
				{
					
					_currentColor = color;
				}
				else if (!_currentColor.b.Equals(color.b))
				{
					
					_currentColor = color;
				}
				else if (!_currentColor.a.Equals(color.a))
				{
					
					_currentColor = color;
				}
			}
			else
			{
				
				_currentColor = color;
			}
			MeshFlareParaClip.MeshBlendMode param = meshFlareParaClip.MeshFlareParaBlendMode.Param;
			if (!_currentMeshFlareParaBlendMode.Equals(param))
			{
				
				
				_currentMeshFlareParaBlendMode = param;
			}
			bool param2 = meshFlareParaClip.MeshFlareParaZTest.Param;
			if (_currentZTest != param2)
			{
				
				_currentZTest = param2;
			}
			global::UnityEngine.Playables.PlayableDirector director2 = _director;
			global::UnityEngine.Vector3 position = meshFlareParaClip.MeshFlareParaPosition.CalcBlend(director2.time);
			global::UnityEngine.Playables.PlayableDirector director3 = _director;
			global::UnityEngine.Vector2 scaleXY = meshFlareParaClip.MeshFlareParaRadius.CalcBlend(director3.time);
			
			global::UnityEngine.Playables.PlayableDirector director4 = _director;
			float num = meshFlareParaClip.MeshFlareParaTheta.CalcBlend(director4.time);
			if (!_currentTheta.Equals(num))
			{
				
				_currentTheta = num;
			}
			global::UnityEngine.Playables.PlayableDirector director5 = _director;
			global::UnityEngine.Vector2 vector = meshFlareParaClip.MeshFlareParaTiling.CalcBlend(director5.time);
			if (_currentTiling.x == vector.x)
			{
				if (_currentTiling.y != vector.y)
				{
					
					_currentTiling = vector;
				}
			}
			else
			{
				
				_currentTiling = vector;
			}
		}

		private void Disable(int order)
		{
			_currentMeshFlareParaBlendMode = MeshFlareParaClip.MeshBlendMode.Overwrite;
			_currentTheta = 0f;
			_currentColor = new global::UnityEngine.Color
			{
				a = 1f
			};
			
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			_currentZTest = false;
			_currentEnableMultiBlend = false;
			_currentTiling = one;
			
			
			
			
			
			
		}
	}
}
