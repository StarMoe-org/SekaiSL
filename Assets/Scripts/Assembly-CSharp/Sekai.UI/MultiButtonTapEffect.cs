using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class MultiButtonTapEffect : ButtonViewInteractionBase
	{
		[global::UnityEngine.SerializeField]
		private ButtonViewInteractionBase[] _tapEffectList;

		public override void OnButtonViewEnabled()
		{
			if (_tapEffectList.IsNullOrEmpty())
			{
				return;
			}
			ButtonViewInteractionBase[] tapEffectList = _tapEffectList;
			if (tapEffectList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				tapEffectList[(nint)num].OnButtonViewEnabled();
				if (num2 + 1 >= tapEffectList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public override void OnButtonViewDisabled()
		{
			if (_tapEffectList.IsNullOrEmpty())
			{
				return;
			}
			ButtonViewInteractionBase[] tapEffectList = _tapEffectList;
			if (tapEffectList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				tapEffectList[(nint)num]?.OnButtonViewDisabled();
				if (num + 1L >= tapEffectList.Length)
				{
					break;
				}
				num++;
			}
		}

		public override void OnPressed()
		{
			if (_tapEffectList.IsNullOrEmpty())
			{
				return;
			}
			ButtonViewInteractionBase[] tapEffectList = _tapEffectList;
			if (tapEffectList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				tapEffectList[(nint)num].OnPressed();
				if (num2 + 1 >= tapEffectList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public override void OnReleased()
		{
			if (_tapEffectList.IsNullOrEmpty())
			{
				return;
			}
			ButtonViewInteractionBase[] tapEffectList = _tapEffectList;
			if (tapEffectList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				tapEffectList[(nint)num].OnReleased();
				if (num2 + 1 >= tapEffectList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public override void KillFadeTween()
		{
			if (_tapEffectList.IsNullOrEmpty())
			{
				return;
			}
			ButtonViewInteractionBase[] tapEffectList = _tapEffectList;
			if (tapEffectList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				ButtonViewInteractionBase buttonViewInteractionBase = tapEffectList[(nint)num];
				if (!global::CP.GameObjectUtility.IsNull(buttonViewInteractionBase))
				{
					buttonViewInteractionBase.KillFadeTween();
				}
				if (num + 1L >= tapEffectList.Length)
				{
					break;
				}
				num++;
			}
		}

		public override void ResetInteraction()
		{
			if (_tapEffectList.IsNullOrEmpty())
			{
				return;
			}
			ButtonViewInteractionBase[] tapEffectList = _tapEffectList;
			if (tapEffectList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				ButtonViewInteractionBase buttonViewInteractionBase = tapEffectList[(nint)num];
				if (!global::CP.GameObjectUtility.IsNull(buttonViewInteractionBase))
				{
					buttonViewInteractionBase.ResetInteraction();
				}
				if (num + 1L >= tapEffectList.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
