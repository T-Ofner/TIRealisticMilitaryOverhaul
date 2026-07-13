using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mono.Cecil;
using MonoMod.Core.Interop;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000506 RID: 1286
	[NullableContext(1)]
	[Nullable(0)]
	internal class Core21Runtime : CoreBaseRuntime
	{
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0005C633 File Offset: 0x0005A833
		public override RuntimeFeature Features
		{
			get
			{
				return base.Features | RuntimeFeature.CompileMethodHook;
			}
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0005C63D File Offset: 0x0005A83D
		public Core21Runtime(ISystem system)
			: base(system)
		{
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0005C651 File Offset: 0x0005A851
		private static Core21Runtime.JitHookHelpersHolder CreateJitHookHelpers(Core21Runtime self)
		{
			return new Core21Runtime.JitHookHelpersHolder(self);
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x0005C659 File Offset: 0x0005A859
		protected Core21Runtime.JitHookHelpersHolder JitHookHelpers
		{
			get
			{
				return Helpers.GetOrInitWithLock<Core21Runtime, Core21Runtime.JitHookHelpersHolder>(ref this.lazyJitHookHelpers, this.sync, Core21Runtime.createJitHookHelpersFunc, this);
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001C69 RID: 7273 RVA: 0x0005C672 File Offset: 0x0005A872
		protected virtual Guid ExpectedJitVersion
		{
			get
			{
				return Core21Runtime.JitVersionGuid;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x0003DF65 File Offset: 0x0003C165
		protected virtual int VtableIndexICorJitCompilerGetVersionGuid
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x0001908C File Offset: 0x0001728C
		protected virtual int VtableIndexICorJitCompilerCompileMethod
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x0005C679 File Offset: 0x0005A879
		protected virtual CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr
		{
			get
			{
				return CoreCLR.V21.InvokeCompileMethodPtr;
			}
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x0005C680 File Offset: 0x0005A880
		protected virtual Delegate CastCompileHookToRealType(Delegate del)
		{
			return del.CastDelegate<CoreCLR.V21.CompileMethodDelegate>();
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0005C688 File Offset: 0x0005A888
		[NullableContext(0)]
		protected unsafe static IntPtr* GetVTableEntry(IntPtr @object, int index)
		{
			return *(IntPtr*)(void*)@object / (IntPtr)sizeof(IntPtr) + index * sizeof(IntPtr);
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x0005C69B File Offset: 0x0005A89B
		protected unsafe static IntPtr ReadObjectVTable(IntPtr @object, int index)
		{
			return *Core21Runtime.GetVTableEntry(@object, index);
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0005C6A8 File Offset: 0x0005A8A8
		private unsafe void CheckVersionGuid(IntPtr jit)
		{
			delegate* unmanaged[Thiscall]<IntPtr, Guid*, void> system.Void_u0020(System.IntPtr,System.Guid*) = (void*)Core21Runtime.ReadObjectVTable(jit, this.VtableIndexICorJitCompilerGetVersionGuid);
			delegate* unmanaged[Thiscall]<IntPtr, Guid*, void> system.Void_u0020(System.IntPtr,System.Guid*)2 = system.Void_u0020(System.IntPtr,System.Guid*);
			Guid guid;
			calli(System.Void(System.IntPtr,System.Guid*), jit, &guid, system.Void_u0020(System.IntPtr,System.Guid*)2);
			bool flag = guid == this.ExpectedJitVersion;
			bool flag2 = flag;
			bool flag3;
			AssertionInterpolatedStringHandler assertionInterpolatedStringHandler = new AssertionInterpolatedStringHandler(66, 2, flag, out flag3);
			if (flag3)
			{
				assertionInterpolatedStringHandler.AppendLiteral("JIT version does not match expected JIT version! ");
				assertionInterpolatedStringHandler.AppendLiteral("expected: ");
				assertionInterpolatedStringHandler.AppendFormatted<Guid>(this.ExpectedJitVersion);
				assertionInterpolatedStringHandler.AppendLiteral(", got: ");
				assertionInterpolatedStringHandler.AppendFormatted<Guid>(guid);
			}
			Helpers.Assert(flag2, ref assertionInterpolatedStringHandler, "guid == ExpectedJitVersion");
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x0005C738 File Offset: 0x0005A938
		protected unsafe override void InstallJitHook(IntPtr jit)
		{
			this.CheckVersionGuid(jit);
			IntPtr* vtableEntry = Core21Runtime.GetVTableEntry(jit, this.VtableIndexICorJitCompilerCompileMethod);
			IntPtr intPtr = base.EHManagedToNative(*vtableEntry, out this.m2nHookHelper);
			Delegate @delegate = this.CastCompileHookToRealType(this.CreateCompileMethodDelegate(intPtr));
			this.ourCompileMethod = @delegate;
			IntPtr intPtr2 = base.EHNativeToManaged(Marshal.GetFunctionPointerForDelegate(@delegate), out this.n2mHookHelper);
			this.InvokeCompileMethodToPrepare(intPtr2);
			int num = sizeof(IntPtr);
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)num], num);
			MemoryMarshal.Write<IntPtr>(span, ref intPtr2);
			base.System.PatchData(PatchTargetKind.ReadOnly, (IntPtr)((void*)vtableEntry), span, default(global::System.Span<byte>));
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x0005C7DC File Offset: 0x0005A9DC
		protected unsafe virtual void InvokeCompileMethodToPrepare(IntPtr method)
		{
			delegate*<IntPtr, IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> invokeCompileMethod = this.InvokeCompileMethodPtr.InvokeCompileMethod;
			CoreCLR.V21.CORINFO_METHOD_INFO corinfo_METHOD_INFO;
			byte* ptr;
			uint num;
			CoreCLR.CorJitResult corJitResult = calli(MonoMod.Core.Interop.CoreCLR/CorJitResult(System.IntPtr,System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*), method, IntPtr.Zero, IntPtr.Zero, &corinfo_METHOD_INFO, 0U, &ptr, &num, invokeCompileMethod);
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x0005C816 File Offset: 0x0005AA16
		protected virtual Delegate CreateCompileMethodDelegate(IntPtr compileMethod)
		{
			return new <>f__AnonymousDelegate0(new Core21Runtime.JitHookDelegateHolder(this, this.InvokeCompileMethodPtr, compileMethod).CompileMethodHook);
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0005C830 File Offset: 0x0005AA30
		protected unsafe virtual void MakeAssemblySystemAssembly(Assembly assembly)
		{
			IntPtr intPtr = (IntPtr)Core21Runtime.RuntimeAssemblyPtrField.GetValue(assembly);
			int num = IntPtr.Size + IntPtr.Size + IntPtr.Size + IntPtr.Size + IntPtr.Size + 4 + IntPtr.Size + IntPtr.Size + 4 + 4 + IntPtr.Size + IntPtr.Size + 4 + 4 + IntPtr.Size;
			if (IntPtr.Size == 8)
			{
				num += 4;
			}
			IntPtr intPtr2 = *(IntPtr*)((byte*)(void*)intPtr + num);
			int num2 = IntPtr.Size + IntPtr.Size + IntPtr.Size + IntPtr.Size;
			IntPtr intPtr3 = *(IntPtr*)((byte*)(void*)intPtr2 + num2);
			int num3 = IntPtr.Size + (FxCoreBaseRuntime.IsDebugClr ? (IntPtr.Size + 4 + 4 + 4 + IntPtr.Size + 4) : 0) + IntPtr.Size + IntPtr.Size + 4 + 4 + IntPtr.Size + IntPtr.Size + IntPtr.Size + IntPtr.Size + 4;
			if (FxCoreBaseRuntime.IsDebugClr && IntPtr.Size == 8)
			{
				num3 += 8;
			}
			int* ptr = (int*)((byte*)(void*)intPtr3 + num3);
			*ptr |= 1;
		}

		// Token: 0x0400118D RID: 4493
		private static readonly Func<Core21Runtime, Core21Runtime.JitHookHelpersHolder> createJitHookHelpersFunc = new Func<Core21Runtime, Core21Runtime.JitHookHelpersHolder>(Core21Runtime.CreateJitHookHelpers);

		// Token: 0x0400118E RID: 4494
		private readonly object sync = new object();

		// Token: 0x0400118F RID: 4495
		[Nullable(2)]
		private Core21Runtime.JitHookHelpersHolder lazyJitHookHelpers;

		// Token: 0x04001190 RID: 4496
		private static readonly Guid JitVersionGuid = new Guid(195102408U, 33184, 16511, 153, 161, 146, 132, 72, 193, 235, 98);

		// Token: 0x04001191 RID: 4497
		[Nullable(2)]
		private Delegate ourCompileMethod;

		// Token: 0x04001192 RID: 4498
		[Nullable(2)]
		private IDisposable n2mHookHelper;

		// Token: 0x04001193 RID: 4499
		[Nullable(2)]
		private IDisposable m2nHookHelper;

		// Token: 0x04001194 RID: 4500
		private static readonly FieldInfo RuntimeAssemblyPtrField = Type.GetType("System.Reflection.RuntimeAssembly").GetField("m_assembly", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x02000507 RID: 1287
		[Nullable(0)]
		private sealed class JitHookDelegateHolder
		{
			// Token: 0x06001C76 RID: 7286 RVA: 0x0005C9AC File Offset: 0x0005ABAC
			public unsafe JitHookDelegateHolder(Core21Runtime runtime, CoreCLR.InvokeCompileMethodPtr icmp, IntPtr compileMethod)
			{
				this.Runtime = runtime;
				this.NativeExceptionHelper = runtime.NativeExceptionHelper;
				this.JitHookHelpers = runtime.JitHookHelpers;
				this.InvokeCompileMethodPtr = icmp;
				this.CompileMethodPtr = compileMethod;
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
				int num2 = Core21Runtime.JitHookDelegateHolder.hookEntrancy;
				Core21Runtime.JitHookDelegateHolder.hookEntrancy = 0;
			}

			// Token: 0x06001C77 RID: 7287 RVA: 0x0005CA50 File Offset: 0x0005AC50
			[NullableContext(0)]
			public unsafe CoreCLR.CorJitResult CompileMethodHook(IntPtr jit, IntPtr corJitInfo, CoreCLR.V21.CORINFO_METHOD_INFO* methodInfo, uint flags, byte** pNativeEntry, uint* pNativeSizeOfCode)
			{
				*(IntPtr*)pNativeEntry = (IntPtr)((UIntPtr)0);
				*pNativeSizeOfCode = 0U;
				if (jit == IntPtr.Zero)
				{
					return CoreCLR.CorJitResult.CORJIT_OK;
				}
				int lastPInvokeError = MarshalEx.GetLastPInvokeError();
				IntPtr intPtr = (IntPtr)0;
				GetExceptionSlot getNativeExceptionSlot = this.GetNativeExceptionSlot;
				IntPtr* ptr = ((getNativeExceptionSlot != null) ? getNativeExceptionSlot() : null);
				Core21Runtime.JitHookDelegateHolder.hookEntrancy++;
				CoreCLR.CorJitResult corJitResult2;
				try
				{
					delegate*<IntPtr, IntPtr, IntPtr, CoreCLR.V21.CORINFO_METHOD_INFO*, uint, byte**, uint*, CoreCLR.CorJitResult> invokeCompileMethod = this.InvokeCompileMethodPtr.InvokeCompileMethod;
					CoreCLR.CorJitResult corJitResult = calli(MonoMod.Core.Interop.CoreCLR/CorJitResult(System.IntPtr,System.IntPtr,System.IntPtr,MonoMod.Core.Interop.CoreCLR/V21/CORINFO_METHOD_INFO*,System.UInt32,System.Byte**,System.UInt32*), this.CompileMethodPtr, jit, corJitInfo, methodInfo, flags, pNativeEntry, pNativeSizeOfCode, invokeCompileMethod);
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
						if (Core21Runtime.JitHookDelegateHolder.hookEntrancy == 1)
						{
							try
							{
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
								this.Runtime.OnMethodCompiledCore(typeHandle, runtimeMethodHandle, new global::System.ReadOnlyMemory<RuntimeTypeHandle>?(array), new global::System.ReadOnlyMemory<RuntimeTypeHandle>?(array2), (IntPtr)(*(IntPtr*)pNativeEntry), (IntPtr)(*(IntPtr*)pNativeEntry), (ulong)(*pNativeSizeOfCode));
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
					Core21Runtime.JitHookDelegateHolder.hookEntrancy--;
					if (ptr != null)
					{
						*ptr = intPtr;
					}
					MarshalEx.SetLastPInvokeError(lastPInvokeError);
				}
				return corJitResult2;
			}

			// Token: 0x04001195 RID: 4501
			public readonly Core21Runtime Runtime;

			// Token: 0x04001196 RID: 4502
			[Nullable(2)]
			public readonly INativeExceptionHelper NativeExceptionHelper;

			// Token: 0x04001197 RID: 4503
			[Nullable(2)]
			public readonly GetExceptionSlot GetNativeExceptionSlot;

			// Token: 0x04001198 RID: 4504
			public readonly Core21Runtime.JitHookHelpersHolder JitHookHelpers;

			// Token: 0x04001199 RID: 4505
			public readonly CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr;

			// Token: 0x0400119A RID: 4506
			public readonly IntPtr CompileMethodPtr;

			// Token: 0x0400119B RID: 4507
			[ThreadStatic]
			private static int hookEntrancy;
		}

		// Token: 0x02000508 RID: 1288
		[Nullable(0)]
		protected sealed class JitHookHelpersHolder
		{
			// Token: 0x06001C78 RID: 7288 RVA: 0x0005CCDC File Offset: 0x0005AEDC
			public RuntimeMethodHandle CreateHandleForHandlePointer(IntPtr handle)
			{
				return this.CreateRuntimeMethodHandle(this.CreateRuntimeMethodInfoStub(handle, this.MethodHandle_GetLoaderAllocator(handle)));
			}

			// Token: 0x06001C79 RID: 7289 RVA: 0x0005CD04 File Offset: 0x0005AF04
			public JitHookHelpersHolder(Core21Runtime runtime)
			{
				MethodInfo method = typeof(RuntimeMethodHandle).GetMethod("GetLoaderAllocator", BindingFlags.Static | BindingFlags.NonPublic);
				MethodInfo methodInfo;
				using (DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition("MethodHandle_GetLoaderAllocator", typeof(object), new Type[] { typeof(IntPtr) }))
				{
					ILGenerator ilgenerator = dynamicMethodDefinition.GetILGenerator();
					Type parameterType = method.GetParameters().First<ParameterInfo>().ParameterType;
					ilgenerator.Emit(OpCodes.Ldarga_S, 0);
					ilgenerator.Emit(OpCodes.Ldobj, parameterType);
					ilgenerator.Emit(OpCodes.Call, method);
					ilgenerator.Emit(OpCodes.Ret);
					methodInfo = dynamicMethodDefinition.Generate();
				}
				this.MethodHandle_GetLoaderAllocator = methodInfo.CreateDelegate<Core21Runtime.JitHookHelpersHolder.MethodHandle_GetLoaderAllocatorD>();
				MethodInfo orCreateGetTypeFromHandleUnsafe = Core21Runtime.JitHookHelpersHolder.GetOrCreateGetTypeFromHandleUnsafe(runtime);
				this.GetTypeFromNativeHandle = orCreateGetTypeFromHandleUnsafe.CreateDelegate<Core21Runtime.JitHookHelpersHolder.GetTypeFromNativeHandleD>();
				Type type = typeof(RuntimeMethodHandle).Assembly.GetType("System.RuntimeMethodHandleInternal");
				MethodInfo method2 = typeof(RuntimeMethodHandle).GetMethod("GetDeclaringType", BindingFlags.Static | BindingFlags.NonPublic, null, new Type[] { type }, null);
				MethodInfo methodInfo2;
				using (DynamicMethodDefinition dynamicMethodDefinition2 = new DynamicMethodDefinition("GetDeclaringTypeOfMethodHandle", typeof(Type), new Type[] { typeof(IntPtr) }))
				{
					ILGenerator ilgenerator2 = dynamicMethodDefinition2.GetILGenerator();
					ilgenerator2.Emit(OpCodes.Ldarga_S, 0);
					ilgenerator2.Emit(OpCodes.Ldobj, type);
					ilgenerator2.Emit(OpCodes.Call, method2);
					ilgenerator2.Emit(OpCodes.Ret);
					methodInfo2 = dynamicMethodDefinition2.Generate();
				}
				this.GetDeclaringTypeOfMethodHandle = methodInfo2.CreateDelegate<Core21Runtime.JitHookHelpersHolder.GetDeclaringTypeOfMethodHandleD>();
				Type[] array = new Type[]
				{
					typeof(IntPtr),
					typeof(object)
				};
				Type type2 = typeof(RuntimeMethodHandle).Assembly.GetType("System.RuntimeMethodInfoStub");
				ConstructorInfo constructor = type2.GetConstructor(array);
				MethodInfo methodInfo3;
				using (DynamicMethodDefinition dynamicMethodDefinition3 = new DynamicMethodDefinition("new RuntimeMethodInfoStub", type2, array))
				{
					ILGenerator ilgenerator3 = dynamicMethodDefinition3.GetILGenerator();
					ilgenerator3.Emit(OpCodes.Ldarg_0);
					ilgenerator3.Emit(OpCodes.Ldarg_1);
					ilgenerator3.Emit(OpCodes.Newobj, constructor);
					ilgenerator3.Emit(OpCodes.Ret);
					methodInfo3 = dynamicMethodDefinition3.Generate();
				}
				this.CreateRuntimeMethodInfoStub = methodInfo3.CreateDelegate<Core21Runtime.JitHookHelpersHolder.CreateRuntimeMethodInfoStubD>();
				ConstructorInfo constructorInfo = typeof(RuntimeMethodHandle).GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).First<ConstructorInfo>();
				MethodInfo methodInfo4;
				using (DynamicMethodDefinition dynamicMethodDefinition4 = new DynamicMethodDefinition("new RuntimeMethodHandle", typeof(RuntimeMethodHandle), new Type[] { typeof(object) }))
				{
					ILGenerator ilgenerator4 = dynamicMethodDefinition4.GetILGenerator();
					ilgenerator4.Emit(OpCodes.Ldarg_0);
					ilgenerator4.Emit(OpCodes.Newobj, constructorInfo);
					ilgenerator4.Emit(OpCodes.Ret);
					methodInfo4 = dynamicMethodDefinition4.Generate();
				}
				this.CreateRuntimeMethodHandle = methodInfo4.CreateDelegate<Core21Runtime.JitHookHelpersHolder.CreateRuntimeMethodHandleD>();
			}

			// Token: 0x06001C7A RID: 7290 RVA: 0x0005D008 File Offset: 0x0005B208
			private static MethodInfo GetOrCreateGetTypeFromHandleUnsafe(Core21Runtime runtime)
			{
				MethodInfo method = typeof(Type).GetMethod("GetTypeFromHandleUnsafe", (BindingFlags)(-1));
				if (method != null)
				{
					return method;
				}
				Assembly assembly;
				using (ModuleDefinition moduleDefinition = ModuleDefinition.CreateModule("MonoMod.Core.Platforms.Runtimes.Core30Runtime+Helpers", new ModuleParameters
				{
					Kind = ModuleKind.Dll
				}))
				{
					TypeDefinition typeDefinition = new TypeDefinition("System", "Type", Mono.Cecil.TypeAttributes.Public | Mono.Cecil.TypeAttributes.Abstract)
					{
						BaseType = moduleDefinition.TypeSystem.Object
					};
					moduleDefinition.Types.Add(typeDefinition);
					MethodDefinition methodDefinition = new MethodDefinition("GetTypeFromHandleUnsafe", Mono.Cecil.MethodAttributes.FamANDAssem | Mono.Cecil.MethodAttributes.Family | Mono.Cecil.MethodAttributes.Static, moduleDefinition.ImportReference(typeof(Type)))
					{
						IsInternalCall = true
					};
					methodDefinition.Parameters.Add(new ParameterDefinition(moduleDefinition.ImportReference(typeof(IntPtr))));
					typeDefinition.Methods.Add(methodDefinition);
					assembly = ReflectionHelper.Load(moduleDefinition);
				}
				runtime.MakeAssemblySystemAssembly(assembly);
				return assembly.GetType("System.Type").GetMethod("GetTypeFromHandleUnsafe", (BindingFlags)(-1));
			}

			// Token: 0x0400119C RID: 4508
			public readonly Core21Runtime.JitHookHelpersHolder.MethodHandle_GetLoaderAllocatorD MethodHandle_GetLoaderAllocator;

			// Token: 0x0400119D RID: 4509
			public readonly Core21Runtime.JitHookHelpersHolder.CreateRuntimeMethodInfoStubD CreateRuntimeMethodInfoStub;

			// Token: 0x0400119E RID: 4510
			public readonly Core21Runtime.JitHookHelpersHolder.CreateRuntimeMethodHandleD CreateRuntimeMethodHandle;

			// Token: 0x0400119F RID: 4511
			public readonly Core21Runtime.JitHookHelpersHolder.GetDeclaringTypeOfMethodHandleD GetDeclaringTypeOfMethodHandle;

			// Token: 0x040011A0 RID: 4512
			public readonly Core21Runtime.JitHookHelpersHolder.GetTypeFromNativeHandleD GetTypeFromNativeHandle;

			// Token: 0x02000509 RID: 1289
			// (Invoke) Token: 0x06001C7C RID: 7292
			[NullableContext(0)]
			public delegate object MethodHandle_GetLoaderAllocatorD(IntPtr methodHandle);

			// Token: 0x0200050A RID: 1290
			// (Invoke) Token: 0x06001C80 RID: 7296
			[NullableContext(0)]
			public delegate object CreateRuntimeMethodInfoStubD(IntPtr methodHandle, object loaderAllocator);

			// Token: 0x0200050B RID: 1291
			// (Invoke) Token: 0x06001C84 RID: 7300
			[NullableContext(0)]
			public delegate RuntimeMethodHandle CreateRuntimeMethodHandleD(object runtimeMethodInfo);

			// Token: 0x0200050C RID: 1292
			// (Invoke) Token: 0x06001C88 RID: 7304
			[NullableContext(0)]
			public delegate Type GetDeclaringTypeOfMethodHandleD(IntPtr methodHandle);

			// Token: 0x0200050D RID: 1293
			// (Invoke) Token: 0x06001C8C RID: 7308
			[NullableContext(0)]
			public delegate Type GetTypeFromNativeHandleD(IntPtr handle);
		}
	}
}
