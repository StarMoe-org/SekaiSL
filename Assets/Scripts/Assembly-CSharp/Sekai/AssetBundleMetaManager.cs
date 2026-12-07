using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class AssetBundleMetaManager : global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleMetaManager>
	{
		private string metaMapPath;

		private AssetBundleClientMetaInfo clientMetaDataMap;

		private global::System.Collections.IEnumerator updateMetaCoroutine;

		private string metaStoragePath = string.Empty;

		private string metaMapName = "AssetBundleMetaMap";

		private global::System.Collections.Generic.List<string> removeAssetBundlePrefixList = new global::System.Collections.Generic.List<string>();

		private global::System.Action onUpdateMetaFinish;

		private const int AssetDeleteDays = 15;

		private void InitLocalPaths()
		{
			CreateCachePath();
			if (!global::System.IO.Directory.Exists(metaStoragePath))
			{
				global::CP.FileUtility.CreateDirectory(metaStoragePath);
			}
		}

		private void CreateCachePath()
		{
			metaStoragePath = global::UnityEngine.Application.persistentDataPath + "/metamap";
		}

		public void Initialize()
		{
			InitLocalPaths();
			metaMapPath = global::System.IO.Path.Combine(metaStoragePath, metaMapName);
			if (!removeAssetBundlePrefixList.IsNullOrEmpty())
			{
				return;
			}
			removeAssetBundlePrefixList = new global::System.Collections.Generic.List<string>();
			var prefixAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>("RemoveAssetBundlePrefix/assetBundleMetaPrefix");
			if (prefixAsset == null || string.IsNullOrEmpty(prefixAsset.text))
			{
				return;
			}
			global::System.IO.StringReader stringReader = new global::System.IO.StringReader(prefixAsset.text);
			if ((uint)stringReader.Peek() >> 31 << 31 != 0)
			{
				return;
			}
			do
			{
				string text = stringReader.ReadLine();
				string[] array = text.Split(',');
				object[] array2;
				string formatMessage;
				if (array[0] == string.Empty)
				{
					array2 = new object[1];
					if (!(text is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = text;
					formatMessage = "{0}が入力されていません";
				}
				else
				{
					if (!removeAssetBundlePrefixList.Contains(array[0]))
					{
						removeAssetBundlePrefixList.Add(array[0]);
						continue;
					}
					array2 = new object[1];
					if (!(text is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = text;
					formatMessage = "{0}は既に存在しています";
				}
				global::CP.LogUtility.LogError(formatMessage, array2);
			}
			while ((uint)stringReader.Peek() >> 31 << 31 == 0);
		}

		public void SetAssetBundleMeta()
		{
			if (global::System.IO.File.Exists(metaMapPath))
			{
				clientMetaDataMap = global::CP.BinarySerializer.Deserialize<AssetBundleClientMetaInfo>(global::CP.FileUtility.ReadAllBytes(metaMapPath));
				return;
			}
			AssetBundleClientMetaInfo assetBundleClientMetaInfo = new AssetBundleClientMetaInfo();
			assetBundleClientMetaInfo.metaMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleClientMetaElement>();
			clientMetaDataMap = assetBundleClientMetaInfo;
		}

		public void UpdateClientMetaLastCheckDate(string assetBundleName)
		{
			if (clientMetaDataMap == null || !removeAssetBundlePrefixList.Any(assetBundleName.StartsWith))
			{
				return;
			}
			long ticks = TimeUtility.GetCurrentTime().Ticks;
			if (clientMetaDataMap.metaMap.ContainsKey(assetBundleName))
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsClientBundleFile(assetBundleName);
				global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleClientMetaElement> metaMap = clientMetaDataMap.metaMap;
				if (flag)
				{
					metaMap[assetBundleName].lastAccess = ticks;
				}
				else
				{
					bool flag2 = metaMap.Remove(assetBundleName);
				}
			}
			else
			{
				global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleClientMetaElement> metaMap2 = clientMetaDataMap.metaMap;
				AssetBundleClientMetaElement assetBundleClientMetaElement = new AssetBundleClientMetaElement();
				assetBundleClientMetaElement.lastAccess = ticks;
				metaMap2.Add(assetBundleName, assetBundleClientMetaElement);
			}
		}

		public void RemoveClientMetaLastCheckDate(string assetBundleName)
		{
			AssetBundleClientMetaInfo assetBundleClientMetaInfo = clientMetaDataMap;
			if (assetBundleClientMetaInfo != null && assetBundleClientMetaInfo.metaMap.ContainsKey(assetBundleName))
			{
				clientMetaDataMap.metaMap.Remove(assetBundleName);
			}
		}

		public void StartUpdateAllClientMeta(global::System.Collections.Generic.List<string> info, global::System.Action onFinish)
		{
			onUpdateMetaFinish = onFinish;
			global::CP.SystemUtility.StopCoroutine(this, updateMetaCoroutine);
			updateMetaCoroutine = UpdateAllClientMeta(info);
			StartCoroutine(updateMetaCoroutine);
		}

		private global::System.Collections.IEnumerator UpdateAllClientMeta(global::System.Collections.Generic.List<string> info)
		{
			if (clientMetaDataMap != null)
			{
				global::System.DateTime nowTime = TimeUtility.GetCurrentTime();
				global::System.DateTime dateTime = new global::System.DateTime(clientMetaDataMap.lastCheckDate).AddDays(7.0);
				long lastCheckDate = clientMetaDataMap.lastCheckDate;
				bool showsAssetRemovingScreen = lastCheckDate != 0L;
				if (lastCheckDate == 0L || !(dateTime > nowTime))
				{
					global::System.Collections.Generic.List<string> bundleNameList = info.Where((string bundle) => removeAssetBundlePrefixList.Any((string name) => bundle.StartsWith(name))).ToList();
					int count = bundleNameList.Count;
					
					int length = count;
					int i = 0;
					int num = 0;
					while (num < length)
					{
						if ((uint)(num * -1431655765 + 715827882) <= 1431655764u)
						{
							yield return null;
						}
						string text = bundleNameList[i];
						if (clientMetaDataMap.metaMap.ContainsKey(text))
						{
							global::System.DateTime dateTime2 = new global::System.DateTime(clientMetaDataMap.metaMap[text].lastAccess).AddDays(15.0);
							if (nowTime > dateTime2)
							{
								if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsClientBundleFile(text))
								{
									global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DeleteBundle(text);
								}
								clientMetaDataMap.metaMap.Remove(text);
							}
						}
						else
						{
							UpdateClientMetaLastCheckDate(text);
						}
						int num2 = i;
						i = num2 + 1;
						num = num2 + 1;
					}
					clientMetaDataMap.lastCheckDate = nowTime.Ticks;
					SaveClientAssetBundleMetaMapCore();
					onUpdateMetaFinish?.Invoke();
					onUpdateMetaFinish = null;
					yield break;
				}
			}
			onUpdateMetaFinish?.Invoke();
			onUpdateMetaFinish = null;
		}

		public void SaveClientAssetBundleMetaMapCore()
		{
			if (string.IsNullOrEmpty(metaMapPath))
			{
				Initialize();
			}
			if (clientMetaDataMap == null)
			{
				SetAssetBundleMeta();
			}
			AssetBundleClientMetaInfo data = clientMetaDataMap;
			try
			{
				global::CP.FileUtility.WriteAllBytes(data: global::CP.BinarySerializer.Serialize(data), path: metaMapPath);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void ClearCache()
		{
			try
			{
				CreateCachePath();
				if (global::System.IO.Directory.Exists(metaStoragePath))
				{
					global::CP.FileUtility.DeleteDirectory(metaStoragePath, sw: true);
				}
				clientMetaDataMap = null;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
