using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.Core.Interop;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x0200051E RID: 1310
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class FxCLR4Runtime : FxBaseRuntime
	{
		// Token: 0x06001CD3 RID: 7379 RVA: 0x0005DEA4 File Offset: 0x0005C0A4
		public FxCLR4Runtime(ISystem system)
		{
			this.system = system;
			if (PlatformDetection.Architecture == ArchitectureKind.x86_64 && (PlatformDetection.RuntimeVersion.Revision >= 17379 || PlatformDetection.RuntimeVersion.Minor >= 5))
			{
				Abi? defaultAbi = system.DefaultAbi;
				if (defaultAbi != null)
				{
					Abi valueOrDefault = defaultAbi.GetValueOrDefault();
					this.AbiCore = new Abi?(FxCoreBaseRuntime.AbiForCoreFx45X64(valueOrDefault));
				}
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001CD4 RID: 7380 RVA: 0x0005DF0D File Offset: 0x0005C10D
		public override RuntimeFeature Features
		{
			get
			{
				return base.Features & ~RuntimeFeature.RequiresBodyThunkWalking;
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x0005DF1C File Offset: 0x0005C11C
		private unsafe IntPtr GetMethodBodyPtr(MethodBase method, RuntimeMethodHandle handle)
		{
			Fx.V48.MethodDesc* ptr = (Fx.V48.MethodDesc*)(void*)handle.Value;
			ptr = Fx.V48.MethodDesc.FindTightlyBoundWrappedMethodDesc(ptr);
			return (IntPtr)ptr->GetNativeCode();
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x0005DF48 File Offset: 0x0005C148
		public override IntPtr GetMethodEntryPoint(MethodBase method)
		{
			method = this.GetIdentifiable(method);
			RuntimeMethodHandle methodHandle = this.GetMethodHandle(method);
			bool flag = false;
			IntPtr intPtr;
			for (;;)
			{
				Helpers.Assert(base.TryInvokeBclCompileMethod(methodHandle), null, "TryInvokeBclCompileMethod(handle)");
				methodHandle.GetFunctionPointer();
				intPtr = this.GetMethodBodyPtr(method, methodHandle);
				if (!(intPtr == IntPtr.Zero))
				{
					return intPtr;
				}
				if (flag)
				{
					break;
				}
				Helpers.Assert(base.TryInvokeBclCompileMethod(methodHandle), null, "TryInvokeBclCompileMethod(handle)");
				flag = true;
			}
			intPtr = methodHandle.GetFunctionPointer();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Could not get entry point normally, GetFunctionPointer() = ");
			defaultInterpolatedStringHandler.AppendFormatted<IntPtr>(intPtr, "x16");
			throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		// Token: 0x040011C8 RID: 4552
		private ISystem system;
	}
}
