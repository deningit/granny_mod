using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public class GrannyHear : MonoBehaviour
	{
		// Token: 0x0600063D RID: 1597 RVA: 0x00038A34 File Offset: 0x00036C34
		// Note: this type is marked as 'beforefieldinit'.
		static GrannyHear()
		{
			Il2CppClassPointerStore<GrannyHear>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GrannyHear");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr);
			GrannyHear.NativeFieldInfoPtr_Granny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr, "Granny");
			GrannyHear.NativeFieldInfoPtr_spawnObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr, "spawnObject");
			GrannyHear.NativeFieldInfoPtr_PlayerLjud = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr, "PlayerLjud");
			GrannyHear.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr, 100663765);
			GrannyHear.NativeMethodInfoPtr_OnTriggerEnter_Public_Virtual_New_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr, 100663766);
			GrannyHear.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr, 100663767);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00038ADC File Offset: 0x00036CDC
		[CallerCount(2694)]
		[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GrannyHear.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00038B18 File Offset: 0x00036D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27389, XrefRangeEnd = 27443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GrannyHear.NativeMethodInfoPtr_OnTriggerEnter_Public_Virtual_New_Void_Collider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00038B68 File Offset: 0x00036D68
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 148, RefRangeEnd = 161, XrefRangeStart = 148, XrefRangeEnd = 161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GrannyHear()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GrannyHear>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GrannyHear.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0000641C File Offset: 0x0000461C
		public GrannyHear(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00038BA4 File Offset: 0x00036DA4
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00006425 File Offset: 0x00004625
		public unsafe GameObject Granny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannyHear.NativeFieldInfoPtr_Granny);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannyHear.NativeFieldInfoPtr_Granny), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00038BD4 File Offset: 0x00036DD4
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00006444 File Offset: 0x00004644
		public unsafe Transform spawnObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannyHear.NativeFieldInfoPtr_spawnObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannyHear.NativeFieldInfoPtr_spawnObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00038C04 File Offset: 0x00036E04
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00006463 File Offset: 0x00004663
		public unsafe AudioClip PlayerLjud
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannyHear.NativeFieldInfoPtr_PlayerLjud);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannyHear.NativeFieldInfoPtr_PlayerLjud), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeFieldInfoPtr_Granny;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeFieldInfoPtr_spawnObject;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeFieldInfoPtr_PlayerLjud;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Virtual_New_Void_Collider_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
