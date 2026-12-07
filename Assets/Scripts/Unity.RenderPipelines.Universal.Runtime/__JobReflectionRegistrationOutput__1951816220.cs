using System;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Rendering.Universal;

internal class __JobReflectionRegistrationOutput__1951816220
{
	public static void CreateJobReflectionData()
	{
		try
		{
			global::Unity.Jobs.IJobExtensions.EarlyJobInit<global::UnityEngine.Rendering.Universal.DecalCreateDrawCallSystem.DrawCallJob>();
		}
		catch (global::System.Exception ex)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(global::UnityEngine.Rendering.Universal.DecalCreateDrawCallSystem.DrawCallJob));
		}
		try
		{
			global::UnityEngine.Jobs.IJobParallelForTransformExtensions.EarlyJobInit<global::UnityEngine.Rendering.Universal.DecalUpdateCachedSystem.UpdateTransformsJob>();
		}
		catch (global::System.Exception ex2)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(global::UnityEngine.Rendering.Universal.DecalUpdateCachedSystem.UpdateTransformsJob));
		}
		try
		{
			global::Unity.Jobs.IJobForExtensions.EarlyJobInit<global::UnityEngine.Rendering.Universal.LightMinMaxZJob>();
		}
		catch (global::System.Exception ex3)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(global::UnityEngine.Rendering.Universal.LightMinMaxZJob));
		}
		try
		{
			global::Unity.Jobs.IJobForExtensions.EarlyJobInit<global::UnityEngine.Rendering.Universal.ReflectionProbeMinMaxZJob>();
		}
		catch (global::System.Exception ex4)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex4, typeof(global::UnityEngine.Rendering.Universal.ReflectionProbeMinMaxZJob));
		}
		try
		{
			global::Unity.Jobs.IJobForExtensions.EarlyJobInit<global::UnityEngine.Rendering.Universal.TileRangeExpansionJob>();
		}
		catch (global::System.Exception ex5)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex5, typeof(global::UnityEngine.Rendering.Universal.TileRangeExpansionJob));
		}
		try
		{
			global::Unity.Jobs.IJobForExtensions.EarlyJobInit<global::UnityEngine.Rendering.Universal.TilingJob>();
		}
		catch (global::System.Exception ex6)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex6, typeof(global::UnityEngine.Rendering.Universal.TilingJob));
		}
		try
		{
			global::Unity.Jobs.IJobForExtensions.EarlyJobInit<global::UnityEngine.Rendering.Universal.ZBinningJob>();
		}
		catch (global::System.Exception ex7)
		{
			global::Unity.Jobs.EarlyInitHelpers.JobReflectionDataCreationFailed(ex7, typeof(global::UnityEngine.Rendering.Universal.ZBinningJob));
		}
	}

	[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
