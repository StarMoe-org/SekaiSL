#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2011 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

/*---------------------------
 * Force Load Data with Async Method Defines
 *---------------------------*/
#if UNITY_WEBGL
	#define CRIWARE_FORCE_LOAD_ASYNC
#endif

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
#if !UNITY_EDITOR && (UNITY_WINRT && !ENABLE_IL2CPP)
using System.Reflection;
#endif

/*==========================================================================
 *      CRI Atom Unity Integration
 *=========================================================================*/

/**
 * \addtogroup CRIATOM_UNITY_INTEGRATION
 * @{
 */

namespace CriWare {

/**
 * <summary>Global class of the CRI Atom library.</summary>
 * <remarks>
 * <para header='Description'>Class that contains the initialization functions of the CRI Atom library as well as the definitions of the types used within the library. <br/></para>
 * </remarks>
 */
public static class CriAtomPlugin
{
	#region Editor/Runtime共通

#if UNITY_EDITOR
	public static bool showDebugLog = false;
	public delegate void PreviewCallback();
	public static PreviewCallback previewCallback = null;
#endif

	public static void Log(string log)
	{
	#if UNITY_EDITOR
		if (CriAtomPlugin.showDebugLog) {
			Debug.Log(log);
		}
	#endif
	}

	/* 初期化カウンタ */
	private static int initializationCount = 0;

	public static bool isInitialized { get { return initializationCount > 0; } }
	
	internal static bool UsesInGamePreview { get; private set; } = false;

	// インゲームプレビュー有効時のみ、ACB末尾に余白を足した連続バッファを作る。
	// ※無効時は元配列をそのまま返す。
	internal static byte[] PrepareAcbDataForLoad(byte[] acbData)
	{
		if (acbData == null)
		{
			return null;
		}

		if (!UsesInGamePreview)
		{
			return acbData;
		}

		int extraWorkSize = CriAtomExAcf.GetExtraWorkSizeForLoadAcbData();
		if (extraWorkSize <= 0)
		{
			return acbData;
		}

		byte[] expanded = new byte[acbData.Length + extraWorkSize];
		// 元のACBデータを拡張バッファの先頭にコピーし、末尾を追加ワーク領域として残す
		Buffer.BlockCopy(acbData, 0, expanded, 0, acbData.Length);
		return expanded;
	}

	/* @cond notpublic */
	public static byte[] PrepareAcfDataForRegister(byte[] acfData)
	{
		if (acfData == null)
		{
			return null;
		}

		if (!UsesInGamePreview)
		{
			return acfData;
		}

		int extraWorkSize = CriAtomEx.GetExtraWorkSizeForRegisterAcfData();
		if (extraWorkSize <= 0)
		{
			return acfData;
		}

		byte[] expanded = new byte[acfData.Length + extraWorkSize];
		Buffer.BlockCopy(acfData, 0, expanded, 0, acfData.Length);
		return expanded;
	}
	/* @endcond */

	/**
	 * <summary>Event just before the Atom library initialization</summary>
	 * <remarks>
	 * <para header='Description'>This is a callback event that is called just before the Atom library is initialized. <br/>
	 * Once called, the content will not be cleared.</para>
	 * </remarks>
	 */
	public static event System.Action OnBeforeInitialize = null;

	/**
	 * <summary>Event immediately after the Atom library initialization</summary>
	 * <remarks>
	 * <para header='Description'>This is a callback event that is called just before the Atom library is initialized. <br/>
	 * Once called, the content will be cleared.</para>
	 * </remarks>
	 */
	public static event System.Action OnInitialized = null;

	/**
	 * <summary>Event just before the end of the Atom library</summary>
	 * <remarks>
	 * <para header='Description'>This is a callback event that is called just before the Atom library is closed. <br/>
	 * Once called, the content will not be cleared.</para>
	 * </remarks>
	 */
	public static event System.Action OnBeforeFinalize = null;

	/**
	 * <summary>Event immediately after finalizing the Atom library</summary>
	 * <remarks>
	 * <para header='Description'>The callback event being called immediately after the Atom library finalization.<br/>
	 * When called after finalizing the library, the contents will be cleared.</para>
	 * </remarks>
	 */
	public static event System.Action OnFinalized = null;

	/**
	 * <summary>Execution of the Cue Link callback</summary>
	 * <remarks>
	 * <para header='Description'>A function to execute a Cue Link callback event triggered by the Atom Server thread. <br/>
	 * When this function is called, the callback function registered in CriAtomEx::OnCueLinkCallback will be executed if an event has occurred.</para>
	 * <para header='Note'>This function is called periodically by the CriAtomServer component and usually does not need to be called by the user.<br/>
	 * Calls this function if callbacks are needed when the application is not running (e.g. in an Editor extension).</para>
	 * </remarks>
	 */
	public static void ExecuteQueuedCueLinkCallbacks()
	{
		if (CriAtom.HasCueLinkCallback){
			CRIWARE6B9656CC();
		}
	}

	/**
	 * <summary>Execution of the sequence event callback</summary>
	 * <remarks>
	 * <para header='Description'>A function to execute a callback event synchronized with a callback marker triggered by the Atom Server thread. <br/>
	 * When this function is called, the callback function registered in CriAtomExSequencer::OnCallback will be executed if an event has occurred.</para>
	 * <para header='Note'>This function is called periodically by the CriAtomServer component and usually does not need to be called by the user.<br/>
	 * Calls this function if callbacks are needed when the application is not running (e.g. in an Editor extension).</para>
	 * </remarks>
	 */
	public static void ExecuteQueuedEventCallbacks()
	{
		if (CriAtom.HasUserCallback){
			CRIWARE7ABCA0A2();
		}
	}

	/**
	 * <summary>Execution of the beat synchronization callback</summary>
	 * <remarks>
	 * <para header='Description'>A function to execute a beat-synchronized callback event triggered by the Atom Server thread. <br/>
	 * When this function is called, the callback functions registered in CriAtomExPlayer::OnBeatSyncCallback and CriAtomExBeatSync::OnCallback will be executed if an event has occurred.</para>
	 * <para header='Note'>This function is called periodically by the CriAtomServer component and usually does not need to be called by the user.<br/>
	 * Calls this function if callbacks are needed when the application is not running (e.g. in an Editor extension).</para>
	 * </remarks>
	 */
	public static void ExecuteQueuedBeatSyncCallbacks()
	{
		if (CriAtom.HasBeatSyncCallback){
			CRIWAREF0082817();
		}
	}

	private static List<IntPtr> effectInterfaceList = null;
	public static bool GetAudioEffectInterfaceList(out List<IntPtr> effect_interface_list)
	{
		if (CriAtomPlugin.IsLibraryInitialized() == true) {
			effect_interface_list = null;
			return false;
		}
		if (effectInterfaceList == null) {
			effectInterfaceList = new List<IntPtr>();
		}
		effect_interface_list = effectInterfaceList;
		return true;
	}

	public static void SetConfigParameters(int max_virtual_voices,
		int max_voice_limit_groups, int max_categories,
		System.Byte max_aisacs, System.Byte max_bus_sends,
		int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame,
		int max_cuelink_callbacks_per_frame,
		int num_standard_memory_voices, int num_standard_streaming_voices,
		int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices,
		int output_sampling_rate, int num_asr_output_channels, CriAtom.SpeakerMapping speakerMapping,
		bool uses_in_game_preview, float server_frequency,
		int max_parameter_blocks,  int categories_per_playback,
		int max_faders, int num_buses, float max_pitch,
		CriAtomEx.SoundRendererType sound_renderer_type, bool enable_sonicsync_for_common,
		bool enable_atom_sound_disabled_mode, bool disable_aisac_graph_curve_type)
	{
		CRIWARE1E06F107(max_virtual_voices,
			max_voice_limit_groups, max_categories,
			max_aisacs, max_bus_sends,
			max_sequence_events_per_frame, max_beatsync_callbacks_per_frame,
			max_cuelink_callbacks_per_frame,
			num_standard_memory_voices, num_standard_streaming_voices,
			num_hca_mx_memory_voices, num_hca_mx_streaming_voices,
			output_sampling_rate, num_asr_output_channels, speakerMapping,
			uses_in_game_preview, server_frequency,
			max_parameter_blocks, categories_per_playback,
			max_faders, num_buses, max_pitch, sound_renderer_type, enable_sonicsync_for_common,
			enable_atom_sound_disabled_mode, disable_aisac_graph_curve_type
			);

		UsesInGamePreview = uses_in_game_preview;
		CriAtomPlugin.isConfigured = true;
	}

	public static void SetConfigMonitorParametes(int max_preview_objects,
		int communication_buffer_size, int playback_position_update_interval)
	{
		Debug.Assert(max_preview_objects >= 0 && communication_buffer_size >= 0 && playback_position_update_interval >= 0);
		CRIWARE0C534427((uint)max_preview_objects,
			(uint)(communication_buffer_size * 1024), playback_position_update_interval);
	}

	public static void SetConfigAdditionalParameters_EDITOR(bool enable_user_pcm_output, int user_pcm_buffer_length)
	{
		CRIWARE503D6EC0(enable_user_pcm_output);
		CriAtomExAsr.SetPcmBufferSize(user_pcm_buffer_length);
	}

	public static void SetConfigAdditionalParameters_PC(long buffering_time_pc, bool use_microsoft_spatial_sound)
	{
		CRIWARE0B886AF3(buffering_time_pc, use_microsoft_spatial_sound);
	}

	/* @cond excludele */
	public static void SetConfigAdditionalParameters_LINUX(CriAtomConfig.LinuxOutput output, int pulse_latency_usec)
	{
		CRIWARE80CA213E((int)output, pulse_latency_usec);
	}
	/* @endcond */

	public static void SetConfigAdditionalParameters_IOS(bool enable_sonicsync, uint buffering_time_ios, bool override_ipod_music_ios, bool enable_os_notification_handling)
	{
		CRIWARE3B3A1489(enable_sonicsync, buffering_time_ios, override_ipod_music_ios, enable_os_notification_handling);
	}

	public static void SetConfigAdditionalParameters_ANDROID(bool enable_sonicsync,
															 int num_low_delay_memory_voices, int num_low_delay_streaming_voices,
															 int sound_buffering_time,        int sound_start_buffering_time,
															 bool use_fast_mixer,             bool use_aaudio,
															 int stream_type)
	{
		if (!enable_sonicsync) {
			stream_type = 0;
		}
		CRIWAREAB4E051A(enable_sonicsync,
														   num_low_delay_memory_voices, num_low_delay_streaming_voices,
														   sound_buffering_time,        sound_start_buffering_time,
														   use_fast_mixer,              stream_type);
#if !UNITY_EDITOR && UNITY_ANDROID
		if (use_fast_mixer == true) {
			IntPtr android_context = IntPtr.Zero;
			using (AndroidJavaClass jc = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaObject activity = jc.GetStatic<AndroidJavaObject>("currentActivity")) {
				android_context = activity.GetRawObject();
				CRIWAREE3D93D72(android_context);
			}
		}
		CRIWARE32CB33E6(use_aaudio);
#endif
	}

	/* @cond excludele */
	public static void SetConfigAdditionalParameters_VITA(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, int num_mana_decoders)
	{
		#if !UNITY_EDITOR && UNITY_PSP2
		CRIWARED9BEF76A(num_atrac9_memory_voices, num_atrac9_streaming_voices, num_mana_decoders);
		#endif
	}

	public static void SetConfigAdditionalParameters_PS4(int num_atrac9_memory_voices, int num_atrac9_streaming_voices,
														 bool use_audio3d, int num_audio3d_memory_voices, int num_audio3d_streaming_voices, int num_mp4_streaming_voices)
	{
		#if !UNITY_EDITOR && (UNITY_PS4 || UNITY_PS5)
		CRIWARE02035F92(num_atrac9_memory_voices, num_atrac9_streaming_voices,
														use_audio3d, num_audio3d_memory_voices, num_audio3d_streaming_voices,  num_mp4_streaming_voices);
		#endif
	}

	public static void SetConfigAdditionalParameters_PS5(int max_channel_ports, int max_object_ports, int num_mp4_streaming_voices)
	{
		#if !UNITY_EDITOR && (UNITY_PS5)
		CRIWARE281BC00D(max_channel_ports, max_object_ports, num_mp4_streaming_voices);
		#endif
	}

	public static void SetConfigAdditionalParameters_SWITCH(bool enable_sonicsync, int num_opus_memory_voices,
															int num_opus_streaming_voices, bool init_socket) {
		#if !UNITY_EDITOR && UNITY_SWITCH
		CRIWARE432492EB(enable_sonicsync, num_opus_memory_voices, num_opus_streaming_voices, init_socket);
		#endif
	}
	
