using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using MonoMod.Core.Utils;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000519 RID: 1305
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class CoreBaseRuntime : FxCoreBaseRuntime, IInitialize
	{
		// Token: 0x06001CBD RID: 7357 RVA: 0x0005DA28 File Offset: 0x0005BC28
		public static CoreBaseRuntime CreateForVersion(Version version, ISystem system, IArchitecture arch)
		{
			switch (version.Major)
			{
			case 2:
			case 4:
				return new Core21Runtime(system);
			case 3:
			{
				int minor = version.Minor;
				Core30Runtime core30Runtime;
				if (minor != 0)
				{
					if (minor != 1)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
						defaultInterpolatedStringHandler.AppendLiteral("Unknown .NET Core 3.x minor version ");
						defaultInterpolatedStringHandler.AppendFormatted<int>(version.Minor);
						throw new PlatformNotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					core30Runtime = new Core31Runtime(system);
				}
				else
				{
					core30Runtime = new Core30Runtime(system);
				}
				return core30Runtime;
			}
			case 5:
				return new Core50Runtime(system);
			case 6:
				return new Core60Runtime(system);
			case 7:
				return new Core70Runtime(system, arch);
			case 8:
				return new Core80Runtime(system, arch);
			case 9:
				return new Core90Runtime(system, arch);
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
				defaultInterpolatedStringHandler.AppendLiteral("CoreCLR version ");
				defaultInterpolatedStringHandler.AppendFormatted<Version>(version);
				defaultInterpolatedStringHandler.AppendLiteral(" is not supported");
				throw new PlatformNotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001CBE RID: 7358 RVA: 0x0001BC03 File Offset: 0x00019E03
		public override RuntimeKind Target
		{
			get
			{
				return RuntimeKind.CoreCLR;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001CBF RID: 7359 RVA: 0x0005DB20 File Offset: 0x0005BD20
		protected ISystem System { get; }

		// Token: 0x06001CC0 RID: 7360 RVA: 0x0005DB28 File Offset: 0x0005BD28
		protected CoreBaseRuntime(ISystem system)
		{
			this.System = system;
			if (PlatformDetection.Architecture == ArchitectureKind.x86_64)
			{
				Abi? defaultAbi = system.DefaultAbi;
				if (defaultAbi != null)
				{
					Abi valueOrDefault = defaultAbi.GetValueOrDefault();
					this.AbiCore = new Abi?(FxCoreBaseRuntime.AbiForCoreFx45X64(valueOrDefault));
				}
			}
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x0005DB73 File Offset: 0x0005BD73
		void IInitialize.Initialize()
		{
			this.InstallJitHook(this.JitObject);
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x0005DB81 File Offset: 0x0005BD81
		private static bool IsMaybeClrJitPath(string path)
		{
			return Path.GetFileNameWithoutExtension(path).EndsWith("clrjit", StringComparison.Ordinal);
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x0005DB94 File Offset: 0x0005BD94
		protected virtual string GetClrJitPath()
		{
			string text = null;
			object obj;
			bool flag;
			if (Switches.TryGetSwitchValue("JitPath", out obj))
			{
				string jitPath = obj as string;
				if (jitPath != null)
				{
					if (!CoreBaseRuntime.IsMaybeClrJitPath(jitPath))
					{
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(77, 1, out flag);
						if (flag)
						{
							debugLogWarningStringHandler.AppendLiteral("Provided value for MonoMod.JitPath switch '");
							debugLogWarningStringHandler.AppendFormatted(jitPath);
							debugLogWarningStringHandler.AppendLiteral("' does not look like a ClrJIT path");
						}
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
					}
					else
					{
						text = this.System.EnumerateLoadedModuleFiles().FirstOrDefault<string>((string f) => f != null && f == jitPath);
						if (text == null)
						{
							<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(82, 1, out flag);
							if (flag)
							{
								debugLogWarningStringHandler.AppendLiteral("Provided path for MonoMod.JitPath switch was not loaded in this process. jitPath: ");
								debugLogWarningStringHandler.AppendFormatted(jitPath);
							}
							<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
						}
					}
				}
			}
			if (text == null)
			{
				text = this.System.EnumerateLoadedModuleFiles().FirstOrDefault<string>((string f) => f != null && CoreBaseRuntime.IsMaybeClrJitPath(f));
			}
			if (text == null)
			{
				throw new PlatformNotSupportedException("Could not locate clrjit library");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(14, 1, out flag);
			if (flag)
			{
				debugLogTraceStringHandler.AppendLiteral("Got jit path: ");
				debugLogTraceStringHandler.AppendFormatted(text);
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			return text;
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x0005DCD8 File Offset: 0x0005BED8
		protected IntPtr JitObject
		{
			get
			{
				IntPtr intPtr = this.lazyJitObject.GetValueOrDefault();
				if (this.lazyJitObject == null)
				{
					intPtr = this.GetJitObject();
					this.lazyJitObject = new IntPtr?(intPtr);
					return intPtr;
				}
				return intPtr;
			}
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x0005DD14 File Offset: 0x0005BF14
		private unsafe IntPtr GetJitObject()
		{
			IntPtr intPtr;
			if (!DynDll.TryOpenLibrary(this.GetClrJitPath(), out intPtr))
			{
				throw new PlatformNotSupportedException("Could not open clrjit library");
			}
			IntPtr intPtr2;
			try
			{
				intPtr2 = calli(System.IntPtr(), (void*)intPtr.GetExport("getJit"));
			}
			catch
			{
				DynDll.CloseLibrary(intPtr);
				throw;
			}
			return intPtr2;
		}

		// Token: 0x06001CC6 RID: 7366
		protected abstract void InstallJitHook(IntPtr jit);

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x0005DD70 File Offset: 0x0005BF70
		[Nullable(2)]
		protected INativeExceptionHelper NativeExceptionHelper
		{
			[NullableContext(2)]
			get
			{
				INativeExceptionHelper nativeExceptionHelper;
				if ((nativeExceptionHelper = this.lazyNativeExceptionHelper) == null)
				{
					nativeExceptionHelper = (this.lazyNativeExceptionHelper = this.System.NativeExceptionHelper);
				}
				return nativeExceptionHelper;
			}
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x0005DD9B File Offset: 0x0005BF9B
		[NullableContext(2)]
		protected IntPtr EHNativeToManaged(IntPtr target, out IDisposable handle)
		{
			if (this.NativeExceptionHelper != null)
			{
				return this.NativeExceptionHelper.CreateNativeToManagedHelper(target, out handle);
			}
			handle = null;
			return target;
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x0005DDB7 File Offset: 0x0005BFB7
		[NullableContext(2)]
		protected IntPtr EHManagedToNative(IntPtr target, out IDisposable handle)
		{
			if (this.NativeExceptionHelper != null)
			{
				return this.NativeExceptionHelper.CreateManagedToNativeHelper(target, out handle);
			}
			handle = null;
			return target;
		}

		// Token: 0x040011C2 RID: 4546
		private IntPtr? lazyJitObject;

		// Token: 0x040011C3 RID: 4547
		[Nullable(2)]
		private INativeExceptionHelper lazyNativeExceptionHelper;
	}
}
