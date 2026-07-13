using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x0200051F RID: 1311
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class FxCoreBaseRuntime : IRuntime
	{
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001CD7 RID: 7383
		public abstract RuntimeKind Target { get; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x0005DFEA File Offset: 0x0005C1EA
		public virtual RuntimeFeature Features
		{
			get
			{
				return RuntimeFeature.PreciseGC | RuntimeFeature.GenericSharing | RuntimeFeature.DisableInlining | RuntimeFeature.RequiresMethodIdentification | RuntimeFeature.RequiresBodyThunkWalking | RuntimeFeature.HasKnownABI | RuntimeFeature.RequiresCustomMethodCompile;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x0005DFF4 File Offset: 0x0005C1F4
		public Abi Abi
		{
			get
			{
				Abi? abiCore = this.AbiCore;
				if (abiCore == null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 1);
					defaultInterpolatedStringHandler.AppendLiteral("The runtime's Abi field is not set, and is unusable (");
					defaultInterpolatedStringHandler.AppendFormatted<Type>(base.GetType());
					defaultInterpolatedStringHandler.AppendLiteral(")");
					throw new PlatformNotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				return abiCore.GetValueOrDefault();
			}
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x0005E054 File Offset: 0x0005C254
		private static TypeClassification ClassifyRyuJitX86(Type type, bool isReturn)
		{
			while (!type.IsPrimitive || type.IsEnum)
			{
				FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (fields == null || fields.Length != 1)
				{
					break;
				}
				type = fields[0].FieldType;
			}
			TypeCode typeCode = Type.GetTypeCode(type);
			bool flag = typeCode == TypeCode.Boolean || typeCode - TypeCode.SByte <= 5;
			if (flag || type == typeof(IntPtr) || type == typeof(UIntPtr))
			{
				return TypeClassification.InRegister;
			}
			flag = isReturn;
			if (flag)
			{
				bool flag2 = typeCode - TypeCode.Int64 <= 1;
				flag = flag2;
			}
			if (flag)
			{
				return TypeClassification.InRegister;
			}
			if (isReturn)
			{
				return TypeClassification.ByReference;
			}
			return TypeClassification.OnStack;
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x0005E0F0 File Offset: 0x0005C2F0
		protected FxCoreBaseRuntime()
		{
			if (PlatformDetection.Architecture == ArchitectureKind.x86)
			{
				global::System.ReadOnlyMemory<SpecialArgumentKind> readOnlyMemory = new SpecialArgumentKind[]
				{
					SpecialArgumentKind.ThisPointer,
					SpecialArgumentKind.ReturnBuffer,
					SpecialArgumentKind.UserArguments,
					SpecialArgumentKind.GenericContext
				};
				Classifier classifier;
				if ((classifier = FxCoreBaseRuntime.<>O.<0>__ClassifyRyuJitX86) == null)
				{
					classifier = (FxCoreBaseRuntime.<>O.<0>__ClassifyRyuJitX86 = new Classifier(FxCoreBaseRuntime.ClassifyRyuJitX86));
				}
				this.AbiCore = new Abi?(new Abi(readOnlyMemory, classifier, true));
			}
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x0005E150 File Offset: 0x0005C350
		protected static Abi AbiForCoreFx45X64(Abi baseAbi)
		{
			Abi abi = baseAbi;
			abi.ArgumentOrder = new SpecialArgumentKind[]
			{
				SpecialArgumentKind.ThisPointer,
				SpecialArgumentKind.ReturnBuffer,
				SpecialArgumentKind.GenericContext,
				SpecialArgumentKind.UserArguments
			};
			return abi;
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x0005E17D File Offset: 0x0005C37D
		public virtual MethodBase GetIdentifiable(MethodBase method)
		{
			if (FxCoreBaseRuntime.RTDynamicMethod_m_owner != null && method.GetType() == FxCoreBaseRuntime.RTDynamicMethod)
			{
				return (MethodBase)FxCoreBaseRuntime.RTDynamicMethod_m_owner.GetValue(method);
			}
			return method;
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x0005E1B0 File Offset: 0x0005C3B0
		public virtual RuntimeMethodHandle GetMethodHandle(MethodBase method)
		{
			DynamicMethod dynamicMethod = method as DynamicMethod;
			if (dynamicMethod != null)
			{
				RuntimeMethodHandle runtimeMethodHandle;
				if (this.TryGetDMHandle(dynamicMethod, out runtimeMethodHandle) && this.TryInvokeBclCompileMethod(runtimeMethodHandle))
				{
					return runtimeMethodHandle;
				}
				try
				{
					dynamicMethod.CreateDelegate(typeof(MulticastDelegate));
				}
				catch
				{
				}
				if (this.TryGetDMHandle(dynamicMethod, out runtimeMethodHandle))
				{
					return runtimeMethodHandle;
				}
				if (FxCoreBaseRuntime._DynamicMethod_m_method != null)
				{
					return (RuntimeMethodHandle)FxCoreBaseRuntime._DynamicMethod_m_method.GetValue(method);
				}
			}
			return method.MethodHandle;
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x0005E238 File Offset: 0x0005C438
		public bool RequiresGenericContext(MethodBase method)
		{
			Type type = method.DeclaringType ?? typeof(object);
			if (!method.IsGenericMethod && !type.IsGenericType)
			{
				return false;
			}
			IEnumerable<Type> enumerable = (method.IsGenericMethod ? method.GetGenericArguments() : Type.EmptyTypes);
			Func<Type, bool> func;
			if ((func = FxCoreBaseRuntime.<>O.<1>__IsGenericSharedType) == null)
			{
				func = (FxCoreBaseRuntime.<>O.<1>__IsGenericSharedType = new Func<Type, bool>(FxCoreBaseRuntime.IsGenericSharedType));
			}
			if (enumerable.Any<Type>(func))
			{
				return true;
			}
			if (!method.IsGenericMethod && !method.IsStatic && !type.IsValueType && (!type.IsInterface || method.IsAbstract))
			{
				return false;
			}
			IEnumerable<Type> enumerable2 = (type.IsGenericType ? type.GetGenericArguments() : Type.EmptyTypes);
			Func<Type, bool> func2;
			if ((func2 = FxCoreBaseRuntime.<>O.<1>__IsGenericSharedType) == null)
			{
				func2 = (FxCoreBaseRuntime.<>O.<1>__IsGenericSharedType = new Func<Type, bool>(FxCoreBaseRuntime.IsGenericSharedType));
			}
			return enumerable2.Any<Type>(func2);
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x0005E310 File Offset: 0x0005C510
		private static bool IsGenericSharedType(Type type)
		{
			if (type.IsPrimitive)
			{
				return false;
			}
			if (!type.IsValueType)
			{
				return true;
			}
			if (type.IsGenericType)
			{
				IEnumerable<Type> genericArguments = type.GetGenericArguments();
				Func<Type, bool> func;
				if ((func = FxCoreBaseRuntime.<>O.<1>__IsGenericSharedType) == null)
				{
					func = (FxCoreBaseRuntime.<>O.<1>__IsGenericSharedType = new Func<Type, bool>(FxCoreBaseRuntime.IsGenericSharedType));
				}
				return genericArguments.Any<Type>(func);
			}
			return false;
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x0005E364 File Offset: 0x0005C564
		private Func<DynamicMethod, RuntimeMethodHandle> GetDMHandleHelper
		{
			get
			{
				Func<DynamicMethod, RuntimeMethodHandle> func;
				if ((func = this.lazyGetDmHandleHelper) == null)
				{
					func = (this.lazyGetDmHandleHelper = FxCoreBaseRuntime.CreateGetDMHandleHelper());
				}
				return func;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x0005E389 File Offset: 0x0005C589
		private static bool CanCreateGetDMHandleHelper
		{
			get
			{
				return FxCoreBaseRuntime._DynamicMethod_GetMethodDescriptor != null;
			}
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x0005E398 File Offset: 0x0005C598
		private static Func<DynamicMethod, RuntimeMethodHandle> CreateGetDMHandleHelper()
		{
			Helpers.Assert(FxCoreBaseRuntime.CanCreateGetDMHandleHelper, null, "CanCreateGetDMHandleHelper");
			Func<DynamicMethod, RuntimeMethodHandle> func;
			using (DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition("get DynamicMethod RuntimeMethodHandle", typeof(RuntimeMethodHandle), new Type[] { typeof(DynamicMethod) }))
			{
				ModuleDefinition module = dynamicMethodDefinition.Module;
				ILProcessor ilprocessor = dynamicMethodDefinition.GetILProcessor();
				Helpers.Assert(FxCoreBaseRuntime._DynamicMethod_GetMethodDescriptor != null, null, "_DynamicMethod_GetMethodDescriptor is not null");
				ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldarg_0);
				ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Call, FxCoreBaseRuntime._DynamicMethod_GetMethodDescriptor);
				ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ret);
				func = dynamicMethodDefinition.Generate().CreateDelegate<Func<DynamicMethod, RuntimeMethodHandle>>();
			}
			return func;
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x0005E450 File Offset: 0x0005C650
		private Action<RuntimeMethodHandle> BclCompileMethodHelper
		{
			get
			{
				Action<RuntimeMethodHandle> action;
				if ((action = this.lazyBclCompileMethod) == null)
				{
					action = (this.lazyBclCompileMethod = FxCoreBaseRuntime.CreateBclCompileMethodHelper());
				}
				return action;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x0005E475 File Offset: 0x0005C675
		private static bool CanCreateBclCompileMethodHelper
		{
			get
			{
				return FxCoreBaseRuntime._RuntimeHelpers__CompileMethod != null && (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIntPtr || (FxCoreBaseRuntime._RuntimeMethodHandle_m_value != null && (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIRuntimeMethodInfo || (FxCoreBaseRuntime._IRuntimeMethodInfo_get_Value != null && FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesRuntimeMethodHandleInternal))));
			}
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x0005E4AC File Offset: 0x0005C6AC
		private static Action<RuntimeMethodHandle> CreateBclCompileMethodHelper()
		{
			Helpers.Assert(FxCoreBaseRuntime.CanCreateBclCompileMethodHelper, null, "CanCreateBclCompileMethodHelper");
			Action<RuntimeMethodHandle> action;
			using (DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition("invoke RuntimeHelpers.CompileMethod", null, new Type[] { typeof(RuntimeMethodHandle) }))
			{
				ModuleDefinition module = dynamicMethodDefinition.Module;
				ILProcessor ilprocessor = dynamicMethodDefinition.GetILProcessor();
				ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldarga_S, 0);
				if (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIntPtr)
				{
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Call, module.ImportReference(FxCoreBaseRuntime._RuntimeMethodHandle_get_Value));
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Call, module.ImportReference(FxCoreBaseRuntime._RuntimeHelpers__CompileMethod));
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ret);
					action = dynamicMethodDefinition.Generate().CreateDelegate<Action<RuntimeMethodHandle>>();
				}
				else
				{
					Helpers.Assert(FxCoreBaseRuntime._RuntimeMethodHandle_m_value != null, null, "_RuntimeMethodHandle_m_value is not null");
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldfld, module.ImportReference(FxCoreBaseRuntime._RuntimeMethodHandle_m_value));
					if (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIRuntimeMethodInfo)
					{
						ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Call, module.ImportReference(FxCoreBaseRuntime._RuntimeHelpers__CompileMethod));
						ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ret);
						action = dynamicMethodDefinition.Generate().CreateDelegate<Action<RuntimeMethodHandle>>();
					}
					else
					{
						Helpers.Assert(FxCoreBaseRuntime._IRuntimeMethodInfo_get_Value != null, null, "_IRuntimeMethodInfo_get_Value is not null");
						ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Callvirt, module.ImportReference(FxCoreBaseRuntime._IRuntimeMethodInfo_get_Value));
						if (!FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesRuntimeMethodHandleInternal)
						{
							Helpers.Assert(false, "Tried to generate BCL CompileMethod helper when it's not possible? (This should never happen if CanCreateBclCompileMethodHelper is correct)", "false");
							throw new InvalidOperationException("UNREACHABLE");
						}
						ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Call, module.ImportReference(FxCoreBaseRuntime._RuntimeHelpers__CompileMethod));
						ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ret);
						action = dynamicMethodDefinition.Generate().CreateDelegate<Action<RuntimeMethodHandle>>();
					}
				}
			}
			return action;
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x0005E65C File Offset: 0x0005C85C
		private bool TryGetDMHandle(DynamicMethod dm, out RuntimeMethodHandle handle)
		{
			if (FxCoreBaseRuntime.CanCreateGetDMHandleHelper)
			{
				handle = this.GetDMHandleHelper(dm);
				return true;
			}
			return FxCoreBaseRuntime.TryGetDMHandleRefl(dm, out handle);
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x0005E680 File Offset: 0x0005C880
		protected bool TryInvokeBclCompileMethod(RuntimeMethodHandle handle)
		{
			if (FxCoreBaseRuntime.CanCreateBclCompileMethodHelper)
			{
				this.BclCompileMethodHelper(handle);
				return true;
			}
			return FxCoreBaseRuntime.TryInvokeBclCompileMethodRefl(handle);
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x0005E69D File Offset: 0x0005C89D
		private static bool TryGetDMHandleRefl(DynamicMethod dm, out RuntimeMethodHandle handle)
		{
			handle = default(RuntimeMethodHandle);
			if (FxCoreBaseRuntime._DynamicMethod_GetMethodDescriptor == null)
			{
				return false;
			}
			handle = (RuntimeMethodHandle)FxCoreBaseRuntime._DynamicMethod_GetMethodDescriptor.Invoke(dm, null);
			return true;
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x0005E6C8 File Offset: 0x0005C8C8
		private static bool TryInvokeBclCompileMethodRefl(RuntimeMethodHandle handle)
		{
			if (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod == null)
			{
				return false;
			}
			if (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIntPtr)
			{
				FxCoreBaseRuntime._RuntimeHelpers__CompileMethod.Invoke(null, new object[] { handle.Value });
				return true;
			}
			if (FxCoreBaseRuntime._RuntimeMethodHandle_m_value == null)
			{
				return false;
			}
			object value = FxCoreBaseRuntime._RuntimeMethodHandle_m_value.GetValue(handle);
			if (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIRuntimeMethodInfo)
			{
				FxCoreBaseRuntime._RuntimeHelpers__CompileMethod.Invoke(null, new object[] { value });
				return true;
			}
			if (FxCoreBaseRuntime._IRuntimeMethodInfo_get_Value == null)
			{
				return false;
			}
			object obj = FxCoreBaseRuntime._IRuntimeMethodInfo_get_Value.Invoke(value, null);
			if (FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesRuntimeMethodHandleInternal)
			{
				FxCoreBaseRuntime._RuntimeHelpers__CompileMethod.Invoke(null, new object[] { obj });
				return true;
			}
			bool flag;
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(81, 1, out flag);
			if (flag)
			{
				debugLogErrorStringHandler.AppendLiteral("Could not compile DynamicMethod using BCL reflection (_CompileMethod first arg: ");
				debugLogErrorStringHandler.AppendFormatted<Type>(FxCoreBaseRuntime.RtH_CM_FirstArg);
				debugLogErrorStringHandler.AppendLiteral(")");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
			return false;
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x0005E7B0 File Offset: 0x0005C9B0
		public virtual void Compile(MethodBase method)
		{
			RuntimeMethodHandle methodHandle = this.GetMethodHandle(method);
			RuntimeHelpers.PrepareMethod(methodHandle);
			Helpers.Assert(this.TryInvokeBclCompileMethod(methodHandle), null, "TryInvokeBclCompileMethod(handle)");
			if (method.IsVirtual)
			{
				Type declaringType = method.DeclaringType;
				if (declaringType != null && declaringType.IsValueType)
				{
					if (this.TryGetCanonicalMethodHandle(ref methodHandle))
					{
						Helpers.Assert(this.TryInvokeBclCompileMethod(methodHandle), null, "TryInvokeBclCompileMethod(handle)");
						return;
					}
					try
					{
						method.CreateDelegate<Action>();
					}
					catch (Exception ex)
					{
						bool flag;
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler debugLogSpamStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler(91, 1, out flag);
						if (flag)
						{
							debugLogSpamStringHandler.AppendLiteral("Caught exception while attempting to compile real entry point of virtual method on struct: ");
							debugLogSpamStringHandler.AppendFormatted<Exception>(ex);
						}
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Spam(ref debugLogSpamStringHandler);
					}
				}
			}
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x0001908C File Offset: 0x0001728C
		protected virtual bool TryGetCanonicalMethodHandle(ref RuntimeMethodHandle handle)
		{
			return false;
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x00028841 File Offset: 0x00026A41
		[return: Nullable(2)]
		public virtual IDisposable PinMethodIfNeeded(MethodBase method)
		{
			return null;
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x0005E85C File Offset: 0x0005CA5C
		public unsafe virtual void DisableInlining(MethodBase method)
		{
			RuntimeMethodHandle methodHandle = this.GetMethodHandle(method);
			int num = (FxCoreBaseRuntime.IsDebugClr ? (IntPtr.Size + IntPtr.Size + IntPtr.Size + IntPtr.Size + IntPtr.Size) : 0) + 2 + 1 + 1 + 2;
			ushort* ptr = (ushort*)((byte*)(void*)methodHandle.Value + num);
			ushort* ptr2 = ptr;
			*ptr2 |= 8192;
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x0005E8BC File Offset: 0x0005CABC
		public virtual IntPtr GetMethodEntryPoint(MethodBase method)
		{
			method = this.GetIdentifiable(method);
			if (method.IsVirtual)
			{
				Type declaringType = method.DeclaringType;
				if (declaringType != null && declaringType.IsValueType)
				{
					return method.GetLdftnPointer();
				}
			}
			return this.GetMethodHandle(method).GetFunctionPointer();
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06001CF0 RID: 7408 RVA: 0x0005E904 File Offset: 0x0005CB04
		// (remove) Token: 0x06001CF1 RID: 7409 RVA: 0x0005E93C File Offset: 0x0005CB3C
		[Nullable(2)]
		[method: NullableContext(2)]
		[field: Nullable(2)]
		public event OnMethodCompiledCallback OnMethodCompiled;

		// Token: 0x06001CF2 RID: 7410 RVA: 0x0005E974 File Offset: 0x0005CB74
		[NullableContext(0)]
		protected unsafe virtual void OnMethodCompiledCore(RuntimeTypeHandle declaringType, RuntimeMethodHandle methodHandle, global::System.ReadOnlyMemory<RuntimeTypeHandle>? genericTypeArguments, global::System.ReadOnlyMemory<RuntimeTypeHandle>? genericMethodArguments, IntPtr methodBodyStart, IntPtr methodBodyRw, ulong methodBodySize)
		{
			try
			{
				Type type = Type.GetTypeFromHandle(declaringType);
				if (genericTypeArguments != null)
				{
					global::System.ReadOnlyMemory<RuntimeTypeHandle> valueOrDefault = genericTypeArguments.GetValueOrDefault();
					if (type.IsGenericTypeDefinition)
					{
						Type[] array = new Type[valueOrDefault.Length];
						for (int i = 0; i < valueOrDefault.Length; i++)
						{
							array[i] = Type.GetTypeFromHandle(*valueOrDefault.Span[i]);
						}
						type = type.MakeGenericType(array);
					}
				}
				MethodBase methodBase = MethodBase.GetMethodFromHandle(methodHandle, type.TypeHandle);
				if (methodBase == null)
				{
					foreach (MethodInfo methodInfo in type.GetMethods((BindingFlags)(-1)))
					{
						if (methodInfo.MethodHandle.Value == methodHandle.Value)
						{
							methodBase = methodInfo;
							break;
						}
					}
				}
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler debugLogSpamStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler(28, 3, out flag);
				if (flag)
				{
					debugLogSpamStringHandler.AppendLiteral("JIT compiled ");
					debugLogSpamStringHandler.AppendFormatted<MethodBase>(methodBase);
					debugLogSpamStringHandler.AppendLiteral(" to 0x");
					debugLogSpamStringHandler.AppendFormatted<IntPtr>(methodBodyStart, "x16");
					debugLogSpamStringHandler.AppendLiteral(" (rw: 0x");
					debugLogSpamStringHandler.AppendFormatted<IntPtr>(methodBodyRw, "x16");
					debugLogSpamStringHandler.AppendLiteral(")");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Spam(ref debugLogSpamStringHandler);
				try
				{
					OnMethodCompiledCallback onMethodCompiled = this.OnMethodCompiled;
					if (onMethodCompiled != null)
					{
						onMethodCompiled(methodHandle, methodBase, methodBodyStart, methodBodyRw, methodBodySize);
					}
				}
				catch (Exception ex)
				{
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(40, 1, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("Error executing OnMethodCompiled event: ");
						debugLogErrorStringHandler.AppendFormatted<Exception>(ex);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
				}
			}
			catch (Exception ex2)
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(31, 1, out flag);
				if (flag)
				{
					debugLogErrorStringHandler.AppendLiteral("Error in OnMethodCompiledCore: ");
					debugLogErrorStringHandler.AppendFormatted<Exception>(ex2);
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
			}
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x0005EB60 File Offset: 0x0005CD60
		// Note: this type is marked as 'beforefieldinit'.
		static FxCoreBaseRuntime()
		{
			Type rtdynamicMethod = FxCoreBaseRuntime.RTDynamicMethod;
			FxCoreBaseRuntime.RTDynamicMethod_m_owner = ((rtdynamicMethod != null) ? rtdynamicMethod.GetField("m_owner", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : null);
			FxCoreBaseRuntime._DynamicMethod_m_method = typeof(DynamicMethod).GetField("m_method", BindingFlags.Instance | BindingFlags.NonPublic);
			FxCoreBaseRuntime._DynamicMethod_GetMethodDescriptor = typeof(DynamicMethod).GetMethod("GetMethodDescriptor", BindingFlags.Instance | BindingFlags.NonPublic);
			FxCoreBaseRuntime._RuntimeMethodHandle_get_Value = typeof(RuntimeMethodHandle).GetMethod("get_Value", BindingFlags.Instance | BindingFlags.Public);
			FxCoreBaseRuntime._RuntimeMethodHandle_m_value = typeof(RuntimeMethodHandle).GetField("m_value", BindingFlags.Instance | BindingFlags.NonPublic);
			Type type = typeof(RuntimeMethodHandle).Assembly.GetType("System.IRuntimeMethodInfo");
			FxCoreBaseRuntime._IRuntimeMethodInfo_get_Value = ((type != null) ? type.GetMethod("get_Value") : null);
			FxCoreBaseRuntime._RuntimeHelpers__CompileMethod = typeof(RuntimeHelpers).GetMethod("_CompileMethod", BindingFlags.Static | BindingFlags.NonPublic) ?? typeof(RuntimeHelpers).GetMethod("CompileMethod", BindingFlags.Static | BindingFlags.NonPublic);
			MethodInfo runtimeHelpers__CompileMethod = FxCoreBaseRuntime._RuntimeHelpers__CompileMethod;
			FxCoreBaseRuntime.RtH_CM_FirstArg = ((runtimeHelpers__CompileMethod != null) ? runtimeHelpers__CompileMethod.GetParameters()[0].ParameterType : null);
			Type rtH_CM_FirstArg = FxCoreBaseRuntime.RtH_CM_FirstArg;
			FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIntPtr = ((rtH_CM_FirstArg != null) ? rtH_CM_FirstArg.FullName : null) == "System.IntPtr";
			Type rtH_CM_FirstArg2 = FxCoreBaseRuntime.RtH_CM_FirstArg;
			FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesIRuntimeMethodInfo = ((rtH_CM_FirstArg2 != null) ? rtH_CM_FirstArg2.FullName : null) == "System.IRuntimeMethodInfo";
			Type rtH_CM_FirstArg3 = FxCoreBaseRuntime.RtH_CM_FirstArg;
			FxCoreBaseRuntime._RuntimeHelpers__CompileMethod_TakesRuntimeMethodHandleInternal = ((rtH_CM_FirstArg3 != null) ? rtH_CM_FirstArg3.FullName : null) == "System.RuntimeMethodHandleInternal";
			bool flag;
			FxCoreBaseRuntime.IsDebugClr = Switches.TryGetSwitchEnabled("DebugClr", out flag) && flag;
		}

		// Token: 0x040011C9 RID: 4553
		protected Abi? AbiCore;

		// Token: 0x040011CA RID: 4554
		[Nullable(2)]
		private static readonly Type RTDynamicMethod = typeof(DynamicMethod).GetNestedType("RTDynamicMethod", BindingFlags.NonPublic);

		// Token: 0x040011CB RID: 4555
		[Nullable(2)]
		private static readonly FieldInfo RTDynamicMethod_m_owner;

		// Token: 0x040011CC RID: 4556
		[Nullable(2)]
		private static readonly FieldInfo _DynamicMethod_m_method;

		// Token: 0x040011CD RID: 4557
		[Nullable(2)]
		private static readonly MethodInfo _DynamicMethod_GetMethodDescriptor;

		// Token: 0x040011CE RID: 4558
		[Nullable(2)]
		private static readonly MethodInfo _RuntimeMethodHandle_get_Value;

		// Token: 0x040011CF RID: 4559
		[Nullable(2)]
		private static readonly FieldInfo _RuntimeMethodHandle_m_value;

		// Token: 0x040011D0 RID: 4560
		[Nullable(2)]
		private static readonly MethodInfo _IRuntimeMethodInfo_get_Value;

		// Token: 0x040011D1 RID: 4561
		[Nullable(2)]
		private static readonly MethodInfo _RuntimeHelpers__CompileMethod;

		// Token: 0x040011D2 RID: 4562
		[Nullable(2)]
		private static readonly Type RtH_CM_FirstArg;

		// Token: 0x040011D3 RID: 4563
		private static readonly bool _RuntimeHelpers__CompileMethod_TakesIntPtr;

		// Token: 0x040011D4 RID: 4564
		private static readonly bool _RuntimeHelpers__CompileMethod_TakesIRuntimeMethodInfo;

		// Token: 0x040011D5 RID: 4565
		private static readonly bool _RuntimeHelpers__CompileMethod_TakesRuntimeMethodHandleInternal;

		// Token: 0x040011D6 RID: 4566
		[Nullable(new byte[] { 2, 1 })]
		private Func<DynamicMethod, RuntimeMethodHandle> lazyGetDmHandleHelper;

		// Token: 0x040011D7 RID: 4567
		[Nullable(2)]
		private Action<RuntimeMethodHandle> lazyBclCompileMethod;

		// Token: 0x040011D8 RID: 4568
		protected static readonly bool IsDebugClr;

		// Token: 0x02000520 RID: 1312
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040011DA RID: 4570
			[Nullable(0)]
			public static Classifier <0>__ClassifyRyuJitX86;

			// Token: 0x040011DB RID: 4571
			[Nullable(0)]
			public static Func<Type, bool> <1>__IsGenericSharedType;
		}
	}
}
