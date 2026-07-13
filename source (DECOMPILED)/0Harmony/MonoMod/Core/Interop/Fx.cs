using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Interop.Attributes;
using MonoMod.Utils;

namespace MonoMod.Core.Interop
{
	// Token: 0x02000581 RID: 1409
	internal static class Fx
	{
		// Token: 0x02000582 RID: 1410
		public static class V48
		{
			// Token: 0x02000583 RID: 1411
			public enum MethodClassification
			{
				// Token: 0x0400133D RID: 4925
				IL,
				// Token: 0x0400133E RID: 4926
				FCall,
				// Token: 0x0400133F RID: 4927
				NDirect,
				// Token: 0x04001340 RID: 4928
				EEImpl,
				// Token: 0x04001341 RID: 4929
				Array,
				// Token: 0x04001342 RID: 4930
				Instantiated,
				// Token: 0x04001343 RID: 4931
				ComInterop,
				// Token: 0x04001344 RID: 4932
				Dynamic
			}

			// Token: 0x02000584 RID: 1412
			public enum MethodDescClassification : ushort
			{
				// Token: 0x04001346 RID: 4934
				ClassificationMask = 7,
				// Token: 0x04001347 RID: 4935
				HasNonVtableSlot,
				// Token: 0x04001348 RID: 4936
				MethodImpl = 16,
				// Token: 0x04001349 RID: 4937
				Static = 32,
				// Token: 0x0400134A RID: 4938
				Intercepted = 64,
				// Token: 0x0400134B RID: 4939
				RequiresLinktimeCheck = 128,
				// Token: 0x0400134C RID: 4940
				RequiresInheritanceCheck = 256,
				// Token: 0x0400134D RID: 4941
				ParentRequiresInheritanceCheck = 512,
				// Token: 0x0400134E RID: 4942
				Duplicate = 1024,
				// Token: 0x0400134F RID: 4943
				VerifiedState = 2048,
				// Token: 0x04001350 RID: 4944
				Verifiable = 4096,
				// Token: 0x04001351 RID: 4945
				NotInline = 8192,
				// Token: 0x04001352 RID: 4946
				Synchronized = 16384,
				// Token: 0x04001353 RID: 4947
				RequiresFullSlotNumber = 32768
			}

			// Token: 0x02000585 RID: 1413
			public struct MethodImpl
			{
				// Token: 0x04001354 RID: 4948
				public unsafe uint* pdwSlots;

				// Token: 0x04001355 RID: 4949
				public unsafe Fx.V48.MethodDesc* pImplementedMD;
			}

			// Token: 0x02000586 RID: 1414
			public struct MethodDesc
			{
				// Token: 0x170006CA RID: 1738
				// (get) Token: 0x06001E3C RID: 7740 RVA: 0x000627A8 File Offset: 0x000609A8
				public ushort SlotNumber
				{
					get
					{
						if (!this.m_wFlags.Has(Fx.V48.MethodDescClassification.RequiresFullSlotNumber))
						{
							return this.m_wSlotNumber & 1023;
						}
						return this.m_wSlotNumber;
					}
				}

				// Token: 0x170006CB RID: 1739
				// (get) Token: 0x06001E3D RID: 7741 RVA: 0x000627D0 File Offset: 0x000609D0
				public Fx.V48.MethodClassification Classification
				{
					get
					{
						return (Fx.V48.MethodClassification)(this.m_wFlags & Fx.V48.MethodDescClassification.ClassificationMask);
					}
				}

				// Token: 0x170006CC RID: 1740
				// (get) Token: 0x06001E3E RID: 7742 RVA: 0x000627DA File Offset: 0x000609DA
				public unsafe Fx.V48.MethodDescChunk* MethodDescChunk
				{
					get
					{
						return (Fx.V48.MethodDescChunk*)Unsafe.AsPointer<Fx.V48.MethodDesc>(Unsafe.SubtractByteOffset<Fx.V48.MethodDesc>(ref this, (UIntPtr)((IntPtr)sizeof(Fx.V48.MethodDescChunk) + (IntPtr)((UIntPtr)this.m_chunkIndex * Fx.V48.MethodDesc.Alignment))));
					}
				}

				// Token: 0x170006CD RID: 1741
				// (get) Token: 0x06001E3F RID: 7743 RVA: 0x000627FC File Offset: 0x000609FC
				public unsafe Fx.V48.MethodTable* MethodTable
				{
					get
					{
						return this.MethodDescChunk->MethodTable;
					}
				}

				// Token: 0x06001E40 RID: 7744 RVA: 0x0006280C File Offset: 0x00060A0C
				public unsafe void* GetMethodEntryPoint()
				{
					if (this.HasNonVtableSlot)
					{
						UIntPtr baseSize = this.GetBaseSize();
						return *(IntPtr*)((byte*)Unsafe.AsPointer<Fx.V48.MethodDesc>(ref this) + (ulong)baseSize);
					}
					return this.MethodTable->GetSlot((uint)this.SlotNumber);
				}

				// Token: 0x06001E41 RID: 7745 RVA: 0x00062845 File Offset: 0x00060A45
				public unsafe bool TryAsInstantiated(out Fx.V48.InstantiatedMethodDesc* md)
				{
					if (this.Classification == Fx.V48.MethodClassification.Instantiated)
					{
						md = Unsafe.AsPointer<Fx.V48.MethodDesc>(ref this);
						return true;
					}
					md = default(Fx.V48.InstantiatedMethodDesc*);
					return false;
				}

				// Token: 0x06001E42 RID: 7746 RVA: 0x00062864 File Offset: 0x00060A64
				[return: NativeInteger]
				public unsafe UIntPtr SizeOf(bool includeNonVtable = true, bool includeMethodImpl = true, bool includeComPlus = true, bool includeNativeCode = true)
				{
					UIntPtr uintPtr = this.GetBaseSize() + (UIntPtr)((includeNonVtable && this.m_wFlags.Has(Fx.V48.MethodDescClassification.HasNonVtableSlot)) ? ((IntPtr)sizeof(void*)) : ((IntPtr)0)) + (UIntPtr)((includeMethodImpl && this.m_wFlags.Has(Fx.V48.MethodDescClassification.MethodImpl)) ? ((IntPtr)sizeof(Fx.V48.MethodImpl)) : ((IntPtr)0));
					if (includeNativeCode && this.HasNativeCodeSlot)
					{
						uintPtr += (UIntPtr)(((*Unsafe.As<Fx.V48.MethodDesc, UIntPtr>(Unsafe.AddByteOffset<Fx.V48.MethodDesc>(ref this, uintPtr)) & (UIntPtr)((IntPtr)1)) != 0) ? (sizeof(void*) + sizeof(void*)) : sizeof(void*));
					}
					if (includeComPlus && this.IsGenericComPlusCall)
					{
						uintPtr += (UIntPtr)Fx.V48.ComPlusCallInfoPtr.CurrentSize;
					}
					return uintPtr;
				}

				// Token: 0x06001E43 RID: 7747 RVA: 0x00062900 File Offset: 0x00060B00
				public unsafe void* GetNativeCode()
				{
					if (this.HasNativeCodeSlot)
					{
						UIntPtr uintPtr = ((Fx.V48.RelativePointer*)this.GetAddrOfNativeCodeSlot())->Value & ~1;
						if (uintPtr != 0)
						{
							return uintPtr;
						}
					}
					if (!this.HasStableEntryPoint || this.HasPrecode)
					{
						return null;
					}
					return this.GetStableEntryPoint();
				}

				// Token: 0x06001E44 RID: 7748 RVA: 0x00062943 File Offset: 0x00060B43
				public unsafe void* GetStableEntryPoint()
				{
					return this.GetMethodEntryPoint();
				}

				// Token: 0x170006CE RID: 1742
				// (get) Token: 0x06001E45 RID: 7749 RVA: 0x0006294B File Offset: 0x00060B4B
				public bool HasNonVtableSlot
				{
					get
					{
						return this.m_wFlags.Has(Fx.V48.MethodDescClassification.HasNonVtableSlot);
					}
				}

				// Token: 0x170006CF RID: 1743
				// (get) Token: 0x06001E46 RID: 7750 RVA: 0x00062959 File Offset: 0x00060B59
				public bool HasStableEntryPoint
				{
					get
					{
						return this.m_bFlags2.Has(Fx.V48.MethodDesc.Flags2.HasStableEntryPoint);
					}
				}

				// Token: 0x170006D0 RID: 1744
				// (get) Token: 0x06001E47 RID: 7751 RVA: 0x00062967 File Offset: 0x00060B67
				public bool HasPrecode
				{
					get
					{
						return this.m_bFlags2.Has(Fx.V48.MethodDesc.Flags2.HasPrecode);
					}
				}

				// Token: 0x170006D1 RID: 1745
				// (get) Token: 0x06001E48 RID: 7752 RVA: 0x00062975 File Offset: 0x00060B75
				public bool HasNativeCodeSlot
				{
					get
					{
						return this.m_bFlags2.Has(Fx.V48.MethodDesc.Flags2.HasNativeCodeSlot);
					}
				}

				// Token: 0x170006D2 RID: 1746
				// (get) Token: 0x06001E49 RID: 7753 RVA: 0x00062983 File Offset: 0x00060B83
				public bool IsUnboxingStub
				{
					get
					{
						return this.m_bFlags2.Has(Fx.V48.MethodDesc.Flags2.IsUnboxingStub);
					}
				}

				// Token: 0x170006D3 RID: 1747
				// (get) Token: 0x06001E4A RID: 7754 RVA: 0x00062994 File Offset: 0x00060B94
				public unsafe bool HasMethodInstantiation
				{
					get
					{
						Fx.V48.InstantiatedMethodDesc* ptr;
						return this.TryAsInstantiated(out ptr) && ptr->IMD_HasMethodInstantiation;
					}
				}

