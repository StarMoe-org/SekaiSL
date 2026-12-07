using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Text;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class AreaDataController : ResourceContainer
	{
		[global::System.SerializableAttribute]
		public class SideViewParam
		{
			public float BaseLineY;

			public float ScaleRev;
		}

		private const string StaticObjectsPath = "Pers/StaticObjects";

		private const string DynamicObjectsPath = "Pers/DynamicObjects";

		private const string AreaItemObjectsPath = "Pers/AreaItems";

		private const string WorldTreeObjectsPath = "Pers/WorldTree";

		private const string AreaDecorationObjectsPath = "Pers/AreaDecorations";

		private const string WalkPathDataPath = "Pers/WalkPaths";

		private const string ViewAreaObjectsPath = "View";

		private const string IconAreaObjectsPath = "Icon";

		private const string BackgroundPath = "BackGround";

		private const string PersParentPath = "Pers";

		[global::UnityEngine.SerializeField]
		private AreaViewType areaViewType;

		[global::UnityEngine.SerializeField]
		private AreaGridData gridData;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 scrollMin;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 scrollMax;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 defaultPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform multiScrollContentRoot;

		[global::UnityEngine.SerializeField]
		private SideViewParam sideViewParam;

		

		private global::UnityEngine.Transform staticObjectParent;

		private global::UnityEngine.Transform dynamicObjectParent;

		private global::UnityEngine.Transform areaItemObjectParent;

		private global::UnityEngine.Transform worldTreeObjectParent;

		private global::UnityEngine.Transform areaDecorationObjectParent;

		private global::UnityEngine.Transform viewAreaObjectsParent;

		private global::UnityEngine.Transform iconAreaObjectsParent;

		private global::UnityEngine.Transform walkPathParent;

		private global::UnityEngine.Transform persParent;

		private global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData> walkPathDataList;

		private global::System.Action<global::Sekai.IAreaObjectAreaChange> onChangeArea;

		private global::System.Action<global::Sekai.AreaObjectCharacter> onClickCharacter;

		private global::System.Action<global::Sekai.AreaObjectWorldTree> _onClickWorldTree;

		private global::System.Action<global::Sekai.IAreaObjectAreaDecoration> _onClickAreaDecoration;

		

		private global::System.Action<global::Sekai.IAreaObject> onClickAreaObject;

		private global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler> cameraGestureHandlers;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaObjectAreaItem> areaItemSpawnMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectWorldTree> worldTreeSpawnMap;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaObjectAreaDecoration> areaDecorationSpawnMap;

		

		private AreaIconAreaChange[] areaIconAreaChanges;

		public global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData> WalkPathDataList => walkPathDataList;

		public SideViewParam SideViewParamater => sideViewParam;

		public global::UnityEngine.Transform StaticObjectParent => staticObjectParent;

		public global::UnityEngine.Transform DynamicObjectParent => dynamicObjectParent;

		public global::UnityEngine.Transform ViewAreaObjectsParent => viewAreaObjectsParent;

		public global::UnityEngine.Transform AreaItemObjectParent => areaItemObjectParent;

		public global::UnityEngine.Transform WorldTreeObjectParent => worldTreeObjectParent;

		public global::UnityEngine.Transform AreaDecorationObjectParent => areaDecorationObjectParent;

		public global::UnityEngine.Transform IconAreaObjectsParent => iconAreaObjectsParent;

		public global::UnityEngine.Transform PersParent => persParent;

		public global::UnityEngine.Vector2 ScrollMin => scrollMin;

		public global::UnityEngine.Vector2 ScrollMax => scrollMax;

		public global::UnityEngine.Vector2 DefaultCameraPosition
		{
			get
			{
				float x = defaultPosition.x;
				float y = defaultPosition.y;
				return new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
		}

		public global::System.Action<global::Sekai.IAreaObjectAreaChange> OnChangeArea
		{
			set
			{
				onChangeArea = value;
			}
		}

		

		public global::System.Action<global::Sekai.AreaObjectCharacter> OnClickCharacter
		{
			set
			{
				onClickCharacter = value;
			}
		}

		public global::System.Action<global::Sekai.AreaObjectWorldTree> OnClickWorldTree
		{
			set
			{
				_onClickWorldTree = value;
			}
		}

		public global::System.Action<global::Sekai.IAreaObjectAreaDecoration> OnClickAreaDecoration
		{
			set
			{
				_onClickAreaDecoration = value;
			}
		}

		public global::System.Action<global::Sekai.IAreaObject> OnClickAreaObject
		{
			set
			{
				onClickAreaObject = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler> CameraGestureHandlers => cameraGestureHandlers;

		public AreaGridData GridData => gridData;

		public AreaViewType AreaViewType => areaViewType;

		private void Awake()
		{
		}

		private void Initialize(int areaId)
		{
			cameraGestureHandlers = new global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler>();
			SetupHierarchy();
			areaItemSpawnMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaObjectAreaItem>();
			if (areaItemObjectParent != null)
			{
				global::UnityEngine.Transform transform = areaItemObjectParent;
				for (int num = 0; num < transform.childCount; num++)
				{
					AreaObjectAreaItem component = areaItemObjectParent.GetChild(num).GetComponent<AreaObjectAreaItem>();
					if (component != null)
					{
						areaItemSpawnMap.Add(component.gameObject.name, component);
					}
					transform = areaItemObjectParent;
				}
			}
			worldTreeSpawnMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectWorldTree>();
			if (worldTreeObjectParent != null)
			{
				global::UnityEngine.Transform transform2 = worldTreeObjectParent;
				for (int num2 = 0; num2 < transform2.childCount; num2++)
				{
					global::UnityEngine.Transform child = worldTreeObjectParent.GetChild(num2);
					AreaObjectWorldTree areaObjectWorldTree = child.GetComponent<AreaObjectWorldTree>();
					global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectWorldTree> dictionary;
					if (areaObjectWorldTree != null)
					{
						dictionary = worldTreeSpawnMap;
					}
					else
					{
						areaObjectWorldTree = child.gameObject.AddComponent<AreaObjectWorldTree>();
						dictionary = worldTreeSpawnMap;
					}
					dictionary.Add(areaId, areaObjectWorldTree);
					transform2 = worldTreeObjectParent;
				}
			}
			areaDecorationSpawnMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaObjectAreaDecoration>();
			if (!(areaDecorationObjectParent != null))
			{
				return;
			}
			global::UnityEngine.Transform transform3 = areaDecorationObjectParent;
			for (int num3 = 0; num3 < transform3.childCount; num3++)
			{
				AreaObjectAreaDecoration component2 = areaDecorationObjectParent.GetChild(num3).GetComponent<AreaObjectAreaDecoration>();
				if (component2 != null && !areaDecorationSpawnMap.ContainsKey(component2.gameObject.name))
				{
					areaDecorationSpawnMap.Add(component2.gameObject.name, component2);
				}
				transform3 = areaDecorationObjectParent;
			}
		}

		public void SetupHierarchy()
		{
			staticObjectParent = transform.Find("Pers/StaticObjects");
			dynamicObjectParent = transform.Find("Pers/DynamicObjects");
			areaItemObjectParent = transform.Find("Pers/AreaItems");
			worldTreeObjectParent = transform.Find("Pers/WorldTree");
			areaDecorationObjectParent = transform.Find("Pers/AreaDecorations");
			viewAreaObjectsParent = transform.Find("View");
			iconAreaObjectsParent = transform.Find("Icon");
			walkPathParent = transform.Find("Pers/WalkPaths");
			persParent = transform.Find("Pers");
		}

		public void Setup(AreaController areaController)
		{
			global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler> list = cameraGestureHandlers;
			if (list == null)
			{
				Initialize(areaController.CurrentAreaId);
				list = cameraGestureHandlers;
			}
			int count = list.Count;
			list.Clear();
			SetupMultiScrolls(areaController.AreaCamera);
			if (staticObjectParent != null)
			{
				AttachEvents(staticObjectParent);
			}
			AttachDynamicObjectEvent();
			if (iconAreaObjectsParent != null)
			{
				SetupIconObjects(areaController);
				AttachEvents(iconAreaObjectsParent);
				CollectAreaChangeIcons();
			}
			if (areaItemObjectParent != null)
			{
				AttachEvents(areaItemObjectParent);
			}
			if (areaDecorationObjectParent != null)
			{
				AttachEvents(areaDecorationObjectParent);
			}
			SetupWalkPath(walkPathParent);
		}

		private void CollectAreaChangeIcons()
		{
			areaIconAreaChanges = iconAreaObjectsParent.GetComponentsInChildren<AreaIconAreaChange>();
		}

		private void SetupMultiScrolls(AreaCamera areaCamera)
		{
			if (multiScrollContentRoot != null)
			{
				
				{
					
					return;
				}
			}
			
		}

		private global::System.Collections.Generic.List<T> GetComponentList<T>(global::UnityEngine.Transform targetTrans) where T : UnityEngine.Object
		{
			return targetTrans.GetComponentsInChildren<T>().ToList();
		}

		public void AttachDynamicObjectEvent()
		{
			if (dynamicObjectParent != null)
			{
				AttachEvents(dynamicObjectParent);
			}
		}

		public void AttachWorldTreeObjectEvent()
		{
			if (worldTreeObjectParent != null)
			{
				AttachEvents(worldTreeObjectParent);
			}
		}

		public void SetEnableTapEvent(bool enable)
		{
			global::UnityEngine.Transform[] array = new global::UnityEngine.Transform[2] { dynamicObjectParent, iconAreaObjectsParent };
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Transform transform = array[(nint)num];
					if (transform.childCount >= 1)
					{
						int num3 = 0;
						while (true)
						{
							transform.GetChild(num3).GetComponent<IAreaObject>()?.SetTapEvent(enable);
							if (num3 + 1 >= transform.childCount)
							{
								break;
							}
							num3++;
						}
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			
			
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				
				
				num4 = (uint)(num5 + 1);
				num5++;
			}
		}

		private void AttachEvents(global::UnityEngine.Transform targetTrans)
		{
			if (targetTrans.childCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				IAreaObject component = targetTrans.GetChild(num).GetComponent<IAreaObject>();
				if (component != null)
				{
					AreaObjectRoleType roleType = component.RoleType;
					if ((uint)roleType <= 7u)
					{
						switch (roleType)
						{
						case AreaObjectRoleType.AreaDecoration:
							component.OnClick = (IAreaObject x) =>
							{
								_onClickAreaDecoration?.Invoke(x as IAreaObjectAreaDecoration);
							};
							break;
						case AreaObjectRoleType.WorldTree:
							component.OnClick = (IAreaObject x) =>
							{
								_onClickWorldTree?.Invoke((x == null) ? null : (x as AreaObjectWorldTree));
							};
							break;
						case AreaObjectRoleType.StaticItem:
							component.OnClick = null;
							(component as AreaObjectStatic).Setup(this);
							break;
						case AreaObjectRoleType.AreaItem:
							component.OnClick = OnAreaObjectClick;
							break;
						case AreaObjectRoleType.Character:
							component.OnClick = OnAreaCharacterClick;
							break;
						case AreaObjectRoleType.Shop:
							component.OnClick = OnAreaShopClick;
							break;
						case AreaObjectRoleType.AreaChange:
							component.OnClick = OnAreaChangeClick;
							break;
						}
					}
					else
					{
						component.OnClick = OnAreaObjectClick;
					}
					if (component.EventGestureHandler != null)
					{
						cameraGestureHandlers.Add(component.EventGestureHandler);
					}
				}
				if (num + 1 >= targetTrans.childCount)
				{
					break;
				}
				num++;
			}
		}

		private void OnAreaChangeClick(IAreaObject areaObject)
		{
			global::CP.SystemUtility.SafeCallback(onChangeArea, areaObject as IAreaObjectAreaChange);
		}

		private void OnAreaShopClick(IAreaObject areaObject)
		{
			
		}

		private void OnAreaCharacterClick(IAreaObject areaObject)
		{
			global::CP.SystemUtility.SafeCallback(onClickCharacter, (areaObject == null) ? null : (areaObject as AreaObjectCharacter));
		}

		private void OnAreaObjectClick(IAreaObject areaObject)
		{
			global::CP.SystemUtility.SafeCallback(onClickAreaObject, areaObject);
		}

		public AreaObjectAreaItem GetAreaItemSpawnObject(string spawnPointName)
		{
			if (areaItemSpawnMap.ContainsKey(spawnPointName))
			{
				return areaItemSpawnMap[spawnPointName];
			}
			return null;
		}

		public static bool ExistsAreaItemSpawnObject(global::UnityEngine.GameObject areaPrefab, string spawnPointName)
		{
			if (!(areaPrefab == null))
			{
				if (string.IsNullOrEmpty(spawnPointName))
				{
					return false;
				}
				return areaPrefab.transform.Find(global::Cysharp.Text.ZString.Concat("Pers/AreaItems", "/", spawnPointName)) != null;
			}
			return false;
		}

		public AreaObjectWorldTree GetWorldTreeSpawnObject(int areaId)
		{
			if (worldTreeSpawnMap.ContainsKey(areaId))
			{
				return worldTreeSpawnMap[areaId];
			}
			return null;
		}

		public AreaObjectAreaDecoration GetAreaDecorationSpawnObject(string spawnPointName)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaObjectAreaDecoration> dictionary = areaDecorationSpawnMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(spawnPointName))
				{
					return null;
				}
				return areaDecorationSpawnMap[spawnPointName];
			}
			return null;
		}

		public AreaIconAreaChange[] GetAreaChangeIcons()
		{
			return areaIconAreaChanges;
		}

		public void PauseAreaItemAnimation()
		{
			foreach (AreaObjectAreaItem value in areaItemSpawnMap.Values)
			{
				value.PauseAnimation();
			}
		}

		public void ResumeAreaItemAnimation(float timeScale = 1f)
		{
			foreach (AreaObjectAreaItem value in areaItemSpawnMap.Values)
			{
				value.ResumeAnimation(timeScale);
			}
		}

		public void PauseAreaDecorationAnimation()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaObjectAreaDecoration> dictionary = areaDecorationSpawnMap;
			if (dictionary == null)
			{
				return;
			}
			foreach (AreaObjectAreaDecoration value in dictionary.Values)
			{
				value.PauseAnimation();
			}
		}

		public void ResumeAreaDecorationAnimation(float timeScale = 1f)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaObjectAreaDecoration> dictionary = areaDecorationSpawnMap;
			if (dictionary == null)
			{
				return;
			}
			foreach (AreaObjectAreaDecoration value in dictionary.Values)
			{
				value.ResumeAnimation(timeScale);
			}
		}

		public AreaObjectAreaItem FindAreaItem(int areaItemId)
		{
			foreach (AreaObjectAreaItem value in areaItemSpawnMap.Values)
			{
				if (!value.IsPut || value.Master == null || value.Master.id != areaItemId)
				{
					continue;
				}
				return value;
			}
			return null;
		}

		public void SetupIconObjects(AreaController areaController)
		{
			global::UnityEngine.Transform transform = iconAreaObjectsParent;
			int num = 0;
			global::UnityEngine.Transform transform2;
			while (true)
			{
				int childCount = transform.childCount;
				transform2 = iconAreaObjectsParent;
				if (num >= childCount)
				{
					break;
				}
				AreaIconBase component = transform2.GetChild(num).GetComponent<AreaIconBase>();
				if (component != null)
				{
					if (component.RoleType == AreaObjectRoleType.AreaChange)
					{
						(component as AreaIconAreaChange).Setup(areaController.AreaCamera, areaController.UIScreenCamera, areaController.AreaIconHUDParent);
					}
					else if (component.RoleType == AreaObjectRoleType.Shop)
					{
						
						{
							{
								
							}
						}
					}
				}
				transform = iconAreaObjectsParent;
				num++;
			}
			
		}

		

		private void RefreshShopIconRelease()
		{
			if (iconAreaObjectsParent == null)
			{
				return;
			}
			
			
			long num = 0L;
			bool flag = false;
			while (true)
			{
				
				
				
				num++;
			}
			if (flag)
			{
				
			}
		}

		public void UpdateIconShops()
		{
			RefreshShopIconRelease();
			
			
			
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				
				
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ShowIconObjects()
		{
			global::UnityEngine.Transform transform = iconAreaObjectsParent;
			for (int num = 0; num < transform.childCount; num++)
			{
				AreaIconBase component = iconAreaObjectsParent.GetChild(num).GetComponent<AreaIconBase>();
				if (component != null && component.enabled)
				{
					component.FadeIn(0.2f);
				}
				transform = iconAreaObjectsParent;
			}
		}

		public void HideIconObjects()
		{
			global::UnityEngine.Transform transform = iconAreaObjectsParent;
			for (int num = 0; num < transform.childCount; num++)
			{
				AreaIconBase component = iconAreaObjectsParent.GetChild(num).GetComponent<AreaIconBase>();
				if (component != null && component.enabled)
				{
					component.FadeOut(0.2f);
				}
				transform = iconAreaObjectsParent;
			}
		}

		public void DeactiveIconObjects()
		{
			global::UnityEngine.Transform transform = iconAreaObjectsParent;
			for (int num = 0; num < transform.childCount; num++)
			{
				AreaIconBase component = iconAreaObjectsParent.GetChild(num).GetComponent<AreaIconBase>();
				if (component != null && component.enabled)
				{
					component.Deactive();
				}
				transform = iconAreaObjectsParent;
			}
		}

		public void DeactiveIconObjects(global::System.Type type)
		{
			global::UnityEngine.Transform transform = iconAreaObjectsParent;
			for (int num = 0; num < transform.childCount; num++)
			{
				AreaIconBase component = iconAreaObjectsParent.GetChild(num).GetComponent<AreaIconBase>();
				if (component != null && component.enabled && component.GetType() == type)
				{
					component.Deactive();
				}
				transform = iconAreaObjectsParent;
			}
		}

		public void ActiveIconObjects()
		{
			global::UnityEngine.Transform transform = iconAreaObjectsParent;
			for (int num = 0; num < transform.childCount; num++)
			{
				AreaIconBase component = iconAreaObjectsParent.GetChild(num).GetComponent<AreaIconBase>();
				if (component != null && component.enabled)
				{
					component.Active();
				}
				transform = iconAreaObjectsParent;
			}
		}

		public void ActiveIconObjects(global::System.Type type)
		{
			global::UnityEngine.Transform transform = iconAreaObjectsParent;
			for (int num = 0; num < transform.childCount; num++)
			{
				AreaIconBase component = iconAreaObjectsParent.GetChild(num).GetComponent<AreaIconBase>();
				if (component != null && component.enabled && component.GetType() == type)
				{
					component.gameObject.SetActive(value: true);
				}
				transform = iconAreaObjectsParent;
			}
		}

		private void SetupWalkPath(global::UnityEngine.Transform targetTrans)
		{
			walkPathDataList = new global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData>();
			if (targetTrans == null || targetTrans.childCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				PanoramaAreaWalkPathData component = targetTrans.GetChild(num).GetComponent<PanoramaAreaWalkPathData>();
				if (!(component == null))
				{
					walkPathDataList.Add(component);
				}
				if (num + 1 >= targetTrans.childCount)
				{
					break;
				}
				num++;
			}
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> GetApperMobs()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo>();
			walkPathParent = base.transform.Find("Pers/WalkPaths");
			if (walkPathParent != null)
			{
				global::UnityEngine.Transform transform = walkPathParent;
				for (int num = 0; num < transform.childCount; num++)
				{
					PanoramaAreaWalkPathData component = walkPathParent.GetChild(num).GetComponent<PanoramaAreaWalkPathData>();
					if (!(component == null))
					{
						foreach (PanoramaAreaWalkPathData.ApperMobInfo apperMob in component.ApperMobs)
						{
							if (!dictionary.ContainsKey(apperMob.character2dId))
							{
								dictionary.Add(apperMob.character2dId, apperMob);
							}
						}
					}
					transform = walkPathParent;
				}
				return dictionary;
			}
			return dictionary;
		}

		public global::UnityEngine.GameObject GetViewObject(string objectName)
		{
			int childCount = viewAreaObjectsParent.childCount;
			global::UnityEngine.Transform transform = viewAreaObjectsParent;
			int num = 0;
			while (num < transform.childCount)
			{
				if (!(viewAreaObjectsParent.GetChild(num).name == objectName))
				{
					transform = viewAreaObjectsParent;
					num++;
					continue;
				}
				return viewAreaObjectsParent.GetChild(num).gameObject;
			}
			return null;
		}

		public override void Unload()
		{
			base.Unload();
		}
	}
}
