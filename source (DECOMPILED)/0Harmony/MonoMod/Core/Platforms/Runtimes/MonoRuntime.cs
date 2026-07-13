using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000521 RID: 1313
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class MonoRuntime : IRuntime
	{
		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x0005A4BF File Offset: 0x000586BF
		public RuntimeKind Target
		{
			get
			{
				return RuntimeKind.Mono;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x0005ED05 File Offset: 0x0005CF05
		public RuntimeFeature Features
		{
			get
			{
				return RuntimeFeature.PreciseGC | RuntimeFeature.GenericSharing | RuntimeFeature.DisableInlining | RuntimeFeature.RequiresMethodPinning | RuntimeFeature.RequiresMethodIdentification | RuntimeFeature.RequiresCustomMethodCompile;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x0005ED0C File Offset: 0x0005CF0C
		public Abi Abi { get; }

		// Token: 0x06001CF7 RID: 7415 RVA: 0x0005ED14 File Offset: 0x0005CF14
		private static TypeClassification LinuxAmd64Classifier(Type type, bool isReturn)
		{
			if (type.IsEnum)
			{
				type = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).First<FieldInfo>().FieldType;
			}
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.Empty:
				return TypeClassification.InRegister;
			case TypeCode.Object:
			case TypeCode.DBNull:
			case TypeCode.String:
				return TypeClassification.InRegister;
			case TypeCode.Boolean:
			case TypeCode.Char:
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
				return TypeClassification.InRegister;
			case TypeCode.Single:
			case TypeCode.Double:
				return TypeClassification.InRegister;
			}
			if (type.IsPointer)
			{
				return TypeClassification.InRegister;
			}
			if (type.IsByRef)
			{
				return TypeClassification.InRegister;
			}
			if (type == typeof(IntPtr) || type == typeof(UIntPtr))
			{
				return TypeClassification.InRegister;
			}
			if (type == typeof(void))
			{
				return TypeClassification.InRegister;
			}
			Helpers.Assert(type.IsValueType, null, "type.IsValueType");
			return MonoRuntime.ClassifyValueType(type, true);
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x0005EE08 File Offset: 0x0005D008
		private static TypeClassification ClassifyValueType(Type type, bool isReturn)
		{
			int managedSize = type.GetManagedSize();
			bool flag = (!isReturn || managedSize != 8) && (isReturn || managedSize > 16);
			if (managedSize == 0)
			{
				return TypeClassification.InRegister;
			}
			if (!flag)
			{
				int num = ((managedSize > 8) ? 2 : 1);
				int num2 = 1;
				int num3 = 1;
				if (isReturn && num != 1)
				{
					num3 = (num2 = 2);
				}
				if (num2 == 2 || num3 == 2)
				{
					num2 = 2;
				}
				TypeClassification typeClassification;
				if (num2 != 1)
				{
					if (num2 != 2)
					{
						throw new InvalidOperationException();
					}
					typeClassification = TypeClassification.OnStack;
				}
				else
				{
					typeClassification = TypeClassification.InRegister;
				}
				return typeClassification;
			}
			if (!isReturn)
			{
				return TypeClassification.OnStack;
			}
			return TypeClassification.ByReference;
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x0005EE82 File Offset: 0x0005D082
		private static IEnumerable<FieldInfo> NestedValutypeFields(Type type)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.FieldType.IsValueType)
				{
					foreach (FieldInfo fieldInfo2 in MonoRuntime.NestedValutypeFields(fieldInfo.FieldType))
					{
						yield return fieldInfo2;
					}
					IEnumerator<FieldInfo> enumerator = null;
				}
				else
				{
					yield return fieldInfo;
				}
			}
			FieldInfo[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x0005EE94 File Offset: 0x0005D094
		public MonoRuntime(ISystem system)
		{
			this.system = system;
			Abi? defaultAbi = system.DefaultAbi;
			if (defaultAbi != null)
			{
				Abi abi = defaultAbi.GetValueOrDefault();
				OSKind oskind = PlatformDetection.OS.GetKernel();
				bool flag = oskind == OSKind.OSX || oskind == OSKind.Linux;
				if (flag && PlatformDetection.Architecture == ArchitectureKind.x86_64)
				{
					Abi abi2 = abi;
					Classifier classifier;
					if ((classifier = MonoRuntime.<>O.<0>__LinuxAmd64Classifier) == null)
					{
						classifier = (MonoRuntime.<>O.<0>__LinuxAmd64Classifier = new Classifier(MonoRuntime.LinuxAmd64Classifier));
					}
					abi2.Classifier = classifier;
					abi = abi2;
				}
				oskind = PlatformDetection.OS;
				flag = oskind == OSKind.Windows || oskind == OSKind.Wine;
				bool flag2 = flag;
				if (flag2)
				{
					ArchitectureKind architecture = PlatformDetection.Architecture;
					bool flag3 = architecture - ArchitectureKind.x86 <= 1;
					flag2 = flag3;
				}
				if (flag2)
				{
					Abi abi2 = abi;
					abi2.ArgumentOrder = new SpecialArgumentKind[]
					{
						SpecialArgumentKind.ThisPointer,
						SpecialArgumentKind.ReturnBuffer,
						SpecialArgumentKind.UserArguments
					};
					abi = abi2;
				}
				this.Abi = abi;
				return;
			}
			throw new InvalidOperationException("Cannot use Mono system, because the underlying system doesn't provide a default ABI!");
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06001CFB RID: 7419 RVA: 0x0005EF98 File Offset: 0x0005D198
		// (remove) Token: 0x06001CFC RID: 7420 RVA: 0x0005EFD0 File Offset: 0x0005D1D0
		[Nullable(2)]
		[method: NullableContext(2)]
		[field: Nullable(2)]
		public event OnMethodCompiledCallback OnMethodCompiled;

		// Token: 0x06001CFD RID: 7421 RVA: 0x0005F008 File Offset: 0x0005D208
		public unsafe void DisableInlining(MethodBase method)
		{
			ushort* ptr = (long)this.GetMethodHandle(method).Value / 2L + 2L;
			ushort* ptr2 = ptr;
			*ptr2 |= 8;
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x0005F038 File Offset: 0x0005D238
		public RuntimeMethodHandle GetMethodHandle(MethodBase method)
		{
			if (method is DynamicMethod)
			{
				MethodInfo dynamicMethod_CreateDynMethod = MonoRuntime._DynamicMethod_CreateDynMethod;
				if (dynamicMethod_CreateDynMethod != null)
				{
					dynamicMethod_CreateDynMethod.Invoke(method, ArrayEx.Empty<object>());
				}
				if (MonoRuntime._DynamicMethod_mhandle != null)
				{
					return (RuntimeMethodHandle)MonoRuntime._DynamicMethod_mhandle.GetValue(method);
				}
			}
			return method.MethodHandle;
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x0001908C File Offset: 0x0001728C
		public bool RequiresGenericContext(MethodBase method)
		{
			return false;
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x0005F088 File Offset: 0x0005D288
		[return: Nullable(2)]
		public IDisposable PinMethodIfNeeded(MethodBase method)
		{
			method = this.GetIdentifiable(method);
			MonoRuntime.PrivateMethodPin orAdd = this.pinnedMethods.GetOrAdd(method, delegate(MethodBase m)
			{
				MonoRuntime.PrivateMethodPin privateMethodPin = new MonoRuntime.PrivateMethodPin(this);
				privateMethodPin.Pin.Method = m;
				RuntimeMethodHandle runtimeMethodHandle = (privateMethodPin.Pin.Handle = this.GetMethodHandle(m));
				this.pinnedHandles[runtimeMethodHandle] = privateMethodPin;
				this.DisableInlining(method);
				Type declaringType = method.DeclaringType;
				if (declaringType != null)
				{
					bool isGenericType = declaringType.IsGenericType;
				}
				return privateMethodPin;
			});
			Interlocked.Increment(ref orAdd.Pin.Count);
			return new MonoRuntime.PinHandle(orAdd);
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x0005F0F0 File Offset: 0x0005D2F0
		private void UnpinOnce(MonoRuntime.PrivateMethodPin pin)
		{
			if (Interlocked.Decrement(ref pin.Pin.Count) <= 0)
			{
				MonoRuntime.PrivateMethodPin privateMethodPin;
				this.pinnedMethods.TryRemove(pin.Pin.Method, out privateMethodPin);
				this.pinnedHandles.TryRemove(pin.Pin.Handle, out privateMethodPin);
			}
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x0005F144 File Offset: 0x0005D344
		public MethodBase GetIdentifiable(MethodBase method)
		{
			MonoRuntime.PrivateMethodPin privateMethodPin;
			if (!this.pinnedHandles.TryGetValue(this.GetMethodHandle(method), out privateMethodPin))
			{
				return method;
			}
			return privateMethodPin.Pin.Method;
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x0005F174 File Offset: 0x0005D374
		public IntPtr GetMethodEntryPoint(MethodBase method)
		{
			MonoRuntime.PrivateMethodPin privateMethodPin;
			if (this.pinnedMethods.TryGetValue(method, out privateMethodPin))
			{
				return privateMethodPin.Pin.Handle.GetFunctionPointer();
			}
			return this.GetMethodHandle(method).GetFunctionPointer();
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x0005F1B4 File Offset: 0x0005D3B4
		public void Compile(MethodBase method)
		{
			this.GetMethodHandle(method).GetFunctionPointer();
		}

		// Token: 0x040011DD RID: 4573
		private readonly ISystem system;

		// Token: 0x040011DF RID: 4575
		private static readonly MethodInfo _DynamicMethod_CreateDynMethod = typeof(DynamicMethod).GetMethod("CreateDynMethod", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x040011E0 RID: 4576
		private static readonly FieldInfo _DynamicMethod_mhandle = typeof(DynamicMethod).GetField("mhandle", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x040011E1 RID: 4577
		private readonly ConcurrentDictionary<MethodBase, MonoRuntime.PrivateMethodPin> pinnedMethods = new ConcurrentDictionary<MethodBase, MonoRuntime.PrivateMethodPin>();

		// Token: 0x040011E2 RID: 4578
		private readonly ConcurrentDictionary<RuntimeMethodHandle, MonoRuntime.PrivateMethodPin> pinnedHandles = new ConcurrentDictionary<RuntimeMethodHandle, MonoRuntime.PrivateMethodPin>();

		// Token: 0x02000522 RID: 1314
		[Nullable(0)]
		private sealed class PrivateMethodPin
		{
			// Token: 0x06001D06 RID: 7430 RVA: 0x0005F209 File Offset: 0x0005D409
			public PrivateMethodPin(MonoRuntime runtime)
			{
				this.runtime = runtime;
			}

			// Token: 0x06001D07 RID: 7431 RVA: 0x0005F218 File Offset: 0x0005D418
			public void UnpinOnce()
			{
				this.runtime.UnpinOnce(this);
			}

			// Token: 0x040011E3 RID: 4579
			private readonly MonoRuntime runtime;

			// Token: 0x040011E4 RID: 4580
			public MonoRuntime.MethodPinInfo Pin;
		}

		// Token: 0x02000523 RID: 1315
		[NullableContext(0)]
		private sealed class PinHandle : IDisposable
		{
			// Token: 0x06001D08 RID: 7432 RVA: 0x0005F226 File Offset: 0x0005D426
			[NullableContext(1)]
			public PinHandle(MonoRuntime.PrivateMethodPin pin)
			{
				this.pin = pin;
			}

			// Token: 0x06001D09 RID: 7433 RVA: 0x0005F235 File Offset: 0x0005D435
			private void Dispose(bool disposing)
			{
				if (!this.disposedValue)
				{
					this.pin.UnpinOnce();
					this.disposedValue = true;
				}
			}

			// Token: 0x06001D0A RID: 7434 RVA: 0x0005F254 File Offset: 0x0005D454
			~PinHandle()
			{
				this.Dispose(false);
			}

			// Token: 0x06001D0B RID: 7435 RVA: 0x0005F284 File Offset: 0x0005D484
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x040011E5 RID: 4581
			[Nullable(1)]
			private readonly MonoRuntime.PrivateMethodPin pin;

			// Token: 0x040011E6 RID: 4582
			private bool disposedValue;
		}

		// Token: 0x02000524 RID: 1316
		[Nullable(0)]
		private struct MethodPinInfo
		{
			// Token: 0x06001D0C RID: 7436 RVA: 0x0005F294 File Offset: 0x0005D494
			public override string ToString()
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
				defaultInterpolatedStringHandler.AppendLiteral("(MethodPinInfo: ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(this.Count);
				defaultInterpolatedStringHandler.AppendLiteral(", ");
				defaultInterpolatedStringHandler.AppendFormatted<MethodBase>(this.Method);
				defaultInterpolatedStringHandler.AppendLiteral(", 0x");
				defaultInterpolatedStringHandler.AppendFormatted<long>((long)this.Handle.Value, "X");
				defaultInterpolatedStringHandler.AppendLiteral(")");
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}

			// Token: 0x040011E7 RID: 4583
			public int Count;

			// Token: 0x040011E8 RID: 4584
			public MethodBase Method;

			// Token: 0x040011E9 RID: 4585
			public RuntimeMethodHandle Handle;
		}

		// Token: 0x02000525 RID: 1317
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040011EA RID: 4586
			[Nullable(0)]
			public static Classifier <0>__LinuxAmd64Classifier;
		}
	}
}
