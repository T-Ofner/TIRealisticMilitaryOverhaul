using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System
{
	// Token: 0x02000208 RID: 520
	public static class Console
	{
		// Token: 0x06001836 RID: 6198 RVA: 0x0005D924 File Offset: 0x0005BB24
		static Console()
		{
			if (Environment.IsRunningOnWindows)
			{
				try
				{
					Console.inputEncoding = Encoding.GetEncoding(Console.WindowsConsole.GetInputCodePage());
					Console.outputEncoding = Encoding.GetEncoding(Console.WindowsConsole.GetOutputCodePage());
					goto IL_008E;
				}
				catch
				{
					Console.inputEncoding = (Console.outputEncoding = Encoding.Default);
					goto IL_008E;
				}
			}
			int num = 0;
			EncodingHelper.InternalCodePage(ref num);
			if (num != -1 && ((num & 268435455) == 3 || (num & 268435456) != 0))
			{
				Console.inputEncoding = (Console.outputEncoding = EncodingHelper.UTF8Unmarked);
			}
			else
			{
				Console.inputEncoding = (Console.outputEncoding = Encoding.Default);
			}
			IL_008E:
			Console.SetupStreams(Console.inputEncoding, Console.outputEncoding);
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0005D9E0 File Offset: 0x0005BBE0
		private static void SetupStreams(Encoding inputEncoding, Encoding outputEncoding)
		{
			if (!Environment.IsRunningOnWindows && ConsoleDriver.IsConsole)
			{
				Console.stdin = new CStreamReader(Console.OpenStandardInput(0), inputEncoding);
				Console.stdout = TextWriter.Synchronized(new CStreamWriter(Console.OpenStandardOutput(0), outputEncoding, true)
				{
					AutoFlush = true
				});
				Console.stderr = TextWriter.Synchronized(new CStreamWriter(Console.OpenStandardError(0), outputEncoding, true)
				{
					AutoFlush = true
				});
			}
			else
			{
				Console.stdin = TextReader.Synchronized(new UnexceptionalStreamReader(Console.OpenStandardInput(0), inputEncoding));
				Console.stdout = TextWriter.Synchronized(new UnexceptionalStreamWriter(Console.OpenStandardOutput(0), outputEncoding)
				{
					AutoFlush = true
				});
				Console.stderr = TextWriter.Synchronized(new UnexceptionalStreamWriter(Console.OpenStandardError(0), outputEncoding)
				{
					AutoFlush = true
				});
			}
			GC.SuppressFinalize(Console.stdout);
			GC.SuppressFinalize(Console.stderr);
			GC.SuppressFinalize(Console.stdin);
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x0005DAB8 File Offset: 0x0005BCB8
		public static TextWriter Error
		{
			get
			{
				return Console.stderr;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x0005DABF File Offset: 0x0005BCBF
		public static TextWriter Out
		{
			get
			{
				return Console.stdout;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x0005DAC6 File Offset: 0x0005BCC6
		public static TextReader In
		{
			get
			{
				return Console.stdin;
			}
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0005DAD0 File Offset: 0x0005BCD0
		private static Stream Open(IntPtr handle, FileAccess access, int bufferSize)
		{
			Stream stream;
			try
			{
				stream = new FileStream(handle, access, false, bufferSize, false, true);
			}
			catch (IOException)
			{
				stream = Stream.Null;
			}
			return stream;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x0005DB08 File Offset: 0x0005BD08
		public static Stream OpenStandardError()
		{
			return Console.OpenStandardError(0);
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x0005DB10 File Offset: 0x0005BD10
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static Stream OpenStandardError(int bufferSize)
		{
			return Console.Open(MonoIO.ConsoleError, FileAccess.Write, bufferSize);
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x0005DB1E File Offset: 0x0005BD1E
		public static Stream OpenStandardInput()
		{
			return Console.OpenStandardInput(0);
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x0005DB26 File Offset: 0x0005BD26
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static Stream OpenStandardInput(int bufferSize)
		{
			return Console.Open(MonoIO.ConsoleInput, FileAccess.Read, bufferSize);
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0005DB34 File Offset: 0x0005BD34
		public static Stream OpenStandardOutput()
		{
			return Console.OpenStandardOutput(0);
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x0005DB3C File Offset: 0x0005BD3C
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public static Stream OpenStandardOutput(int bufferSize)
		{
			return Console.Open(MonoIO.ConsoleOutput, FileAccess.Write, bufferSize);
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x0005DB4A File Offset: 0x0005BD4A
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public static void SetError(TextWriter newError)
		{
			if (newError == null)
			{
				throw new ArgumentNullException("newError");
			}
			Console.stderr = newError;
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0005DB60 File Offset: 0x0005BD60
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public static void SetIn(TextReader newIn)
		{
			if (newIn == null)
			{
				throw new ArgumentNullException("newIn");
			}
			Console.stdin = newIn;
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x0005DB76 File Offset: 0x0005BD76
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public static void SetOut(TextWriter newOut)
		{
			if (newOut == null)
			{
				throw new ArgumentNullException("newOut");
			}
			Console.stdout = newOut;
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0005DB8C File Offset: 0x0005BD8C
		public static void Write(bool value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0005DB99 File Offset: 0x0005BD99
		public static void Write(char value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x0005DBA6 File Offset: 0x0005BDA6
		public static void Write(char[] buffer)
		{
			Console.stdout.Write(buffer);
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x0005DBB3 File Offset: 0x0005BDB3
		public static void Write(decimal value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x0005DBC0 File Offset: 0x0005BDC0
		public static void Write(double value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x0005DBCD File Offset: 0x0005BDCD
		public static void Write(int value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0005DBDA File Offset: 0x0005BDDA
		public static void Write(long value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0005DBE7 File Offset: 0x0005BDE7
		public static void Write(object value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0005DBF4 File Offset: 0x0005BDF4
		public static void Write(float value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x0005DC01 File Offset: 0x0005BE01
		public static void Write(string value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0005DC0E File Offset: 0x0005BE0E
		[CLSCompliant(false)]
		public static void Write(uint value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0005DC1B File Offset: 0x0005BE1B
		[CLSCompliant(false)]
		public static void Write(ulong value)
		{
			Console.stdout.Write(value);
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x0005DC28 File Offset: 0x0005BE28
		public static void Write(string format, object arg0)
		{
			Console.stdout.Write(format, arg0);
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x0005DC36 File Offset: 0x0005BE36
		public static void Write(string format, params object[] arg)
		{
			if (arg == null)
			{
				Console.stdout.Write(format);
				return;
			}
			Console.stdout.Write(format, arg);
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x0005DC53 File Offset: 0x0005BE53
		public static void Write(char[] buffer, int index, int count)
		{
			Console.stdout.Write(buffer, index, count);
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x0005DC62 File Offset: 0x0005BE62
		public static void Write(string format, object arg0, object arg1)
		{
			Console.stdout.Write(format, arg0, arg1);
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0005DC71 File Offset: 0x0005BE71
		public static void Write(string format, object arg0, object arg1, object arg2)
		{
			Console.stdout.Write(format, arg0, arg1, arg2);
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x0005DC84 File Offset: 0x0005BE84
		[CLSCompliant(false)]
		public static void Write(string format, object arg0, object arg1, object arg2, object arg3, __arglist)
		{
			ArgIterator argIterator = new ArgIterator(__arglist);
			int remainingCount = argIterator.GetRemainingCount();
			object[] array = new object[remainingCount + 4];
			array[0] = arg0;
			array[1] = arg1;
			array[2] = arg2;
			array[3] = arg3;
			for (int i = 0; i < remainingCount; i++)
			{
				TypedReference nextArg = argIterator.GetNextArg();
				array[i + 4] = TypedReference.ToObject(nextArg);
			}
			Console.stdout.Write(string.Format(format, array));
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0005DCEE File Offset: 0x0005BEEE
		public static void WriteLine()
		{
			Console.stdout.WriteLine();
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0005DCFA File Offset: 0x0005BEFA
		public static void WriteLine(bool value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0005DD07 File Offset: 0x0005BF07
		public static void WriteLine(char value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0005DD14 File Offset: 0x0005BF14
		public static void WriteLine(char[] buffer)
		{
			Console.stdout.WriteLine(buffer);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0005DD21 File Offset: 0x0005BF21
		public static void WriteLine(decimal value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0005DD2E File Offset: 0x0005BF2E
		public static void WriteLine(double value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0005DD3B File Offset: 0x0005BF3B
		public static void WriteLine(int value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0005DD48 File Offset: 0x0005BF48
		public static void WriteLine(long value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0005DD55 File Offset: 0x0005BF55
		public static void WriteLine(object value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0005DD62 File Offset: 0x0005BF62
		public static void WriteLine(float value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0005DD6F File Offset: 0x0005BF6F
		public static void WriteLine(string value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0005DD7C File Offset: 0x0005BF7C
		[CLSCompliant(false)]
		public static void WriteLine(uint value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0005DD89 File Offset: 0x0005BF89
		[CLSCompliant(false)]
		public static void WriteLine(ulong value)
		{
			Console.stdout.WriteLine(value);
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0005DD96 File Offset: 0x0005BF96
		public static void WriteLine(string format, object arg0)
		{
			Console.stdout.WriteLine(format, arg0);
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0005DDA4 File Offset: 0x0005BFA4
		public static void WriteLine(string format, params object[] arg)
		{
			if (arg == null)
			{
				Console.stdout.WriteLine(format);
				return;
			}
			Console.stdout.WriteLine(format, arg);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0005DDC1 File Offset: 0x0005BFC1
		public static void WriteLine(char[] buffer, int index, int count)
		{
			Console.stdout.WriteLine(buffer, index, count);
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0005DDD0 File Offset: 0x0005BFD0
		public static void WriteLine(string format, object arg0, object arg1)
		{
			Console.stdout.WriteLine(format, arg0, arg1);
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0005DDDF File Offset: 0x0005BFDF
		public static void WriteLine(string format, object arg0, object arg1, object arg2)
		{
			Console.stdout.WriteLine(format, arg0, arg1, arg2);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0005DDF0 File Offset: 0x0005BFF0
		[CLSCompliant(false)]
		public static void WriteLine(string format, object arg0, object arg1, object arg2, object arg3, __arglist)
		{
			ArgIterator argIterator = new ArgIterator(__arglist);
			int remainingCount = argIterator.GetRemainingCount();
			object[] array = new object[remainingCount + 4];
			array[0] = arg0;
			array[1] = arg1;
			array[2] = arg2;
			array[3] = arg3;
			for (int i = 0; i < remainingCount; i++)
			{
				TypedReference nextArg = argIterator.GetNextArg();
				array[i + 4] = TypedReference.ToObject(nextArg);
			}
			Console.stdout.WriteLine(string.Format(format, array));
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0005DE5A File Offset: 0x0005C05A
		public static int Read()
		{
			if (Console.stdin is CStreamReader && ConsoleDriver.IsConsole)
			{
				return ConsoleDriver.Read();
			}
			return Console.stdin.Read();
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0005DE7F File Offset: 0x0005C07F
		public static string ReadLine()
		{
			if (Console.stdin is CStreamReader && ConsoleDriver.IsConsole)
			{
				return ConsoleDriver.ReadLine();
			}
			return Console.stdin.ReadLine();
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x0005DEA4 File Offset: 0x0005C0A4
		// (set) Token: 0x0600186D RID: 6253 RVA: 0x0005DEAB File Offset: 0x0005C0AB
		public static Encoding InputEncoding
		{
			get
			{
				return Console.inputEncoding;
			}
			set
			{
				Console.inputEncoding = value;
				Console.SetupStreams(Console.inputEncoding, Console.outputEncoding);
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x0005DEC2 File Offset: 0x0005C0C2
		// (set) Token: 0x0600186F RID: 6255 RVA: 0x0005DEC9 File Offset: 0x0005C0C9
		public static Encoding OutputEncoding
		{
			get
			{
				return Console.outputEncoding;
			}
			set
			{
				Console.outputEncoding = value;
				Console.SetupStreams(Console.inputEncoding, Console.outputEncoding);
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x0005DEE0 File Offset: 0x0005C0E0
		// (set) Token: 0x06001871 RID: 6257 RVA: 0x0005DEE7 File Offset: 0x0005C0E7
		public static ConsoleColor BackgroundColor
		{
			get
			{
				return ConsoleDriver.BackgroundColor;
			}
			set
			{
				ConsoleDriver.BackgroundColor = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x0005DEEF File Offset: 0x0005C0EF
		// (set) Token: 0x06001873 RID: 6259 RVA: 0x0005DEF6 File Offset: 0x0005C0F6
		public static int BufferHeight
		{
			get
			{
				return ConsoleDriver.BufferHeight;
			}
			[MonoLimitation("Implemented only on Windows")]
			set
			{
				ConsoleDriver.BufferHeight = value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x0005DEFE File Offset: 0x0005C0FE
		// (set) Token: 0x06001875 RID: 6261 RVA: 0x0005DF05 File Offset: 0x0005C105
		public static int BufferWidth
		{
			get
			{
				return ConsoleDriver.BufferWidth;
			}
			[MonoLimitation("Implemented only on Windows")]
			set
			{
				ConsoleDriver.BufferWidth = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x0005DF0D File Offset: 0x0005C10D
		[MonoLimitation("Implemented only on Windows")]
		public static bool CapsLock
		{
			get
			{
				return ConsoleDriver.CapsLock;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x0005DF14 File Offset: 0x0005C114
		// (set) Token: 0x06001878 RID: 6264 RVA: 0x0005DF1B File Offset: 0x0005C11B
		public static int CursorLeft
		{
			get
			{
				return ConsoleDriver.CursorLeft;
			}
			set
			{
				ConsoleDriver.CursorLeft = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x0005DF23 File Offset: 0x0005C123
		// (set) Token: 0x0600187A RID: 6266 RVA: 0x0005DF2A File Offset: 0x0005C12A
		public static int CursorTop
		{
			get
			{
				return ConsoleDriver.CursorTop;
			}
			set
			{
				ConsoleDriver.CursorTop = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x0005DF32 File Offset: 0x0005C132
		// (set) Token: 0x0600187C RID: 6268 RVA: 0x0005DF39 File Offset: 0x0005C139
		public static int CursorSize
		{
			get
			{
				return ConsoleDriver.CursorSize;
			}
			set
			{
				ConsoleDriver.CursorSize = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x0005DF41 File Offset: 0x0005C141
		// (set) Token: 0x0600187E RID: 6270 RVA: 0x0005DF48 File Offset: 0x0005C148
		public static bool CursorVisible
		{
			get
			{
				return ConsoleDriver.CursorVisible;
			}
			set
			{
				ConsoleDriver.CursorVisible = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x0005DF50 File Offset: 0x0005C150
		// (set) Token: 0x06001880 RID: 6272 RVA: 0x0005DF57 File Offset: 0x0005C157
		public static ConsoleColor ForegroundColor
		{
			get
			{
				return ConsoleDriver.ForegroundColor;
			}
			set
			{
				ConsoleDriver.ForegroundColor = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x0005DF5F File Offset: 0x0005C15F
		public static bool KeyAvailable
		{
			get
			{
				return ConsoleDriver.KeyAvailable;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x0005DF66 File Offset: 0x0005C166
		public static int LargestWindowHeight
		{
			get
			{
				return ConsoleDriver.LargestWindowHeight;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x0005DF6D File Offset: 0x0005C16D
		public static int LargestWindowWidth
		{
			get
			{
				return ConsoleDriver.LargestWindowWidth;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x0005DF74 File Offset: 0x0005C174
		[MonoLimitation("Only works on windows")]
		public static bool NumberLock
		{
			get
			{
				return ConsoleDriver.NumberLock;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x0005DF7B File Offset: 0x0005C17B
		// (set) Token: 0x06001886 RID: 6278 RVA: 0x0005DF82 File Offset: 0x0005C182
		public static string Title
		{
			get
			{
				return ConsoleDriver.Title;
			}
			set
			{
				ConsoleDriver.Title = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x0005DF8A File Offset: 0x0005C18A
		// (set) Token: 0x06001888 RID: 6280 RVA: 0x0005DF91 File Offset: 0x0005C191
		public static bool TreatControlCAsInput
		{
			get
			{
				return ConsoleDriver.TreatControlCAsInput;
			}
			set
			{
				ConsoleDriver.TreatControlCAsInput = value;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x0005DF99 File Offset: 0x0005C199
		// (set) Token: 0x0600188A RID: 6282 RVA: 0x0005DFA0 File Offset: 0x0005C1A0
		[MonoLimitation("Only works on windows")]
		public static int WindowHeight
		{
			get
			{
				return ConsoleDriver.WindowHeight;
			}
			set
			{
				ConsoleDriver.WindowHeight = value;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x0005DFA8 File Offset: 0x0005C1A8
		// (set) Token: 0x0600188C RID: 6284 RVA: 0x0005DFAF File Offset: 0x0005C1AF
		[MonoLimitation("Only works on windows")]
		public static int WindowLeft
		{
			get
			{
				return ConsoleDriver.WindowLeft;
			}
			set
			{
				ConsoleDriver.WindowLeft = value;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x0005DFB7 File Offset: 0x0005C1B7
		// (set) Token: 0x0600188E RID: 6286 RVA: 0x0005DFBE File Offset: 0x0005C1BE
		[MonoLimitation("Only works on windows")]
		public static int WindowTop
		{
			get
			{
				return ConsoleDriver.WindowTop;
			}
			set
			{
				ConsoleDriver.WindowTop = value;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x0005DFC6 File Offset: 0x0005C1C6
		// (set) Token: 0x06001890 RID: 6288 RVA: 0x0005DFCD File Offset: 0x0005C1CD
		[MonoLimitation("Only works on windows")]
		public static int WindowWidth
		{
			get
			{
				return ConsoleDriver.WindowWidth;
			}
			set
			{
				ConsoleDriver.WindowWidth = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x0005DFD5 File Offset: 0x0005C1D5
		public static bool IsErrorRedirected
		{
			get
			{
				return ConsoleDriver.IsErrorRedirected;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x0005DFDC File Offset: 0x0005C1DC
		public static bool IsOutputRedirected
		{
			get
			{
				return ConsoleDriver.IsOutputRedirected;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x0005DFE3 File Offset: 0x0005C1E3
		public static bool IsInputRedirected
		{
			get
			{
				return ConsoleDriver.IsInputRedirected;
			}
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x0005DFEA File Offset: 0x0005C1EA
		public static void Beep()
		{
			Console.Beep(1000, 500);
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x0005DFFB File Offset: 0x0005C1FB
		public static void Beep(int frequency, int duration)
		{
			if (frequency < 37 || frequency > 32767)
			{
				throw new ArgumentOutOfRangeException("frequency");
			}
			if (duration <= 0)
			{
				throw new ArgumentOutOfRangeException("duration");
			}
			ConsoleDriver.Beep(frequency, duration);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x0005E02B File Offset: 0x0005C22B
		public static void Clear()
		{
			ConsoleDriver.Clear();
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x0005E032 File Offset: 0x0005C232
		[MonoLimitation("Implemented only on Windows")]
		public static void MoveBufferArea(int sourceLeft, int sourceTop, int sourceWidth, int sourceHeight, int targetLeft, int targetTop)
		{
			ConsoleDriver.MoveBufferArea(sourceLeft, sourceTop, sourceWidth, sourceHeight, targetLeft, targetTop);
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x0005E044 File Offset: 0x0005C244
		[MonoLimitation("Implemented only on Windows")]
		public static void MoveBufferArea(int sourceLeft, int sourceTop, int sourceWidth, int sourceHeight, int targetLeft, int targetTop, char sourceChar, ConsoleColor sourceForeColor, ConsoleColor sourceBackColor)
		{
			ConsoleDriver.MoveBufferArea(sourceLeft, sourceTop, sourceWidth, sourceHeight, targetLeft, targetTop, sourceChar, sourceForeColor, sourceBackColor);
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0005E064 File Offset: 0x0005C264
		public static ConsoleKeyInfo ReadKey()
		{
			return Console.ReadKey(false);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0005E06C File Offset: 0x0005C26C
		public static ConsoleKeyInfo ReadKey(bool intercept)
		{
			return ConsoleDriver.ReadKey(intercept);
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0005E074 File Offset: 0x0005C274
		public static void ResetColor()
		{
			ConsoleDriver.ResetColor();
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x0005E07B File Offset: 0x0005C27B
		[MonoLimitation("Only works on windows")]
		public static void SetBufferSize(int width, int height)
		{
			ConsoleDriver.SetBufferSize(width, height);
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0005E084 File Offset: 0x0005C284
		public static void SetCursorPosition(int left, int top)
		{
			ConsoleDriver.SetCursorPosition(left, top);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x0005E08D File Offset: 0x0005C28D
		public static void SetWindowPosition(int left, int top)
		{
			ConsoleDriver.SetWindowPosition(left, top);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x0005E096 File Offset: 0x0005C296
		public static void SetWindowSize(int width, int height)
		{
			ConsoleDriver.SetWindowSize(width, height);
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060018A0 RID: 6304 RVA: 0x0005E09F File Offset: 0x0005C29F
		// (remove) Token: 0x060018A1 RID: 6305 RVA: 0x0005E0D5 File Offset: 0x0005C2D5
		public static event ConsoleCancelEventHandler CancelKeyPress
		{
			add
			{
				if (!ConsoleDriver.Initialized)
				{
					ConsoleDriver.Init();
				}
				Console.cancel_event = (ConsoleCancelEventHandler)Delegate.Combine(Console.cancel_event, value);
				if (Environment.IsRunningOnWindows && !Console.WindowsConsole.ctrlHandlerAdded)
				{
					Console.WindowsConsole.AddCtrlHandler();
				}
			}
			remove
			{
				if (!ConsoleDriver.Initialized)
				{
					ConsoleDriver.Init();
				}
				Console.cancel_event = (ConsoleCancelEventHandler)Delegate.Remove(Console.cancel_event, value);
				if (Console.cancel_event == null && Environment.IsRunningOnWindows && Console.WindowsConsole.ctrlHandlerAdded)
				{
					Console.WindowsConsole.RemoveCtrlHandler();
				}
			}
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0005E114 File Offset: 0x0005C314
		internal static void DoConsoleCancelEvent()
		{
			bool flag = true;
			if (Console.cancel_event != null)
			{
				ConsoleCancelEventArgs e = new ConsoleCancelEventArgs(ConsoleSpecialKey.ControlC);
				foreach (ConsoleCancelEventHandler consoleCancelEventHandler in Console.cancel_event.GetInvocationList())
				{
					try
					{
						consoleCancelEventHandler(null, e);
					}
					catch
					{
					}
				}
				flag = !e.Cancel;
			}
			if (flag)
			{
				Environment.Exit(58);
			}
		}

		// Token: 0x04000C81 RID: 3201
		internal static TextWriter stdout;

		// Token: 0x04000C82 RID: 3202
		private static TextWriter stderr;

		// Token: 0x04000C83 RID: 3203
		private static TextReader stdin;

		// Token: 0x04000C84 RID: 3204
		private static Encoding inputEncoding;

		// Token: 0x04000C85 RID: 3205
		private static Encoding outputEncoding;

		// Token: 0x04000C86 RID: 3206
		private static ConsoleCancelEventHandler cancel_event;

		// Token: 0x04000C87 RID: 3207
		private static readonly Console.InternalCancelHandler cancel_handler = new Console.InternalCancelHandler(Console.DoConsoleCancelEvent);

		// Token: 0x02000209 RID: 521
		private class WindowsConsole
		{
			// Token: 0x060018A3 RID: 6307
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			private static extern int GetConsoleCP();

			// Token: 0x060018A4 RID: 6308
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			private static extern int GetConsoleOutputCP();

			// Token: 0x060018A5 RID: 6309
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			private static extern bool SetConsoleCtrlHandler(Console.WindowsConsole.WindowsCancelHandler handler, bool addHandler);

			// Token: 0x060018A6 RID: 6310 RVA: 0x0005E188 File Offset: 0x0005C388
			private static bool DoWindowsConsoleCancelEvent(int keyCode)
			{
				if (keyCode == 0)
				{
					Console.DoConsoleCancelEvent();
				}
				return keyCode == 0;
			}

			// Token: 0x060018A7 RID: 6311 RVA: 0x0005E196 File Offset: 0x0005C396
			[MethodImpl(MethodImplOptions.NoInlining)]
			public static int GetInputCodePage()
			{
				return Console.WindowsConsole.GetConsoleCP();
			}

			// Token: 0x060018A8 RID: 6312 RVA: 0x0005E19D File Offset: 0x0005C39D
			[MethodImpl(MethodImplOptions.NoInlining)]
			public static int GetOutputCodePage()
			{
				return Console.WindowsConsole.GetConsoleOutputCP();
			}

			// Token: 0x060018A9 RID: 6313 RVA: 0x0005E1A4 File Offset: 0x0005C3A4
			public static void AddCtrlHandler()
			{
				Console.WindowsConsole.SetConsoleCtrlHandler(Console.WindowsConsole.cancelHandler, true);
				Console.WindowsConsole.ctrlHandlerAdded = true;
			}

			// Token: 0x060018AA RID: 6314 RVA: 0x0005E1B8 File Offset: 0x0005C3B8
			public static void RemoveCtrlHandler()
			{
				Console.WindowsConsole.SetConsoleCtrlHandler(Console.WindowsConsole.cancelHandler, false);
				Console.WindowsConsole.ctrlHandlerAdded = false;
			}

			// Token: 0x04000C88 RID: 3208
			public static bool ctrlHandlerAdded = false;

			// Token: 0x04000C89 RID: 3209
			private static Console.WindowsConsole.WindowsCancelHandler cancelHandler = new Console.WindowsConsole.WindowsCancelHandler(Console.WindowsConsole.DoWindowsConsoleCancelEvent);

			// Token: 0x0200020A RID: 522
			// (Invoke) Token: 0x060018AE RID: 6318
			private delegate bool WindowsCancelHandler(int keyCode);
		}

		// Token: 0x0200020B RID: 523
		// (Invoke) Token: 0x060018B2 RID: 6322
		private delegate void InternalCancelHandler();
	}
}
