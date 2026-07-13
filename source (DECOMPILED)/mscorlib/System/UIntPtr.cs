using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200024D RID: 589
	[CLSCompliant(false)]
	[ComVisible(true)]
	[Serializable]
	public struct UIntPtr : ISerializable
	{
		// Token: 0x06001B7A RID: 7034 RVA: 0x0006816B File Offset: 0x0006636B
		public UIntPtr(ulong value)
		{
			if (value > (ulong)(-1) && UIntPtr.Size < 8)
			{
				throw new OverflowException(Locale.GetText("This isn't a 64bits machine."));
			}
			this._pointer = value;
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00068192 File Offset: 0x00066392
		public UIntPtr(uint value)
		{
			this._pointer = value;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x0006819C File Offset: 0x0006639C
		[CLSCompliant(false)]
		public unsafe UIntPtr(void* value)
		{
			this._pointer = value;
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x000681A8 File Offset: 0x000663A8
		public override bool Equals(object obj)
		{
			if (obj is UIntPtr)
			{
				UIntPtr uintPtr = (UIntPtr)obj;
				return this._pointer == uintPtr._pointer;
			}
			return false;
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x000681D5 File Offset: 0x000663D5
		public override int GetHashCode()
		{
			return this._pointer;
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x000681DE File Offset: 0x000663DE
		public uint ToUInt32()
		{
			return this._pointer;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000681E7 File Offset: 0x000663E7
		public ulong ToUInt64()
		{
			return this._pointer;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x000681F0 File Offset: 0x000663F0
		[CLSCompliant(false)]
		public unsafe void* ToPointer()
		{
			return this._pointer;
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x000681F8 File Offset: 0x000663F8
		public override string ToString()
		{
			if (UIntPtr.Size >= 8)
			{
				return this._pointer.ToString();
			}
			return this._pointer.ToString();
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x0006822C File Offset: 0x0006642C
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("pointer", this._pointer);
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x0006824E File Offset: 0x0006644E
		public static bool operator ==(UIntPtr value1, UIntPtr value2)
		{
			return value1._pointer == value2._pointer;
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00068260 File Offset: 0x00066460
		public static bool operator !=(UIntPtr value1, UIntPtr value2)
		{
			return value1._pointer != value2._pointer;
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x00068275 File Offset: 0x00066475
		public static explicit operator ulong(UIntPtr value)
		{
			return value._pointer;
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x0006827F File Offset: 0x0006647F
		public static explicit operator uint(UIntPtr value)
		{
			return value._pointer;
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00068289 File Offset: 0x00066489
		public static explicit operator UIntPtr(ulong value)
		{
			return new UIntPtr(value);
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x00068291 File Offset: 0x00066491
		[CLSCompliant(false)]
		public unsafe static explicit operator UIntPtr(void* value)
		{
			return new UIntPtr(value);
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x00068299 File Offset: 0x00066499
		[CLSCompliant(false)]
		public unsafe static explicit operator void*(UIntPtr value)
		{
			return value.ToPointer();
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x000682A2 File Offset: 0x000664A2
		public static explicit operator UIntPtr(uint value)
		{
			return new UIntPtr(value);
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x0005F425 File Offset: 0x0005D625
		public unsafe static int Size
		{
			get
			{
				return sizeof(void*);
			}
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x000682AA File Offset: 0x000664AA
		public unsafe static UIntPtr Add(UIntPtr pointer, int offset)
		{
			return (UIntPtr)((void*)((byte*)(void*)pointer + offset));
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000682B9 File Offset: 0x000664B9
		public unsafe static UIntPtr Subtract(UIntPtr pointer, int offset)
		{
			return (UIntPtr)((void*)((byte*)(void*)pointer - offset));
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x000682AA File Offset: 0x000664AA
		public unsafe static UIntPtr operator +(UIntPtr pointer, int offset)
		{
			return (UIntPtr)((void*)((byte*)(void*)pointer + offset));
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000682B9 File Offset: 0x000664B9
		public unsafe static UIntPtr operator -(UIntPtr pointer, int offset)
		{
			return (UIntPtr)((void*)((byte*)(void*)pointer - offset));
		}

		// Token: 0x04000F6B RID: 3947
		public static readonly UIntPtr Zero = new UIntPtr(0U);

		// Token: 0x04000F6C RID: 3948
		private unsafe void* _pointer;
	}
}
