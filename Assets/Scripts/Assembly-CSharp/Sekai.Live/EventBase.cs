using System;
using CP;
using Newtonsoft.Json;

namespace Sekai.Live
{
	public class EventBase
	{
		public MusicScoreInfo MusicScoreInfo { get; protected set; }

		public EventState State { get; protected set; }

		public float OffsetJudgeTime { get; protected set; }

		public EventBase([global::Newtonsoft.Json.JsonPropertyAttribute("MusicScoreInfo")] MusicScoreInfo info)
		{
			MusicScoreInfo = info;
			State = EventState.Wait;
		}

		public void ResetEvent()
		{
			State = EventState.Wait;
			OffsetJudgeTime = 0f;
		}

		public virtual void Update(MusicScoreInfo currentFrameInfo, global::System.Action<global::Sekai.Live.EventBase> resultCallback)
		{
			if (State != EventState.Done)
			{
				float time = MusicScoreInfo.time;
				if (time <= currentFrameInfo.time)
				{
					State = EventState.Done;
					OffsetJudgeTime = currentFrameInfo.time - time;
					global::CP.SystemUtility.SafeCallback(resultCallback, this);
				}
			}
		}
	}
}
