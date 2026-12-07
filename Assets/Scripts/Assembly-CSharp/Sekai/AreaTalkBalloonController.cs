using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaTalkBalloonController : global::UnityEngine.MonoBehaviour
	{
		private const int RESOURCE_COUNT = 4;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject talkBalloonPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform targetTransform;

		private global::UnityEngine.Camera areaCamera;

		private global::UnityEngine.Camera uiCamera;

		private global::System.Collections.Generic.List<global::Sekai.AreaTalkBalloon> talkBalloons;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaTalkBalloon> usingMap;

		private int useIndex;

		private AreaClock areaClock;

		private global::UnityEngine.MonoBehaviour executor;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectCharacter> spawnCharacters;

		private void Awake()
		{
			enabled = false;
		}

		public void Init(global::UnityEngine.MonoBehaviour executor, global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectCharacter> refSpawnCharacters, global::UnityEngine.Camera areaCamera, global::UnityEngine.Camera uiCamera, AreaClock areaClock)
		{
			this.executor = executor;
			this.areaCamera = areaCamera;
			this.uiCamera = uiCamera;
			this.areaClock = areaClock;
			talkBalloons = new global::System.Collections.Generic.List<global::Sekai.AreaTalkBalloon>();
			usingMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaTalkBalloon>();
			int num = 0;
			while (true)
			{
				AreaTalkBalloon component = global::CP.GameObjectUtility.Instantiate(talkBalloonPrefab, targetTransform, "TalkBalloon" + num).GetComponent<AreaTalkBalloon>();
				talkBalloons.Add(component);
				if (num + 1 >= 4)
				{
					break;
				}
				num++;
			}
			spawnCharacters = refSpawnCharacters;
			useIndex = 0;
		}

		private AreaTalkBalloon GetUseResource(int characterId)
		{
			if (usingMap.ContainsKey(characterId))
			{
				return usingMap[characterId];
			}
			AreaTalkBalloon areaTalkBalloon = talkBalloons[useIndex];
			global::System.Collections.Generic.List<global::Sekai.AreaTalkBalloon> list = talkBalloons;
			int num = useIndex;
			int count = list.Count;
			int num2 = num + 1;
			int num3 = num + 1;
			int num4 = count;
			int num5 = num3;
			useIndex = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * count;
			if (usingMap.ContainsKey(areaTalkBalloon.CharacterId))
			{
				bool flag = usingMap.Remove(areaTalkBalloon.CharacterId);
			}
			usingMap.Add(characterId, areaTalkBalloon);
			return areaTalkBalloon;
		}

		public AreaTalkBalloon ShowDependAreaClock(int targetCharacterId, int actionSetId, float durationTick, string self, string voiceName, bool cutFadeIn, bool showNew, ActionSetBalloon.EmoteType balloonType)
		{
			AreaObjectCharacter areaObjectCharacter = spawnCharacters[targetCharacterId];
			AreaTalkBalloon useResource = GetUseResource(targetCharacterId);
			float center;
			if ((uint)(balloonType + -1) > 1u)
			{
				center = 0f;
			}
			else
			{
				MasterActionSet actionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(actionSetId);
				global::System.Collections.Generic.List<global::Sekai.AreaObjectCharacter> source = (from x in spawnCharacters
					where actionSet.characterIds.Any((int characterId) => ((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.AreaObjectCharacter>)x).Key == characterId)
					select x.Value).ToList();
				center = (source.Min((AreaObjectCharacter x) => x.transform.position.x) + source.Max((AreaObjectCharacter x) => x.transform.position.x)) * 0.5f;
			}
			global::UnityEngine.Vector2 size = areaObjectCharacter.Size;
			useResource.SetupHUD(areaObjectCharacter.transform, parentScale: areaObjectCharacter.SpineParentScale, mapCamera: areaCamera, uiCamera: uiCamera, mouseOffset: new global::UnityEngine.Vector2
			{
				y = size.y * 0.75f
			}, center: center, balloonType: balloonType);
			useResource.PlayDependMapClock(executor, areaClock, durationTick, targetCharacterId, actionSetId, self, voiceName, cutFadeIn, OnFinishTalkBalloon);
			return useResource;
		}

		private void OnFinishTalkBalloon(AreaTalkBalloon tb)
		{
			if (usingMap.ContainsKey(tb.CharacterId))
			{
				usingMap.Remove(tb.CharacterId);
			}
		}

		public void Stop()
		{
			global::System.Collections.Generic.List<global::Sekai.AreaTalkBalloon> list = talkBalloons;
			if (list == null)
			{
				return;
			}
			foreach (AreaTalkBalloon item in list)
			{
				item.Stop();
			}
			usingMap.Clear();
		}

		public void HidePause(float duration = 0.2f)
		{
			global::System.Collections.Generic.List<global::Sekai.AreaTalkBalloon> list = talkBalloons;
			if (list == null)
			{
				return;
			}
			foreach (AreaTalkBalloon item in list)
			{
				item.FadeOut(duration);
				item.TimeScale = 0f;
			}
		}

		public void ShowResume(float duration = 0.2f)
		{
			global::System.Collections.Generic.List<global::Sekai.AreaTalkBalloon> list = talkBalloons;
			if (list == null)
			{
				return;
			}
			foreach (AreaTalkBalloon item in list)
			{
				item.FadeIn(duration);
				item.TimeScale = 1f;
			}
		}

		public void Stop(uint characterId)
		{
			foreach (AreaTalkBalloon talkBalloon in talkBalloons)
			{
				if (talkBalloon.CharacterId == characterId)
				{
					talkBalloon.Stop();
					OnFinishTalkBalloon(talkBalloon);
				}
			}
		}

		public void SetActive(bool isActive)
		{
			enabled = isActive;
		}
	}
}
