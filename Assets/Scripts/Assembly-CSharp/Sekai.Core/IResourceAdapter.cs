


using UnityEngine;

namespace Sekai.Core
{
	public interface IResourceAdapter
	{
		

		void UpdateCharacterState(int[] costumes, bool[] visibles, bool[] useFxFlags);

		void UpdateReservedCharacter(int[] costumeIndexes, bool isPreload, float preloadReserveFirstCharacterDelay, float preloadReserveCharacterInterval);

		void ChangeStageStatusAfterCacheClear(bool isChaceClear);

		void UpdateStage(int? stageSetlistId);

		void UpdateStageLightIntensity(float intensity);

		void UpdateCharacterFormationRotate(int? rotate);

		void UpdateStageCenterPosition(global::UnityEngine.Vector3 stageCenterPosition);

		void UpdatePlayerAvatarStartPosition(global::UnityEngine.Vector3 position);

		void UpdateCharacterVisible(bool visible);

		void UpdateCharacterEyeLookAtAngleLimit(global::UnityEngine.Vector2 angleLimit);

		void UpdateCharacterEyeLookAtUvLimit(global::UnityEngine.Quaternion uvLimit);

		void UpdateCharacterEyeLookAtTargetPositionOffset(global::UnityEngine.Vector3 position);

		void UpdateGayaVolume(float volume);

		void UpdateCheerVolume(float volume);

		void UpdateScreenFade(global::UnityEngine.Color color, float fade);

		void UpdateCharacterSpotlight(int index, float intensity);

		void PreLoadMusic(int? musicSetlistId);

		void PlayMusic(int? musicSetlistId, float startTime = 0f);

		void StopMusic();

		void PlaySe(int? seId, float startTime = 0f);

		void StopSe();

		

		

		void UseRandomOtherPlayerItem(global::Sekai.MasterVirtualItem virtualItem);

		void UsePlayerItem(global::Sekai.MasterVirtualItem virtualItem, global::UnityEngine.Vector3 source, global::UnityEngine.Vector3 target);

		void UpdateAvatar(float zoomRate);

		void PrepareTimeline(int? timelineId);

		void PlayTimeline(int? timelineId);

		

		

		
	}
}
