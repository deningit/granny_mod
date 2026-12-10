using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class EnemyEye : MonoBehaviour
	{
		// Token: 0x060005B9 RID: 1465 RVA: 0x0003756C File Offset: 0x0003576C
		// Note: this type is marked as 'beforefieldinit'.
		static EnemyEye()
		{
			Il2CppClassPointerStore<EnemyEye>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "EnemyEye");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr);
			EnemyEye.NativeFieldInfoPtr_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "layerMask");
			EnemyEye.NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "myTransform");
			EnemyEye.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "target");
			EnemyEye.NativeFieldInfoPtr_cam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "cam");
			EnemyEye.NativeFieldInfoPtr_granny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "granny");
			EnemyEye.NativeFieldInfoPtr_seeRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "seeRange");
			EnemyEye.NativeFieldInfoPtr_playerCrouch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "playerCrouch");
			EnemyEye.NativeFieldInfoPtr_seePlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "seePlayer");
			EnemyEye.NativeFieldInfoPtr_targetR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "targetR");
			EnemyEye.NativeFieldInfoPtr_seePlayerR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "seePlayerR");
			EnemyEye.NativeFieldInfoPtr_targetL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "targetL");
			EnemyEye.NativeFieldInfoPtr_seePlayerL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "seePlayerL");
			EnemyEye.NativeFieldInfoPtr_SeeAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, "SeeAngle");
			EnemyEye.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, 100663727);
			EnemyEye.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, 100663728);
			EnemyEye.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr, 100663729);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x000376DC File Offset: 0x000358DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27004, XrefRangeEnd = 27009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyEye.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00037718 File Offset: 0x00035918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27009, XrefRangeEnd = 27114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyEye.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00037754 File Offset: 0x00035954
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 148, RefRangeEnd = 161, XrefRangeStart = 148, XrefRangeEnd = 161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnemyEye()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnemyEye>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyEye.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00005E08 File Offset: 0x00004008
		public EnemyEye(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00037790 File Offset: 0x00035990
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x00005E11 File Offset: 0x00004011
		public unsafe LayerMask layerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_layerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_layerMask)) = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x000377B8 File Offset: 0x000359B8
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00005E2C File Offset: 0x0000402C
		public unsafe Transform myTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_myTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_myTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x000377E8 File Offset: 0x000359E8
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x00005E4B File Offset: 0x0000404B
		public unsafe Transform target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00037818 File Offset: 0x00035A18
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00005E6A File Offset: 0x0000406A
		public unsafe Camera cam
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_cam);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_cam), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00037848 File Offset: 0x00035A48
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00005E89 File Offset: 0x00004089
		public unsafe GameObject granny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_granny);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_granny), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00037878 File Offset: 0x00035A78
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00005EA8 File Offset: 0x000040A8
		public unsafe float seeRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seeRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seeRange)) = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x000378A0 File Offset: 0x00035AA0
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x00005EC3 File Offset: 0x000040C3
		public unsafe GameObject playerCrouch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_playerCrouch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_playerCrouch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000378D0 File Offset: 0x00035AD0
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x00005EE2 File Offset: 0x000040E2
		public unsafe bool seePlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seePlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seePlayer)) = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000378F8 File Offset: 0x00035AF8
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x00005EFD File Offset: 0x000040FD
		public unsafe Transform targetR
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_targetR);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_targetR), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00037928 File Offset: 0x00035B28
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x00005F1C File Offset: 0x0000411C
		public unsafe bool seePlayerR
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seePlayerR);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seePlayerR)) = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00037950 File Offset: 0x00035B50
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x00005F37 File Offset: 0x00004137
		public unsafe Transform targetL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_targetL);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_targetL), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x00037980 File Offset: 0x00035B80
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x00005F56 File Offset: 0x00004156
		public unsafe bool seePlayerL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seePlayerL);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_seePlayerL)) = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000379A8 File Offset: 0x00035BA8
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x00005F71 File Offset: 0x00004171
		public unsafe float SeeAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_SeeAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyEye.NativeFieldInfoPtr_SeeAngle)) = value;
			}
		}

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr_layerMask;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr_myTransform;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr_target;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_cam;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr_granny;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeFieldInfoPtr_seeRange;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeFieldInfoPtr_playerCrouch;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeFieldInfoPtr_seePlayer;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeFieldInfoPtr_targetR;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeFieldInfoPtr_seePlayerR;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_targetL;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeFieldInfoPtr_seePlayerL;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeFieldInfoPtr_SeeAngle;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
