using System.Collections.Generic;
using Sekai.Rendering;
using UnityEngine;

public class SekaiCharacterReflectionOffSettings : global::UnityEngine.MonoBehaviour
{
	private static global::System.Collections.Generic.List<global::Sekai.Rendering.ISekaiCharacterReflectionOff> currentCharacterReflectionOffs = new global::System.Collections.Generic.List<global::Sekai.Rendering.ISekaiCharacterReflectionOff>();

	private static int memberCount;

	public static global::System.Collections.Generic.List<global::Sekai.Rendering.ISekaiCharacterReflectionOff> CurrentCharacterReflectionOffs => currentCharacterReflectionOffs;

	public static bool isHidingAll { get; private set; }

	public static void Clear()
	{
		isHidingAll = false;
		ClearCharacterReflection();
		ClearMemberNum();
	}

	public static void ClearCharacterReflection()
	{
		global::System.Collections.Generic.List<global::Sekai.Rendering.ISekaiCharacterReflectionOff> list = currentCharacterReflectionOffs;
		if (list != null)
		{
			int count = list.Count;
			list.Clear();
		}
	}

	public static void SetMemberNum(int num)
	{
		memberCount = num;
	}

	public static void ClearMemberNum()
	{
		memberCount = 0;
	}

	public static void SetIsHidingAll(bool useAnyClip)
	{
		isHidingAll = useAnyClip;
	}

	public static void RegisterCharacterReflectionOff(global::Sekai.Rendering.ISekaiCharacterReflectionOff characterReflectionOff)
	{
		if (characterReflectionOff != null && characterReflectionOff.IsReflectionHiding && !currentCharacterReflectionOffs.Contains(characterReflectionOff))
		{
			currentCharacterReflectionOffs.Add(characterReflectionOff);
		}
	}

	public static void UnregisterCharacterReflectionOff(global::Sekai.Rendering.ISekaiCharacterReflectionOff characterReflectionOff)
	{
		if (characterReflectionOff != null && currentCharacterReflectionOffs.Contains(characterReflectionOff))
		{
			currentCharacterReflectionOffs.Remove(characterReflectionOff);
		}
	}

	public static bool ExistCharacterReflection()
	{
		return currentCharacterReflectionOffs.Count == memberCount;
	}
}
