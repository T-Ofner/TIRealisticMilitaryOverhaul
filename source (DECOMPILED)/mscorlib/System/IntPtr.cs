using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000217 RID: 535
	[ComVisible(true)]
	[Serializable]
	public struct IntPtr : ISerializable
	{
		// Token: 0x06001954 RID: 6484 RVA: 0x0005F3E7 File Offset: 0x0005D5E7
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public IntPtr(int value)
		{
			this.m_value = value;
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x0005F3F1 File Offset: 0x0005D5F1
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public IntPtr(long value)
		{
			this.m_value = value;
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0005F3FB File Offset: 0x0005D5FB
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		[CLSCompliant(false)]
		public unsafe IntPtr(void* value)
		{
			this.m_value = value;
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0005F404 File Offset: 0x0005D604
		private IntPtr(SerializationInfo info, StreamingContext context)
		{
			long @int = info.GetInt64("value");
			this.m_value = @int;
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x0005F425 File Offset: 0x0005D625
		public unsafe static int Size
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return sizeof(void*);
			}
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0005F42D File Offset: 0x0005D62D
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("value", this.ToInt64());
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x0005F44E File Offset: 0x0005D64E
		public override bool Equals(object obj)
		{
			return obj is IntPtr && ((IntPtr)obj).m_value == this.m_value;
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x0005F46D File Offset: 0x0005D66D
		public override int GetHashCode()
		{
			return this.m_value;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0005F46D File Offset: 0x0005D66D
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public int ToInt32()
		{
			return this.m_value;
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0005F476 File Offset: 0x0005D676
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public long ToInt64()
		{
			if (IntPtr.Size == 4)
			{
				return (long)this.m_value;
			}
			return this.m_value;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x0005F490 File Offset: 0x0005D690
		[CLSCompliant(false)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public unsafe void* ToPointer()
		{
			return this.m_value;
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x0005F498 File Offset: 0x0005D698
		public override string ToString()
		{
			return this.ToString(null);
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0005F4A4 File Offset: 0x0005D6A4
		public string ToString(string format)
		{
			if (IntPtr.Size == 4)
			{
				return this.m_value.ToString(format, null);
			}
			return this.m_value.ToString(format, null);
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0005F4DC File Offset: 0x0005D6DC
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static bool operator ==(IntPtr value1, IntPtr value2)
		{
			return value1.m_value == value2.m_value;
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x0005F4EE File Offset: 0x0005D6EE
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static bool operator !=(IntPtr value1, IntPtr value2)
		{
			return value1.m_value != value2.m_value;
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x0005F503 File Offset: 0x0005D703
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public static explicit operator IntPtr(int value)
		{
			return new IntPtr(value);
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x0005F50B File Offset: 0x0005D70B
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public static explicit operator IntPtr(long value)
		{
			return new IntPtr(value);
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x0005F513 File Offset: 0x0005D713
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		[CLSCompliant(false)]
		public unsafe static explicit operator IntPtr(void* value)
		{
			return new IntPtr(value);
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x0005F51B File Offset: 0x0005D71B
		public static explicit operator int(IntPtr value)
		{
			return value.m_value;
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x0005F525 File Offset: 0x0005D725
		public static explicit operator long(IntPtr value)
		{
			return value.ToInt64();
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x0005F52E File Offset: 0x0005D72E
		[CLSCompliant(false)]
		public unsafe static explicit operator void*(IntPtr value)
		{
			return value.m_value;
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0005F537 File Offset: 0x0005D737
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public unsafe static IntPtr Add(IntPtr pointer, int offset)
		{
			return (IntPtr)((void*)((byte*)(void*)pointer + offset));
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0005F546 File Offset: 0x0005D746
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public unsafe static IntPtr Subtract(IntPtr pointer, int offset)
		{
			return (IntPtr)((void*)((byte*)(void*)pointer - offset));
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x0005F537 File Offset: 0x0005D737
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public unsafe static IntPtr operator +(IntPtr pointer, int offset)
		{
			return (IntPtr)((void*)((byte*)(void*)pointer + offset));
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x0005F546 File Offset: 0x0005D746
		[ReliabilityContract(Consistency.MayCorruptInstance, Cer.MayFail)]
		public unsafe static IntPtr operator -(IntPtr pointer, int offset)
		{
			return (IntPtr)((void*)((byte*)(void*)pointer - offset));
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0005F555 File Offset: 0x0005D755
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal bool IsNull()
		{
			return this.m_value == null;
		}

		// Token: 0x04000CBC RID: 3260
		private unsafe void* m_value;

		// Token: 0x04000CBD RID: 3261
		public static readonly IntPtr Zero;
	}
}
