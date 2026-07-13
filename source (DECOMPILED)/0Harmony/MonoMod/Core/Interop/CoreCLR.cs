using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MonoMod.Core.Interop.Attributes;
using MonoMod.Utils;

namespace MonoMod.Core.Interop
{
	// Token: 0x0200053D RID: 1341
	internal static class CoreCLR
	{
		// Token: 0x0200053E RID: 1342
		public enum CorJitResult
		{
			// Token: 0x04001228 RID: 4648
			CORJIT_OK
		}

		// Token: 0x0200053F RID: 1343
		public readonly struct InvokeCompileMethodPtr
		{
			// Token: 0x06001D9B RID: 7579 RVA: 0x000618B0 File Offset: 0x0005FAB0
			public unsafe InvokeCompileMethodPtr(delegate*<IntPtr, IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> ptr)
			{
				this.methodPtr = (IntPtr)ptr;
			}

			// Token: 0x1700068C RID: 1676
			// (get) Token: 0x06001D9C RID: 7580 RVA: 0x000618BE File Offset: 0x0005FABE
			public unsafe delegate*<IntPtr, IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> InvokeCompileMethod
			{
				get
				{
					return (void*)this.methodPtr;
				}
			}

			// Token: 0x04001229 RID: 4649
			private readonly IntPtr methodPtr;
		}

		// Token: 0x02000540 RID: 1344
		public class V21
		{
			// Token: 0x1700068D RID: 1677
			// (get) Token: 0x06001D9D RID: 7581 RVA: 0x000618CB File Offset: 0x0005FACB
			public static CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr
			{
				get
				{
					return new CoreCLR.InvokeCompileMethodPtr(ldftn(InvokeCompileMethod));
				}
			}