	public static void SetConfigAdditionalParameters_SWITCH2(int num_opus_memory_voices,int num_opus_streaming_voices, bool init_socket) {
		#if !UNITY_EDITOR && false
		CRIWARE6D0F3842(num_opus_memory_voices, num_opus_streaming_voices, init_socket);
		#endif
	}

	public static void SetConfigAdditionalParameters_WEBGL(int num_webaudio_voices, bool use_webaudio_mixer, int webaudio_buffering_time)
	{
		#if UNITY_WEBGL
		CRIWARE75E805BE(num_webaudio_voices, use_webaudio_mixer, webaudio_buffering_time);
		#endif
	}
	/* @endcond */

	public static void SetMaxSamplingRateForStandardVoicePool(int sampling_rate_for_memory, int sampling_rate_for_streaming)
	{
		CRIWARE10ED6C77(sampling_rate_for_memory, sampling_rate_for_streaming);
	}

	public static int GetRequiredMaxVirtualVoices(CriAtomConfig atomConfig)
	{
		/* バーチャルボイスは、全ボイスプールのボイスの合計値よりも多くなくてはならない */
		int requiredVirtualVoices = 0;

		requiredVirtualVoices += atomConfig.standardVoicePoolConfig.memoryVoices;
		requiredVirtualVoices += atomConfig.standardVoicePoolConfig.streamingVoices;
		requiredVirtualVoices += atomConfig.hcaMxVoicePoolConfig.memoryVoices;
		requiredVirtualVoices += atomConfig.hcaMxVoicePoolConfig.streamingVoices;

		#if UNITY_ANDROID
		requiredVirtualVoices += atomConfig.androidLowLatencyStandardVoicePoolConfig.memoryVoices;
		requiredVirtualVoices += atomConfig.androidLowLatencyStandardVoicePoolConfig.streamingVoices;
	/* @cond excludele */
		#elif UNITY_PSP2
		requiredVirtualVoices += atomConfig.vitaAtrac9VoicePoolConfig.memoryVoices;
		requiredVirtualVoices += atomConfig.vitaAtrac9VoicePoolConfig.streamingVoices;
	/* @endcond */
		#endif

		return requiredVirtualVoices;
	}

	public static void InitializeLibrary()
	{
		CriWare.Common.CheckBinaryVersionCompatibility();

		/* 初期化カウンタの更新 */
		CriAtomPlugin.initializationCount++;
		if (CriAtomPlugin.initializationCount != 1) {
			return;
		}

		/* シーン実行前に初期化済みの場合は終了させる */
		if (CriAtomPlugin.IsLibraryInitialized() == true) {
			CriAtomPlugin.FinalizeLibrary();
			CriAtomPlugin.initializationCount = 1;
		}

		/* 初期化パラメータが設定済みかどうかを確認 */
		if (CriAtomPlugin.isConfigured == false) {
			Debug.Log("[CRIWARE] Atom initialization parameters are not configured. "
				+ "Initializes Atom by default parameters.");
		}

		/* 依存ライブラリの初期化 */
		CriFsPlugin.InitializeLibrary();

		/* ライブラリの初期化 */
		OnBeforeInitialize?.Invoke();
		CriAtomPlugin.CRIWARE874EDA5D();
		OnInitialized?.Invoke();
		OnInitialized = null;

	/* @cond excludele */
		/* ユーザカスタムエフェクトプラグインのインタフェースを登録 */
	#if !UNITY_EDITOR && UNITY_PSP2
		// unsupported
	#else
		if (effectInterfaceList != null)
		{
			for (int i = 0; i < effectInterfaceList.Count; i++)
			{
				CriAtomExAsr.RegisterEffectInterface(effectInterfaceList[i]);
			}
		}
	#endif
	/* @endcond */

		/* CriAtomServerのインスタンスを生成 */
		#if UNITY_EDITOR
		/* ゲームプレビュー時のみ生成する */
		if (UnityEngine.Application.isPlaying) {
			CriAtomServer.CreateInstance();
		}
		#else
		CriAtomServer.CreateInstance();
		#endif

		/* CriAtomListenerが存在しない場合のためのダミーリスナーを生成 */
		CriAtomListener.CreateDummyNativeListener();
	}

	public static bool IsLibraryInitialized()
	{
		/* ライブラリが初期化済みかチェック */
		return CRIWAREAEE98D7A();
	}

	public static void FinalizeLibrary()
	{
		/* 初期化カウンタの更新 */
		CriAtomPlugin.initializationCount--;
		if (CriAtomPlugin.initializationCount < 0) {
			CriAtomPlugin.initializationCount = 0;
			if (CriAtomPlugin.IsLibraryInitialized() == false) {
				return;
			}
		}
		if (CriAtomPlugin.initializationCount != 0) {
			return;
		}

		/* CriAtomListenerが存在しない場合のためのダミーリスナーを破棄 */
		CriAtomListener.DestroyDummyNativeListener();

		/* CriAtomServerのインスタンスを破棄 */
		CriAtomServer.DestroyInstance();

		/* 未破棄のDisposableを破棄 */
		CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Atom);

		/* ユーザエフェクトインタフェースのリストをクリア */
		if (effectInterfaceList != null) {
			effectInterfaceList.Clear();
			effectInterfaceList = null;
		}

		/* ライブラリの終了 */
		OnBeforeFinalize?.Invoke();
		CriAtomPlugin.CRIWARE380D96FC();
		
		UsesInGamePreview = false;

		OnFinalized?.Invoke();
		OnFinalized = null;

		/* 依存ライブラリの終了 */
		CriFsPlugin.FinalizeLibrary();
	}

#if UNITY_EDITOR
	[UnityEditor.InitializeOnLoadMethod]
	private static void RegisterForceFinalize(){
		UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += ForceFinalize;
	}
	
	private static void ForceFinalize()
	{
		if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode){
			return;
		}
		initializationCount = 1;
		FinalizeLibrary();
	}
#endif

	public static void Pause(bool pause)
	{
		if (isInitialized) {
			CRIWARE43F8CB5E(pause);
		}
	}

	private static bool isConfigured = false;
	private static float timeSinceStartup = 0;
	private static CriWare.Common.CpuUsage cpuUsage;
	public static CriWare.Common.CpuUsage GetCpuUsage()
	{
		float currentTimeSinceStartup = Time.realtimeSinceStartup;
		if (currentTimeSinceStartup - timeSinceStartup > 1.0f) {
			CriAtomEx.PerformanceInfo info;
			CriAtomEx.GetPerformanceInfo(out info);

			cpuUsage.last = info.lastServerTime * 100.0f / info.averageServerInterval;
			cpuUsage.average = info.averageServerTime * 100.0f / info.averageServerInterval;
			cpuUsage.peak = info.maxServerTime * 100.0f / info.averageServerInterval;

			CriAtomEx.ResetPerformanceMonitor();
			timeSinceStartup = currentTimeSinceStartup;
		}
		return cpuUsage;
	}

	/**
	 * <summary>Gets the output sampling rate</summary>
	 * <returns>Output sampling rate</returns>
	 * <remarks>
	 * <para header='Description'>Gets the sampling rate of the PCM data output by the Atom library.</para>
	 * </remarks>
	 */
	public static int GetOutputSamplingRate()
	{
		return CRIWARE01A2ECB0();
	}


	/**
	 * <summary>Gets the number of output channels</summary>
	 * <returns>The number of output channels</returns>
	 * <remarks>
	 * <para header='Description'>Gets the number of channels of the PCM data output by the Atom library.</para>
	 * </remarks>
	 */
	 public static int GetOutputChannels()
	{
		return CRIWAREB05B3403();
	}

	public static bool IsInitializedForPcmOutput()
	{
	#if UNITY_EDITOR
		return CRIWARE36F4C206();
	#else
		return false;
	#endif
	}

	private static int CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT = 0;
	private static ushort CRIATOMPARAMETER2_ID_INVALID = ushort.MaxValue;

	public static ushort GetLoopCountParameterId()
	{
		ushort ret = CRIWAREBA22AA6A(CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT);
		if (ret == CRIATOMPARAMETER2_ID_INVALID) {
			throw new Exception("GetNativeParameterId failed.");
		}
		return ret;
	}

	/**
	 * <summary>Get waveform data in the Cue</summary>
	 * <returns>Whether the acquisition succeeded</returns>
	 * <param name='acb'>ACB handle</param>
	 * <param name='cueName'>Cue name</param>
	 * <param name='decodeLpcmBuffer'>Array to store the data</param>
	 * <remarks>
	 * <para header='Description'>Get the waveform data in the specified Cue. <br/>
	 * If the Cue contains multiple waveforms, only the data for the first one will be returned. <br/>
	 * <br/>
	 * The data is returned as an interleaved array of length [number of samples * number of channels]. <br/>
	 * Please specify an array of sufficient length in <paramref name='decodeLpcmBuffer'/>.<code>
	 * acbHandle.GetWaveFormInfo(cueName, out var waveformInfo);
	 * var resultArray = new short[waveformInfo.numChannels * waveformInfo.numSamples];
	 * CriAtomPlugin.GetWaveSamples(acbHandle, cueName, resultArray);
	 * </code>
	 * </para>
	 * </remarks>
	 */
	public static bool GetWaveSamples(CriAtomExAcb acb, string cueName, System.Int16[] decodeLpcmBuffer)
	{
#if !UNITY_STANDALONE && !UNITY_EDITOR
		throw new NotSupportedException("[CRIWARE] This platform does not support the method CriAtomPlugin.GetWaveSamples");
#else
		var handle = GCHandle.Alloc(decodeLpcmBuffer, GCHandleType.Pinned);
		var result = CRIWAREDCA2E8D4(acb.nativeHandle, cueName, handle.AddrOfPinnedObject(), decodeLpcmBuffer.Length);
		handle.Free();
		return result;
#endif
	}

	/* @cond notpublic */
	public static void DecryptAcb(IntPtr acb_hn, ulong key, ulong nonce)
	{
		temporalStorage = key ^ 0x0017D207B5350050UL;
		CRIWARE65F3B261(acb_hn, CallbackFromNative, IntPtr.Zero);
		temporalStorage = 0;
	}
	/* @endcond */

	/* @cond notpublic */
	/* 変数の一時的な格納場所 */
	private static ulong temporalStorage = 0;
	/* @endcond */

	/* @cond excludele */
	/**
	 * <summary>A structure used to determine whether a file can be loaded</summary>
	 */
	public struct FileOpenCondition
	{
		/**
		 * <summary>Determine whether it is possible to load the ACF file</summary>
		 */
		public bool CanLoadAcf
		{
			get
			{
				var result = freeFilesCount > 0 && freeLoadersCount > 0;
				if (!result)
					Debug.LogWarning("[CRIWARE] Resources for Load ACF not enough. Increase 'Number of Loaders' in Library Initializer.");
				return result;
			}
		}

		/**
		 * <summary>Determine whether it is possible to load the ACB file</summary>
		 */
		public bool CanLoadAcb 
		{ 
			get
			{
				var result = freeFilesCount > 0 && freeLoadersCount > 0;
				if (!result)
					Debug.LogWarning("[CRIWARE] Resources for Load ACB not enough. Increase 'Number of Loaders' in Library Initializer.");
				return result;
			}
		}

		/**
		 * <summary>Determine whether it is possible to load an ACB by specifying the AWB</summary>
		 */
		public bool CanLoadAcbWithAwb
		{
			get
			{
				return CanLoadAcb && CanAttachAwb;
			}
		}

		/**
		 * <summary>Whether it is possible to attach an AWB to a loaded ACB</summary>
		 */
		public bool CanAttachAwb
		{
			get
			{
				var result = freeFilesCount > 0 && freeBindsCount > 0;
				if (!result)
					Debug.LogWarning("[CRIWARE] Resources for Load AWB not enough. Increase 'Number of Binders' in Library Initializer.");
				return result;
			}
		}

		public int freeBindsCount;
		public int freeFilesCount;
		public int freeLoadersCount;
	}

	/**
	 * <summary>Confirm the conditions required for file loading</summary>
	 * <returns>Condition at the time of calling</returns>
	 * <remarks>
	 * <para header='Description'>File loading with Atom requires internal resources for file access.<br/>
	 * Therefore, file loading may not be possible depending on the resources availability.<br/>
	 * It is possible to determine if file loading is possible by checking the properties of the structure returned by this method.<br/></para>
	 * </remarks>
	 */
	public static FileOpenCondition GetFileOpenCondition()
	{
		CriFs.GetNumBinds(out int currentBinds, out int maxBinds, out int bindsLimit);
		CriFs.GetNumOpenedFiles(out int currentFiles, out int maxFiles, out int filesLimit);
		CriFs.GetNumUsedLoaders(out int currentLoaders, out int maxLoaders, out int loadersLimit);

		return new FileOpenCondition
		{
			freeBindsCount = bindsLimit-currentBinds,
			freeFilesCount = filesLimit-currentFiles,
			freeLoadersCount = loadersLimit-currentLoaders,
		};
	}
	/* @endcond */

	#region Private Methods
	/* @cond notpublic */
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate ulong CallbackFromNativeDelegate(System.IntPtr ptr1);

	[AOT.MonoPInvokeCallback(typeof(CallbackFromNativeDelegate))]
	private static ulong CallbackFromNative(System.IntPtr ptr1)
	{
		return temporalStorage;
	}
	/* @endcond */
	#endregion

	#region DLL Import