				// Token: 0x170006D4 RID: 1748
				// (get) Token: 0x06001E4B RID: 7755 RVA: 0x000629B4 File Offset: 0x00060BB4
				public unsafe bool IsGenericMethodDefinition
				{
					get
					{
						Fx.V48.InstantiatedMethodDesc* ptr;
						return this.TryAsInstantiated(out ptr) && ptr->IMD_IsGenericMethodDefinition;
					}
				}

				// Token: 0x170006D5 RID: 1749
				// (get) Token: 0x06001E4C RID: 7756 RVA: 0x000629D4 File Offset: 0x00060BD4
				public unsafe bool IsInstantiatingStub
				{
					get
					{
						Fx.V48.InstantiatedMethodDesc* ptr;
						return !this.IsUnboxingStub && this.TryAsInstantiated(out ptr) && ptr->IMD_IsWrapperStubWithInstantiations;
					}
				}

				// Token: 0x170006D6 RID: 1750
				// (get) Token: 0x06001E4D RID: 7757 RVA: 0x000629FC File Offset: 0x00060BFC
				public unsafe bool IsGenericComPlusCall
				{
					get
					{
						Fx.V48.InstantiatedMethodDesc* ptr;
						return this.TryAsInstantiated(out ptr) && ptr->IMD_HasComPlusCallInfo;
					}
				}

				// Token: 0x170006D7 RID: 1751
				// (get) Token: 0x06001E4E RID: 7758 RVA: 0x00062A1B File Offset: 0x00060C1B
				public bool IsWrapperStub
				{
					get
					{
						return this.IsUnboxingStub || this.IsInstantiatingStub;
					}
				}

				// Token: 0x170006D8 RID: 1752
				// (get) Token: 0x06001E4F RID: 7759 RVA: 0x00062A2D File Offset: 0x00060C2D
				public bool IsTightlyBoundToMethodTable
				{
					get
					{
						if (!this.HasNonVtableSlot)
						{
							return true;
						}
						if (this.HasMethodInstantiation)
						{
							return this.IsGenericMethodDefinition;
						}
						return !this.IsWrapperStub;
					}
				}

				// Token: 0x06001E50 RID: 7760 RVA: 0x00062A54 File Offset: 0x00060C54
				public unsafe static Fx.V48.MethodDesc* FindTightlyBoundWrappedMethodDesc(Fx.V48.MethodDesc* pMD)
				{
					Fx.V48.InstantiatedMethodDesc* ptr;
					if (pMD->IsUnboxingStub && pMD->TryAsInstantiated(out ptr))
					{
						pMD = ptr->IMD_GetWrappedMethodDesc();
					}
					if (!pMD->IsTightlyBoundToMethodTable)
					{
						pMD = pMD->GetCanonicalMethodTable()->GetParallelMethodDesc(pMD);
					}
					if (pMD->IsUnboxingStub)
					{
						pMD = Fx.V48.MethodDesc.GetNextIntroducedMethod(pMD);
					}
					return pMD;
				}

				// Token: 0x06001E51 RID: 7761 RVA: 0x00062AA4 File Offset: 0x00060CA4
				public unsafe static Fx.V48.MethodDesc* GetNextIntroducedMethod(Fx.V48.MethodDesc* pMD)
				{
					Fx.V48.MethodDescChunk* ptr = pMD->MethodDescChunk;
					UIntPtr uintPtr = pMD + pMD->SizeOf(true, true, true, true) / (UIntPtr)sizeof(Fx.V48.MethodDesc);
					UIntPtr uintPtr2 = ptr + ptr->SizeOf / (UIntPtr)sizeof(Fx.V48.MethodDescChunk);
					if (uintPtr < uintPtr2)
					{
						return uintPtr;
					}
					ptr = ptr->m_next;
					if (ptr != null)
					{
						return ptr->FirstMethodDesc;
					}
					return null;
				}

				// Token: 0x06001E52 RID: 7762 RVA: 0x00062AE9 File Offset: 0x00060CE9
				public unsafe Fx.V48.MethodTable* GetCanonicalMethodTable()
				{
					return this.MethodTable->GetCanonicalMethodTable();
				}

				// Token: 0x06001E53 RID: 7763 RVA: 0x00062AF8 File Offset: 0x00060CF8
				public unsafe void* GetAddrOfNativeCodeSlot()
				{
					UIntPtr uintPtr = this.SizeOf(true, true, false, false);
					return Unsafe.AsPointer<Fx.V48.MethodDesc>(Unsafe.AddByteOffset<Fx.V48.MethodDesc>(ref this, uintPtr));
				}

				// Token: 0x06001E54 RID: 7764 RVA: 0x00062B1C File Offset: 0x00060D1C
				[return: NativeInteger]
				public UIntPtr GetBaseSize()
				{
					return Fx.V48.MethodDesc.GetBaseSize(this.Classification);
				}

				// Token: 0x06001E55 RID: 7765 RVA: 0x00062B29 File Offset: 0x00060D29
				[return: NativeInteger]
				public static UIntPtr GetBaseSize(Fx.V48.MethodClassification classification)
				{
					return Fx.V48.MethodDesc.s_ClassificationSizeTable[(int)classification];
				}

				// Token: 0x04001356 RID: 4950
				[NativeInteger]
				public static readonly UIntPtr Alignment = (UIntPtr)((IntPtr.Size == 8) ? ((IntPtr)8) : ((IntPtr)4));

				// Token: 0x04001357 RID: 4951
				public Fx.V48.MethodDesc.Flags3 m_wFlags3AndTokenRemainder;

				// Token: 0x04001358 RID: 4952
				public byte m_chunkIndex;

				// Token: 0x04001359 RID: 4953
				public Fx.V48.MethodDesc.Flags2 m_bFlags2;

				// Token: 0x0400135A RID: 4954
				public const ushort PackedSlot_SlotMask = 1023;

				// Token: 0x0400135B RID: 4955
				public const ushort PackedSlot_NameHashMask = 64512;

				// Token: 0x0400135C RID: 4956
				public ushort m_wSlotNumber;

				// Token: 0x0400135D RID: 4957
				public Fx.V48.MethodDescClassification m_wFlags;

