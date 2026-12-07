using System;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public static class MusicScoreMakerInputUtility
	{
		public static bool IsInputStarted()
		{
			if (UnityEngine.Input.GetMouseButtonDown(0))
			{
				return true;
			}
			if (UnityEngine.Input.GetMouseButtonDown(1))
			{
				return true;
			}
			if (UnityEngine.Input.touchCount < 1)
			{
				return false;
			}
			int num = 0;
			int touchCount;
			try
			{
				while (true)
				{
					touchCount = UnityEngine.Input.touchCount;
					if (num >= touchCount)
					{
						return num < touchCount;
					}
					if (UnityEngine.Input.GetTouch(num).phase == global::UnityEngine.TouchPhase.Began)
					{
						break;
					}
					num++;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.ArgumentException)
				{
					return false;
				}
				throw ex;
			}
			return num < touchCount;
		}

		public static bool IsInputEnded()
		{
			if (!UnityEngine.Input.GetMouseButtonUp(0))
			{
				if (UnityEngine.Input.GetMouseButtonUp(1))
				{
					return true;
				}
				if (UnityEngine.Input.touchCount != 0)
				{
					int num = 0;
					try
					{
						while (num < UnityEngine.Input.touchCount)
						{
							global::UnityEngine.Touch touch = UnityEngine.Input.GetTouch(num);
							if (touch.phase == global::UnityEngine.TouchPhase.Ended || touch.phase == global::UnityEngine.TouchPhase.Canceled)
							{
								return true;
							}
							num++;
						}
					}
					catch (global::System.Exception ex)
					{
						if (ex is global::System.ArgumentException)
						{
							return true;
						}
						throw ex;
					}
					return false;
				}
			}
			return true;
		}

		public static bool IsMultipleInputStarted()
		{
			if (UnityEngine.Input.GetMouseButtonDown(0) && UnityEngine.Input.GetMouseButton(1))
			{
				return true;
			}
			if (UnityEngine.Input.GetMouseButtonDown(1) && UnityEngine.Input.GetMouseButton(0))
			{
				return true;
			}
			if (!UnityEngine.Input.touchSupported || UnityEngine.Input.touchCount < 2)
			{
				return false;
			}
			int num = 0;
			int touchCount;
			try
			{
				while (true)
				{
					touchCount = UnityEngine.Input.touchCount;
					if (num >= touchCount)
					{
						return num < touchCount;
					}
					if (UnityEngine.Input.GetTouch(num).phase == global::UnityEngine.TouchPhase.Began)
					{
						break;
					}
					num++;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.ArgumentException)
				{
					return false;
				}
				throw ex;
			}
			return num < touchCount;
		}

		public static bool IsMultipleInputActive()
		{
			if (UnityEngine.Input.GetMouseButton(0) && UnityEngine.Input.GetMouseButton(1))
			{
				return true;
			}
			if (UnityEngine.Input.touchSupported)
			{
				if (UnityEngine.Input.touchCount <= 1)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}
}
