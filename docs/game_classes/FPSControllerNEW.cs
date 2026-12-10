using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class FPSControllerNEW : MonoBehaviour
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x0003FCF8 File Offset: 0x0003DEF8
		// Note: this type is marked as 'beforefieldinit'.
		static FPSControllerNEW()
		{
			Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FPSControllerNEW");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr);
			FPSControllerNEW.NativeFieldInfoPtr_moveTouchPad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "moveTouchPad");
			FPSControllerNEW.NativeFieldInfoPtr_rotateTouchPad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "rotateTouchPad");
			FPSControllerNEW.NativeFieldInfoPtr_cameraPivot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "cameraPivot");
			FPSControllerNEW.NativeFieldInfoPtr_forwardSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "forwardSpeed");
			FPSControllerNEW.NativeFieldInfoPtr_backwardSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "backwardSpeed");
			FPSControllerNEW.NativeFieldInfoPtr_sidestepSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "sidestepSpeed");
			FPSControllerNEW.NativeFieldInfoPtr_jumpSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "jumpSpeed");
			FPSControllerNEW.NativeFieldInfoPtr_inAirMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "inAirMultiplier");
			FPSControllerNEW.NativeFieldInfoPtr_rotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "rotationSpeed");
			FPSControllerNEW.NativeFieldInfoPtr_tiltPositiveYAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "tiltPositiveYAxis");
			FPSControllerNEW.NativeFieldInfoPtr_tiltNegativeYAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "tiltNegativeYAxis");
			FPSControllerNEW.NativeFieldInfoPtr_tiltXAxisMinimum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "tiltXAxisMinimum");
			FPSControllerNEW.NativeFieldInfoPtr_thisTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "thisTransform");
			FPSControllerNEW.NativeFieldInfoPtr_character = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "character");
			FPSControllerNEW.NativeFieldInfoPtr_cameraVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "cameraVelocity");
			FPSControllerNEW.NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "velocity");
			FPSControllerNEW.NativeFieldInfoPtr_canJump = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "canJump");
			FPSControllerNEW.NativeFieldInfoPtr_rotateControll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "rotateControll");
			FPSControllerNEW.NativeFieldInfoPtr_footstepScriptHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "footstepScriptHolder");
			FPSControllerNEW.NativeFieldInfoPtr_headBobAnimHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "headBobAnimHolder");
			FPSControllerNEW.NativeFieldInfoPtr_day2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "day2");
			FPSControllerNEW.NativeFieldInfoPtr_day3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "day3");
			FPSControllerNEW.NativeFieldInfoPtr_playerCrouch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "playerCrouch");
			FPSControllerNEW.NativeFieldInfoPtr_PlayerIsGrounded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "PlayerIsGrounded");
			FPSControllerNEW.NativeFieldInfoPtr_fallTimerStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "fallTimerStarted");
			FPSControllerNEW.NativeFieldInfoPtr_timeInAir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "timeInAir");
			FPSControllerNEW.NativeFieldInfoPtr_soundHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "soundHolder");
			FPSControllerNEW.NativeFieldInfoPtr_FallsoundHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "FallsoundHolder");
			FPSControllerNEW.NativeFieldInfoPtr_granny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "granny");
			FPSControllerNEW.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "Player");
			FPSControllerNEW.NativeFieldInfoPtr_checkGround = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "checkGround");
			FPSControllerNEW.NativeFieldInfoPtr_startingPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, "startingPitch");
			FPSControllerNEW.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, 100663958);
			FPSControllerNEW.NativeMethodInfoPtr_OnEndGame_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, 100663959);
			FPSControllerNEW.NativeMethodInfoPtr_FixedUpdate_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, 100663960);
			FPSControllerNEW.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr, 100663961);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0003FFF8 File Offset: 0x0003E1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29375, XrefRangeEnd = 29408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FPSControllerNEW.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00040034 File Offset: 0x0003E234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29408, XrefRangeEnd = 29414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEndGame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FPSControllerNEW.NativeMethodInfoPtr_OnEndGame_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00040070 File Offset: 0x0003E270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29414, XrefRangeEnd = 29624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FPSControllerNEW.NativeMethodInfoPtr_FixedUpdate_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000400AC File Offset: 0x0003E2AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29624, XrefRangeEnd = 29625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FPSControllerNEW()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FPSControllerNEW>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FPSControllerNEW.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0000810B File Offset: 0x0000630B
		public FPSControllerNEW(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x000400E8 File Offset: 0x0003E2E8
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x00008114 File Offset: 0x00006314
		public unsafe Joystick moveTouchPad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_moveTouchPad);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Joystick>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_moveTouchPad), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00040118 File Offset: 0x0003E318
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x00008133 File Offset: 0x00006333
		public unsafe Joystick rotateTouchPad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_rotateTouchPad);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Joystick>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_rotateTouchPad), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x00040148 File Offset: 0x0003E348
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x00008152 File Offset: 0x00006352
		public unsafe Transform cameraPivot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_cameraPivot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_cameraPivot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00040178 File Offset: 0x0003E378
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x00008171 File Offset: 0x00006371
		public unsafe float forwardSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_forwardSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_forwardSpeed)) = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x000401A0 File Offset: 0x0003E3A0
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0000818C File Offset: 0x0000638C
		public unsafe float backwardSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_backwardSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_backwardSpeed)) = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x000401C8 File Offset: 0x0003E3C8
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x000081A7 File Offset: 0x000063A7
		public unsafe float sidestepSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_sidestepSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_sidestepSpeed)) = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x000401F0 File Offset: 0x0003E3F0
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x000081C2 File Offset: 0x000063C2
		public unsafe float jumpSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_jumpSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_jumpSpeed)) = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x00040218 File Offset: 0x0003E418
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x000081DD File Offset: 0x000063DD
		public unsafe float inAirMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_inAirMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_inAirMultiplier)) = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00040240 File Offset: 0x0003E440
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x000081F8 File Offset: 0x000063F8
		public unsafe Vector2 rotationSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_rotationSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_rotationSpeed)) = value;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00040268 File Offset: 0x0003E468
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x00008213 File Offset: 0x00006413
		public unsafe float tiltPositiveYAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_tiltPositiveYAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_tiltPositiveYAxis)) = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00040290 File Offset: 0x0003E490
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0000822E File Offset: 0x0000642E
		public unsafe float tiltNegativeYAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_tiltNegativeYAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_tiltNegativeYAxis)) = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x000402B8 File Offset: 0x0003E4B8
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x00008249 File Offset: 0x00006449
		public unsafe float tiltXAxisMinimum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_tiltXAxisMinimum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_tiltXAxisMinimum)) = value;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x000402E0 File Offset: 0x0003E4E0
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x00008264 File Offset: 0x00006464
		public unsafe Transform thisTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_thisTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_thisTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x00040310 File Offset: 0x0003E510
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x00008283 File Offset: 0x00006483
		public unsafe CharacterController character
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_character);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CharacterController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_character), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x00040340 File Offset: 0x0003E540
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x000082A2 File Offset: 0x000064A2
		public unsafe Vector3 cameraVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_cameraVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_cameraVelocity)) = value;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x00040368 File Offset: 0x0003E568
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x000082BD File Offset: 0x000064BD
		public unsafe Vector3 velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_velocity)) = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x00040390 File Offset: 0x0003E590
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x000082D8 File Offset: 0x000064D8
		public unsafe bool canJump
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_canJump);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_canJump)) = value;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x000403B8 File Offset: 0x0003E5B8
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x000082F3 File Offset: 0x000064F3
		public unsafe GameObject rotateControll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_rotateControll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_rotateControll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x000403E8 File Offset: 0x0003E5E8
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x00008312 File Offset: 0x00006512
		public unsafe GameObject footstepScriptHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_footstepScriptHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_footstepScriptHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00040418 File Offset: 0x0003E618
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x00008331 File Offset: 0x00006531
		public unsafe GameObject headBobAnimHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_headBobAnimHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_headBobAnimHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00040448 File Offset: 0x0003E648
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x00008350 File Offset: 0x00006550
		public unsafe bool day2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_day2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_day2)) = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x00040470 File Offset: 0x0003E670
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0000836B File Offset: 0x0000656B
		public unsafe bool day3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_day3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_day3)) = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00040498 File Offset: 0x0003E698
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x00008386 File Offset: 0x00006586
		public unsafe bool playerCrouch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_playerCrouch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_playerCrouch)) = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x000404C0 File Offset: 0x0003E6C0
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x000083A1 File Offset: 0x000065A1
		public unsafe bool PlayerIsGrounded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_PlayerIsGrounded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_PlayerIsGrounded)) = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x000404E8 File Offset: 0x0003E6E8
		// (set) Token: 0x0600092F RID: 2351 RVA: 0x000083BC File Offset: 0x000065BC
		public unsafe bool fallTimerStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_fallTimerStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_fallTimerStarted)) = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00040510 File Offset: 0x0003E710
		// (set) Token: 0x06000931 RID: 2353 RVA: 0x000083D7 File Offset: 0x000065D7
		public unsafe float timeInAir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_timeInAir);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_timeInAir)) = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00040538 File Offset: 0x0003E738
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x000083F2 File Offset: 0x000065F2
		public unsafe GameObject soundHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_soundHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_soundHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x00040568 File Offset: 0x0003E768
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x00008411 File Offset: 0x00006611
		public unsafe GameObject FallsoundHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_FallsoundHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_FallsoundHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00040598 File Offset: 0x0003E798
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x00008430 File Offset: 0x00006630
		public unsafe GameObject granny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_granny);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_granny), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x000405C8 File Offset: 0x0003E7C8
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x0000844F File Offset: 0x0000664F
		public unsafe GameObject Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x000405F8 File Offset: 0x0003E7F8
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x0000846E File Offset: 0x0000666E
		public unsafe GameObject checkGround
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_checkGround);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_checkGround), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00040628 File Offset: 0x0003E828
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x0000848D File Offset: 0x0000668D
		public unsafe int startingPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_startingPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FPSControllerNEW.NativeFieldInfoPtr_startingPitch)) = value;
			}
		}

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_moveTouchPad;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeFieldInfoPtr_rotateTouchPad;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeFieldInfoPtr_cameraPivot;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeFieldInfoPtr_forwardSpeed;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeFieldInfoPtr_backwardSpeed;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeFieldInfoPtr_sidestepSpeed;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeFieldInfoPtr_jumpSpeed;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeFieldInfoPtr_inAirMultiplier;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeFieldInfoPtr_rotationSpeed;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeFieldInfoPtr_tiltPositiveYAxis;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeFieldInfoPtr_tiltNegativeYAxis;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeFieldInfoPtr_tiltXAxisMinimum;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeFieldInfoPtr_thisTransform;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeFieldInfoPtr_character;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeFieldInfoPtr_cameraVelocity;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeFieldInfoPtr_velocity;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeFieldInfoPtr_canJump;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr_rotateControll;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeFieldInfoPtr_footstepScriptHolder;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeFieldInfoPtr_headBobAnimHolder;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeFieldInfoPtr_day2;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr_day3;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeFieldInfoPtr_playerCrouch;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeFieldInfoPtr_PlayerIsGrounded;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeFieldInfoPtr_fallTimerStarted;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeFieldInfoPtr_timeInAir;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeFieldInfoPtr_soundHolder;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeFieldInfoPtr_FallsoundHolder;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeFieldInfoPtr_granny;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeFieldInfoPtr_checkGround;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeFieldInfoPtr_startingPitch;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_OnEndGame_Public_Virtual_New_Void_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Public_Virtual_New_Void_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
