#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace CriWare
{
	[global::System.SerializableAttribute]
	public class CriAtomConfig
	{
		[global::System.SerializableAttribute]
		public class StandardVoicePoolConfig
		{
			public int memoryVoices = 16;

			public int streamingVoices = 8;
		}

		[global::System.SerializableAttribute]
		public class HcaMxVoicePoolConfig
		{
			public int memoryVoices;

			public int streamingVoices;
		}

		[global::System.SerializableAttribute]
		public enum InGamePreviewSwitchMode
		{
			Disable,
			Enable,
			FollowBuildSetting,
			Default
		}

		[global::System.SerializableAttribute]
		public class InGamePreviewConfig
		{
			public int maxPreviewObjects = 200;

			public int communicationBufferSize = 2048;

			public int playbackPositionUpdateInterval = 8;
		}

		[global::System.SerializableAttribute]
		public class EditorPcmOutputConfig
		{
			public bool enable;

			public int bufferLength = 4096;
		}

		public enum LinuxOutput
		{
			Default,
			PulseAudio,
			ALSA
		}

		[global::System.SerializableAttribute]
		public class AndroidLowLatencyStandardVoicePoolConfig
		{
			public int memoryVoices;

			public int streamingVoices;
		}

		[global::System.SerializableAttribute]
		public class VitaManaVoicePoolConfig
		{
			public int numberOfManaDecoders = 8;
		}

		[global::System.SerializableAttribute]
		public class VitaAtrac9VoicePoolConfig
		{
			public int memoryVoices;

			public int streamingVoices;
		}

		[global::System.SerializableAttribute]
		public class Ps4Atrac9VoicePoolConfig
		{
			public int memoryVoices;

			public int streamingVoices;
		}

		[global::System.SerializableAttribute]
		public class Ps5PortConfig
		{
			public int maxChannelPorts = 6;

			public int maxObjectPorts = 16;
		}

		[global::System.SerializableAttribute]
		public class SwitchOpusVoicePoolConfig
		{
			public int memoryVoices;

			public int streamingVoices;
		}

		[global::System.SerializableAttribute]
		public class Ps4Audio3dConfig
		{
			[global::System.SerializableAttribute]
			public class VoicePoolConfig
			{
				public int memoryVoices;

				public int streamingVoices;
			}

			public bool useAudio3D;

			public VoicePoolConfig voicePoolConfig = new VoicePoolConfig();
		}

		[global::System.SerializableAttribute]
		public class WebGLWebAudioVoicePoolConfig
		{
			public int voices = 16;
		}

		public string acfFileName = "";

		public int maxVirtualVoices = 32;

		public int maxVoiceLimitGroups = 32;

		public int maxCategories = 32;

		public int maxAisacs = 8;

		public int maxBusSends = 8;

		public int maxSequenceEventsPerFrame = 2;

		public int maxBeatSyncCallbacksPerFrame = 1;

		public int maxCueLinkCallbacksPerFrame = 1;

		public StandardVoicePoolConfig standardVoicePoolConfig = new StandardVoicePoolConfig();

		public HcaMxVoicePoolConfig hcaMxVoicePoolConfig = new HcaMxVoicePoolConfig();

		public int outputSamplingRate;

		public bool usesInGamePreview;

		public InGamePreviewSwitchMode inGamePreviewMode = InGamePreviewSwitchMode.Default;

		public bool switchInitializeSocket;

		public InGamePreviewConfig inGamePreviewConfig = new InGamePreviewConfig();

		public float serverFrequency = 60f;

		public CriAtom.SpeakerMapping speakerMapping;

		public int asrOutputChannels;

		public bool useRandomSeedWithTime = true;

		public int categoriesPerPlayback = 4;

		public int maxFaders = 4;

		public int maxBuses = 8;

		public float maxPitch = 2400f;

		public int maxParameterBlocks = 1024;

		public CriAtomEx.SoundRendererType soundRendererType = CriAtomEx.SoundRendererType.Native;

		public bool keepPlayingSoundOnPause = true;

		public bool enableSonicSync = true;

		public EditorPcmOutputConfig editorPcmOutputConfig = new EditorPcmOutputConfig();

		public int pcBufferingTime;

		public bool useMicrosoftSpatialSound = true;

		public LinuxOutput linuxOutput;

		public int linuxPulseLatencyUsec = 60000;

		public bool iosEnableSonicSync = true;

		public int iosBufferingTime = 50;

		public bool iosOverrideIPodMusic;

		public bool androidEnableSonicSync = true;

		public int androidBufferingTime = 133;

		public int androidStartBufferingTime = 100;

		public AndroidLowLatencyStandardVoicePoolConfig androidLowLatencyStandardVoicePoolConfig = new AndroidLowLatencyStandardVoicePoolConfig();

		public bool androidUsesAndroidFastMixer = true;

		public bool androidForceToUseAsrForDefaultPlayback = true;

		public bool androidUsesAAudio;

		public int androidStreamType;

		public VitaManaVoicePoolConfig vitaManaVoicePoolConfig = new VitaManaVoicePoolConfig();

		public VitaAtrac9VoicePoolConfig vitaAtrac9VoicePoolConfig = new VitaAtrac9VoicePoolConfig();

		public Ps4Atrac9VoicePoolConfig ps4Atrac9VoicePoolConfig = new Ps4Atrac9VoicePoolConfig();

		public Ps5PortConfig ps5PortConfig = new Ps5PortConfig();

		public bool switchEnableSonicSync = true;

		public SwitchOpusVoicePoolConfig switchOpusVoicePoolConfig = new SwitchOpusVoicePoolConfig();

		public Ps4Audio3dConfig ps4Audio3dConfig = new Ps4Audio3dConfig();

		public WebGLWebAudioVoicePoolConfig webglWebAudioVoicePoolConfig = new WebGLWebAudioVoicePoolConfig();
	}
}

#endif
