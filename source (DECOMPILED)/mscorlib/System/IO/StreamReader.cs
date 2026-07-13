using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020003AD RID: 941
	[ComVisible(true)]
	[Serializable]
	public class StreamReader : TextReader
	{
		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x0009BEDE File Offset: 0x0009A0DE
		internal static int DefaultBufferSize
		{
			get
			{
				return 1024;
			}
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x0009BEE8 File Offset: 0x0009A0E8
		private void CheckAsyncTaskInProgress()
		{
			Task asyncReadTask = this._asyncReadTask;
			if (asyncReadTask != null && !asyncReadTask.IsCompleted)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The stream is currently in use by a previous operation on the stream."));
			}
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x0009BF19 File Offset: 0x0009A119
		internal StreamReader()
		{
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x0009BF21 File Offset: 0x0009A121
		public StreamReader(Stream stream)
			: this(stream, true)
		{
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x0009BF2B File Offset: 0x0009A12B
		public StreamReader(Stream stream, bool detectEncodingFromByteOrderMarks)
			: this(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks, StreamReader.DefaultBufferSize, false)
		{
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x0009BF40 File Offset: 0x0009A140
		public StreamReader(Stream stream, Encoding encoding)
			: this(stream, encoding, true, StreamReader.DefaultBufferSize, false)
		{
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x0009BF51 File Offset: 0x0009A151
		public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
			: this(stream, encoding, detectEncodingFromByteOrderMarks, StreamReader.DefaultBufferSize, false)
		{
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x0009BF62 File Offset: 0x0009A162
		public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
			: this(stream, encoding, detectEncodingFromByteOrderMarks, bufferSize, false)
		{
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x0009BF70 File Offset: 0x0009A170
		public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
		{
			if (stream == null || encoding == null)
			{
				throw new ArgumentNullException((stream == null) ? "stream" : "encoding");
			}
			if (!stream.CanRead)
			{
				throw new ArgumentException(Environment.GetResourceString("Stream was not readable."));
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize", Environment.GetResourceString("Positive number required."));
			}
			this.Init(stream, encoding, detectEncodingFromByteOrderMarks, bufferSize, leaveOpen);
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x0009BFDD File Offset: 0x0009A1DD
		public StreamReader(string path)
			: this(path, true)
		{
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x0009BFE7 File Offset: 0x0009A1E7
		public StreamReader(string path, bool detectEncodingFromByteOrderMarks)
			: this(path, Encoding.UTF8, detectEncodingFromByteOrderMarks, StreamReader.DefaultBufferSize)
		{
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x0009BFFB File Offset: 0x0009A1FB
		public StreamReader(string path, Encoding encoding)
			: this(path, encoding, true, StreamReader.DefaultBufferSize)
		{
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x0009C00B File Offset: 0x0009A20B
		public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
			: this(path, encoding, detectEncodingFromByteOrderMarks, StreamReader.DefaultBufferSize)
		{
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x0009C01B File Offset: 0x0009A21B
		[SecuritySafeCritical]
		public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
			: this(path, encoding, detectEncodingFromByteOrderMarks, bufferSize, true)
		{
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x0009C02C File Offset: 0x0009A22C
		[SecurityCritical]
		internal StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool checkHost)
		{
			if (path == null || encoding == null)
			{
				throw new ArgumentNullException((path == null) ? "path" : "encoding");
			}
			if (path.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Empty path name is not legal."));
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize", Environment.GetResourceString("Positive number required."));
			}
			Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.SequentialScan, Path.GetFileName(path), false, false, checkHost);
			this.Init(stream, encoding, detectEncodingFromByteOrderMarks, bufferSize, false);
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x0009C0B8 File Offset: 0x0009A2B8
		private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
		{
			this.stream = stream;
			this.encoding = encoding;
			this.decoder = encoding.GetDecoder();
			if (bufferSize < 128)
			{
				bufferSize = 128;
			}
			this.byteBuffer = new byte[bufferSize];
			this._maxCharsPerBuffer = encoding.GetMaxCharCount(bufferSize);
			this.charBuffer = new char[this._maxCharsPerBuffer];
			this.byteLen = 0;
			this.bytePos = 0;
			this._detectEncoding = detectEncodingFromByteOrderMarks;
			this._preamble = encoding.GetPreamble();
			this._checkPreamble = this._preamble.Length != 0;
			this._isBlocked = false;
			this._closable = !leaveOpen;
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x0009C15E File Offset: 0x0009A35E
		internal void Init(Stream stream)
		{
			this.stream = stream;
			this._closable = true;
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x0009C16E File Offset: 0x0009A36E
		public override void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x0009C178 File Offset: 0x0009A378
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this.LeaveOpen && disposing && this.stream != null)
				{
					this.stream.Close();
				}
			}
			finally
			{
				if (!this.LeaveOpen && this.stream != null)
				{
					this.stream = null;
					this.encoding = null;
					this.decoder = null;
					this.byteBuffer = null;
					this.charBuffer = null;
					this.charPos = 0;
					this.charLen = 0;
					base.Dispose(disposing);
				}
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x0009C200 File Offset: 0x0009A400
		public virtual Encoding CurrentEncoding
		{
			get
			{
				return this.encoding;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x0009C208 File Offset: 0x0009A408
		public virtual Stream BaseStream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x0009C210 File Offset: 0x0009A410
		internal bool LeaveOpen
		{
			get
			{
				return !this._closable;
			}
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x0009C21B File Offset: 0x0009A41B
		public void DiscardBufferedData()
		{
			this.CheckAsyncTaskInProgress();
			this.byteLen = 0;
			this.charLen = 0;
			this.charPos = 0;
			if (this.encoding != null)
			{
				this.decoder = this.encoding.GetDecoder();
			}
			this._isBlocked = false;
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x0009C258 File Offset: 0x0009A458
		public bool EndOfStream
		{
			get
			{
				if (this.stream == null)
				{
					__Error.ReaderClosed();
				}
				this.CheckAsyncTaskInProgress();
				return this.charPos >= this.charLen && this.ReadBuffer() == 0;
			}
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x0009C288 File Offset: 0x0009A488
		public override int Peek()
		{
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			if (this.charPos == this.charLen && (this._isBlocked || this.ReadBuffer() == 0))
			{
				return -1;
			}
			return (int)this.charBuffer[this.charPos];
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x0009C2D5 File Offset: 0x0009A4D5
		internal bool DataAvailable()
		{
			return this.charPos < this.charLen;
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x0009C2E8 File Offset: 0x0009A4E8
		public override int Read()
		{
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			if (this.charPos == this.charLen && this.ReadBuffer() == 0)
			{
				return -1;
			}
			int num = (int)this.charBuffer[this.charPos];
			this.charPos++;
			return num;
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x0009C33C File Offset: 0x0009A53C
		public override int Read([In] [Out] char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Environment.GetResourceString("Buffer cannot be null."));
			}
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count", Environment.GetResourceString("Non-negative number required."));
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			int num = 0;
			bool flag = false;
			while (count > 0)
			{
				int num2 = this.charLen - this.charPos;
				if (num2 == 0)
				{
					num2 = this.ReadBuffer(buffer, index + num, count, out flag);
				}
				if (num2 == 0)
				{
					break;
				}
				if (num2 > count)
				{
					num2 = count;
				}
				if (!flag)
				{
					Buffer.InternalBlockCopy(this.charBuffer, this.charPos * 2, buffer, (index + num) * 2, num2 * 2);
					this.charPos += num2;
				}
				num += num2;
				count -= num2;
				if (this._isBlocked)
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x0009C428 File Offset: 0x0009A628
		public override string ReadToEnd()
		{
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			StringBuilder stringBuilder = new StringBuilder(this.charLen - this.charPos);
			do
			{
				stringBuilder.Append(this.charBuffer, this.charPos, this.charLen - this.charPos);
				this.charPos = this.charLen;
				this.ReadBuffer();
			}
			while (this.charLen > 0);
			return stringBuilder.ToString();
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x0009C4A0 File Offset: 0x0009A6A0
		public override int ReadBlock([In] [Out] char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Environment.GetResourceString("Buffer cannot be null."));
			}
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count", Environment.GetResourceString("Non-negative number required."));
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			return base.ReadBlock(buffer, index, count);
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x0009C521 File Offset: 0x0009A721
		private void CompressBuffer(int n)
		{
			Buffer.InternalBlockCopy(this.byteBuffer, n, this.byteBuffer, 0, this.byteLen - n);
			this.byteLen -= n;
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x0009C550 File Offset: 0x0009A750
		private void DetectEncoding()
		{
			if (this.byteLen < 2)
			{
				return;
			}
			this._detectEncoding = false;
			bool flag = false;
			if (this.byteBuffer[0] == 254 && this.byteBuffer[1] == 255)
			{
				this.encoding = new UnicodeEncoding(true, true);
				this.CompressBuffer(2);
				flag = true;
			}
			else if (this.byteBuffer[0] == 255 && this.byteBuffer[1] == 254)
			{
				if (this.byteLen < 4 || this.byteBuffer[2] != 0 || this.byteBuffer[3] != 0)
				{
					this.encoding = new UnicodeEncoding(false, true);
					this.CompressBuffer(2);
					flag = true;
				}
				else
				{
					this.encoding = new UTF32Encoding(false, true);
					this.CompressBuffer(4);
					flag = true;
				}
			}
			else if (this.byteLen >= 3 && this.byteBuffer[0] == 239 && this.byteBuffer[1] == 187 && this.byteBuffer[2] == 191)
			{
				this.encoding = Encoding.UTF8;
				this.CompressBuffer(3);
				flag = true;
			}
			else if (this.byteLen >= 4 && this.byteBuffer[0] == 0 && this.byteBuffer[1] == 0 && this.byteBuffer[2] == 254 && this.byteBuffer[3] == 255)
			{
				this.encoding = new UTF32Encoding(true, true);
				this.CompressBuffer(4);
				flag = true;
			}
			else if (this.byteLen == 2)
			{
				this._detectEncoding = true;
			}
			if (flag)
			{
				this.decoder = this.encoding.GetDecoder();
				this._maxCharsPerBuffer = this.encoding.GetMaxCharCount(this.byteBuffer.Length);
				this.charBuffer = new char[this._maxCharsPerBuffer];
			}
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x0009C708 File Offset: 0x0009A908
		private bool IsPreamble()
		{
			if (!this._checkPreamble)
			{
				return this._checkPreamble;
			}
			int num = ((this.byteLen >= this._preamble.Length) ? (this._preamble.Length - this.bytePos) : (this.byteLen - this.bytePos));
			int i = 0;
			while (i < num)
			{
				if (this.byteBuffer[this.bytePos] != this._preamble[this.bytePos])
				{
					this.bytePos = 0;
					this._checkPreamble = false;
					break;
				}
				i++;
				this.bytePos++;
			}
			if (this._checkPreamble && this.bytePos == this._preamble.Length)
			{
				this.CompressBuffer(this._preamble.Length);
				this.bytePos = 0;
				this._checkPreamble = false;
				this._detectEncoding = false;
			}
			return this._checkPreamble;
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x0009C7DC File Offset: 0x0009A9DC
		internal virtual int ReadBuffer()
		{
			this.charLen = 0;
			this.charPos = 0;
			if (!this._checkPreamble)
			{
				this.byteLen = 0;
			}
			for (;;)
			{
				if (this._checkPreamble)
				{
					int num = this.stream.Read(this.byteBuffer, this.bytePos, this.byteBuffer.Length - this.bytePos);
					if (num == 0)
					{
						break;
					}
					this.byteLen += num;
				}
				else
				{
					this.byteLen = this.stream.Read(this.byteBuffer, 0, this.byteBuffer.Length);
					if (this.byteLen == 0)
					{
						goto Block_5;
					}
				}
				this._isBlocked = this.byteLen < this.byteBuffer.Length;
				if (!this.IsPreamble())
				{
					if (this._detectEncoding && this.byteLen >= 2)
					{
						this.DetectEncoding();
					}
					this.charLen += this.decoder.GetChars(this.byteBuffer, 0, this.byteLen, this.charBuffer, this.charLen);
				}
				if (this.charLen != 0)
				{
					goto Block_9;
				}
			}
			if (this.byteLen > 0)
			{
				this.charLen += this.decoder.GetChars(this.byteBuffer, 0, this.byteLen, this.charBuffer, this.charLen);
				this.bytePos = (this.byteLen = 0);
			}
			return this.charLen;
			Block_5:
			return this.charLen;
			Block_9:
			return this.charLen;
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x0009C944 File Offset: 0x0009AB44
		private int ReadBuffer(char[] userBuffer, int userOffset, int desiredChars, out bool readToUserBuffer)
		{
			this.charLen = 0;
			this.charPos = 0;
			if (!this._checkPreamble)
			{
				this.byteLen = 0;
			}
			int num = 0;
			readToUserBuffer = desiredChars >= this._maxCharsPerBuffer;
			for (;;)
			{
				if (this._checkPreamble)
				{
					int num2 = this.stream.Read(this.byteBuffer, this.bytePos, this.byteBuffer.Length - this.bytePos);
					if (num2 == 0)
					{
						break;
					}
					this.byteLen += num2;
				}
				else
				{
					this.byteLen = this.stream.Read(this.byteBuffer, 0, this.byteBuffer.Length);
					if (this.byteLen == 0)
					{
						goto IL_01B1;
					}
				}
				this._isBlocked = this.byteLen < this.byteBuffer.Length;
				if (!this.IsPreamble())
				{
					if (this._detectEncoding && this.byteLen >= 2)
					{
						this.DetectEncoding();
						readToUserBuffer = desiredChars >= this._maxCharsPerBuffer;
					}
					this.charPos = 0;
					if (readToUserBuffer)
					{
						num += this.decoder.GetChars(this.byteBuffer, 0, this.byteLen, userBuffer, userOffset + num);
						this.charLen = 0;
					}
					else
					{
						num = this.decoder.GetChars(this.byteBuffer, 0, this.byteLen, this.charBuffer, num);
						this.charLen += num;
					}
				}
				if (num != 0)
				{
					goto IL_01B1;
				}
			}
			if (this.byteLen > 0)
			{
				if (readToUserBuffer)
				{
					num = this.decoder.GetChars(this.byteBuffer, 0, this.byteLen, userBuffer, userOffset + num);
					this.charLen = 0;
				}
				else
				{
					num = this.decoder.GetChars(this.byteBuffer, 0, this.byteLen, this.charBuffer, num);
					this.charLen += num;
				}
			}
			return num;
			IL_01B1:
			this._isBlocked &= num < desiredChars;
			return num;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x0009CB14 File Offset: 0x0009AD14
		public override string ReadLine()
		{
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			if (this.charPos == this.charLen && this.ReadBuffer() == 0)
			{
				return null;
			}
			StringBuilder stringBuilder = null;
			int num;
			char c;
			for (;;)
			{
				num = this.charPos;
				do
				{
					c = this.charBuffer[num];
					if (c == '\r' || c == '\n')
					{
						goto IL_004A;
					}
					num++;
				}
				while (num < this.charLen);
				num = this.charLen - this.charPos;
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(num + 80);
				}
				stringBuilder.Append(this.charBuffer, this.charPos, num);
				if (this.ReadBuffer() <= 0)
				{
					goto Block_11;
				}
			}
			IL_004A:
			string text;
			if (stringBuilder != null)
			{
				stringBuilder.Append(this.charBuffer, this.charPos, num - this.charPos);
				text = stringBuilder.ToString();
			}
			else
			{
				text = new string(this.charBuffer, this.charPos, num - this.charPos);
			}
			this.charPos = num + 1;
			if (c == '\r' && (this.charPos < this.charLen || this.ReadBuffer() > 0) && this.charBuffer[this.charPos] == '\n')
			{
				this.charPos++;
			}
			return text;
			Block_11:
			return stringBuilder.ToString();
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x0009CC44 File Offset: 0x0009AE44
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task<string> ReadLineAsync()
		{
			if (base.GetType() != typeof(StreamReader))
			{
				return base.ReadLineAsync();
			}
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			Task<string> task = this.ReadLineAsyncInternal();
			this._asyncReadTask = task;
			return task;
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x0009CC94 File Offset: 0x0009AE94
		private async Task<string> ReadLineAsyncInternal()
		{
			bool flag = this.CharPos_Prop == this.CharLen_Prop;
			ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
			if (flag)
			{
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadBufferAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				flag = configuredTaskAwaiter.GetResult() == 0;
			}
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				StringBuilder sb = null;
				char[] tmpCharBuffer;
				int tmpCharLen;
				int tmpCharPos;
				int i;
				char c;
				for (;;)
				{
					tmpCharBuffer = this.CharBuffer_Prop;
					tmpCharLen = this.CharLen_Prop;
					tmpCharPos = this.CharPos_Prop;
					i = tmpCharPos;
					do
					{
						c = tmpCharBuffer[i];
						if (c == '\r' || c == '\n')
						{
							goto IL_00FD;
						}
						i++;
					}
					while (i < tmpCharLen);
					i = tmpCharLen - tmpCharPos;
					if (sb == null)
					{
						sb = new StringBuilder(i + 80);
					}
					sb.Append(tmpCharBuffer, tmpCharPos, i);
					tmpCharBuffer = null;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadBufferAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
					}
					if (configuredTaskAwaiter.GetResult() <= 0)
					{
						goto Block_14;
					}
				}
				IL_00FD:
				string s;
				if (sb != null)
				{
					sb.Append(tmpCharBuffer, tmpCharPos, i - tmpCharPos);
					s = sb.ToString();
				}
				else
				{
					s = new string(tmpCharBuffer, tmpCharPos, i - tmpCharPos);
				}
				tmpCharPos = (this.CharPos_Prop = i + 1);
				flag = c == '\r';
				if (flag)
				{
					bool flag2 = tmpCharPos < tmpCharLen;
					if (!flag2)
					{
						ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadBufferAsync().ConfigureAwait(false).GetAwaiter();
						if (!configuredTaskAwaiter.IsCompleted)
						{
							await configuredTaskAwaiter;
							configuredTaskAwaiter = configuredTaskAwaiter2;
							configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
						}
						flag2 = configuredTaskAwaiter.GetResult() > 0;
					}
					flag = flag2;
				}
				if (flag)
				{
					tmpCharPos = this.CharPos_Prop;
					if (this.CharBuffer_Prop[tmpCharPos] == '\n')
					{
						tmpCharPos = (this.CharPos_Prop = tmpCharPos + 1);
					}
				}
				return s;
				Block_14:
				text = sb.ToString();
			}
			return text;
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x0009CCDC File Offset: 0x0009AEDC
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task<string> ReadToEndAsync()
		{
			if (base.GetType() != typeof(StreamReader))
			{
				return base.ReadToEndAsync();
			}
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			Task<string> task = this.ReadToEndAsyncInternal();
			this._asyncReadTask = task;
			return task;
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x0009CD2C File Offset: 0x0009AF2C
		private async Task<string> ReadToEndAsyncInternal()
		{
			StringBuilder sb = new StringBuilder(this.CharLen_Prop - this.CharPos_Prop);
			do
			{
				int charPos_Prop = this.CharPos_Prop;
				sb.Append(this.CharBuffer_Prop, charPos_Prop, this.CharLen_Prop - charPos_Prop);
				this.CharPos_Prop = this.CharLen_Prop;
				await this.ReadBufferAsync().ConfigureAwait(false);
			}
			while (this.CharLen_Prop > 0);
			return sb.ToString();
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x0009CD74 File Offset: 0x0009AF74
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task<int> ReadAsync(char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Environment.GetResourceString("Buffer cannot be null."));
			}
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count", Environment.GetResourceString("Non-negative number required."));
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (base.GetType() != typeof(StreamReader))
			{
				return base.ReadAsync(buffer, index, count);
			}
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			Task<int> task = this.ReadAsyncInternal(buffer, index, count);
			this._asyncReadTask = task;
			return task;
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x0009CE24 File Offset: 0x0009B024
		internal override async Task<int> ReadAsyncInternal(char[] buffer, int index, int count)
		{
			bool flag = this.CharPos_Prop == this.CharLen_Prop;
			if (flag)
			{
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadBufferAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				flag = configuredTaskAwaiter.GetResult() == 0;
			}
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				int charsRead = 0;
				bool readToUserBuffer = false;
				byte[] tmpByteBuffer = this.ByteBuffer_Prop;
				Stream tmpStream = this.Stream_Prop;
				while (count > 0)
				{
					int i = this.CharLen_Prop - this.CharPos_Prop;
					if (i == 0)
					{
						this.CharLen_Prop = 0;
						this.CharPos_Prop = 0;
						if (!this.CheckPreamble_Prop)
						{
							this.ByteLen_Prop = 0;
						}
						readToUserBuffer = count >= this.MaxCharsPerBuffer_Prop;
						do
						{
							if (this.CheckPreamble_Prop)
							{
								int bytePos_Prop = this.BytePos_Prop;
								int num2 = await tmpStream.ReadAsync(tmpByteBuffer, bytePos_Prop, tmpByteBuffer.Length - bytePos_Prop).ConfigureAwait(false);
								if (num2 == 0)
								{
									goto Block_7;
								}
								this.ByteLen_Prop += num2;
							}
							else
							{
								this.ByteLen_Prop = await tmpStream.ReadAsync(tmpByteBuffer, 0, tmpByteBuffer.Length).ConfigureAwait(false);
								if (this.ByteLen_Prop == 0)
								{
									goto Block_10;
								}
							}
							this.IsBlocked_Prop = this.ByteLen_Prop < tmpByteBuffer.Length;
							if (!this.IsPreamble())
							{
								if (this.DetectEncoding_Prop && this.ByteLen_Prop >= 2)
								{
									this.DetectEncoding();
									readToUserBuffer = count >= this.MaxCharsPerBuffer_Prop;
								}
								this.CharPos_Prop = 0;
								if (readToUserBuffer)
								{
									i += this.Decoder_Prop.GetChars(tmpByteBuffer, 0, this.ByteLen_Prop, buffer, index + charsRead);
									this.CharLen_Prop = 0;
								}
								else
								{
									i = this.Decoder_Prop.GetChars(tmpByteBuffer, 0, this.ByteLen_Prop, this.CharBuffer_Prop, 0);
									this.CharLen_Prop += i;
								}
							}
						}
						while (i == 0);
						IL_03E0:
						if (i != 0)
						{
							goto IL_03EB;
						}
						break;
						Block_10:
						this.IsBlocked_Prop = true;
						goto IL_03E0;
						Block_7:
						if (this.ByteLen_Prop > 0)
						{
							if (readToUserBuffer)
							{
								i = this.Decoder_Prop.GetChars(tmpByteBuffer, 0, this.ByteLen_Prop, buffer, index + charsRead);
								this.CharLen_Prop = 0;
							}
							else
							{
								i = this.Decoder_Prop.GetChars(tmpByteBuffer, 0, this.ByteLen_Prop, this.CharBuffer_Prop, 0);
								this.CharLen_Prop += i;
							}
						}
						this.IsBlocked_Prop = true;
						goto IL_03E0;
					}
					IL_03EB:
					if (i > count)
					{
						i = count;
					}
					if (!readToUserBuffer)
					{
						Buffer.InternalBlockCopy(this.CharBuffer_Prop, this.CharPos_Prop * 2, buffer, (index + charsRead) * 2, i * 2);
						this.CharPos_Prop += i;
					}
					charsRead += i;
					count -= i;
					if (this.IsBlocked_Prop)
					{
						break;
					}
				}
				num = charsRead;
			}
			return num;
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x0009CE84 File Offset: 0x0009B084
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task<int> ReadBlockAsync(char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Environment.GetResourceString("Buffer cannot be null."));
			}
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count", Environment.GetResourceString("Non-negative number required."));
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (base.GetType() != typeof(StreamReader))
			{
				return base.ReadBlockAsync(buffer, index, count);
			}
			if (this.stream == null)
			{
				__Error.ReaderClosed();
			}
			this.CheckAsyncTaskInProgress();
			Task<int> task = base.ReadBlockAsync(buffer, index, count);
			this._asyncReadTask = task;
			return task;
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x0009CF31 File Offset: 0x0009B131
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x0009CF39 File Offset: 0x0009B139
		private int CharLen_Prop
		{
			get
			{
				return this.charLen;
			}
			set
			{
				this.charLen = value;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x0009CF42 File Offset: 0x0009B142
		// (set) Token: 0x06002BFA RID: 11258 RVA: 0x0009CF4A File Offset: 0x0009B14A
		private int CharPos_Prop
		{
			get
			{
				return this.charPos;
			}
			set
			{
				this.charPos = value;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x0009CF53 File Offset: 0x0009B153
		// (set) Token: 0x06002BFC RID: 11260 RVA: 0x0009CF5B File Offset: 0x0009B15B
		private int ByteLen_Prop
		{
			get
			{
				return this.byteLen;
			}
			set
			{
				this.byteLen = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x0009CF64 File Offset: 0x0009B164
		// (set) Token: 0x06002BFE RID: 11262 RVA: 0x0009CF6C File Offset: 0x0009B16C
		private int BytePos_Prop
		{
			get
			{
				return this.bytePos;
			}
			set
			{
				this.bytePos = value;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x0009CF75 File Offset: 0x0009B175
		private byte[] Preamble_Prop
		{
			get
			{
				return this._preamble;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002C00 RID: 11264 RVA: 0x0009CF7D File Offset: 0x0009B17D
		private bool CheckPreamble_Prop
		{
			get
			{
				return this._checkPreamble;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x0009CF85 File Offset: 0x0009B185
		private Decoder Decoder_Prop
		{
			get
			{
				return this.decoder;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06002C02 RID: 11266 RVA: 0x0009CF8D File Offset: 0x0009B18D
		private bool DetectEncoding_Prop
		{
			get
			{
				return this._detectEncoding;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06002C03 RID: 11267 RVA: 0x0009CF95 File Offset: 0x0009B195
		private char[] CharBuffer_Prop
		{
			get
			{
				return this.charBuffer;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002C04 RID: 11268 RVA: 0x0009CF9D File Offset: 0x0009B19D
		private byte[] ByteBuffer_Prop
		{
			get
			{
				return this.byteBuffer;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002C05 RID: 11269 RVA: 0x0009CFA5 File Offset: 0x0009B1A5
		// (set) Token: 0x06002C06 RID: 11270 RVA: 0x0009CFAD File Offset: 0x0009B1AD
		private bool IsBlocked_Prop
		{
			get
			{
				return this._isBlocked;
			}
			set
			{
				this._isBlocked = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x0009C208 File Offset: 0x0009A408
		private Stream Stream_Prop
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002C08 RID: 11272 RVA: 0x0009CFB6 File Offset: 0x0009B1B6
		private int MaxCharsPerBuffer_Prop
		{
			get
			{
				return this._maxCharsPerBuffer;
			}
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x0009CFC0 File Offset: 0x0009B1C0
		private async Task<int> ReadBufferAsync()
		{
			this.CharLen_Prop = 0;
			this.CharPos_Prop = 0;
			byte[] tmpByteBuffer = this.ByteBuffer_Prop;
			Stream tmpStream = this.Stream_Prop;
			if (!this.CheckPreamble_Prop)
			{
				this.ByteLen_Prop = 0;
			}
			for (;;)
			{
				if (this.CheckPreamble_Prop)
				{
					int bytePos_Prop = this.BytePos_Prop;
					int num = await tmpStream.ReadAsync(tmpByteBuffer, bytePos_Prop, tmpByteBuffer.Length - bytePos_Prop).ConfigureAwait(false);
					if (num == 0)
					{
						break;
					}
					this.ByteLen_Prop += num;
				}
				else
				{
					this.ByteLen_Prop = await tmpStream.ReadAsync(tmpByteBuffer, 0, tmpByteBuffer.Length).ConfigureAwait(false);
					if (this.ByteLen_Prop == 0)
					{
						goto Block_5;
					}
				}
				this.IsBlocked_Prop = this.ByteLen_Prop < tmpByteBuffer.Length;
				if (!this.IsPreamble())
				{
					if (this.DetectEncoding_Prop && this.ByteLen_Prop >= 2)
					{
						this.DetectEncoding();
					}
					this.CharLen_Prop += this.Decoder_Prop.GetChars(tmpByteBuffer, 0, this.ByteLen_Prop, this.CharBuffer_Prop, this.CharLen_Prop);
				}
				if (this.CharLen_Prop != 0)
				{
					goto Block_9;
				}
			}
			if (this.ByteLen_Prop > 0)
			{
				this.CharLen_Prop += this.Decoder_Prop.GetChars(tmpByteBuffer, 0, this.ByteLen_Prop, this.CharBuffer_Prop, this.CharLen_Prop);
				this.BytePos_Prop = 0;
				this.ByteLen_Prop = 0;
			}
			return this.CharLen_Prop;
			Block_5:
			return this.CharLen_Prop;
			Block_9:
			return this.CharLen_Prop;
		}

		// Token: 0x040016E5 RID: 5861
		public new static readonly StreamReader Null = new StreamReader.NullStreamReader();

		// Token: 0x040016E6 RID: 5862
		private const int DefaultFileStreamBufferSize = 4096;

		// Token: 0x040016E7 RID: 5863
		private const int MinBufferSize = 128;

		// Token: 0x040016E8 RID: 5864
		private Stream stream;

		// Token: 0x040016E9 RID: 5865
		private Encoding encoding;

		// Token: 0x040016EA RID: 5866
		private Decoder decoder;

		// Token: 0x040016EB RID: 5867
		private byte[] byteBuffer;

		// Token: 0x040016EC RID: 5868
		private char[] charBuffer;

		// Token: 0x040016ED RID: 5869
		private byte[] _preamble;

		// Token: 0x040016EE RID: 5870
		private int charPos;

		// Token: 0x040016EF RID: 5871
		private int charLen;

		// Token: 0x040016F0 RID: 5872
		private int byteLen;

		// Token: 0x040016F1 RID: 5873
		private int bytePos;

		// Token: 0x040016F2 RID: 5874
		private int _maxCharsPerBuffer;

		// Token: 0x040016F3 RID: 5875
		private bool _detectEncoding;

		// Token: 0x040016F4 RID: 5876
		private bool _checkPreamble;

		// Token: 0x040016F5 RID: 5877
		private bool _isBlocked;

		// Token: 0x040016F6 RID: 5878
		private bool _closable;

		// Token: 0x040016F7 RID: 5879
		[NonSerialized]
		private volatile Task _asyncReadTask;

		// Token: 0x020003AE RID: 942
		private class NullStreamReader : StreamReader
		{
			// Token: 0x06002C0B RID: 11275 RVA: 0x0009D011 File Offset: 0x0009B211
			internal NullStreamReader()
			{
				base.Init(Stream.Null);
			}

			// Token: 0x17000707 RID: 1799
			// (get) Token: 0x06002C0C RID: 11276 RVA: 0x0009D024 File Offset: 0x0009B224
			public override Stream BaseStream
			{
				get
				{
					return Stream.Null;
				}
			}

			// Token: 0x17000708 RID: 1800
			// (get) Token: 0x06002C0D RID: 11277 RVA: 0x0009D02B File Offset: 0x0009B22B
			public override Encoding CurrentEncoding
			{
				get
				{
					return Encoding.Unicode;
				}
			}

			// Token: 0x06002C0E RID: 11278 RVA: 0x00002194 File Offset: 0x00000394
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x06002C0F RID: 11279 RVA: 0x0009B483 File Offset: 0x00099683
			public override int Peek()
			{
				return -1;
			}

			// Token: 0x06002C10 RID: 11280 RVA: 0x0009B483 File Offset: 0x00099683
			public override int Read()
			{
				return -1;
			}

			// Token: 0x06002C11 RID: 11281 RVA: 0x00015ED5 File Offset: 0x000140D5
			public override int Read(char[] buffer, int index, int count)
			{
				return 0;
			}

			// Token: 0x06002C12 RID: 11282 RVA: 0x0000A42E File Offset: 0x0000862E
			public override string ReadLine()
			{
				return null;
			}

			// Token: 0x06002C13 RID: 11283 RVA: 0x0003A514 File Offset: 0x00038714
			public override string ReadToEnd()
			{
				return string.Empty;
			}

			// Token: 0x06002C14 RID: 11284 RVA: 0x00015ED5 File Offset: 0x000140D5
			internal override int ReadBuffer()
			{
				return 0;
			}
		}
	}
}