#if !CRIWARE_ENABLE_HEADLESS_MODE && (UNITY_STANDALONE || UNITY_EDITOR)
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern bool CRIWAREDCA2E8D4(IntPtr acbHn, string cue_name, IntPtr decode_lpcm_buffer, System.Int64 decodeLpcmBufferLength);
#else
	private static bool CRIWAREDCA2E8D4(IntPtr acbHn, string cue_name, IntPtr decode_lpcm_buffer, System.Int64 decodeLpcmBufferLength) {return false;}
#endif
	#if !CRIWARE_ENABLE_HEADLESS_MODE
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE1E06F107(int max_virtual_voices,
		int max_voice_limit_groups, int max_categories,
		System.Byte max_aisacs, System.Byte max_bus_sends,
		int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame,
		int max_cuelink_callbacks_per_frame,
		int num_standard_memory_voices, int num_standard_streaming_voices,
		int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices,
		int output_sampling_rate, int num_asr_output_channels, CriAtom.SpeakerMapping speakerMapping,
		bool uses_in_game_preview, float server_frequency,
		int max_parameter_blocks, int categories_per_playback,
		int max_faders, int num_buses, float max_pitch,
		CriAtomEx.SoundRendererType sound_renderer_type, bool enable_sonicsync_for_common,
		bool enable_atom_sound_disabled_mode, bool disable_aisac_graph_curve_type);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE0C534427(uint max_preivew_objects,
		uint communication_buffer_size, int playback_position_update_interval);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE503D6EC0(bool enable_user_pcm_out_mode);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE0B886AF3(long buffering_time_pc, bool use_microsoft_spatial_sound);

	/* @cond excludele */
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE80CA213E(int output, int pulse_latency_usec);
	/* @endcond */

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE3B3A1489(bool enable_sonicsync, uint buffering_time_ios, bool override_ipod_music_ios, bool enable_os_notification_handling);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWAREAB4E051A(bool enable_sonicsync, 
																				  int num_low_delay_memory_voices, int num_low_delay_streaming_voices,
																				  int sound_buffering_time,        int sound_start_buffering_time,
																				  bool apply_hw_property,          int stream_type);

	#if !UNITY_EDITOR && UNITY_ANDROID
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWAREE3D93D72(IntPtr android_context);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE32CB33E6(bool flag);
	#endif

	/* @cond excludele */
	#if !UNITY_EDITOR && UNITY_PSP2
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARED9BEF76A(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, int num_mana_decoders);
	#endif

	#if !UNITY_EDITOR && (UNITY_PS4 || UNITY_PS5)
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE02035F92(int num_atrac9_memory_voices, int num_atrac9_streaming_voices,
																			  bool use_audio3d, int num_audio3d_memory_voices, int num_audio3d_streaming_voices, int num_mp4_streaming_voices);
	#endif

	#if !UNITY_EDITOR && UNITY_PS5
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE281BC00D(int max_channel_ports, int max_object_ports, int num_mp4_streaming_voices);
	#endif

	#if !UNITY_EDITOR && UNITY_SWITCH
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE432492EB(bool enable_sonicsync, int num_opus_memory_voices,
																				 int num_opus_streaming_voices, bool init_socket);
	#endif

	#if !UNITY_EDITOR && false
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE6D0F3842(int num_opus_memory_voices, int num_opus_streaming_voices, bool init_socket);
	#endif

	#if UNITY_WEBGL
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE75E805BE(int num_webaudio_voices, bool use_webaudio_mixer, int webaudio_buffering_time);
	#endif
	/* @endcond */

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE874EDA5D();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern bool CRIWAREAEE98D7A();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE380D96FC();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE43F8CB5E(bool pause);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern uint CRIWAREB2956D4E();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWARE041B62AF(int code);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWAREB59406BB(IntPtr cbfunc, string separator_string);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWARE6C6D06F3(IntPtr cbfunc);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE7ABCA0A2();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWAREE4D1D1E7(IntPtr cbfunc);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWAREF0082817();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWAREC5F8065D(IntPtr cbfunc);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE6B9656CC();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern void CRIWARE10ED6C77(int sampling_rate_for_memory, int sampling_rate_for_streaming);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWARE813CFB49();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWARE98DA093D();

	/* @cond notpublic */
	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern void CRIWARE65F3B261(IntPtr acb_hn, CallbackFromNativeDelegate func, IntPtr obj);
	/* @endcond */

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	public static extern ushort CRIWAREBA22AA6A(int id);

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern bool CRIWARE36F4C206();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern int CRIWARE01A2ECB0();

	[DllImport(CriWare.Common.pluginName, CallingConvention = CriWare.Common.pluginCallingConvention)]
	private static extern int CRIWAREB05B3403();

	#else
	private static void CRIWARE1E06F107(int max_virtual_voices,
		int max_voice_limit_groups, int max_categories,
		System.Byte max_aisacs, System.Byte max_bus_sends,
		int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame,
		int max_cuelink_callbacks_per_frame,
		int num_standard_memory_voices, int num_standard_streaming_voices,
		int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices,
		int output_sampling_rate, int num_asr_output_channels, CriAtom.SpeakerMapping speakerMapping,
		bool uses_in_game_preview, float server_frequency,
		int max_parameter_blocks, int categories_per_playback,
		int max_faders, int num_buses, float max_pitch,
		CriAtomEx.SoundRendererType sound_renderer_type, bool enable_sonicsync_for_common,
		bool enable_atom_sound_disabled_mode, bool disable_aisac_graph_curve_type) { }
	private static void CRIWARE0C534427(uint max_preivew_objects,
		uint communication_buffer_size, int playback_position_update_interval) { }
	private static void CRIWARE503D6EC0(bool enable_user_pcm_out_mode) { }
	private static void CRIWARE0B886AF3(long buffering_time_pc, bool use_microsoft_spatial_sound) { }
	/* @cond excludele */
	private static void CRIWARE80CA213E(int output, int pulse_latency_usec) { }
	/* @endcond */
	private static void CRIWARE3B3A1489(bool enable_sonicsync, uint buffering_time_ios, bool override_ipod_music_ios, bool enable_os_notification_handling) { }
	private static void CRIWAREAB4E051A(bool enable_sonicsync, 
																		   int num_low_delay_memory_voices, int num_low_delay_streaming_voices,
																		   int sound_buffering_time,        int sound_start_buffering_time,
																		   bool apply_hw_property,          int stream_type) { }
	#if !UNITY_EDITOR && UNITY_ANDROID
	private static void CRIWAREE3D93D72(IntPtr android_context) { }
	private static void CRIWARE32CB33E6(bool flag) { }
	#endif

	/* @cond excludele */
	#if !UNITY_EDITOR && UNITY_PSP2
	private static void CRIWARED9BEF76A(int num_atrac9_memory_voices, int num_atrac9_streaming_voices,
																		int num_mana_decoders) { }
	#endif
	#if !UNITY_EDITOR && (UNITY_PS4 || UNITY_PS5)
	private static void CRIWARE02035F92(int num_atrac9_memory_voices, int num_atrac9_streaming_voices,
																		bool use_audio3d, int num_audio3d_memory_voices, int num_audio3d_streaming_voices, int num_mp4_streaming_voices) { }
	#endif
	#if !UNITY_EDITOR && UNITY_PS5
	private static void CRIWARE281BC00D(int max_channel_ports, int max_object_ports, int num_mp4_streaming_voices) { }
	#endif
	#if !UNITY_EDITOR && UNITY_SWITCH
	private static void CRIWARE432492EB(bool enable_sonicsync, int num_opus_memory_voices,
																		  int num_opus_streaming_voices, bool init_socket) { }
	#endif
	#if !UNITY_EDITOR && UNITY_SWITCH2
	private static void CRIWARE6D0F3842(int num_opus_memory_voices, int num_opus_streaming_voices, bool init_socket) { }
	#endif
	#if UNITY_WEBGL
	private static void CRIWARE75E805BE(int num_webaudio_voices, bool use_webaudio_mixer, int webaudio_buffering_time) { }
	#endif
	/* @endcond */
	private static bool _dummyInitialized = false;
	private static void CRIWARE874EDA5D() { _dummyInitialized = true; }
	public static bool CRIWAREAEE98D7A() { return _dummyInitialized; }
	private static void CRIWARE380D96FC() { _dummyInitialized = false; }
	private static void CRIWARE43F8CB5E(bool pause) { }
	public static uint CRIWAREB2956D4E() { return 0; }
	public static void CRIWARE041B62AF(int code) { }
	public static void CRIWAREB59406BB(IntPtr cbfunc, string separator_string) { }
	public static void CRIWARE6C6D06F3(IntPtr cbfunc) { }
	public static void CRIWARE7ABCA0A2() { }
	public static void CRIWAREE4D1D1E7(IntPtr cbfunc) { }
	public static void CRIWAREF0082817() { }
	public static void CRIWAREC5F8065D(IntPtr cbfunc) { }
	public static void CRIWARE6B9656CC() { }
	private static void CRIWARE10ED6C77(int sampling_rate_for_memory, int sampling_rate_for_streaming) { }
	public static void CRIWARE813CFB49() { }
	public static void CRIWARE98DA093D() { }
	/* @cond notpublic */
	public static void CRIWARE65F3B261(IntPtr acb_hn, CallbackFromNativeDelegate func, IntPtr obj) { }
	/* @endcond */
	public static ushort CRIWAREBA22AA6A(int id) { return 0; }
	private static bool CRIWARE36F4C206() { return false; }
	private static int CRIWARE01A2ECB0() { return 0; }
	private static int CRIWAREB05B3403() { return 0; }
	#endif
	#endregion

	#endregion
}

[Serializable]
public class CriAtomCueSheet
{
	public string name = "";
	public string acbFile = "";
	public string awbFile = "";
	public CriAtomExAcb acb;
	public CriAtomExAcbLoader.Status loaderStatus = CriAtomExAcbLoader.Status.Stop;
	public bool IsLoading { get { return loaderStatus == CriAtomExAcbLoader.Status.Loading; } }
	public bool IsError { get { return (loaderStatus == CriAtomExAcbLoader.Status.Error) || (!IsLoading && acb == null); } }
}

} //namespace CriWare

/**
 * @}
 */

/**
 * \addtogroup CRIATOM_UNITY_COMPONENT
 * @{
 */

namespace CriWare {

/**
 * <summary>A component for controlling the overall sound playback.</summary>
 * <remarks>
 * <para header='Description'>You need to prepare one for each scene.<br/>
 * If you create a CriAtomSource using the CRI Atom window on UnityEditor,
 * it will automatically be created as an object with the name "CRIWARE". Normally, you do not need to create it.</para>
 * </remarks>
 */
[AddComponentMenu("CRIWARE/CRI Atom")]
public partial class CriAtom : CriMonoBehaviour
{
		#region Types

		/**
		 * <summary>Mixer speaker mapping type</summary>
		 * <remarks>
		 * <para header='Description'>Specify the ASR speaker mapping.<br/></para>
		 * </remarks>
		 * <seealso cref='CriAtomExAsrRack.Config.speakerMapping'/>
		 * <seealso cref='CriAtomConfig.speakerMapping'/>
		 */
		public enum SpeakerMapping : System.Int32
		{
			Auto = 0,    /**< auto-configuration */
			Monaural,    /**< 1ch */
			Stereo,      /**< 2ch */
			Ch5_1,       /**< 5.1ch */
			Ch7_1,       /**< 7.1ch */
			Ch5_1_2,     /**< 5.1.2ch */
			Ch7_1_2,     /**< 7.1.2ch */
			Ch7_1_4,     /**< 7.1.4ch */
			Ch7_1_4_4,   /**< 7.1.4.4ch */
			Ambisonics1p,/**< 1st order Ambisonics */
			Ambisonics2p,/**< 2st order Ambisonics */
			Ambisonics3p,/**< 3st order Ambisonics */
			Object,      /**< Object Base Audio */
			Custom,      /**< Custom Speaker Mapping */
		}

