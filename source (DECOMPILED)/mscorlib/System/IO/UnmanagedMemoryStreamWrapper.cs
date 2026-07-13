using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020003C6 RID: 966
	internal sealed class UnmanagedMemoryStreamWrapper : MemoryStream
	{
		// Token: 0x06002D63 RID: 11619 RVA: 0x000A29D0 File Offset: 0x000A0BD0
		internal UnmanagedMemoryStreamWrapper(UnmanagedMemoryStream stream)
		{
			this._unmanagedStream = stream;
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x000A29DF File Offset: 0x000A0BDF
		public override bool CanRead
		{
			get
			{
				return this._unmanagedStream.CanRead;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06002D65 RID: 11621 RVA: 0x000A29EC File Offset: 0x000A0BEC
		public override bool CanSeek
		{
			get
			{
				return this._unmanagedStream.CanSeek;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x000A29F9 File Offset: 0x000A0BF9
		public override bool CanWrite
		{
			get
			{
				return this._unmanagedStream.CanWrite;
			}
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x000A2A08 File Offset: 0x000A0C08
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this._unmanagedStream.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x000A2A40 File Offset: 0x000A0C40
		public override void Flush()
		{
			this._unmanagedStream.Flush();
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x000A2A4D File Offset: 0x000A0C4D
		public override byte[] GetBuffer()
		{
			throw new UnauthorizedAccessException(Environment.GetResourceString("MemoryStream's internal buffer cannot be accessed."));
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x000A2A5E File Offset: 0x000A0C5E
		public override bool TryGetBuffer(out ArraySegment<byte> buffer)
		{
			buffer = default(ArraySegment<byte>);
			return false;
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x000A2A68 File Offset: 0x000A0C68
		// (set) Token: 0x06002D6C RID: 11628 RVA: 0x000A2A76 File Offset: 0x000A0C76
		public override int Capacity
		{
			get
			{
				return (int)this._unmanagedStream.Capacity;
			}
			set
			{
				throw new IOException(Environment.GetResourceString("Unable to expand length of this stream beyond its capacity."));
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x000A2A87 File Offset: 0x000A0C87
		public override long Length
		{
			get
			{
				return this._unmanagedStream.Length;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x000A2A94 File Offset: 0x000A0C94
		// (set) Token: 0x06002D6F RID: 11631 RVA: 0x000A2AA1 File Offset: 0x000A0CA1
		public override long Position
		{
			get
			{
				return this._unmanagedStream.Position;
			}
			set
			{
				this._unmanagedStream.Position = value;
			}
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x000A2AAF File Offset: 0x000A0CAF
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			return this._unmanagedStream.Read(buffer, offset, count);
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000A2ABF File Offset: 0x000A0CBF
		public override int ReadByte()
		{
			return this._unmanagedStream.ReadByte();
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x000A2ACC File Offset: 0x000A0CCC
		public override long Seek(long offset, SeekOrigin loc)
		{
			return this._unmanagedStream.Seek(offset, loc);
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x000A2ADC File Offset: 0x000A0CDC
		[SecuritySafeCritical]
		public override byte[] ToArray()
		{
			if (!this._unmanagedStream._isOpen)
			{
				__Error.StreamIsClosed();
			}
			if (!this._unmanagedStream.CanRead)
			{
				__Error.ReadNotSupported();
			}
			byte[] array = new byte[this._unmanagedStream.Length];
			Buffer.Memcpy(array, 0, this._unmanagedStream.Pointer, 0, (int)this._unmanagedStream.Length);
			return array;
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x000A2B3D File Offset: 0x000A0D3D
		public override void Write(byte[] buffer, int offset, int count)
		{
			this._unmanagedStream.Write(buffer, offset, count);
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x000A2B4D File Offset: 0x000A0D4D
		public override void WriteByte(byte value)
		{
			this._unmanagedStream.WriteByte(value);
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000A2B5C File Offset: 0x000A0D5C
		public override void WriteTo(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream", Environment.GetResourceString("Stream cannot be null."));
			}
			if (!this._unmanagedStream._isOpen)
			{
				__Error.StreamIsClosed();
			}
			if (!this.CanRead)
			{
				__Error.ReadNotSupported();
			}
			byte[] array = this.ToArray();
			stream.Write(array, 0, array.Length);
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x000A2BB2 File Offset: 0x000A0DB2
		public override void SetLength(long value)
		{
			base.SetLength(value);
		}

		// Token: 0x06002D78 RID: 11640 RVA: 0x000A2BBC File Offset: 0x000A0DBC
		public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize", Environment.GetResourceString("Positive number required."));
			}
			if (!this.CanRead && !this.CanWrite)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!destination.CanRead && !destination.CanWrite)
			{
				throw new ObjectDisposedException("destination", Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support reading."));
			}
			if (!destination.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support writing."));
			}
			return this._unmanagedStream.CopyToAsync(destination, bufferSize, cancellationToken);
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x000A2C74 File Offset: 0x000A0E74
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this._unmanagedStream.FlushAsync(cancellationToken);
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x000A2C82 File Offset: 0x000A0E82
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._unmanagedStream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x000A2C94 File Offset: 0x000A0E94
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._unmanagedStream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x04001796 RID: 6038
		private UnmanagedMemoryStream _unmanagedStream;
	}
}
