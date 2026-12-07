using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class AreaMobEmitter
	{
		public class EmitElement
		{
			public float EmitTime { get; set; }

			public PanoramaAreaWalkPathData PathData { get; set; }
		}

		private global::System.Collections.Generic.List<global::Sekai.AreaMobEmitter.EmitElement> emitters;

		private AreaMobResourceContainer mobPool;

		private int currentPoolIndex;

		private global::UnityEngine.Transform dynamicObjParent;

		private global::UnityEngine.Transform viewObjParent;

		private global::UnityEngine.Transform backyardParent;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d> mobSkinMap;

		private AreaClock areaClock;

		private AreaDataController areaDataController;

		public global::System.Action<global::Sekai.AreaMobEmitter.EmitElement> OnEmit;

		public bool Enabled { get; set; }

		public void Initialize(AreaMobResourceContainer mobPool)
		{
			this.mobPool = mobPool;
			mobSkinMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d>();
			currentPoolIndex = 0;
			foreach (AreaMobPool value in mobPool.PoolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					value[num].Enabled = false;
				}
			}
			Enabled = true;
		}

		public void InitializeForDebug(AreaMobResourceContainer mobPool)
		{
			this.mobPool = mobPool;
			mobSkinMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d>();
			currentPoolIndex = 0;
			foreach (AreaMobPool value in mobPool.PoolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					if (value[num] != null)
					{
						value[num].Enabled = false;
					}
				}
			}
			Enabled = true;
		}

		private global::Sekai.ApiData.MasterCostume2d GetSkin(int character2dId, int costumeGroupId)
		{
			if (mobSkinMap.ContainsKey((character2dId != 0) ? character2dId : 33))
			{
				return mobSkinMap[(character2dId != 0) ? character2dId : 33];
			}
			global::Sekai.ApiData.MasterCostume2d masterCostume2d;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D((character2dId != 0) ? character2dId : 33) != null)
			{
				masterCostume2d = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d((character2dId != 0) ? character2dId : 33, (costumeGroupId == 0) ? 1 : costumeGroupId, AreaController.AreaServerTime);
				mobSkinMap.Add((character2dId != 0) ? character2dId : 33, masterCostume2d);
			}
			else
			{
				masterCostume2d = new global::Sekai.ApiData.MasterCostume2d();
			}
			return masterCostume2d;
		}

		public void Setup(global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData> pathList, global::UnityEngine.Transform dynamicObjParent, global::UnityEngine.Transform viewObjParent, global::UnityEngine.Transform backyardParent, AreaClock areaClock, AreaDataController areaDataController)
		{
			this.dynamicObjParent = dynamicObjParent;
			this.viewObjParent = viewObjParent;
			this.backyardParent = backyardParent;
			this.areaClock = areaClock;
			this.areaDataController = areaDataController;
			emitters = new global::System.Collections.Generic.List<global::Sekai.AreaMobEmitter.EmitElement>();
			foreach (PanoramaAreaWalkPathData path in pathList)
			{
				EmitElement emitElement = new EmitElement();
				float emitTime = UnityEngine.Random.Range(path.SpawnIntervalMin, path.SpawnIntervalMax);
				emitElement.PathData = path;
				emitElement.EmitTime = emitTime;
				emitters.Add(emitElement);
			}
			if (!Enabled)
			{
				return;
			}
			float position = 0f;
			global::System.Collections.Generic.List<float> list = new global::System.Collections.Generic.List<float>();
			global::System.Func<float, bool> func2 = default;
			foreach (EmitElement emitter in emitters)
			{
				list.Clear();
				PanoramaAreaWalkPathData pathData = emitter.PathData;
				int num = UnityEngine.Random.Range(pathData.InitialMin, pathData.InitialMax + 1);
				if (num < 1)
				{
					continue;
				}
				int num2 = 0;
				while (true)
				{
					int num3 = 10;
					while (true)
					{
						int num4 = UnityEngine.Random.Range(0, emitter.PathData.Snippets.Count + -1);
						float num5 = UnityEngine.Random.Range(0f, 0.9f);
						global::System.Func<float, bool> func = func2;
						position = num5 + (float)num4;
						if (func == null)
						{
							func = (func2 = (float x) => global::System.Math.Abs(x - position) < 0.55f);
						}
						if (list.Where(func).FirstOrDefault() != 0f)
						{
							if (num3 == 1)
							{
								break;
							}
							num3 += -1;
							continue;
						}
						list.Add(position);
						PanoramaAreaWalkPathData.ApperMobInfo emitMob = emitter.PathData.GetEmitMob();
						global::Sekai.ApiData.MasterCostume2d skin = GetSkin(emitMob.character2dId, emitMob.costume2dGroupId);
						AreaObjectCharacter resource = mobPool.GetResource(skin.spineAssetbundleName);
						if (resource != null)
						{
							resource.RegistAreaData(areaClock, areaDataController);
							resource.OnFinishWalkPath = OnFinishWalkPath;
							resource.PrewarmMob(dynamicObjParent, viewObjParent, emitter.PathData, num4, num5);
							global::CP.SystemUtility.SafeCallback(OnEmit, emitter);
						}
						PanoramaAreaWalkPathData pathData2 = emitter.PathData;
						emitter.EmitTime = UnityEngine.Random.Range(pathData2.SpawnIntervalMin, pathData2.SpawnIntervalMax);
						break;
					}
					if (num2 + 1 == num)
					{
						break;
					}
					num2++;
				}
			}
		}

		public void UpdateParam()
		{
			if (!Enabled)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.AreaMobEmitter.EmitElement> list = emitters;
			if (list == null)
			{
				return;
			}
			foreach (EmitElement item in list)
			{
				float emitTime = item.EmitTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				item.EmitTime = emitTime - deltaTime;
				if (emitTime - deltaTime <= 0f)
				{
					PanoramaAreaWalkPathData.ApperMobInfo emitMob = item.PathData.GetEmitMob();
					global::Sekai.ApiData.MasterCostume2d skin = GetSkin(emitMob.character2dId, emitMob.costume2dGroupId);
					AreaObjectCharacter resource = mobPool.GetResource(skin.spineAssetbundleName);
					if (resource != null)
					{
						resource.OnFinishWalkPath = OnFinishWalkPath;
						resource.RegistAreaData(areaClock, areaDataController);
						resource.PlayMob(dynamicObjParent, viewObjParent, item.PathData);
						global::CP.SystemUtility.SafeCallback(OnEmit, item);
					}
					PanoramaAreaWalkPathData pathData = item.PathData;
					item.EmitTime = UnityEngine.Random.Range(pathData.SpawnIntervalMin, pathData.SpawnIntervalMax);
				}
			}
		}

		public void RecallAll()
		{
			foreach (AreaMobPool value in mobPool.PoolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					value[num].StopMob(backyardParent);
				}
			}
		}

		public void PauseAllMob()
		{
			foreach (AreaMobPool value in mobPool.PoolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					
					if (value[num].ActionSetState == AreaObjectCharacter.ActionSetPlayState.Play)
					{
						value[num].ActionSetState = AreaObjectCharacter.ActionSetPlayState.Pause;
					}
				}
			}
			Enabled = false;
		}

		public void ResumeAllMob()
		{
			foreach (AreaMobPool value in mobPool.PoolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					
					if (value[num].ActionSetState == AreaObjectCharacter.ActionSetPlayState.Pause)
					{
						value[num].ActionSetState = AreaObjectCharacter.ActionSetPlayState.Play;
					}
				}
			}
			Enabled = true;
		}

		public void FadeOutAllMob(float duration = 0.125f, float delay = 0.125f)
		{
			foreach (AreaMobPool value in mobPool.PoolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					if (value[num].ActionSetState != AreaObjectCharacter.ActionSetPlayState.Ready)
					{
						value[num].ViewFadeOutAll(duration, delay);
					}
				}
			}
		}

		public void FadeInAllMob(float duration = 0.125f, float delay = 0.125f)
		{
			foreach (AreaMobPool value in mobPool.PoolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					if (value[num].ActionSetState != AreaObjectCharacter.ActionSetPlayState.Ready)
					{
						value[num].ViewFadeInAll(duration, delay);
					}
				}
			}
		}

		private void OnFinishWalkPath(AreaObjectCharacter mob)
		{
			if (mob != null && mob.transform != null)
			{
				mob.StopMob(backyardParent);
			}
		}
	}
}