        /**
		 * <summary>Haptics device type</summary>
		 * <remarks>
		 * <para header='Description'>The type of haptics device used on Windows.<br/></para>
		 * </remarks>
		 */
        public enum HapticDeviceType_WASAPI : Int32
        {
            Default = 0,	/**< Use stereo output for vibration */
            Dls,			/**< Use Ls/Rs components for vibration */
        }

		#endregion

	/* @cond DOXYGEN_IGNORE */
	public string acfFile = "";
	private bool acfIsLoading = false;
#if CRIWARE_FORCE_LOAD_ASYNC
	private byte[] acfData = null;
#endif
	public CriAtomCueSheet[] cueSheets = {};
	public string dspBusSetting = "";
	public bool dontDestroyOnLoad = false;

	private static CriAtomExSequencer.EventCallback eventUserCallback = null;
	internal static bool HasUserCallback => eventUserCallback != null;
	internal static event CriAtomExSequencer.EventCallback OnEventSequencerCallback {
		add {
			RegisterEventCallbackChain(value);
		}
		remove {
			UnregisterEventCallbackChain(value);
		}
	}
	private static CriAtomExSequencer.EventCbFunc eventUserCbFunc = null;

	private static event CriAtomExBeatSync.CbFunc beatsyncUserCbFunc = null;
	internal static bool HasBeatSyncCallback => beatsyncUserCbFunc != null;
	internal static event CriAtomExBeatSync.CbFunc OnBeatSyncCallback {
		add {
			RegisterBeatSyncCallbackChain(value);
		}
		remove {
			UnregisterBeatSyncCallbackChain(value);
		}
	}
	private static CriAtomExBeatSync.CbFunc obsoleteBeatSyncFunc = null;

	private static event CriAtomEx.CueLinkCbFunc cueLinkUserCbFunc = null;
	internal static bool HasCueLinkCallback => cueLinkUserCbFunc != null;
	internal static event CriAtomEx.CueLinkCbFunc OnCueLinkCallback {
		add {
			RegisterCueLinkCallbackChain(value);
		}
		remove {
			UnregisterCueLinkCallbackChain(value);
		}
	}

	private static CriAtom instance {
		get; set;
	}
	private GCHandle acfRegisterGCHandle;

	/* @endcond */

	#region Functions

	/**
	 * <summary>Attaching the DSP bus settings</summary>
	 * <param name='settingName'>Name of the DSP bus setting</param>
	 * <remarks>
	 * <para header='Description'>Builds a DSP bus from the DSP bus settings and attaches it to the sound renderer.<br/>
	 * If you want to switch the DSP bus settings currently set, detach the bus and then reattach it.
	 * <br/></para>
	 * <para header='Note'>This function is a return-on-complete function.<br/>
	 * Calling this function blocks the server processing of the Atom library for a while.<br/>
	 * If this function is called during sound playback, problems such as sound interruption may occur,
	 * so call this function at a timing when load fluctuations is accepted such as when switching scenes.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtom::DetachDspBusSetting'/>
	 */
	public static void AttachDspBusSetting(string settingName)
	{
		CriAtom.instance.dspBusSetting = settingName;
		if (!String.IsNullOrEmpty(settingName)) {
			CriAtomEx.AttachDspBusSetting(settingName);
		} else {
			CriAtomEx.DetachDspBusSetting();
		}
	}

	/**
	 * <summary>Detaches the DSP bus settings</summary>
	 * <remarks>
	 * <para header='Description'>Detaches the DSP bus settings.<br/>
	 * <br/></para>
	 * <para header='Note'>This function is a return-on-complete function.<br/>
	 * Calling this function blocks the server processing of the Atom library for a while.<br/>
	 * If this function is called during sound playback, problems such as sound interruption may occur,
	 * so call this function at a timing when load fluctuations is accepted such as when switching scenes.<br/></para>
	 * </remarks>
	 * <seealso cref='CriAtom::DetachDspBusSetting'/>
	 */
	public static void DetachDspBusSetting()
	{
		CriAtom.instance.dspBusSetting = "";
		CriAtomEx.DetachDspBusSetting();
	}

	/**
	 * <summary>Gets a Cue Sheet</summary>
	 * <param name='name'>Cue Sheet name</param>
	 * <returns>Cue Sheet object</returns>
	 * <remarks>
	 * <para header='Description'>Gets the registered Cue Sheet object based on the Cue Sheet name specified in the argument.<br/></para>
	 * </remarks>
	 */
	public static CriAtomCueSheet GetCueSheet(string name)
	{
		return CriAtom.instance.GetCueSheetInternal(name);
	}

	/**
	 * <summary>Adds a Cue Sheet</summary>
	 * <param name='name'>Cue Sheet name</param>
	 * <param name='acbFile'>ACB file path</param>
	 * <param name='awbFile'>AWB file path</param>
	 * <param name='binder'>Binder object (optional)</param>
	 * <returns>Cue Sheet object</returns>
	 * <remarks>
	 * <para header='Description'>A Cue Sheet is added based on the file path information specified in the argument.<br/>
	 * It is possible to register multiple Cue Sheets at the same time.<br/>
	 * <br/>
	 * If a relative path is specified for each file path, the file is loaded relative to the StreamingAssets folder.<br/>
	 * The file is loaded using the specified path if an absolute path or URL is specified.<br/>
	 * <br/>
	 * When adding a Cue Sheet from the ACB and AWB files packed in the CPK file,
	 * specify the binder which bound the CPK in the binder argument.<br/>
	 * The binder function cannot be used in ADXLE.<br/></para>
	 * </remarks>
	 */
	public static CriAtomCueSheet AddCueSheet(string name, string acbFile, string awbFile, CriFsBinder binder = null)
	{
	#if CRIWARE_FORCE_LOAD_ASYNC
		return CriAtom.AddCueSheetAsync(name, acbFile, awbFile, binder);
	#else
		CriAtomCueSheet cueSheet = CriAtom.instance.AddCueSheetInternal(name, acbFile, awbFile, binder);
		if (Application.isPlaying) {
			cueSheet.acb = CriAtom.instance.LoadAcbFile(binder, acbFile, awbFile);
		}
		return cueSheet;
	#endif
	}

	/**
	 * <summary>Adds a Cue Sheet asynchronously</summary>
	 * <param name='name'>Cue Sheet name</param>
	 * <param name='acbFile'>ACB file path</param>
	 * <param name='awbFile'>AWB file path</param>
	 * <param name='binder'>Binder object (optional)</param>
	 * <param name='loadAwbOnMemory'>Whether to load the AWB file on the memory (optional)</param>
	 * <returns>Cue Sheet object</returns>
	 * <remarks>
	 * <para header='Description'>A Cue Sheet is added asynchronously based on the file path information specified in the argument.<br/>
	 * It is possible to register multiple Cue Sheets at the same time.<br/>
	 * <br/>
	 * If a relative path is specified for each file path, the file is loaded relative to the StreamingAssets folder.<br/>
	 * The file is loaded using the specified path if an absolute path or URL is specified.<br/>
	 * <br/>
	 * When adding a Cue Sheet from the ACB and AWB files packed in the CPK file,
	 * specify the binder which bound the CPK in the binder argument.<br/>
	 * The binder function cannot be used in ADXLE.<br/>
	 * <br/>
	 * Loading is in progress while the CriAtomCueSheet::isLoading member of the returned Cue Sheet object is true.<br/>
	 * Be sure to check that it returns false before playing the Cue.<br/>
	 * <br/>
	 * If loadAwbOnMemory is set to false, only the header part of the AWB file is loaded on the memory and stream playback is performed.<br/>
	 * If loadAwbOnMemory is set to true, the entire AWB file is loaded into memory, effectively resulting in memory playback.<br/>
	 * In WebGL(Editor running), loadAwbOnMemory is forced to true for internal reasons.<br/></para>
	 * </remarks>
	 */
	public static CriAtomCueSheet AddCueSheetAsync(string name, string acbFile, string awbFile, CriFsBinder binder = null, bool loadAwbOnMemory = false)
	{
	#if UNITY_EDITOR && UNITY_WEBGL
		loadAwbOnMemory = true;
	#endif
		CriAtomCueSheet cueSheet = CriAtom.instance.AddCueSheetInternal(name, acbFile, awbFile, binder);
		if (Application.isPlaying) {
			CriAtom.instance.LoadAcbFileAsync(cueSheet, binder, acbFile, awbFile, loadAwbOnMemory);
		}
		return cueSheet;
	}

	/**
	 * <summary>Adds a Cue Sheet (reading from memory)</summary>
	 * <param name='name'>Cue Sheet name</param>
	 * <param name='acbData'>ACB data</param>
	 * <param name='awbFile'>AWB file path</param>
	 * <param name='awbBinder'>Binder object for AWB (optional)</param>
	 * <returns>Cue Sheet object</returns>
	 * <remarks>
	 * <para header='Description'>Adds a Cue Sheet from the data and file path information specified in the arguments.<br/>
	 * It is possible to register multiple Cue Sheets at the same time.<br/>
	 * <br/>
	 * If a relative path is specified for the file path, the file is loaded relative to the StreamingAssets folder.<br/>
	 * The file is loaded using the specified path if an absolute path or URL is specified.<br/>
	 * <br/>
	 * When adding a Cue Sheet from the AWB file packed in the CPK file,
	 * specify the binder which bound the CPK in the awbBinder argument.<br/>
	 * The binder function cannot be used in ADXLE.<br/></para>
	 * </remarks>
	 */
	public static CriAtomCueSheet AddCueSheet(string name, byte[] acbData, string awbFile, CriFsBinder awbBinder = null)
	{
	#if CRIWARE_FORCE_LOAD_ASYNC
		return CriAtom.AddCueSheetAsync(name, acbData, awbFile, awbBinder);
	#else
		CriAtomCueSheet cueSheet = CriAtom.instance.AddCueSheetInternal(name, "", awbFile, awbBinder);
		if (Application.isPlaying) {
			cueSheet.acb = CriAtom.instance.LoadAcbData(acbData, awbBinder, awbFile);
		}
		return cueSheet;
	#endif
	}

	/**
	 * <summary>Adds a Cue Sheet asynchronously (reading from memory)</summary>
	 * <param name='name'>Cue Sheet name</param>
	 * <param name='acbData'>ACB data</param>
	 * <param name='awbFile'>AWB file path</param>
	 * <param name='awbBinder'>Binder object for AWB (optional)</param>
	 * <param name='loadAwbOnMemory'>Whether to load the AWB file on the memory (optional)</param>
	 * <returns>Cue Sheet object</returns>
	 * <remarks>
	 * <para header='Description'>Adds a Cue Sheet from the data and file path information specified in the arguments.<br/>
	 * It is possible to register multiple Cue Sheets at the same time.<br/>
	 * <br/>
	 * If a relative path is specified for the file path, the file is loaded relative to the StreamingAssets folder.<br/>
	 * The file is loaded using the specified path if an absolute path or URL is specified.<br/>
	 * <br/>
	 * When adding a Cue Sheet from the AWB file packed in the CPK file,
	 * specify the binder which bound the CPK in the awbBinder argument.<br/>
	 * The binder function cannot be used in ADXLE.<br/>
	 * <br/>
	 * Loading is in progress while the CriAtomCueSheet::isLoading member of the returned Cue Sheet object is true.<br/>
	 * Be sure to check that it returns false before playing the Cue.<br/>
	 * <br/>
	 * If loadAwbOnMemory is set to false, only the header part of the AWB file is loaded on the memory and stream playback is performed.<br/>
	 * If loadAwbOnMemory is set to true, the entire AWB file is loaded into memory, effectively resulting in memory playback.<br/>
	 * In WebGL(Editor running), loadAwbOnMemory is forced to true for internal reasons.<br/></para>
	 * </remarks>
	 */
	public static CriAtomCueSheet AddCueSheetAsync(string name, byte[] acbData, string awbFile, CriFsBinder awbBinder = null, bool loadAwbOnMemory = false)
	{
	#if UNITY_EDITOR && UNITY_WEBGL
		loadAwbOnMemory = true;
	#endif
		CriAtomCueSheet cueSheet = CriAtom.instance.AddCueSheetInternal(name, "", awbFile, awbBinder);
		if (Application.isPlaying) {
			CriAtom.instance.LoadAcbDataAsync(cueSheet, acbData, awbBinder, awbFile, loadAwbOnMemory);
		}
		return cueSheet;
	}

