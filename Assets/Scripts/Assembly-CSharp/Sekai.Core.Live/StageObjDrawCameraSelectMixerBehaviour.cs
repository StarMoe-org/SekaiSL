using System.Linq;
using CP;
using Sekai.Timeline.Common;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class StageObjDrawCameraSelectMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private StageObjDrawCameraSelectClip[] _clips;

		private StageObjDrawCameraSelectController _stageObjDrawCameraSelectController;

		public void Initialize(StageObjDrawCameraSelectController stageObjDrawCameraSelectController, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				_clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<StageObjDrawCameraSelectClip>().ToArray();
			}
			_stageObjDrawCameraSelectController = stageObjDrawCameraSelectController;
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (_stageObjDrawCameraSelectController == null)
			{
				global::CP.LogUtility.LogError($"[NullReferenceException] Target({_stageObjDrawCameraSelectController.GetType()}) is null");
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			int currentClipIndex = playable.GetCurrentClipIndex();
			StageObjDrawCameraSelectController stageObjDrawCameraSelectController = _stageObjDrawCameraSelectController;
			if ((uint)currentClipIndex >> 31 << 31 == 0)
			{
				ProcessStageObjHidden(currentClipIndex, stageObjDrawCameraSelectController);
			}
			else
			{
				ObjectDisplayCameraLayerUtility.SetLayer(DisplayCameraLayerKinds.Both, stageObjDrawCameraSelectController.gameObject);
			}
		}

		private void ProcessStageObjHidden(int currentClipIndex, StageObjDrawCameraSelectController controller)
		{
			ObjectDisplayCameraLayerUtility.SetLayer(_clips[currentClipIndex].DisplayCameraLayerKind, controller.gameObject);
		}
	}
}
