using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using MonoMod.Core.Interop;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000512 RID: 1298
	[NullableContext(1)]
	[Nullable(0)]
	internal class Core70Runtime : Core60Runtime
	{
		// Token: 0x06001CA2 RID: 7330 RVA: 0x0005D216 File Offset: 0x0005B416
		public Core70Runtime(ISystem system, IArchitecture arch)
			: base(system)
		{
			this.arch = arch;
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x0005D226 File Offset: 0x0005B426
		protected override Guid ExpectedJitVersion
		{
			get
			{
				return Core70Runtime.JitVersionGuid;
			}
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x0005D22D File Offset: 0x0005B42D
		protected override Delegate CreateCompileMethodDelegate(IntPtr compileMethod)
		{
			return new <>f__AnonymousDelegate0(new Core70Runtime.JitHookDelegateHolder(this, this.InvokeCompileMethodPtr, compileMethod).CompileMethodHook);
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x0005D247 File Offset: 0x0005B447
		[NullableContext(0)]
		protected unsafe virtual void PatchWrapperVtable(IntPtr* vtbl)
		{
			this.allocMemDelegate = this.CastAllocMemToRealType(this.CreateAllocMemDelegate());
			vtbl[(IntPtr)this.VtableIndexICorJitInfoAllocMem * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)] = base.EHNativeToManaged(Marshal.GetFunctionPointerForDelegate(this.allocMemDelegate), out this.n2mAllocMemHelper);
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x0005D283 File Offset: 0x0005B483
		protected virtual int VtableIndexICorJitInfoAllocMem
		{
			get
			{
				return 159;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x0005D28A File Offset: 0x0005B48A
		protected virtual int ICorJitInfoFullVtableCount
		{
			get
			{
				return 175;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x0005D291 File Offset: 0x0005B491
		protected virtual CoreCLR.InvokeAllocMemPtr InvokeAllocMemPtr
		{
			get
			{
				return CoreCLR.V70.InvokeAllocMemPtr;
			}
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x0005D298 File Offset: 0x0005B498
		protected virtual Delegate CastAllocMemToRealType(Delegate del)
		{
			return del.CastDelegate<CoreCLR.V70.AllocMemDelegate>();
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x0005D2A0 File Offset: 0x0005B4A0
		protected virtual Delegate CreateAllocMemDelegate()
		{
			return new <>f__AnonymousDelegate1(new Core70Runtime.AllocMemDelegateHolder(this, this.InvokeAllocMemPtr).AllocMemHook);
		}

		// Token: 0x040011A4 RID: 4516
		private readonly IArchitecture arch;

		// Token: 0x040011A5 RID: 4517
		private static readonly Guid JitVersionGuid = new Guid(1810136669U, 43307, 19734, 146, 128, 246, 61, 246, 70, 173, 164);

		// Token: 0x040011A6 RID: 4518
		[Nullable(2)]
		private Delegate allocMemDelegate;

		// Token: 0x040011A7 RID: 4519
		[Nullable(2)]
		private IDisposable n2mAllocMemHelper;

		// Token: 0x02000513 RID: 1299
		[NullableContext(0)]
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		protected struct ICorJitInfoWrapper
		{
			// Token: 0x17000652 RID: 1618
			public ref IntPtr this[int index]
			{
				get
				{
					return Unsafe.Add<IntPtr>(Unsafe.As<ulong, IntPtr>(ref this.data.FixedElementField), index);
				}
			}

			// Token: 0x040011A8 RID: 4520
			public IntPtr Vtbl;

			// Token: 0x040011A9 RID: 4521
			public unsafe IntPtr** Wrapped;

			// Token: 0x040011AA RID: 4522
			public const int HotCodeRW = 0;

			// Token: 0x040011AB RID: 4523
			public const int ColdCodeRW = 1;

			// Token: 0x040011AC RID: 4524
			private const int DataQWords = 4;

			// Token: 0x040011AD RID: 4525
			[FixedBuffer(typeof(ulong), 4)]
			private Core70Runtime.ICorJitInfoWrapper.<data>e__FixedBuffer data;

			// Token: 0x02000514 RID: 1300
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 32)]
			public struct <data>e__FixedBuffer
			{
				// Token: 0x040011AE RID: 4526
				public ulong FixedElementField;
			}
		}

		// Token: 0x02000515 RID: 1301
		[Nullable(0)]
		private sealed class JitHookDelegateHolder
		{
			// Token: 0x06001CAD RID: 7341 RVA: 0x0005D31C File Offset: 0x0005B51C
			public unsafe JitHookDelegateHolder(Core70Runtime runtime, CoreCLR.InvokeCompileMethodPtr icmp, IntPtr compileMethod)
			{
				this.Runtime = runtime;
				this.NativeExceptionHelper = runtime.NativeExceptionHelper;
				this.JitHookHelpers = runtime.JitHookHelpers;
				this.InvokeCompileMethodPtr = icmp;
				this.CompileMethodPtr = compileMethod;
				this.iCorJitInfoWrapperVtbl = Marshal.AllocHGlobal(IntPtr.Size * runtime.ICorJitInfoFullVtableCount);
				this.iCorJitInfoWrapperAllocs = this.Runtime.arch.CreateNativeVtableProxyStubs(this.iCorJitInfoWrapperVtbl, runtime.ICorJitInfoFullVtableCount);
				this.Runtime.PatchWrapperVtable((IntPtr*)(void*)this.iCorJitInfoWrapperVtbl);
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(42, 1, out flag);
				if (flag)
				{
					debugLogTraceStringHandler.AppendLiteral("Allocated ICorJitInfo wrapper vtable at 0x");
					debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.iCorJitInfoWrapperVtbl, "x16");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
				delegate*<IntPtr, IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> invokeCompileMethod = icmp.InvokeCompileMethod;
				CoreCLR.V21.CORINFO_METHOD_INFO corinfo_METHOD_INFO;
				byte* ptr;
				uint num;
				CoreCLR.CorJitResult corJitResult = calli(MonoMod.Core.Interop.CoreCLR/CorJitResult(System.IntPtr,System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*), IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, &corinfo_METHOD_INFO, 0U, &ptr, &num, invokeCompileMethod);
				MarshalEx.SetLastPInvokeError(MarshalEx.GetLastPInvokeError());
				INativeExceptionHelper nativeExceptionHelper = this.NativeExceptionHelper;
				if (nativeExceptionHelper != null)
				{
					this.GetNativeExceptionSlot = nativeExceptionHelper.GetExceptionSlot;
					this.GetNativeExceptionSlot();
				}
				int num2 = Core70Runtime.JitHookDelegateHolder.hookEntrancy;
				Core70Runtime.JitHookDelegateHolder.hookEntrancy = 0;
			}

			// Token: 0x06001CAE RID: 7342 RVA: 0x0005D44C File Offset: 0x0005B64C
			[NullableContext(0)]
			public unsafe CoreCLR.CorJitResult CompileMethodHook(IntPtr jit, IntPtr corJitInfo, CoreCLR.V21.CORINFO_METHOD_INFO* methodInfo, uint flags, byte** nativeEntry, uint* nativeSizeOfCode)
			{
				*(IntPtr*)nativeEntry = (IntPtr)((UIntPtr)0);
				*nativeSizeOfCode = 0U;
				if (jit == IntPtr.Zero)
				{
					return CoreCLR.CorJitResult.CORJIT_OK;
				}
				int lastPInvokeError = MarshalEx.GetLastPInvokeError();
				IntPtr intPtr = (IntPtr)0;
				GetExceptionSlot getNativeExceptionSlot = this.GetNativeExceptionSlot;
				IntPtr* ptr = ((getNativeExceptionSlot != null) ? getNativeExceptionSlot() : null);
				Core70Runtime.JitHookDelegateHolder.hookEntrancy++;
				CoreCLR.CorJitResult corJitResult2;
				try
				{
					if (Core70Runtime.JitHookDelegateHolder.hookEntrancy == 1)
					{
						try
						{
							IAllocatedMemory allocatedMemory = this.iCorJitInfoWrapper.Value;
							if (allocatedMemory == null)
							{
								AllocationRequest allocationRequest = new AllocationRequest(sizeof(Core70Runtime.ICorJitInfoWrapper))
								{
									Alignment = IntPtr.Size,
									Executable = false
								};
								IAllocatedMemory allocatedMemory2;
								if (this.Runtime.System.MemoryAllocator.TryAllocate(allocationRequest, out allocatedMemory2))
								{
									allocatedMemory = (this.iCorJitInfoWrapper.Value = allocatedMemory2);
								}
							}
							if (allocatedMemory != null)
							{
								Core70Runtime.ICorJitInfoWrapper* ptr2 = (Core70Runtime.ICorJitInfoWrapper*)(void*)allocatedMemory.BaseAddress;
								ptr2->Vtbl = this.iCorJitInfoWrapperVtbl;
								ptr2->Wrapped = (IntPtr**)(void*)corJitInfo;
								*(*ptr2)[0] = IntPtr.Zero;
								*(*ptr2)[1] = IntPtr.Zero;
								corJitInfo = (IntPtr)((void*)ptr2);
							}
						}
						catch (Exception ex)
						{
							try
							{
								bool flag;
								<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(48, 1, out flag);
								if (flag)
								{
									debugLogErrorStringHandler.AppendLiteral("Error while setting up the ICorJitInfo wrapper: ");
									debugLogErrorStringHandler.AppendFormatted<Exception>(ex);
								}
								<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
							}
							catch
							{
							}
						}
					}
					delegate*<IntPtr, IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> invokeCompileMethod = this.InvokeCompileMethodPtr.InvokeCompileMethod;
					CoreCLR.CorJitResult corJitResult = calli(MonoMod.Core.Interop.CoreCLR/CorJitResult(System.IntPtr,System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*), this.CompileMethodPtr, jit, corJitInfo, methodInfo, flags, nativeEntry, nativeSizeOfCode, invokeCompileMethod);
					if (ptr != null && (intPtr = *ptr) != 0)
					{
						bool flag;
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(59, 1, out flag);
						if (flag)
						{
							debugLogWarningStringHandler.AppendLiteral("Native exception caught in JIT by exception helper (ex: 0x");
							debugLogWarningStringHandler.AppendFormatted<IntPtr>(intPtr, "x16");
							debugLogWarningStringHandler.AppendLiteral(")");
						}
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
						corJitResult2 = corJitResult;
					}
					else
					{
						if (Core70Runtime.JitHookDelegateHolder.hookEntrancy == 1)
						{
							try
							{
								IAllocatedMemory value = this.iCorJitInfoWrapper.Value;
								if (value == null)
								{
									return corJitResult;
								}
								IntPtr intPtr2 = *(*(Core70Runtime.ICorJitInfoWrapper*)(void*)value.BaseAddress)[0];
								RuntimeTypeHandle[] array = null;
								RuntimeTypeHandle[] array2 = null;
								if (methodInfo->args.sigInst.classInst != null)
								{
									array = new RuntimeTypeHandle[methodInfo->args.sigInst.classInstCount];
									for (int i = 0; i < array.Length; i++)
									{
										array[i] = this.JitHookHelpers.GetTypeFromNativeHandle(methodInfo->args.sigInst.classInst[(IntPtr)i * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)]).TypeHandle;
									}
								}
								if (methodInfo->args.sigInst.methInst != null)
								{
									array2 = new RuntimeTypeHandle[methodInfo->args.sigInst.methInstCount];
									for (int j = 0; j < array2.Length; j++)
									{
										array2[j] = this.JitHookHelpers.GetTypeFromNativeHandle(methodInfo->args.sigInst.methInst[(IntPtr)j * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)]).TypeHandle;
									}
								}
								RuntimeTypeHandle typeHandle = this.JitHookHelpers.GetDeclaringTypeOfMethodHandle(methodInfo->ftn).TypeHandle;
								RuntimeMethodHandle runtimeMethodHandle = this.JitHookHelpers.CreateHandleForHandlePointer(methodInfo->ftn);
								this.Runtime.OnMethodCompiledCore(typeHandle, runtimeMethodHandle, new global::System.ReadOnlyMemory<RuntimeTypeHandle>?(array), new global::System.ReadOnlyMemory<RuntimeTypeHandle>?(array2), (IntPtr)(*(IntPtr*)nativeEntry), intPtr2, (ulong)(*nativeSizeOfCode));
							}
							catch
							{
							}
						}
						corJitResult2 = corJitResult;
					}
				}
				finally
				{
					Core70Runtime.JitHookDelegateHolder.hookEntrancy--;
					if (ptr != null)
					{
						*ptr = intPtr;
					}
					MarshalEx.SetLastPInvokeError(lastPInvokeError);
				}
				return corJitResult2;
			}

			// Token: 0x040011AF RID: 4527
			public readonly Core70Runtime Runtime;

			// Token: 0x040011B0 RID: 4528
			[Nullable(2)]
			public readonly INativeExceptionHelper NativeExceptionHelper;

			// Token: 0x040011B1 RID: 4529
			[Nullable(2)]
			public readonly GetExceptionSlot GetNativeExceptionSlot;

			// Token: 0x040011B2 RID: 4530
			public readonly Core21Runtime.JitHookHelpersHolder JitHookHelpers;

			// Token: 0x040011B3 RID: 4531
			public readonly CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr;

			// Token: 0x040011B4 RID: 4532
			public readonly IntPtr CompileMethodPtr;

			// Token: 0x040011B5 RID: 4533
			public readonly ThreadLocal<IAllocatedMemory> iCorJitInfoWrapper = new ThreadLocal<IAllocatedMemory>();

			// Token: 0x040011B6 RID: 4534
			[Nullable(new byte[] { 0, 1 })]
			public readonly global::System.ReadOnlyMemory<IAllocatedMemory> iCorJitInfoWrapperAllocs;

			// Token: 0x040011B7 RID: 4535
			public readonly IntPtr iCorJitInfoWrapperVtbl;

			// Token: 0x040011B8 RID: 4536
			[ThreadStatic]
			private static int hookEntrancy;
		}

		// Token: 0x02000516 RID: 1302
		[NullableContext(0)]
		private sealed class AllocMemDelegateHolder
		{
			// Token: 0x06001CAF RID: 7343 RVA: 0x0005D828 File Offset: 0x0005BA28
			[NullableContext(1)]
			public unsafe AllocMemDelegateHolder(Core70Runtime runtime, CoreCLR.InvokeAllocMemPtr iamp)
			{
				this.Runtime = runtime;
				this.NativeExceptionHelper = runtime.NativeExceptionHelper;
				INativeExceptionHelper nativeExceptionHelper = this.NativeExceptionHelper;
				this.GetNativeExceptionSlot = ((nativeExceptionHelper != null) ? nativeExceptionHelper.GetExceptionSlot : null);
				this.InvokeAllocMemPtr = iamp;
				this.ICorJitInfoAllocMemIdx = this.Runtime.VtableIndexICorJitInfoAllocMem;
				delegate*<IntPtr, IntPtr, CoreCLR.V70.AllocMemArgs*, void> invokeAllocMem = iamp.InvokeAllocMem;
				calli(System.Void(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V70/AllocMemArgs*), IntPtr.Zero, IntPtr.Zero, null, invokeAllocMem);
			}

			// Token: 0x06001CB0 RID: 7344 RVA: 0x0005D8A3 File Offset: 0x0005BAA3
			private IntPtr GetRealInvokePtr(IntPtr ptr)
			{
				if (this.NativeExceptionHelper == null)
				{
					return ptr;
				}
				return this.AllocMemExceptionHelperCache.GetOrAdd(ptr, delegate(IntPtr p)
				{
					IDisposable disposable;
					return new ValueTuple<IntPtr, IDisposable>(this.Runtime.EHManagedToNative(p, out disposable), disposable);
				}).Item1;
			}

			// Token: 0x06001CB1 RID: 7345 RVA: 0x0005D8CC File Offset: 0x0005BACC
			public unsafe void AllocMemHook(IntPtr thisPtr, CoreCLR.V70.AllocMemArgs* args)
			{
				Core70Runtime.ICorJitInfoWrapper* ptr = (Core70Runtime.ICorJitInfoWrapper*)(void*)thisPtr;
				IntPtr** wrapped = ptr->Wrapped;
				delegate*<IntPtr, IntPtr, CoreCLR.V70.AllocMemArgs*, void> invokeAllocMem = this.InvokeAllocMemPtr.InvokeAllocMem;
				calli(System.Void(System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V70/AllocMemArgs*), this.GetRealInvokePtr(*(*(IntPtr*)wrapped + (IntPtr)this.ICorJitInfoAllocMemIdx * (IntPtr)sizeof(IntPtr))), (IntPtr)((void*)wrapped), args, invokeAllocMem);
				GetExceptionSlot getNativeExceptionSlot = this.GetNativeExceptionSlot;
				if (getNativeExceptionSlot != null && *getNativeExceptionSlot() != 0)
				{
					return;
				}
				*(*ptr)[0] = args->hotCodeBlockRW;
				*(*ptr)[1] = args->coldCodeBlockRW;
			}

			// Token: 0x040011B9 RID: 4537
			[Nullable(1)]
			public readonly Core70Runtime Runtime;

			// Token: 0x040011BA RID: 4538
			[Nullable(2)]
			public readonly INativeExceptionHelper NativeExceptionHelper;

			// Token: 0x040011BB RID: 4539
			[Nullable(2)]
			public readonly GetExceptionSlot GetNativeExceptionSlot;

			// Token: 0x040011BC RID: 4540
			public readonly CoreCLR.InvokeAllocMemPtr InvokeAllocMemPtr;

			// Token: 0x040011BD RID: 4541
			public readonly int ICorJitInfoAllocMemIdx;

			// Token: 0x040011BE RID: 4542
			[TupleElementNames(new string[] { "M2N", null })]
			[Nullable(new byte[] { 1, 0, 2 })]
			public readonly ConcurrentDictionary<IntPtr, ValueTuple<IntPtr, IDisposable>> AllocMemExceptionHelperCache = new ConcurrentDictionary<IntPtr, ValueTuple<IntPtr, IDisposable>>();
		}
	}
}