	/**
	 * <summary>Removes a Cue Sheet</summary>
	 * <param name='name'>Cue Sheet name</param>
	 * <remarks>
	 * <para header='Description'>Removes the added Cue Sheet.<br/></para>
	 * </remarks>
	 */
	public static void RemoveCueSheet(string name)
	{
		if (CriAtom.instance == null) {
			return;
		}
		CriAtom.instance.RemoveCueSheetInternal(name);
	}

	/**
	 * <summary>Checks the completion of loading a Cue Sheet.</summary>
	 * <remarks>
	 * <para header='Description'>Checks the completion of loading all Cue Sheets.<br/></para>
	 * </remarks>
	 */
	public static bool CueSheetsAreLoading {
		get {
			if (CriAtom.instance == null) {
				return false;
			}
			foreach (var cueSheet in CriAtom.instance.cueSheets) {
				if (cueSheet.IsLoading) {
					return true;
				}
			}
			return false;
		}
	}

	/**
	 * <summary>Gets the ACB object</summary>
	 * <param name='cueSheetName'>Cue Sheet name</param>
	 * <returns>ACB object</returns>
	 * <remarks>
	 * <para header='Description'>Gets the ACB object corresponding to the specified Cue Sheet.<br/></para>
	 * </remarks>
	 */
	public static CriAtomExAcb GetAcb(string cueSheetName)
	{
		foreach (var cueSheet in CriAtom.instance.cueSheets) {
			if (cueSheetName == cueSheet.name) {
				return cueSheet.acb;
			}
		}
		Debug.LogWarning("[CRIWARE] Cue sheet named \""+ cueSheetName + "\" is not loaded.");
		return null;
	}

	/**
	 * <summary>Sets the Category volume by specifying the Category name.</summary>
	 * <param name='name'>Category name</param>
	 * <param name='volume'>Volume</param>
	 */
	public static void SetCategoryVolume(string name, float volume)
	{
		CriAtomExCategory.SetVolume(name, volume);
	}

	/**
	 * <summary>Sets the Category volume by specifying the Category ID.</summary>
	 * <param name='id'>Category ID</param>
	 * <param name='volume'>Volume</param>
	 */
	public static void SetCategoryVolume(int id, float volume)
	{
		CriAtomExCategory.SetVolume(id, volume);
	}

	/**
	 * <summary>Gets the Category volume by specifying the Category name.</summary>
	 * <param name='name'>Category name</param>
	 * <returns>Volume</returns>
	 */
	public static float GetCategoryVolume(string name)
	{
		return CriAtomExCategory.GetVolume(name);
	}
	/**
	 * <summary>Gets the Category volume by specifying the Category ID.</summary>
	 * <param name='id'>Category ID</param>
	 * <returns>Volume</returns>
	 */
	public static float GetCategoryVolume(int id)
	{
		return CriAtomExCategory.GetVolume(id);
	}

	/**
	 * <summary>Enables the acquisition of the bus information</summary>
	 * <param name='busName'>DSP bus name</param>
	 * <param name='sw'>True: Enable acquisition. False: Disable acquisition.</param>
	 */
	public static void SetBusAnalyzer(string busName, bool sw)
	{
	#if !UNITY_EDITOR && UNITY_PSP2
		// unsupported
	#else
		if (sw) {
			CriAtomExAsr.AttachBusAnalyzer(busName, 50, 1000);
		} else {
			CriAtomExAsr.DetachBusAnalyzer(busName);
		}
	#endif
	}

	/**
	 * <summary>Enables acquisition of all bus information.</summary>
	 * <param name='sw'>True: Enable acquisition. False: Disable acquisition.</param>
	 */
	public static void SetBusAnalyzer(bool sw)
	{
	#if !UNITY_EDITOR && UNITY_PSP2
		// unsupported
	#else
		if (sw) {
			CriAtomExAsr.AttachBusAnalyzer(50, 1000);
		} else {
			CriAtomExAsr.DetachBusAnalyzer();
		}
	#endif
	}

	/**
	 * <summary>Gets the bus information.</summary>
	 * <param name='busName'>DSP bus name</param>
	 * <returns>DSP bus information</returns>
	 */
	public static CriAtomExAsr.BusAnalyzerInfo GetBusAnalyzerInfo(string busName)
	{
		CriAtomExAsr.BusAnalyzerInfo info;
	#if !UNITY_EDITOR && UNITY_PSP2
		info = new CriAtomExAsr.BusAnalyzerInfo(null);
	#else
		CriAtomExAsr.GetBusAnalyzerInfo(busName, out info);
	#endif
		return info;
	}

	/**
	 * \deprecated
	 * This is a deprecated API that will be removed.
	 * Please consider using CriAtom.GetBusAnalyzerInfo(string busName) instead.
	*/
	[System.Obsolete("Use CriAtom.GetBusAnalyzerInfo(string busName)")]
	public static CriAtomExAsr.BusAnalyzerInfo GetBusAnalyzerInfo(int busId)
	{
		CriAtomExAsr.BusAnalyzerInfo info;
	#if !UNITY_EDITOR && UNITY_PSP2
		info = new CriAtomExAsr.BusAnalyzerInfo(null);
	#else
		CriAtomExAsr.GetBusAnalyzerInfo(busId, out info);
	#endif
		return info;
	}

	#endregion // Functions

	/* @cond DOXYGEN_IGNORE */
	#region Functions for internal use

	public void Setup()
	{
		if (CriAtom.instance != null && CriAtom.instance != this) {
			var obj = CriAtom.instance.gameObject;
			CriAtom.instance.Shutdown();
			CriAtomEx.UnregisterAcf();
			GameObject.Destroy(obj);
		}

		CriAtom.instance = this;

		CriAtomPlugin.InitializeLibrary();

		if (!String.IsNullOrEmpty(this.acfFile)) {
			string acfPath = Path.Combine(CriWare.Common.streamingAssetsPath, this.acfFile);
			CriAtomEx.RegisterAcf(null, acfPath);
		}

		if (!String.IsNullOrEmpty(dspBusSetting)) {
			AttachDspBusSetting(dspBusSetting);
		}

		foreach (var cueSheet in this.cueSheets) {
			cueSheet.acb = this.LoadAcbFile(null, cueSheet.acbFile, cueSheet.awbFile);
		}

		if (this.dontDestroyOnLoad) {
			GameObject.DontDestroyOnLoad(this.gameObject);
		}
	}

	public void Shutdown()
	{
		foreach (var cueSheet in this.cueSheets) {
			if (cueSheet.acb != null) {
				cueSheet.acb.Dispose();
				cueSheet.acb = null;
			}
		}
		CriAtomPlugin.FinalizeLibrary();
		if (CriAtom.instance == this) {
			CriAtom.instance = null;
		}
	}

