using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class EventItemHeaderExtension : HeaderExtensionBase
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader eventItemTextureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh eventItemNumText;

		private MasterEventItem masterEventItem;

		private MasterEvent masterEvent;

		public override HeaderCategory HeaderCategory => HeaderCategory.EventItem;

		private void Awake()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateEventItem += OnUpdateEventItem;
		}

		private void OnDestroy()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateEventItem -= OnUpdateEventItem;
			}
		}

		public void Setup(int eventId, int? currentCharacterId = null)
		{
			SetupEventItem(eventId, currentCharacterId);
			UpdateInfo();
		}

		private void SetupEventItem(int eventId, int? currentCharacterId)
		{
			this.masterEventItem = GetMasterEventItem(eventId, currentCharacterId);
			masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
			global::UnityEngine.UI.Graphic targetGraphic = eventItemTextureLoader.TargetGraphic;
			MasterEventItem masterEventItem = this.masterEventItem;
			global::UnityEngine.GameObject gameObject = targetGraphic.gameObject;
			if (masterEventItem != null)
			{
				gameObject.SetActive(value: true);
				EventUtility.GetIconTextureLoader(masterEvent, eventItemTextureLoader, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.S, currentCharacterId);
				return;
			}
			gameObject.SetActive(value: false);
			object[] array = new object[1];
			object obj = eventId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("MasterEventItemが見つからない. eventId.{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("MasterEventItemが見つからない. eventId.{0}", array);
			}
		}

		private MasterEventItem GetMasterEventItem(int eventId, int? currentCharacterId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventItemByEventIdAndCharacterId(eventId, currentCharacterId);
		}

		public override void UpdateInfo()
		{
			base.UpdateInfo();
			UpdateEventItem();
		}

		private void UpdateEventItem()
		{
			if (masterEventItem != null)
			{
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventItem(masterEventItem.id)?.quantity ?? 0;
				eventItemNumText.SetText(num.ToString());
			}
		}

		public void OnUpdateEventItem(UserEventItem[] update)
		{
			UpdateEventItem();
		}
	}
}
