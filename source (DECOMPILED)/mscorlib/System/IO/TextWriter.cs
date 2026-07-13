using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020003C0 RID: 960
	[ComVisible(true)]
	[Serializable]
	public abstract class TextWriter : MarshalByRefObject, IDisposable
	{
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06002C9B RID: 11419 RVA: 0x000A02A9 File Offset: 0x0009E4A9
		private static string InitialNewLine
		{
			get
			{
				return Environment.NewLine;
			}
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x000A02B0 File Offset: 0x0009E4B0
		protected TextWriter()
		{
			this.InternalFormatProvider = null;
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x000A02CF File Offset: 0x0009E4CF
		protected TextWriter(IFormatProvider formatProvider)
		{
			this.InternalFormatProvider = formatProvider;
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06002C9E RID: 11422 RVA: 0x000A02EE File Offset: 0x0009E4EE
		public virtual IFormatProvider FormatProvider
		{
			get
			{
				if (this.InternalFormatProvider == null)
				{
					return Thread.CurrentThread.CurrentCulture;
				}
				return this.InternalFormatProvider;
			}
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x0009DF55 File Offset: 0x0009C155
		public virtual void Close()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x0009DF55 File Offset: 0x0009C155
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void Flush()
		{
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002CA3 RID: 11427
		public abstract Encoding Encoding { get; }

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002CA4 RID: 11428 RVA: 0x000A0309 File Offset: 0x0009E509
		// (set) Token: 0x06002CA5 RID: 11429 RVA: 0x000A0316 File Offset: 0x0009E516
		public virtual string NewLine
		{
			get
			{
				return new string(this.CoreNewLine);
			}
			set
			{
				if (value == null)
				{
					value = TextWriter.InitialNewLine;
				}
				this.CoreNewLine = value.ToCharArray();
			}
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000A032E File Offset: 0x0009E52E
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static TextWriter Synchronized(TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (writer is TextWriter.SyncTextWriter)
			{
				return writer;
			}
			return new TextWriter.SyncTextWriter(writer);
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void Write(char value)
		{
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x000A034E File Offset: 0x0009E54E
		public virtual void Write(char[] buffer)
		{
			if (buffer != null)
			{
				this.Write(buffer, 0, buffer.Length);
			}
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x000A0360 File Offset: 0x0009E560
		public virtual void Write(char[] buffer, int index, int count)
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
			for (int i = 0; i < count; i++)
			{
				this.Write(buffer[index + i]);
			}
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x000A03E6 File Offset: 0x0009E5E6
		public virtual void Write(bool value)
		{
			this.Write(value ? "True" : "False");
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000A03FD File Offset: 0x0009E5FD
		public virtual void Write(int value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x000A0412 File Offset: 0x0009E612
		[CLSCompliant(false)]
		public virtual void Write(uint value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x000A0427 File Offset: 0x0009E627
		public virtual void Write(long value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x000A043C File Offset: 0x0009E63C
		[CLSCompliant(false)]
		public virtual void Write(ulong value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x000A0451 File Offset: 0x0009E651
		public virtual void Write(float value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x000A0466 File Offset: 0x0009E666
		public virtual void Write(double value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x000A047B File Offset: 0x0009E67B
		public virtual void Write(decimal value)
		{
			this.Write(value.ToString(this.FormatProvider));
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000A0490 File Offset: 0x0009E690
		public virtual void Write(string value)
		{
			if (value != null)
			{
				this.Write(value.ToCharArray());
			}
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000A04A4 File Offset: 0x0009E6A4
		public virtual void Write(object value)
		{
			if (value != null)
			{
				IFormattable formattable = value as IFormattable;
				if (formattable != null)
				{
					this.Write(formattable.ToString(null, this.FormatProvider));
					return;
				}
				this.Write(value.ToString());
			}
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000A04DE File Offset: 0x0009E6DE
		public virtual void Write(string format, object arg0)
		{
			this.Write(string.Format(this.FormatProvider, format, arg0));
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000A04F3 File Offset: 0x0009E6F3
		public virtual void Write(string format, object arg0, object arg1)
		{
			this.Write(string.Format(this.FormatProvider, format, arg0, arg1));
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000A0509 File Offset: 0x0009E709
		public virtual void Write(string format, object arg0, object arg1, object arg2)
		{
			this.Write(string.Format(this.FormatProvider, format, arg0, arg1, arg2));
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000A0521 File Offset: 0x0009E721
		public virtual void Write(string format, params object[] arg)
		{
			this.Write(string.Format(this.FormatProvider, format, arg));
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000A0536 File Offset: 0x0009E736
		public virtual void WriteLine()
		{
			this.Write(this.CoreNewLine);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000A0544 File Offset: 0x0009E744
		public virtual void WriteLine(char value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x000A0553 File Offset: 0x0009E753
		public virtual void WriteLine(char[] buffer)
		{
			this.Write(buffer);
			this.WriteLine();
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x000A0562 File Offset: 0x0009E762
		public virtual void WriteLine(char[] buffer, int index, int count)
		{
			this.Write(buffer, index, count);
			this.WriteLine();
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x000A0573 File Offset: 0x0009E773
		public virtual void WriteLine(bool value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x000A0582 File Offset: 0x0009E782
		public virtual void WriteLine(int value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000A0591 File Offset: 0x0009E791
		[CLSCompliant(false)]
		public virtual void WriteLine(uint value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000A05A0 File Offset: 0x0009E7A0
		public virtual void WriteLine(long value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000A05AF File Offset: 0x0009E7AF
		[CLSCompliant(false)]
		public virtual void WriteLine(ulong value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000A05BE File Offset: 0x0009E7BE
		public virtual void WriteLine(float value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000A05CD File Offset: 0x0009E7CD
		public virtual void WriteLine(double value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000A05DC File Offset: 0x0009E7DC
		public virtual void WriteLine(decimal value)
		{
			this.Write(value);
			this.WriteLine();
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000A05EC File Offset: 0x0009E7EC
		public virtual void WriteLine(string value)
		{
			if (value == null)
			{
				this.WriteLine();
				return;
			}
			int length = value.Length;
			int num = this.CoreNewLine.Length;
			char[] array = new char[length + num];
			value.CopyTo(0, array, 0, length);
			if (num == 2)
			{
				array[length] = this.CoreNewLine[0];
				array[length + 1] = this.CoreNewLine[1];
			}
			else if (num == 1)
			{
				array[length] = this.CoreNewLine[0];
			}
			else
			{
				Buffer.InternalBlockCopy(this.CoreNewLine, 0, array, length * 2, num * 2);
			}
			this.Write(array, 0, length + num);
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000A0674 File Offset: 0x0009E874
		public virtual void WriteLine(object value)
		{
			if (value == null)
			{
				this.WriteLine();
				return;
			}
			IFormattable formattable = value as IFormattable;
			if (formattable != null)
			{
				this.WriteLine(formattable.ToString(null, this.FormatProvider));
				return;
			}
			this.WriteLine(value.ToString());
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000A06B5 File Offset: 0x0009E8B5
		public virtual void WriteLine(string format, object arg0)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg0));
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000A06CA File Offset: 0x0009E8CA
		public virtual void WriteLine(string format, object arg0, object arg1)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg0, arg1));
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000A06E0 File Offset: 0x0009E8E0
		public virtual void WriteLine(string format, object arg0, object arg1, object arg2)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg0, arg1, arg2));
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000A06F8 File Offset: 0x0009E8F8
		public virtual void WriteLine(string format, params object[] arg)
		{
			this.WriteLine(string.Format(this.FormatProvider, format, arg));
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000A0710 File Offset: 0x0009E910
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(char value)
		{
			Tuple<TextWriter, char> tuple = new Tuple<TextWriter, char>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteCharDelegate, tuple, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000A0740 File Offset: 0x0009E940
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(string value)
		{
			Tuple<TextWriter, string> tuple = new Tuple<TextWriter, string>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteStringDelegate, tuple, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000A0770 File Offset: 0x0009E970
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task WriteAsync(char[] buffer)
		{
			if (buffer == null)
			{
				return Task.CompletedTask;
			}
			return this.WriteAsync(buffer, 0, buffer.Length);
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000A0788 File Offset: 0x0009E988
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(char[] buffer, int index, int count)
		{
			Tuple<TextWriter, char[], int, int> tuple = new Tuple<TextWriter, char[], int, int>(this, buffer, index, count);
			return Task.Factory.StartNew(TextWriter._WriteCharArrayRangeDelegate, tuple, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000A07BC File Offset: 0x0009E9BC
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync(char value)
		{
			Tuple<TextWriter, char> tuple = new Tuple<TextWriter, char>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteLineCharDelegate, tuple, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000A07EC File Offset: 0x0009E9EC
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync(string value)
		{
			Tuple<TextWriter, string> tuple = new Tuple<TextWriter, string>(this, value);
			return Task.Factory.StartNew(TextWriter._WriteLineStringDelegate, tuple, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000A081C File Offset: 0x0009EA1C
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task WriteLineAsync(char[] buffer)
		{
			if (buffer == null)
			{
				return Task.CompletedTask;
			}
			return this.WriteLineAsync(buffer, 0, buffer.Length);
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000A0834 File Offset: 0x0009EA34
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync(char[] buffer, int index, int count)
		{
			Tuple<TextWriter, char[], int, int> tuple = new Tuple<TextWriter, char[], int, int>(this, buffer, index, count);
			return Task.Factory.StartNew(TextWriter._WriteLineCharArrayRangeDelegate, tuple, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000A0866 File Offset: 0x0009EA66
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteLineAsync()
		{
			return this.WriteAsync(this.CoreNewLine);
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000A0874 File Offset: 0x0009EA74
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task FlushAsync()
		{
			return Task.Factory.StartNew(TextWriter._FlushDelegate, this, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x04001779 RID: 6009
		public static readonly TextWriter Null = new TextWriter.NullTextWriter();

		// Token: 0x0400177A RID: 6010
		[NonSerialized]
		private static Action<object> _WriteCharDelegate = delegate(object state)
		{
			Tuple<TextWriter, char> tuple = (Tuple<TextWriter, char>)state;
			tuple.Item1.Write(tuple.Item2);
		};

		// Token: 0x0400177B RID: 6011
		[NonSerialized]
		private static Action<object> _WriteStringDelegate = delegate(object state)
		{
			Tuple<TextWriter, string> tuple2 = (Tuple<TextWriter, string>)state;
			tuple2.Item1.Write(tuple2.Item2);
		};

		// Token: 0x0400177C RID: 6012
		[NonSerialized]
		private static Action<object> _WriteCharArrayRangeDelegate = delegate(object state)
		{
			Tuple<TextWriter, char[], int, int> tuple3 = (Tuple<TextWriter, char[], int, int>)state;
			tuple3.Item1.Write(tuple3.Item2, tuple3.Item3, tuple3.Item4);
		};

		// Token: 0x0400177D RID: 6013
		[NonSerialized]
		private static Action<object> _WriteLineCharDelegate = delegate(object state)
		{
			Tuple<TextWriter, char> tuple4 = (Tuple<TextWriter, char>)state;
			tuple4.Item1.WriteLine(tuple4.Item2);
		};

		// Token: 0x0400177E RID: 6014
		[NonSerialized]
		private static Action<object> _WriteLineStringDelegate = delegate(object state)
		{
			Tuple<TextWriter, string> tuple5 = (Tuple<TextWriter, string>)state;
			tuple5.Item1.WriteLine(tuple5.Item2);
		};

		// Token: 0x0400177F RID: 6015
		[NonSerialized]
		private static Action<object> _WriteLineCharArrayRangeDelegate = delegate(object state)
		{
			Tuple<TextWriter, char[], int, int> tuple6 = (Tuple<TextWriter, char[], int, int>)state;
			tuple6.Item1.WriteLine(tuple6.Item2, tuple6.Item3, tuple6.Item4);
		};

		// Token: 0x04001780 RID: 6016
		[NonSerialized]
		private static Action<object> _FlushDelegate = delegate(object state)
		{
			((TextWriter)state).Flush();
		};

		// Token: 0x04001781 RID: 6017
		protected char[] CoreNewLine = TextWriter.InitialNewLine.ToCharArray();

		// Token: 0x04001782 RID: 6018
		private IFormatProvider InternalFormatProvider;

		// Token: 0x020003C1 RID: 961
		[Serializable]
		private sealed class NullTextWriter : TextWriter
		{
			// Token: 0x06002CD5 RID: 11477 RVA: 0x000A093E File Offset: 0x0009EB3E
			internal NullTextWriter()
				: base(CultureInfo.InvariantCulture)
			{
			}

			// Token: 0x17000716 RID: 1814
			// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x000A094B File Offset: 0x0009EB4B
			public override Encoding Encoding
			{
				get
				{
					return Encoding.Default;
				}
			}

			// Token: 0x06002CD7 RID: 11479 RVA: 0x00002194 File Offset: 0x00000394
			public override void Write(char[] buffer, int index, int count)
			{
			}

			// Token: 0x06002CD8 RID: 11480 RVA: 0x00002194 File Offset: 0x00000394
			public override void Write(string value)
			{
			}

			// Token: 0x06002CD9 RID: 11481 RVA: 0x00002194 File Offset: 0x00000394
			public override void WriteLine()
			{
			}

			// Token: 0x06002CDA RID: 11482 RVA: 0x00002194 File Offset: 0x00000394
			public override void WriteLine(string value)
			{
			}

			// Token: 0x06002CDB RID: 11483 RVA: 0x00002194 File Offset: 0x00000394
			public override void WriteLine(object value)
			{
			}
		}

		// Token: 0x020003C2 RID: 962
		[Serializable]
		internal sealed class SyncTextWriter : TextWriter, IDisposable
		{
			// Token: 0x06002CDC RID: 11484 RVA: 0x000A0952 File Offset: 0x0009EB52
			internal SyncTextWriter(TextWriter t)
				: base(t.FormatProvider)
			{
				this._out = t;
			}

			// Token: 0x17000717 RID: 1815
			// (get) Token: 0x06002CDD RID: 11485 RVA: 0x000A0967 File Offset: 0x0009EB67
			public override Encoding Encoding
			{
				get
				{
					return this._out.Encoding;
				}
			}

			// Token: 0x17000718 RID: 1816
			// (get) Token: 0x06002CDE RID: 11486 RVA: 0x000A0974 File Offset: 0x0009EB74
			public override IFormatProvider FormatProvider
			{
				get
				{
					return this._out.FormatProvider;
				}
			}

			// Token: 0x17000719 RID: 1817
			// (get) Token: 0x06002CDF RID: 11487 RVA: 0x000A0981 File Offset: 0x0009EB81
			// (set) Token: 0x06002CE0 RID: 11488 RVA: 0x000A098E File Offset: 0x0009EB8E
			public override string NewLine
			{
				[MethodImpl(MethodImplOptions.Synchronized)]
				get
				{
					return this._out.NewLine;
				}
				[MethodImpl(MethodImplOptions.Synchronized)]
				set
				{
					this._out.NewLine = value;
				}
			}

			// Token: 0x06002CE1 RID: 11489 RVA: 0x000A099C File Offset: 0x0009EB9C
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Close()
			{
				this._out.Close();
			}

			// Token: 0x06002CE2 RID: 11490 RVA: 0x000A09A9 File Offset: 0x0009EBA9
			[MethodImpl(MethodImplOptions.Synchronized)]
			protected override void Dispose(bool disposing)
			{
				if (disposing)
				{
					((IDisposable)this._out).Dispose();
				}
			}

			// Token: 0x06002CE3 RID: 11491 RVA: 0x000A09B9 File Offset: 0x0009EBB9
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Flush()
			{
				this._out.Flush();
			}

			// Token: 0x06002CE4 RID: 11492 RVA: 0x000A09C6 File Offset: 0x0009EBC6
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(char value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CE5 RID: 11493 RVA: 0x000A09D4 File Offset: 0x0009EBD4
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(char[] buffer)
			{
				this._out.Write(buffer);
			}

			// Token: 0x06002CE6 RID: 11494 RVA: 0x000A09E2 File Offset: 0x0009EBE2
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(char[] buffer, int index, int count)
			{
				this._out.Write(buffer, index, count);
			}

			// Token: 0x06002CE7 RID: 11495 RVA: 0x000A09F2 File Offset: 0x0009EBF2
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(bool value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CE8 RID: 11496 RVA: 0x000A0A00 File Offset: 0x0009EC00
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(int value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CE9 RID: 11497 RVA: 0x000A0A0E File Offset: 0x0009EC0E
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(uint value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CEA RID: 11498 RVA: 0x000A0A1C File Offset: 0x0009EC1C
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(long value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CEB RID: 11499 RVA: 0x000A0A2A File Offset: 0x0009EC2A
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(ulong value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CEC RID: 11500 RVA: 0x000A0A38 File Offset: 0x0009EC38
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(float value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CED RID: 11501 RVA: 0x000A0A46 File Offset: 0x0009EC46
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(double value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CEE RID: 11502 RVA: 0x000A0A54 File Offset: 0x0009EC54
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(decimal value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CEF RID: 11503 RVA: 0x000A0A62 File Offset: 0x0009EC62
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CF0 RID: 11504 RVA: 0x000A0A70 File Offset: 0x0009EC70
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(object value)
			{
				this._out.Write(value);
			}

			// Token: 0x06002CF1 RID: 11505 RVA: 0x000A0A7E File Offset: 0x0009EC7E
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, object arg0)
			{
				this._out.Write(format, arg0);
			}

			// Token: 0x06002CF2 RID: 11506 RVA: 0x000A0A8D File Offset: 0x0009EC8D
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, object arg0, object arg1)
			{
				this._out.Write(format, arg0, arg1);
			}

			// Token: 0x06002CF3 RID: 11507 RVA: 0x000A0A9D File Offset: 0x0009EC9D
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, object arg0, object arg1, object arg2)
			{
				this._out.Write(format, arg0, arg1, arg2);
			}

			// Token: 0x06002CF4 RID: 11508 RVA: 0x000A0AAF File Offset: 0x0009ECAF
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void Write(string format, params object[] arg)
			{
				this._out.Write(format, arg);
			}

			// Token: 0x06002CF5 RID: 11509 RVA: 0x000A0ABE File Offset: 0x0009ECBE
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine()
			{
				this._out.WriteLine();
			}

			// Token: 0x06002CF6 RID: 11510 RVA: 0x000A0ACB File Offset: 0x0009ECCB
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(char value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002CF7 RID: 11511 RVA: 0x000A0AD9 File Offset: 0x0009ECD9
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(decimal value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002CF8 RID: 11512 RVA: 0x000A0AE7 File Offset: 0x0009ECE7
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(char[] buffer)
			{
				this._out.WriteLine(buffer);
			}

			// Token: 0x06002CF9 RID: 11513 RVA: 0x000A0AF5 File Offset: 0x0009ECF5
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(char[] buffer, int index, int count)
			{
				this._out.WriteLine(buffer, index, count);
			}

			// Token: 0x06002CFA RID: 11514 RVA: 0x000A0B05 File Offset: 0x0009ED05
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(bool value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002CFB RID: 11515 RVA: 0x000A0B13 File Offset: 0x0009ED13
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(int value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002CFC RID: 11516 RVA: 0x000A0B21 File Offset: 0x0009ED21
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(uint value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002CFD RID: 11517 RVA: 0x000A0B2F File Offset: 0x0009ED2F
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(long value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002CFE RID: 11518 RVA: 0x000A0B3D File Offset: 0x0009ED3D
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(ulong value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002CFF RID: 11519 RVA: 0x000A0B4B File Offset: 0x0009ED4B
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(float value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002D00 RID: 11520 RVA: 0x000A0B59 File Offset: 0x0009ED59
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(double value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002D01 RID: 11521 RVA: 0x000A0B67 File Offset: 0x0009ED67
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002D02 RID: 11522 RVA: 0x000A0B75 File Offset: 0x0009ED75
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(object value)
			{
				this._out.WriteLine(value);
			}

			// Token: 0x06002D03 RID: 11523 RVA: 0x000A0B83 File Offset: 0x0009ED83
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, object arg0)
			{
				this._out.WriteLine(format, arg0);
			}

			// Token: 0x06002D04 RID: 11524 RVA: 0x000A0B92 File Offset: 0x0009ED92
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, object arg0, object arg1)
			{
				this._out.WriteLine(format, arg0, arg1);
			}

			// Token: 0x06002D05 RID: 11525 RVA: 0x000A0BA2 File Offset: 0x0009EDA2
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, object arg0, object arg1, object arg2)
			{
				this._out.WriteLine(format, arg0, arg1, arg2);
			}

			// Token: 0x06002D06 RID: 11526 RVA: 0x000A0BB4 File Offset: 0x0009EDB4
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override void WriteLine(string format, params object[] arg)
			{
				this._out.WriteLine(format, arg);
			}

			// Token: 0x06002D07 RID: 11527 RVA: 0x0009FA8A File Offset: 0x0009DC8A
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteAsync(char value)
			{
				this.Write(value);
				return Task.CompletedTask;
			}

			// Token: 0x06002D08 RID: 11528 RVA: 0x0009FA98 File Offset: 0x0009DC98
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteAsync(string value)
			{
				this.Write(value);
				return Task.CompletedTask;
			}

			// Token: 0x06002D09 RID: 11529 RVA: 0x0009FAA6 File Offset: 0x0009DCA6
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteAsync(char[] buffer, int index, int count)
			{
				this.Write(buffer, index, count);
				return Task.CompletedTask;
			}

			// Token: 0x06002D0A RID: 11530 RVA: 0x0009FAB6 File Offset: 0x0009DCB6
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteLineAsync(char value)
			{
				this.WriteLine(value);
				return Task.CompletedTask;
			}

			// Token: 0x06002D0B RID: 11531 RVA: 0x0009FAC4 File Offset: 0x0009DCC4
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteLineAsync(string value)
			{
				this.WriteLine(value);
				return Task.CompletedTask;
			}

			// Token: 0x06002D0C RID: 11532 RVA: 0x0009FAD2 File Offset: 0x0009DCD2
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task WriteLineAsync(char[] buffer, int index, int count)
			{
				this.WriteLine(buffer, index, count);
				return Task.CompletedTask;
			}

			// Token: 0x06002D0D RID: 11533 RVA: 0x000A0BC3 File Offset: 0x0009EDC3
			[ComVisible(false)]
			[MethodImpl(MethodImplOptions.Synchronized)]
			public override Task FlushAsync()
			{
				this.Flush();
				return Task.CompletedTask;
			}

			// Token: 0x04001783 RID: 6019
			private TextWriter _out;
		}
	}
}
