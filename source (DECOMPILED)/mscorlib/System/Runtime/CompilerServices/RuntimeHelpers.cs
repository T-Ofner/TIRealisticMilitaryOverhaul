using System;
using System.Runtime.ConstrainedExecution;
using System.Security;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200089B RID: 2203
	public static class RuntimeHelpers
	{
		// Token: 0x06005492 RID: 21650
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void InitializeArray(Array array, IntPtr fldHandle);

		// Token: 0x06005493 RID: 21651 RVA: 0x0012830F File Offset: 0x0012650F
		public static void InitializeArray(Array array, RuntimeFieldHandle fldHandle)
		{
			if (array == null || fldHandle.Value == IntPtr.Zero)
			{
				throw new ArgumentNullException();
			}
			RuntimeHelpers.InitializeArray(array, fldHandle.Value);
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06005494 RID: 21652
		public static extern int OffsetToStringData
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06005495 RID: 21653 RVA: 0x00063947 File Offset: 0x00061B47
		public static int GetHashCode(object o)
		{
			return object.InternalGetHashCode(o);
		}

		// Token: 0x06005496 RID: 21654 RVA: 0x0012833A File Offset: 0x0012653A
		public new static bool Equals(object o1, object o2)
		{
			if (o1 == o2)
			{
				return true;
			}
			if (o1 == null || o2 == null)
			{
				return false;
			}
			if (o1 is ValueType)
			{
				return ValueType.DefaultEquals(o1, o2);
			}
			return object.Equals(o1, o2);
		}

		// Token: 0x06005497 RID: 21655
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern object GetObjectValue(object obj);

		// Token: 0x06005498 RID: 21656
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void RunClassConstructor(IntPtr type);

		// Token: 0x06005499 RID: 21657 RVA: 0x00128361 File Offset: 0x00126561
		public static void RunClassConstructor(RuntimeTypeHandle type)
		{
			if (type.Value == IntPtr.Zero)
			{
				throw new ArgumentException("Handle is not initialized.", "type");
			}
			RuntimeHelpers.RunClassConstructor(type.Value);
		}

		// Token: 0x0600549A RID: 21658
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool SufficientExecutionStack();

		// Token: 0x0600549B RID: 21659 RVA: 0x00128392 File Offset: 0x00126592
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static void EnsureSufficientExecutionStack()
		{
			if (RuntimeHelpers.SufficientExecutionStack())
			{
				return;
			}
			throw new InsufficientExecutionStackException();
		}

		// Token: 0x0600549C RID: 21660 RVA: 0x001283A1 File Offset: 0x001265A1
		public static bool TryEnsureSufficientExecutionStack()
		{
			return RuntimeHelpers.SufficientExecutionStack();
		}

		// Token: 0x0600549D RID: 21661 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("Currently a no-op")]
		public static void ExecuteCodeWithGuaranteedCleanup(RuntimeHelpers.TryCode code, RuntimeHelpers.CleanupCode backoutCode, object userData)
		{
		}

		// Token: 0x0600549E RID: 21662 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("Currently a no-op")]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public static void PrepareConstrainedRegions()
		{
		}

		// Token: 0x0600549F RID: 21663 RVA: 0x00002194 File Offset: 0x00000394
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[MonoTODO("Currently a no-op")]
		public static void PrepareConstrainedRegionsNoOP()
		{
		}

		// Token: 0x060054A0 RID: 21664 RVA: 0x00002194 File Offset: 0x00000394
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[MonoTODO("Currently a no-op")]
		public static void ProbeForSufficientStack()
		{
		}

		// Token: 0x060054A1 RID: 21665 RVA: 0x001283A8 File Offset: 0x001265A8
		[MonoTODO("Currently a no-op")]
		[SecurityCritical]
		public static void PrepareDelegate(Delegate d)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
		}

		// Token: 0x060054A2 RID: 21666 RVA: 0x00002194 File Offset: 0x00000394
		[SecurityCritical]
		[MonoTODO("Currently a no-op")]
		public static void PrepareContractedDelegate(Delegate d)
		{
		}

		// Token: 0x060054A3 RID: 21667 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("Currently a no-op")]
		public static void PrepareMethod(RuntimeMethodHandle method)
		{
		}

		// Token: 0x060054A4 RID: 21668 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("Currently a no-op")]
		public static void PrepareMethod(RuntimeMethodHandle method, RuntimeTypeHandle[] instantiation)
		{
		}

		// Token: 0x060054A5 RID: 21669 RVA: 0x001283B8 File Offset: 0x001265B8
		public static void RunModuleConstructor(ModuleHandle module)
		{
			if (module == ModuleHandle.EmptyHandle)
			{
				throw new ArgumentException("Handle is not initialized.", "module");
			}
			RuntimeHelpers.RunModuleConstructor(module.Value);
		}

		// Token: 0x060054A6 RID: 21670
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void RunModuleConstructor(IntPtr module);

		// Token: 0x060054A7 RID: 21671 RVA: 0x001283E3 File Offset: 0x001265E3
		public static bool IsReferenceOrContainsReferences<T>()
		{
			return !typeof(T).IsValueType || RuntimeTypeHandle.HasReferences(typeof(T) as RuntimeType);
		}

		// Token: 0x0200089C RID: 2204
		// (Invoke) Token: 0x060054A9 RID: 21673
		public delegate void TryCode(object userData);

		// Token: 0x0200089D RID: 2205
		// (Invoke) Token: 0x060054AD RID: 21677
		public delegate void CleanupCode(object userData, bool exceptionThrown);
	}
}
