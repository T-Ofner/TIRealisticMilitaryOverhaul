using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020003B9 RID: 953
	[ComVisible(true)]
	[Serializable]
	public class StringWriter : TextWriter
	{
		// Token: 0x06002C5D RID: 11357 RVA: 0x0009F923 File Offset: 0x0009DB23
		public StringWriter()
			: this(new StringBuilder(), CultureInfo.CurrentCulture)
		{
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x0009F935 File Offset: 0x0009DB35
		public StringWriter(IFormatProvider formatProvider)
			: this(new StringBuilder(), formatProvider)
		{
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x0009F943 File Offset: 0x0009DB43
		public StringWriter(StringBuilder sb)
			: this(sb, CultureInfo.CurrentCulture)
		{
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x0009F951 File Offset: 0x0009DB51
		public StringWriter(StringBuilder sb, IFormatProvider formatProvider)
			: base(formatProvider)
		{
			if (sb == null)
			{
				throw new ArgumentNullException("sb", Environment.GetResourceString("Buffer cannot be null."));
			}
			this._sb = sb;
			this._isOpen = true;
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x0009F980 File Offset: 0x0009DB80
		public override void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x0009F989 File Offset: 0x0009DB89
		protected override void Dispose(bool disposing)
		{
			this._isOpen = false;
			base.Dispose(disposing);
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06002C63 RID: 11363 RVA: 0x0009F999 File Offset: 0x0009DB99
		public override Encoding Encoding
		{
			get
			{
				if (StringWriter.m_encoding == null)
				{
					StringWriter.m_encoding = new UnicodeEncoding(false, false);
				}
				return StringWriter.m_encoding;
			}
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x0009F9B9 File Offset: 0x0009DBB9
		public virtual StringBuilder GetStringBuilder()
		{
			return this._sb;
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x0009F9C1 File Offset: 0x0009DBC1
		public override void Write(char value)
		{
			if (!this._isOpen)
			{
				__Error.WriterClosed();
			}
			this._sb.Append(value);
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x0009F9E0 File Offset: 0x0009DBE0
		public override void Write(char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Environment.GetResourceString("Buffer cannot be null."));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("Non-negative number required."));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("Non-negative number required."));
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (!this._isOpen)
			{
				__Error.WriterClosed();
			}
			this._sb.Append(buffer, index, count);
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x0009FA6B File Offset: 0x0009DC6B
		public override void Write(string value)
		{
			if (!this._isOpen)
			{
				__Error.WriterClosed();
			}
			if (value != null)
			{
				this._sb.Append(value);
			}
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x0009FA8A File Offset: 0x0009DC8A
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task WriteAsync(char value)
		{
			this.Write(value);
			return Task.CompletedTask;
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x0009FA98 File Offset: 0x0009DC98
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task WriteAsync(string value)
		{
			this.Write(value);
			return Task.CompletedTask;
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x0009FAA6 File Offset: 0x0009DCA6
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task WriteAsync(char[] buffer, int index, int count)
		{
			this.Write(buffer, index, count);
			return Task.CompletedTask;
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x0009FAB6 File Offset: 0x0009DCB6
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task WriteLineAsync(char value)
		{
			this.WriteLine(value);
			return Task.CompletedTask;
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x0009FAC4 File Offset: 0x0009DCC4
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task WriteLineAsync(string value)
		{
			this.WriteLine(value);
			return Task.CompletedTask;
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x0009FAD2 File Offset: 0x0009DCD2
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task WriteLineAsync(char[] buffer, int index, int count)
		{
			this.WriteLine(buffer, index, count);
			return Task.CompletedTask;
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x0009FAE2 File Offset: 0x0009DCE2
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override Task FlushAsync()
		{
			return Task.CompletedTask;
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x0009FAE9 File Offset: 0x0009DCE9
		public override string ToString()
		{
			return this._sb.ToString();
		}

		// Token: 0x04001762 RID: 5986
		private static volatile UnicodeEncoding m_encoding;

		// Token: 0x04001763 RID: 5987
		private StringBuilder _sb;

		// Token: 0x04001764 RID: 5988
		private bool _isOpen;
	}
}
