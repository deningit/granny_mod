using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class GrannySounds : MonoBehaviour
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x00039454 File Offset: 0x00037654
		// Note: this type is marked as 'beforefieldinit'.
		static GrannySounds()
		{
			Il2CppClassPointerStore<GrannySounds>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GrannySounds");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr);
			GrannySounds.NativeFieldInfoPtr_Glaugh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr, "Glaugh");
			GrannySounds.NativeFieldInfoPtr_skratt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr, "skratt");
			GrannySounds.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr, 100663778);
			GrannySounds.NativeMethodInfoPtr_startGrannySound_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr, 100663779);
			GrannySounds.NativeMethodInfoPtr_grannySkrattar_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr, 100663780);
			GrannySounds.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr, 100663781);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000394FC File Offset: 0x000376FC
		[CallerCount(2694)]
		[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GrannySounds.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00039538 File Offset: 0x00037738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27665, XrefRangeEnd = 27675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void startGrannySound()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GrannySounds.NativeMethodInfoPtr_startGrannySound_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00039574 File Offset: 0x00037774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27675, XrefRangeEnd = 27678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void grannySkrattar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GrannySounds.NativeMethodInfoPtr_grannySkrattar_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x000395B0 File Offset: 0x000377B0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 148, RefRangeEnd = 161, XrefRangeStart = 148, XrefRangeEnd = 161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GrannySounds()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GrannySounds>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GrannySounds.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0000669A File Offset: 0x0000489A
		public GrannySounds(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x000395EC File Offset: 0x000377EC
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x000066A3 File Offset: 0x000048A3
		public unsafe Il2CppReferenceArray<AudioClip> Glaugh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannySounds.NativeFieldInfoPtr_Glaugh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AudioClip>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannySounds.NativeFieldInfoPtr_Glaugh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0003961C File Offset: 0x0003781C
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x000066C2 File Offset: 0x000048C2
		public unsafe AudioClip skratt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannySounds.NativeFieldInfoPtr_skratt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GrannySounds.NativeFieldInfoPtr_skratt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeFieldInfoPtr_Glaugh;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeFieldInfoPtr_skratt;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_startGrannySound_Public_Virtual_New_Void_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_grannySkrattar_Public_Virtual_New_Void_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
