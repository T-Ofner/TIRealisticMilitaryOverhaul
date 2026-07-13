using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using MonoMod.Utils;

namespace MonoMod.Logs
{
	// Token: 0x020007ED RID: 2029
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DebugLog
	{
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x00084C15 File Offset: 0x00082E15
		public static bool IsFinalizing
		{
			get
			{
				return Environment.HasShutdownStarted || AppDomain.CurrentDomain.IsFinalizingForUnload();
			}
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x00084C2C File Offset: 0x00082E2C
		private DebugLog.LogMessage MakeMessage(string source, DateTime time, LogLevel level, string formatted, [Nullable(0)] global::System.ReadOnlyMemory<MessageHole> holes)
		{
			try
			{
				if (this.replayQueue == null && !DebugLog.IsFinalizing)
				{
					WeakReference<DebugLog.LogMessage> weakReference;
					while (DebugLog.messageObjectCache.TryTake(out weakReference))
					{
						DebugLog.LogMessage logMessage;
						if (weakReference.TryGetTarget(out logMessage))
						{
							logMessage.Init(source, time, level, formatted, holes);
							DebugLog.weakRefCache.Add(weakReference);
							return logMessage;
						}
						DebugLog.weakRefCache.Add(weakReference);
					}
				}
			}
			catch
			{
			}
			return new DebugLog.LogMessage(source, time, level, formatted, holes);
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x00084CAC File Offset: 0x00082EAC
		private void ReturnMessage(DebugLog.LogMessage message)
		{
			message.Clear();
			try
			{
				if (this.replayQueue == null && !DebugLog.IsFinalizing)
				{
					WeakReference<DebugLog.LogMessage> weakReference;
					if (DebugLog.weakRefCache.TryTake(out weakReference))
					{
						weakReference.SetTarget(message);
						DebugLog.messageObjectCache.Add(weakReference);
					}
					else
					{
						DebugLog.messageObjectCache.Add(new WeakReference<DebugLog.LogMessage>(message));
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x0600264D RID: 9805 RVA: 0x00084D18 File Offset: 0x00082F18
		public static bool IsWritingLog
		{
			get
			{
				return DebugLog.Instance.ShouldLog;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x00084D24 File Offset: 0x00082F24
		internal bool AlwaysLog
		{
			get
			{
				return this.replayQueue != null || Debugger.IsAttached;
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x00084D35 File Offset: 0x00082F35
		internal bool ShouldLog
		{
			get
			{
				return this.subscriptions.ActiveLevels != LogLevelFilter.None || this.AlwaysLog;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x00084D4C File Offset: 0x00082F4C
		internal bool RecordHoles
		{
			get
			{
				return this.recordHoles || this.subscriptions.DetailLevels != LogLevelFilter.None;
			}
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x00084D6C File Offset: 0x00082F6C
		private void PostMessage(DebugLog.LogMessage message)
		{
			if (Debugger.IsAttached)
			{
				try
				{
					int level = (int)message.Level;
					string source = message.Source;
					FormatInterpolatedStringHandler formatInterpolatedStringHandler = new FormatInterpolatedStringHandler(6, 3);
					formatInterpolatedStringHandler.AppendLiteral("[");
					formatInterpolatedStringHandler.AppendFormatted(message.Source);
					formatInterpolatedStringHandler.AppendLiteral("] ");
					formatInterpolatedStringHandler.AppendFormatted(message.Level.FastToString(null));
					formatInterpolatedStringHandler.AppendLiteral(": ");
					formatInterpolatedStringHandler.AppendFormatted(message.FormattedMessage);
					formatInterpolatedStringHandler.AppendLiteral("\n");
					Debugger.Log(level, source, DebugFormatter.Format(ref formatInterpolatedStringHandler));
				}
				catch
				{
				}
			}
			try
			{
				DebugLog.LevelSubscriptions levelSubscriptions = this.subscriptions;
				int level2 = (int)message.Level;
				DebugLog.OnLogMessage onLogMessage = levelSubscriptions.SimpleRegs[level2];
				if (onLogMessage != null)
				{
					message.ReportTo(onLogMessage);
				}
				DebugLog.OnLogMessageDetailed onLogMessageDetailed = levelSubscriptions.DetailedRegs[level2];
				if (onLogMessageDetailed != null)
				{
					message.ReportTo(onLogMessageDetailed);
				}
				if (!DebugLog.IsFinalizing)
				{
					ConcurrentQueue<DebugLog.LogMessage> concurrentQueue = this.replayQueue;
					if (concurrentQueue != null)
					{
						concurrentQueue.Enqueue(message);
						while (concurrentQueue.Count > this.replayQueueLength)
						{
							DebugLog.LogMessage logMessage;
							if (!concurrentQueue.TryDequeue(out logMessage))
							{
								break;
							}
						}
					}
					else
					{
						this.ReturnMessage(message);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x00084E98 File Offset: 0x00083098
		internal bool ShouldLogLevel(LogLevel level)
		{
			return ((1 << (int)level) & (int)this.subscriptions.ActiveLevels) != 0 || (((1 << (int)level) & (int)this.globalFilter) != 0 && this.AlwaysLog);
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x00084EC7 File Offset: 0x000830C7
		internal bool ShouldLevelRecordHoles(LogLevel level)
		{
			return this.recordHoles || ((1 << (int)level) & (int)this.subscriptions.DetailLevels) != 0;
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x00084EEC File Offset: 0x000830EC
		public void Write(string source, DateTime time, LogLevel level, string message)
		{
			if (!this.ShouldLogLevel(level))
			{
				return;
			}
			this.PostMessage(this.MakeMessage(source, time, level, message, default(global::System.ReadOnlyMemory<MessageHole>)));
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x00084F20 File Offset: 0x00083120
		public void Write(string source, DateTime time, LogLevel level, [InterpolatedStringHandlerArgument("level")] ref DebugLogInterpolatedStringHandler message)
		{
			if (!message.enabled)
			{
				return;
			}
			if (!this.ShouldLogLevel(level))
			{
				return;
			}
			global::System.ReadOnlyMemory<MessageHole> readOnlyMemory;
			string text = message.ToStringAndClear(out readOnlyMemory);
			this.PostMessage(this.MakeMessage(source, time, level, text, readOnlyMemory));
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x00084F5C File Offset: 0x0008315C
		internal void LogCore(string source, LogLevel level, string message)
		{
			if (!this.ShouldLogLevel(level))
			{
				return;
			}
			this.Write(source, DateTime.UtcNow, level, message);
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x00084F76 File Offset: 0x00083176
		internal void LogCore(string source, LogLevel level, [InterpolatedStringHandlerArgument("level")] ref DebugLogInterpolatedStringHandler message)
		{
			if (!message.enabled)
			{
				return;
			}
			if (!this.ShouldLogLevel(level))
			{
				return;
			}
			this.Write(source, DateTime.UtcNow, level, ref message);
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x00084F9C File Offset: 0x0008319C
		public static void Log(string source, LogLevel level, string message)
		{
			DebugLog instance = DebugLog.Instance;
			if (!instance.ShouldLogLevel(level))
			{
				return;
			}
			instance.Write(source, DateTime.UtcNow, level, message);
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x00084FC8 File Offset: 0x000831C8
		public static void Log(string source, LogLevel level, [InterpolatedStringHandlerArgument("level")] ref DebugLogInterpolatedStringHandler message)
		{
			DebugLog instance = DebugLog.Instance;
			if (!message.enabled)
			{
				return;
			}
			if (!instance.ShouldLogLevel(level))
			{
				return;
			}
			instance.Write(source, DateTime.UtcNow, level, ref message);
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x00084FFC File Offset: 0x000831FC
		[return: Nullable(new byte[] { 2, 1 })]
		private static string[] GetListEnvVar(string text)
		{
			string text2 = text.Trim();
			if (string.IsNullOrEmpty(text2))
			{
				return null;
			}
			string[] array = text2.Split(DebugLog.listEnvSeparator, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return array;
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x00085044 File Offset: 0x00083244
		private DebugLog()
		{
			bool flag;
			this.recordHoles = Switches.TryGetSwitchEnabled("LogRecordHoles", out flag) && flag;
			this.replayQueueLength = 0;
			object obj;
			if (Switches.TryGetSwitchValue("LogReplayQueueLength", out obj))
			{
				this.replayQueueLength = (obj as int?).GetValueOrDefault();
			}
			if (Switches.TryGetSwitchEnabled("LogSpam", out flag) && flag)
			{
				this.globalFilter |= LogLevelFilter.Spam;
			}
			if (this.replayQueueLength > 0)
			{
				this.replayQueue = new ConcurrentQueue<DebugLog.LogMessage>();
			}
			string text = (Switches.TryGetSwitchValue("LogToFile", out obj) ? (obj as string) : null);
			string[] array = null;
			if (Switches.TryGetSwitchValue("LogToFileFilter", out obj))
			{
				string[] array2 = obj as string[];
				string[] array3;
				if (array2 == null)
				{
					string text2 = obj as string;
					if (text2 == null)
					{
						array3 = null;
					}
					else
					{
						array3 = DebugLog.GetListEnvVar(text2);
					}
				}
				else
				{
					array3 = array2;
				}
				array = array3;
			}
			if (text != null)
			{
				this.TryInitializeLogToFile(text, array, this.globalFilter);
			}
			if (Switches.TryGetSwitchEnabled("LogInMemory", out flag) && flag)
			{
				this.TryInitializeMemoryLog(this.globalFilter);
			}
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x00085168 File Offset: 0x00083368
		private void TryInitializeLogToFile(string file, [Nullable(new byte[] { 2, 1 })] string[] sourceFilter, LogLevelFilter filter)
		{
			try
			{
				StringComparer comparer = StringComparerEx.FromComparison(StringComparison.OrdinalIgnoreCase);
				if (sourceFilter != null)
				{
					Array.Sort<string>(sourceFilter, comparer);
				}
				object sync = new object();
				TextWriter writer;
				if (file == "-")
				{
					writer = Console.Out;
				}
				else
				{
					FileStream fileStream = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.Write);
					writer = new StreamWriter(fileStream, Encoding.UTF8)
					{
						AutoFlush = true
					};
				}
				this.SubscribeCore(filter, delegate(string source, DateTime time, LogLevel level, string msg)
				{
					if (sourceFilter != null && sourceFilter.AsSpan<string>().BinarySearch(source, comparer) < 0)
					{
						return;
					}
					DateTime dateTime = time.ToLocalTime();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 4);
					defaultInterpolatedStringHandler.AppendLiteral("[");
					defaultInterpolatedStringHandler.AppendFormatted(source);
					defaultInterpolatedStringHandler.AppendLiteral("](");
					defaultInterpolatedStringHandler.AppendFormatted<DateTime>(dateTime);
					defaultInterpolatedStringHandler.AppendLiteral(") ");
					defaultInterpolatedStringHandler.AppendFormatted(level.FastToString(null));
					defaultInterpolatedStringHandler.AppendLiteral(": ");
					defaultInterpolatedStringHandler.AppendFormatted(msg);
					string text = defaultInterpolatedStringHandler.ToStringAndClear();
					object sync2 = sync;
					lock (sync2)
					{
						writer.WriteLine(text);
					}
				});
			}
			catch (Exception ex)
			{
				LogLevel logLevel = LogLevel.Error;
				LogLevel logLevel2 = logLevel;
				bool flag;
				DebugLogInterpolatedStringHandler debugLogInterpolatedStringHandler = new DebugLogInterpolatedStringHandler(61, 1, logLevel, out flag);
				if (flag)
				{
					debugLogInterpolatedStringHandler.AppendLiteral("Exception while trying to initialize writing logs to a file: ");
					debugLogInterpolatedStringHandler.AppendFormatted<Exception>(ex);
				}
				DebugLog.Instance.LogCore("DebugLog", logLevel2, ref debugLogInterpolatedStringHandler);
			}
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x00085254 File Offset: 0x00083454
		private void TryInitializeMemoryLog(LogLevelFilter filter)
		{
			try
			{
				DebugLog.memlogPos = 0;
				DebugLog.memlog = new byte[4096];
				object sync = new object();
				Encoding utf = Encoding.UTF8;
				this.SubscribeCore(filter, delegate(string source, DateTime time, LogLevel level, string msg)
				{
					byte b = (byte)level;
					long ticks = time.Ticks;
					if (source.Length > 255)
					{
						source = source.Substring(0, 255);
					}
					byte b2 = (byte)source.Length;
					int length = msg.Length;
					int num = (int)(14 + b2 * 2) + length * 2;
					object sync2 = sync;
					lock (sync2)
					{
						if (DebugLog.memlog.Length - DebugLog.memlogPos < num)
						{
							int num2 = DebugLog.memlog.Length * 4;
							while (num2 - DebugLog.memlogPos < num)
							{
								num2 *= 4;
							}
							Array.Resize<byte>(ref DebugLog.memlog, num2);
						}
						ref byte reference = ref MemoryMarshal.GetReference<byte>(DebugLog.memlog.AsSpan<byte>().Slice(DebugLog.memlogPos));
						int num3 = 0;
						Unsafe.WriteUnaligned<byte>(Unsafe.Add<byte>(ref reference, num3), b);
						num3++;
						Unsafe.WriteUnaligned<long>(Unsafe.Add<byte>(ref reference, num3), ticks);
						num3 += 8;
						Unsafe.WriteUnaligned<byte>(Unsafe.Add<byte>(ref reference, num3), b2);
						num3++;
						Unsafe.CopyBlock(Unsafe.Add<byte>(ref reference, num3), Unsafe.As<char, byte>(MemoryMarshal.GetReference<char>(source.AsSpan())), (uint)(b2 * 2));
						num3 += (int)(b2 * 2);
						Unsafe.WriteUnaligned<int>(Unsafe.Add<byte>(ref reference, num3), length);
						num3 += 4;
						Unsafe.CopyBlock(Unsafe.Add<byte>(ref reference, num3), Unsafe.As<char, byte>(MemoryMarshal.GetReference<char>(msg.AsSpan())), (uint)(length * 2));
						num3 += length * 2;
						DebugLog.memlogPos += num3;
					}
				});
			}
			catch (Exception ex)
			{
				LogLevel logLevel = LogLevel.Error;
				LogLevel logLevel2 = logLevel;
				bool flag;
				DebugLogInterpolatedStringHandler debugLogInterpolatedStringHandler = new DebugLogInterpolatedStringHandler(45, 1, logLevel, out flag);
				if (flag)
				{
					debugLogInterpolatedStringHandler.AppendLiteral("Exception while initializing the memory log: ");
					debugLogInterpolatedStringHandler.AppendFormatted<Exception>(ex);
				}
				DebugLog.Instance.LogCore("DebugLog", logLevel2, ref debugLogInterpolatedStringHandler);
			}
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x000852F4 File Offset: 0x000834F4
		private void MaybeReplayTo(LogLevelFilter filter, DebugLog.OnLogMessage del)
		{
			if (this.replayQueue == null || filter == LogLevelFilter.None)
			{
				return;
			}
			foreach (DebugLog.LogMessage logMessage in this.replayQueue.ToArray())
			{
				if (((1 << (int)logMessage.Level) & (int)filter) != 0)
				{
					logMessage.ReportTo(del);
				}
			}
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x00085344 File Offset: 0x00083544
		private void MaybeReplayTo(LogLevelFilter filter, DebugLog.OnLogMessageDetailed del)
		{
			if (this.replayQueue == null || filter == LogLevelFilter.None)
			{
				return;
			}
			foreach (DebugLog.LogMessage logMessage in this.replayQueue.ToArray())
			{
				if (((1 << (int)logMessage.Level) & (int)filter) != 0)
				{
					logMessage.ReportTo(del);
				}
			}
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x00085391 File Offset: 0x00083591
		public static IDisposable Subscribe(LogLevelFilter filter, DebugLog.OnLogMessage value)
		{
			return DebugLog.Instance.SubscribeCore(filter, value);
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x000853A0 File Offset: 0x000835A0
		private IDisposable SubscribeCore(LogLevelFilter filter, DebugLog.OnLogMessage value)
		{
			DebugLog.LevelSubscriptions levelSubscriptions;
			DebugLog.LevelSubscriptions levelSubscriptions2;
			do
			{
				levelSubscriptions = this.subscriptions;
				levelSubscriptions2 = levelSubscriptions.AddSimple(filter, value);
			}
			while (Interlocked.CompareExchange<DebugLog.LevelSubscriptions>(ref this.subscriptions, levelSubscriptions2, levelSubscriptions) != levelSubscriptions);
			this.MaybeReplayTo(filter, value);
			return new DebugLog.LogSubscriptionSimple(this, value, filter);
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x000853DD File Offset: 0x000835DD
		public static IDisposable Subscribe(LogLevelFilter filter, DebugLog.OnLogMessageDetailed value)
		{
			return DebugLog.Instance.SubscribeCore(filter, value);
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x000853EC File Offset: 0x000835EC
		private IDisposable SubscribeCore(LogLevelFilter filter, DebugLog.OnLogMessageDetailed value)
		{
			DebugLog.LevelSubscriptions levelSubscriptions;
			DebugLog.LevelSubscriptions levelSubscriptions2;
			do
			{
				levelSubscriptions = this.subscriptions;
				levelSubscriptions2 = levelSubscriptions.AddDetailed(filter, value);
			}
			while (Interlocked.CompareExchange<DebugLog.LevelSubscriptions>(ref this.subscriptions, levelSubscriptions2, levelSubscriptions) != levelSubscriptions);
			this.MaybeReplayTo(filter, value);
			return new DebugLog.LogSubscriptionDetailed(this, value, filter);
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06002664 RID: 9828 RVA: 0x0008542C File Offset: 0x0008362C
		// (remove) Token: 0x06002665 RID: 9829 RVA: 0x00085474 File Offset: 0x00083674
		public static event DebugLog.OnLogMessage OnLog
		{
			add
			{
				IDisposable res = DebugLog.Subscribe(DebugLog.Instance.globalFilter, value);
				DebugLog.simpleRegDict.AddOrUpdate(value, res, delegate(DebugLog.OnLogMessage _, IDisposable d)
				{
					d.Dispose();
					return res;
				});
			}
			remove
			{
				IDisposable disposable;
				if (DebugLog.simpleRegDict.TryRemove(value, out disposable))
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x0400391C RID: 14620
		internal static readonly DebugLog Instance = new DebugLog();

		// Token: 0x0400391D RID: 14621
		private static readonly ConcurrentBag<WeakReference<DebugLog.LogMessage>> weakRefCache = new ConcurrentBag<WeakReference<DebugLog.LogMessage>>();

		// Token: 0x0400391E RID: 14622
		private static readonly ConcurrentBag<WeakReference<DebugLog.LogMessage>> messageObjectCache = new ConcurrentBag<WeakReference<DebugLog.LogMessage>>();

		// Token: 0x0400391F RID: 14623
		private static readonly char[] listEnvSeparator = new char[] { ' ', ';', ',' };

		// Token: 0x04003920 RID: 14624
		private readonly bool recordHoles;

		// Token: 0x04003921 RID: 14625
		private readonly int replayQueueLength;

		// Token: 0x04003922 RID: 14626
		[Nullable(new byte[] { 2, 1 })]
		private readonly ConcurrentQueue<DebugLog.LogMessage> replayQueue;

		// Token: 0x04003923 RID: 14627
		private LogLevelFilter globalFilter = LogLevelFilter.DefaultFilter;

		// Token: 0x04003924 RID: 14628
		[Nullable(2)]
		private static byte[] memlog;

		// Token: 0x04003925 RID: 14629
		private static int memlogPos;

		// Token: 0x04003926 RID: 14630
		private DebugLog.LevelSubscriptions subscriptions = DebugLog.LevelSubscriptions.None;

		// Token: 0x04003927 RID: 14631
		private static readonly ConcurrentDictionary<DebugLog.OnLogMessage, IDisposable> simpleRegDict = new ConcurrentDictionary<DebugLog.OnLogMessage, IDisposable>();

		// Token: 0x020007EE RID: 2030
		// (Invoke) Token: 0x06002668 RID: 9832
		[NullableContext(0)]
		public delegate void OnLogMessage(string source, DateTime time, LogLevel level, string message);

		// Token: 0x020007EF RID: 2031
		// (Invoke) Token: 0x0600266C RID: 9836
		[NullableContext(0)]
		public delegate void OnLogMessageDetailed(string source, DateTime time, LogLevel level, string formattedMessage, [Nullable(0)] global::System.ReadOnlyMemory<MessageHole> holes);

		// Token: 0x020007F0 RID: 2032
		[Nullable(0)]
		private sealed class LogMessage
		{
			// Token: 0x170007DB RID: 2011
			// (get) Token: 0x0600266F RID: 9839 RVA: 0x000854D6 File Offset: 0x000836D6
			// (set) Token: 0x06002670 RID: 9840 RVA: 0x000854DE File Offset: 0x000836DE
			public string Source { get; private set; }

			// Token: 0x170007DC RID: 2012
			// (get) Token: 0x06002671 RID: 9841 RVA: 0x000854E7 File Offset: 0x000836E7
			// (set) Token: 0x06002672 RID: 9842 RVA: 0x000854EF File Offset: 0x000836EF
			public DateTime Time { get; private set; }

			// Token: 0x170007DD RID: 2013
			// (get) Token: 0x06002673 RID: 9843 RVA: 0x000854F8 File Offset: 0x000836F8
			// (set) Token: 0x06002674 RID: 9844 RVA: 0x00085500 File Offset: 0x00083700
			public LogLevel Level { get; private set; }

			// Token: 0x170007DE RID: 2014
			// (get) Token: 0x06002675 RID: 9845 RVA: 0x00085509 File Offset: 0x00083709
			// (set) Token: 0x06002676 RID: 9846 RVA: 0x00085511 File Offset: 0x00083711
			public string FormattedMessage { get; private set; }

			// Token: 0x170007DF RID: 2015
			// (get) Token: 0x06002677 RID: 9847 RVA: 0x0008551A File Offset: 0x0008371A
			// (set) Token: 0x06002678 RID: 9848 RVA: 0x00085522 File Offset: 0x00083722
			[Nullable(0)]
			public global::System.ReadOnlyMemory<MessageHole> FormatHoles
			{
				[NullableContext(0)]
				get;
				[NullableContext(0)]
				private set;
			}

			// Token: 0x06002679 RID: 9849 RVA: 0x0008552B File Offset: 0x0008372B
			public LogMessage(string source, DateTime time, LogLevel level, string formatted, [Nullable(0)] global::System.ReadOnlyMemory<MessageHole> holes)
			{
				this.Source = source;
				this.Time = time;
				this.Level = level;
				this.FormattedMessage = formatted;
				this.FormatHoles = holes;
			}

			// Token: 0x0600267A RID: 9850 RVA: 0x00085558 File Offset: 0x00083758
			public void Clear()
			{
				this.Source = "";
				this.Time = default(DateTime);
				this.Level = LogLevel.Spam;
				this.FormattedMessage = "";
				this.FormatHoles = default(global::System.ReadOnlyMemory<MessageHole>);
			}

			// Token: 0x0600267B RID: 9851 RVA: 0x000855A0 File Offset: 0x000837A0
			public void Init(string source, DateTime time, LogLevel level, string formatted, [Nullable(0)] global::System.ReadOnlyMemory<MessageHole> holes)
			{
				this.Source = source;
				this.Time = time;
				this.Level = level;
				this.FormattedMessage = formatted;
				this.FormatHoles = holes;
			}

			// Token: 0x0600267C RID: 9852 RVA: 0x000855C8 File Offset: 0x000837C8
			public void ReportTo(DebugLog.OnLogMessage del)
			{
				try
				{
					del(this.Source, this.Time, this.Level, this.FormattedMessage);
				}
				catch (Exception ex)
				{
					Debugger.Log(int.MaxValue, "MonoMod.DebugLog", "Exception caught while reporting to message handler");
					Debugger.Log(int.MaxValue, "MonoMod.DebugLog", ex.ToString());
				}
			}

			// Token: 0x0600267D RID: 9853 RVA: 0x00085634 File Offset: 0x00083834
			public void ReportTo(DebugLog.OnLogMessageDetailed del)
			{
				try
				{
					del(this.Source, this.Time, this.Level, this.FormattedMessage, this.FormatHoles);
				}
				catch (Exception ex)
				{
					Debugger.Log(int.MaxValue, "MonoMod.DebugLog", "Exception caught while reporting to message handler");
					Debugger.Log(int.MaxValue, "MonoMod.DebugLog", ex.ToString());
				}
			}
		}

		// Token: 0x020007F1 RID: 2033
		[Nullable(0)]
		private sealed class LevelSubscriptions
		{
			// Token: 0x0600267E RID: 9854 RVA: 0x000856A4 File Offset: 0x000838A4
			private LevelSubscriptions(LogLevelFilter active, LogLevelFilter detail, [Nullable(new byte[] { 1, 2 })] DebugLog.OnLogMessage[] simple, [Nullable(new byte[] { 1, 2 })] DebugLog.OnLogMessageDetailed[] detailed)
			{
				this.ActiveLevels = active | detail;
				this.DetailLevels = detail;
				this.SimpleRegs = simple;
				this.DetailedRegs = detailed;
			}

			// Token: 0x0600267F RID: 9855 RVA: 0x000856CB File Offset: 0x000838CB
			private LevelSubscriptions()
			{
				this.ActiveLevels = LogLevelFilter.None;
				this.DetailLevels = LogLevelFilter.None;
				this.SimpleRegs = new DebugLog.OnLogMessage[6];
				this.DetailedRegs = new DebugLog.OnLogMessageDetailed[this.SimpleRegs.Length];
			}

			// Token: 0x06002680 RID: 9856 RVA: 0x00085700 File Offset: 0x00083900
			private DebugLog.LevelSubscriptions Clone(bool changingDetail)
			{
				DebugLog.OnLogMessage[] array = this.SimpleRegs;
				DebugLog.OnLogMessageDetailed[] array2 = this.DetailedRegs;
				if (!changingDetail)
				{
					array = new DebugLog.OnLogMessage[this.SimpleRegs.Length];
					Array.Copy(this.SimpleRegs, array, array.Length);
				}
				else
				{
					array2 = new DebugLog.OnLogMessageDetailed[this.DetailedRegs.Length];
					Array.Copy(this.DetailedRegs, array2, array2.Length);
				}
				return new DebugLog.LevelSubscriptions(this.ActiveLevels, this.DetailLevels, array, array2);
			}

			// Token: 0x06002681 RID: 9857 RVA: 0x0008576D File Offset: 0x0008396D
			private void FixFilters()
			{
				this.ActiveLevels &= LogLevelFilter.Spam | LogLevelFilter.Trace | LogLevelFilter.Info | LogLevelFilter.Warning | LogLevelFilter.Error | LogLevelFilter.Assert;
				this.DetailLevels &= LogLevelFilter.Spam | LogLevelFilter.Trace | LogLevelFilter.Info | LogLevelFilter.Warning | LogLevelFilter.Error | LogLevelFilter.Assert;
			}

			// Token: 0x06002682 RID: 9858 RVA: 0x00085790 File Offset: 0x00083990
			public DebugLog.LevelSubscriptions AddSimple(LogLevelFilter filter, DebugLog.OnLogMessage del)
			{
				DebugLog.LevelSubscriptions levelSubscriptions = this.Clone(false);
				levelSubscriptions.ActiveLevels |= filter;
				for (int i = 0; i < levelSubscriptions.SimpleRegs.Length; i++)
				{
					if ((filter & (LogLevelFilter)(1 << i)) != LogLevelFilter.None)
					{
						Helpers.EventAdd<DebugLog.OnLogMessage>(ref levelSubscriptions.SimpleRegs[i], del);
					}
				}
				levelSubscriptions.FixFilters();
				return levelSubscriptions;
			}

			// Token: 0x06002683 RID: 9859 RVA: 0x000857EC File Offset: 0x000839EC
			public DebugLog.LevelSubscriptions RemoveSimple(LogLevelFilter filter, DebugLog.OnLogMessage del)
			{
				DebugLog.LevelSubscriptions levelSubscriptions = this.Clone(false);
				for (int i = 0; i < levelSubscriptions.SimpleRegs.Length; i++)
				{
					if ((filter & (LogLevelFilter)(1 << i)) != LogLevelFilter.None && Helpers.EventRemove<DebugLog.OnLogMessage>(ref levelSubscriptions.SimpleRegs[i], del) == null)
					{
						levelSubscriptions.ActiveLevels &= (LogLevelFilter)(~(LogLevelFilter)(1 << i));
					}
				}
				levelSubscriptions.ActiveLevels |= levelSubscriptions.DetailLevels;
				levelSubscriptions.FixFilters();
				return levelSubscriptions;
			}

			// Token: 0x06002684 RID: 9860 RVA: 0x00085864 File Offset: 0x00083A64
			public DebugLog.LevelSubscriptions AddDetailed(LogLevelFilter filter, DebugLog.OnLogMessageDetailed del)
			{
				DebugLog.LevelSubscriptions levelSubscriptions = this.Clone(true);
				levelSubscriptions.DetailLevels |= filter;
				for (int i = 0; i < levelSubscriptions.DetailedRegs.Length; i++)
				{
					if ((filter & (LogLevelFilter)(1 << i)) != LogLevelFilter.None)
					{
						Helpers.EventAdd<DebugLog.OnLogMessageDetailed>(ref levelSubscriptions.DetailedRegs[i], del);
					}
				}
				levelSubscriptions.ActiveLevels |= levelSubscriptions.DetailLevels;
				levelSubscriptions.FixFilters();
				return levelSubscriptions;
			}

			// Token: 0x06002685 RID: 9861 RVA: 0x000858D4 File Offset: 0x00083AD4
			public DebugLog.LevelSubscriptions RemoveDetailed(LogLevelFilter filter, DebugLog.OnLogMessageDetailed del)
			{
				DebugLog.LevelSubscriptions levelSubscriptions = this.Clone(true);
				for (int i = 0; i < levelSubscriptions.DetailedRegs.Length; i++)
				{
					if ((filter & (LogLevelFilter)(1 << i)) != LogLevelFilter.None && Helpers.EventRemove<DebugLog.OnLogMessageDetailed>(ref levelSubscriptions.DetailedRegs[i], del) == null)
					{
						levelSubscriptions.DetailLevels &= (LogLevelFilter)(~(LogLevelFilter)(1 << i));
					}
				}
				levelSubscriptions.ActiveLevels |= levelSubscriptions.DetailLevels;
				levelSubscriptions.FixFilters();
				return levelSubscriptions;
			}

			// Token: 0x0400392D RID: 14637
			public LogLevelFilter ActiveLevels;

			// Token: 0x0400392E RID: 14638
			public LogLevelFilter DetailLevels;

			// Token: 0x0400392F RID: 14639
			[Nullable(new byte[] { 1, 2 })]
			public readonly DebugLog.OnLogMessage[] SimpleRegs;

			// Token: 0x04003930 RID: 14640
			[Nullable(new byte[] { 1, 2 })]
			public readonly DebugLog.OnLogMessageDetailed[] DetailedRegs;

			// Token: 0x04003931 RID: 14641
			private const LogLevelFilter ValidFilter = LogLevelFilter.Spam | LogLevelFilter.Trace | LogLevelFilter.Info | LogLevelFilter.Warning | LogLevelFilter.Error | LogLevelFilter.Assert;

			// Token: 0x04003932 RID: 14642
			public static readonly DebugLog.LevelSubscriptions None = new DebugLog.LevelSubscriptions();
		}

		// Token: 0x020007F2 RID: 2034
		[Nullable(0)]
		private sealed class LogSubscriptionSimple : IDisposable
		{
			// Token: 0x06002687 RID: 9863 RVA: 0x00085956 File Offset: 0x00083B56
			public LogSubscriptionSimple(DebugLog log, DebugLog.OnLogMessage del, LogLevelFilter filter)
			{
				this.log = log;
				this.del = del;
				this.filter = filter;
			}

			// Token: 0x06002688 RID: 9864 RVA: 0x00085974 File Offset: 0x00083B74
			public void Dispose()
			{
				DebugLog.LevelSubscriptions subscriptions;
				DebugLog.LevelSubscriptions levelSubscriptions;
				do
				{
					subscriptions = this.log.subscriptions;
					levelSubscriptions = subscriptions.RemoveSimple(this.filter, this.del);
				}
				while (Interlocked.CompareExchange<DebugLog.LevelSubscriptions>(ref this.log.subscriptions, levelSubscriptions, subscriptions) != subscriptions);
			}

			// Token: 0x04003933 RID: 14643
			private readonly DebugLog log;

			// Token: 0x04003934 RID: 14644
			private readonly DebugLog.OnLogMessage del;

			// Token: 0x04003935 RID: 14645
			private readonly LogLevelFilter filter;
		}

		// Token: 0x020007F3 RID: 2035
		[Nullable(0)]
		private sealed class LogSubscriptionDetailed : IDisposable
		{
			// Token: 0x06002689 RID: 9865 RVA: 0x000859B5 File Offset: 0x00083BB5
			public LogSubscriptionDetailed(DebugLog log, DebugLog.OnLogMessageDetailed del, LogLevelFilter filter)
			{
				this.log = log;
				this.del = del;
				this.filter = filter;
			}

			// Token: 0x0600268A RID: 9866 RVA: 0x000859D4 File Offset: 0x00083BD4
			public void Dispose()
			{
				DebugLog.LevelSubscriptions subscriptions;
				DebugLog.LevelSubscriptions levelSubscriptions;
				do
				{
					subscriptions = this.log.subscriptions;
					levelSubscriptions = subscriptions.RemoveDetailed(this.filter, this.del);
				}
				while (Interlocked.CompareExchange<DebugLog.LevelSubscriptions>(ref this.log.subscriptions, levelSubscriptions, subscriptions) != subscriptions);
			}

			// Token: 0x04003936 RID: 14646
			private readonly DebugLog log;

			// Token: 0x04003937 RID: 14647
			private readonly DebugLog.OnLogMessageDetailed del;

			// Token: 0x04003938 RID: 14648
			private readonly LogLevelFilter filter;
		}
	}
}
