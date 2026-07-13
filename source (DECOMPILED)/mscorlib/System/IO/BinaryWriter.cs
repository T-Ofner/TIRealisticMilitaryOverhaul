using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Text;
using Mono.Security;

namespace System.IO
{
	// Token: 0x02000387 RID: 903
	[ComVisible(true)]
	[Serializable]
	public class BinaryWriter : IDisposable
	{
		// Token: 0x060029EC RID: 10732 RVA: 0x00095153 File Offset: 0x00093353
		protected BinaryWriter()
		{
			this.OutStream = Stream.Null;
			this._buffer = new byte[16];
			this._encoding = new UTF8Encoding(false, true);
			this._encoder = this._encoding.GetEncoder();
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x00095191 File Offset: 0x00093391
		public BinaryWriter(Stream output)
			: this(output, new UTF8Encoding(false, true), false)
		{
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000951A2 File Offset: 0x000933A2
		public BinaryWriter(Stream output, Encoding encoding)
			: this(output, encoding, false)
		{
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x000951B0 File Offset: 0x000933B0
		public BinaryWriter(Stream output, Encoding encoding, bool leaveOpen)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			if (!output.CanWrite)
			{
				throw new ArgumentException(Environment.GetResourceString("Stream was not writable."));
			}
			this.OutStream = output;
			this._buffer = new byte[16];
			this._encoding = encoding;
			this._encoder = this._encoding.GetEncoder();
			this._leaveOpen = leaveOpen;
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x0009522A File Offset: 0x0009342A
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x00095233 File Offset: 0x00093433
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this._leaveOpen)
				{
					this.OutStream.Flush();
					return;
				}
				this.OutStream.Close();
			}
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x0009522A File Offset: 0x0009342A
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060029F3 RID: 10739 RVA: 0x00095257 File Offset: 0x00093457
		public virtual Stream BaseStream
		{
			get
			{
				this.Flush();
				return this.OutStream;
			}
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x00095265 File Offset: 0x00093465
		public virtual void Flush()
		{
			this.OutStream.Flush();
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x00095272 File Offset: 0x00093472
		public virtual long Seek(int offset, SeekOrigin origin)
		{
			return this.OutStream.Seek((long)offset, origin);
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x00095282 File Offset: 0x00093482
		public virtual void Write(bool value)
		{
			this._buffer[0] = (value ? 1 : 0);
			this.OutStream.Write(this._buffer, 0, 1);
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000952A7 File Offset: 0x000934A7
		public virtual void Write(byte value)
		{
			this.OutStream.WriteByte(value);
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000952B5 File Offset: 0x000934B5
		[CLSCompliant(false)]
		public virtual void Write(sbyte value)
		{
			this.OutStream.WriteByte((byte)value);
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x000952C4 File Offset: 0x000934C4
		public virtual void Write(byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.OutStream.Write(buffer, 0, buffer.Length);
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x000952E4 File Offset: 0x000934E4
		public virtual void Write(byte[] buffer, int index, int count)
		{
			this.OutStream.Write(buffer, index, count);
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000952F4 File Offset: 0x000934F4
		[SecuritySafeCritical]
		public unsafe virtual void Write(char ch)
		{
			if (char.IsSurrogate(ch))
			{
				throw new ArgumentException(Environment.GetResourceString("Unicode surrogate characters must be written out as pairs together in the same call, not individually. Consider passing in a character array instead."));
			}
			byte[] array;
			byte* ptr;
			if ((array = this._buffer) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			int bytes = this._encoder.GetBytes(&ch, 1, ptr, this._buffer.Length, true);
			array = null;
			this.OutStream.Write(this._buffer, 0, bytes);
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x00095368 File Offset: 0x00093568
		public virtual void Write(char[] chars)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars");
			}
			byte[] bytes = this._encoding.GetBytes(chars, 0, chars.Length);
			this.OutStream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000953A4 File Offset: 0x000935A4
		public virtual void Write(char[] chars, int index, int count)
		{
			byte[] bytes = this._encoding.GetBytes(chars, index, count);
			this.OutStream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000953D0 File Offset: 0x000935D0
		[SecuritySafeCritical]
		public virtual void Write(double value)
		{
			this.OutStream.Write(BitConverterLE.GetBytes(value), 0, 8);
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000953E5 File Offset: 0x000935E5
		public virtual void Write(decimal value)
		{
			decimal.GetBytes(value, this._buffer);
			this.OutStream.Write(this._buffer, 0, 16);
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x00095407 File Offset: 0x00093607
		public virtual void Write(short value)
		{
			this._buffer[0] = (byte)value;
			this._buffer[1] = (byte)(value >> 8);
			this.OutStream.Write(this._buffer, 0, 2);
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x00095407 File Offset: 0x00093607
		[CLSCompliant(false)]
		public virtual void Write(ushort value)
		{
			this._buffer[0] = (byte)value;
			this._buffer[1] = (byte)(value >> 8);
			this.OutStream.Write(this._buffer, 0, 2);
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x00095434 File Offset: 0x00093634
		public virtual void Write(int value)
		{
			this._buffer[0] = (byte)value;
			this._buffer[1] = (byte)(value >> 8);
			this._buffer[2] = (byte)(value >> 16);
			this._buffer[3] = (byte)(value >> 24);
			this.OutStream.Write(this._buffer, 0, 4);
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x00095484 File Offset: 0x00093684
		[CLSCompliant(false)]
		public virtual void Write(uint value)
		{
			this._buffer[0] = (byte)value;
			this._buffer[1] = (byte)(value >> 8);
			this._buffer[2] = (byte)(value >> 16);
			this._buffer[3] = (byte)(value >> 24);
			this.OutStream.Write(this._buffer, 0, 4);
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000954D4 File Offset: 0x000936D4
		public virtual void Write(long value)
		{
			this._buffer[0] = (byte)value;
			this._buffer[1] = (byte)(value >> 8);
			this._buffer[2] = (byte)(value >> 16);
			this._buffer[3] = (byte)(value >> 24);
			this._buffer[4] = (byte)(value >> 32);
			this._buffer[5] = (byte)(value >> 40);
			this._buffer[6] = (byte)(value >> 48);
			this._buffer[7] = (byte)(value >> 56);
			this.OutStream.Write(this._buffer, 0, 8);
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x00095558 File Offset: 0x00093758
		[CLSCompliant(false)]
		public virtual void Write(ulong value)
		{
			this._buffer[0] = (byte)value;
			this._buffer[1] = (byte)(value >> 8);
			this._buffer[2] = (byte)(value >> 16);
			this._buffer[3] = (byte)(value >> 24);
			this._buffer[4] = (byte)(value >> 32);
			this._buffer[5] = (byte)(value >> 40);
			this._buffer[6] = (byte)(value >> 48);
			this._buffer[7] = (byte)(value >> 56);
			this.OutStream.Write(this._buffer, 0, 8);
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x000955DC File Offset: 0x000937DC
		[SecuritySafeCritical]
		public virtual void Write(float value)
		{
			this.OutStream.Write(BitConverterLE.GetBytes(value), 0, 4);
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x000955F4 File Offset: 0x000937F4
		[SecuritySafeCritical]
		public unsafe virtual void Write(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int byteCount = this._encoding.GetByteCount(value);
			this.Write7BitEncodedInt(byteCount);
			if (this._largeByteBuffer == null)
			{
				this._largeByteBuffer = new byte[256];
				this._maxChars = this._largeByteBuffer.Length / this._encoding.GetMaxByteCount(1);
			}
			if (byteCount <= this._largeByteBuffer.Length)
			{
				this._encoding.GetBytes(value, 0, value.Length, this._largeByteBuffer, 0);
				this.OutStream.Write(this._largeByteBuffer, 0, byteCount);
				return;
			}
			int num = 0;
			int num2;
			for (int i = value.Length; i > 0; i -= num2)
			{
				num2 = ((i > this._maxChars) ? this._maxChars : i);
				if (num < 0 || num2 < 0 || checked(num + num2) > value.Length)
				{
					throw new ArgumentOutOfRangeException("charCount");
				}
				int bytes;
				fixed (string text = value)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					byte[] array;
					byte* ptr2;
					if ((array = this._largeByteBuffer) == null || array.Length == 0)
					{
						ptr2 = null;
					}
					else
					{
						ptr2 = &array[0];
					}
					bytes = this._encoder.GetBytes(checked(ptr + num), num2, ptr2, this._largeByteBuffer.Length, num2 == i);
					array = null;
				}
				this.OutStream.Write(this._largeByteBuffer, 0, bytes);
				num += num2;
			}
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x00095754 File Offset: 0x00093954
		protected void Write7BitEncodedInt(int value)
		{
			uint num;
			for (num = (uint)value; num >= 128U; num >>= 7)
			{
				this.Write((byte)(num | 128U));
			}
			this.Write((byte)num);
		}

		// Token: 0x04001642 RID: 5698
		public static readonly BinaryWriter Null = new BinaryWriter();

		// Token: 0x04001643 RID: 5699
		protected Stream OutStream;

		// Token: 0x04001644 RID: 5700
		private byte[] _buffer;

		// Token: 0x04001645 RID: 5701
		private Encoding _encoding;

		// Token: 0x04001646 RID: 5702
		private Encoder _encoder;

		// Token: 0x04001647 RID: 5703
		[OptionalField]
		private bool _leaveOpen;

		// Token: 0x04001648 RID: 5704
		[OptionalField]
		private char[] _tmpOneCharBuffer;

		// Token: 0x04001649 RID: 5705
		private byte[] _largeByteBuffer;

		// Token: 0x0400164A RID: 5706
		private int _maxChars;

		// Token: 0x0400164B RID: 5707
		private const int LargeByteBufferSize = 256;
	}
}
