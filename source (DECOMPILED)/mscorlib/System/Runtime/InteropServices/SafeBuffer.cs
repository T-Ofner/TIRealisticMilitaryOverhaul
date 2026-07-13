using System;
using System.Runtime.ConstrainedExecution;
using Microsoft.Win32.SafeHandles;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000926 RID: 2342
	public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid, IDisposable
	{
		// Token: 0x060056E9 RID: 22249 RVA: 0x0012AC05 File Offset: 0x00128E05
		protected SafeBuffer(bool ownsHandle)
			: base(ownsHandle)
		{
		}

		// Token: 0x060056EA RID: 22250 RVA: 0x0012AC0E File Offset: 0x00128E0E
		[CLSCompliant(false)]
		public unsafe void Initialize(ulong numBytes)
		{
			if (numBytes == 0UL)
			{
				throw new ArgumentOutOfRangeException("numBytes");
			}
			this.inited = true;
			this.byte_length = numBytes;
			this.last_byte = (byte*)(void*)this.handle + numBytes;
		}

		// Token: 0x060056EB RID: 22251 RVA: 0x0012AC40 File Offset: 0x00128E40
		[CLSCompliant(false)]
		public void Initialize(uint numElements, uint sizeOfEachElement)
		{
			this.Initialize((ulong)(numElements * sizeOfEachElement));
		}

		// Token: 0x060056EC RID: 22252 RVA: 0x0012AC4C File Offset: 0x00128E4C
		[CLSCompliant(false)]
		public void Initialize<T>(uint numElements) where T : struct
		{
			this.Initialize(numElements, (uint)Marshal.SizeOf(typeof(T)));
		}

		// Token: 0x060056ED RID: 22253 RVA: 0x0012AC64 File Offset: 0x00128E64
		[CLSCompliant(false)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public unsafe void AcquirePointer(ref byte* pointer)
		{
			if (!this.inited)
			{
				throw new InvalidOperationException();
			}
			bool flag = false;
			base.DangerousAddRef(ref flag);
			if (flag)
			{
				pointer = (void*)this.handle;
			}
		}

		// Token: 0x060056EE RID: 22254 RVA: 0x0012AC99 File Offset: 0x00128E99
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public void ReleasePointer()
		{
			if (!this.inited)
			{
				throw new InvalidOperationException();
			}
			base.DangerousRelease();
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x060056EF RID: 22255 RVA: 0x0012ACAF File Offset: 0x00128EAF
		[CLSCompliant(false)]
		public ulong ByteLength
		{
			get
			{
				return this.byte_length;
			}
		}

		// Token: 0x060056F0 RID: 22256 RVA: 0x0012ACB8 File Offset: 0x00128EB8
		[CLSCompliant(false)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public unsafe T Read<T>(ulong byteOffset) where T : struct
		{
			if (!this.inited)
			{
				throw new InvalidOperationException();
			}
			byte* ptr = (byte*)(void*)this.handle + byteOffset;
			if (ptr >= this.last_byte || ptr + Marshal.SizeOf(typeof(T)) != this.last_byte)
			{
				throw new ArgumentException("byteOffset");
			}
			return (T)((object)Marshal.PtrToStructure((IntPtr)((void*)ptr), typeof(T)));
		}

		// Token: 0x060056F1 RID: 22257 RVA: 0x0012AD2C File Offset: 0x00128F2C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[CLSCompliant(false)]
		public unsafe void ReadArray<T>(ulong byteOffset, T[] array, int index, int count) where T : struct
		{
			if (!this.inited)
			{
				throw new InvalidOperationException();
			}
			int num = Marshal.SizeOf(typeof(T)) * count;
			byte* ptr = (byte*)(void*)this.handle + byteOffset;
			if (ptr >= this.last_byte || ptr + num != this.last_byte)
			{
				throw new ArgumentException("byteOffset");
			}
			Marshal.copy_from_unmanaged((IntPtr)((void*)ptr), index, array, count);
		}

		// Token: 0x060056F2 RID: 22258 RVA: 0x0012AD98 File Offset: 0x00128F98
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[CLSCompliant(false)]
		public unsafe void Write<T>(ulong byteOffset, T value) where T : struct
		{
			if (!this.inited)
			{
				throw new InvalidOperationException();
			}
			byte* ptr = (byte*)(void*)this.handle + byteOffset;
			if (ptr >= this.last_byte || ptr + Marshal.SizeOf(typeof(T)) != this.last_byte)
			{
				throw new ArgumentException("byteOffset");
			}
			Marshal.StructureToPtr<T>(value, (IntPtr)((void*)ptr), false);
		}

		// Token: 0x060056F3 RID: 22259 RVA: 0x0012ADFC File Offset: 0x00128FFC
		[CLSCompliant(false)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public unsafe void WriteArray<T>(ulong byteOffset, T[] array, int index, int count) where T : struct
		{
			if (!this.inited)
			{
				throw new InvalidOperationException();
			}
			byte* ptr = (byte*)(void*)this.handle + byteOffset;
			int num = Marshal.SizeOf(typeof(T)) * count;
			if (ptr >= this.last_byte || ptr + num != this.last_byte)
			{
				throw new ArgumentException("would overrite");
			}
			Marshal.copy_to_unmanaged(array, index, (IntPtr)((void*)ptr), count);
		}

		// Token: 0x04002DE7 RID: 11751
		private ulong byte_length;

		// Token: 0x04002DE8 RID: 11752
		private unsafe byte* last_byte;

		// Token: 0x04002DE9 RID: 11753
		private bool inited;
	}
}
