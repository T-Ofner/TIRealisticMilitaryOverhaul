using System;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200021A RID: 538
	[ComVisible(true)]
	public struct ModuleHandle
	{
		// Token: 0x06001979 RID: 6521 RVA: 0x0005F678 File Offset: 0x0005D878
		internal ModuleHandle(IntPtr v)
		{
			this.value = v;
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x0600197A RID: 6522 RVA: 0x0005F681 File Offset: 0x0005D881
		internal IntPtr Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x0005F689 File Offset: 0x0005D889
		public int MDStreamVersion
		{
			get
			{
				if (this.value == IntPtr.Zero)
				{
					throw new ArgumentNullException(string.Empty, "Invalid handle");
				}
				return Module.GetMDStreamVersion(this.value);
			}
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x0005F6B8 File Offset: 0x0005D8B8
		internal void GetPEKind(out PortableExecutableKinds peKind, out ImageFileMachine machine)
		{
			if (this.value == IntPtr.Zero)
			{
				throw new ArgumentNullException(string.Empty, "Invalid handle");
			}
			Module.GetPEKind(this.value, out peKind, out machine);
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x0005F6E9 File Offset: 0x0005D8E9
		public RuntimeFieldHandle ResolveFieldHandle(int fieldToken)
		{
			return this.ResolveFieldHandle(fieldToken, null, null);
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x0005F6F4 File Offset: 0x0005D8F4
		public RuntimeMethodHandle ResolveMethodHandle(int methodToken)
		{
			return this.ResolveMethodHandle(methodToken, null, null);
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x0005F6FF File Offset: 0x0005D8FF
		public RuntimeTypeHandle ResolveTypeHandle(int typeToken)
		{
			return this.ResolveTypeHandle(typeToken, null, null);
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x0005F70C File Offset: 0x0005D90C
		private IntPtr[] ptrs_from_handles(RuntimeTypeHandle[] handles)
		{
			if (handles == null)
			{
				return null;
			}
			IntPtr[] array = new IntPtr[handles.Length];
			for (int i = 0; i < handles.Length; i++)
			{
				array[i] = handles[i].Value;
			}
			return array;
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x0005F748 File Offset: 0x0005D948
		public RuntimeTypeHandle ResolveTypeHandle(int typeToken, RuntimeTypeHandle[] typeInstantiationContext, RuntimeTypeHandle[] methodInstantiationContext)
		{
			if (this.value == IntPtr.Zero)
			{
				throw new ArgumentNullException(string.Empty, "Invalid handle");
			}
			ResolveTokenError resolveTokenError;
			IntPtr intPtr = Module.ResolveTypeToken(this.value, typeToken, this.ptrs_from_handles(typeInstantiationContext), this.ptrs_from_handles(methodInstantiationContext), out resolveTokenError);
			if (intPtr == IntPtr.Zero)
			{
				throw new TypeLoadException(string.Format("Could not load type '0x{0:x}' from assembly '0x{1:x}'", typeToken, this.value.ToInt64()));
			}
			return new RuntimeTypeHandle(intPtr);
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x0005F7D0 File Offset: 0x0005D9D0
		public RuntimeMethodHandle ResolveMethodHandle(int methodToken, RuntimeTypeHandle[] typeInstantiationContext, RuntimeTypeHandle[] methodInstantiationContext)
		{
			if (this.value == IntPtr.Zero)
			{
				throw new ArgumentNullException(string.Empty, "Invalid handle");
			}
			ResolveTokenError resolveTokenError;
			IntPtr intPtr = Module.ResolveMethodToken(this.value, methodToken, this.ptrs_from_handles(typeInstantiationContext), this.ptrs_from_handles(methodInstantiationContext), out resolveTokenError);
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception(string.Format("Could not load method '0x{0:x}' from assembly '0x{1:x}'", methodToken, this.value.ToInt64()));
			}
			return new RuntimeMethodHandle(intPtr);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x0005F858 File Offset: 0x0005DA58
		public RuntimeFieldHandle ResolveFieldHandle(int fieldToken, RuntimeTypeHandle[] typeInstantiationContext, RuntimeTypeHandle[] methodInstantiationContext)
		{
			if (this.value == IntPtr.Zero)
			{
				throw new ArgumentNullException(string.Empty, "Invalid handle");
			}
			ResolveTokenError resolveTokenError;
			IntPtr intPtr = Module.ResolveFieldToken(this.value, fieldToken, this.ptrs_from_handles(typeInstantiationContext), this.ptrs_from_handles(methodInstantiationContext), out resolveTokenError);
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception(string.Format("Could not load field '0x{0:x}' from assembly '0x{1:x}'", fieldToken, this.value.ToInt64()));
			}
			return new RuntimeFieldHandle(intPtr);
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x0005F8DD File Offset: 0x0005DADD
		public RuntimeFieldHandle GetRuntimeFieldHandleFromMetadataToken(int fieldToken)
		{
			return this.ResolveFieldHandle(fieldToken);
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x0005F8E6 File Offset: 0x0005DAE6
		public RuntimeMethodHandle GetRuntimeMethodHandleFromMetadataToken(int methodToken)
		{
			return this.ResolveMethodHandle(methodToken);
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0005F8EF File Offset: 0x0005DAEF
		public RuntimeTypeHandle GetRuntimeTypeHandleFromMetadataToken(int typeToken)
		{
			return this.ResolveTypeHandle(typeToken);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0005F8F8 File Offset: 0x0005DAF8
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && this.value == ((ModuleHandle)obj).Value;
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x0005F940 File Offset: 0x0005DB40
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public bool Equals(ModuleHandle handle)
		{
			return this.value == handle.Value;
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x0005F954 File Offset: 0x0005DB54
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x0005F961 File Offset: 0x0005DB61
		public static bool operator ==(ModuleHandle left, ModuleHandle right)
		{
			return object.Equals(left, right);
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x0005F974 File Offset: 0x0005DB74
		public static bool operator !=(ModuleHandle left, ModuleHandle right)
		{
			return !object.Equals(left, right);
		}

		// Token: 0x04000CBF RID: 3263
		private IntPtr value;

		// Token: 0x04000CC0 RID: 3264
		public static readonly ModuleHandle EmptyHandle = new ModuleHandle(IntPtr.Zero);
	}
}
