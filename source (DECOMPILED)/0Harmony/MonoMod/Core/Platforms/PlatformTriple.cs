using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Core.Platforms.Architectures;
using MonoMod.Core.Platforms.Runtimes;
using MonoMod.Core.Platforms.Systems;
using MonoMod.Core.Utils;
using MonoMod.Logs;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004E7 RID: 1255
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PlatformTriple
	{
		// Token: 0x06001B99 RID: 7065 RVA: 0x000581D4 File Offset: 0x000563D4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static IRuntime CreateCurrentRuntime(ISystem system, IArchitecture arch)
		{
			Helpers.ThrowIfArgumentNull<ISystem>(system, "system");
			Helpers.ThrowIfArgumentNull<IArchitecture>(arch, "arch");
			RuntimeKind runtime = PlatformDetection.Runtime;
			IRuntime runtime2;
			switch (runtime)
			{
			case RuntimeKind.Framework:
				runtime2 = FxBaseRuntime.CreateForVersion(PlatformDetection.RuntimeVersion, system);
				break;
			case RuntimeKind.CoreCLR:
				runtime2 = CoreBaseRuntime.CreateForVersion(PlatformDetection.RuntimeVersion, system, arch);
				break;
			case RuntimeKind.Mono:
				runtime2 = new MonoRuntime(system);
				break;
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Runtime kind ");
				defaultInterpolatedStringHandler.AppendFormatted<RuntimeKind>(runtime);
				defaultInterpolatedStringHandler.AppendLiteral(" not supported");
				throw new PlatformNotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			}
			return runtime2;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00058274 File Offset: 0x00056474
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static IArchitecture CreateCurrentArchitecture(ISystem system)
		{
			Helpers.ThrowIfArgumentNull<ISystem>(system, "system");
			ArchitectureKind architecture = PlatformDetection.Architecture;
			IArchitecture architecture2;
			switch (architecture)
			{
			case ArchitectureKind.x86:
				architecture2 = new x86Arch(system);
				break;
			case ArchitectureKind.x86_64:
				architecture2 = new x86_64Arch(system);
				break;
			case ArchitectureKind.Arm:
				throw new NotImplementedException();
			case ArchitectureKind.Arm64:
				throw new NotImplementedException();
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Architecture kind ");
				defaultInterpolatedStringHandler.AppendFormatted<ArchitectureKind>(architecture);
				defaultInterpolatedStringHandler.AppendLiteral(" not supported");
				throw new PlatformNotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			}
			return architecture2;
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x00058304 File Offset: 0x00056504
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static ISystem CreateCurrentSystem()
		{
			OSKind os = PlatformDetection.OS;
			if (os <= OSKind.BSD)
			{
				switch (os)
				{
				case OSKind.Posix:
					throw new NotImplementedException();
				case OSKind.Windows:
					break;
				case (OSKind)3:
				case (OSKind)4:
					goto IL_0074;
				case OSKind.OSX:
					return new MacOSSystem();
				default:
					if (os == OSKind.Linux)
					{
						return new LinuxSystem();
					}
					if (os != OSKind.BSD)
					{
						goto IL_0074;
					}
					throw new NotImplementedException();
				}
			}
			else if (os != OSKind.Wine)
			{
				if (os == OSKind.IOS)
				{
					throw new NotImplementedException();
				}
				if (os != OSKind.Android)
				{
					goto IL_0074;
				}
				throw new NotImplementedException();
			}
			return new WindowsSystem();
			IL_0074:
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler.AppendLiteral("OS kind ");
			defaultInterpolatedStringHandler.AppendFormatted<OSKind>(os);
			defaultInterpolatedStringHandler.AppendLiteral(" not supported");
			throw new PlatformNotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x000583BD File Offset: 0x000565BD
		public IArchitecture Architecture { get; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x000583C5 File Offset: 0x000565C5
		public ISystem System { get; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x000583CD File Offset: 0x000565CD
		public IRuntime Runtime { get; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x000583D5 File Offset: 0x000565D5
		public static PlatformTriple Current
		{
			get
			{
				return Helpers.GetOrInitWithLock<PlatformTriple>(ref PlatformTriple.lazyCurrent, PlatformTriple.lazyCurrentLock, PlatformTriple.createCurrentFunc);
			}
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000583EC File Offset: 0x000565EC
		private static PlatformTriple CreateCurrent()
		{
			ISystem system = PlatformTriple.CreateCurrentSystem();
			IArchitecture architecture = PlatformTriple.CreateCurrentArchitecture(system);
			IRuntime runtime = PlatformTriple.CreateCurrentRuntime(system, architecture);
			return new PlatformTriple(architecture, system, runtime);
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x00058418 File Offset: 0x00056618
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static void SetPlatformTriple(PlatformTriple triple)
		{
			Helpers.ThrowIfArgumentNull<PlatformTriple>(triple, "triple");
			if (PlatformTriple.lazyCurrent == null)
			{
				PlatformTriple.ThrowTripleAlreadyExists();
			}
			object obj = PlatformTriple.lazyCurrentLock;
			lock (obj)
			{
				if (PlatformTriple.lazyCurrent == null)
				{
					PlatformTriple.ThrowTripleAlreadyExists();
				}
				PlatformTriple.lazyCurrent = triple;
			}
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x0005847C File Offset: 0x0005667C
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void ThrowTripleAlreadyExists()
		{
			throw new InvalidOperationException("The platform triple has already been initialized; cannot set a new one");
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x00058488 File Offset: 0x00056688
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public PlatformTriple(IArchitecture architecture, ISystem system, IRuntime runtime)
		{
			Helpers.ThrowIfArgumentNull<IArchitecture>(architecture, "architecture");
			Helpers.ThrowIfArgumentNull<ISystem>(system, "system");
			Helpers.ThrowIfArgumentNull<IRuntime>(runtime, "runtime");
			this.Architecture = architecture;
			this.System = system;
			this.Runtime = runtime;
			this.SupportedFeatures = new FeatureFlags(this.Architecture.Features, this.System.Features, this.Runtime.Features);
			this.InitIfNeeded(this.Architecture);
			this.InitIfNeeded(this.System);
			this.InitIfNeeded(this.Runtime);
			this.Abi = this.Runtime.Abi;
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x00058540 File Offset: 0x00056740
		private void InitIfNeeded(object obj)
		{
			IInitialize<ISystem> initialize = obj as IInitialize<ISystem>;
			if (initialize != null)
			{
				initialize.Initialize(this.System);
			}
			IInitialize<IArchitecture> initialize2 = obj as IInitialize<IArchitecture>;
			if (initialize2 != null)
			{
				initialize2.Initialize(this.Architecture);
			}
			IInitialize<IRuntime> initialize3 = obj as IInitialize<IRuntime>;
			if (initialize3 != null)
			{
				initialize3.Initialize(this.Runtime);
			}
			IInitialize<PlatformTriple> initialize4 = obj as IInitialize<PlatformTriple>;
			if (initialize4 != null)
			{
				initialize4.Initialize(this);
			}
			IInitialize initialize5 = obj as IInitialize;
			if (initialize5 == null)
			{
				return;
			}
			initialize5.Initialize();
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x000585B4 File Offset: 0x000567B4
		[TupleElementNames(new string[] { "Arch", "OS", "Runtime" })]
		[Nullable(0)]
		public ValueTuple<ArchitectureKind, OSKind, RuntimeKind> HostTriple
		{
			[NullableContext(0)]
			[return: TupleElementNames(new string[] { "Arch", "OS", "Runtime" })]
			get
			{
				return new ValueTuple<ArchitectureKind, OSKind, RuntimeKind>(this.Architecture.Target, this.System.Target, this.Runtime.Target);
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x000585DC File Offset: 0x000567DC
		public FeatureFlags SupportedFeatures { get; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x000585E4 File Offset: 0x000567E4
		public Abi Abi { get; }

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000585EC File Offset: 0x000567EC
		public void Compile(MethodBase method)
		{
			Helpers.ThrowIfArgumentNull<MethodBase>(method, "method");
			if (method.IsGenericMethodDefinition)
			{
				throw new ArgumentException("Cannot prepare generic method definition", "method");
			}
			method = this.GetIdentifiable(method);
			if (this.SupportedFeatures.Has(RuntimeFeature.RequiresCustomMethodCompile))
			{
				this.Runtime.Compile(method);
				return;
			}
			RuntimeMethodHandle methodHandle = this.Runtime.GetMethodHandle(method);
			if (method.IsGenericMethod)
			{
				Type[] genericArguments = method.GetGenericArguments();
				RuntimeTypeHandle[] array = new RuntimeTypeHandle[genericArguments.Length];
				for (int i = 0; i < genericArguments.Length; i++)
				{
					array[i] = genericArguments[i].TypeHandle;
				}
				RuntimeHelpers.PrepareMethod(methodHandle, array);
				return;
			}
			RuntimeHelpers.PrepareMethod(methodHandle);
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000586A0 File Offset: 0x000568A0
		public MethodBase GetIdentifiable(MethodBase method)
		{
			Helpers.ThrowIfArgumentNull<MethodBase>(method, "method");
			if (this.SupportedFeatures.Has(RuntimeFeature.RequiresMethodIdentification))
			{
				method = this.Runtime.GetIdentifiable(method);
			}
			if (method.ReflectedType != method.DeclaringType)
			{
				ParameterInfo[] parameters = method.GetParameters();
				Type[] array = new Type[parameters.Length];
				for (int i = 0; i < parameters.Length; i++)
				{
					array[i] = parameters[i].ParameterType;
				}
				if (method.DeclaringType == null)
				{
					MethodInfo method2 = method.Module.GetMethod(method.Name, (BindingFlags)(-1), null, method.CallingConvention, array, null);
					bool flag = method2 != null;
					bool flag2 = flag;
					bool flag3;
					AssertionInterpolatedStringHandler assertionInterpolatedStringHandler = new AssertionInterpolatedStringHandler(16, 2, flag, out flag3);
					if (flag3)
					{
						assertionInterpolatedStringHandler.AppendLiteral("orig: ");
						assertionInterpolatedStringHandler.AppendFormatted<MethodBase>(method);
						assertionInterpolatedStringHandler.AppendLiteral(", module: ");
						assertionInterpolatedStringHandler.AppendFormatted<Module>(method.Module);
					}
					Helpers.Assert(flag2, ref assertionInterpolatedStringHandler, "got is not null");
					method = method2;
				}
				else if (method.IsConstructor)
				{
					ConstructorInfo constructor = method.DeclaringType.GetConstructor((BindingFlags)(-1), null, method.CallingConvention, array, null);
					bool flag3 = constructor != null;
					bool flag4 = flag3;
					bool flag;
					AssertionInterpolatedStringHandler assertionInterpolatedStringHandler = new AssertionInterpolatedStringHandler(6, 1, flag3, out flag);
					if (flag)
					{
						assertionInterpolatedStringHandler.AppendLiteral("orig: ");
						assertionInterpolatedStringHandler.AppendFormatted<MethodBase>(method);
					}
					Helpers.Assert(flag4, ref assertionInterpolatedStringHandler, "got is not null");
					method = constructor;
				}
				else
				{
					MethodInfo method3 = method.DeclaringType.GetMethod(method.Name, (BindingFlags)(-1), null, method.CallingConvention, array, null);
					bool flag = method3 != null;
					bool flag5 = flag;
					bool flag3;
					AssertionInterpolatedStringHandler assertionInterpolatedStringHandler = new AssertionInterpolatedStringHandler(6, 1, flag, out flag3);
					if (flag3)
					{
						assertionInterpolatedStringHandler.AppendLiteral("orig: ");
						assertionInterpolatedStringHandler.AppendFormatted<MethodBase>(method);
					}
					Helpers.Assert(flag5, ref assertionInterpolatedStringHandler, "got is not null");
					method = method3;
				}
			}
			return method;
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00058848 File Offset: 0x00056A48
		[return: Nullable(2)]
		public IDisposable PinMethodIfNeeded(MethodBase method)
		{
			if (this.SupportedFeatures.Has(RuntimeFeature.RequiresMethodPinning))
			{
				return this.Runtime.PinMethodIfNeeded(method);
			}
			return null;
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00058878 File Offset: 0x00056A78
		public bool TryDisableInlining(MethodBase method)
		{
			if (this.SupportedFeatures.Has(RuntimeFeature.DisableInlining))
			{
				this.Runtime.DisableInlining(method);
				return true;
			}
			return false;
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x000588A8 File Offset: 0x00056AA8
		public unsafe SimpleNativeDetour CreateSimpleDetour(IntPtr from, IntPtr to, int detourMaxSize = -1, IntPtr fromRw = default(IntPtr))
		{
			if (fromRw == (IntPtr)0)
			{
				fromRw = from;
			}
			bool flag = from != to;
			bool flag2 = flag;
			bool flag3;
			AssertionInterpolatedStringHandler assertionInterpolatedStringHandler = new AssertionInterpolatedStringHandler(48, 2, flag, out flag3);
			if (flag3)
			{
				assertionInterpolatedStringHandler.AppendLiteral("Cannot detour a method to itself! (from: ");
				assertionInterpolatedStringHandler.AppendFormatted<IntPtr>(from);
				assertionInterpolatedStringHandler.AppendLiteral(", to: ");
				assertionInterpolatedStringHandler.AppendFormatted<IntPtr>(to);
				assertionInterpolatedStringHandler.AppendLiteral(")");
			}
			Helpers.Assert(flag2, ref assertionInterpolatedStringHandler, "from != to");
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(31, 2, out flag3);
			if (flag3)
			{
				debugLogTraceStringHandler.AppendLiteral("Creating simple detour 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(from, "x16");
				debugLogTraceStringHandler.AppendLiteral(" => 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(to, "x16");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			NativeDetourInfo nativeDetourInfo = this.Architecture.ComputeDetourInfo(from, to, detourMaxSize);
			int size = nativeDetourInfo.Size;
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)size], size);
			IDisposable disposable;
			this.Architecture.GetDetourBytes(nativeDetourInfo, span, out disposable);
			byte[] array = new byte[nativeDetourInfo.Size];
			this.System.PatchData(PatchTargetKind.Executable, fromRw, span, array);
			return new SimpleNativeDetour(this, nativeDetourInfo, array, disposable);
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000589D4 File Offset: 0x00056BD4
		public unsafe PlatformTriple.NativeDetour CreateNativeDetour(IntPtr from, IntPtr to, int detourMaxSize = -1, IntPtr fromRw = default(IntPtr))
		{
			if (fromRw == (IntPtr)0)
			{
				fromRw = from;
			}
			bool flag = from != to;
			bool flag2 = flag;
			bool flag3;
			AssertionInterpolatedStringHandler assertionInterpolatedStringHandler = new AssertionInterpolatedStringHandler(48, 2, flag, out flag3);
			if (flag3)
			{
				assertionInterpolatedStringHandler.AppendLiteral("Cannot detour a method to itself! (from: ");
				assertionInterpolatedStringHandler.AppendFormatted<IntPtr>(from);
				assertionInterpolatedStringHandler.AppendLiteral(", to: ");
				assertionInterpolatedStringHandler.AppendFormatted<IntPtr>(to);
				assertionInterpolatedStringHandler.AppendLiteral(")");
			}
			Helpers.Assert(flag2, ref assertionInterpolatedStringHandler, "from != to");
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(31, 2, out flag3);
			if (flag3)
			{
				debugLogTraceStringHandler.AppendLiteral("Creating simple detour 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(from, "x16");
				debugLogTraceStringHandler.AppendLiteral(" => 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(to, "x16");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			NativeDetourInfo nativeDetourInfo = this.Architecture.ComputeDetourInfo(from, to, detourMaxSize);
			int size = nativeDetourInfo.Size;
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)size], size);
			IDisposable disposable;
			int detourBytes = this.Architecture.GetDetourBytes(nativeDetourInfo, span, out disposable);
			IntPtr intPtr = IntPtr.Zero;
			IDisposable disposable2 = null;
			if (this.SupportedFeatures.Has(ArchitectureFeature.CreateAltEntryPoint))
			{
				intPtr = this.Architecture.AltEntryFactory.CreateAlternateEntrypoint(from, detourBytes, out disposable2);
			}
			else
			{
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(67, 2, out flag3);
				if (flag3)
				{
					debugLogWarningStringHandler.AppendLiteral("Cannot create alternate entry point for native detour (from: ");
					debugLogWarningStringHandler.AppendFormatted<IntPtr>(from, "x16");
					debugLogWarningStringHandler.AppendLiteral(", to: ");
					debugLogWarningStringHandler.AppendFormatted<IntPtr>(to, "x16");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
			}
			byte[] array = new byte[nativeDetourInfo.Size];
			this.System.PatchData(PatchTargetKind.Executable, fromRw, span, array);
			return new PlatformTriple.NativeDetour(new SimpleNativeDetour(this, nativeDetourInfo, array, disposable), intPtr, disposable2);
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x00058B88 File Offset: 0x00056D88
		public IntPtr GetNativeMethodBody(MethodBase method)
		{
			if (this.SupportedFeatures.Has(RuntimeFeature.RequiresBodyThunkWalking))
			{
				return this.GetNativeMethodBodyWalk(method, true);
			}
			return this.GetNativeMethodBodyDirect(method);
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x00058BBC File Offset: 0x00056DBC
		private IntPtr GetNativeMethodBodyWalk(MethodBase method, bool reloadPtr)
		{
			bool flag = false;
			bool flag2 = false;
			int num = 0;
			BytePatternCollection knownMethodThunks = this.Architecture.KnownMethodThunks;
			bool flag3;
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(32, 1, out flag3);
			if (flag3)
			{
				debugLogTraceStringHandler.AppendLiteral("Performing method body walk for ");
				debugLogTraceStringHandler.AppendFormatted<MethodBase>(method);
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			IntPtr intPtr = (IntPtr)(-1);
			IntPtr intPtr2;
			for (;;)
			{
				IL_0041:
				intPtr2 = this.Runtime.GetMethodEntryPoint(method);
				debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(25, 1, out flag3);
				if (flag3)
				{
					debugLogTraceStringHandler.AppendLiteral("Starting entry point = 0x");
					debugLogTraceStringHandler.AppendFormatted<IntPtr>(intPtr2, "x16");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
				while (num++ <= 20)
				{
					if (!flag2 && intPtr == intPtr2)
					{
						return intPtr2;
					}
					intPtr = intPtr2;
					IntPtr sizeOfReadableMemory = this.System.GetSizeOfReadableMemory(intPtr2, (IntPtr)knownMethodThunks.MaxMinLength);
					if (sizeOfReadableMemory <= (IntPtr)0)
					{
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(43, 2, out flag3);
						if (flag3)
						{
							debugLogWarningStringHandler.AppendLiteral("Got zero or negative readable length ");
							debugLogWarningStringHandler.AppendFormatted<IntPtr>(sizeOfReadableMemory);
							debugLogWarningStringHandler.AppendLiteral(" at 0x");
							debugLogWarningStringHandler.AppendFormatted<IntPtr>(intPtr2, "x16");
						}
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
					}
					global::System.ReadOnlySpan<byte> readOnlySpan = new global::System.ReadOnlySpan<byte>(intPtr2, Math.Min((int)sizeOfReadableMemory, knownMethodThunks.MaxMinLength));
					ulong num2;
					BytePattern bytePattern;
					int num3;
					int num4;
					if (!knownMethodThunks.TryFindMatch(readOnlySpan, out num2, out bytePattern, out num3, out num4))
					{
						return intPtr2;
					}
					IntPtr intPtr3 = intPtr2;
					flag2 = false;
					AddressMeaning addressMeaning = bytePattern.AddressMeaning;
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(46, 4, out flag3);
					if (flag3)
					{
						debugLogTraceStringHandler.AppendLiteral("Matched thunk with ");
						debugLogTraceStringHandler.AppendFormatted<AddressMeaning>(addressMeaning);
						debugLogTraceStringHandler.AppendLiteral(" at 0x");
						debugLogTraceStringHandler.AppendFormatted<IntPtr>(intPtr2, "x16");
						debugLogTraceStringHandler.AppendLiteral(" (addr: 0x");
						debugLogTraceStringHandler.AppendFormatted<ulong>(num2, "x8");
						debugLogTraceStringHandler.AppendLiteral(", offset: ");
						debugLogTraceStringHandler.AppendFormatted<int>(num3);
						debugLogTraceStringHandler.AppendLiteral(")");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					if (addressMeaning.Kind.IsPrecodeFixup() && !flag)
					{
						IntPtr intPtr4 = addressMeaning.ProcessAddress(intPtr2, num3, num2);
						if (reloadPtr)
						{
							debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(56, 1, out flag3);
							if (flag3)
							{
								debugLogTraceStringHandler.AppendLiteral("Method thunk reset; regenerating (PrecodeFixupThunk: 0x");
								debugLogTraceStringHandler.AppendFormatted<IntPtr>(intPtr4, "X16");
								debugLogTraceStringHandler.AppendLiteral(")");
							}
							<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
							this.Compile(method);
							flag2 = true;
							goto IL_0041;
						}
						intPtr2 = intPtr4;
					}
					else
					{
						intPtr2 = addressMeaning.ProcessAddress(intPtr2, num3, num2);
					}
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(23, 1, out flag3);
					if (flag3)
					{
						debugLogTraceStringHandler.AppendLiteral("Got next entry point 0x");
						debugLogTraceStringHandler.AppendFormatted<IntPtr>(intPtr2, "x16");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					bool flag4;
					intPtr2 = this.NotThePreStub(intPtr3, intPtr2, out flag4);
					if (flag4 && reloadPtr)
					{
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace("Matched ThePreStub");
						this.Compile(method);
						goto IL_0041;
					}
				}
				break;
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(70, 4, out flag3);
			if (flag3)
			{
				debugLogErrorStringHandler.AppendLiteral("Could not get entry point for ");
				debugLogErrorStringHandler.AppendFormatted<MethodBase>(method);
				debugLogErrorStringHandler.AppendLiteral("! (tried ");
				debugLogErrorStringHandler.AppendFormatted<int>(num);
				debugLogErrorStringHandler.AppendLiteral(" times) entry: 0x");
				debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr2, "x16");
				debugLogErrorStringHandler.AppendLiteral(" prevEntry: 0x");
				debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr, "x16");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
			FormatInterpolatedStringHandler formatInterpolatedStringHandler = new FormatInterpolatedStringHandler(47, 1);
			formatInterpolatedStringHandler.AppendLiteral("Could not get entrypoint for ");
			formatInterpolatedStringHandler.AppendFormatted<MethodBase>(method);
			formatInterpolatedStringHandler.AppendLiteral(" (stuck in a loop)");
			throw new NotSupportedException(DebugFormatter.Format(ref formatInterpolatedStringHandler));
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x00058F10 File Offset: 0x00057110
		private IntPtr GetNativeMethodBodyDirect(MethodBase method)
		{
			return this.Runtime.GetMethodEntryPoint(method);
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00058F20 File Offset: 0x00057120
		private IntPtr NotThePreStub(IntPtr ptrGot, IntPtr ptrParsed, out bool wasPreStub)
		{
			if (this.ThePreStub == IntPtr.Zero)
			{
				this.ThePreStub = (IntPtr)(-2);
				Type type = typeof(HttpWebRequest).Assembly.GetType("System.Net.Connection");
				IntPtr intPtr;
				if (type == null)
				{
					intPtr = (IntPtr)(-1);
				}
				else
				{
					intPtr = (from m in type.GetMethods()
						group m by this.GetNativeMethodBodyWalk(m, false)).First<IGrouping<IntPtr, MethodInfo>>((IGrouping<IntPtr, MethodInfo> g) => g.Count<MethodInfo>() > 1).Key;
				}
				IntPtr intPtr2 = intPtr;
				this.ThePreStub = intPtr2;
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(14, 1, out flag);
				if (flag)
				{
					debugLogTraceStringHandler.AppendLiteral("ThePreStub: 0x");
					debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.ThePreStub, "X16");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			}
			wasPreStub = ptrParsed == this.ThePreStub;
			if (!wasPreStub)
			{
				return ptrParsed;
			}
			return ptrGot;
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x00059000 File Offset: 0x00057200
		public unsafe MethodBase GetRealDetourTarget(MethodBase from, MethodBase to)
		{
			Helpers.ThrowIfArgumentNull<MethodBase>(from, "from");
			Helpers.ThrowIfArgumentNull<MethodBase>(to, "to");
			to = this.GetIdentifiable(to);
			MethodInfo methodInfo = from as MethodInfo;
			if (methodInfo != null)
			{
				MethodInfo methodInfo2 = to as MethodInfo;
				if (methodInfo2 != null)
				{
					Type returnType = methodInfo.ReturnType;
					bool flag = this.Abi.Classify(returnType, true) == TypeClassification.ByReference;
					bool flag2 = !methodInfo.IsStatic;
					bool flag3 = flag2 && methodInfo2.IsStatic && flag;
					bool flag4 = PlatformTriple.HasGenericContext(this.Abi) && this.Runtime.RequiresGenericContext(methodInfo);
					if (!flag3 && !flag4)
					{
						return to;
					}
					Type type = (flag ? returnType.MakeByRefType() : returnType);
					Type type2 = ((flag && !this.Abi.ReturnsReturnBuffer) ? typeof(void) : type);
					int num = -1;
					int num2 = -1;
					int num3 = -1;
					ParameterInfo[] parameters = from.GetParameters();
					List<Type> list = new List<Type>(parameters.Length + 3);
					global::System.ReadOnlySpan<SpecialArgumentKind> span = this.Abi.ArgumentOrder.Span;
					for (int i = 0; i < span.Length; i++)
					{
						switch (*span[i])
						{
						case 0:
							if (flag2)
							{
								num = list.Count;
								list.Add(from.GetThisParamType());
							}
							break;
						case 1:
							if (flag)
							{
								num2 = list.Count;
								list.Add(type);
							}
							break;
						case 2:
							if (flag4)
							{
								list.Add(typeof(IntPtr));
							}
							break;
						case 3:
							num3 = list.Count;
							list.AddRange(parameters.Select<ParameterInfo, Type>((ParameterInfo p) => p.ParameterType));
							break;
						}
					}
					FormatInterpolatedStringHandler formatInterpolatedStringHandler = new FormatInterpolatedStringHandler(16, 2);
					formatInterpolatedStringHandler.AppendLiteral("Glue:AbiFixup<");
					formatInterpolatedStringHandler.AppendFormatted<MethodBase>(from);
					formatInterpolatedStringHandler.AppendLiteral(",");
					formatInterpolatedStringHandler.AppendFormatted<MethodBase>(to);
					formatInterpolatedStringHandler.AppendLiteral(">");
					MethodBase methodBase;
					using (DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition(DebugFormatter.Format(ref formatInterpolatedStringHandler), type2, list.ToArray()))
					{
						dynamicMethodDefinition.Definition.ImplAttributes |= Mono.Cecil.MethodImplAttributes.NoInlining | Mono.Cecil.MethodImplAttributes.AggressiveOptimization;
						ILProcessor ilprocessor = dynamicMethodDefinition.GetILProcessor();
						if (flag)
						{
							ilprocessor.Emit(OpCodes.Ldarg, num2);
						}
						if (flag2)
						{
							ilprocessor.Emit(OpCodes.Ldarg, num);
						}
						for (int j = 0; j < parameters.Length; j++)
						{
							ilprocessor.Emit(OpCodes.Ldarg, j + num3);
						}
						ilprocessor.Emit(OpCodes.Call, ilprocessor.Body.Method.Module.ImportReference(to));
						if (flag)
						{
							ilprocessor.Emit(OpCodes.Stobj, ilprocessor.Body.Method.Module.ImportReference(returnType));
						}
						if (flag && this.Abi.ReturnsReturnBuffer)
						{
							ilprocessor.Emit(OpCodes.Ldarg, num2);
						}
						ilprocessor.Emit(OpCodes.Ret);
						methodBase = dynamicMethodDefinition.Generate();
					}
					return methodBase;
				}
			}
			return to;
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x0005932C File Offset: 0x0005752C
		private unsafe static bool HasGenericContext(Abi abi)
		{
			global::System.ReadOnlySpan<SpecialArgumentKind> span = abi.ArgumentOrder.Span;
			for (int i = 0; i < span.Length; i++)
			{
				if (*span[i] == 2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400112E RID: 4398
		private static object lazyCurrentLock = new object();

		// Token: 0x0400112F RID: 4399
		[Nullable(2)]
		private static PlatformTriple lazyCurrent;

		// Token: 0x04001130 RID: 4400
		private static readonly Func<PlatformTriple> createCurrentFunc = new Func<PlatformTriple>(PlatformTriple.CreateCurrent);

		// Token: 0x04001133 RID: 4403
		private IntPtr ThePreStub = IntPtr.Zero;

		// Token: 0x020004E8 RID: 1256
		[Nullable(0)]
		public struct NativeDetour : IEquatable<PlatformTriple.NativeDetour>
		{
			// Token: 0x06001BB6 RID: 7094 RVA: 0x00059391 File Offset: 0x00057591
			public NativeDetour(SimpleNativeDetour Simple, IntPtr AltEntry, [Nullable(2)] IDisposable AltHandle)
			{
				this.Simple = Simple;
				this.AltEntry = AltEntry;
				this.AltHandle = AltHandle;
			}

			// Token: 0x17000617 RID: 1559
			// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x000593A8 File Offset: 0x000575A8
			// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x000593B0 File Offset: 0x000575B0
			public SimpleNativeDetour Simple { readonly get; set; }

			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x000593B9 File Offset: 0x000575B9
			// (set) Token: 0x06001BBA RID: 7098 RVA: 0x000593C1 File Offset: 0x000575C1
			public IntPtr AltEntry { readonly get; set; }

			// Token: 0x17000619 RID: 1561
			// (get) Token: 0x06001BBB RID: 7099 RVA: 0x000593CA File Offset: 0x000575CA
			// (set) Token: 0x06001BBC RID: 7100 RVA: 0x000593D2 File Offset: 0x000575D2
			[Nullable(2)]
			public IDisposable AltHandle
			{
				[NullableContext(2)]
				readonly get;
				[NullableContext(2)]
				set;
			}

			// Token: 0x1700061A RID: 1562
			// (get) Token: 0x06001BBD RID: 7101 RVA: 0x000593DB File Offset: 0x000575DB
			public bool HasAltEntry
			{
				get
				{
					return this.AltEntry != IntPtr.Zero;
				}
			}

			// Token: 0x06001BBE RID: 7102 RVA: 0x000593F0 File Offset: 0x000575F0
			[NullableContext(0)]
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("NativeDetour");
				stringBuilder.Append(" { ");
				if (this.PrintMembers(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			// Token: 0x06001BBF RID: 7103 RVA: 0x0005943C File Offset: 0x0005763C
			[NullableContext(0)]
			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				builder.Append("Simple = ");
				builder.Append(this.Simple);
				builder.Append(", AltEntry = ");
				builder.Append(this.AltEntry.ToString());
				builder.Append(", AltHandle = ");
				builder.Append(this.AltHandle);
				builder.Append(", HasAltEntry = ");
				builder.Append(this.HasAltEntry.ToString());
				return true;
			}

			// Token: 0x06001BC0 RID: 7104 RVA: 0x000594CA File Offset: 0x000576CA
			[CompilerGenerated]
			public static bool operator !=(PlatformTriple.NativeDetour left, PlatformTriple.NativeDetour right)
			{
				return !(left == right);
			}

			// Token: 0x06001BC1 RID: 7105 RVA: 0x000594D6 File Offset: 0x000576D6
			[CompilerGenerated]
			public static bool operator ==(PlatformTriple.NativeDetour left, PlatformTriple.NativeDetour right)
			{
				return left.Equals(right);
			}

			// Token: 0x06001BC2 RID: 7106 RVA: 0x000594E0 File Offset: 0x000576E0
			[CompilerGenerated]
			public override readonly int GetHashCode()
			{
				return (EqualityComparer<SimpleNativeDetour>.Default.GetHashCode(this.<Simple>k__BackingField) * -1521134295 + EqualityComparer<IntPtr>.Default.GetHashCode(this.<AltEntry>k__BackingField)) * -1521134295 + EqualityComparer<IDisposable>.Default.GetHashCode(this.<AltHandle>k__BackingField);
			}

			// Token: 0x06001BC3 RID: 7107 RVA: 0x00059520 File Offset: 0x00057720
			[NullableContext(0)]
			[CompilerGenerated]
			public override readonly bool Equals(object obj)
			{
				return obj is PlatformTriple.NativeDetour && this.Equals((PlatformTriple.NativeDetour)obj);
			}

			// Token: 0x06001BC4 RID: 7108 RVA: 0x00059538 File Offset: 0x00057738
			[CompilerGenerated]
			public readonly bool Equals(PlatformTriple.NativeDetour other)
			{
				return EqualityComparer<SimpleNativeDetour>.Default.Equals(this.<Simple>k__BackingField, other.<Simple>k__BackingField) && EqualityComparer<IntPtr>.Default.Equals(this.<AltEntry>k__BackingField, other.<AltEntry>k__BackingField) && EqualityComparer<IDisposable>.Default.Equals(this.<AltHandle>k__BackingField, other.<AltHandle>k__BackingField);
			}

			// Token: 0x06001BC5 RID: 7109 RVA: 0x0005958D File Offset: 0x0005778D
			[CompilerGenerated]
			public readonly void Deconstruct(out SimpleNativeDetour Simple, out IntPtr AltEntry, [Nullable(2)] out IDisposable AltHandle)
			{
				Simple = this.Simple;
				AltEntry = this.AltEntry;
				AltHandle = this.AltHandle;
			}
		}
	}
}
