using System.Collections.Generic;
using Sekai.Core;
using UnityEngine;

public abstract class NodeBase
{
	protected abstract global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; set; }

	public abstract string NodeName { get; }

	public global::UnityEngine.Transform Transform { get; protected set; }

	public virtual void Initialize(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> timelineBindingObj, global::UnityEngine.Transform root)
	{
		TimelineBindingObject = timelineBindingObj;
		if (root.childCount >= 1)
		{
			int num = 0;
			while (true)
			{
				global::UnityEngine.Transform child = root.GetChild(num);
				if (!child.name.Equals(NodeName))
				{
					if (num + 1 >= root.childCount)
					{
						break;
					}
					num++;
					continue;
				}
				Transform = child;
				break;
			}
		}
		if (Transform == null)
		{
			Transform = new global::UnityEngine.GameObject(NodeName).transform;
			Transform.SetParent(root);
			Transform.localPosition = global::UnityEngine.Vector3.zero;
			Transform.localRotation = global::UnityEngine.Quaternion.identity;
			Transform.localScale = global::UnityEngine.Vector3.one;
		}
	}

	public abstract void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData);

	public virtual void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData, global::Sekai.Core.MusicVideoData parentMusicVideoData)
	{
		OnLoad(runtimeMvData, mvData);
	}

	public virtual void OnReset()
	{
	}

	public virtual void Unload()
	{
	}
}
