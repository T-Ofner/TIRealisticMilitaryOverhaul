using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.IO
{
	// Token: 0x020003C4 RID: 964
	public class UnmanagedMemoryAccessor : IDisposable
	{
		// Token: 0x06002D17 RID: 11543 RVA: 0x000A0CEE File Offset: 0x0009EEEE
		protected UnmanagedMemoryAccessor()
		{
			this._isOpen = false;
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x000A0CFD File Offset: 0x0009EEFD
		[SecuritySafeCritical]
		public UnmanagedMemoryAccessor(SafeBuffer buffer, long offset, long capacity)
		{
			this.Initialize(buffer, offset, capacity, FileAccess.Read);
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x000A0D0F File Offset: 0x0009EF0F
		[SecuritySafeCritical]
		public UnmanagedMemoryAccessor(SafeBuffer buffer, long offset, long capacity, FileAccess access)
		{
			this.Initialize(buffer, offset, capacity, access);
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x000A0D24 File Offset: 0x0009EF24
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected unsafe void Initialize(SafeBuffer buffer, long offset, long capacity, FileAccess access)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0L)
			{
				throw new ArgumentOutOfRangeException("offset", Environment.GetResourceString("Non-negative number required."));
			}
			if (capacity < 0L)
			{
				throw new ArgumentOutOfRangeException("capacity", Environment.GetResourceString("Non-negative number required."));
			}
			if (buffer.ByteLength < (ulong)(offset + capacity))
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and capacity were greater than the size of the view."));
			}
			if (access < FileAccess.Read || access > FileAccess.ReadWrite)
			{
				throw new ArgumentOutOfRangeException("access");
			}
			if (this._isOpen)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The method cannot be called twice on the same instance."));
			}
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				buffer.AcquirePointer(ref ptr);
				if (ptr + offset + capacity < ptr)
				{
					throw new ArgumentException(Environment.GetResourceString("The UnmanagedMemoryAccessor capacity and offset would wrap around the high end of the address space."));
				}
			}
			finally
			{
				if (ptr != null)
				{
					buffer.ReleasePointer();
				}
			}
			this._offset = offset;
			this._buffer = buffer;
			this._capacity = capacity;
			this._access = access;
			this._isOpen = true;
			this._canRead = (this._access & FileAccess.Read) > (FileAccess)0;
			this._canWrite = (this._access & FileAccess.Write) > (FileAccess)0;
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x000A0E4C File Offset: 0x0009F04C
		public long Capacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06002D1C RID: 11548 RVA: 0x000A0E54 File Offset: 0x0009F054
		public bool CanRead
		{
			get
			{
				return this._isOpen && this._canRead;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x000A0E66 File Offset: 0x0009F066
		public bool CanWrite
		{
			get
			{
				return this._isOpen && this._canWrite;
			}
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x000A0E78 File Offset: 0x0009F078
		protected virtual void Dispose(bool disposing)
		{
			this._isOpen = false;
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x000A0E81 File Offset: 0x0009F081
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06002D20 RID: 11552 RVA: 0x000A0E90 File Offset: 0x0009F090
		protected bool IsOpen
		{
			get
			{
				return this._isOpen;
			}
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x000A0E98 File Offset: 0x0009F098
		public bool ReadBoolean(long position)
		{
			int num = 1;
			this.EnsureSafeToRead(position, num);
			return this.InternalReadByte(position) > 0;
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000A0EBC File Offset: 0x0009F0BC
		public byte ReadByte(long position)
		{
			int num = 1;
			this.EnsureSafeToRead(position, num);
			return this.InternalReadByte(position);
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x000A0EDC File Offset: 0x0009F0DC
		[SecuritySafeCritical]
		public unsafe char ReadChar(long position)
		{
			int num = 2;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			char c;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				c = (char)(*(ushort*)ptr);
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return c;
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000A0F3C File Offset: 0x0009F13C
		[SecuritySafeCritical]
		public unsafe short ReadInt16(long position)
		{
			int num = 2;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			short num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = *(short*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x000A0F9C File Offset: 0x0009F19C
		[SecuritySafeCritical]
		public unsafe int ReadInt32(long position)
		{
			int num = 4;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			int num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = *(int*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x000A0FFC File Offset: 0x0009F1FC
		[SecuritySafeCritical]
		public unsafe long ReadInt64(long position)
		{
			int num = 8;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			long num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = *(long*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000A105C File Offset: 0x0009F25C
		[SecuritySafeCritical]
		public decimal ReadDecimal(long position)
		{
			int num = 16;
			this.EnsureSafeToRead(position, num);
			int[] array = new int[4];
			this.ReadArray<int>(position, array, 0, array.Length);
			return new decimal(array);
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000A1090 File Offset: 0x0009F290
		[SecuritySafeCritical]
		public unsafe float ReadSingle(long position)
		{
			int num = 4;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			float num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = *(float*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x000A10F0 File Offset: 0x0009F2F0
		[SecuritySafeCritical]
		public unsafe double ReadDouble(long position)
		{
			int num = 8;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			double num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = *(double*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x000A1150 File Offset: 0x0009F350
		[SecuritySafeCritical]
		[CLSCompliant(false)]
		public unsafe sbyte ReadSByte(long position)
		{
			int num = 1;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			sbyte b;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				b = *(sbyte*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return b;
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000A11B0 File Offset: 0x0009F3B0
		[CLSCompliant(false)]
		[SecuritySafeCritical]
		public unsafe ushort ReadUInt16(long position)
		{
			int num = 2;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			ushort num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = *(ushort*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000A1210 File Offset: 0x0009F410
		[CLSCompliant(false)]
		[SecuritySafeCritical]
		public unsafe uint ReadUInt32(long position)
		{
			int num = 4;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			uint num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = *(uint*)ptr;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000A1270 File Offset: 0x0009F470
		[CLSCompliant(false)]
		[SecuritySafeCritical]
		public unsafe ulong ReadUInt64(long position)
		{
			int num = 8;
			this.EnsureSafeToRead(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			ulong num2;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				num2 = (ulong)(*(long*)ptr);
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return num2;
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000A12D0 File Offset: 0x0009F4D0
		[SecurityCritical]
		public void Read<T>(long position, out T structure) where T : struct
		{
			if (position < 0L)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("Non-negative number required."));
			}
			if (!this._isOpen)
			{
				throw new ObjectDisposedException("UnmanagedMemoryAccessor", Environment.GetResourceString("Cannot access a closed accessor."));
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Environment.GetResourceString("Accessor does not support reading."));
			}
			uint num = Marshal.SizeOfType(typeof(T));
			if (position <= this._capacity - (long)((ulong)num))
			{
				structure = this._buffer.Read<T>((ulong)(this._offset + position));
				return;
			}
			if (position >= this._capacity)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("The position may not be greater or equal to the capacity of the accessor."));
			}
			throw new ArgumentException(Environment.GetResourceString("There are not enough bytes remaining in the accessor to read at this position.", new object[] { typeof(T).FullName }), "position");
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000A13AC File Offset: 0x0009F5AC
		[SecurityCritical]
		public int ReadArray<T>(long position, T[] array, int offset, int count) where T : struct
		{
			if (array == null)
			{
				throw new ArgumentNullException("array", "Buffer cannot be null.");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", Environment.GetResourceString("Non-negative number required."));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("Non-negative number required."));
			}
			if (array.Length - offset < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (!this.CanRead)
			{
				if (!this._isOpen)
				{
					throw new ObjectDisposedException("UnmanagedMemoryAccessor", Environment.GetResourceString("Cannot access a closed accessor."));
				}
				throw new NotSupportedException(Environment.GetResourceString("Accessor does not support reading."));
			}
			else
			{
				if (position < 0L)
				{
					throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("Non-negative number required."));
				}
				uint num = Marshal.AlignedSizeOf<T>();
				if (position >= this._capacity)
				{
					throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("The position may not be greater or equal to the capacity of the accessor."));
				}
				int num2 = count;
				long num3 = this._capacity - position;
				if (num3 < 0L)
				{
					num2 = 0;
				}
				else
				{
					ulong num4 = (ulong)num * (ulong)((long)count);
					if (num3 < (long)num4)
					{
						num2 = (int)(num3 / (long)((ulong)num));
					}
				}
				this._buffer.ReadArray<T>((ulong)(this._offset + position), array, offset, num2);
				return num2;
			}
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000A14C8 File Offset: 0x0009F6C8
		public void Write(long position, bool value)
		{
			int num = 1;
			this.EnsureSafeToWrite(position, num);
			byte b = (value ? 1 : 0);
			this.InternalWrite(position, b);
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000A14F0 File Offset: 0x0009F6F0
		public void Write(long position, byte value)
		{
			int num = 1;
			this.EnsureSafeToWrite(position, num);
			this.InternalWrite(position, value);
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000A1510 File Offset: 0x0009F710
		[SecuritySafeCritical]
		public unsafe void Write(long position, char value)
		{
			int num = 2;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(short*)ptr = (short)value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000A1570 File Offset: 0x0009F770
		[SecuritySafeCritical]
		public unsafe void Write(long position, short value)
		{
			int num = 2;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(short*)ptr = value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000A15D0 File Offset: 0x0009F7D0
		[SecuritySafeCritical]
		public unsafe void Write(long position, int value)
		{
			int num = 4;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(int*)ptr = value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000A1630 File Offset: 0x0009F830
		[SecuritySafeCritical]
		public unsafe void Write(long position, long value)
		{
			int num = 8;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(long*)ptr = value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000A1690 File Offset: 0x0009F890
		[SecuritySafeCritical]
		public void Write(long position, decimal value)
		{
			int num = 16;
			this.EnsureSafeToWrite(position, num);
			byte[] array = new byte[16];
			decimal.GetBytes(value, array);
			int[] array2 = new int[4];
			int num2 = (int)array[12] | ((int)array[13] << 8) | ((int)array[14] << 16) | ((int)array[15] << 24);
			int num3 = (int)array[0] | ((int)array[1] << 8) | ((int)array[2] << 16) | ((int)array[3] << 24);
			int num4 = (int)array[4] | ((int)array[5] << 8) | ((int)array[6] << 16) | ((int)array[7] << 24);
			int num5 = (int)array[8] | ((int)array[9] << 8) | ((int)array[10] << 16) | ((int)array[11] << 24);
			array2[0] = num3;
			array2[1] = num4;
			array2[2] = num5;
			array2[3] = num2;
			this.WriteArray<int>(position, array2, 0, array2.Length);
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000A1748 File Offset: 0x0009F948
		[SecuritySafeCritical]
		public unsafe void Write(long position, float value)
		{
			int num = 4;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(float*)ptr = value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000A17A8 File Offset: 0x0009F9A8
		[SecuritySafeCritical]
		public unsafe void Write(long position, double value)
		{
			int num = 8;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(double*)ptr = value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000A1808 File Offset: 0x0009FA08
		[SecuritySafeCritical]
		[CLSCompliant(false)]
		public unsafe void Write(long position, sbyte value)
		{
			int num = 1;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*ptr = (byte)value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000A1868 File Offset: 0x0009FA68
		[SecuritySafeCritical]
		[CLSCompliant(false)]
		public unsafe void Write(long position, ushort value)
		{
			int num = 2;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(short*)ptr = (short)value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000A18C8 File Offset: 0x0009FAC8
		[SecuritySafeCritical]
		[CLSCompliant(false)]
		public unsafe void Write(long position, uint value)
		{
			int num = 4;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(int*)ptr = (int)value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x000A1928 File Offset: 0x0009FB28
		[SecuritySafeCritical]
		[CLSCompliant(false)]
		public unsafe void Write(long position, ulong value)
		{
			int num = 8;
			this.EnsureSafeToWrite(position, num);
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				ptr += this._offset + position;
				*(long*)ptr = (long)value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000A1988 File Offset: 0x0009FB88
		[SecurityCritical]
		public void Write<T>(long position, ref T structure) where T : struct
		{
			if (position < 0L)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("Non-negative number required."));
			}
			if (!this._isOpen)
			{
				throw new ObjectDisposedException("UnmanagedMemoryAccessor", Environment.GetResourceString("Cannot access a closed accessor."));
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("Accessor does not support writing."));
			}
			uint num = Marshal.SizeOfType(typeof(T));
			if (position <= this._capacity - (long)((ulong)num))
			{
				this._buffer.Write<T>((ulong)(this._offset + position), structure);
				return;
			}
			if (position >= this._capacity)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("The position may not be greater or equal to the capacity of the accessor."));
			}
			throw new ArgumentException(Environment.GetResourceString("There are not enough bytes remaining in the accessor to write at this position.", new object[] { typeof(T).FullName }), "position");
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000A1A64 File Offset: 0x0009FC64
		[SecurityCritical]
		public void WriteArray<T>(long position, T[] array, int offset, int count) where T : struct
		{
			if (array == null)
			{
				throw new ArgumentNullException("array", "Buffer cannot be null.");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", Environment.GetResourceString("Non-negative number required."));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("Non-negative number required."));
			}
			if (array.Length - offset < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (position < 0L)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("Non-negative number required."));
			}
			if (position >= this.Capacity)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("The position may not be greater or equal to the capacity of the accessor."));
			}
			if (!this._isOpen)
			{
				throw new ObjectDisposedException("UnmanagedMemoryAccessor", Environment.GetResourceString("Cannot access a closed accessor."));
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("Accessor does not support writing."));
			}
			this._buffer.WriteArray<T>((ulong)(this._offset + position), array, offset, count);
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x000A1B54 File Offset: 0x0009FD54
		[SecuritySafeCritical]
		private unsafe byte InternalReadByte(long position)
		{
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			byte b;
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				b = (ptr + this._offset)[position];
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
			return b;
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x000A1BA8 File Offset: 0x0009FDA8
		[SecuritySafeCritical]
		private unsafe void InternalWrite(long position, byte value)
		{
			byte* ptr = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				this._buffer.AcquirePointer(ref ptr);
				(ptr + this._offset)[position] = value;
			}
			finally
			{
				if (ptr != null)
				{
					this._buffer.ReleasePointer();
				}
			}
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x000A1BFC File Offset: 0x0009FDFC
		private void EnsureSafeToRead(long position, int sizeOfType)
		{
			if (!this._isOpen)
			{
				throw new ObjectDisposedException("UnmanagedMemoryAccessor", Environment.GetResourceString("Cannot access a closed accessor."));
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Environment.GetResourceString("Accessor does not support reading."));
			}
			if (position < 0L)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("Non-negative number required."));
			}
			if (position <= this._capacity - (long)sizeOfType)
			{
				return;
			}
			if (position >= this._capacity)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("The position may not be greater or equal to the capacity of the accessor."));
			}
			throw new ArgumentException(Environment.GetResourceString("There are not enough bytes remaining in the accessor to read at this position."), "position");
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000A1C98 File Offset: 0x0009FE98
		private void EnsureSafeToWrite(long position, int sizeOfType)
		{
			if (!this._isOpen)
			{
				throw new ObjectDisposedException("UnmanagedMemoryAccessor", Environment.GetResourceString("Cannot access a closed accessor."));
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("Accessor does not support writing."));
			}
			if (position < 0L)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("Non-negative number required."));
			}
			if (position <= this._capacity - (long)sizeOfType)
			{
				return;
			}
			if (position >= this._capacity)
			{
				throw new ArgumentOutOfRangeException("position", Environment.GetResourceString("The position may not be greater or equal to the capacity of the accessor."));
			}
			throw new ArgumentException(Environment.GetResourceString("There are not enough bytes remaining in the accessor to write at this position.", new object[] { "Byte" }), "position");
		}

		// Token: 0x04001785 RID: 6021
		[SecurityCritical]
		private SafeBuffer _buffer;

		// Token: 0x04001786 RID: 6022
		private long _offset;

		// Token: 0x04001787 RID: 6023
		private long _capacity;

		// Token: 0x04001788 RID: 6024
		private FileAccess _access;

		// Token: 0x04001789 RID: 6025
		private bool _isOpen;

		// Token: 0x0400178A RID: 6026
		private bool _canRead;

		// Token: 0x0400178B RID: 6027
		private bool _canWrite;
	}
}