	void Awake()
	{
		if (CriAtom.instance != null && CriAtom.instance != this) {
			if (CriAtom.instance.acfFile != this.acfFile) {
				var obj = CriAtom.instance.gameObject;
				CriAtom.instance.Shutdown();
				CriAtomEx.UnregisterAcf();
				GameObject.Destroy(obj);
				return;
			}
			if (CriAtom.instance.dspBusSetting != this.dspBusSetting) {
				CriAtom.AttachDspBusSetting(this.dspBusSetting);
			}
			CriAtom.instance.MargeCueSheet(this.cueSheets, this.dontRemoveExistsCueSheet);
			GameObject.Destroy(this.gameObject);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	#if UNITY_EDITOR
		if (CriAtomPlugin.previewCallback != null) {
			CriAtomPlugin.previewCallback();
		}
	#endif
		if (CriAtom.instance != null) {
			return;
		}

	#if CRIWARE_FORCE_LOAD_ASYNC
		this.SetupAsync();
	#else
		this.Setup();
	#endif
	}

	void OnDestroy()
	{
		if (this != CriAtom.instance) {
			return;
		}
		if (beatsyncUserCbFunc != null) {
			beatsyncUserCbFunc = null;
			CriAtomPlugin.CRIWAREE4D1D1E7(IntPtr.Zero);
		}
		if (this.acfRegisterGCHandle.IsAllocated) {
			CriAtomEx.UnregisterAcf();
			this.acfRegisterGCHandle.Free();
		}
		this.Shutdown();
	}

	public override void CriInternalUpdate() { }

	public override void CriInternalLateUpdate() { }

	public CriAtomCueSheet GetCueSheetInternal(string name)
	{
		for (int i = 0; i < this.cueSheets.Length; i++) {
			CriAtomCueSheet cueSheet = this.cueSheets[i];
			if (cueSheet.name == name) {
				return cueSheet;
			}
		}
		return null;
	}

	public CriAtomCueSheet AddCueSheetInternal(string name, string acbFile, string awbFile, CriFsBinder binder)
	{
		var cueSheets = new CriAtomCueSheet[this.cueSheets.Length + 1];
		this.cueSheets.CopyTo(cueSheets, 0);
		this.cueSheets = cueSheets;

		var cueSheet = new CriAtomCueSheet();
		this.cueSheets[this.cueSheets.Length - 1] = cueSheet;
		if (String.IsNullOrEmpty(name)) {
			cueSheet.name = Path.GetFileNameWithoutExtension(acbFile);
		} else {
			cueSheet.name = name;
		}
		cueSheet.acbFile = acbFile;
		cueSheet.awbFile = awbFile;
		return cueSheet;
	}

	public void RemoveCueSheetInternal(string name)
	{
		int index = -1;
		for (int i = 0; i < this.cueSheets.Length; i++) {
			if (name == this.cueSheets[i].name) {
				index = i;
			}
		}
		if (index < 0) {
			return;
		}

		var cueSheet = this.cueSheets[index];
		if (cueSheet.acb != null) {
			cueSheet.acb.Dispose();
			cueSheet.acb = null;
		}

		var cueSheets = new CriAtomCueSheet[this.cueSheets.Length - 1];
		Array.Copy(this.cueSheets, 0, cueSheets, 0, index);
		Array.Copy(this.cueSheets, index + 1, cueSheets, index, this.cueSheets.Length - index - 1);
		this.cueSheets = cueSheets;
	}

	public bool dontRemoveExistsCueSheet = false;

	/*
	 * newDontRemoveExistsCueSheet == false の場合、古いキューシートを登録解除して、新しいキューシートの登録を行う。
	 * ただし同じキューシートの再登録は回避する
	 */
	private void MargeCueSheet(CriAtomCueSheet[] newCueSheets, bool newDontRemoveExistsCueSheet)
	{
		if (!newDontRemoveExistsCueSheet) {
			for (int i = 0; i < this.cueSheets.Length; ) {
				int index = Array.FindIndex(newCueSheets, sheet => sheet.name == this.cueSheets[i].name);
				if (index < 0) {
					CriAtom.RemoveCueSheet(this.cueSheets[i].name);
				} else {
					i++;
				}
			}
		}

		foreach (var sheet1 in newCueSheets) {
			var sheet2 = this.GetCueSheetInternal(sheet1.name);
			if (sheet2 == null) {
				CriAtom.AddCueSheet(null, sheet1.acbFile, sheet1.awbFile, null);
			}
		}
	}

	private CriAtomExAcb LoadAcbFile(CriFsBinder binder, string acbFile, string awbFile)
	{
		if (String.IsNullOrEmpty(acbFile)) {
			return null;
		}

		string acbPath = acbFile;
		if ((binder == null) && CriWare.Common.IsStreamingAssetsPath(acbPath)) {
			acbPath = Path.Combine(CriWare.Common.streamingAssetsPath, acbPath);
		}

		string awbPath = awbFile;
		if (!String.IsNullOrEmpty(awbPath)) {
			if ((binder == null) && CriWare.Common.IsStreamingAssetsPath(awbPath)) {
				awbPath = Path.Combine(CriWare.Common.streamingAssetsPath, awbPath);
			}
		}

		return CriAtomExAcb.LoadAcbFile(binder, acbPath, awbPath);
	}

	private CriAtomExAcb LoadAcbData(byte[] acbData, CriFsBinder binder, string awbFile)
	{
		if (acbData == null) {
			return null;
		}

		string awbPath = awbFile;
		if (!String.IsNullOrEmpty(awbPath)) {
			if ((binder == null) && CriWare.Common.IsStreamingAssetsPath(awbPath)) {
				awbPath = Path.Combine(CriWare.Common.streamingAssetsPath, awbPath);
			}
		}

		return CriAtomExAcb.LoadAcbData(acbData, binder, awbPath);
	}

#if CRIWARE_FORCE_LOAD_ASYNC
	private void SetupAsync()
	{
		CriAtom.instance = this;

		CriAtomPlugin.InitializeLibrary();

		if (this.dontDestroyOnLoad) {
			GameObject.DontDestroyOnLoad(this.gameObject);
		}

		if (!String.IsNullOrEmpty(this.acfFile)) {
			this.acfIsLoading = true;
			StartCoroutine(RegisterAcfAsync(this.acfFile, this.dspBusSetting));
		}

		foreach (var cueSheet in this.cueSheets) {
			#if UNITY_EDITOR
			bool loadAwbOnMemory = true;
			#else
			bool loadAwbOnMemory = false;
			#endif
			StartCoroutine(LoadAcbFileCoroutine(cueSheet, null, cueSheet.acbFile, cueSheet.awbFile, loadAwbOnMemory));
		}
	}

	private IEnumerator RegisterAcfAsync(string acfFile, string dspBusSetting)
	{
	#if UNITY_EDITOR
		string acfPath = "file://" + CriWare.Common.streamingAssetsPath + "/" + acfFile;
	#else
		string acfPath = CriWare.Common.streamingAssetsPath + "/" + acfFile;
	#endif
		using (var req = new WWW(acfPath)) {
			yield return req;
			this.acfData = CriAtomPlugin.PrepareAcfDataForRegister(req.bytes);
		}
		/*
		* If there is already an allocated ACF data,
		* unregister and then release it.
		*/
		if (this.acfRegisterGCHandle.IsAllocated) {
			CriAtomEx.UnregisterAcf();
			this.acfRegisterGCHandle.Free();
		}
		this.acfRegisterGCHandle = GCHandle.Alloc(this.acfData, GCHandleType.Pinned);
		CriAtomEx.RegisterAcf(this.acfRegisterGCHandle.AddrOfPinnedObject(), this.acfData.Length);

		if (!String.IsNullOrEmpty(dspBusSetting)) {
			AttachDspBusSetting(dspBusSetting);
		}
		this.acfIsLoading = false;
	}
#endif


	private void LoadAcbFileAsync(CriAtomCueSheet cueSheet, CriFsBinder binder, string acbFile, string awbFile, bool loadAwbOnMemory)
	{
		if (String.IsNullOrEmpty(acbFile)) {
			return;
		}

		StartCoroutine(LoadAcbFileCoroutine(cueSheet, binder, acbFile, awbFile, loadAwbOnMemory));
	}

	private IEnumerator LoadAcbFileCoroutine(CriAtomCueSheet cueSheet, CriFsBinder binder, string acbPath, string awbPath, bool loadAwbOnMemory)
	{
		cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Loading;

		if ((binder == null) && CriWare.Common.IsStreamingAssetsPath(acbPath)) {
			acbPath = Path.Combine(CriWare.Common.streamingAssetsPath, acbPath);
		}

		if (!String.IsNullOrEmpty(awbPath)) {
			if ((binder == null) && CriWare.Common.IsStreamingAssetsPath(awbPath)) {
				awbPath = Path.Combine(CriWare.Common.streamingAssetsPath, awbPath);
			}
		}

		while (this.acfIsLoading) {
			yield return null;
		}

		using (var asyncLoader = CriAtomExAcbLoader.LoadAcbFileAsync(binder, acbPath, awbPath, loadAwbOnMemory)) {
			if (asyncLoader == null) {
				cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Error;
				yield break;
			}

			while (true) {
				var status = asyncLoader.GetStatus();
				cueSheet.loaderStatus = status;
				if (status == CriAtomExAcbLoader.Status.Complete) {
					cueSheet.acb = asyncLoader.MoveAcb();
					break;
				} else if (status == CriAtomExAcbLoader.Status.Error) {
					break;
				}
				yield return null;
			}
		}
	}

	private void LoadAcbDataAsync(CriAtomCueSheet cueSheet, byte[] acbData, CriFsBinder awbBinder, string awbFile, bool loadAwbOnMemory)
	{
		StartCoroutine(LoadAcbDataCoroutine(cueSheet, acbData, awbBinder, awbFile, loadAwbOnMemory));
	}

	private IEnumerator LoadAcbDataCoroutine(CriAtomCueSheet cueSheet, byte[] acbData, CriFsBinder awbBinder, string awbPath, bool loadAwbOnMemory)
	{
		cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Loading;

		if (!String.IsNullOrEmpty(awbPath)) {
			if ((awbBinder == null) && CriWare.Common.IsStreamingAssetsPath(awbPath)) {
				awbPath = Path.Combine(CriWare.Common.streamingAssetsPath, awbPath);
			}
		}

		while (this.acfIsLoading) {
			yield return null;
		}

		using (var asyncLoader = CriAtomExAcbLoader.LoadAcbDataAsync(acbData, awbBinder, awbPath, loadAwbOnMemory)) {
			if (asyncLoader == null) {
				cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Error;
				yield break;
			}

			while (true) {
				var status = asyncLoader.GetStatus();
				cueSheet.loaderStatus = status;
				if (status == CriAtomExAcbLoader.Status.Complete) {
					cueSheet.acb = asyncLoader.MoveAcb();
					break;
				} else if (status == CriAtomExAcbLoader.Status.Error) {
					break;
				}
				yield return null;
			}
		}
	}

	[AOT.MonoPInvokeCallback(typeof(CriAtomExSequencer.EventCbFunc))]
	public static void SequenceEventCallbackFromNative(string eventString)
	{
		/* 本関数はアプリケーションメインスレッドの CriAtom.Update から呼び出される */
		if (eventUserCbFunc != null) {
			eventUserCbFunc(eventString);
		}
	}

	[AOT.MonoPInvokeCallback(typeof(CriAtomExSequencer.EventCallback))]
	private static void SequenceCallbackFromNative(ref CriAtomExSequencer.CriAtomExSequenceEventInfo criAtomExSequenceInfo)
	{
		/* 本関数はアプリケーションメインスレッドの CriAtom.Update から呼び出される */
		if (eventUserCallback != null) {
			eventUserCallback(ref criAtomExSequenceInfo);
		}
	}

	[AOT.MonoPInvokeCallback(typeof(CriAtomExBeatSync.CbFunc))]
	public static void BeatSyncCallbackFromNative(ref CriAtomExBeatSync.Info info)
	{
		/* 本関数はアプリケーションメインスレッドの CriAtom.Update から呼び出される */
		if (beatsyncUserCbFunc != null) {
			beatsyncUserCbFunc(ref info);
		}
	}

	[AOT.MonoPInvokeCallback(typeof(CriAtomEx.CueLinkCbFunc))]
	public static void CueLinkCallbackFromNative(ref CriAtomEx.CueLinkInfo info)
	{
		/* 本関数はアプリケーションメインスレッドの CriAtom.Update から呼び出される */
		if (cueLinkUserCbFunc != null) {
			cueLinkUserCbFunc(ref info);
		}
	}

	/* プラグイン内部用API */
	public static void SetEventCallback(CriAtomExSequencer.EventCbFunc func, string separator)
	{
		/* ネイティブプラグインに関数ポインタを登録 */
		IntPtr ptr = IntPtr.Zero;
		eventUserCbFunc = func;
		if (func != null) {
			CriAtomExSequencer.EventCbFunc delegateObject;
			delegateObject = new CriAtomExSequencer.EventCbFunc(CriAtom.SequenceEventCallbackFromNative);
			ptr = Marshal.GetFunctionPointerForDelegate(delegateObject);
		}
		CriAtomPlugin.CRIWAREB59406BB(ptr, separator);
	}

	private static void RegisterEventCallbackChain(CriAtomExSequencer.EventCallback func)
	{
		/* Register callback function's pointer to native plugin side. */
		IntPtr ptr = IntPtr.Zero;
		if (eventUserCallback == null) {
			CriAtomExSequencer.EventCallback delegateObject;
			delegateObject = new CriAtomExSequencer.EventCallback(CriAtom.SequenceCallbackFromNative);
			ptr = Marshal.GetFunctionPointerForDelegate(delegateObject);
			CriAtomPlugin.CRIWARE6C6D06F3(ptr);
		}
		eventUserCallback += func;
	}

	private static void UnregisterEventCallbackChain(CriAtomExSequencer.EventCallback func)
	{
		eventUserCallback -= func;
		if (eventUserCallback == null) {
			CriAtomPlugin.CRIWARE6C6D06F3(IntPtr.Zero);
		}
	}

	public static void SetBeatSyncCallback(CriAtomExBeatSync.CbFunc func)
	{
		Debug.LogWarning("[CRIWARE] This function(CriAtom.SetBeatSyncCallback) is deprecated. Use CriAtomExBeatSync class.");
		if (func == null) {
			/* Only unregistered via CriAtomExBeatSync or CriAtom SetBeatSyncCallback(). */
			UnregisterBeatSyncCallbackChain(obsoleteBeatSyncFunc);
			obsoleteBeatSyncFunc = null;
			return;
		}
		if (obsoleteBeatSyncFunc != null) {
			UnregisterBeatSyncCallbackChain(obsoleteBeatSyncFunc);
		}
		obsoleteBeatSyncFunc = func;
		RegisterBeatSyncCallbackChain(obsoleteBeatSyncFunc);
	}

	private static void RegisterBeatSyncCallbackChain(CriAtomExBeatSync.CbFunc func)
	{
		if (beatsyncUserCbFunc == null) {
			CriAtomExBeatSync.CbFunc delegateObject;
			delegateObject = new CriAtomExBeatSync.CbFunc(CriAtom.BeatSyncCallbackFromNative);
			var ptr = Marshal.GetFunctionPointerForDelegate(delegateObject);
			CriAtomPlugin.CRIWAREE4D1D1E7(ptr);
		}
		beatsyncUserCbFunc += func;
	}

	private static void UnregisterBeatSyncCallbackChain(CriAtomExBeatSync.CbFunc func)
	{
		beatsyncUserCbFunc -= func;
		if (beatsyncUserCbFunc == null) {
			CriAtomPlugin.CRIWAREE4D1D1E7(IntPtr.Zero);
		}
	}

	private static void RegisterCueLinkCallbackChain(CriAtomEx.CueLinkCbFunc func)
	{
		if (cueLinkUserCbFunc == null) {
			CriAtomEx.CueLinkCbFunc delegateObject;
			delegateObject = new CriAtomEx.CueLinkCbFunc(CriAtom.CueLinkCallbackFromNative);
			var ptr = Marshal.GetFunctionPointerForDelegate(delegateObject);
			CriAtomPlugin.CRIWAREC5F8065D(ptr);
		}
		cueLinkUserCbFunc += func;
	}

	private static void UnregisterCueLinkCallbackChain(CriAtomEx.CueLinkCbFunc func)
	{
		cueLinkUserCbFunc -= func;
		if (cueLinkUserCbFunc == null) {
			CriAtomPlugin.CRIWAREC5F8065D(IntPtr.Zero);
		}
	}

	#endregion
	/* @endcond */

}

} //namespace CriWare
/** @} */
/* end of file */

#else
using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AOT;
using UnityEngine;

namespace CriWare
{
	[global::UnityEngine.AddComponentMenu("CRIWARE/CRI Atom")]
	public class CriAtom : CriMonoBehaviour
	{
		private static class NativeMethods
		{
			internal static void criAtom_StartSound_IOS()
			{
			}

			internal static void criAtom_StopSound_IOS()
			{
			}
		}

		public enum SpeakerMapping
		{
			Auto,
			Monaural,
			Stereo,
			Ch5_1,
			Ch7_1,
			Ch5_1_2,
			Ch7_1_2,
			Ch7_1_4,
			Ambisonics1p,
			Ambisonics2p,
			Ambisonics3p,
			Object,
			Custom
		}

		public string acfFile = "";

		private bool acfIsLoading;

		public CriAtomCueSheet[] cueSheets = new CriAtomCueSheet[0];

		public string dspBusSetting = "";

		public bool dontDestroyOnLoad;

		private static CriAtomExSequencer.EventCallback eventUserCallback;

		private static CriAtomExSequencer.EventCbFunc eventUserCbFunc;

		private static CriAtomExBeatSync.CbFunc obsoleteBeatSyncFunc;

		private global::System.Runtime.InteropServices.GCHandle acfRegisterGCHandle;

		public bool dontRemoveExistsCueSheet;

		internal static bool HasUserCallback => eventUserCallback != null;

		internal static bool HasBeatSyncCallback => CriAtom.beatsyncUserCbFunc != null;

		internal static bool HasCueLinkCallback => CriAtom.cueLinkUserCbFunc != null;

		private static CriAtom instance { get; set; }

