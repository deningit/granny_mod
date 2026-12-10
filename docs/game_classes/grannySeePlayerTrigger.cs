using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class grannySeePlayerTrigger : MonoBehaviour
	{
		// Token: 0x06000672 RID: 1650 RVA: 0x00039278 File Offset: 0x00037478
		// Note: this type is marked as 'beforefieldinit'.
		static grannySeePlayerTrigger()
		{
			Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "grannySeePlayerTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr);
			grannySeePlayerTrigger.NativeFieldInfoPtr_granny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr, "granny");
			grannySeePlayerTrigger.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr, 100663774);
			grannySeePlayerTrigger.NativeMethodInfoPtr_OnTriggerStay_Public_Virtual_New_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr, 100663775);
			grannySeePlayerTrigger.NativeMethodInfoPtr_OnTriggerExit_Public_Virtual_New_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr, 100663776);
			grannySeePlayerTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr, 100663777);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0003930C File Offset: 0x0003750C
		[CallerCount(2694)]
		[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), grannySeePlayerTrigger.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00039348 File Offset: 0x00037548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27617, XrefRangeEnd = 27641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTriggerStay(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), grannySeePlayerTrigger.NativeMethodInfoPtr_OnTriggerStay_Public_Virtual_New_Void_Collider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00039398 File Offset: 0x00037598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27641, XrefRangeEnd = 27665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTriggerExit(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), grannySeePlayerTrigger.NativeMethodInfoPtr_OnTriggerExit_Public_Virtual_New_Void_Collider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x000393E8 File Offset: 0x000375E8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 148, RefRangeEnd = 161, XrefRangeStart = 148, XrefRangeEnd = 161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe grannySeePlayerTrigger()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<grannySeePlayerTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(grannySeePlayerTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00006672 File Offset: 0x00004872
		public grannySeePlayerTrigger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00039424 File Offset: 0x00037624
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x0000667B File Offset: 0x0000487B
		public unsafe GameObject granny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(grannySeePlayerTrigger.NativeFieldInfoPtr_granny);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(grannySeePlayerTrigger.NativeFieldInfoPtr_granny), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeFieldInfoPtr_granny;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerStay_Public_Virtual_New_Void_Collider_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Public_Virtual_New_Void_Collider_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
