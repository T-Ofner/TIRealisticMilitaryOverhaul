using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x0200022D RID: 557
	[ComVisible(true)]
	[Serializable]
	public struct RuntimeFieldHandle : ISerializable
	{
		// Token: 0x06001A64 RID: 6756 RVA: 0x00063B94 File Offset: 0x00061D94
		internal RuntimeFieldHandle(IntPtr v)
		{
			this.value = v;
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00063BA0 File Offset: 0x00061DA0
		private RuntimeFieldHandle(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MonoField monoField = (MonoField)info.GetValue("FieldObj", typeof(MonoField));
			this.value = monoField.FieldHandle.Value;
			if (this.value == IntPtr.Zero)
			{
				throw new SerializationException(Locale.GetText("Insufficient state."));
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x00063C0C File Offset: 0x00061E0C
		public IntPtr Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00063C14 File Offset: 0x00061E14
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
			info.AddValue("FieldObj", (MonoField)FieldInfo.GetFieldFromHandle(this), typeof(MonoField));
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x00063C74 File Offset: 0x00061E74
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && this.value == ((RuntimeFieldHandle)obj).Value;
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x00063CBC File Offset: 0x00061EBC
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public bool Equals(RuntimeFieldHandle handle)
		{
			return this.value == handle.Value;
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x00063CD0 File Offset: 0x00061ED0
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x00063CDD File Offset: 0x00061EDD
		public static bool operator ==(RuntimeFieldHandle left, RuntimeFieldHandle right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x00063CE7 File Offset: 0x00061EE7
		public static bool operator !=(RuntimeFieldHandle left, RuntimeFieldHandle right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06001A6D RID: 6765
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetValueInternal(FieldInfo fi, object obj, object value);

		// Token: 0x06001A6E RID: 6766 RVA: 0x00063CF4 File Offset: 0x00061EF4
		internal static void SetValue(RtFieldInfo field, object obj, object value, RuntimeType fieldType, FieldAttributes fieldAttr, RuntimeType declaringType, ref bool domainInitialized)
		{
			RuntimeFieldHandle.SetValueInternal(field, obj, value);
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x00063CFE File Offset: 0x00061EFE
		internal unsafe static object GetValueDirect(RtFieldInfo field, RuntimeType fieldType, void* pTypedRef, RuntimeType contextType)
		{
			throw new NotImplementedException("GetValueDirect");
		}

		// Token: 0x06001A70 RID: 6768
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal unsafe static extern void SetValueDirect(RtFieldInfo field, RuntimeType fieldType, void* pTypedRef, object value, RuntimeType contextType);

		// Token: 0x04000D1F RID: 3359
		private IntPtr value;
	}
}