		public static bool CueSheetsAreLoading
		{
			get
			{
				if (instance == null)
				{
					return false;
				}
				CriAtomCueSheet[] array = instance.cueSheets;
				int num = array.Length;
				if (num >= 1)
				{
					bool flag = num < 1;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if (num == num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array[(nint)num2].loaderStatus == CriAtomExAcbLoader.Status.Loading)
						{
							return !flag;
						}
						if (num == num3 + 1)
						{
							break;
						}
						int num4 = num3 + 1;
						ulong num5 = (uint)(num3 + 1);
						flag = num == num3 + 1;
						num2 = (long)num5;
						num3 = num4;
					}
					return num != num3 + 1;
				}
				return !(num < 1);
			}
		}

		internal static event CriAtomExSequencer.EventCallback OnEventSequencerCallback
		{
			add
			{
				RegisterEventCallbackChain(value);
			}
			remove
			{
				UnregisterEventCallbackChain(value);
			}
		}

		private static event CriAtomExBeatSync.CbFunc beatsyncUserCbFunc;

		internal static event CriAtomExBeatSync.CbFunc OnBeatSyncCallback
		{
			add
			{
				RegisterBeatSyncCallbackChain(value);
			}
			remove
			{
				UnregisterBeatSyncCallbackChain(value);
			}
		}

		private static event CriAtomEx.CueLinkCbFunc cueLinkUserCbFunc;

		internal static event CriAtomEx.CueLinkCbFunc OnCueLinkCallback
		{
			add
			{
				RegisterCueLinkCallbackChain(value);
			}
			remove
			{
				UnregisterCueLinkCallbackChain(value);
			}
		}

		public static void StartSoundIOS()
		{
		}

		public static void StopSoundIOS()
		{
		}

		public static void AttachDspBusSetting(string settingName)
		{
			instance.dspBusSetting = settingName;
			if (!string.IsNullOrEmpty(settingName))
			{
				CriAtomEx.AttachDspBusSetting(settingName);
			}
			else
			{
				CriAtomEx.DetachDspBusSetting();
			}
		}

		public static void DetachDspBusSetting()
		{
			instance.dspBusSetting = "";
			CriAtomEx.DetachDspBusSetting();
		}

		public static CriAtomCueSheet GetCueSheet(string name)
		{
			return instance.GetCueSheetInternal(name);
		}

		public static CriAtomCueSheet AddCueSheet(string name, string acbFile, string awbFile, CriFsBinder binder = null)
		{
			CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, acbFile, awbFile, null);
			if (global::UnityEngine.Application.isPlaying)
			{
				criAtomCueSheet.acb = instance.LoadAcbFile(binder, acbFile, awbFile);
			}
			return criAtomCueSheet;
		}