			// Token: 0x06001D9E RID: 7582 RVA: 0x000618D8 File Offset: 0x0005FAD8
			public unsafe static CoreCLR.CorJitResult InvokeCompileMethod(IntPtr functionPtr, IntPtr thisPtr, IntPtr corJitInfo, CoreCLR.V21.CORINFO_METHOD_INFO* methodInfo, uint flags, byte** pNativeEntry, uint* pNativeSizeOfCode)
			{
				if (functionPtr == IntPtr.Zero)
				{
					*(IntPtr*)pNativeEntry = (IntPtr)((UIntPtr)0);
					*pNativeSizeOfCode = 0U;
					return CoreCLR.CorJitResult.CORJIT_OK;
				}
				delegate* unmanaged[Stdcall]<IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*) = (void*)functionPtr;
				delegate* unmanaged[Stdcall]<IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*)2 = monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*);
				return calli(MonoMod.Core.Interop.CoreCLR/CorJitResult(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*), thisPtr, corJitInfo, methodInfo, flags, pNativeEntry, pNativeSizeOfCode, monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*)2);
			}

			// Token: 0x02000541 RID: 1345
			public struct CORINFO_SIG_INST
			{
				// Token: 0x0400122A RID: 4650
				public uint classInstCount;

				// Token: 0x0400122B RID: 4651
				public unsafe IntPtr* classInst;

				// Token: 0x0400122C RID: 4652
				public uint methInstCount;

				// Token: 0x0400122D RID: 4653
				public unsafe IntPtr* methInst;
			}

			// Token: 0x02000542 RID: 1346
			public struct CORINFO_SIG_INFO
			{
				// Token: 0x0400122E RID: 4654
				public int callConv;

				// Token: 0x0400122F RID: 4655
				public IntPtr retTypeClass;

				// Token: 0x04001230 RID: 4656
				public IntPtr retTypeSigClass;

				// Token: 0x04001231 RID: 4657
				public byte retType;

				// Token: 0x04001232 RID: 4658
				public byte flags;

				// Token: 0x04001233 RID: 4659
				public ushort numArgs;

				// Token: 0x04001234 RID: 4660
				public CoreCLR.V21.CORINFO_SIG_INST sigInst;

				// Token: 0x04001235 RID: 4661
				public IntPtr args;

				// Token: 0x04001236 RID: 4662
				public IntPtr pSig;

				// Token: 0x04001237 RID: 4663
				public uint sbSig;

				// Token: 0x04001238 RID: 4664
				public IntPtr scope;

				// Token: 0x04001239 RID: 4665
				public uint token;
			}

			// Token: 0x02000543 RID: 1347
			public struct CORINFO_METHOD_INFO
			{
				// Token: 0x0400123A RID: 4666
				public IntPtr ftn;

				// Token: 0x0400123B RID: 4667
				public IntPtr scope;

				// Token: 0x0400123C RID: 4668
				public unsafe byte* ILCode;

				// Token: 0x0400123D RID: 4669
				public uint ILCodeSize;

				// Token: 0x0400123E RID: 4670
				public uint maxStack;

				// Token: 0x0400123F RID: 4671
				public uint EHcount;

				// Token: 0x04001240 RID: 4672
				public int options;

				// Token: 0x04001241 RID: 4673
				public int regionKind;

				// Token: 0x04001242 RID: 4674
				public CoreCLR.V21.CORINFO_SIG_INFO args;

				// Token: 0x04001243 RID: 4675
				public CoreCLR.V21.CORINFO_SIG_INFO locals;
			}

			// Token: 0x02000544 RID: 1348
			// (Invoke) Token: 0x06001DA1 RID: 7585
			[UnmanagedFunctionPointer(CallingConvention.StdCall)]
			public unsafe delegate CoreCLR.CorJitResult CompileMethodDelegate(IntPtr thisPtr, IntPtr corJitInfo, CoreCLR.V21.CORINFO_METHOD_INFO* methodInfo, uint flags, byte** nativeEntry, uint* nativeSizeOfCode);
		}

		// Token: 0x02000545 RID: 1349
		public class V30 : CoreCLR.V21
		{
		}

		// Token: 0x02000546 RID: 1350
		public class V31 : CoreCLR.V30
		{
		}

		// Token: 0x02000547 RID: 1351
		public class V50 : CoreCLR.V31
		{
		}

		// Token: 0x02000548 RID: 1352
		public class V60 : CoreCLR.V50
		{
			// Token: 0x1700068E RID: 1678
			// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x0006192D File Offset: 0x0005FB2D
			public new static CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr
			{
				get
				{
					return new CoreCLR.InvokeCompileMethodPtr(ldftn(InvokeCompileMethod));
				}
			}

			// Token: 0x06001DA8 RID: 7592 RVA: 0x0006193C File Offset: 0x0005FB3C
			public new unsafe static CoreCLR.CorJitResult InvokeCompileMethod(IntPtr functionPtr, IntPtr thisPtr, IntPtr corJitInfo, CoreCLR.V21.CORINFO_METHOD_INFO* methodInfo, uint flags, byte** nativeEntry, uint* nativeSizeOfCode)
			{
				if (functionPtr == IntPtr.Zero)
				{
					*(IntPtr*)nativeEntry = (IntPtr)((UIntPtr)0);
					*nativeSizeOfCode = 0U;
					return CoreCLR.CorJitResult.CORJIT_OK;
				}
				delegate* unmanaged[Thiscall]<IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*) = (void*)functionPtr;
				delegate* unmanaged[Thiscall]<IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*)2 = monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*);
				return calli(MonoMod.Core.Interop.CoreCLR/CorJitResult(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*), thisPtr, corJitInfo, methodInfo, flags, nativeEntry, nativeSizeOfCode, monoMod.Core.Interop.CoreCLR/CorJitResult_u0020(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*)2);
			}

			// Token: 0x02000549 RID: 1353
			// (Invoke) Token: 0x06001DAB RID: 7595
			[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
			public new unsafe delegate CoreCLR.CorJitResult CompileMethodDelegate(IntPtr thisPtr, IntPtr corJitInfo, CoreCLR.V21.CORINFO_METHOD_INFO* methodInfo, uint flags, byte** nativeEntry, uint* nativeSizeOfCode);

			// Token: 0x0200054A RID: 1354
			public enum MethodClassification
			{
				// Token: 0x04001245 RID: 4677
				IL,
				// Token: 0x04001246 RID: 4678
				FCall,
				// Token: 0x04001247 RID: 4679
				NDirect,
				// Token: 0x04001248 RID: 4680
				EEImpl,
				// Token: 0x04001249 RID: 4681
				Array,
				// Token: 0x0400124A RID: 4682
				Instantiated,
				// Token: 0x0400124B RID: 4683
				ComInterop,
				// Token: 0x0400124C RID: 4684
				Dynamic
			}

			// Token: 0x0200054B RID: 1355
			[Flags]
			public enum MethodDescClassification : ushort
			{
				// Token: 0x0400124E RID: 4686
				ClassificationMask = 7,
				// Token: 0x0400124F RID: 4687
				HasNonVtableSlot = 8,
				// Token: 0x04001250 RID: 4688
				MethodImpl = 16,
				// Token: 0x04001251 RID: 4689
				HasNativeCodeSlot = 32,
				// Token: 0x04001252 RID: 4690
				HasComPlusCallInfo = 64,
				// Token: 0x04001253 RID: 4691
				Static = 128,
				// Token: 0x04001254 RID: 4692
				Duplicate = 1024,
				// Token: 0x04001255 RID: 4693
				VerifiedState = 2048,
				// Token: 0x04001256 RID: 4694
				Verifiable = 4096,
				// Token: 0x04001257 RID: 4695
				NotInline = 8192,
				// Token: 0x04001258 RID: 4696
				Synchronized = 16384,
				// Token: 0x04001259 RID: 4697
				RequiresFullSlotNumber = 32768
			}

			// Token: 0x0200054C RID: 1356
			public struct RelativePointer
			{
				// Token: 0x06001DAE RID: 7598 RVA: 0x00061981 File Offset: 0x0005FB81
				public RelativePointer([NativeInteger] IntPtr delta)
				{
					this.m_delta = delta;
				}

				// Token: 0x1700068F RID: 1679
				// (get) Token: 0x06001DAF RID: 7599 RVA: 0x0006198C File Offset: 0x0005FB8C
				public unsafe void* Value
				{
					get
					{
						IntPtr delta = this.m_delta;
						if (delta != 0)
						{
							return Unsafe.AsPointer<CoreCLR.V60.RelativePointer>(Unsafe.AddByteOffset<CoreCLR.V60.RelativePointer>(ref this, delta));
						}
						return null;
					}
				}

				// Token: 0x0400125A RID: 4698
				[NativeInteger]
				private IntPtr m_delta;
			}

			// Token: 0x0200054D RID: 1357
			public struct RelativeFixupPointer
			{
				// Token: 0x17000690 RID: 1680
				// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x000619B4 File Offset: 0x0005FBB4
				public unsafe void* Value
				{
					get
					{
						IntPtr delta = this.m_delta;
						if (delta == 0)
						{
							return null;
						}
						IntPtr intPtr = Unsafe.AsPointer<CoreCLR.V60.RelativeFixupPointer>(Unsafe.AddByteOffset<CoreCLR.V60.RelativeFixupPointer>(ref this, delta));
						if ((intPtr & (IntPtr)1) != 0)
						{
							intPtr = *(intPtr - (IntPtr)1);
						}
						return intPtr;
					}
				}

				// Token: 0x0400125B RID: 4699
				[NativeInteger]
				private IntPtr m_delta;

				// Token: 0x0400125C RID: 4700
				[NativeInteger]
				public const IntPtr FIXUP_POINTER_INDIRECTION = 1;
			}

			// Token: 0x0200054E RID: 1358
			public struct MethodDesc
			{
				// Token: 0x17000691 RID: 1681
				// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x000619E8 File Offset: 0x0005FBE8
				public ushort SlotNumber
				{
					get
					{
						if (!this.m_wFlags.Has(CoreCLR.V60.MethodDescClassification.RequiresFullSlotNumber))
						{
							return this.m_wSlotNumber & 1023;
						}
						return this.m_wSlotNumber;
					}
				}

				// Token: 0x17000692 RID: 1682
				// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x00061A10 File Offset: 0x0005FC10
				public CoreCLR.V60.MethodClassification Classification
				{
					get
					{
						return (CoreCLR.V60.MethodClassification)(this.m_wFlags & CoreCLR.V60.MethodDescClassification.ClassificationMask);
					}
				}

				// Token: 0x17000693 RID: 1683
				// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x00061A1A File Offset: 0x0005FC1A
				public unsafe CoreCLR.V60.MethodDescChunk* MethodDescChunk
				{
					get
					{
						return (CoreCLR.V60.MethodDescChunk*)((byte*)Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this) - (ulong)((IntPtr)sizeof(CoreCLR.V60.MethodDescChunk) + (IntPtr)((UIntPtr)this.m_chunkIndex * CoreCLR.V60.MethodDesc.Alignment)));
					}
				}

				// Token: 0x17000694 RID: 1684
				// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x00061A3A File Offset: 0x0005FC3A
				public unsafe CoreCLR.V60.MethodTable* MethodTable
				{
					get
					{
						return this.MethodDescChunk->m_methodTable;
					}
				}

				// Token: 0x06001DB5 RID: 7605 RVA: 0x00061A48 File Offset: 0x0005FC48
				public unsafe void* GetMethodEntryPoint()
				{
					if (!this.HasNonVtableSlot)
					{
						return this.MethodTable->GetSlot((uint)this.SlotNumber);
					}
					UIntPtr baseSize = this.GetBaseSize();
					byte* ptr = (byte*)Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this) + (ulong)baseSize;
					if (!this.MethodDescChunk->m_flagsAndTokenRange.Has(CoreCLR.V60.MethodDescChunk.Flags.IsZapped))
					{
						return *(IntPtr*)ptr;
					}
					return new CoreCLR.V60.RelativePointer(ptr).Value;
				}

				// Token: 0x06001DB6 RID: 7606 RVA: 0x00061AA9 File Offset: 0x0005FCA9
				public bool TryAsFCall(out CoreCLR.V60.FCallMethodDescPtr md)
				{
					if (this.Classification == CoreCLR.V60.MethodClassification.FCall)
					{
						md = new CoreCLR.V60.FCallMethodDescPtr(Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this), CoreCLR.V60.FCallMethodDescPtr.CurrentVtable);
						return true;
					}
					md = default(CoreCLR.V60.FCallMethodDescPtr);
					return false;
				}

				// Token: 0x06001DB7 RID: 7607 RVA: 0x00061AD4 File Offset: 0x0005FCD4
				public bool TryAsNDirect(out CoreCLR.V60.NDirectMethodDescPtr md)
				{
					if (this.Classification == CoreCLR.V60.MethodClassification.NDirect)
					{
						md = new CoreCLR.V60.NDirectMethodDescPtr(Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this), CoreCLR.V60.NDirectMethodDescPtr.CurrentVtable);
						return true;
					}
					md = default(CoreCLR.V60.NDirectMethodDescPtr);
					return false;
				}

				// Token: 0x06001DB8 RID: 7608 RVA: 0x00061AFF File Offset: 0x0005FCFF
				public bool TryAsEEImpl(out CoreCLR.V60.EEImplMethodDescPtr md)
				{
					if (this.Classification == CoreCLR.V60.MethodClassification.EEImpl)
					{
						md = new CoreCLR.V60.EEImplMethodDescPtr(Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this), CoreCLR.V60.EEImplMethodDescPtr.CurrentVtable);
						return true;
					}
					md = default(CoreCLR.V60.EEImplMethodDescPtr);
					return false;
				}

				// Token: 0x06001DB9 RID: 7609 RVA: 0x00061B2A File Offset: 0x0005FD2A
				public bool TryAsArray(out CoreCLR.V60.ArrayMethodDescPtr md)
				{
					if (this.Classification == CoreCLR.V60.MethodClassification.Array)
					{
						md = new CoreCLR.V60.ArrayMethodDescPtr(Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this), CoreCLR.V60.ArrayMethodDescPtr.CurrentVtable);
						return true;
					}
					md = default(CoreCLR.V60.ArrayMethodDescPtr);
					return false;
				}

				// Token: 0x06001DBA RID: 7610 RVA: 0x00061B55 File Offset: 0x0005FD55
				public unsafe bool TryAsInstantiated(out CoreCLR.V60.InstantiatedMethodDesc* md)
				{
					if (this.Classification == CoreCLR.V60.MethodClassification.Instantiated)
					{
						md = Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this);
						return true;
					}
					md = default(CoreCLR.V60.InstantiatedMethodDesc*);
					return false;
				}

				// Token: 0x06001DBB RID: 7611 RVA: 0x00061B72 File Offset: 0x0005FD72
				public unsafe bool TryAsComPlusCall(out CoreCLR.V60.ComPlusCallMethodDesc* md)
				{
					if (this.Classification == CoreCLR.V60.MethodClassification.ComInterop)
					{
						md = Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this);
						return true;
					}
					md = default(CoreCLR.V60.ComPlusCallMethodDesc*);
					return false;
				}

				// Token: 0x06001DBC RID: 7612 RVA: 0x00061B8F File Offset: 0x0005FD8F
				public bool TryAsDynamic(out CoreCLR.V60.DynamicMethodDescPtr md)
				{
					if (this.Classification == CoreCLR.V60.MethodClassification.Dynamic)
					{
						md = new CoreCLR.V60.DynamicMethodDescPtr(Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(ref this), CoreCLR.V60.DynamicMethodDescPtr.CurrentVtable);
						return true;
					}
					md = default(CoreCLR.V60.DynamicMethodDescPtr);
					return false;
				}

				// Token: 0x06001DBD RID: 7613 RVA: 0x00061BBC File Offset: 0x0005FDBC
				[return: NativeInteger]
				public unsafe UIntPtr SizeOf(bool includeNonVtable = true, bool includeMethodImpl = true, bool includeComPlus = true, bool includeNativeCode = true)
				{
					UIntPtr uintPtr = this.GetBaseSize() + (UIntPtr)((includeNonVtable && this.m_wFlags.Has(CoreCLR.V60.MethodDescClassification.HasNonVtableSlot)) ? ((IntPtr)sizeof(void*)) : ((IntPtr)0)) + (UIntPtr)((includeMethodImpl && this.m_wFlags.Has(CoreCLR.V60.MethodDescClassification.MethodImpl)) ? ((IntPtr)sizeof(void*) * (IntPtr)2) : ((IntPtr)0)) + (UIntPtr)((includeComPlus && this.m_wFlags.Has(CoreCLR.V60.MethodDescClassification.HasComPlusCallInfo)) ? ((IntPtr)sizeof(void*)) : ((IntPtr)0)) + (UIntPtr)((includeNativeCode && this.m_wFlags.Has(CoreCLR.V60.MethodDescClassification.HasNativeCodeSlot)) ? ((IntPtr)sizeof(void*)) : ((IntPtr)0));
					if (includeNativeCode && this.HasNativeCodeSlot)
					{
						uintPtr += (UIntPtr)(((this.GetAddrOfNativeCodeSlot() & 1) != null) ? ((IntPtr)sizeof(void*)) : ((IntPtr)0));
					}
					return uintPtr;
				}

				// Token: 0x06001DBE RID: 7614 RVA: 0x00061C74 File Offset: 0x0005FE74
				public unsafe void* GetNativeCode()
				{
					if (this.HasNativeCodeSlot)
					{
						void* ptr = *(IntPtr*)(this.GetAddrOfNativeCodeSlot() & ~1);
						if (ptr != null)
						{
							return ptr;
						}
					}
					if (!this.HasStableEntryPoint || this.HasPrecode)
					{
						return null;
					}
					return this.GetStableEntryPoint();
				}

				// Token: 0x06001DBF RID: 7615 RVA: 0x00061CB5 File Offset: 0x0005FEB5
				public unsafe void* GetStableEntryPoint()
				{
					return this.GetMethodEntryPoint();
				}

				// Token: 0x17000695 RID: 1685
				// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x00061CBD File Offset: 0x0005FEBD
				public bool HasNonVtableSlot
				{
					get
					{
						return this.m_wFlags.Has(CoreCLR.V60.MethodDescClassification.HasNonVtableSlot);
					}
				}

				// Token: 0x17000696 RID: 1686
				// (get) Token: 0x06001DC1 RID: 7617 RVA: 0x00061CCB File Offset: 0x0005FECB
				public bool HasStableEntryPoint
				{
					get
					{
						return this.m_bFlags2.Has(CoreCLR.V60.MethodDesc.Flags2.HasStableEntryPoint);
					}
				}

				// Token: 0x17000697 RID: 1687
				// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x00061CD9 File Offset: 0x0005FED9
				public bool HasPrecode
				{
					get
					{
						return this.m_bFlags2.Has(CoreCLR.V60.MethodDesc.Flags2.HasPrecode);
					}
				}

				// Token: 0x17000698 RID: 1688
				// (get) Token: 0x06001DC3 RID: 7619 RVA: 0x00061CE7 File Offset: 0x0005FEE7
				public bool HasNativeCodeSlot
				{
					get
					{
						return this.m_wFlags.Has(CoreCLR.V60.MethodDescClassification.HasNativeCodeSlot);
					}
				}

				// Token: 0x17000699 RID: 1689
				// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x00061CF6 File Offset: 0x0005FEF6
				public bool IsUnboxingStub
				{
					get
					{
						return this.m_bFlags2.Has(CoreCLR.V60.MethodDesc.Flags2.IsUnboxingStub);
					}
				}

				// Token: 0x1700069A RID: 1690
				// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x00061D04 File Offset: 0x0005FF04
				public unsafe bool HasMethodInstantiation
				{
					get
					{
						CoreCLR.V60.InstantiatedMethodDesc* ptr;
						return this.TryAsInstantiated(out ptr) && ptr->IMD_HasMethodInstantiation;
					}
				}

				// Token: 0x1700069B RID: 1691
				// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x00061D24 File Offset: 0x0005FF24
				public unsafe bool IsGenericMethodDefinition
				{
					get
					{
						CoreCLR.V60.InstantiatedMethodDesc* ptr;
						return this.TryAsInstantiated(out ptr) && ptr->IMD_IsGenericMethodDefinition;
					}
				}

				// Token: 0x1700069C RID: 1692
				// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x00061D44 File Offset: 0x0005FF44
				public unsafe bool IsInstantiatingStub
				{
					get
					{
						CoreCLR.V60.InstantiatedMethodDesc* ptr;
						return !this.IsUnboxingStub && this.TryAsInstantiated(out ptr) && ptr->IMD_IsWrapperStubWithInstantiations;
					}
				}

				// Token: 0x1700069D RID: 1693
				// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x00061D6B File Offset: 0x0005FF6B
				public bool IsWrapperStub
				{
					get
					{
						return this.IsUnboxingStub || this.IsInstantiatingStub;
					}
				}

				// Token: 0x1700069E RID: 1694
				// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x00061D7D File Offset: 0x0005FF7D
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

				// Token: 0x06001DCA RID: 7626 RVA: 0x00061DA4 File Offset: 0x0005FFA4
				public unsafe static CoreCLR.V60.MethodDesc* FindTightlyBoundWrappedMethodDesc(CoreCLR.V60.MethodDesc* pMD)
				{
					CoreCLR.V60.InstantiatedMethodDesc* ptr;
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
						pMD = CoreCLR.V60.MethodDesc.GetNextIntroducedMethod(pMD);
					}
					return pMD;
				}

				// Token: 0x06001DCB RID: 7627 RVA: 0x00061DF4 File Offset: 0x0005FFF4
				public unsafe static CoreCLR.V60.MethodDesc* GetNextIntroducedMethod(CoreCLR.V60.MethodDesc* pMD)
				{
					CoreCLR.V60.MethodDescChunk* ptr = pMD->MethodDescChunk;
					UIntPtr uintPtr = pMD + pMD->SizeOf(true, true, true, true) / (UIntPtr)sizeof(CoreCLR.V60.MethodDesc);
					UIntPtr uintPtr2 = ptr + ptr->SizeOf / (UIntPtr)sizeof(CoreCLR.V60.MethodDescChunk);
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

				// Token: 0x06001DCC RID: 7628 RVA: 0x00061E39 File Offset: 0x00060039
				public unsafe CoreCLR.V60.MethodTable* GetCanonicalMethodTable()
				{
					return this.MethodTable->GetCanonicalMethodTable();
				}

				// Token: 0x06001DCD RID: 7629 RVA: 0x00061E48 File Offset: 0x00060048
				public unsafe void* GetAddrOfNativeCodeSlot()
				{
					UIntPtr uintPtr = this.SizeOf(true, true, false, false);
					return Unsafe.AsPointer<CoreCLR.V60.MethodDesc>(Unsafe.AddByteOffset<CoreCLR.V60.MethodDesc>(ref this, uintPtr));
				}

				// Token: 0x06001DCE RID: 7630 RVA: 0x00061E6C File Offset: 0x0006006C
				[return: NativeInteger]
				public UIntPtr GetBaseSize()
				{
					return CoreCLR.V60.MethodDesc.GetBaseSize(this.Classification);
				}

				// Token: 0x06001DCF RID: 7631 RVA: 0x00061E79 File Offset: 0x00060079
				[return: NativeInteger]
				public static UIntPtr GetBaseSize(CoreCLR.V60.MethodClassification classification)
				{
					return CoreCLR.V60.MethodDesc.s_ClassificationSizeTable[(int)classification];
				}

				// Token: 0x0400125D RID: 4701
				[NativeInteger]
				public static readonly UIntPtr Alignment = (UIntPtr)((IntPtr.Size == 8) ? ((IntPtr)8) : ((IntPtr)4));

				// Token: 0x0400125E RID: 4702
				public CoreCLR.V60.MethodDesc.Flags3 m_wFlags3AndTokenRemainder;

				// Token: 0x0400125F RID: 4703
				public byte m_chunkIndex;

				// Token: 0x04001260 RID: 4704
				public CoreCLR.V60.MethodDesc.Flags2 m_bFlags2;

				// Token: 0x04001261 RID: 4705
				public const ushort PackedSlot_SlotMask = 1023;

				// Token: 0x04001262 RID: 4706
				public const ushort PackedSlot_NameHashMask = 64512;

				// Token: 0x04001263 RID: 4707
				public ushort m_wSlotNumber;

				// Token: 0x04001264 RID: 4708
				public CoreCLR.V60.MethodDescClassification m_wFlags;

				// Token: 0x04001265 RID: 4709
				[NativeInteger]
				[Nullable(1)]
				private static readonly UIntPtr[] s_ClassificationSizeTable = new UIntPtr[]
				{
					(UIntPtr)((IntPtr)sizeof(CoreCLR.V60.MethodDesc)),
					(UIntPtr)((IntPtr)CoreCLR.V60.FCallMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)CoreCLR.V60.NDirectMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)CoreCLR.V60.EEImplMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)CoreCLR.V60.ArrayMethodDescPtr.CurrentSize),
					(UIntPtr)((IntPtr)sizeof(CoreCLR.V60.InstantiatedMethodDesc)),
					(UIntPtr)((IntPtr)sizeof(CoreCLR.V60.ComPlusCallMethodDesc)),
					(UIntPtr)((IntPtr)CoreCLR.V60.DynamicMethodDescPtr.CurrentSize)
				};

				// Token: 0x0200054F RID: 1359
				[Flags]
				public enum Flags3 : ushort
				{
					// Token: 0x04001267 RID: 4711
					TokenRemainderMask = 16383,
					// Token: 0x04001268 RID: 4712
					HasForwardedValuetypeParameter = 16384,
					// Token: 0x04001269 RID: 4713
					ValueTypeParametersWalked = 16384,
					// Token: 0x0400126A RID: 4714
					DoesNotHaveEquivalentValuetypeParameters = 32768
				}

				// Token: 0x02000550 RID: 1360
				[Flags]
				public enum Flags2 : byte
				{
					// Token: 0x0400126C RID: 4716
					HasStableEntryPoint = 1,
					// Token: 0x0400126D RID: 4717
					HasPrecode = 2,
					// Token: 0x0400126E RID: 4718
					IsUnboxingStub = 4,
					// Token: 0x0400126F RID: 4719
					IsJitIntrinsic = 16,
					// Token: 0x04001270 RID: 4720
					IsEligibleForTieredCompilation = 32,
					// Token: 0x04001271 RID: 4721
					RequiresCovariantReturnTypeChecking = 64
				}
			}

			// Token: 0x02000551 RID: 1361
			public struct MethodDescChunk
			{
				// Token: 0x1700069F RID: 1695
				// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x00061EFA File Offset: 0x000600FA
				public unsafe CoreCLR.V60.MethodDesc* FirstMethodDesc
				{
					get
					{
						return (CoreCLR.V60.MethodDesc*)((byte*)Unsafe.AsPointer<CoreCLR.V60.MethodDescChunk>(ref this) + sizeof(CoreCLR.V60.MethodDescChunk));
					}
				}

				// Token: 0x170006A0 RID: 1696
				// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x00061F09 File Offset: 0x00060109
				public uint Size
				{
					get
					{
						return (uint)(this.m_size + 1);
					}
				}

				// Token: 0x170006A1 RID: 1697
				// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x00061F13 File Offset: 0x00060113
				public uint Count
				{
					get
					{
						return (uint)(this.m_count + 1);
					}
				}

				// Token: 0x170006A2 RID: 1698
				// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x00061F1D File Offset: 0x0006011D
				[NativeInteger]
				public unsafe UIntPtr SizeOf
				{
					[return: NativeInteger]
					get
					{
						return (UIntPtr)((IntPtr)sizeof(CoreCLR.V60.MethodDescChunk) + (IntPtr)((UIntPtr)this.Size * CoreCLR.V60.MethodDesc.Alignment));
					}
				}

				// Token: 0x04001272 RID: 4722
				public unsafe CoreCLR.V60.MethodTable* m_methodTable;

				// Token: 0x04001273 RID: 4723
				public unsafe CoreCLR.V60.MethodDescChunk* m_next;

				// Token: 0x04001274 RID: 4724
				public byte m_size;

				// Token: 0x04001275 RID: 4725
				public byte m_count;

				// Token: 0x04001276 RID: 4726
				public CoreCLR.V60.MethodDescChunk.Flags m_flagsAndTokenRange;

				// Token: 0x02000552 RID: 1362
				[Flags]
				public enum Flags : ushort
				{
					// Token: 0x04001278 RID: 4728
					TokenRangeMask = 1023,
					// Token: 0x04001279 RID: 4729
					HasCompactEntrypoints = 16384,
					// Token: 0x0400127A RID: 4730
					IsZapped = 32768
				}
			}

			// Token: 0x02000553 RID: 1363
			[FatInterface]
			public struct StoredSigMethodDescPtr
			{
				// Token: 0x170006A3 RID: 1699
				// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x00061F34 File Offset: 0x00060134
				[Nullable(1)]
				public static IntPtr[] CurrentVtable
				{
					[NullableContext(1)]
					get;
				} = ((IntPtr.Size == 8) ? CoreCLR.V60.StoredSigMethodDesc_64.FatVtable_ : CoreCLR.V60.StoredSigMethodDesc_32.FatVtable_);

				// Token: 0x170006A4 RID: 1700
				// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x00061F3B File Offset: 0x0006013B
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(CoreCLR.V60.StoredSigMethodDesc_64) : sizeof(CoreCLR.V60.StoredSigMethodDesc_32));

				// Token: 0x06001DD7 RID: 7639 RVA: 0x00061F44 File Offset: 0x00060144
				private unsafe void* GetPSig()
				{
					delegate*<void*, void*> system.Void*_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(System.Void*(System.Void*), this.ptr_, system.Void*_u0020(System.Void*));
				}

				// Token: 0x170006A5 RID: 1701
				// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x00061F6B File Offset: 0x0006016B
				public unsafe void* m_pSig
				{
					[FatInterfaceIgnore]
					get
					{
						return this.GetPSig();
					}
				}

				// Token: 0x06001DD9 RID: 7641 RVA: 0x00061F74 File Offset: 0x00060174
				private unsafe uint GetCSig()
				{
					delegate*<void*, uint> system.UInt32_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(System.UInt32(System.Void*), this.ptr_, system.UInt32_u0020(System.Void*));
				}

				// Token: 0x170006A6 RID: 1702
				// (get) Token: 0x06001DDA RID: 7642 RVA: 0x00061F9B File Offset: 0x0006019B
				public uint m_cSig
				{
					[FatInterfaceIgnore]
					get
					{
						return this.GetCSig();
					}
				}

				// Token: 0x06001DDB RID: 7643 RVA: 0x00061FA3 File Offset: 0x000601A3
				public unsafe StoredSigMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x0400127D RID: 4733
				private unsafe readonly void* ptr_;

				// Token: 0x0400127E RID: 4734
				[Nullable(1)]
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x02000554 RID: 1364
			[FatInterfaceImpl(typeof(CoreCLR.V60.StoredSigMethodDescPtr))]
			public struct StoredSigMethodDesc_64
			{
				// Token: 0x06001DDD RID: 7645 RVA: 0x00061FE9 File Offset: 0x000601E9
				private unsafe void* GetPSig()
				{
					return this.m_pSig;
				}

				// Token: 0x06001DDE RID: 7646 RVA: 0x00061FF1 File Offset: 0x000601F1
				private uint GetCSig()
				{
					return this.m_cSig;
				}

				// Token: 0x170006A7 RID: 1703
				// (get) Token: 0x06001DDF RID: 7647 RVA: 0x00061FF9 File Offset: 0x000601F9
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.StoredSigMethodDesc_64.fatVtable_) == null)
						{
							array = (CoreCLR.V60.StoredSigMethodDesc_64.fatVtable_ = new IntPtr[]
							{
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetPSig_0|8_0),
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetCSig_1|8_1)
							});
						}
						return array;
					}
				}

				// Token: 0x06001DE0 RID: 7648 RVA: 0x0006202C File Offset: 0x0006022C
				[CompilerGenerated]
				internal unsafe static void* <get_FatVtable_>g__S_GetPSig_0|8_0(void* ptr__)
				{
					return ((CoreCLR.V60.StoredSigMethodDesc_64*)ptr__)->GetPSig();
				}

				// Token: 0x06001DE1 RID: 7649 RVA: 0x00062034 File Offset: 0x00060234
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetCSig_1|8_1(void* ptr__)
				{
					return ((CoreCLR.V60.StoredSigMethodDesc_64*)ptr__)->GetCSig();
				}

				// Token: 0x0400127F RID: 4735
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x04001280 RID: 4736
				public unsafe void* m_pSig;

				// Token: 0x04001281 RID: 4737
				public uint m_cSig;

				// Token: 0x04001282 RID: 4738
				public uint m_dwExtendedFlags;

				// Token: 0x04001283 RID: 4739
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000555 RID: 1365
			[FatInterfaceImpl(typeof(CoreCLR.V60.StoredSigMethodDescPtr))]
			public struct StoredSigMethodDesc_32
			{
				// Token: 0x06001DE2 RID: 7650 RVA: 0x0006203C File Offset: 0x0006023C
				private unsafe void* GetPSig()
				{
					return this.m_pSig;
				}

				// Token: 0x06001DE3 RID: 7651 RVA: 0x00062044 File Offset: 0x00060244
				private uint GetCSig()
				{
					return this.m_cSig;
				}

				// Token: 0x170006A8 RID: 1704
				// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x0006204C File Offset: 0x0006024C
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.StoredSigMethodDesc_32.fatVtable_) == null)
						{
							array = (CoreCLR.V60.StoredSigMethodDesc_32.fatVtable_ = new IntPtr[]
							{
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetPSig_0|7_0),
								(IntPtr)ldftn(<get_FatVtable_>g__S_GetCSig_1|7_1)
							});
						}
						return array;
					}
				}

				// Token: 0x06001DE5 RID: 7653 RVA: 0x0006207F File Offset: 0x0006027F
				[CompilerGenerated]
				internal unsafe static void* <get_FatVtable_>g__S_GetPSig_0|7_0(void* ptr__)
				{
					return ((CoreCLR.V60.StoredSigMethodDesc_32*)ptr__)->GetPSig();
				}

				// Token: 0x06001DE6 RID: 7654 RVA: 0x00062087 File Offset: 0x00060287
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetCSig_1|7_1(void* ptr__)
				{
					return ((CoreCLR.V60.StoredSigMethodDesc_32*)ptr__)->GetCSig();
				}

				// Token: 0x04001284 RID: 4740
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x04001285 RID: 4741
				public unsafe void* m_pSig;

				// Token: 0x04001286 RID: 4742
				public uint m_cSig;

				// Token: 0x04001287 RID: 4743
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000556 RID: 1366
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct FCallMethodDescPtr
			{
				// Token: 0x170006A9 RID: 1705
				// (get) Token: 0x06001DE7 RID: 7655 RVA: 0x0006208F File Offset: 0x0006028F
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? CoreCLR.V60.FCallMethodDesc_64.FatVtable_ : CoreCLR.V60.FCallMethodDesc_32.FatVtable_);

				// Token: 0x170006AA RID: 1706
				// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x00062096 File Offset: 0x00060296
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(CoreCLR.V60.FCallMethodDesc_64) : sizeof(CoreCLR.V60.FCallMethodDesc_32));

				// Token: 0x06001DE9 RID: 7657 RVA: 0x000620A0 File Offset: 0x000602A0
				private unsafe uint GetECallID()
				{
					delegate*<void*, uint> system.UInt32_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(System.UInt32(System.Void*), this.ptr_, system.UInt32_u0020(System.Void*));
				}

				// Token: 0x170006AB RID: 1707
				// (get) Token: 0x06001DEA RID: 7658 RVA: 0x000620C7 File Offset: 0x000602C7
				public uint m_dwECallID
				{
					[FatInterfaceIgnore]
					get
					{
						return this.GetECallID();
					}
				}

				// Token: 0x06001DEB RID: 7659 RVA: 0x000620CF File Offset: 0x000602CF
				[NullableContext(0)]
				public unsafe FCallMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x0400128A RID: 4746
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x0400128B RID: 4747
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x02000557 RID: 1367
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(CoreCLR.V60.FCallMethodDescPtr))]
			public struct FCallMethodDesc_64
			{
				// Token: 0x06001DED RID: 7661 RVA: 0x00062115 File Offset: 0x00060315
				private uint GetECallID()
				{
					return this.m_dwECallID;
				}

				// Token: 0x170006AC RID: 1708
				// (get) Token: 0x06001DEE RID: 7662 RVA: 0x0006211D File Offset: 0x0006031D
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.FCallMethodDesc_64.fatVtable_) == null)
						{
							array = (CoreCLR.V60.FCallMethodDesc_64.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetECallID_0|6_0) });
						}
						return array;
					}
				}

				// Token: 0x06001DEF RID: 7663 RVA: 0x00062142 File Offset: 0x00060342
				[NullableContext(0)]
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetECallID_0|6_0(void* ptr__)
				{
					return ((CoreCLR.V60.FCallMethodDesc_64*)ptr__)->GetECallID();
				}

				// Token: 0x0400128C RID: 4748
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x0400128D RID: 4749
				public uint m_dwECallID;

				// Token: 0x0400128E RID: 4750
				public uint m_padding;

				// Token: 0x0400128F RID: 4751
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000558 RID: 1368
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(CoreCLR.V60.FCallMethodDescPtr))]
			public struct FCallMethodDesc_32
			{
				// Token: 0x06001DF0 RID: 7664 RVA: 0x0006214A File Offset: 0x0006034A
				private uint GetECallID()
				{
					return this.m_dwECallID;
				}

				// Token: 0x170006AD RID: 1709
				// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x00062152 File Offset: 0x00060352
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.FCallMethodDesc_32.fatVtable_) == null)
						{
							array = (CoreCLR.V60.FCallMethodDesc_32.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetECallID_0|5_0) });
						}
						return array;
					}
				}

				// Token: 0x06001DF2 RID: 7666 RVA: 0x00062177 File Offset: 0x00060377
				[NullableContext(0)]
				[CompilerGenerated]
				internal unsafe static uint <get_FatVtable_>g__S_GetECallID_0|5_0(void* ptr__)
				{
					return ((CoreCLR.V60.FCallMethodDesc_32*)ptr__)->GetECallID();
				}

				// Token: 0x04001290 RID: 4752
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x04001291 RID: 4753
				public uint m_dwECallID;

				// Token: 0x04001292 RID: 4754
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000559 RID: 1369
			public struct DynamicResolver
			{
			}

			// Token: 0x0200055A RID: 1370
			[Flags]
			public enum DynamicMethodDesc_ExtendedFlags
			{
				// Token: 0x04001294 RID: 4756
				Attrs = 65535,
				// Token: 0x04001295 RID: 4757
				ILStubAttrs = 23,
				// Token: 0x04001296 RID: 4758
				MemberAccessMask = 7,
				// Token: 0x04001297 RID: 4759
				ReverseStub = 8,
				// Token: 0x04001298 RID: 4760
				Static = 16,
				// Token: 0x04001299 RID: 4761
				CALLIStub = 32,
				// Token: 0x0400129A RID: 4762
				DelegateStub = 64,
				// Token: 0x0400129B RID: 4763
				StructMarshalStub = 128,
				// Token: 0x0400129C RID: 4764
				Unbreakable = 256,
				// Token: 0x0400129D RID: 4765
				SignatureNeedsResture = 1024,
				// Token: 0x0400129E RID: 4766
				StubNeedsCOMStarted = 2048,
				// Token: 0x0400129F RID: 4767
				MulticastStub = 4096,
				// Token: 0x040012A0 RID: 4768
				UnboxingILStub = 8192,
				// Token: 0x040012A1 RID: 4769
				WrapperDelegateStub = 16384,
				// Token: 0x040012A2 RID: 4770
				UnmanagedCallersOnlyStub = 32768,
				// Token: 0x040012A3 RID: 4771
				ILStub = 65536,
				// Token: 0x040012A4 RID: 4772
				LCGMethod = 131072,
				// Token: 0x040012A5 RID: 4773
				StackArgSize = 268173312
			}

			// Token: 0x0200055B RID: 1371
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct DynamicMethodDescPtr
			{
				// Token: 0x170006AE RID: 1710
				// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x0006217F File Offset: 0x0006037F
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? CoreCLR.V60.DynamicMethodDesc_64.FatVtable_ : CoreCLR.V60.DynamicMethodDesc_32.FatVtable_);

				// Token: 0x170006AF RID: 1711
				// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x00062186 File Offset: 0x00060386
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(CoreCLR.V60.DynamicMethodDesc_64) : sizeof(CoreCLR.V60.DynamicMethodDesc_32));

				// Token: 0x06001DF5 RID: 7669 RVA: 0x00062190 File Offset: 0x00060390
				private unsafe CoreCLR.V60.DynamicMethodDesc_ExtendedFlags GetFlags()
				{
					delegate*<void*, CoreCLR.V60.DynamicMethodDesc_ExtendedFlags> monoMod.Core.Interop.CoreCLR/V60/DynamicMethodDesc_ExtendedFlags_u0020(System.Void*) = (void*)this.vtbl_[0];
					return calli(MonoMod.Core.Interop.CoreCLR/V60/DynamicMethodDesc_ExtendedFlags(System.Void*), this.ptr_, monoMod.Core.Interop.CoreCLR/V60/DynamicMethodDesc_ExtendedFlags_u0020(System.Void*));
				}

				// Token: 0x170006B0 RID: 1712
				// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x000621B7 File Offset: 0x000603B7
				public CoreCLR.V60.DynamicMethodDesc_ExtendedFlags Flags
				{
					get
					{
						return this.GetFlags();
					}
				}

				// Token: 0x06001DF7 RID: 7671 RVA: 0x000621BF File Offset: 0x000603BF
				[NullableContext(0)]
				public unsafe DynamicMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040012A8 RID: 4776
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x040012A9 RID: 4777
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x0200055C RID: 1372
			[FatInterfaceImpl(typeof(CoreCLR.V60.DynamicMethodDescPtr))]
			public struct DynamicMethodDesc_64
			{
				// Token: 0x06001DF9 RID: 7673 RVA: 0x00062205 File Offset: 0x00060405
				private CoreCLR.V60.DynamicMethodDesc_ExtendedFlags GetFlags()
				{
					return (CoreCLR.V60.DynamicMethodDesc_ExtendedFlags)this.@base.m_dwExtendedFlags;
				}

				// Token: 0x170006B1 RID: 1713
				// (get) Token: 0x06001DFA RID: 7674 RVA: 0x00062212 File Offset: 0x00060412
				public CoreCLR.V60.DynamicMethodDesc_ExtendedFlags Flags
				{
					get
					{
						return this.GetFlags();
					}
				}

				// Token: 0x170006B2 RID: 1714
				// (get) Token: 0x06001DFB RID: 7675 RVA: 0x0006221A File Offset: 0x0006041A
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.DynamicMethodDesc_64.fatVtable_) == null)
						{
							array = (CoreCLR.V60.DynamicMethodDesc_64.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetFlags_0|8_0) });
						}
						return array;
					}
				}

				// Token: 0x06001DFC RID: 7676 RVA: 0x00062212 File Offset: 0x00060412
				[CompilerGenerated]
				internal unsafe static CoreCLR.V60.DynamicMethodDesc_ExtendedFlags <get_FatVtable_>g__S_GetFlags_0|8_0(void* ptr__)
				{
					return ((CoreCLR.V60.DynamicMethodDesc_64*)ptr__)->GetFlags();
				}

				// Token: 0x040012AA RID: 4778
				public CoreCLR.V60.StoredSigMethodDesc_64 @base;

				// Token: 0x040012AB RID: 4779
				public unsafe byte* m_pszMethodName;

				// Token: 0x040012AC RID: 4780
				public unsafe CoreCLR.V60.DynamicResolver* m_pResolver;

				// Token: 0x040012AD RID: 4781
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200055D RID: 1373
			[FatInterfaceImpl(typeof(CoreCLR.V60.DynamicMethodDescPtr))]
			public struct DynamicMethodDesc_32
			{
				// Token: 0x06001DFD RID: 7677 RVA: 0x0006223F File Offset: 0x0006043F
				private CoreCLR.V60.DynamicMethodDesc_ExtendedFlags GetFlags()
				{
					return (CoreCLR.V60.DynamicMethodDesc_ExtendedFlags)this.m_dwExtendedFlags;
				}

				// Token: 0x170006B3 RID: 1715
				// (get) Token: 0x06001DFE RID: 7678 RVA: 0x00062247 File Offset: 0x00060447
				public CoreCLR.V60.DynamicMethodDesc_ExtendedFlags Flags
				{
					get
					{
						return this.GetFlags();
					}
				}

				// Token: 0x170006B4 RID: 1716
				// (get) Token: 0x06001DFF RID: 7679 RVA: 0x0006224F File Offset: 0x0006044F
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.DynamicMethodDesc_32.fatVtable_) == null)
						{
							array = (CoreCLR.V60.DynamicMethodDesc_32.fatVtable_ = new IntPtr[] { (IntPtr)ldftn(<get_FatVtable_>g__S_GetFlags_0|9_0) });
						}
						return array;
					}
				}

				// Token: 0x06001E00 RID: 7680 RVA: 0x00062247 File Offset: 0x00060447
				[CompilerGenerated]
				internal unsafe static CoreCLR.V60.DynamicMethodDesc_ExtendedFlags <get_FatVtable_>g__S_GetFlags_0|9_0(void* ptr__)
				{
					return ((CoreCLR.V60.DynamicMethodDesc_32*)ptr__)->GetFlags();
				}

				// Token: 0x040012AE RID: 4782
				public CoreCLR.V60.StoredSigMethodDesc_32 @base;

				// Token: 0x040012AF RID: 4783
				public unsafe byte* m_pszMethodName;

				// Token: 0x040012B0 RID: 4784
				public unsafe CoreCLR.V60.DynamicResolver* m_pResolver;

				// Token: 0x040012B1 RID: 4785
				public uint m_dwExtendedFlags;

				// Token: 0x040012B2 RID: 4786
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200055E RID: 1374
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct ArrayMethodDescPtr
			{
				// Token: 0x170006B5 RID: 1717
				// (get) Token: 0x06001E01 RID: 7681 RVA: 0x00062274 File Offset: 0x00060474
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? CoreCLR.V60.ArrayMethodDesc_64.FatVtable_ : CoreCLR.V60.ArrayMethodDesc_32.FatVtable_);

				// Token: 0x170006B6 RID: 1718
				// (get) Token: 0x06001E02 RID: 7682 RVA: 0x0006227B File Offset: 0x0006047B
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(CoreCLR.V60.ArrayMethodDesc_64) : sizeof(CoreCLR.V60.ArrayMethodDesc_32));

				// Token: 0x06001E03 RID: 7683 RVA: 0x00062282 File Offset: 0x00060482
				[NullableContext(0)]
				public unsafe ArrayMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040012B5 RID: 4789
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x040012B6 RID: 4790
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x0200055F RID: 1375
			public enum ArrayFunc
			{
				// Token: 0x040012B8 RID: 4792
				Get,
				// Token: 0x040012B9 RID: 4793
				Set,
				// Token: 0x040012BA RID: 4794
				Address,
				// Token: 0x040012BB RID: 4795
				Ctor
			}

			// Token: 0x02000560 RID: 1376
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(CoreCLR.V60.ArrayMethodDescPtr))]
			public struct ArrayMethodDesc_64
			{
				// Token: 0x170006B7 RID: 1719
				// (get) Token: 0x06001E05 RID: 7685 RVA: 0x000622C8 File Offset: 0x000604C8
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.ArrayMethodDesc_64.fatVtable_) == null)
						{
							array = (CoreCLR.V60.ArrayMethodDesc_64.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040012BC RID: 4796
				public CoreCLR.V60.StoredSigMethodDesc_64 @base;

				// Token: 0x040012BD RID: 4797
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000561 RID: 1377
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(CoreCLR.V60.ArrayMethodDescPtr))]
			public struct ArrayMethodDesc_32
			{
				// Token: 0x170006B8 RID: 1720
				// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000622DF File Offset: 0x000604DF
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.ArrayMethodDesc_32.fatVtable_) == null)
						{
							array = (CoreCLR.V60.ArrayMethodDesc_32.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040012BE RID: 4798
				public CoreCLR.V60.StoredSigMethodDesc_32 @base;

				// Token: 0x040012BF RID: 4799
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x02000562 RID: 1378
			public struct NDirectWriteableData
			{
			}

			// Token: 0x02000563 RID: 1379
			[Flags]
			public enum NDirectMethodDesc_Flags : ushort
			{
				// Token: 0x040012C1 RID: 4801
				EarlyBound = 1,
				// Token: 0x040012C2 RID: 4802
				HasSuppressUnmanagedCodeAccess = 2,
				// Token: 0x040012C3 RID: 4803
				DefaultDllImportSearchPathIsCached = 4,
				// Token: 0x040012C4 RID: 4804
				IsMarshalingRequiredCached = 16,
				// Token: 0x040012C5 RID: 4805
				CachedMarshalingRequired = 32,
				// Token: 0x040012C6 RID: 4806
				NativeAnsi = 64,
				// Token: 0x040012C7 RID: 4807
				LastError = 128,
				// Token: 0x040012C8 RID: 4808
				NativeNoMangle = 256,
				// Token: 0x040012C9 RID: 4809
				VarArgs = 512,
				// Token: 0x040012CA RID: 4810
				StdCall = 1024,
				// Token: 0x040012CB RID: 4811
				ThisCall = 2048,
				// Token: 0x040012CC RID: 4812
				IsQCall = 4096,
				// Token: 0x040012CD RID: 4813
				DefaultDllImportSearchPathsStatus = 8192,
				// Token: 0x040012CE RID: 4814
				NDirectPopulated = 32768
			}

			// Token: 0x02000564 RID: 1380
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct NDirectMethodDescPtr
			{
				// Token: 0x170006B9 RID: 1721
				// (get) Token: 0x06001E07 RID: 7687 RVA: 0x000622F6 File Offset: 0x000604F6
				public static IntPtr[] CurrentVtable { get; } = ((PlatformDetection.Architecture == ArchitectureKind.x86) ? CoreCLR.V60.NDirectMethodDesc_x86.FatVtable_ : CoreCLR.V60.NDirectMethodDesc_other.FatVtable_);

				// Token: 0x170006BA RID: 1722
				// (get) Token: 0x06001E08 RID: 7688 RVA: 0x000622FD File Offset: 0x000604FD
				public static int CurrentSize { get; } = ((PlatformDetection.Architecture == ArchitectureKind.x86) ? sizeof(CoreCLR.V60.NDirectMethodDesc_x86) : sizeof(CoreCLR.V60.NDirectMethodDesc_other));

				// Token: 0x06001E09 RID: 7689 RVA: 0x00062304 File Offset: 0x00060504
				[NullableContext(0)]
				public unsafe NDirectMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040012D1 RID: 4817
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x040012D2 RID: 4818
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x02000565 RID: 1381
			[FatInterfaceImpl(typeof(CoreCLR.V60.NDirectMethodDescPtr))]
			public struct NDirectMethodDesc_other
			{
				// Token: 0x170006BB RID: 1723
				// (get) Token: 0x06001E0B RID: 7691 RVA: 0x0006234A File Offset: 0x0006054A
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.NDirectMethodDesc_other.fatVtable_) == null)
						{
							array = (CoreCLR.V60.NDirectMethodDesc_other.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040012D3 RID: 4819
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x040012D4 RID: 4820
				private CoreCLR.V60.NDirectMethodDesc_other.NDirect ndirect;

				// Token: 0x040012D5 RID: 4821
				[Nullable(2)]
				private static IntPtr[] fatVtable_;

				// Token: 0x02000566 RID: 1382
				public struct NDirect
				{
					// Token: 0x040012D6 RID: 4822
					public unsafe void* m_pNativeNDirectTarget;

					// Token: 0x040012D7 RID: 4823
					public unsafe byte* m_pszEntrypointName;

					// Token: 0x040012D8 RID: 4824
					[NativeInteger]
					public UIntPtr union_pszLibName_dwECallID;

					// Token: 0x040012D9 RID: 4825
					public unsafe CoreCLR.V60.NDirectWriteableData* m_pWriteableData;

					// Token: 0x040012DA RID: 4826
					public unsafe void* m_pImportThunkGlue;

					// Token: 0x040012DB RID: 4827
					public uint m_DefaultDllImportSearchPathsAttributeValue;

					// Token: 0x040012DC RID: 4828
					public CoreCLR.V60.NDirectMethodDesc_Flags m_wFlags;

					// Token: 0x040012DD RID: 4829
					public unsafe CoreCLR.V60.MethodDesc* m_pStubMD;
				}
			}

			// Token: 0x02000567 RID: 1383
			[FatInterfaceImpl(typeof(CoreCLR.V60.NDirectMethodDescPtr))]
			public struct NDirectMethodDesc_x86
			{
				// Token: 0x170006BC RID: 1724
				// (get) Token: 0x06001E0C RID: 7692 RVA: 0x00062361 File Offset: 0x00060561
				[Nullable(1)]
				public static IntPtr[] FatVtable_
				{
					[NullableContext(1)]
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.NDirectMethodDesc_x86.fatVtable_) == null)
						{
							array = (CoreCLR.V60.NDirectMethodDesc_x86.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040012DE RID: 4830
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x040012DF RID: 4831
				private CoreCLR.V60.NDirectMethodDesc_x86.NDirect ndirect;

				// Token: 0x040012E0 RID: 4832
				[Nullable(2)]
				private static IntPtr[] fatVtable_;

				// Token: 0x02000568 RID: 1384
				public struct NDirect
				{
					// Token: 0x040012E1 RID: 4833
					public unsafe void* m_pNativeNDirectTarget;

					// Token: 0x040012E2 RID: 4834
					public unsafe byte* m_pszEntrypointName;

					// Token: 0x040012E3 RID: 4835
					[NativeInteger]
					public UIntPtr union_pszLibName_dwECallID;

					// Token: 0x040012E4 RID: 4836
					public unsafe CoreCLR.V60.NDirectWriteableData* m_pWriteableData;

					// Token: 0x040012E5 RID: 4837
					public unsafe void* m_pImportThunkGlue;

					// Token: 0x040012E6 RID: 4838
					public uint m_DefaultDllImportSearchPathsAttributeValue;

					// Token: 0x040012E7 RID: 4839
					public CoreCLR.V60.NDirectMethodDesc_Flags m_wFlags;

					// Token: 0x040012E8 RID: 4840
					public ushort m_cbStackArgumentSize;

					// Token: 0x040012E9 RID: 4841
					public unsafe CoreCLR.V60.MethodDesc* m_pStubMD;
				}
			}

			// Token: 0x02000569 RID: 1385
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterface]
			public struct EEImplMethodDescPtr
			{
				// Token: 0x170006BD RID: 1725
				// (get) Token: 0x06001E0D RID: 7693 RVA: 0x00062378 File Offset: 0x00060578
				public static IntPtr[] CurrentVtable { get; } = ((IntPtr.Size == 8) ? CoreCLR.V60.EEImplMethodDesc_64.FatVtable_ : CoreCLR.V60.EEImplMethodDesc_32.FatVtable_);

				// Token: 0x170006BE RID: 1726
				// (get) Token: 0x06001E0E RID: 7694 RVA: 0x0006237F File Offset: 0x0006057F
				public static int CurrentSize { get; } = ((IntPtr.Size == 8) ? sizeof(CoreCLR.V60.EEImplMethodDesc_64) : sizeof(CoreCLR.V60.EEImplMethodDesc_32));

				// Token: 0x06001E0F RID: 7695 RVA: 0x00062386 File Offset: 0x00060586
				[NullableContext(0)]
				public unsafe EEImplMethodDescPtr(void* ptr, [Nullable(1)] IntPtr[] vtbl)
				{
					this.ptr_ = ptr;
					this.vtbl_ = vtbl;
				}

				// Token: 0x040012EC RID: 4844
				[Nullable(0)]
				private unsafe readonly void* ptr_;

				// Token: 0x040012ED RID: 4845
				private readonly IntPtr[] vtbl_;
			}

			// Token: 0x0200056A RID: 1386
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(CoreCLR.V60.EEImplMethodDescPtr))]
			public struct EEImplMethodDesc_64
			{
				// Token: 0x170006BF RID: 1727
				// (get) Token: 0x06001E11 RID: 7697 RVA: 0x000623CC File Offset: 0x000605CC
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.EEImplMethodDesc_64.fatVtable_) == null)
						{
							array = (CoreCLR.V60.EEImplMethodDesc_64.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040012EE RID: 4846
				public CoreCLR.V60.StoredSigMethodDesc_64 @base;

				// Token: 0x040012EF RID: 4847
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200056B RID: 1387
			[NullableContext(1)]
			[Nullable(0)]
			[FatInterfaceImpl(typeof(CoreCLR.V60.EEImplMethodDescPtr))]
			public struct EEImplMethodDesc_32
			{
				// Token: 0x170006C0 RID: 1728
				// (get) Token: 0x06001E12 RID: 7698 RVA: 0x000623E3 File Offset: 0x000605E3
				public static IntPtr[] FatVtable_
				{
					get
					{
						IntPtr[] array;
						if ((array = CoreCLR.V60.EEImplMethodDesc_32.fatVtable_) == null)
						{
							array = (CoreCLR.V60.EEImplMethodDesc_32.fatVtable_ = new IntPtr[0]);
						}
						return array;
					}
				}

				// Token: 0x040012F0 RID: 4848
				public CoreCLR.V60.StoredSigMethodDesc_32 @base;

				// Token: 0x040012F1 RID: 4849
				[Nullable(2)]
				private static IntPtr[] fatVtable_;
			}

			// Token: 0x0200056C RID: 1388
			public struct ComPlusCallMethodDesc
			{
				// Token: 0x040012F2 RID: 4850
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x040012F3 RID: 4851
				public unsafe void* m_pComPlusCallInfo;
			}

			// Token: 0x0200056D RID: 1389
			public struct InstantiatedMethodDesc
			{
				// Token: 0x170006C1 RID: 1729
				// (get) Token: 0x06001E13 RID: 7699 RVA: 0x000623FA File Offset: 0x000605FA
				public bool IMD_HasMethodInstantiation
				{
					get
					{
						return this.IMD_IsGenericMethodDefinition || this.m_pPerInstInfo != null;
					}
				}

				// Token: 0x170006C2 RID: 1730
				// (get) Token: 0x06001E14 RID: 7700 RVA: 0x00062413 File Offset: 0x00060613
				public bool IMD_IsGenericMethodDefinition
				{
					get
					{
						return (this.m_wFlags2 & CoreCLR.V60.InstantiatedMethodDesc.Flags.KindMask) == CoreCLR.V60.InstantiatedMethodDesc.Flags.GenericMethodDefinition;
					}
				}

				// Token: 0x170006C3 RID: 1731
				// (get) Token: 0x06001E15 RID: 7701 RVA: 0x00062420 File Offset: 0x00060620
				public bool IMD_IsWrapperStubWithInstantiations
				{
					get
					{
						return (this.m_wFlags2 & CoreCLR.V60.InstantiatedMethodDesc.Flags.KindMask) == CoreCLR.V60.InstantiatedMethodDesc.Flags.WrapperStubWithInstantiations;
					}
				}

				// Token: 0x06001E16 RID: 7702 RVA: 0x0006242D File Offset: 0x0006062D
				public unsafe CoreCLR.V60.MethodDesc* IMD_GetWrappedMethodDesc()
				{
					Helpers.Assert(this.IMD_IsWrapperStubWithInstantiations, null, "IMD_IsWrapperStubWithInstantiations");
					return (CoreCLR.V60.MethodDesc*)this.union_pDictLayout_pWrappedMethodDesc;
				}

				// Token: 0x040012F4 RID: 4852
				public CoreCLR.V60.MethodDesc @base;

				// Token: 0x040012F5 RID: 4853
				public unsafe void* union_pDictLayout_pWrappedMethodDesc;

				// Token: 0x040012F6 RID: 4854
				public unsafe CoreCLR.V60.Dictionary* m_pPerInstInfo;

				// Token: 0x040012F7 RID: 4855
				public CoreCLR.V60.InstantiatedMethodDesc.Flags m_wFlags2;

				// Token: 0x040012F8 RID: 4856
				public ushort m_wNumGenericArgs;

				// Token: 0x0200056E RID: 1390
				[Flags]
				public enum Flags : ushort
				{
					// Token: 0x040012FA RID: 4858
					KindMask = 7,
					// Token: 0x040012FB RID: 4859
					GenericMethodDefinition = 0,
					// Token: 0x040012FC RID: 4860
					UnsharedMethodInstantiation = 1,
					// Token: 0x040012FD RID: 4861
					SharedMethodInstantiation = 2,
					// Token: 0x040012FE RID: 4862
					WrapperStubWithInstantiations = 3,
					// Token: 0x040012FF RID: 4863
					EnCAddedMethod = 7,
					// Token: 0x04001300 RID: 4864
					Unrestored = 8,
					// Token: 0x04001301 RID: 4865
					HasComPlusCallInfo = 16
				}
			}

			// Token: 0x0200056F RID: 1391
			public struct Dictionary
			{
			}

			// Token: 0x02000570 RID: 1392
			public struct Module
			{
			}

			// Token: 0x02000571 RID: 1393
			public struct MethodTableWriteableData
			{
			}

			// Token: 0x02000572 RID: 1394
			public struct VTableIndir2_t
			{
				// Token: 0x170006C4 RID: 1732
				// (get) Token: 0x06001E17 RID: 7703 RVA: 0x00062446 File Offset: 0x00060646
				public unsafe void* Value
				{
					get
					{
						return this.pCode;
					}
				}

				// Token: 0x04001302 RID: 4866
				public unsafe void* pCode;
			}

			// Token: 0x02000573 RID: 1395
			public struct VTableIndir_t
			{
				// Token: 0x04001303 RID: 4867
				public unsafe CoreCLR.V60.VTableIndir2_t* Value;
			}

			// Token: 0x02000574 RID: 1396
			private static class MultipurposeSlotHelpers
			{
				// Token: 0x06001E18 RID: 7704 RVA: 0x00062450 File Offset: 0x00060650
				public unsafe static byte OffsetOfMp1()
				{
					CoreCLR.V60.MethodTable methodTable = default(CoreCLR.V60.MethodTable);
					return (byte)((long)((byte*)(&methodTable.union_pPerInstInfo_ElementTypeHnd_pMultipurposeSlot1) - (byte*)(&methodTable)));
				}

				// Token: 0x06001E19 RID: 7705 RVA: 0x00062478 File Offset: 0x00060678
				public unsafe static byte OffsetOfMp2()
				{
					CoreCLR.V60.MethodTable methodTable = default(CoreCLR.V60.MethodTable);
					return (byte)((long)((byte*)(&methodTable.union_p_InterfaceMap_pMultipurposeSlot2) - (byte*)(&methodTable)));
				}

				// Token: 0x06001E1A RID: 7706 RVA: 0x0006249D File Offset: 0x0006069D
				public unsafe static byte RegularOffset(int index)
				{
					return (byte)(sizeof(CoreCLR.V60.MethodTable) + index * IntPtr.Size - 2 * IntPtr.Size);
				}
			}

			// Token: 0x02000575 RID: 1397
			public struct MethodTable
			{
				// Token: 0x06001E1B RID: 7707 RVA: 0x000624B8 File Offset: 0x000606B8
				public unsafe CoreCLR.V60.MethodTable* GetCanonicalMethodTable()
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

				// Token: 0x06001E1C RID: 7708 RVA: 0x000624E4 File Offset: 0x000606E4
				public unsafe CoreCLR.V60.MethodDesc* GetParallelMethodDesc(CoreCLR.V60.MethodDesc* pDefMD)
				{
					return this.GetMethodDescForSlot((uint)pDefMD->SlotNumber);
				}

				// Token: 0x170006C5 RID: 1733
				// (get) Token: 0x06001E1D RID: 7709 RVA: 0x000624F2 File Offset: 0x000606F2
				public bool IsInterface
				{
					get
					{
						return (this.m_dwFlags & 983040U) == 786432U;
					}
				}

				// Token: 0x06001E1E RID: 7710 RVA: 0x00062507 File Offset: 0x00060707
				public unsafe CoreCLR.V60.MethodDesc* GetMethodDescForSlot(uint slotNumber)
				{
					if (this.IsInterface)
					{
						this.GetNumVirtuals();
					}
					throw new NotImplementedException();
				}

				// Token: 0x06001E1F RID: 7711 RVA: 0x00062520 File Offset: 0x00060720
				public unsafe void* GetRestoredSlot(uint slotNumber)
				{
					CoreCLR.V60.MethodTable* ptr = (CoreCLR.V60.MethodTable*)Unsafe.AsPointer<CoreCLR.V60.MethodTable>(ref this);
					void* slot;
					for (;;)
					{
						ptr = ptr->GetCanonicalMethodTable();
						slot = ptr->GetSlot(slotNumber);
						if (slot != null)
						{
							break;
						}
						ptr = ptr->GetParentMethodTable();
					}
					return slot;
				}

				// Token: 0x170006C6 RID: 1734
				// (get) Token: 0x06001E20 RID: 7712 RVA: 0x00062552 File Offset: 0x00060752
				public bool HasIndirectParent
				{
					get
					{
						return (this.m_dwFlags & 8388608U) > 0U;
					}
				}

				// Token: 0x06001E21 RID: 7713 RVA: 0x00062564 File Offset: 0x00060764
				public unsafe CoreCLR.V60.MethodTable* GetParentMethodTable()
				{
					void* pParentMethodTable = this.m_pParentMethodTable;
					if (this.HasIndirectParent)
					{
						return *(IntPtr*)pParentMethodTable;
					}
					return (CoreCLR.V60.MethodTable*)pParentMethodTable;
				}

				// Token: 0x06001E22 RID: 7714 RVA: 0x00062584 File Offset: 0x00060784
				public unsafe void* GetSlot(uint slotNumber)
				{
					IntPtr slotPtrRaw = this.GetSlotPtrRaw(slotNumber);
					if (slotNumber < (uint)this.GetNumVirtuals())
					{
						return slotPtrRaw.Value;
					}
					if ((this.m_wFlags2 & CoreCLR.V60.MethodTable.Flags2.IsZapped) != ~(CoreCLR.V60.MethodTable.Flags2.MultipurposeSlotsMask | CoreCLR.V60.MethodTable.Flags2.IsZapped | CoreCLR.V60.MethodTable.Flags2.IsPreRestored | CoreCLR.V60.MethodTable.Flags2.HasModuleDependencies | CoreCLR.V60.MethodTable.Flags2.IsIntrinsicType | CoreCLR.V60.MethodTable.Flags2.RequiresDispatchTokenFat | CoreCLR.V60.MethodTable.Flags2.HasCctor | CoreCLR.V60.MethodTable.Flags2.HasVirtualStaticMethods | CoreCLR.V60.MethodTable.Flags2.REquiresAlign8 | CoreCLR.V60.MethodTable.Flags2.HasBoxedRegularStatics | CoreCLR.V60.MethodTable.Flags2.HasSingleNonVirtualSlot | CoreCLR.V60.MethodTable.Flags2.DependsOnEquivalentOrForwardedStructs) && slotNumber >= (uint)this.GetNumVirtuals())
					{
						return slotPtrRaw.Value;
					}
					return *slotPtrRaw;
				}

				// Token: 0x06001E23 RID: 7715 RVA: 0x000625C8 File Offset: 0x000607C8
				[return: NativeInteger]
				public unsafe IntPtr GetSlotPtrRaw(uint slotNum)
				{
					if (slotNum < (uint)this.GetNumVirtuals())
					{
						uint indexOfVtableIndirection = CoreCLR.V60.MethodTable.GetIndexOfVtableIndirection(slotNum);
						return CoreCLR.V60.MethodTable.VTableIndir_t__GetValueMaybeNullAtPtr(this.GetVtableIndirections() + (ulong)indexOfVtableIndirection * (ulong)((long)sizeof(CoreCLR.V60.VTableIndir_t)) / (ulong)sizeof(CoreCLR.V60.VTableIndir_t)) + (ulong)CoreCLR.V60.MethodTable.GetIndexAfterVtableIndirection(slotNum) * (ulong)((long)sizeof(CoreCLR.V60.VTableIndir2_t)) / (ulong)sizeof(CoreCLR.V60.VTableIndir2_t);
					}
					if (this.HasSingleNonVirtualSlot)
					{
						return this.GetNonVirtualSlotsPtr();
					}
					return this.GetNonVirtualSlotsArray() + (ulong)(slotNum - (uint)this.GetNumVirtuals()) * (ulong)((long)sizeof(void**)) / (ulong)sizeof(void**);
				}

				// Token: 0x06001E24 RID: 7716 RVA: 0x00062637 File Offset: 0x00060837
				public ushort GetNumVirtuals()
				{
					return this.m_wNumVirtuals;
				}

				// Token: 0x06001E25 RID: 7717 RVA: 0x0006263F File Offset: 0x0006083F
				public static uint GetIndexOfVtableIndirection(uint slotNum)
				{
					return slotNum >> 3;
				}

				// Token: 0x06001E26 RID: 7718 RVA: 0x00062644 File Offset: 0x00060844
				public unsafe CoreCLR.V60.VTableIndir_t* GetVtableIndirections()
				{
					return (CoreCLR.V60.VTableIndir_t*)((byte*)Unsafe.AsPointer<CoreCLR.V60.MethodTable>(ref this) + sizeof(CoreCLR.V60.MethodTable));
				}

				// Token: 0x06001E27 RID: 7719 RVA: 0x000190F4 File Offset: 0x000172F4
				public unsafe static CoreCLR.V60.VTableIndir2_t* VTableIndir_t__GetValueMaybeNullAtPtr([NativeInteger] IntPtr @base)
				{
					return @base;
				}

				// Token: 0x06001E28 RID: 7720 RVA: 0x00062653 File Offset: 0x00060853
				public static uint GetIndexAfterVtableIndirection(uint slotNum)
				{
					return slotNum & 7U;
				}

				// Token: 0x170006C7 RID: 1735
				// (get) Token: 0x06001E29 RID: 7721 RVA: 0x00062658 File Offset: 0x00060858
				public bool HasSingleNonVirtualSlot
				{
					get
					{
						return this.m_wFlags2.Has(CoreCLR.V60.MethodTable.Flags2.HasSingleNonVirtualSlot);
					}
				}

				// Token: 0x06001E2A RID: 7722 RVA: 0x0006266C File Offset: 0x0006086C
				[NullableContext(1)]
				[MultipurposeSlotOffsetTable(3, typeof(CoreCLR.V60.MultipurposeSlotHelpers))]
				private static byte[] GetNonVirtualSlotsOffsets()
				{
					return new byte[]
					{
						CoreCLR.V60.MultipurposeSlotHelpers.OffsetOfMp1(),
						CoreCLR.V60.MultipurposeSlotHelpers.OffsetOfMp2(),
						CoreCLR.V60.MultipurposeSlotHelpers.OffsetOfMp1(),
						CoreCLR.V60.MultipurposeSlotHelpers.RegularOffset(2),
						CoreCLR.V60.MultipurposeSlotHelpers.OffsetOfMp2(),
						CoreCLR.V60.MultipurposeSlotHelpers.RegularOffset(2),
						CoreCLR.V60.MultipurposeSlotHelpers.RegularOffset(2),
						CoreCLR.V60.MultipurposeSlotHelpers.RegularOffset(3)
					};
				}

				// Token: 0x06001E2B RID: 7723 RVA: 0x000626C3 File Offset: 0x000608C3
				[return: NativeInteger]
				public IntPtr GetNonVirtualSlotsPtr()
				{
					return this.GetMultipurposeSlotPtr(CoreCLR.V60.MethodTable.Flags2.HasNonVirtualSlots, CoreCLR.V60.MethodTable.c_NonVirtualSlotsOffsets);
				}

				// Token: 0x06001E2C RID: 7724 RVA: 0x000626D4 File Offset: 0x000608D4
				[NullableContext(1)]
				[return: NativeInteger]
				public unsafe IntPtr GetMultipurposeSlotPtr(CoreCLR.V60.MethodTable.Flags2 flag, byte[] offsets)
				{
					IntPtr intPtr = (IntPtr)((UIntPtr)offsets[(int)(this.m_wFlags2 & (flag - 1))]);
					if (intPtr >= (IntPtr)sizeof(CoreCLR.V60.MethodTable))
					{
						intPtr += (IntPtr)((UIntPtr)this.GetNumVTableIndirections() * (UIntPtr)((IntPtr)sizeof(CoreCLR.V60.VTableIndir_t)));
					}
					return (byte*)Unsafe.AsPointer<CoreCLR.V60.MethodTable>(ref this) + intPtr;
				}

				// Token: 0x06001E2D RID: 7725 RVA: 0x00062713 File Offset: 0x00060913
				public unsafe void*** GetNonVirtualSlotsArray()
				{
					return this.GetNonVirtualSlotsPtr();
				}

				// Token: 0x06001E2E RID: 7726 RVA: 0x0006271B File Offset: 0x0006091B
				public uint GetNumVTableIndirections()
				{
					return CoreCLR.V60.MethodTable.GetNumVtableIndirections((uint)this.GetNumVirtuals());
				}

				// Token: 0x06001E2F RID: 7727 RVA: 0x00062728 File Offset: 0x00060928
				public static uint GetNumVtableIndirections(uint numVirtuals)
				{
					return numVirtuals + 7U >> 3;
				}

				// Token: 0x04001304 RID: 4868
				public uint m_dwFlags;

				// Token: 0x04001305 RID: 4869
				public uint m_BaseSize;

				// Token: 0x04001306 RID: 4870
				public CoreCLR.V60.MethodTable.Flags2 m_wFlags2;

				// Token: 0x04001307 RID: 4871
				public ushort m_wToken;

				// Token: 0x04001308 RID: 4872
				public ushort m_wNumVirtuals;

				// Token: 0x04001309 RID: 4873
				public ushort m_wNumInterfaces;

				// Token: 0x0400130A RID: 4874
				private unsafe void* m_pParentMethodTable;

				// Token: 0x0400130B RID: 4875
				public unsafe CoreCLR.V60.Module* m_pLoaderModule;

				// Token: 0x0400130C RID: 4876
				public unsafe CoreCLR.V60.MethodTableWriteableData* m_pWriteableData;

				// Token: 0x0400130D RID: 4877
				public unsafe void* union_pEEClass_pCanonMT;

				// Token: 0x0400130E RID: 4878
				public unsafe void* union_pPerInstInfo_ElementTypeHnd_pMultipurposeSlot1;

				// Token: 0x0400130F RID: 4879
				public unsafe void* union_p_InterfaceMap_pMultipurposeSlot2;

				// Token: 0x04001310 RID: 4880
				public const int VTABLE_SLOTS_PER_CHUNK = 8;

				// Token: 0x04001311 RID: 4881
				public const int VTABLE_SLOTS_PER_CHUNK_LOG2 = 3;

				// Token: 0x04001312 RID: 4882
				[Nullable(1)]
				private static readonly byte[] c_NonVirtualSlotsOffsets = CoreCLR.V60.MethodTable.GetNonVirtualSlotsOffsets();

				// Token: 0x02000576 RID: 1398
				[Flags]
				public enum Flags2 : ushort
				{
					// Token: 0x04001314 RID: 4884
					MultipurposeSlotsMask = 31,
					// Token: 0x04001315 RID: 4885
					HasPerInstInfo = 1,
					// Token: 0x04001316 RID: 4886
					HasInterfaceMap = 2,
					// Token: 0x04001317 RID: 4887
					HasDispatchMapSlot = 4,
					// Token: 0x04001318 RID: 4888
					HasNonVirtualSlots = 8,
					// Token: 0x04001319 RID: 4889
					HasModuleOverride = 16,
					// Token: 0x0400131A RID: 4890
					IsZapped = 32,
					// Token: 0x0400131B RID: 4891
					IsPreRestored = 64,
					// Token: 0x0400131C RID: 4892
					HasModuleDependencies = 128,
					// Token: 0x0400131D RID: 4893
					IsIntrinsicType = 256,
					// Token: 0x0400131E RID: 4894
					RequiresDispatchTokenFat = 512,
					// Token: 0x0400131F RID: 4895
					HasCctor = 1024,
					// Token: 0x04001320 RID: 4896
					HasVirtualStaticMethods = 2048,
					// Token: 0x04001321 RID: 4897
					REquiresAlign8 = 4096,
					// Token: 0x04001322 RID: 4898
					HasBoxedRegularStatics = 8192,
					// Token: 0x04001323 RID: 4899
					HasSingleNonVirtualSlot = 16384,
					// Token: 0x04001324 RID: 4900
					DependsOnEquivalentOrForwardedStructs = 32768
				}

				// Token: 0x02000577 RID: 1399
				public enum UnionLowBits
				{
					// Token: 0x04001326 RID: 4902
					EEClass,
					// Token: 0x04001327 RID: 4903
					Invalid,
					// Token: 0x04001328 RID: 4904
					MethodTable,
					// Token: 0x04001329 RID: 4905
					Indirection
				}
			}
		}

		// Token: 0x02000578 RID: 1400
		public readonly struct InvokeAllocMemPtr
		{
			// Token: 0x06001E31 RID: 7729 RVA: 0x0006273B File Offset: 0x0006093B
			public unsafe InvokeAllocMemPtr(delegate*<IntPtr, IntPtr, CoreCLR.V70.AllocMemArgs*, void> ptr)
			{
				this.methodPtr = (IntPtr)ptr;
			}

			// Token: 0x170006C8 RID: 1736
			// (get) Token: 0x06001E32 RID: 7730 RVA: 0x00062749 File Offset: 0x00060949
			public unsafe delegate*<IntPtr, IntPtr, CoreCLR.V70.AllocMemArgs*, void> InvokeAllocMem
			{
				get
				{
					return (void*)this.methodPtr;
				}
			}

			// Token: 0x0400132A RID: 4906
			private readonly IntPtr methodPtr;
		}

		// Token: 0x02000579 RID: 1401
		public class V70 : CoreCLR.V60
		{
			// Token: 0x170006C9 RID: 1737
			// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00062756 File Offset: 0x00060956
			public static CoreCLR.InvokeAllocMemPtr InvokeAllocMemPtr
			{
				get
				{
					return new CoreCLR.InvokeAllocMemPtr(ldftn(InvokeAllocMem));
				}
			}

			// Token: 0x06001E34 RID: 7732 RVA: 0x00062764 File Offset: 0x00060964
			public unsafe static void InvokeAllocMem(IntPtr functionPtr, IntPtr thisPtr, CoreCLR.V70.AllocMemArgs* args)
			{
				if (functionPtr == IntPtr.Zero)
				{
					return;
				}
				delegate* unmanaged[Thiscall]<IntPtr, CoreCLR.V70.AllocMemArgs*, void> system.Void_u0020(System.IntPtr,MonoMod.Core.Interop.CoreCLR/V70/AllocMemArgs*) = (void*)functionPtr;
				delegate* unmanaged[Thiscall]<IntPtr, CoreCLR.V70.AllocMemArgs*, void> system.Void_u0020(System.IntPtr,MonoMod.Core.Interop.CoreCLR/V70/AllocMemArgs*)2 = system.Void_u0020(System.IntPtr,MonoMod.Core.Interop.CoreCLR/V70/AllocMemArgs*);
				calli(System.Void(System.IntPtr,MonoMod.Core.Interop.CoreCLR/V70/AllocMemArgs*), thisPtr, args, system.Void_u0020(System.IntPtr,MonoMod.Core.Interop.CoreCLR/V70/AllocMemArgs*)2);
			}

			// Token: 0x0200057A RID: 1402
			public static class ICorJitInfoVtable
			{
				// Token: 0x0400132B RID: 4907
				public const int AllocMemIndex = 159;

				// Token: 0x0400132C RID: 4908
				public const int TotalVtableCount = 175;
			}

			// Token: 0x0200057B RID: 1403
			public struct AllocMemArgs
			{
				// Token: 0x0400132D RID: 4909
				public uint hotCodeSize;

				// Token: 0x0400132E RID: 4910
				public uint coldCodeSize;

				// Token: 0x0400132F RID: 4911
				public uint roDataSize;

				// Token: 0x04001330 RID: 4912
				public uint xcptnsCount;

				// Token: 0x04001331 RID: 4913
				public int flag;

				// Token: 0x04001332 RID: 4914
				public IntPtr hotCodeBlock;

				// Token: 0x04001333 RID: 4915
				public IntPtr hotCodeBlockRW;

				// Token: 0x04001334 RID: 4916
				public IntPtr coldCodeBlock;

				// Token: 0x04001335 RID: 4917
				public IntPtr coldCodeBlockRW;

				// Token: 0x04001336 RID: 4918
				public IntPtr roDataBlock;

				// Token: 0x04001337 RID: 4919
				public IntPtr roDataBlockRW;
			}

			// Token: 0x0200057C RID: 1404
			// (Invoke) Token: 0x06001E37 RID: 7735
			[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
			public unsafe delegate void AllocMemDelegate(IntPtr thisPtr, CoreCLR.V70.AllocMemArgs* args);
		}

		// Token: 0x0200057D RID: 1405
		public class V80 : CoreCLR.V70
		{
			// Token: 0x0200057E RID: 1406
			public new static class ICorJitInfoVtable
			{
				// Token: 0x04001338 RID: 4920
				public const int AllocMemIndex = 154;

				// Token: 0x04001339 RID: 4921
				public const int TotalVtableCount = 170;
			}
		}

		// Token: 0x0200057F RID: 1407
		public class V90 : CoreCLR.V80
		{
			// Token: 0x02000580 RID: 1408
			public new static class ICorJitInfoVtable
			{
				// Token: 0x0400133A RID: 4922
				public const int AllocMemIndex = 158;

				// Token: 0x0400133B RID: 4923
				public const int TotalVtableCount = 174;
			}
		}
	}
}
