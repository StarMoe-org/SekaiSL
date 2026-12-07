using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	[global::UnityEngine.AddComponentMenu("")]
	public class ProbeVolumePerSceneData : global::UnityEngine.MonoBehaviour, global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::System.SerializableAttribute]
		internal struct PerScenarioData
		{
			public int sceneHash;

			public global::UnityEngine.TextAsset cellDataAsset;

			public global::UnityEngine.TextAsset cellOptionalDataAsset;
		}

		[global::System.SerializableAttribute]
		private struct SerializablePerScenarioDataItem
		{
			public string scenario;

			public PerScenarioData data;
		}

		[global::UnityEngine.SerializeField]
		internal ProbeVolumeAsset asset;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.TextAsset cellSharedDataAsset;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.TextAsset cellSupportDataAsset;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumePerSceneData.SerializablePerScenarioDataItem> serializedScenarios = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumePerSceneData.SerializablePerScenarioDataItem>();

		internal global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumePerSceneData.PerScenarioData> scenarios = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumePerSceneData.PerScenarioData>();

		private bool assetLoaded;

		private string activeScenario;

		private string otherScenario;

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			scenarios.Clear();
			foreach (SerializablePerScenarioDataItem serializedScenario in serializedScenarios)
			{
				scenarios.Add(serializedScenario.scenario, serializedScenario.data);
			}
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumePerSceneData.SerializablePerScenarioDataItem> list = serializedScenarios;
			int count = list.Count;
			list.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Rendering.ProbeVolumePerSceneData.PerScenarioData> scenario in scenarios)
			{
				serializedScenarios.Add(new SerializablePerScenarioDataItem
				{
					scenario = scenario.Key,
					data = 
					{
						sceneHash = scenario.Value.sceneHash,
						cellDataAsset = scenario.Value.cellDataAsset,
						cellOptionalDataAsset = scenario.Value.cellOptionalDataAsset
					}
				});
			}
		}

		internal void Clear()
		{
			QueueAssetRemoval();
			scenarios.Clear();
		}

		internal void RemoveScenario(string scenario)
		{
			scenarios.Remove(scenario);
		}

		internal void RenameScenario(string scenario, string newName)
		{
			if (scenarios.TryGetValue(scenario, out var value))
			{
				bool flag = scenarios.Remove(scenario);
				scenarios.Add(newName, value);
			}
		}

		internal bool ResolveCells()
		{
			if (ResolveSharedCellData())
			{
				return ResolvePerScenarioCellData();
			}
			return false;
		}

		internal bool ResolveSharedCellData()
		{
			if (asset != null)
			{
				return asset.ResolveSharedCellData(cellSharedDataAsset, cellSupportDataAsset);
			}
			return false;
		}

		private bool ResolvePerScenarioCellData()
		{
			string text = activeScenario;
			string text2 = otherScenario;
			int num;
			string text3;
			ProbeReferenceVolume.Cell[] cells;
			int num2;
			int num3;
			long num4;
			if (text != null)
			{
				num = ((scenarios.TryGetValue(text, out var value) && asset.ResolvePerScenarioCellData(value.cellDataAsset, value.cellOptionalDataAsset, 0)) ? 1 : 0);
				text3 = otherScenario;
				if (text3 != null)
				{
					goto IL_014a;
				}
				cells = asset.cells;
				num2 = cells.Length;
				num3 = 0;
				num4 = 0L;
			}
			else
			{
				if (text2 != null)
				{
					text3 = text2;
					num = 0;
					goto IL_014a;
				}
				num = 0;
				cells = asset.cells;
				num2 = cells.Length;
				num3 = 0;
				num4 = 0L;
			}
			goto IL_027d;
			IL_014a:
			if (!scenarios.TryGetValue(text3, out var value2))
			{
				cells = asset.cells;
				num2 = cells.Length;
				num3 = 0;
				num4 = 0L;
			}
			else
			{
				num += (asset.ResolvePerScenarioCellData(value2.cellDataAsset, value2.cellOptionalDataAsset, num) ? 1 : 0);
				cells = asset.cells;
				num2 = cells.Length;
				num3 = 0;
				num4 = 0L;
			}
			IL_027d:
			while (num3 < num2)
			{
				cells[(nint)num4].hasTwoScenarios = num == 2;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			return num == ((text2 == null) ? 1 : 2);
		}

		internal void QueueAssetLoading()
		{
			if (!(asset == null))
			{
				ProbeVolumeAsset probeVolumeAsset = asset;
				if (((global::UnityEngine.Vector3Int)probeVolumeAsset.maxCellPosition).x >= ((global::UnityEngine.Vector3Int)probeVolumeAsset.minCellPosition).x && ((global::UnityEngine.Vector3Int)probeVolumeAsset.maxCellPosition).y >= ((global::UnityEngine.Vector3Int)probeVolumeAsset.minCellPosition).y && ((global::UnityEngine.Vector3Int)probeVolumeAsset.maxCellPosition).z >= ((global::UnityEngine.Vector3Int)probeVolumeAsset.minCellPosition).z && ResolvePerScenarioCellData())
				{
					ProbeReferenceVolume.instance.AddPendingAssetLoading(asset);
					assetLoaded = true;
				}
			}
		}

		internal void QueueAssetRemoval()
		{
			if (asset != null)
			{
				ProbeReferenceVolume.instance.AddPendingAssetRemoval(asset);
			}
			assetLoaded = false;
		}

		private void OnEnable()
		{
			ProbeReferenceVolume.instance.RegisterPerSceneData(this);
			if (ProbeReferenceVolume.instance.sceneData != null)
			{
				Initialize();
			}
		}

		private void OnDisable()
		{
			QueueAssetRemoval();
			otherScenario = null;
			activeScenario = null;
			ProbeReferenceVolume.instance.UnregisterPerSceneData(this);
		}

		internal void Initialize()
		{
			bool flag = ResolveSharedCellData();
			QueueAssetRemoval();
			activeScenario = ProbeReferenceVolume.instance.sceneData.lightingScenario;
			otherScenario = ProbeReferenceVolume.instance.sceneData.otherScenario;
			QueueAssetLoading();
		}

		internal void UpdateActiveScenario(string activeScenario, string otherScenario)
		{
			if (asset == null)
			{
				return;
			}
			this.activeScenario = activeScenario;
			this.otherScenario = otherScenario;
			if (assetLoaded)
			{
				if (!ResolvePerScenarioCellData())
				{
					QueueAssetRemoval();
				}
			}
			else
			{
				QueueAssetLoading();
			}
		}
	}
}
