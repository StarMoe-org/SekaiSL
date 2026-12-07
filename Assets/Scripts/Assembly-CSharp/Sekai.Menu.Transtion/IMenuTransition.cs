using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Menu.Transtion
{
	public interface IMenuTransition
	{
		global::Cysharp.Threading.Tasks.UniTask Transtion(global::UnityEngine.Object ownerObject, global::Sekai.MenuSettingData.MenuTransitionType type, global::Sekai.MenuSettingData.Setting.Argument argument);
	}
}
