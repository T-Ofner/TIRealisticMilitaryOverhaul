using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text;

namespace System
{
	// Token: 0x0200022E RID: 558
	[ComVisible(true)]
	[Serializable]
	public struct RuntimeMethodHandle : ISerializable
	{
		// Token: 0x06001A71 RID: 6769 RVA: 0x00063D0A File Offset: 0x00061F0A
		internal RuntimeMethodHandle(IntPtr v)
		{
			this.value = v;
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x00063D14 File Offset: 0x00061F14
		private RuntimeMethodHandle(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MonoMethod monoMethod = (MonoMethod)info.GetValue("MethodObj", typeof(MonoMethod));
			this.value = monoMethod.MethodHandle.Value;
			if (this.value == IntPtr.Zero)
			{
				throw new SerializationException(Locale.GetText("Insufficient state."));
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x00063D80 File Offset: 0x00061F80
		public IntPtr Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x00063D88 File Offset: 0x00061F88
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
			info.AddValue("MethodObj", (MonoMethod)MethodBase.GetMethodFromHandle(this), typeof(MonoMethod));
		}

		// Token: 0x06001A75 RID: 6773
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetFunctionPointer(IntPtr m);

		// Token: 0x06001A76 RID: 6774 RVA: 0x00063DE5 File Offset: 0x00061FE5
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public IntPtr GetFunctionPointer()
		{
			return RuntimeMethodHandle.GetFunctionPointer(this.value);
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x00063DF4 File Offset: 0x00061FF4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && this.value == ((RuntimeMethodHandle)obj).Value;
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x00063E3C File Offset: 0x0006203C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public bool Equals(RuntimeMethodHandle handle)
		{
			return this.value == handle.Value;
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x00063E50 File Offset: 0x00062050
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x00063E5D File Offset: 0x0006205D
		public static bool operator ==(RuntimeMethodHandle left, RuntimeMethodHandle right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x00063E67 File Offset: 0x00062067
		public static bool operator !=(RuntimeMethodHandle left, RuntimeMethodHandle right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x00063E74 File Offset: 0x00062074
		internal static string ConstructInstantiation(RuntimeMethodInfo method, TypeNameFormatFlags format)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Type[] genericArguments = method.GetGenericArguments();
			stringBuilder.Append("[");
			for (int i = 0; i < genericArguments.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(genericArguments[i].Name);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x00063ED9 File Offset: 0x000620D9
		internal bool IsNullHandle()
		{
			return this.value == IntPtr.Zero;
		}

		// Token: 0x04000D20 RID: 3360
		private IntPtr value;
	}
}
