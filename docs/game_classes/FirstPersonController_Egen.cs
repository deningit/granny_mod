using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityStandardAssets.Utility;

namespace UnityStandardAssets.Characters.FirstPerson
{
	// Token: 0x020001BA RID: 442
	public class FirstPersonController_Egen : MonoBehaviour
	{
		// Token: 0x060024A2 RID: 9378 RVA: 0x00085D98 File Offset: 0x00083F98
		// Note: this type is marked as 'beforefieldinit'.
		static FirstPersonController_Egen()
		{
			Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "UnityStandardAssets.Characters.FirstPerson", "FirstPersonController_Egen");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr);
			FirstPersonController_Egen.NativeFieldInfoPtr_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "layerMask");
			FirstPersonController_Egen.NativeFieldInfoPtr_gameController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "gameController");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_IsWalking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_IsWalking");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_WalkSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_WalkSpeed");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_RunSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_RunSpeed");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_MouseLook = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_MouseLook");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_HeadBob = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_HeadBob");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_JumpBob = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_JumpBob");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_RunstepLenghten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_RunstepLenghten");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_StepInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_StepInterval");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_UseFovKick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_UseFovKick");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_FovKick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_FovKick");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_GravityMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_GravityMultiplier");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_StickToGroundForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_StickToGroundForce");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_UseHeadBob = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_UseHeadBob");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_OriginalCameraPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_OriginalCameraPosition");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_CollisionFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_CollisionFlags");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_Camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_Camera");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_Input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_Input");
			FirstPersonController_Egen.NativeFieldInfoPtr_cameraPivot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "cameraPivot");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_StepCycle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_StepCycle");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_NextStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_NextStep");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_AudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_AudioSource");
			FirstPersonController_Egen.NativeFieldInfoPtr_gravity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "gravity");
			FirstPersonController_Egen.NativeFieldInfoPtr_inAirMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "inAirMultiplier");
			FirstPersonController_Egen.NativeFieldInfoPtr_rotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "rotationSpeed");
			FirstPersonController_Egen.NativeFieldInfoPtr_thisTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "thisTransform");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_MoveDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_MoveDir");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_Jumping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_Jumping");
			FirstPersonController_Egen.NativeFieldInfoPtr_character = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "character");
			FirstPersonController_Egen.NativeFieldInfoPtr_m_PreviouslyGrounded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "m_PreviouslyGrounded");
			FirstPersonController_Egen.NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "velocity");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerRagdoll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerRagdoll");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerRagdollSP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerRagdollSP");
			FirstPersonController_Egen.NativeFieldInfoPtr_ragdollIsHere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "ragdollIsHere");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerHurt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerHurt");
			FirstPersonController_Egen.NativeFieldInfoPtr_footstepScriptHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "footstepScriptHolder");
			FirstPersonController_Egen.NativeFieldInfoPtr_headBobAnimHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "headBobAnimHolder");
			FirstPersonController_Egen.NativeFieldInfoPtr_mainCam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "mainCam");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerCaught = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerCaught");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerRestart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerRestart");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerCrouch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerCrouch");
			FirstPersonController_Egen.NativeFieldInfoPtr_PlayerIsGrounded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "PlayerIsGrounded");
			FirstPersonController_Egen.NativeFieldInfoPtr_PlayerIsFalling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "PlayerIsFalling");
			FirstPersonController_Egen.NativeFieldInfoPtr_fallTimerStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "fallTimerStarted");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerLandHard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerLandHard");
			FirstPersonController_Egen.NativeFieldInfoPtr_NotStand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "NotStand");
			FirstPersonController_Egen.NativeFieldInfoPtr_walkingWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "walkingWater");
			FirstPersonController_Egen.NativeFieldInfoPtr_haveSplashed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "haveSplashed");
			FirstPersonController_Egen.NativeFieldInfoPtr_landSoundPlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "landSoundPlayed");
			FirstPersonController_Egen.NativeFieldInfoPtr_timeInAir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "timeInAir");
			FirstPersonController_Egen.NativeFieldInfoPtr_fallHurtBad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "fallHurtBad");
			FirstPersonController_Egen.NativeFieldInfoPtr_hitRoofDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "hitRoofDistance");
			FirstPersonController_Egen.NativeFieldInfoPtr_menuEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "menuEnabled");
			FirstPersonController_Egen.NativeFieldInfoPtr_soundHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "soundHolder");
			FirstPersonController_Egen.NativeFieldInfoPtr_FallsoundHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "FallsoundHolder");
			FirstPersonController_Egen.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "Player");
			FirstPersonController_Egen.NativeFieldInfoPtr_checkGround = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "checkGround");
			FirstPersonController_Egen.NativeFieldInfoPtr_crouchButtonScript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "crouchButtonScript");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerLandAnim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerLandAnim");
			FirstPersonController_Egen.NativeFieldInfoPtr_granny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "granny");
			FirstPersonController_Egen.NativeFieldInfoPtr_momSpider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "momSpider");
			FirstPersonController_Egen.NativeFieldInfoPtr_inGameOptionMenu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "inGameOptionMenu");
			FirstPersonController_Egen.NativeFieldInfoPtr_startingPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "startingPitch");
			FirstPersonController_Egen.NativeFieldInfoPtr_audio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "audio");
			FirstPersonController_Egen.NativeFieldInfoPtr_tempGravity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "tempGravity");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerEscape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerEscape");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerMoving = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerMoving");
			FirstPersonController_Egen.NativeFieldInfoPtr_onElevator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "onElevator");
			FirstPersonController_Egen.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "speed");
			FirstPersonController_Egen.NativeFieldInfoPtr_mouseSens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "mouseSens");
			FirstPersonController_Egen.NativeFieldInfoPtr_PCaught = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "PCaught");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerHit");
			FirstPersonController_Egen.NativeFieldInfoPtr_resetSwipeToZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "resetSwipeToZero");
			FirstPersonController_Egen.NativeFieldInfoPtr_landHardSound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "landHardSound");
			FirstPersonController_Egen.NativeFieldInfoPtr_fallTwoTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "fallTwoTimes");
			FirstPersonController_Egen.NativeFieldInfoPtr_day2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "day2");
			FirstPersonController_Egen.NativeFieldInfoPtr_day3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "day3");
			FirstPersonController_Egen.NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "GrannyHuntMusicHolderNightmare");
			FirstPersonController_Egen.NativeFieldInfoPtr_GrannyHuntMusicHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "GrannyHuntMusicHolder");
			FirstPersonController_Egen.NativeFieldInfoPtr_playerInFreezetrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "playerInFreezetrap");
			FirstPersonController_Egen.NativeFieldInfoPtr_fallDead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "fallDead");
			FirstPersonController_Egen.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666021);
			FirstPersonController_Egen.NativeMethodInfoPtr_OnEndGame_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666022);
			FirstPersonController_Egen.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666023);
			FirstPersonController_Egen.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666024);
			FirstPersonController_Egen.NativeMethodInfoPtr_ProgressStepCycle_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666025);
			FirstPersonController_Egen.NativeMethodInfoPtr_UpdateCameraPosition_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666026);
			FirstPersonController_Egen.NativeMethodInfoPtr_GetInput_Private_Void_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666027);
			FirstPersonController_Egen.NativeMethodInfoPtr_RotateView_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666028);
			FirstPersonController_Egen.NativeMethodInfoPtr_playerFalling_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666029);
			FirstPersonController_Egen.NativeMethodInfoPtr_afterPlayerFallHurt_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666030);
			FirstPersonController_Egen.NativeMethodInfoPtr_PlayerLandBad_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666031);
			FirstPersonController_Egen.NativeMethodInfoPtr_PlayerGetsCaught_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666032);
			FirstPersonController_Egen.NativeMethodInfoPtr_PlayerGetsCaughtSpider_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666033);
			FirstPersonController_Egen.NativeMethodInfoPtr_resetPlayerMovement_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666034);
			FirstPersonController_Egen.NativeMethodInfoPtr_resetMouse_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666035);
			FirstPersonController_Egen.NativeMethodInfoPtr_disableMouse_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666036);
			FirstPersonController_Egen.NativeMethodInfoPtr_enableMouse_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666037);
			FirstPersonController_Egen.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, 100666038);
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x00086598 File Offset: 0x00084798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48175, XrefRangeEnd = 48224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonController_Egen.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000865D4 File Offset: 0x000847D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEndGame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonController_Egen.NativeMethodInfoPtr_OnEndGame_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x00086610 File Offset: 0x00084810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48224, XrefRangeEnd = 48257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x00086644 File Offset: 0x00084844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48257, XrefRangeEnd = 48428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x00086678 File Offset: 0x00084878
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48576, RefRangeEnd = 48577, XrefRangeStart = 48428, XrefRangeEnd = 48576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProgressStepCycle(float speed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref speed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_ProgressStepCycle_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000866B8 File Offset: 0x000848B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48598, RefRangeEnd = 48599, XrefRangeStart = 48577, XrefRangeEnd = 48598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCameraPosition(float speed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref speed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_UpdateCameraPosition_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000866F8 File Offset: 0x000848F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48620, RefRangeEnd = 48621, XrefRangeStart = 48599, XrefRangeEnd = 48620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetInput(out float speed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &speed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_GetInput_Private_Void_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x00086738 File Offset: 0x00084938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48621, XrefRangeEnd = 48631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RotateView()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_RotateView_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x0008676C File Offset: 0x0008496C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48631, XrefRangeEnd = 48635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator playerFalling()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonController_Egen.NativeMethodInfoPtr_playerFalling_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000867B8 File Offset: 0x000849B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48635, XrefRangeEnd = 48639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator afterPlayerFallHurt()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FirstPersonController_Egen.NativeMethodInfoPtr_afterPlayerFallHurt_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x00086804 File Offset: 0x00084A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 48693, RefRangeEnd = 48694, XrefRangeStart = 48639, XrefRangeEnd = 48693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayerLandBad()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_PlayerLandBad_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x00086838 File Offset: 0x00084A38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 48706, RefRangeEnd = 48710, XrefRangeStart = 48694, XrefRangeEnd = 48706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayerGetsCaught()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_PlayerGetsCaught_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x0008686C File Offset: 0x00084A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48710, XrefRangeEnd = 48712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayerGetsCaughtSpider()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_PlayerGetsCaughtSpider_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000868A0 File Offset: 0x00084AA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 48714, RefRangeEnd = 48716, XrefRangeStart = 48712, XrefRangeEnd = 48714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void resetPlayerMovement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_resetPlayerMovement_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000868D4 File Offset: 0x00084AD4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 48720, RefRangeEnd = 48729, XrefRangeStart = 48716, XrefRangeEnd = 48720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void resetMouse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_resetMouse_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x00086908 File Offset: 0x00084B08
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 48720, RefRangeEnd = 48729, XrefRangeStart = 48720, XrefRangeEnd = 48729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void disableMouse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_disableMouse_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x0008693C File Offset: 0x00084B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48729, XrefRangeEnd = 48733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void enableMouse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr_enableMouse_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x00086970 File Offset: 0x00084B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48733, XrefRangeEnd = 48749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FirstPersonController_Egen()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x0001C25D File Offset: 0x0001A45D
		public FirstPersonController_Egen(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x000869AC File Offset: 0x00084BAC
		// (set) Token: 0x060024B7 RID: 9399 RVA: 0x0001C266 File Offset: 0x0001A466
		public unsafe LayerMask layerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_layerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_layerMask)) = value;
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x000869D4 File Offset: 0x00084BD4
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x0001C281 File Offset: 0x0001A481
		public unsafe GameObject gameController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_gameController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_gameController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x00086A04 File Offset: 0x00084C04
		// (set) Token: 0x060024BB RID: 9403 RVA: 0x0001C2A0 File Offset: 0x0001A4A0
		public unsafe bool m_IsWalking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_IsWalking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_IsWalking)) = value;
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x00086A2C File Offset: 0x00084C2C
		// (set) Token: 0x060024BD RID: 9405 RVA: 0x0001C2BB File Offset: 0x0001A4BB
		public unsafe float m_WalkSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_WalkSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_WalkSpeed)) = value;
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x00086A54 File Offset: 0x00084C54
		// (set) Token: 0x060024BF RID: 9407 RVA: 0x0001C2D6 File Offset: 0x0001A4D6
		public unsafe float m_RunSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_RunSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_RunSpeed)) = value;
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x00086A7C File Offset: 0x00084C7C
		// (set) Token: 0x060024C1 RID: 9409 RVA: 0x0001C2F1 File Offset: 0x0001A4F1
		public unsafe MouseLook m_MouseLook
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_MouseLook);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MouseLook>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_MouseLook), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x060024C2 RID: 9410 RVA: 0x00086AAC File Offset: 0x00084CAC
		// (set) Token: 0x060024C3 RID: 9411 RVA: 0x0001C310 File Offset: 0x0001A510
		public unsafe CurveControlledBob m_HeadBob
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_HeadBob);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CurveControlledBob>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_HeadBob), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x060024C4 RID: 9412 RVA: 0x00086ADC File Offset: 0x00084CDC
		// (set) Token: 0x060024C5 RID: 9413 RVA: 0x0001C32F File Offset: 0x0001A52F
		public unsafe LerpControlledBob m_JumpBob
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_JumpBob);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LerpControlledBob>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_JumpBob), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x060024C6 RID: 9414 RVA: 0x00086B0C File Offset: 0x00084D0C
		// (set) Token: 0x060024C7 RID: 9415 RVA: 0x0001C34E File Offset: 0x0001A54E
		public unsafe float m_RunstepLenghten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_RunstepLenghten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_RunstepLenghten)) = value;
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x00086B34 File Offset: 0x00084D34
		// (set) Token: 0x060024C9 RID: 9417 RVA: 0x0001C369 File Offset: 0x0001A569
		public unsafe float m_StepInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_StepInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_StepInterval)) = value;
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x00086B5C File Offset: 0x00084D5C
		// (set) Token: 0x060024CB RID: 9419 RVA: 0x0001C384 File Offset: 0x0001A584
		public unsafe bool m_UseFovKick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_UseFovKick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_UseFovKick)) = value;
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x00086B84 File Offset: 0x00084D84
		// (set) Token: 0x060024CD RID: 9421 RVA: 0x0001C39F File Offset: 0x0001A59F
		public unsafe FOVKick m_FovKick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_FovKick);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FOVKick>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_FovKick), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x00086BB4 File Offset: 0x00084DB4
		// (set) Token: 0x060024CF RID: 9423 RVA: 0x0001C3BE File Offset: 0x0001A5BE
		public unsafe float m_GravityMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_GravityMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_GravityMultiplier)) = value;
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x00086BDC File Offset: 0x00084DDC
		// (set) Token: 0x060024D1 RID: 9425 RVA: 0x0001C3D9 File Offset: 0x0001A5D9
		public unsafe float m_StickToGroundForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_StickToGroundForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_StickToGroundForce)) = value;
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x060024D2 RID: 9426 RVA: 0x00086C04 File Offset: 0x00084E04
		// (set) Token: 0x060024D3 RID: 9427 RVA: 0x0001C3F4 File Offset: 0x0001A5F4
		public unsafe bool m_UseHeadBob
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_UseHeadBob);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_UseHeadBob)) = value;
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x00086C2C File Offset: 0x00084E2C
		// (set) Token: 0x060024D5 RID: 9429 RVA: 0x0001C40F File Offset: 0x0001A60F
		public unsafe Vector3 m_OriginalCameraPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_OriginalCameraPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_OriginalCameraPosition)) = value;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x00086C54 File Offset: 0x00084E54
		// (set) Token: 0x060024D7 RID: 9431 RVA: 0x0001C42A File Offset: 0x0001A62A
		public unsafe CollisionFlags m_CollisionFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_CollisionFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_CollisionFlags)) = value;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x060024D8 RID: 9432 RVA: 0x00086C7C File Offset: 0x00084E7C
		// (set) Token: 0x060024D9 RID: 9433 RVA: 0x0001C445 File Offset: 0x0001A645
		public unsafe Transform m_Camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_Camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_Camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x00086CAC File Offset: 0x00084EAC
		// (set) Token: 0x060024DB RID: 9435 RVA: 0x0001C464 File Offset: 0x0001A664
		public unsafe Vector2 m_Input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_Input);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_Input)) = value;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x060024DC RID: 9436 RVA: 0x00086CD4 File Offset: 0x00084ED4
		// (set) Token: 0x060024DD RID: 9437 RVA: 0x0001C47F File Offset: 0x0001A67F
		public unsafe Transform cameraPivot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_cameraPivot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_cameraPivot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x060024DE RID: 9438 RVA: 0x00086D04 File Offset: 0x00084F04
		// (set) Token: 0x060024DF RID: 9439 RVA: 0x0001C49E File Offset: 0x0001A69E
		public unsafe float m_StepCycle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_StepCycle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_StepCycle)) = value;
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x060024E0 RID: 9440 RVA: 0x00086D2C File Offset: 0x00084F2C
		// (set) Token: 0x060024E1 RID: 9441 RVA: 0x0001C4B9 File Offset: 0x0001A6B9
		public unsafe float m_NextStep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_NextStep);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_NextStep)) = value;
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x00086D54 File Offset: 0x00084F54
		// (set) Token: 0x060024E3 RID: 9443 RVA: 0x0001C4D4 File Offset: 0x0001A6D4
		public unsafe AudioSource m_AudioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_AudioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_AudioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x00086D84 File Offset: 0x00084F84
		// (set) Token: 0x060024E5 RID: 9445 RVA: 0x0001C4F3 File Offset: 0x0001A6F3
		public unsafe float gravity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_gravity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_gravity)) = value;
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x060024E6 RID: 9446 RVA: 0x00086DAC File Offset: 0x00084FAC
		// (set) Token: 0x060024E7 RID: 9447 RVA: 0x0001C50E File Offset: 0x0001A70E
		public unsafe float inAirMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_inAirMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_inAirMultiplier)) = value;
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x00086DD4 File Offset: 0x00084FD4
		// (set) Token: 0x060024E9 RID: 9449 RVA: 0x0001C529 File Offset: 0x0001A729
		public unsafe Vector2 rotationSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_rotationSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_rotationSpeed)) = value;
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x00086DFC File Offset: 0x00084FFC
		// (set) Token: 0x060024EB RID: 9451 RVA: 0x0001C544 File Offset: 0x0001A744
		public unsafe Transform thisTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_thisTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_thisTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x060024EC RID: 9452 RVA: 0x00086E2C File Offset: 0x0008502C
		// (set) Token: 0x060024ED RID: 9453 RVA: 0x0001C563 File Offset: 0x0001A763
		public unsafe Vector3 m_MoveDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_MoveDir);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_MoveDir)) = value;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x00086E54 File Offset: 0x00085054
		// (set) Token: 0x060024EF RID: 9455 RVA: 0x0001C57E File Offset: 0x0001A77E
		public unsafe bool m_Jumping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_Jumping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_Jumping)) = value;
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x00086E7C File Offset: 0x0008507C
		// (set) Token: 0x060024F1 RID: 9457 RVA: 0x0001C599 File Offset: 0x0001A799
		public unsafe CharacterController character
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_character);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CharacterController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_character), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x00086EAC File Offset: 0x000850AC
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x0001C5B8 File Offset: 0x0001A7B8
		public unsafe bool m_PreviouslyGrounded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_PreviouslyGrounded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_m_PreviouslyGrounded)) = value;
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x00086ED4 File Offset: 0x000850D4
		// (set) Token: 0x060024F5 RID: 9461 RVA: 0x0001C5D3 File Offset: 0x0001A7D3
		public unsafe Vector3 velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_velocity)) = value;
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x060024F6 RID: 9462 RVA: 0x00086EFC File Offset: 0x000850FC
		// (set) Token: 0x060024F7 RID: 9463 RVA: 0x0001C5EE File Offset: 0x0001A7EE
		public unsafe Transform playerRagdoll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerRagdoll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerRagdoll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x00086F2C File Offset: 0x0008512C
		// (set) Token: 0x060024F9 RID: 9465 RVA: 0x0001C60D File Offset: 0x0001A80D
		public unsafe GameObject playerRagdollSP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerRagdollSP);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerRagdollSP), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x00086F5C File Offset: 0x0008515C
		// (set) Token: 0x060024FB RID: 9467 RVA: 0x0001C62C File Offset: 0x0001A82C
		public unsafe bool ragdollIsHere
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_ragdollIsHere);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_ragdollIsHere)) = value;
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x00086F84 File Offset: 0x00085184
		// (set) Token: 0x060024FD RID: 9469 RVA: 0x0001C647 File Offset: 0x0001A847
		public unsafe bool playerHurt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerHurt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerHurt)) = value;
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x00086FAC File Offset: 0x000851AC
		// (set) Token: 0x060024FF RID: 9471 RVA: 0x0001C662 File Offset: 0x0001A862
		public unsafe GameObject footstepScriptHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_footstepScriptHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_footstepScriptHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x00086FDC File Offset: 0x000851DC
		// (set) Token: 0x06002501 RID: 9473 RVA: 0x0001C681 File Offset: 0x0001A881
		public unsafe GameObject headBobAnimHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_headBobAnimHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_headBobAnimHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x0008700C File Offset: 0x0008520C
		// (set) Token: 0x06002503 RID: 9475 RVA: 0x0001C6A0 File Offset: 0x0001A8A0
		public unsafe GameObject mainCam
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_mainCam);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_mainCam), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06002504 RID: 9476 RVA: 0x0008703C File Offset: 0x0008523C
		// (set) Token: 0x06002505 RID: 9477 RVA: 0x0001C6BF File Offset: 0x0001A8BF
		public unsafe bool playerCaught
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerCaught);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerCaught)) = value;
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x00087064 File Offset: 0x00085264
		// (set) Token: 0x06002507 RID: 9479 RVA: 0x0001C6DA File Offset: 0x0001A8DA
		public unsafe bool playerRestart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerRestart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerRestart)) = value;
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x0008708C File Offset: 0x0008528C
		// (set) Token: 0x06002509 RID: 9481 RVA: 0x0001C6F5 File Offset: 0x0001A8F5
		public unsafe bool playerCrouch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerCrouch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerCrouch)) = value;
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x000870B4 File Offset: 0x000852B4
		// (set) Token: 0x0600250B RID: 9483 RVA: 0x0001C710 File Offset: 0x0001A910
		public unsafe bool PlayerIsGrounded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_PlayerIsGrounded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_PlayerIsGrounded)) = value;
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x0600250C RID: 9484 RVA: 0x000870DC File Offset: 0x000852DC
		// (set) Token: 0x0600250D RID: 9485 RVA: 0x0001C72B File Offset: 0x0001A92B
		public unsafe bool PlayerIsFalling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_PlayerIsFalling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_PlayerIsFalling)) = value;
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x00087104 File Offset: 0x00085304
		// (set) Token: 0x0600250F RID: 9487 RVA: 0x0001C746 File Offset: 0x0001A946
		public unsafe bool fallTimerStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallTimerStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallTimerStarted)) = value;
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x0008712C File Offset: 0x0008532C
		// (set) Token: 0x06002511 RID: 9489 RVA: 0x0001C761 File Offset: 0x0001A961
		public unsafe bool playerLandHard
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerLandHard);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerLandHard)) = value;
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x00087154 File Offset: 0x00085354
		// (set) Token: 0x06002513 RID: 9491 RVA: 0x0001C77C File Offset: 0x0001A97C
		public unsafe bool NotStand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_NotStand);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_NotStand)) = value;
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06002514 RID: 9492 RVA: 0x0008717C File Offset: 0x0008537C
		// (set) Token: 0x06002515 RID: 9493 RVA: 0x0001C797 File Offset: 0x0001A997
		public unsafe bool walkingWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_walkingWater);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_walkingWater)) = value;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x000871A4 File Offset: 0x000853A4
		// (set) Token: 0x06002517 RID: 9495 RVA: 0x0001C7B2 File Offset: 0x0001A9B2
		public unsafe bool haveSplashed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_haveSplashed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_haveSplashed)) = value;
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06002518 RID: 9496 RVA: 0x000871CC File Offset: 0x000853CC
		// (set) Token: 0x06002519 RID: 9497 RVA: 0x0001C7CD File Offset: 0x0001A9CD
		public unsafe bool landSoundPlayed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_landSoundPlayed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_landSoundPlayed)) = value;
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x000871F4 File Offset: 0x000853F4
		// (set) Token: 0x0600251B RID: 9499 RVA: 0x0001C7E8 File Offset: 0x0001A9E8
		public unsafe float timeInAir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_timeInAir);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_timeInAir)) = value;
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x0008721C File Offset: 0x0008541C
		// (set) Token: 0x0600251D RID: 9501 RVA: 0x0001C803 File Offset: 0x0001AA03
		public unsafe float fallHurtBad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallHurtBad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallHurtBad)) = value;
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x00087244 File Offset: 0x00085444
		// (set) Token: 0x0600251F RID: 9503 RVA: 0x0001C81E File Offset: 0x0001AA1E
		public unsafe float hitRoofDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_hitRoofDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_hitRoofDistance)) = value;
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06002520 RID: 9504 RVA: 0x0008726C File Offset: 0x0008546C
		// (set) Token: 0x06002521 RID: 9505 RVA: 0x0001C839 File Offset: 0x0001AA39
		public unsafe bool menuEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_menuEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_menuEnabled)) = value;
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06002522 RID: 9506 RVA: 0x00087294 File Offset: 0x00085494
		// (set) Token: 0x06002523 RID: 9507 RVA: 0x0001C854 File Offset: 0x0001AA54
		public unsafe GameObject soundHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_soundHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_soundHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06002524 RID: 9508 RVA: 0x000872C4 File Offset: 0x000854C4
		// (set) Token: 0x06002525 RID: 9509 RVA: 0x0001C873 File Offset: 0x0001AA73
		public unsafe GameObject FallsoundHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_FallsoundHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_FallsoundHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06002526 RID: 9510 RVA: 0x000872F4 File Offset: 0x000854F4
		// (set) Token: 0x06002527 RID: 9511 RVA: 0x0001C892 File Offset: 0x0001AA92
		public unsafe GameObject Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x00087324 File Offset: 0x00085524
		// (set) Token: 0x06002529 RID: 9513 RVA: 0x0001C8B1 File Offset: 0x0001AAB1
		public unsafe GameObject checkGround
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_checkGround);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_checkGround), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x00087354 File Offset: 0x00085554
		// (set) Token: 0x0600252B RID: 9515 RVA: 0x0001C8D0 File Offset: 0x0001AAD0
		public unsafe GameObject crouchButtonScript
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_crouchButtonScript);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_crouchButtonScript), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x0600252C RID: 9516 RVA: 0x00087384 File Offset: 0x00085584
		// (set) Token: 0x0600252D RID: 9517 RVA: 0x0001C8EF File Offset: 0x0001AAEF
		public unsafe GameObject playerLandAnim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerLandAnim);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerLandAnim), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x0600252E RID: 9518 RVA: 0x000873B4 File Offset: 0x000855B4
		// (set) Token: 0x0600252F RID: 9519 RVA: 0x0001C90E File Offset: 0x0001AB0E
		public unsafe GameObject granny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_granny);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_granny), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06002530 RID: 9520 RVA: 0x000873E4 File Offset: 0x000855E4
		// (set) Token: 0x06002531 RID: 9521 RVA: 0x0001C92D File Offset: 0x0001AB2D
		public unsafe GameObject momSpider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_momSpider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_momSpider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x00087414 File Offset: 0x00085614
		// (set) Token: 0x06002533 RID: 9523 RVA: 0x0001C94C File Offset: 0x0001AB4C
		public unsafe GameObject inGameOptionMenu
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_inGameOptionMenu);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_inGameOptionMenu), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06002534 RID: 9524 RVA: 0x00087444 File Offset: 0x00085644
		// (set) Token: 0x06002535 RID: 9525 RVA: 0x0001C96B File Offset: 0x0001AB6B
		public unsafe int startingPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_startingPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_startingPitch)) = value;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x0008746C File Offset: 0x0008566C
		// (set) Token: 0x06002537 RID: 9527 RVA: 0x0001C986 File Offset: 0x0001AB86
		public unsafe global::Il2CppSystem.Object audio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_audio);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_audio), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x0008749C File Offset: 0x0008569C
		// (set) Token: 0x06002539 RID: 9529 RVA: 0x0001C9A5 File Offset: 0x0001ABA5
		public unsafe bool tempGravity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_tempGravity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_tempGravity)) = value;
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x000874C4 File Offset: 0x000856C4
		// (set) Token: 0x0600253B RID: 9531 RVA: 0x0001C9C0 File Offset: 0x0001ABC0
		public unsafe bool playerEscape
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerEscape);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerEscape)) = value;
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x000874EC File Offset: 0x000856EC
		// (set) Token: 0x0600253D RID: 9533 RVA: 0x0001C9DB File Offset: 0x0001ABDB
		public unsafe bool playerMoving
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerMoving);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerMoving)) = value;
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x0600253E RID: 9534 RVA: 0x00087514 File Offset: 0x00085714
		// (set) Token: 0x0600253F RID: 9535 RVA: 0x0001C9F6 File Offset: 0x0001ABF6
		public unsafe bool onElevator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_onElevator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_onElevator)) = value;
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x0008753C File Offset: 0x0008573C
		// (set) Token: 0x06002541 RID: 9537 RVA: 0x0001CA11 File Offset: 0x0001AC11
		public unsafe float speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_speed)) = value;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06002542 RID: 9538 RVA: 0x00087564 File Offset: 0x00085764
		// (set) Token: 0x06002543 RID: 9539 RVA: 0x0001CA2C File Offset: 0x0001AC2C
		public unsafe float mouseSens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_mouseSens);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_mouseSens)) = value;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06002544 RID: 9540 RVA: 0x0008758C File Offset: 0x0008578C
		// (set) Token: 0x06002545 RID: 9541 RVA: 0x0001CA47 File Offset: 0x0001AC47
		public unsafe AudioClip PCaught
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_PCaught);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_PCaught), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x000875BC File Offset: 0x000857BC
		// (set) Token: 0x06002547 RID: 9543 RVA: 0x0001CA66 File Offset: 0x0001AC66
		public unsafe AudioClip playerHit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerHit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerHit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x000875EC File Offset: 0x000857EC
		// (set) Token: 0x06002549 RID: 9545 RVA: 0x0001CA85 File Offset: 0x0001AC85
		public unsafe bool resetSwipeToZero
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_resetSwipeToZero);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_resetSwipeToZero)) = value;
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x00087614 File Offset: 0x00085814
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x0001CAA0 File Offset: 0x0001ACA0
		public unsafe GameObject landHardSound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_landHardSound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_landHardSound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x00087644 File Offset: 0x00085844
		// (set) Token: 0x0600254D RID: 9549 RVA: 0x0001CABF File Offset: 0x0001ACBF
		public unsafe bool fallTwoTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallTwoTimes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallTwoTimes)) = value;
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x0600254E RID: 9550 RVA: 0x0008766C File Offset: 0x0008586C
		// (set) Token: 0x0600254F RID: 9551 RVA: 0x0001CADA File Offset: 0x0001ACDA
		public unsafe bool day2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_day2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_day2)) = value;
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x00087694 File Offset: 0x00085894
		// (set) Token: 0x06002551 RID: 9553 RVA: 0x0001CAF5 File Offset: 0x0001ACF5
		public unsafe bool day3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_day3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_day3)) = value;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x000876BC File Offset: 0x000858BC
		// (set) Token: 0x06002553 RID: 9555 RVA: 0x0001CB10 File Offset: 0x0001AD10
		public unsafe GameObject GrannyHuntMusicHolderNightmare
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06002554 RID: 9556 RVA: 0x000876EC File Offset: 0x000858EC
		// (set) Token: 0x06002555 RID: 9557 RVA: 0x0001CB2F File Offset: 0x0001AD2F
		public unsafe GameObject GrannyHuntMusicHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_GrannyHuntMusicHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_GrannyHuntMusicHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x0008771C File Offset: 0x0008591C
		// (set) Token: 0x06002557 RID: 9559 RVA: 0x0001CB4E File Offset: 0x0001AD4E
		public unsafe bool playerInFreezetrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerInFreezetrap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_playerInFreezetrap)) = value;
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x00087744 File Offset: 0x00085944
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x0001CB69 File Offset: 0x0001AD69
		public unsafe float fallDead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallDead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen.NativeFieldInfoPtr_fallDead)) = value;
			}
		}

		// Token: 0x040013D6 RID: 5078
		private static readonly IntPtr NativeFieldInfoPtr_layerMask;

		// Token: 0x040013D7 RID: 5079
		private static readonly IntPtr NativeFieldInfoPtr_gameController;

		// Token: 0x040013D8 RID: 5080
		private static readonly IntPtr NativeFieldInfoPtr_m_IsWalking;

		// Token: 0x040013D9 RID: 5081
		private static readonly IntPtr NativeFieldInfoPtr_m_WalkSpeed;

		// Token: 0x040013DA RID: 5082
		private static readonly IntPtr NativeFieldInfoPtr_m_RunSpeed;

		// Token: 0x040013DB RID: 5083
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseLook;

		// Token: 0x040013DC RID: 5084
		private static readonly IntPtr NativeFieldInfoPtr_m_HeadBob;

		// Token: 0x040013DD RID: 5085
		private static readonly IntPtr NativeFieldInfoPtr_m_JumpBob;

		// Token: 0x040013DE RID: 5086
		private static readonly IntPtr NativeFieldInfoPtr_m_RunstepLenghten;

		// Token: 0x040013DF RID: 5087
		private static readonly IntPtr NativeFieldInfoPtr_m_StepInterval;

		// Token: 0x040013E0 RID: 5088
		private static readonly IntPtr NativeFieldInfoPtr_m_UseFovKick;

		// Token: 0x040013E1 RID: 5089
		private static readonly IntPtr NativeFieldInfoPtr_m_FovKick;

		// Token: 0x040013E2 RID: 5090
		private static readonly IntPtr NativeFieldInfoPtr_m_GravityMultiplier;

		// Token: 0x040013E3 RID: 5091
		private static readonly IntPtr NativeFieldInfoPtr_m_StickToGroundForce;

		// Token: 0x040013E4 RID: 5092
		private static readonly IntPtr NativeFieldInfoPtr_m_UseHeadBob;

		// Token: 0x040013E5 RID: 5093
		private static readonly IntPtr NativeFieldInfoPtr_m_OriginalCameraPosition;

		// Token: 0x040013E6 RID: 5094
		private static readonly IntPtr NativeFieldInfoPtr_m_CollisionFlags;

		// Token: 0x040013E7 RID: 5095
		private static readonly IntPtr NativeFieldInfoPtr_m_Camera;

		// Token: 0x040013E8 RID: 5096
		private static readonly IntPtr NativeFieldInfoPtr_m_Input;

		// Token: 0x040013E9 RID: 5097
		private static readonly IntPtr NativeFieldInfoPtr_cameraPivot;

		// Token: 0x040013EA RID: 5098
		private static readonly IntPtr NativeFieldInfoPtr_m_StepCycle;

		// Token: 0x040013EB RID: 5099
		private static readonly IntPtr NativeFieldInfoPtr_m_NextStep;

		// Token: 0x040013EC RID: 5100
		private static readonly IntPtr NativeFieldInfoPtr_m_AudioSource;

		// Token: 0x040013ED RID: 5101
		private static readonly IntPtr NativeFieldInfoPtr_gravity;

		// Token: 0x040013EE RID: 5102
		private static readonly IntPtr NativeFieldInfoPtr_inAirMultiplier;

		// Token: 0x040013EF RID: 5103
		private static readonly IntPtr NativeFieldInfoPtr_rotationSpeed;

		// Token: 0x040013F0 RID: 5104
		private static readonly IntPtr NativeFieldInfoPtr_thisTransform;

		// Token: 0x040013F1 RID: 5105
		private static readonly IntPtr NativeFieldInfoPtr_m_MoveDir;

		// Token: 0x040013F2 RID: 5106
		private static readonly IntPtr NativeFieldInfoPtr_m_Jumping;

		// Token: 0x040013F3 RID: 5107
		private static readonly IntPtr NativeFieldInfoPtr_character;

		// Token: 0x040013F4 RID: 5108
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviouslyGrounded;

		// Token: 0x040013F5 RID: 5109
		private static readonly IntPtr NativeFieldInfoPtr_velocity;

		// Token: 0x040013F6 RID: 5110
		private static readonly IntPtr NativeFieldInfoPtr_playerRagdoll;

		// Token: 0x040013F7 RID: 5111
		private static readonly IntPtr NativeFieldInfoPtr_playerRagdollSP;

		// Token: 0x040013F8 RID: 5112
		private static readonly IntPtr NativeFieldInfoPtr_ragdollIsHere;

		// Token: 0x040013F9 RID: 5113
		private static readonly IntPtr NativeFieldInfoPtr_playerHurt;

		// Token: 0x040013FA RID: 5114
		private static readonly IntPtr NativeFieldInfoPtr_footstepScriptHolder;

		// Token: 0x040013FB RID: 5115
		private static readonly IntPtr NativeFieldInfoPtr_headBobAnimHolder;

		// Token: 0x040013FC RID: 5116
		private static readonly IntPtr NativeFieldInfoPtr_mainCam;

		// Token: 0x040013FD RID: 5117
		private static readonly IntPtr NativeFieldInfoPtr_playerCaught;

		// Token: 0x040013FE RID: 5118
		private static readonly IntPtr NativeFieldInfoPtr_playerRestart;

		// Token: 0x040013FF RID: 5119
		private static readonly IntPtr NativeFieldInfoPtr_playerCrouch;

		// Token: 0x04001400 RID: 5120
		private static readonly IntPtr NativeFieldInfoPtr_PlayerIsGrounded;

		// Token: 0x04001401 RID: 5121
		private static readonly IntPtr NativeFieldInfoPtr_PlayerIsFalling;

		// Token: 0x04001402 RID: 5122
		private static readonly IntPtr NativeFieldInfoPtr_fallTimerStarted;

		// Token: 0x04001403 RID: 5123
		private static readonly IntPtr NativeFieldInfoPtr_playerLandHard;

		// Token: 0x04001404 RID: 5124
		private static readonly IntPtr NativeFieldInfoPtr_NotStand;

		// Token: 0x04001405 RID: 5125
		private static readonly IntPtr NativeFieldInfoPtr_walkingWater;

		// Token: 0x04001406 RID: 5126
		private static readonly IntPtr NativeFieldInfoPtr_haveSplashed;

		// Token: 0x04001407 RID: 5127
		private static readonly IntPtr NativeFieldInfoPtr_landSoundPlayed;

		// Token: 0x04001408 RID: 5128
		private static readonly IntPtr NativeFieldInfoPtr_timeInAir;

		// Token: 0x04001409 RID: 5129
		private static readonly IntPtr NativeFieldInfoPtr_fallHurtBad;

		// Token: 0x0400140A RID: 5130
		private static readonly IntPtr NativeFieldInfoPtr_hitRoofDistance;

		// Token: 0x0400140B RID: 5131
		private static readonly IntPtr NativeFieldInfoPtr_menuEnabled;

		// Token: 0x0400140C RID: 5132
		private static readonly IntPtr NativeFieldInfoPtr_soundHolder;

		// Token: 0x0400140D RID: 5133
		private static readonly IntPtr NativeFieldInfoPtr_FallsoundHolder;

		// Token: 0x0400140E RID: 5134
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x0400140F RID: 5135
		private static readonly IntPtr NativeFieldInfoPtr_checkGround;

		// Token: 0x04001410 RID: 5136
		private static readonly IntPtr NativeFieldInfoPtr_crouchButtonScript;

		// Token: 0x04001411 RID: 5137
		private static readonly IntPtr NativeFieldInfoPtr_playerLandAnim;

		// Token: 0x04001412 RID: 5138
		private static readonly IntPtr NativeFieldInfoPtr_granny;

		// Token: 0x04001413 RID: 5139
		private static readonly IntPtr NativeFieldInfoPtr_momSpider;

		// Token: 0x04001414 RID: 5140
		private static readonly IntPtr NativeFieldInfoPtr_inGameOptionMenu;

		// Token: 0x04001415 RID: 5141
		private static readonly IntPtr NativeFieldInfoPtr_startingPitch;

		// Token: 0x04001416 RID: 5142
		private static readonly IntPtr NativeFieldInfoPtr_audio;

		// Token: 0x04001417 RID: 5143
		private static readonly IntPtr NativeFieldInfoPtr_tempGravity;

		// Token: 0x04001418 RID: 5144
		private static readonly IntPtr NativeFieldInfoPtr_playerEscape;

		// Token: 0x04001419 RID: 5145
		private static readonly IntPtr NativeFieldInfoPtr_playerMoving;

		// Token: 0x0400141A RID: 5146
		private static readonly IntPtr NativeFieldInfoPtr_onElevator;

		// Token: 0x0400141B RID: 5147
		private static readonly IntPtr NativeFieldInfoPtr_speed;

		// Token: 0x0400141C RID: 5148
		private static readonly IntPtr NativeFieldInfoPtr_mouseSens;

		// Token: 0x0400141D RID: 5149
		private static readonly IntPtr NativeFieldInfoPtr_PCaught;

		// Token: 0x0400141E RID: 5150
		private static readonly IntPtr NativeFieldInfoPtr_playerHit;

		// Token: 0x0400141F RID: 5151
		private static readonly IntPtr NativeFieldInfoPtr_resetSwipeToZero;

		// Token: 0x04001420 RID: 5152
		private static readonly IntPtr NativeFieldInfoPtr_landHardSound;

		// Token: 0x04001421 RID: 5153
		private static readonly IntPtr NativeFieldInfoPtr_fallTwoTimes;

		// Token: 0x04001422 RID: 5154
		private static readonly IntPtr NativeFieldInfoPtr_day2;

		// Token: 0x04001423 RID: 5155
		private static readonly IntPtr NativeFieldInfoPtr_day3;

		// Token: 0x04001424 RID: 5156
		private static readonly IntPtr NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare;

		// Token: 0x04001425 RID: 5157
		private static readonly IntPtr NativeFieldInfoPtr_GrannyHuntMusicHolder;

		// Token: 0x04001426 RID: 5158
		private static readonly IntPtr NativeFieldInfoPtr_playerInFreezetrap;

		// Token: 0x04001427 RID: 5159
		private static readonly IntPtr NativeFieldInfoPtr_fallDead;

		// Token: 0x04001428 RID: 5160
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x04001429 RID: 5161
		private static readonly IntPtr NativeMethodInfoPtr_OnEndGame_Public_Virtual_New_Void_0;

		// Token: 0x0400142A RID: 5162
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400142B RID: 5163
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x0400142C RID: 5164
		private static readonly IntPtr NativeMethodInfoPtr_ProgressStepCycle_Private_Void_Single_0;

		// Token: 0x0400142D RID: 5165
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraPosition_Private_Void_Single_0;

		// Token: 0x0400142E RID: 5166
		private static readonly IntPtr NativeMethodInfoPtr_GetInput_Private_Void_byref_Single_0;

		// Token: 0x0400142F RID: 5167
		private static readonly IntPtr NativeMethodInfoPtr_RotateView_Public_Void_0;

		// Token: 0x04001430 RID: 5168
		private static readonly IntPtr NativeMethodInfoPtr_playerFalling_Public_Virtual_New_IEnumerator_0;

		// Token: 0x04001431 RID: 5169
		private static readonly IntPtr NativeMethodInfoPtr_afterPlayerFallHurt_Public_Virtual_New_IEnumerator_0;

		// Token: 0x04001432 RID: 5170
		private static readonly IntPtr NativeMethodInfoPtr_PlayerLandBad_Public_Void_0;

		// Token: 0x04001433 RID: 5171
		private static readonly IntPtr NativeMethodInfoPtr_PlayerGetsCaught_Public_Void_0;

		// Token: 0x04001434 RID: 5172
		private static readonly IntPtr NativeMethodInfoPtr_PlayerGetsCaughtSpider_Public_Void_0;

		// Token: 0x04001435 RID: 5173
		private static readonly IntPtr NativeMethodInfoPtr_resetPlayerMovement_Public_Void_0;

		// Token: 0x04001436 RID: 5174
		private static readonly IntPtr NativeMethodInfoPtr_resetMouse_Public_Void_0;

		// Token: 0x04001437 RID: 5175
		private static readonly IntPtr NativeMethodInfoPtr_disableMouse_Public_Void_0;

		// Token: 0x04001438 RID: 5176
		private static readonly IntPtr NativeMethodInfoPtr_enableMouse_Public_Void_0;

		// Token: 0x04001439 RID: 5177
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200032A RID: 810
		[ObfuscatedName("UnityStandardAssets.Characters.FirstPerson.FirstPersonController_Egen+<playerFalling>d__90")]
		public sealed class _playerFalling_d__90 : global::Il2CppSystem.Object
		{
			// Token: 0x06003E12 RID: 15890 RVA: 0x000E070C File Offset: 0x000DE90C
			// Note: this type is marked as 'beforefieldinit'.
			static _playerFalling_d__90()
			{
				Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "<playerFalling>d__90");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr);
				FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, "<>1__state");
				FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, "<>2__current");
				FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, "<>4__this");
				FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, 100666039);
				FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, 100666040);
				FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, 100666041);
				FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, 100666042);
				FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, 100666043);
				FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr, 100666044);
			}

			// Token: 0x06003E13 RID: 15891 RVA: 0x000E07EC File Offset: 0x000DE9EC
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 3981, RefRangeEnd = 3992, XrefRangeStart = 3981, XrefRangeEnd = 3992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _playerFalling_d__90(int <>1__state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FirstPersonController_Egen._playerFalling_d__90>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06003E14 RID: 15892 RVA: 0x000E0834 File Offset: 0x000DEA34
			[CallerCount(2694)]
			[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003E15 RID: 15893 RVA: 0x000E0868 File Offset: 0x000DEA68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48152, XrefRangeEnd = 48156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170015D1 RID: 5585
			// (get) Token: 0x06003E16 RID: 15894 RVA: 0x000E08A4 File Offset: 0x000DEAA4
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06003E17 RID: 15895 RVA: 0x000E08E4 File Offset: 0x000DEAE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48156, XrefRangeEnd = 48162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170015D2 RID: 5586
			// (get) Token: 0x06003E18 RID: 15896 RVA: 0x000E0918 File Offset: 0x000DEB18
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._playerFalling_d__90.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06003E19 RID: 15897 RVA: 0x000267C5 File Offset: 0x000249C5
			public _playerFalling_d__90(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170015CE RID: 5582
			// (get) Token: 0x06003E1A RID: 15898 RVA: 0x000E0958 File Offset: 0x000DEB58
			// (set) Token: 0x06003E1B RID: 15899 RVA: 0x000267CE File Offset: 0x000249CE
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170015CF RID: 5583
			// (get) Token: 0x06003E1C RID: 15900 RVA: 0x000E0980 File Offset: 0x000DEB80
			// (set) Token: 0x06003E1D RID: 15901 RVA: 0x000267E9 File Offset: 0x000249E9
			public unsafe global::Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170015D0 RID: 5584
			// (get) Token: 0x06003E1E RID: 15902 RVA: 0x000E09B0 File Offset: 0x000DEBB0
			// (set) Token: 0x06003E1F RID: 15903 RVA: 0x00026808 File Offset: 0x00024A08
			public unsafe FirstPersonController_Egen __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FirstPersonController_Egen>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._playerFalling_d__90.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002504 RID: 9476
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04002505 RID: 9477
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04002506 RID: 9478
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04002507 RID: 9479
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04002508 RID: 9480
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002509 RID: 9481
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400250A RID: 9482
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400250B RID: 9483
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400250C RID: 9484
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200032B RID: 811
		[ObfuscatedName("UnityStandardAssets.Characters.FirstPerson.FirstPersonController_Egen+<afterPlayerFallHurt>d__91")]
		public sealed class _afterPlayerFallHurt_d__91 : global::Il2CppSystem.Object
		{
			// Token: 0x06003E20 RID: 15904 RVA: 0x000E09E0 File Offset: 0x000DEBE0
			// Note: this type is marked as 'beforefieldinit'.
			static _afterPlayerFallHurt_d__91()
			{
				Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FirstPersonController_Egen>.NativeClassPtr, "<afterPlayerFallHurt>d__91");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr);
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, "<>1__state");
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, "<>2__current");
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, "<>4__this");
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, 100666045);
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, 100666046);
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, 100666047);
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, 100666048);
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, 100666049);
				FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr, 100666050);
			}

			// Token: 0x06003E21 RID: 15905 RVA: 0x000E0AC0 File Offset: 0x000DECC0
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 3981, RefRangeEnd = 3992, XrefRangeStart = 3981, XrefRangeEnd = 3992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _afterPlayerFallHurt_d__91(int <>1__state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FirstPersonController_Egen._afterPlayerFallHurt_d__91>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06003E22 RID: 15906 RVA: 0x000E0B08 File Offset: 0x000DED08
			[CallerCount(2694)]
			[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003E23 RID: 15907 RVA: 0x000E0B3C File Offset: 0x000DED3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48162, XrefRangeEnd = 48169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170015D6 RID: 5590
			// (get) Token: 0x06003E24 RID: 15908 RVA: 0x000E0B78 File Offset: 0x000DED78
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06003E25 RID: 15909 RVA: 0x000E0BB8 File Offset: 0x000DEDB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 48169, XrefRangeEnd = 48175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170015D7 RID: 5591
			// (get) Token: 0x06003E26 RID: 15910 RVA: 0x000E0BEC File Offset: 0x000DEDEC
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06003E27 RID: 15911 RVA: 0x00026827 File Offset: 0x00024A27
			public _afterPlayerFallHurt_d__91(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170015D3 RID: 5587
			// (get) Token: 0x06003E28 RID: 15912 RVA: 0x000E0C2C File Offset: 0x000DEE2C
			// (set) Token: 0x06003E29 RID: 15913 RVA: 0x00026830 File Offset: 0x00024A30
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170015D4 RID: 5588
			// (get) Token: 0x06003E2A RID: 15914 RVA: 0x000E0C54 File Offset: 0x000DEE54
			// (set) Token: 0x06003E2B RID: 15915 RVA: 0x0002684B File Offset: 0x00024A4B
			public unsafe global::Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170015D5 RID: 5589
			// (get) Token: 0x06003E2C RID: 15916 RVA: 0x000E0C84 File Offset: 0x000DEE84
			// (set) Token: 0x06003E2D RID: 15917 RVA: 0x0002686A File Offset: 0x00024A6A
			public unsafe FirstPersonController_Egen __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FirstPersonController_Egen>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FirstPersonController_Egen._afterPlayerFallHurt_d__91.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400250D RID: 9485
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400250E RID: 9486
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400250F RID: 9487
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04002510 RID: 9488
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04002511 RID: 9489
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002512 RID: 9490
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04002513 RID: 9491
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04002514 RID: 9492
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002515 RID: 9493
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