		public static CriAtomCueSheet AddCueSheetAsync(string name, string acbFile, string awbFile, CriFsBinder binder = null, bool loadAwbOnMemory = false)
		{
			CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, acbFile, awbFile, null);
			if (global::UnityEngine.Application.isPlaying)
			{
				instance.LoadAcbFileAsync(criAtomCueSheet, binder, acbFile, awbFile, loadAwbOnMemory);
			}
			return criAtomCueSheet;
		}

		public static CriAtomCueSheet AddCueSheet(string name, byte[] acbData, string awbFile, CriFsBinder awbBinder = null)
		{
			CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, "", awbFile, null);
			if (global::UnityEngine.Application.isPlaying)
			{
				criAtomCueSheet.acb = instance.LoadAcbData(acbData, awbBinder, awbFile);
			}
			return criAtomCueSheet;
		}

		public static CriAtomCueSheet AddCueSheetAsync(string name, byte[] acbData, string awbFile, CriFsBinder awbBinder = null, bool loadAwbOnMemory = false)
		{
			CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, "", awbFile, null);
			if (global::UnityEngine.Application.isPlaying)
			{
				CriAtom criAtom = instance;
				global::UnityEngine.Coroutine coroutine = criAtom.StartCoroutine(criAtom.LoadAcbDataCoroutine(criAtomCueSheet, acbData, awbBinder, awbFile, loadAwbOnMemory));
			}
			return criAtomCueSheet;
		}

		public static void RemoveCueSheet(string name)
		{
			if (!(instance == null))
			{
				instance.RemoveCueSheetInternal(name);
			}
		}

		public static CriAtomExAcb GetAcb(string cueSheetName)
		{
			CriAtomCueSheet[] array = instance.cueSheets;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				CriAtomCueSheet criAtomCueSheet;
				while (true)
				{
					criAtomCueSheet = array[(nint)num];
					if (cueSheetName == criAtomCueSheet.name)
					{
						break;
					}
					if (num2 + 1 < array.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Cue sheet named \"" + cueSheetName + "\" is not loaded.");
					return null;
				}
				return criAtomCueSheet.acb;
			}
			global::UnityEngine.Debug.LogWarning("[CRIWARE] Cue sheet named \"" + cueSheetName + "\" is not loaded.");
			return null;
		}

		public static void SetCategoryVolume(string name, float volume)
		{
			CriAtomExCategory.criAtomExCategory_SetVolumeByName(name, volume);
		}

		public static void SetCategoryVolume(int id, float volume)
		{
			CriAtomExCategory.criAtomExCategory_SetVolumeById(id, volume);
		}

		public static float GetCategoryVolume(string name)
		{
			return CriAtomExCategory.criAtomExCategory_GetVolumeByName(name);
		}

		public static float GetCategoryVolume(int id)
		{
			return CriAtomExCategory.criAtomExCategory_GetVolumeById(id);
		}

		public static void SetBusAnalyzer(string busName, bool sw)
		{
			if (sw)
			{
				CriAtomExAsr.BusAnalyzerConfig config = new CriAtomExAsr.BusAnalyzerConfig
				{
					interval = 50,
					peakHoldTime = 1000
				};
				CriAtomExAsr.criAtomExAsr_AttachBusAnalyzerByName(busName, ref config);
			}
			else
			{
				CriAtomExAsr.criAtomExAsr_DetachBusAnalyzerByName(busName);
			}
		}

		public static void SetBusAnalyzer(bool sw)
		{
			if (!sw)
			{
				int num = 0;
				while (true)
				{
					CriAtomExAsr.criAtomExAsr_DetachBusAnalyzer(num);
					if (num + 1 == 8)
					{
						break;
					}
					num++;
				}
				return;
			}
			CriAtomExAsr.BusAnalyzerConfig config = new CriAtomExAsr.BusAnalyzerConfig
			{
				interval = 50,
				peakHoldTime = 1000
			};
			int num2 = 0;
			while (true)
			{
				CriAtomExAsr.criAtomExAsr_AttachBusAnalyzer(num2, ref config);
				if (num2 + 1 == 8)
				{
					break;
				}
				num2++;
			}
		}

		public static CriAtomExAsr.BusAnalyzerInfo GetBusAnalyzerInfo(string busName)
		{
			CriAtomExAsr.GetBusAnalyzerInfo(busName, out var info);
			return info;
		}

		[global::System.ObsoleteAttribute("Use CriAtom.GetBusAnalyzerInfo(string busName)")]
		public static CriAtomExAsr.BusAnalyzerInfo GetBusAnalyzerInfo(int busId)
		{
			CriAtomExAsr.GetBusAnalyzerInfo(busId, out var info);
			return info;
		}

		public void Setup()
		{
			if (instance != null && instance != this)
			{
				global::UnityEngine.GameObject obj = instance.gameObject;
				instance.Shutdown();
				CriAtomEx.UnregisterAcf();
				UnityEngine.Object.Destroy(obj);
			}
			instance = this;
			CriAtomPlugin.InitializeLibrary();
			if (!string.IsNullOrEmpty(acfFile))
			{
				bool flag = CriAtomEx.RegisterAcf(null, global::System.IO.Path.Combine(Common.streamingAssetsPath, acfFile));
			}
			if (!string.IsNullOrEmpty(dspBusSetting))
			{
				AttachDspBusSetting(dspBusSetting);
			}
			CriAtomCueSheet[] array = cueSheets;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CriAtomCueSheet criAtomCueSheet = array[(nint)num];
					criAtomCueSheet.acb = LoadAcbFile(null, criAtomCueSheet.acbFile, criAtomCueSheet.awbFile);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		public void Shutdown()
		{
			CriAtomCueSheet[] array = cueSheets;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CriAtomCueSheet criAtomCueSheet = array[(nint)num];
					CriAtomExAcb acb = criAtomCueSheet.acb;
					if (acb != null)
					{
						acb.Dispose();
						criAtomCueSheet.acb = null;
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			CriAtomPlugin.FinalizeLibrary();
			if (instance == this)
			{
				instance = null;
			}
		}

		private void Awake()
		{
			if (!(instance != null) || !(instance != this))
			{
				return;
			}
			bool flag = instance.acfFile != acfFile;
			CriAtom criAtom = instance;
			global::UnityEngine.GameObject obj;
			if (flag)
			{
				obj = criAtom.gameObject;
				instance.Shutdown();
				CriAtomEx.UnregisterAcf();
			}
			else
			{
				if (criAtom.dspBusSetting != dspBusSetting)
				{
					AttachDspBusSetting(dspBusSetting);
				}
				instance.MargeCueSheet(cueSheets, dontRemoveExistsCueSheet);
				obj = gameObject;
			}
			UnityEngine.Object.Destroy(obj);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (!(instance != null))
			{
				Setup();
			}
		}

		private void OnDestroy()
		{
			if (!(this != instance))
			{
				if (CriAtom.beatsyncUserCbFunc != null)
				{
					CriAtom.beatsyncUserCbFunc = null;
					CriAtomPlugin.CRIWARE8BB08498((nint)0);
				}
				if (acfRegisterGCHandle.IsAllocated)
				{
					CriAtomEx.UnregisterAcf();
					acfRegisterGCHandle.Free();
				}
				Shutdown();
			}
		}

		public override void CriInternalUpdate()
		{
		}

		public override void CriInternalLateUpdate()
		{
		}

		public CriAtomCueSheet GetCueSheetInternal(string name)
		{
			CriAtomCueSheet[] array = cueSheets;
			int num = 0;
			long num2 = 0L;
			CriAtomCueSheet criAtomCueSheet;
			while (true)
			{
				if (num < array.Length)
				{
					criAtomCueSheet = array[(nint)num2];
					if (criAtomCueSheet.name == name)
					{
						break;
					}
					array = cueSheets;
					num++;
					num2++;
					continue;
				}
				criAtomCueSheet = null;
				break;
			}
			return criAtomCueSheet;
		}

		public CriAtomCueSheet AddCueSheetInternal(string name, string acbFile, string awbFile, CriFsBinder binder)
		{
			CriAtomCueSheet[] array = new CriAtomCueSheet[cueSheets.Length + 1];
			cueSheets.CopyTo(array, 0);
			cueSheets = array;
			CriAtomCueSheet criAtomCueSheet = new CriAtomCueSheet();
			CriAtomCueSheet[] array2 = cueSheets;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (criAtomCueSheet != null)
			{
				object obj = criAtomCueSheet;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			int num = array2.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[num + -1] = criAtomCueSheet;
			criAtomCueSheet.name = ((!string.IsNullOrEmpty(name)) ? name : global::System.IO.Path.GetFileNameWithoutExtension(acbFile));
			criAtomCueSheet.acbFile = acbFile;
			criAtomCueSheet.awbFile = awbFile;
			return criAtomCueSheet;
		}

		public void RemoveCueSheetInternal(string name)
		{
			CriAtomCueSheet[] array = cueSheets;
			int num = 0;
			long num2 = 0L;
			bool flag = true;
			long num3 = 4294967295L;
			int num4 = -1;
			bool flag2 = false;
			while (num < array.Length)
			{
				bool flag3 = name == array[(nint)num2].name;
				array = cueSheets;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num5 = num + 1;
				long num6 = num2 + 1L;
				bool flag4 = ((!flag3) ? flag : flag2);
				ulong num7 = ((!flag3) ? ((uint)num4) : ((uint)num));
				int num8 = ((!flag3) ? num4 : num);
				flag2 = (((ulong)(num2 + 1L) >> 31) & 1L) != 0L;
				num4 = num8;
				num3 = (long)num7;
				flag = flag4;
				num2 = num6;
				num = num5;
			}
			if (!flag)
			{
				CriAtomCueSheet criAtomCueSheet = array[(nint)num3];
				CriAtomExAcb acb = criAtomCueSheet.acb;
				if (acb != null)
				{
					acb.Dispose();
					criAtomCueSheet.acb = null;
					array = cueSheets;
				}
				CriAtomCueSheet[] destinationArray = new CriAtomCueSheet[array.Length + -1];
				global::System.Array.Copy(cueSheets, 0, destinationArray, 0, num4);
				CriAtomCueSheet[] array2 = cueSheets;
				global::System.Array.Copy(array2, num4 + 1, destinationArray, num4, array2.Length + ~num4);
				cueSheets = destinationArray;
			}
		}

		private void MargeCueSheet(CriAtomCueSheet[] newCueSheets, bool newDontRemoveExistsCueSheet)
		{
			if (!newDontRemoveExistsCueSheet)
			{
				int i = 0;
				if (cueSheets.Length >= 1)
				{
					CriAtomCueSheet[] array;
					do
					{
						if ((uint)global::System.Array.FindIndex(newCueSheets, (CriAtomCueSheet sheet) =>
						{
							if (sheet == null)
							{
								throw new global::System.NullReferenceException();
							}
							CriAtomCueSheet criAtomCueSheet3 = cueSheets[i];
							return sheet.name == criAtomCueSheet3.name;
						}) >> 31 << 31 == 0)
						{
							i++;
						}
						else
						{
							RemoveCueSheet(cueSheets[i].name);
						}
						array = cueSheets;
					}
					while (i < array.Length);
				}
			}
			if (newCueSheets.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				CriAtomCueSheet criAtomCueSheet = newCueSheets[(nint)num];
				if (GetCueSheetInternal(criAtomCueSheet.name) == null)
				{
					CriAtomCueSheet criAtomCueSheet2 = AddCueSheet(null, criAtomCueSheet.acbFile, criAtomCueSheet.awbFile);
				}
				if (num2 + 1 >= newCueSheets.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private CriAtomExAcb LoadAcbFile(CriFsBinder binder, string acbFile, string awbFile)
		{
			if (string.IsNullOrEmpty(acbFile))
			{
				return null;
			}
			string acbPath;
			string awbPath;
			if (binder != null)
			{
				bool flag = string.IsNullOrEmpty(awbFile);
				acbPath = acbFile;
				awbPath = awbFile;
			}
			else
			{
				acbPath = (Common.IsStreamingAssetsPath(acbFile) ? global::System.IO.Path.Combine(Common.streamingAssetsPath, acbFile) : acbFile);
				if (string.IsNullOrEmpty(awbFile))
				{
					awbPath = awbFile;
				}
				else
				{
					if (!Common.IsStreamingAssetsPath(awbFile))
					{
						return CriAtomExAcb.LoadAcbFile(binder, acbPath, awbFile);
					}
					awbPath = global::System.IO.Path.Combine(Common.streamingAssetsPath, awbFile);
				}
			}
			return CriAtomExAcb.LoadAcbFile(binder, acbPath, awbPath);
		}

		private CriAtomExAcb LoadAcbData(byte[] acbData, CriFsBinder binder, string awbFile)
		{
			if (acbData != null)
			{
				bool flag = string.IsNullOrEmpty(awbFile);
				string awbPath;
				if (binder != null)
				{
					awbPath = awbFile;
				}
				else
				{
					if (flag)
					{
						return CriAtomExAcb.LoadAcbData(acbData, binder, awbFile);
					}
					if (!Common.IsStreamingAssetsPath(awbFile))
					{
						return CriAtomExAcb.LoadAcbData(acbData, binder, awbFile);
					}
					awbPath = global::System.IO.Path.Combine(Common.streamingAssetsPath, awbFile);
				}
				return CriAtomExAcb.LoadAcbData(acbData, binder, awbPath);
			}
			return null;
		}

		private void LoadAcbFileAsync(CriAtomCueSheet cueSheet, CriFsBinder binder, string acbFile, string awbFile, bool loadAwbOnMemory)
		{
			if (!string.IsNullOrEmpty(acbFile))
			{
				StartCoroutine(LoadAcbFileCoroutine(cueSheet, binder, acbFile, awbFile, loadAwbOnMemory));
			}
		}

		private global::System.Collections.IEnumerator LoadAcbFileCoroutine(CriAtomCueSheet cueSheet, CriFsBinder binder, string acbPath, string awbPath, bool loadAwbOnMemory)
		{
			cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Loading;
			if (binder == null && Common.IsStreamingAssetsPath(acbPath))
			{
				string streamingAssetsPath = Common.streamingAssetsPath;
				string path = acbPath;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				acbPath = global::System.IO.Path.Combine(streamingAssetsPath, path);
			}
			if (!string.IsNullOrEmpty(awbPath) && binder == null && Common.IsStreamingAssetsPath(awbPath))
			{
				string streamingAssetsPath2 = Common.streamingAssetsPath;
				string path2 = awbPath;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				awbPath = global::System.IO.Path.Combine(streamingAssetsPath2, path2);
			}
			while (acfIsLoading)
			{
				yield return null;
			}
			CriAtomExAcbLoader asyncLoader = CriAtomExAcbLoader.LoadAcbFileAsync(binder, acbPath, awbPath, loadAwbOnMemory);
			CriAtomExAcbLoader criAtomExAcbLoader = asyncLoader;
			try
			{
				if (criAtomExAcbLoader == null)
				{
					cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Error;
					yield break;
				}
				while (true)
				{
					CriAtomExAcbLoader.Status status = criAtomExAcbLoader.GetStatus();
					cueSheet.loaderStatus = status;
					switch (status)
					{
					case CriAtomExAcbLoader.Status.Error:
						break;
					default:
						yield return null;
						goto IL_034f;
					case CriAtomExAcbLoader.Status.Complete:
						cueSheet.acb = asyncLoader.MoveAcb();
						break;
					}
					break;
					IL_034f:
					criAtomExAcbLoader = asyncLoader;
				}
			}
			finally
			{
				((global::System.IDisposable)asyncLoader)?.Dispose();
			}
		}

		private void LoadAcbDataAsync(CriAtomCueSheet cueSheet, byte[] acbData, CriFsBinder awbBinder, string awbFile, bool loadAwbOnMemory)
		{
			StartCoroutine(LoadAcbDataCoroutine(cueSheet, acbData, awbBinder, awbFile, loadAwbOnMemory));
		}

		private global::System.Collections.IEnumerator LoadAcbDataCoroutine(CriAtomCueSheet cueSheet, byte[] acbData, CriFsBinder awbBinder, string awbPath, bool loadAwbOnMemory)
		{
			cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Loading;
			if (!string.IsNullOrEmpty(awbPath) && awbBinder == null && Common.IsStreamingAssetsPath(awbPath))
			{
				string streamingAssetsPath = Common.streamingAssetsPath;
				string path = awbPath;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				awbPath = global::System.IO.Path.Combine(streamingAssetsPath, path);
			}
			while (acfIsLoading)
			{
				yield return null;
			}
			CriAtomExAcbLoader asyncLoader = CriAtomExAcbLoader.LoadAcbDataAsync(acbData, awbBinder, awbPath, loadAwbOnMemory);
			CriAtomExAcbLoader criAtomExAcbLoader = asyncLoader;
			try
			{
				if (criAtomExAcbLoader == null)
				{
					cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Error;
					yield break;
				}
				while (true)
				{
					CriAtomExAcbLoader.Status status = criAtomExAcbLoader.GetStatus();
					cueSheet.loaderStatus = status;
					switch (status)
					{
					case CriAtomExAcbLoader.Status.Error:
						break;
					default:
						yield return null;
						goto IL_029f;
					case CriAtomExAcbLoader.Status.Complete:
						cueSheet.acb = asyncLoader.MoveAcb();
						break;
					}
					break;
					IL_029f:
					criAtomExAcbLoader = asyncLoader;
				}
			}
			finally
			{
				((global::System.IDisposable)asyncLoader)?.Dispose();
			}
		}

		[global::AOT.MonoPInvokeCallbackAttribute(typeof(CriAtomExSequencer.EventCbFunc))]
		public static void SequenceEventCallbackFromNative(string eventString)
		{
			eventUserCbFunc?.Invoke(eventString);
		}

		[global::AOT.MonoPInvokeCallbackAttribute(typeof(CriAtomExSequencer.EventCallback))]
		private static void SequenceCallbackFromNative(ref CriAtomExSequencer.CriAtomExSequenceEventInfo criAtomExSequenceInfo)
		{
			eventUserCallback?.Invoke(ref criAtomExSequenceInfo);
		}

		[global::AOT.MonoPInvokeCallbackAttribute(typeof(CriAtomExBeatSync.CbFunc))]
		public static void BeatSyncCallbackFromNative(ref CriAtomExBeatSync.Info info)
		{
			CriAtom.beatsyncUserCbFunc?.Invoke(ref info);
		}

		[global::AOT.MonoPInvokeCallbackAttribute(typeof(CriAtomEx.CueLinkCbFunc))]
		public static void CueLinkCallbackFromNative(ref CriAtomEx.CueLinkInfo info)
		{
			CriAtom.cueLinkUserCbFunc?.Invoke(ref info);
		}

		public static void SetEventCallback(CriAtomExSequencer.EventCbFunc func, string separator)
		{
			eventUserCbFunc = func;
			CriAtomPlugin.CRIWAREB2032086((func != null) ? global::System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<CriAtomExSequencer.EventCbFunc>(SequenceEventCallbackFromNative) : ((global::System.IntPtr)(nint)0), separator);
		}

		internal static void RegisterEventCallbackChain(CriAtomExSequencer.EventCallback func)
		{
			if (eventUserCallback == null)
			{
				CriAtomPlugin.CRIWARE652F4785(global::System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<CriAtomExSequencer.EventCallback>(SequenceCallbackFromNative));
			}
			global::System.Delegate obj = global::System.Delegate.Combine(eventUserCallback, func);
			if (obj is not null && !(obj is CriAtomExSequencer.EventCallback))
			{
				throw new global::System.InvalidCastException();
			}
			if ((eventUserCallback = obj as CriAtomExSequencer.EventCallback) != null && !(obj is CriAtomExSequencer.EventCallback))
			{
				throw new global::System.InvalidCastException();
			}
		}

		internal static void UnregisterEventCallbackChain(CriAtomExSequencer.EventCallback func)
		{
			global::System.Delegate obj = global::System.Delegate.Remove(eventUserCallback, func);
			if (obj is not null && !(obj is CriAtomExSequencer.EventCallback))
			{
				throw new global::System.InvalidCastException();
			}
			if ((eventUserCallback = obj as CriAtomExSequencer.EventCallback) != null && !(obj is CriAtomExSequencer.EventCallback))
			{
				throw new global::System.InvalidCastException();
			}
			if (eventUserCallback == null)
			{
				CriAtomPlugin.CRIWARE652F4785((nint)0);
			}
		}

		public static void SetBeatSyncCallback(CriAtomExBeatSync.CbFunc func)
		{
			global::UnityEngine.Debug.LogWarning("[CRIWARE] This function(CriAtom.SetBeatSyncCallback) is deprecated. Use CriAtomExBeatSync class.");
			CriAtomExBeatSync.CbFunc cbFunc = obsoleteBeatSyncFunc;
			if (func != null)
			{
				if (cbFunc != null)
				{
					UnregisterBeatSyncCallbackChain(cbFunc);
				}
				obsoleteBeatSyncFunc = func;
				RegisterBeatSyncCallbackChain(obsoleteBeatSyncFunc);
			}
			else
			{
				UnregisterBeatSyncCallbackChain(cbFunc);
				obsoleteBeatSyncFunc = null;
			}
		}

		internal static void RegisterBeatSyncCallbackChain(CriAtomExBeatSync.CbFunc func)
		{
			if (CriAtom.beatsyncUserCbFunc == null)
			{
				CriAtomPlugin.CRIWARE8BB08498(global::System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<CriAtomExBeatSync.CbFunc>(BeatSyncCallbackFromNative));
			}
			beatsyncUserCbFunc += func;
		}

		internal static void UnregisterBeatSyncCallbackChain(CriAtomExBeatSync.CbFunc func)
		{
			beatsyncUserCbFunc -= func;
			if (CriAtom.beatsyncUserCbFunc == null)
			{
				CriAtomPlugin.CRIWARE8BB08498((nint)0);
			}
		}

		internal static void RegisterCueLinkCallbackChain(CriAtomEx.CueLinkCbFunc func)
		{
			if (CriAtom.cueLinkUserCbFunc == null)
			{
				CriAtomPlugin.CRIWARED35B0F10(global::System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<CriAtomEx.CueLinkCbFunc>(CueLinkCallbackFromNative));
			}
			cueLinkUserCbFunc += func;
		}

		internal static void UnregisterCueLinkCallbackChain(CriAtomEx.CueLinkCbFunc func)
		{
			cueLinkUserCbFunc -= func;
			if (CriAtom.cueLinkUserCbFunc == null)
			{
				CriAtomPlugin.CRIWARED35B0F10((nint)0);
			}
		}
	}
}

#endif
