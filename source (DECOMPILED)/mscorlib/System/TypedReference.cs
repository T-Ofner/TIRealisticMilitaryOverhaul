using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace System
{
	// Token: 0x020001DF RID: 479
	[CLSCompliant(false)]
	[ComVisible(true)]
	public struct TypedReference
	{
		// Token: 0x060015F0 RID: 5616 RVA: 0x00058870 File Offset: 0x00056A70
		[CLSCompliant(false)]
		[SecurityCritical]
		public static TypedReference MakeTypedReference(object target, FieldInfo[] flds)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (flds == null)
			{
				throw new ArgumentNullException("flds");
			}
			if (flds.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Array must not be of length zero."));
			}
			IntPtr[] array = new IntPtr[flds.Length];
			RuntimeType runtimeType = (RuntimeType)target.GetType();
			for (int i = 0; i < flds.Length; i++)
			{
				RuntimeFieldInfo runtimeFieldInfo = flds[i] as RuntimeFieldInfo;
				if (runtimeFieldInfo == null)
				{
					throw new ArgumentException(Environment.GetResourceString("FieldInfo must be a runtime FieldInfo object."));
				}
				if (runtimeFieldInfo.IsStatic)
				{
					throw new ArgumentException(Environment.GetResourceString("Field in TypedReferences cannot be static or init only."));
				}
				if (runtimeType != runtimeFieldInfo.GetDeclaringTypeInternal() && !runtimeType.IsSubclassOf(runtimeFieldInfo.GetDeclaringTypeInternal()))
				{
					throw new MissingMemberException(Environment.GetResourceString("FieldInfo does not match the target Type."));
				}
				RuntimeType runtimeType2 = (RuntimeType)runtimeFieldInfo.FieldType;
				if (runtimeType2.IsPrimitive)
				{
					throw new ArgumentException(Environment.GetResourceString("TypedReferences cannot be redefined as primitives."));
				}
				if (i < flds.Length - 1 && !runtimeType2.IsValueType)
				{
					throw new MissingMemberException(Environment.GetResourceString("TypedReference can only be made on nested value Types."));
				}
				array[i] = runtimeFieldInfo.FieldHandle.Value;
				runtimeType = runtimeType2;
			}
			return TypedReference.MakeTypedReferenceInternal(target, flds);
		}

		// Token: 0x060015F1 RID: 5617
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern TypedReference MakeTypedReferenceInternal(object target, FieldInfo[] fields);

		// Token: 0x060015F2 RID: 5618 RVA: 0x0005899F File Offset: 0x00056B9F
		public override int GetHashCode()
		{
			if (this.Type == IntPtr.Zero)
			{
				return 0;
			}
			return __reftype(this).GetHashCode();
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000589C7 File Offset: 0x00056BC7
		public override bool Equals(object o)
		{
			throw new NotSupportedException(Environment.GetResourceString("This feature is not currently implemented."));
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x000589D8 File Offset: 0x00056BD8
		[SecuritySafeCritical]
		public unsafe static object ToObject(TypedReference value)
		{
			return TypedReference.InternalToObject((void*)(&value));
		}

		// Token: 0x060015F5 RID: 5621
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern object InternalToObject(void* value);

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x000589E2 File Offset: 0x00056BE2
		internal bool IsNull
		{
			get
			{
				return this.Value.IsNull() && this.Type.IsNull();
			}
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000589FE File Offset: 0x00056BFE
		public static Type GetTargetType(TypedReference value)
		{
			return __reftype(value);
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00058A08 File Offset: 0x00056C08
		public static RuntimeTypeHandle TargetTypeToken(TypedReference value)
		{
			return __reftype(value).TypeHandle;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x00058A17 File Offset: 0x00056C17
		[SecuritySafeCritical]
		[CLSCompliant(false)]
		public static void SetTypedReference(TypedReference target, object value)
		{
			throw new NotImplementedException("SetTypedReference");
		}

		// Token: 0x04000BB2 RID: 2994
		private RuntimeTypeHandle type;

		// Token: 0x04000BB3 RID: 2995
		private IntPtr Value;

		// Token: 0x04000BB4 RID: 2996
		private IntPtr Type;
	}
}