				// Token: 0x0400135E RID: 4958
				[NativeInteger]
				[Nullable(1)]
				private static readonly UIntPtr[] s_ClassificationSizeTable = new UIntPtr[]
				{
					(UIntPtr)((IntPtr)sizeof(Fx.V48.MethodDesc)),
					(UIntPtr)((IntPtr)Fx.V48.FCallMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)Fx.V48.NDirectMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)Fx.V48.EEImplMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)Fx.V48.ArrayMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)sizeof(Fx.V48.InstantiatedMethodDesc)),
					(UIntPtr)((IntPtr)sizeof(Fx.V48.ComPlusCallMethodDesc)),
					(UIntPtr)((IntPtr)Fx.V48.DynamicMethodDescPtr.CurrentSize)
				};

				// Token: 0x02000587 RID: 1415
				[Flags]
				public enum Flags3 : ushort
				{
					// Token: 0x04001360 RID: 4960
					TokenRemainderMask = 16383,
					// Token: 0x04001361 RID: 4961
					HasForwardedValuetypeParameter = 16384,
					// Token: 0x04001362 RID: 4962
					ValueTypeParametersWalked = 16384,
					// Token: 0x04001363 RID: 4963
					DoesNotHaveEquivalentValuetypeParameters = 32768
				}

				// Token: 0x02000588 RID: 1416
				[Flags]
				public enum Flags2 : byte
				{
					// Token: 0x04001365 RID: 4965
					HasStableEntryPoint = 1,
					// Token: 0x04001366 RID: 4966
					HasPrecode = 2,
					// Token: 0x04001367 RID: 4967
					IsUnboxingStub = 4,
					// Token: 0x04001368 RID: 4968
					HasNativeCodeSlot = 8,
					// Token: 0x04001369 RID: 4969
					TransparencyMask = 48,
					// Token: 0x0400136A RID: 4970
					TransparencyUnknown = 0,
					// Token: 0x0400136B RID: 4971
					TransparencyTransparent = 16,
					// Token: 0x0400136C RID: 4972
					TransparencyCritical = 32,
					// Token: 0x0400136D RID: 4973
					TransparencyTreatAsSafe = 48,
					// Token: 0x0400136E RID: 4974
					CASDemandsOnly = 64,
					// Token: 0x0400136F RID: 4975
					HostProtectionLinkChecksOnly = 128
				}
			}

			// Token: 0x02000589 RID: 1417
			[FatInterface]
			public struct StoredSigMethodDescPtr
			{
				// Token: 0x170006D9 RID: 1753
				// (get) Token: 0x06001E57 RID: 7767 RVA: 0x00062BAA File Offset: 0x00060DAA
				[Nullable(1)]
				public static IntPtr[] CurrentVtable
				{
					[NullableContext(1)]
					get;
				} = ((IntPtr.Size == 8) ? Fx.V48.StoredSigMethodDesc_64.FatVtable_ : Fx.V48.StoredSigMethodDesc_32.FatVtable_);

				// Token: 0x170006DA RID: 1754
				// (get) Token: 0x06001E58 RID: 7768 RVA: 0x00062BB1 File Offset: 0x00060DB1
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(Fx.V48.StoredSigMethodDesc_64) : sizeof(Fx.V48.StoredSigMethodDesc_32));

				// Token: 0x06001E59 RID: 7769 RVA: 0x00062BB8 File Offset: 0x00060DB8
				private unsafe void* GetPSig()
				{
					delegate*<void*, void*> system.Void*_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(System.Void*(System.Void*), this.ptr_, system.Void*_u0020(System.Void*));
				}

				// Token: 0x170006DB RID: 1755
				// (get) Token: 0x06001E5A RID: 7770 RVA: 0x00062BDF File Offset: 0x00060DDF
				public unsafe void* m_pSig
				{
					[FatInterfaceIgnore]
					get
					{
						return this.GetPSig();
					}
				}

				// Token: 0x06001E5B RID: 7771 RVA: 0x00062BE8 File Offset: 0x00060DE8
				private unsafe uint GetCSig()
				{
					delegate*<void*, uint> system.UInt32_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(System.UInt32(System.Void*), this.ptr_, system.UInt32_u0020(System.Void*));
				}

				// Token: 0x170006DC RID: 1756
				// (get) Token: 0x06001E5C RID: 7772 RVA: 0x00062C0F File Offset: 0x00060E0F
				public uint m_cSig
				{
					[FatInterfaceIgnore]
					get
					{
						return this.GetCSig();
					}
				}

				// Token: 0x06001E5D RID: 7773 RVA: 0x00062C17 File Offset: 0x00060E17
				public unsafe StoredSigMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x04001372 RID: 4978
				private unsafe readonly void* ptr_;

				// Token: 0x04001373 RID: 4979
				[Nullable(1)]
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x0200058A RID: 1418
			[FatInterfaceImpl(typeof(Fx.V48.StoredSigMethodDescPtr))]
			public struct StoredSigMethodDesc_64
			{
				// Token: 0x06001E5F RID: 7775 RVA: 0x00062C5D File Offset: 0x00060E5D
				private unsafe void* GetPSig()
				{
					return this.m_pSig;
				}

				// Token: 0x06001E60 RID: 7776 RVA: 0x00062C65 File Offset: 0x00060E65
				private uint GetCSig()
				{
					return this.m_cSig;
				}

				// Token: 0x170006DD RID: 1757
				// (get) Token: 0x06001E61 RID: 7777 RVA: 0x00062C6D File Offset: 0x00060E6D
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.StoredSigMethodDesc_64.fatVtable_) == null)
						{
							array = (Fx.V48.StoredSigMethodDesc_64.fatVtable_ = new IntPtr[]
							{
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetPSig_0|8_0),
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetCSig_1|8_1)
							});
						}
						return array;
					}
				}

				// Token: 0x06001E62 RID: 7778 RVA: 0x00062CA0 File Offset: 0x00060EA0
				[CompilerGenerated]
				internal unsafe static void* <get_FatVtable_>g__S_GetPSig_0|8_0(void* ptr__)
				{
					return ((Fx.V48.StoredSigMethodDesc_64*)ptr__)->GetPSig();
				}

				// Token: 0x06001E63 RID: 7779 RVA: 0x00062CA8 File Offset: 0x00060EA8
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetCSig_1|8_1(void* ptr__)
				{
					return ((Fx.V48.StoredSigMethodDesc_64*)ptr__)->GetCSig();
				}

				// Token: 0x04001374 RID: 4980
				public Fx.V48.MethodDesc @base;

				// Token: 0x04001375 RID: 4981
				public unsafe void* m_pSig;

				// Token: 0x04001376 RID: 4982
				public uint m_cSig;

				// Token: 0x04001377 RID: 4983
				public uint m_dwExtendedFlags;

				// Token: 0x04001378 RID: 4984
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200058B RID: 1419
			[FatInterfaceImpl(typeof(Fx.V48.StoredSigMethodDescPtr))]
			public struct StoredSigMethodDesc_32
			{
				// Token: 0x06001E64 RID: 7780 RVA: 0x00062CB0 File Offset: 0x00060EB0
				private unsafe void* GetPSig()
				{
					return this.m_pSig;
				}

				// Token: 0x06001E65 RID: 7781 RVA: 0x00062CB8 File Offset: 0x00060EB8
				private uint GetCSig()
				{
					return this.m_cSig;
				}

				// Token: 0x170006DE RID: 1758
				// (get) Token: 0x06001E66 RID: 7782 RVA: 0x00062CC0 File Offset: 0x00060EC0
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.StoredSigMethodDesc_32.fatVtable_) == null)
						{
							array = (Fx.V48.StoredSigMethodDesc_32.fatVtable_ = new IntPtr[]
							{
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetPSig_0|7_0),
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetCSig_1|7_1)
							});
						}
						return array;
					}
				}

				// Token: 0x06001E67 RID: 7783 RVA: 0x00062CF3 File Offset: 0x00060EF3
				[CompilerGenerated]
				internal unsafe static void* <get_FatVtable_>g__S_GetPSig_0|7_0(void* ptr__)
				{
					return ((Fx.V48.StoredSigMethodDesc_32*)ptr__)->GetPSig();
				}

				// Token: 0x06001E68 RID: 7784 RVA: 0x00062CFB File Offset: 0x00060EFB
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetCSig_1|7_1(void* ptr__)
				{
					return ((Fx.V48.StoredSigMethodDesc_32*)ptr__)->GetCSig();
				}

				// Token: 0x04001379 RID: 4985
				public Fx.V48.MethodDesc @base;

				// Token: 0x0400137A RID: 4986
				public unsafe void* m_pSig;

				// Token: 0x0400137B RID: 4987
				public uint m_cSig;

				// Token: 0x0400137C RID: 4988
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200058C RID: 1420
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct FCallMethodDescPtr
			{
				// Token: 0x170006DF RID: 1759
				// (get) Token: 0x06001E69 RID: 7785 RVA: 0x00062D03 File Offset: 0x00060F03
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? Fx.V48.FCallMethodDesc_64.FatVtable_ : Fx.V48.FCallMethodDesc_32.FatVtable_);

				// Token: 0x170006E0 RID: 1760
				// (get) Token: 0x06001E6A RID: 7786 RVA: 0x00062D0A File Offset: 0x00060F0A
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(Fx.V48.FCallMethodDesc_64) : sizeof(Fx.V48.FCallMethodDesc_32));

				// Token: 0x06001E6B RID: 7787 RVA: 0x00062D14 File Offset: 0x00060F14
				private unsafe uint GetECallID()
				{
					delegate*<void*, uint> system.UInt32_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(System.UInt32(System.Void*), this.ptr_, system.UInt32_u0020(System.Void*));
				}

				// Token: 0x170006E1 RID: 1761
				// (get) Token: 0x06001E6C RID: 7788 RVA: 0x00062D3B File Offset: 0x00060F3B
				public uint m_dwECallID
				{
					[FatInterfaceIgnore]
					get
					{
						return this.GetECallID();
					}
				}

				// Token: 0x06001E6D RID: 7789 RVA: 0x00062D43 File Offset: 0x00060F43
				[NullableContext(0)]
				public unsafe FCallMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x0400137F RID: 4991
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x04001380 RID: 4992
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x0200058D RID: 1421
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(Fx.V48.FCallMethodDescPtr))]
			public struct FCallMethodDesc_64
			{
				// Token: 0x06001E6F RID: 7791 RVA: 0x00062D89 File Offset: 0x00060F89
				private uint GetECallID()
				{
					return this.m_dwECallID;
				}

				// Token: 0x170006E2 RID: 1762
				// (get) Token: 0x06001E70 RID: 7792 RVA: 0x00062D91 File Offset: 0x00060F91
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.FCallMethodDesc_64.fatVtable_) == null)
						{
							array = (Fx.V48.FCallMethodDesc_64.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetECallID_0|6_0) });
						}
						return array;
					}
				}

				// Token: 0x06001E71 RID: 7793 RVA: 0x00062DB6 File Offset: 0x00060FB6
				[NullableContext(0)]
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetECallID_0|6_0(void* ptr__)
				{
					return ((Fx.V48.FCallMethodDesc_64*)ptr__)->GetECallID();
				}

				// Token: 0x04001381 RID: 4993
				public Fx.V48.MethodDesc @base;

				// Token: 0x04001382 RID: 4994
				public uint m_dwECallID;

				// Token: 0x04001383 RID: 4995
				public uint m_padding;

				// Token: 0x04001384 RID: 4996
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200058E RID: 1422
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(Fx.V48.FCallMethodDescPtr))]
			public struct FCallMethodDesc_32
			{
				// Token: 0x06001E72 RID: 7794 RVA: 0x00062DBE File Offset: 0x00060FBE
				private uint GetECallID()
				{
					return this.m_dwECallID;
				}

				// Token: 0x170006E3 RID: 1763
				// (get) Token: 0x06001E73 RID: 7795 RVA: 0x00062DC6 File Offset: 0x00060FC6
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.FCallMethodDesc_32.fatVtable_) == null)
						{
							array = (Fx.V48.FCallMethodDesc_32.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetECallID_0|5_0) });
						}
						return array;
					}
				}

				// Token: 0x06001E74 RID: 7796 RVA: 0x00062DEB File Offset: 0x00060FEB
				[NullableContext(0)]
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetECallID_0|5_0(void* ptr__)
				{
					return ((Fx.V48.FCallMethodDesc_32*)ptr__)->GetECallID();
				}

				// Token: 0x04001385 RID: 4997
				public Fx.V48.MethodDesc @base;

				// Token: 0x04001386 RID: 4998
				public uint m_dwECallID;

				// Token: 0x04001387 RID: 4999
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200058F RID: 1423
			public struct DynamicResolver
			{
			}

			// Token: 0x02000590 RID: 1424
			[Flags]
			public enum DynamicMethodDesc_ExtendedFlags : uint
			{
				// Token: 0x04001389 RID: 5001
				Attrs = 65535U,
				// Token: 0x0400138A RID: 5002
				ILStubAttrs = 23U,
				// Token: 0x0400138B RID: 5003
				MemberAccessMask = 7U,
				// Token: 0x0400138C RID: 5004
				ReverseStub = 8U,
				// Token: 0x0400138D RID: 5005
				Static = 16U,
				// Token: 0x0400138E RID: 5006
				CALLIStub = 32U,
				// Token: 0x0400138F RID: 5007
				DelegateStub = 64U,
				// Token: 0x04001390 RID: 5008
				CopyCtorArgs = 128U,
				// Token: 0x04001391 RID: 5009
				Unbreakable = 256U,
				// Token: 0x04001392 RID: 5010
				DelegateCOMStub = 512U,
				// Token: 0x04001393 RID: 5011
				SignatureNeedsResture = 1024U,
				// Token: 0x04001394 RID: 5012
				StubNeedsCOMStarted = 2048U,
				// Token: 0x04001395 RID: 5013
				MulticastStub = 4096U,
				// Token: 0x04001396 RID: 5014
				UnboxingILStub = 8192U,
				// Token: 0x04001397 RID: 5015
				ILStub = 65536U,
				// Token: 0x04001398 RID: 5016
				LCGMethod = 131072U,
				// Token: 0x04001399 RID: 5017
				StackArgSize = 4294705152U
			}

			// Token: 0x02000591 RID: 1425
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct DynamicMethodDescPtr
			{
				// Token: 0x170006E4 RID: 1764
				// (get) Token: 0x06001E75 RID: 7797 RVA: 0x00062DF3 File Offset: 0x00060FF3
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? Fx.V48.DynamicMethodDesc_64.FatVtable_ : Fx.V48.DynamicMethodDesc_32.FatVtable_);

				// Token: 0x170006E5 RID: 1765
				// (get) Token: 0x06001E76 RID: 7798 RVA: 0x00062DFA File Offset: 0x00060FFA
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(Fx.V48.DynamicMethodDesc_64) : sizeof(Fx.V48.DynamicMethodDesc_32));

				// Token: 0x06001E77 RID: 7799 RVA: 0x00062E04 File Offset: 0x00061004
				private unsafe Fx.V48.DynamicMethodDesc_ExtendedFlags GetFlags()
				{
					delegate*<void*, Fx.V48.DynamicMethodDesc_ExtendedFlags> monoMod.Core.Interop.Fx/V48/DynamicMethodDesc_ExtendedFlags_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(MonoMod.Core.Interop.Fx/V48/DynamicMethodDesc_ExtendedFlags(System.Void*), this.ptr_, monoMod.Core.Interop.Fx/V48/DynamicMethodDesc_ExtendedFlags_u0020(System.Void*));
				}

				// Token: 0x170006E6 RID: 1766
				// (get) Token: 0x06001E78 RID: 7800 RVA: 0x00062E2B File Offset: 0x0006102B
				public Fx.V48.DynamicMethodDesc_ExtendedFlags Flags
				{
					get
					{
						return this.GetFlags();
					}
				}

				// Token: 0x06001E79 RID: 7801 RVA: 0x00062E33 File Offset: 0x00061033
				[NullableContext(0)]
				public unsafe DynamicMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x0400139C RID: 5020
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x0400139D RID: 5021
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x02000592 RID: 1426
			[FatInterfaceImpl(typeof(Fx.V48.DynamicMethodDescPtr))]
			public struct DynamicMethodDesc_64
			{
				// Token: 0x06001E7B RID: 7803 RVA: 0x00062E79 File Offset: 0x00061079
				private Fx.V48.DynamicMethodDesc_ExtendedFlags GetFlags()
				{
					return (Fx.V48.DynamicMethodDesc_ExtendedFlags)this.@base.m_dwExtendedFlags;
				}

				// Token: 0x170006E7 RID: 1767
				// (get) Token: 0x06001E7C RID: 7804 RVA: 0x00062E86 File Offset: 0x00061086
				public Fx.V48.DynamicMethodDesc_ExtendedFlags Flags
				{
					get
					{
						return this.GetFlags();
					}
				}

				// Token: 0x170006E8 RID: 1768
				// (get) Token: 0x06001E7D RID: 7805 RVA: 0x00062E8E File Offset: 0x0006108E
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.DynamicMethodDesc_64.fatVtable_) == null)
						{
							array = (Fx.V48.DynamicMethodDesc_64.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetFlags_0|8_0) });
						}
						return array;
					}
				}

				// Token: 0x06001E7E RID: 7806 RVA: 0x00062E86 File Offset: 0x00061086
				[CompilerGenerated]
				internal unsafe static Fx.V48.DynamicMethodDesc_ExtendedFlags <get_FatVtable_>g__S_GetFlags_0|8_0(void* ptr__)
				{
					return ((Fx.V48.DynamicMethodDesc_64*)ptr__)->GetFlags();
				}

				// Token: 0x0400139E RID: 5022
				public Fx.V48.StoredSigMethodDesc_64 @base;

				// Token: 0x0400139F RID: 5023
				public unsafe byte* m_pszMethodName;

				// Token: 0x040013A0 RID: 5024
				public unsafe Fx.V48.DynamicResolver* m_pResolver;

				// Token: 0x040013A1 RID: 5025
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000593 RID: 1427
			[FatInterfaceImpl(typeof(Fx.V48.DynamicMethodDescPtr))]
			public struct DynamicMethodDesc_32
			{
				// Token: 0x06001E7F RID: 7807 RVA: 0x00062EB3 File Offset: 0x000610B3
				private Fx.V48.DynamicMethodDesc_ExtendedFlags GetFlags()
				{
					return (Fx.V48.DynamicMethodDesc_ExtendedFlags)this.m_dwExtendedFlags;
				}

				// Token: 0x170006E9 RID: 1769
				// (get) Token: 0x06001E80 RID: 7808 RVA: 0x00062EBB File Offset: 0x000610BB
				public Fx.V48.DynamicMethodDesc_ExtendedFlags Flags
				{
					get
					{
						return this.GetFlags();
					}
				}

				// Token: 0x170006EA RID: 1770
				// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00062EC3 File Offset: 0x000610C3
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.DynamicMethodDesc_32.fatVtable_) == null)
						{
							array = (Fx.V48.DynamicMethodDesc_32.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetFlags_0|9_0) });
						}
						return array;
					}
				}

				// Token: 0x06001E82 RID: 7810 RVA: 0x00062EBB File Offset: 0x000610BB
				[CompilerGenerated]
				internal unsafe static Fx.V48.DynamicMethodDesc_ExtendedFlags <get_FatVtable_>g__S_GetFlags_0|9_0(void* ptr__)
				{
					return ((Fx.V48.DynamicMethodDesc_32*)ptr__)->GetFlags();
				}

				// Token: 0x040013A2 RID: 5026
				public Fx.V48.StoredSigMethodDesc_32 @base;

				// Token: 0x040013A3 RID: 5027
				public unsafe byte* m_pszMethodName;

				// Token: 0x040013A4 RID: 5028
				public unsafe Fx.V48.DynamicResolver* m_pResolver;

				// Token: 0x040013A5 RID: 5029
				public uint m_dwExtendedFlags;

				// Token: 0x040013A6 RID: 5030
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000594 RID: 1428
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct ArrayMethodDescPtr
			{
				// Token: 0x170006EB RID: 1771
				// (get) Token: 0x06001E83 RID: 7811 RVA: 0x00062EE8 File Offset: 0x000610E8
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? Fx.V48.ArrayMethodDesc_64.FatVtable_ : Fx.V48.ArrayMethodDesc_32.FatVtable_);

				// Token: 0x170006EC RID: 1772
				// (get) Token: 0x06001E84 RID: 7812 RVA: 0x00062EEF File Offset: 0x000610EF
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(Fx.V48.ArrayMethodDesc_64) : sizeof(Fx.V48.ArrayMethodDesc_32));

				// Token: 0x06001E85 RID: 7813 RVA: 0x00062EF6 File Offset: 0x000610F6
				[NullableContext(0)]
				public unsafe ArrayMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040013A9 RID: 5033
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x040013AA RID: 5034
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x02000595 RID: 1429
			public enum ArrayFunc
			{
				// Token: 0x040013AC RID: 5036
				Get,
				// Token: 0x040013AD RID: 5037
				Set,
				// Token: 0x040013AE RID: 5038
				Address,
				// Token: 0x040013AF RID: 5039
				Ctor
			}

			// Token: 0x02000596 RID: 1430
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(Fx.V48.ArrayMethodDescPtr))]
			public struct ArrayMethodDesc_64
			{
				// Token: 0x170006ED RID: 1773
				// (get) Token: 0x06001E87 RID: 7815 RVA: 0x00062F3C File Offset: 0x0006113C
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.ArrayMethodDesc_64.fatVtable_) == null)
						{
							array = (Fx.V48.ArrayMethodDesc_64.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040013B0 RID: 5040
				public Fx.V48.StoredSigMethodDesc_64 @base;

				// Token: 0x040013B1 RID: 5041
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000597 RID: 1431
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(Fx.V48.ArrayMethodDescPtr))]
			public struct ArrayMethodDesc_32
			{
				// Token: 0x170006EE RID: 1774
				// (get) Token: 0x06001E88 RID: 7816 RVA: 0x00062F53 File Offset: 0x00061153
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.ArrayMethodDesc_32.fatVtable_) == null)
						{
							array = (Fx.V48.ArrayMethodDesc_32.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040013B2 RID: 5042
				public Fx.V48.StoredSigMethodDesc_32 @base;

				// Token: 0x040013B3 RID: 5043
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000598 RID: 1432
			public struct NDirectWriteableData
			{
			}

			// Token: 0x02000599 RID: 1433
			[Flags]
			public enum NDirectMethodDesc_Flags : ushort
			{
				// Token: 0x040013B5 RID: 5045
				EarlyBound = 1,
				// Token: 0x040013B6 RID: 5046
				HasSuppressUnmanagedCodeAccess = 2,
				// Token: 0x040013B7 RID: 5047
				DefaultDllImportSearchPathIsCached = 4,
				// Token: 0x040013B8 RID: 5048
				IsMarshalingRequiredCached = 16,
				// Token: 0x040013B9 RID: 5049
				CachedMarshalingRequired = 32,
				// Token: 0x040013BA RID: 5050
				NativeAnsi = 64,
				// Token: 0x040013BB RID: 5051
				LastError = 128,
				// Token: 0x040013BC RID: 5052
				NativeNoMangle = 256,
				// Token: 0x040013BD RID: 5053
				VarArgs = 512,
				// Token: 0x040013BE RID: 5054
				StdCall = 1024,
				// Token: 0x040013BF RID: 5055
				ThisCall = 2048,
				// Token: 0x040013C0 RID: 5056
				IsQCall = 4096,
				// Token: 0x040013C1 RID: 5057
				DefaultDllImportSearchPathsStatus = 8192,
				// Token: 0x040013C2 RID: 5058
				NDirectPopulated = 32768
			}

			// Token: 0x0200059A RID: 1434
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct NDirectMethodDescPtr
			{
				// Token: 0x170006EF RID: 1775
				// (get) Token: 0x06001E89 RID: 7817 RVA: 0x00062F6A File Offset: 0x0006116A
				public static IntPtr[] CurrentVtable { get; } = ((PlatformDetection.Architecture == ArchitectureKind.x86) ? Fx.V48.NDirectMethodDesc_x86.FatVtable_ : Fx.V48.NDirectMethodDesc_other.FatVtable_);

				// Token: 0x170006F0 RID: 1776
				// (get) Token: 0x06001E8A RID: 7818 RVA: 0x00062F71 File Offset: 0x00061171
				public static int CurrentSize { get; } = ((PlatformDetection.Architecture == ArchitectureKind.x86) ? sizeof(Fx.V48.NDirectMethodDesc_x86) : sizeof(Fx.V48.NDirectMethodDesc_other));

				// Token: 0x06001E8B RID: 7819 RVA: 0x00062F78 File Offset: 0x00061178
				[NullableContext(0)]
				public unsafe NDirectMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040013C5 RID: 5061
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x040013C6 RID: 5062
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x0200059B RID: 1435
			[FatInterfaceImpl(typeof(Fx.V48.NDirectMethodDescPtr))]
			public struct NDirectMethodDesc_other
			{
				// Token: 0x170006F1 RID: 1777
				// (get) Token: 0x06001E8D RID: 7821 RVA: 0x00062FBE File Offset: 0x000611BE
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.NDirectMethodDesc_other.fatVtable_) == null)
						{
							array = (Fx.V48.NDirectMethodDesc_other.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040013C7 RID: 5063
				public Fx.V48.MethodDesc @base;

				// Token: 0x040013C8 RID: 5064
				private Fx.V48.NDirectMethodDesc_other.NDirect ndirect;

				// Token: 0x040013C9 RID: 5065
				[Nullable(2)]
				private static IntPtr[] fatVtable_;

				// Token: 0x0200059C RID: 1436
				public struct NDirect
				{
					// Token: 0x040013CA RID: 5066
					public unsafe void* m_pNativeNDirectTarget;

					// Token: 0x040013CB RID: 5067
					public unsafe byte* m_pszEntrypointName;

					// Token: 0x040013CC RID: 5068
					[NativeInteger]
					public UIntPtr union_pszLibName_dwECallID;

					// Token: 0x040013CD RID: 5069
					public unsafe Fx.V48.NDirectWriteableData* m_pWriteableData;

					// Token: 0x040013CE RID: 5070
					public unsafe void* m_pImportThunkGlue;

					// Token: 0x040013CF RID: 5071
					public uint m_DefaultDllImportSearchPathsAttributeValue;

					// Token: 0x040013D0 RID: 5072
					public Fx.V48.NDirectMethodDesc_Flags m_wFlags;

					// Token: 0x040013D1 RID: 5073
					public unsafe Fx.V48.MethodDesc* m_pStubMD;
				}
			}

			// Token: 0x0200059D RID: 1437
			[FatInterfaceImpl(typeof(Fx.V48.NDirectMethodDescPtr))]
			public struct NDirectMethodDesc_x86
			{
				// Token: 0x170006F2 RID: 1778
				// (get) Token: 0x06001E8E RID: 7822 RVA: 0x00062FD5 File Offset: 0x000611D5
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.NDirectMethodDesc_x86.fatVtable_) == null)
						{
							array = (Fx.V48.NDirectMethodDesc_x86.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040013D2 RID: 5074
				public Fx.V48.MethodDesc @base;

				// Token: 0x040013D3 RID: 5075
				private Fx.V48.NDirectMethodDesc_x86.NDirect ndirect;

				// Token: 0x040013D4 RID: 5076
				[Nullable(2)]
				private static IntPtr[] fatVtable_;

				// Token: 0x0200059E RID: 1438
				public struct NDirect
				{
					// Token: 0x040013D5 RID: 5077
					public unsafe void* m_pNativeNDirectTarget;

					// Token: 0x040013D6 RID: 5078
					public unsafe byte* m_pszEntrypointName;

					// Token: 0x040013D7 RID: 5079
					[NativeInteger]
					public UIntPtr union_pszLibName_dwECallID;

					// Token: 0x040013D8 RID: 5080
					public unsafe Fx.V48.NDirectWriteableData* m_pWriteableData;

					// Token: 0x040013D9 RID: 5081
					public unsafe void* m_pImportThunkGlue;

					// Token: 0x040013DA RID: 5082
					public uint m_DefaultDllImportSearchPathsAttributeValue;

					// Token: 0x040013DB RID: 5083
					public Fx.V48.NDirectMethodDesc_Flags m_wFlags;

					// Token: 0x040013DC RID: 5084
					public ushort m_cbStackArgumentSize;

					// Token: 0x040013DD RID: 5085
					public unsafe Fx.V48.MethodDesc* m_pStubMD;
				}
			}

			// Token: 0x0200059F RID: 1439
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct EEImplMethodDescPtr
			{
				// Token: 0x170006F3 RID: 1779
				// (get) Token: 0x06001E8F RID: 7823 RVA: 0x00062FEC File Offset: 0x000611EC
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? Fx.V48.EEImplMethodDesc_64.FatVtable_ : Fx.V48.EEImplMethodDesc_32.FatVtable_);

				// Token: 0x170006F4 RID: 1780
				// (get) Token: 0x06001E90 RID: 7824 RVA: 0x00062FF3 File Offset: 0x000611F3
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(Fx.V48.EEImplMethodDesc_64) : sizeof(Fx.V48.EEImplMethodDesc_32));

				// Token: 0x06001E91 RID: 7825 RVA: 0x00062FFA File Offset: 0x000611FA
				[NullableContext(0)]
				public unsafe EEImplMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040013E0 RID: 5088
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x040013E1 RID: 5089
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x020005A0 RID: 1440
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(Fx.V48.EEImplMethodDescPtr))]
			public struct EEImplMethodDesc_64
			{
				// Token: 0x170006F5 RID: 1781
				// (get) Token: 0x06001E93 RID: 7827 RVA: 0x00063040 File Offset: 0x00061240
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.EEImplMethodDesc_64.fatVtable_) == null)
						{
							array = (Fx.V48.EEImplMethodDesc_64.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040013E2 RID: 5090
				public Fx.V48.StoredSigMethodDesc_64 @base;

				// Token: 0x040013E3 RID: 5091
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x020005A1 RID: 1441
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(Fx.V48.EEImplMethodDescPtr))]
			public struct EEImplMethodDesc_32
			{
				// Token: 0x170006F6 RID: 1782
				// (get) Token: 0x06001E94 RID: 7828 RVA: 0x00063057 File Offset: 0x00061257
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = Fx.V48.EEImplMethodDesc_32.fatVtable_) == null)
						{
							array = (Fx.V48.EEImplMethodDesc_32.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040013E4 RID: 5092
				public Fx.V48.StoredSigMethodDesc_32 @base;

				// Token: 0x040013E5 RID: 5093
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x020005A2 RID: 1442
			[FatInterface]
			public struct ComPlusCallInfoPtr
			{
				// Token: 0x170006F7 RID: 1783
				// (get) Token: 0x06001E95 RID: 7829 RVA: 0x0006306E File Offset: 0x0006126E
				public static int CurrentSize { get; } = ((PlatformDetection.Architecture == ArchitectureKind.x86) ? sizeof(Fx.V48.ComPlusCallInfo_x86) : sizeof(Fx.V48.ComPlusCallInfo_other));

				// Token: 0x06001E96 RID: 7830 RVA: 0x00063075 File Offset: 0x00061275
				public unsafe ComPlusCallInfoPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040013E7 RID: 5095
				private unsafe readonly void* ptr_;

				// Token: 0x040013E8 RID: 5096
				[Nullable(1)]
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x020005A3 RID: 1443
			public struct ComPlusCallInfo_x86
			{
				// Token: 0x040013E9 RID: 5097
				public unsafe void* union_m_pILStub_pEventProviderMD;

				// Token: 0x040013EA RID: 5098
				public unsafe Fx.V48.MethodTable* m_pInterfaceMT;

				// Token: 0x040013EB RID: 5099
				public byte m_flags;

				// Token: 0x040013EC RID: 5100
				public ushort m_cachedComSlot;

				// Token: 0x040013ED RID: 5101
				public ushort m_cbStackArgumentSize;

				// Token: 0x040013EE RID: 5102
				public unsafe void* union_m_pRetThunk_pInterceptStub;

				// Token: 0x040013EF RID: 5103
				private Fx.V48.RelativePointer m_pStubMD;
			}

			// Token: 0x020005A4 RID: 1444
			public struct ComPlusCallInfo_other
			{
				// Token: 0x040013F0 RID: 5104
				public unsafe void* union_m_pILStub_pEventProviderMD;

				// Token: 0x040013F1 RID: 5105
				public unsafe Fx.V48.MethodTable* m_pInterfaceMT;

				// Token: 0x040013F2 RID: 5106
				public byte m_flags;

				// Token: 0x040013F3 RID: 5107
				public ushort m_cachedComSlot;

				// Token: 0x040013F4 RID: 5108
				private Fx.V48.RelativePointer m_pStubMD;
			}

			// Token: 0x020005A5 RID: 1445
			public struct ComPlusCallMethodDesc
			{
				// Token: 0x040013F5 RID: 5109
				public Fx.V48.MethodDesc @base;

				// Token: 0x040013F6 RID: 5110
				public unsafe void* m_pComPlusCallInfo;
			}

			// Token: 0x020005A6 RID: 1446
			public struct InstantiatedMethodDesc
			{
				// Token: 0x170006F8 RID: 1784
				// (get) Token: 0x06001E98 RID: 7832 RVA: 0x000630A2 File Offset: 0x000612A2
				public bool IMD_HasMethodInstantiation
				{
					get
					{
						return this.IMD_IsGenericMethodDefinition || this.m_pPerInstInfo != null;
					}
				}

				// Token: 0x170006F9 RID: 1785
				// (get) Token: 0x06001E99 RID: 7833 RVA: 0x000630BB File Offset: 0x000612BB
				public bool IMD_IsGenericMethodDefinition
				{
					get
					{
						return (this.m_wFlags2 & Fx.V48.InstantiatedMethodDesc.Flags.KindMask) == Fx.V48.InstantiatedMethodDesc.Flags.GenericMethodDefinition;
					}
				}

				// Token: 0x170006FA RID: 1786
				// (get) Token: 0x06001E9A RID: 7834 RVA: 0x000630C8 File Offset: 0x000612C8
				public bool IMD_IsWrapperStubWithInstantiations
				{
					get
					{
						return (this.m_wFlags2 & Fx.V48.InstantiatedMethodDesc.Flags.KindMask) == Fx.V48.InstantiatedMethodDesc.Flags.WrapperStubWithInstantiations;
					}
				}

				// Token: 0x170006FB RID: 1787
				// (get) Token: 0x06001E9B RID: 7835 RVA: 0x000630D5 File Offset: 0x000612D5
				public bool IMD_HasComPlusCallInfo
				{
					get
					{
						return this.m_wFlags2.Has(Fx.V48.InstantiatedMethodDesc.Flags.HasComPlusCallInfo);
					}
				}

				// Token: 0x06001E9C RID: 7836 RVA: 0x000630E4 File Offset: 0x000612E4
				public unsafe Fx.V48.MethodDesc* IMD_GetWrappedMethodDesc()
				{
					Helpers.Assert(this.IMD_IsWrapperStubWithInstantiations, null, "IMD_IsWrapperStubWithInstantiations");
					return (Fx.V48.MethodDesc*)this.union_pDictLayout_pWrappedMethodDesc;
				}

				// Token: 0x040013F7 RID: 5111
				public Fx.V48.MethodDesc @base;

				// Token: 0x040013F8 RID: 5112
				public unsafe void* union_pDictLayout_pWrappedMethodDesc;

				// Token: 0x040013F9 RID: 5113
				public unsafe Fx.V48.Dictionary* m_pPerInstInfo;

				// Token: 0x040013FA RID: 5114
				public Fx.V48.InstantiatedMethodDesc.Flags m_wFlags2;

				// Token: 0x040013FB RID: 5115
				public ushort m_wNumGenericArgs;

				// Token: 0x020005A7 RID: 1447
				[Flags]
				public enum Flags : ushort
				{
					// Token: 0x040013FD RID: 5117
					KindMask = 7,
					// Token: 0x040013FE RID: 5118
					GenericMethodDefinition = 0,
					// Token: 0x040013FF RID: 5119
					UnsharedMethodInstantiation = 1,
					// Token: 0x04001400 RID: 5120
					SharedMethodInstantiation = 2,
					// Token: 0x04001401 RID: 5121
					WrapperStubWithInstantiations = 3,
					// Token: 0x04001402 RID: 5122
					EnCAddedMethod = 7,
					// Token: 0x04001403 RID: 5123
					Unrestored = 8,
					// Token: 0x04001404 RID: 5124
					HasComPlusCallInfo = 16
				}
			}

			// Token: 0x020005A8 RID: 1448
			public struct RelativeFixupPointer
			{
				// Token: 0x170006FC RID: 1788
				// (get) Token: 0x06001E9D RID: 7837 RVA: 0x00063100 File Offset: 0x00061300
				public unsafe void* Value
				{
					get
					{
						IntPtr intPtr = this.value;
						if (intPtr == 0)
						{
							return null;
						}
						IntPtr intPtr2 = (byte*)Unsafe.AsPointer<Fx.V48.RelativeFixupPointer>(ref this) + intPtr;
						if ((intPtr2 & (IntPtr)1) != 0)
						{
							intPtr2 = *(intPtr2 - (IntPtr)1);
						}
						return intPtr2;
					}
				}

				// Token: 0x04001405 RID: 5125
				[NativeInteger]
				private readonly IntPtr value;
			}

			// Token: 0x020005A9 RID: 1449
			public struct MethodDescChunk
			{
				// Token: 0x170006FD RID: 1789
				// (get) Token: 0x06001E9E RID: 7838 RVA: 0x00063130 File Offset: 0x00061330
				public unsafe Fx.V48.MethodTable* MethodTable
				{
					get
					{
						return (Fx.V48.MethodTable*)this.m_methodTable.Value;
					}
				}

				// Token: 0x170006FE RID: 1790
				// (get) Token: 0x06001E9F RID: 7839 RVA: 0x0006313D File Offset: 0x0006133D
				public unsafe Fx.V48.MethodDesc* FirstMethodDesc
				{
					get
					{
						return (Fx.V48.MethodDesc*)((byte*)Unsafe.AsPointer<Fx.V48.MethodDescChunk>(ref this) + sizeof(Fx.V48.MethodDescChunk));
					}
				}

				// Token: 0x170006FF RID: 1791
				// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x0006314C File Offset: 0x0006134C
				public uint Size
				{
					get
					{
						return (uint)(this.m_size + 1);
					}
				}

				// Token: 0x17000700 RID: 1792
				// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x00063156 File Offset: 0x00061356
				public uint Count
				{
					get
					{
						return (uint)(this.m_count + 1);
					}
				}

				// Token: 0x17000701 RID: 1793
				// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x00063160 File Offset: 0x00061360
				[NativeInteger]
				public unsafe UIntPtr SizeOf
				{
					[return: NativeInteger]
					get
					{
						return (UIntPtr)((IntPtr)sizeof(Fx.V48.MethodDescChunk) + (IntPtr)((UIntPtr)this.Size * Fx.V48.MethodDesc.Alignment));
					}
				}

				// Token: 0x04001406 RID: 5126
				public Fx.V48.RelativeFixupPointer m_methodTable;

				// Token: 0x04001407 RID: 5127
				public unsafe Fx.V48.MethodDescChunk* m_next;

				// Token: 0x04001408 RID: 5128
				public byte m_size;

				// Token: 0x04001409 RID: 5129
				public byte m_count;

				// Token: 0x0400140A RID: 5130
				public Fx.V48.MethodDescChunk.Flags m_flagsAndTokenRange;

				// Token: 0x020005AA RID: 1450
				[Flags]
				public enum Flags : ushort
				{
					// Token: 0x0400140C RID: 5132
					TokenRangeMask = 1023,
					// Token: 0x0400140D RID: 5133
					HasCompactEntrypoints = 16384,
					// Token: 0x0400140E RID: 5134
					IsZapped = 32768
				}
			}

			// Token: 0x020005AB RID: 1451
			public struct Dictionary
			{
			}

			// Token: 0x020005AC RID: 1452
			public struct Module
			{
			}

			// Token: 0x020005AD RID: 1453
			public struct MethodTableWriteableData
			{
			}

			// Token: 0x020005AE RID: 1454
			public struct RelativePointer
			{
				// Token: 0x06001EA3 RID: 7843 RVA: 0x00063177 File Offset: 0x00061377
				public RelativePointer([NativeInteger] IntPtr delta)
				{
					this.m_delta = delta;
				}

				// Token: 0x17000702 RID: 1794
				// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x00063180 File Offset: 0x00061380
				public unsafe void* Value
				{
					get
					{
						IntPtr delta = this.m_delta;
						if (delta != 0)
						{
							return Unsafe.AsPointer<Fx.V48.RelativePointer>(Unsafe.AddByteOffset<Fx.V48.RelativePointer>(ref this, delta));
						}
						return null;
					}
				}

				// Token: 0x0400140F RID: 5135
				[NativeInteger]
				private IntPtr m_delta;
			}

			// Token: 0x020005AF RID: 1455
			public struct MethodTable
			{
				// Token: 0x17000703 RID: 1795
				// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x000631A6 File Offset: 0x000613A6
				public Fx.V48.MethodTable.WFlagsHigh FlagsHigh
				{
					get
					{
						return (Fx.V48.MethodTable.WFlagsHigh)(this.m_dwFlags & 4294901760U);
					}
				}

				// Token: 0x17000704 RID: 1796
				// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x000631B4 File Offset: 0x000613B4
				public Fx.V48.MethodTable.WFlagsLow FlagsLow
				{
					get
					{
						if (!this.FlagsHigh.Has((Fx.V48.MethodTable.WFlagsHigh)2147483648U))
						{
							return (Fx.V48.MethodTable.WFlagsLow)(this.m_dwFlags & 65535U);
						}
						return Fx.V48.MethodTable.WFlagsLow.StaticsMask_NonDynamic;
					}
				}

				// Token: 0x17000705 RID: 1797
				// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x000631D6 File Offset: 0x000613D6
				public int ComponentSize
				{
					get
					{
						if (!this.FlagsHigh.Has((Fx.V48.MethodTable.WFlagsHigh)2147483648U))
						{
							return 0;
						}
						return (int)(this.m_dwFlags & 65535U);
					}
				}

				// Token: 0x06001EA8 RID: 7848 RVA: 0x000631F8 File Offset: 0x000613F8
				public unsafe Fx.V48.MethodTable* GetCanonicalMethodTable()
				{
					UIntPtr uintPtr = this.union_pEEClass_pCanonMT;
					if ((uintPtr & (UIntPtr)((IntPtr)2)) == 0)
					{
						return uintPtr;
					}
					if ((uintPtr & (UIntPtr)((IntPtr)1)) != 0)
					{
						return *(uintPtr - (UIntPtr)((IntPtr)3));
					}
					return uintPtr - 2;
				}

				// Token: 0x06001EA9 RID: 7849 RVA: 0x00063224 File Offset: 0x00061424
				public unsafe Fx.V48.MethodDesc* GetParallelMethodDesc(Fx.V48.MethodDesc* pDefMD)
				{
					return this.GetMethodDescForSlot((uint)pDefMD->SlotNumber);
				}

				// Token: 0x17000706 RID: 1798
				// (get) Token: 0x06001EAA RID: 7850 RVA: 0x00063232 File Offset: 0x00061432
				public bool IsInterface
				{
					get
					{
						return (this.m_dwFlags & 983040U) == 786432U;
					}
				}

				// Token: 0x06001EAB RID: 7851 RVA: 0x00063247 File Offset: 0x00061447
				public unsafe Fx.V48.MethodDesc* GetMethodDescForSlot(uint slotNumber)
				{
					if (this.IsInterface)
					{
						this.GetNumVirtuals();
					}
					throw new NotImplementedException();
				}

				// Token: 0x06001EAC RID: 7852 RVA: 0x00063260 File Offset: 0x00061460
				public unsafe void* GetRestoredSlot(uint slotNumber)
				{
					Fx.V48.MethodTable* ptr = (Fx.V48.MethodTable*)Unsafe.AsPointer<Fx.V48.MethodTable>(ref this);
					void* slot;
					for (;;)
					{
						ptr = ptr->GetCanonicalMethodTable();
						slot = ptr->GetSlot(slotNumber);
						if (slot != null)
						{
							break;
						}
						ptr = ptr->ParentMethodTable;
					}
					return slot;
				}

				// Token: 0x17000707 RID: 1799
				// (get) Token: 0x06001EAD RID: 7853 RVA: 0x00063292 File Offset: 0x00061492
				public bool HasIndirectParent
				{
					get
					{
						return this.FlagsHigh.Has(Fx.V48.MethodTable.WFlagsHigh.HasIndirectParent);
					}
				}

				// Token: 0x17000708 RID: 1800
				// (get) Token: 0x06001EAE RID: 7854 RVA: 0x000632A4 File Offset: 0x000614A4
				public unsafe Fx.V48.MethodTable* ParentMethodTable
				{
					get
					{
						void* pParentMethodTable = this.m_pParentMethodTable;
						if (this.HasIndirectParent)
						{
							return (Fx.V48.MethodTable*)((Fx.V48.MethodTable*)pParentMethodTable)->m_pParentMethodTable;
						}
						return (Fx.V48.MethodTable*)pParentMethodTable;
					}
				}

				// Token: 0x06001EAF RID: 7855 RVA: 0x000632C8 File Offset: 0x000614C8
				public unsafe void* GetSlot(uint slotNumber)
				{
					return *this.GetSlotPtrRaw(slotNumber);
				}

				// Token: 0x06001EB0 RID: 7856 RVA: 0x000632D4 File Offset: 0x000614D4
				[return: NativeInteger]
				public unsafe IntPtr GetSlotPtrRaw(uint slotNum)
				{
					if (slotNum < (uint)this.GetNumVirtuals())
					{
						uint indexOfVtableIndirection = Fx.V48.MethodTable.GetIndexOfVtableIndirection(slotNum);
						void** ptr = *(IntPtr*)(this.GetVtableIndirections() + (ulong)indexOfVtableIndirection * (ulong)((long)sizeof(void*)) / (ulong)sizeof(void*));
						return ptr + (ulong)Fx.V48.MethodTable.GetIndexAfterVtableIndirection(slotNum) * (ulong)((long)sizeof(void*)) / (ulong)sizeof(void*);
					}
					if (this.HasSingleNonVirtualSlot)
					{
						return this.GetNonVirtualSlotsPtr();
					}
					return this.GetNonVirtualSlotsArray() + (ulong)(slotNum - (uint)this.GetNumVirtuals()) * (ulong)((long)sizeof(void*)) / (ulong)sizeof(void*);
				}

				// Token: 0x06001EB1 RID: 7857 RVA: 0x00063340 File Offset: 0x00061540
				public ushort GetNumVirtuals()
				{
					return this.m_wNumVirtuals;
				}

				// Token: 0x06001EB2 RID: 7858 RVA: 0x0006263F File Offset: 0x0006083F
				public static uint GetIndexOfVtableIndirection(uint slotNum)
				{
					return slotNum >> 3;
				}

				// Token: 0x06001EB3 RID: 7859 RVA: 0x00063348 File Offset: 0x00061548
				public unsafe void** GetVtableIndirections()
				{
					return (void**)((byte*)Unsafe.AsPointer<Fx.V48.MethodTable>(ref this) + sizeof(Fx.V48.MethodTable));
				}

				// Token: 0x06001EB4 RID: 7860 RVA: 0x00062653 File Offset: 0x00060853
				public static uint GetIndexAfterVtableIndirection(uint slotNum)
				{
					return slotNum & 7U;
				}

				// Token: 0x17000709 RID: 1801
				// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x00063357 File Offset: 0x00061557
				public bool HasSingleNonVirtualSlot
				{
					get
					{
						return this.m_wFlags2.Has(Fx.V48.MethodTable.Flags2.HasSingleNonVirtualSlot);
					}
				}

				// Token: 0x06001EB6 RID: 7862 RVA: 0x0006336C File Offset: 0x0006156C
				[NullableContext(1)]
				[MultipurposeSlotOffsetTable(3, typeof(Fx.V48.MethodTable.MultipurposeSlotHelpers))]
				private static byte[] GetNonVirtualSlotsOffsets()
				{
					return new byte[]
					{
						Fx.V48.MethodTable.MultipurposeSlotHelpers.OffsetOfMp1(),
						Fx.V48.MethodTable.MultipurposeSlotHelpers.OffsetOfMp2(),
						Fx.V48.MethodTable.MultipurposeSlotHelpers.OffsetOfMp1(),
						Fx.V48.MethodTable.MultipurposeSlotHelpers.RegularOffset(2),
						Fx.V48.MethodTable.MultipurposeSlotHelpers.OffsetOfMp2(),
						Fx.V48.MethodTable.MultipurposeSlotHelpers.RegularOffset(2),
						Fx.V48.MethodTable.MultipurposeSlotHelpers.RegularOffset(2),
						Fx.V48.MethodTable.MultipurposeSlotHelpers.RegularOffset(3)
					};
				}

				// Token: 0x06001EB7 RID: 7863 RVA: 0x000633C3 File Offset: 0x000615C3
				[return: NativeInteger]
				public IntPtr GetNonVirtualSlotsPtr()
				{
					return this.GetMultipurposeSlotPtr(Fx.V48.MethodTable.Flags2.HasNonVirtualSlots, Fx.V48.MethodTable.c_NonVirtualSlotsOffsets);
				}

				// Token: 0x06001EB8 RID: 7864 RVA: 0x000633D4 File Offset: 0x000615D4
				[NullableContext(1)]
				[return: NativeInteger]
				public unsafe IntPtr GetMultipurposeSlotPtr(Fx.V48.MethodTable.Flags2 flag, byte[] offsets)
				{
					IntPtr intPtr = (IntPtr)((UIntPtr)offsets[(int)(this.m_wFlags2 & (flag - 1))]);
					if (intPtr >= (IntPtr)sizeof(Fx.V48.MethodTable))
					{
						intPtr += (IntPtr)((UIntPtr)this.GetNumVTableIndirections() * (UIntPtr)((IntPtr)sizeof(void**)));
					}
					return (byte*)Unsafe.AsPointer<Fx.V48.MethodTable>(ref this) + intPtr;
				}

				// Token: 0x06001EB9 RID: 7865 RVA: 0x00063413 File Offset: 0x00061613
				public unsafe void** GetNonVirtualSlotsArray()
				{
					return (void**)this.GetNonVirtualSlotsPtr().Value;
				}

				// Token: 0x06001EBA RID: 7866 RVA: 0x00063420 File Offset: 0x00061620
				public uint GetNumVTableIndirections()
				{
					return Fx.V48.MethodTable.GetNumVtableIndirections((uint)this.GetNumVirtuals());
				}

				// Token: 0x06001EBB RID: 7867 RVA: 0x00062728 File Offset: 0x00060928
				public static uint GetNumVtableIndirections(uint numVirtuals)
				{
					return numVirtuals + 7U >> 3;
				}

				// Token: 0x04001410 RID: 5136
				private uint m_dwFlags;

				// Token: 0x04001411 RID: 5137
				public uint m_BaseSize;

				// Token: 0x04001412 RID: 5138
				public Fx.V48.MethodTable.Flags2 m_wFlags2;

				// Token: 0x04001413 RID: 5139
				public ushort m_wToken;

				// Token: 0x04001414 RID: 5140
				public ushort m_wNumVirtuals;

				// Token: 0x04001415 RID: 5141
				public ushort m_wNumInterfaces;

				// Token: 0x04001416 RID: 5142
				private unsafe void* m_pParentMethodTable;

				// Token: 0x04001417 RID: 5143
				public unsafe Fx.V48.Module* m_pLoaderModule;

				// Token: 0x04001418 RID: 5144
				public unsafe Fx.V48.MethodTableWriteableData* m_pWriteableData;

				// Token: 0x04001419 RID: 5145
				public unsafe void* union_pEEClass_pCanonMT;

				// Token: 0x0400141A RID: 5146
				public unsafe void* union_pPerInstInfo_ElementTypeHnd_pMultipurposeSlot1;

				// Token: 0x0400141B RID: 5147
				public unsafe void* union_p_InterfaceMap_pMultipurposeSlot2;

				// Token: 0x0400141C RID: 5148
				public const int VTABLE_SLOTS_PER_CHUNK = 8;

				// Token: 0x0400141D RID: 5149
				public const int VTABLE_SLOTS_PER_CHUNK_LOG2 = 3;

				// Token: 0x0400141E RID: 5150
				[Nullable(1)]
				private static readonly byte[] c_NonVirtualSlotsOffsets = Fx.V48.MethodTable.GetNonVirtualSlotsOffsets();

				// Token: 0x020005B0 RID: 1456
				[Flags]
				public enum WFlagsLow : uint
				{
					// Token: 0x04001420 RID: 5152
					UNUSED_ComponentSize_1 = 1U,
					// Token: 0x04001421 RID: 5153
					StaticsMask = 6U,
					// Token: 0x04001422 RID: 5154
					StaticsMask_NonDynamic = 0U,
					// Token: 0x04001423 RID: 5155
					StaticsMask_Dynamic = 2U,
					// Token: 0x04001424 RID: 5156
					StaticsMask_Generics = 4U,
					// Token: 0x04001425 RID: 5157
					StaticsMask_CrossModuleGenerics = 6U,
					// Token: 0x04001426 RID: 5158
					StaticsMask_IfGenericsThenCrossModule = 2U,
					// Token: 0x04001427 RID: 5159
					NotInPZM = 8U,
					// Token: 0x04001428 RID: 5160
					GenericsMask = 48U,
					// Token: 0x04001429 RID: 5161
					GenericsMask_NonGeneric = 0U,
					// Token: 0x0400142A RID: 5162
					GenericsMask_GenericInst = 16U,
					// Token: 0x0400142B RID: 5163
					GenericsMask_SharedInst = 32U,
					// Token: 0x0400142C RID: 5164
					GenericsMask_TypicalInst = 48U,
					// Token: 0x0400142D RID: 5165
					ContextStatic = 64U,
					// Token: 0x0400142E RID: 5166
					HasRemotingVtsInfo = 128U,
					// Token: 0x0400142F RID: 5167
					HasVariance = 256U,
					// Token: 0x04001430 RID: 5168
					HasDefaultCtor = 512U,
					// Token: 0x04001431 RID: 5169
					HasPreciseInitCctors = 1024U,
					// Token: 0x04001432 RID: 5170
					IsHFA_IsRegStructPassed = 2048U,
					// Token: 0x04001433 RID: 5171
					IsByRefLike = 4096U,
					// Token: 0x04001434 RID: 5172
					UNUSED_ComponentSize_5 = 8192U,
					// Token: 0x04001435 RID: 5173
					UNUSED_ComponentSize_6 = 16384U,
					// Token: 0x04001436 RID: 5174
					UNUSED_ComponentSize_7 = 32768U,
					// Token: 0x04001437 RID: 5175
					StringArrayValues = 0U
				}

				// Token: 0x020005B1 RID: 1457
				[Flags]
				public enum WFlagsHigh : uint
				{
					// Token: 0x04001439 RID: 5177
					Category_Mask = 983040U,
					// Token: 0x0400143A RID: 5178
					Category_Class = 0U,
					// Token: 0x0400143B RID: 5179
					Category_Unused_1 = 65536U,
					// Token: 0x0400143C RID: 5180
					Category_MarshalByRef_Mask = 917504U,
					// Token: 0x0400143D RID: 5181
					Category_MarshalByRef = 131072U,
					// Token: 0x0400143E RID: 5182
					Category_Contextful = 196608U,
					// Token: 0x0400143F RID: 5183
					Category_ValueType = 262144U,
					// Token: 0x04001440 RID: 5184
					Category_ValueType_Mask = 786432U,
					// Token: 0x04001441 RID: 5185
					Category_Nullable = 327680U,
					// Token: 0x04001442 RID: 5186
					Category_PrimitiveValueType = 393216U,
					// Token: 0x04001443 RID: 5187
					Category_TruePrimitive = 458752U,
					// Token: 0x04001444 RID: 5188
					Category_Array = 524288U,
					// Token: 0x04001445 RID: 5189
					Category_Array_Mask = 786432U,
					// Token: 0x04001446 RID: 5190
					Category_IfArrayThenSzArray = 131072U,
					// Token: 0x04001447 RID: 5191
					Category_Interface = 786432U,
					// Token: 0x04001448 RID: 5192
					Category_Unused_2 = 851968U,
					// Token: 0x04001449 RID: 5193
					Category_TransparentProxy = 917504U,
					// Token: 0x0400144A RID: 5194
					Category_AsyncPin = 983040U,
					// Token: 0x0400144B RID: 5195
					Category_ElementTypeMask = 917504U,
					// Token: 0x0400144C RID: 5196
					HasFinalizer = 1048576U,
					// Token: 0x0400144D RID: 5197
					IfNotInterfaceThenMarshalable = 2097152U,
					// Token: 0x0400144E RID: 5198
					IfInterfaceThenHasGuidInfo = 2097152U,
					// Token: 0x0400144F RID: 5199
					ICastable = 4194304U,
					// Token: 0x04001450 RID: 5200
					HasIndirectParent = 8388608U,
					// Token: 0x04001451 RID: 5201
					ContainsPointers = 16777216U,
					// Token: 0x04001452 RID: 5202
					HasTypeEquivalence = 33554432U,
					// Token: 0x04001453 RID: 5203
					HasRCWPerTypeData = 67108864U,
					// Token: 0x04001454 RID: 5204
					HasCriticalFinalizer = 134217728U,
					// Token: 0x04001455 RID: 5205
					Collectible = 268435456U,
					// Token: 0x04001456 RID: 5206
					ContainsGenericVariables = 536870912U,
					// Token: 0x04001457 RID: 5207
					ComObject = 1073741824U,
					// Token: 0x04001458 RID: 5208
					HasComponentSize = 2147483648U,
					// Token: 0x04001459 RID: 5209
					NonTrivialInterfaceCast = 1078460416U
				}

				// Token: 0x020005B2 RID: 1458
				[Flags]
				public enum Flags2 : ushort
				{
					// Token: 0x0400145B RID: 5211
					MultipurposeSlotsMask = 31,
					// Token: 0x0400145C RID: 5212
					HasPerInstInfo = 1,
					// Token: 0x0400145D RID: 5213
					HasInterfaceMap = 2,
					// Token: 0x0400145E RID: 5214
					HasDispatchMapSlot = 4,
					// Token: 0x0400145F RID: 5215
					HasNonVirtualSlots = 8,
					// Token: 0x04001460 RID: 5216
					HasModuleOverride = 16,
					// Token: 0x04001461 RID: 5217
					IsZapped = 32,
					// Token: 0x04001462 RID: 5218
					IsPreRestored = 64,
					// Token: 0x04001463 RID: 5219
					HasModuleDependencies = 128,
					// Token: 0x04001464 RID: 5220
					NoSecurityProperties = 256,
					// Token: 0x04001465 RID: 5221
					RequiresDispatchTokenFat = 512,
					// Token: 0x04001466 RID: 5222
					HasCctor = 1024,
					// Token: 0x04001467 RID: 5223
					HasCCWTemplate = 2048,
					// Token: 0x04001468 RID: 5224
					RequiresAlign8 = 4096,
					// Token: 0x04001469 RID: 5225
					HasBoxedRegularStatics = 8192,
					// Token: 0x0400146A RID: 5226
					HasSingleNonVirtualSlot = 16384,
					// Token: 0x0400146B RID: 5227
					DependsOnEquivalentOrForwardedStructs = 32768
				}

				// Token: 0x020005B3 RID: 1459
				public enum UnionLowBits
				{
					// Token: 0x0400146D RID: 5229
					EEClass,
					// Token: 0x0400146E RID: 5230
					Invalid,
					// Token: 0x0400146F RID: 5231
					MethodTable,
					// Token: 0x04001470 RID: 5232
					Indirection
				}

				// Token: 0x020005B4 RID: 1460
				private static class MultipurposeSlotHelpers
				{
					// Token: 0x06001EBD RID: 7869 RVA: 0x0006343C File Offset: 0x0006163C
					public unsafe static byte OffsetOfMp1()
					{
						Fx.V48.MethodTable methodTable = default(Fx.V48.MethodTable);
						return (byte)((long)((byte*)(&methodTable.union_pPerInstInfo_ElementTypeHnd_pMultipurposeSlot1) - (byte*)(&methodTable)));
					}

					// Token: 0x06001EBE RID: 7870 RVA: 0x00063464 File Offset: 0x00061664
					public unsafe static byte OffsetOfMp2()
					{
						Fx.V48.MethodTable methodTable = default(Fx.V48.MethodTable);
						return (byte)((long)((byte*)(&methodTable.union_p_InterfaceMap_pMultipurposeSlot2) - (byte*)(&methodTable)));
					}

					// Token: 0x06001EBF RID: 7871 RVA: 0x00063489 File Offset: 0x00061689
					public unsafe static byte RegularOffset(int index)
					{
						return (byte)(sizeof(Fx.V48.MethodTable) + index * IntPtr.Size - 2 * IntPtr.Size);
					}
				}
			}
		}
	}
}
