using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x0200022F RID: 559
	[ComVisible(true)]
	[Serializable]
	public struct RuntimeTypeHandle : ISerializable
	{
		// Token: 0x06001A7E RID: 6782 RVA: 0x00063EEB File Offset: 0x000620EB
		internal RuntimeTypeHandle(IntPtr val)
		{
			this.value = val;
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x00063EF4 File Offset: 0x000620F4
		internal RuntimeTypeHandle(RuntimeType type)
		{
			this = new RuntimeTypeHandle(type._impl.value);
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x00063F08 File Offset: 0x00062108
		private RuntimeTypeHandle(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			RuntimeType runtimeType = (RuntimeType)info.GetValue("TypeObj", typeof(RuntimeType));
			this.value = runtimeType.TypeHandle.Value;
			if (this.value == IntPtr.Zero)
			{
				throw new SerializationException(Locale.GetText("Insufficient state."));
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x00063F74 File Offset: 0x00062174
		public IntPtr Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x00063F7C File Offset: 0x0006217C
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (this.value == IntPtr.Zero)
			{
				throw new SerializationException("Object fields may not be properly initialized");
			}
			info.AddValue("TypeObj", Type.GetTypeHandle(this), typeof(RuntimeType));
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x00063FE0 File Offset: 0x000621E0
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && this.value == ((RuntimeTypeHandle)obj).Value;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x00064028 File Offset: 0x00062228
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public bool Equals(RuntimeTypeHandle handle)
		{
			return this.value == handle.Value;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0006403C File Offset: 0x0006223C
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x00064049 File Offset: 0x00062249
		public static bool operator ==(RuntimeTypeHandle left, object right)
		{
			return right != null && right is RuntimeTypeHandle && left.Equals((RuntimeTypeHandle)right);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x00064065 File Offset: 0x00062265
		public static bool operator !=(RuntimeTypeHandle left, object right)
		{
			return right == null || !(right is RuntimeTypeHandle) || !left.Equals((RuntimeTypeHandle)right);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00064084 File Offset: 0x00062284
		public static bool operator ==(object left, RuntimeTypeHandle right)
		{
			return left != null && left is RuntimeTypeHandle && ((RuntimeTypeHandle)left).Equals(right);
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000640B0 File Offset: 0x000622B0
		public static bool operator !=(object left, RuntimeTypeHandle right)
		{
			return left == null || !(left is RuntimeTypeHandle) || !((RuntimeTypeHandle)left).Equals(right);
		}

		// Token: 0x06001A8A RID: 6794
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern TypeAttributes GetAttributes(RuntimeType type);

		// Token: 0x06001A8B RID: 6795 RVA: 0x000640DC File Offset: 0x000622DC
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		public ModuleHandle GetModuleHandle()
		{
			if (this.value == IntPtr.Zero)
			{
				throw new InvalidOperationException("Object fields may not be properly initialized");
			}
			return Type.GetTypeFromHandle(this).Module.ModuleHandle;
		}

		// Token: 0x06001A8C RID: 6796
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetMetadataToken(RuntimeType type);

		// Token: 0x06001A8D RID: 6797 RVA: 0x00064110 File Offset: 0x00062310
		internal static int GetToken(RuntimeType type)
		{
			return RuntimeTypeHandle.GetMetadataToken(type);
		}

		// Token: 0x06001A8E RID: 6798
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Type GetGenericTypeDefinition_impl(RuntimeType type);

		// Token: 0x06001A8F RID: 6799 RVA: 0x00064118 File Offset: 0x00062318
		internal static Type GetGenericTypeDefinition(RuntimeType type)
		{
			return RuntimeTypeHandle.GetGenericTypeDefinition_impl(type);
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x00064120 File Offset: 0x00062320
		internal static bool HasElementType(RuntimeType type)
		{
			return RuntimeTypeHandle.IsArray(type) || RuntimeTypeHandle.IsByRef(type) || RuntimeTypeHandle.IsPointer(type);
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x0006413A File Offset: 0x0006233A
		internal static bool HasProxyAttribute(RuntimeType type)
		{
			throw new NotImplementedException("HasProxyAttribute");
		}

		// Token: 0x06001A92 RID: 6802
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool HasInstantiation(RuntimeType type);

		// Token: 0x06001A93 RID: 6803
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsArray(RuntimeType type);

		// Token: 0x06001A94 RID: 6804
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsByRef(RuntimeType type);

		// Token: 0x06001A95 RID: 6805
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsComObject(RuntimeType type);

		// Token: 0x06001A96 RID: 6806
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsInstanceOfType(RuntimeType type, object o);

		// Token: 0x06001A97 RID: 6807
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsPointer(RuntimeType type);

		// Token: 0x06001A98 RID: 6808
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsPrimitive(RuntimeType type);

		// Token: 0x06001A99 RID: 6809
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool HasReferences(RuntimeType type);

		// Token: 0x06001A9A RID: 6810 RVA: 0x00064146 File Offset: 0x00062346
		internal static bool IsComObject(RuntimeType type, bool isGenericCOM)
		{
			return !isGenericCOM && RuntimeTypeHandle.IsComObject(type);
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00057F1F File Offset: 0x0005611F
		internal static bool IsContextful(RuntimeType type)
		{
			return typeof(ContextBoundObject).IsAssignableFrom(type);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal static bool IsEquivalentTo(RuntimeType rtType1, RuntimeType rtType2)
		{
			return false;
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x00064153 File Offset: 0x00062353
		internal static bool IsSzArray(RuntimeType type)
		{
			return RuntimeTypeHandle.IsArray(type) && type.GetArrayRank() == 1;
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x00064168 File Offset: 0x00062368
		internal static bool IsInterface(RuntimeType type)
		{
			return (type.Attributes & TypeAttributes.ClassSemanticsMask) == TypeAttributes.ClassSemanticsMask;
		}

		// Token: 0x06001A9F RID: 6815
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetArrayRank(RuntimeType type);

		// Token: 0x06001AA0 RID: 6816
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern RuntimeAssembly GetAssembly(RuntimeType type);

		// Token: 0x06001AA1 RID: 6817
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern RuntimeType GetElementType(RuntimeType type);

		// Token: 0x06001AA2 RID: 6818
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern RuntimeModule GetModule(RuntimeType type);

		// Token: 0x06001AA3 RID: 6819
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsGenericVariable(RuntimeType type);

		// Token: 0x06001AA4 RID: 6820
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern RuntimeType GetBaseType(RuntimeType type);

		// Token: 0x06001AA5 RID: 6821 RVA: 0x00064177 File Offset: 0x00062377
		internal static bool CanCastTo(RuntimeType type, RuntimeType target)
		{
			return RuntimeTypeHandle.type_is_assignable_from(target, type);
		}

		// Token: 0x06001AA6 RID: 6822
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool type_is_assignable_from(Type a, Type b);

		// Token: 0x06001AA7 RID: 6823
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsGenericTypeDefinition(RuntimeType type);

		// Token: 0x06001AA8 RID: 6824
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr GetGenericParameterInfo(RuntimeType type);

		// Token: 0x04000D21 RID: 3361
		private IntPtr value;
	}
}
