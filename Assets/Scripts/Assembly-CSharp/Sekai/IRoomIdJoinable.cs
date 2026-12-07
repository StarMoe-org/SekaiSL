using System;

using UnityEngine;

namespace Sekai
{
	public interface IRoomIdJoinable
	{
		public enum ProgressReason
		{
			None,
			TemporarilyPause,
			TemporarilyResume
		}

		

		void Cancel();

		void Dispose();
	}
}
