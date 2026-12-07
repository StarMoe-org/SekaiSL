using System;
using CP;

namespace Sekai.Core.Live
{
	public static class CutInFlags
	{
		private static bool[] _isCutInEnabled = new bool[0];

		public static bool IsCutInEnabled
		{
			get
			{
				if (_isCutInEnabled != null)
				{
					int num = 0;
					long num2 = 0L;
					int num3;
					while (true)
					{
						num3 = _isCutInEnabled.Length;
						if (num >= num3)
						{
							return num < num3;
						}
						if (_isCutInEnabled[(nint)num2])
						{
							break;
						}
						num2 = (uint)(num + 1);
						num++;
					}
					return num < num3;
				}
				return false;
			}
		}

		public static void SetFlag(bool[] isCutInEnabled)
		{
			if (isCutInEnabled != null)
			{
				_isCutInEnabled = isCutInEnabled;
			}
			else
			{
				global::CP.LogUtility.LogError("カットイン有効フラグの設定に失敗しました (isCutInEnabled is null)");
			}
		}

		public static bool IsCutInActive(int cutInOrder)
		{
			if ((uint)cutInOrder >> 31 << 31 == 0 && _isCutInEnabled.Length > cutInOrder)
			{
				return _isCutInEnabled[cutInOrder];
			}
			global::CP.LogUtility.LogError($"配列外アクセス order = {cutInOrder} _isCutInEnabled.Length = {_isCutInEnabled.Length}");
			return true;
		}

		public static int CutInFlagCount()
		{
			return _isCutInEnabled?.Length ?? 0;
		}

		public static bool IsCutInActive(CutInClip clip)
		{
			int cutinIndex = clip.CutinIndex;
			if ((uint)cutinIndex >> 31 << 31 == 0 && cutinIndex < _isCutInEnabled.Length)
			{
				return _isCutInEnabled[cutinIndex];
			}
			global::CP.LogUtility.LogError($"配列外アクセス order = {cutinIndex} _isCutInEnabled.Length = {_isCutInEnabled.Length}");
			return false;
		}

		public static void SetDisableAll()
		{
			bool[] array = new bool[10];
			int num = array.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				int num3 = -32;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)(num3 + 32L)] = false;
					if (num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				SetFlag(array);
			}
			else
			{
				SetFlag(array);
			}
		}
	}
}
