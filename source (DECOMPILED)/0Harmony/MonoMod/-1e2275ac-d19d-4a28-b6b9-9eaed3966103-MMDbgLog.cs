using System;
using System.Runtime.CompilerServices;
using MonoMod.Logs;

namespace MonoMod
{
	// Token: 0x020004B2 RID: 1202
	[NullableContext(1)]
	[Nullable(0)]
	internal static class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog
	{
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001A28 RID: 6696 RVA: 0x0005531D File Offset: 0x0005351D
		public static bool IsWritingLog
		{
			get
			{
				return DebugLog.IsWritingLog;
			}
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x00055324 File Offset: 0x00053524
		[ModuleInitializer]
		internal static void LogVersion()
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Info("Version 1.2.3");
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x00055330 File Offset: 0x00053530
		public static void Log(LogLevel level, string message)
		{
			DebugLog.Log("MonoMod.Core", level, message);
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x0005533E File Offset: 0x0005353E
		public static void Log(LogLevel level, [InterpolatedStringHandlerArgument("level")] ref DebugLogInterpolatedStringHandler message)
		{
			DebugLog.Log("MonoMod.Core", level, ref message);
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x0005534C File Offset: 0x0005354C
		public static void Spam(string message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Spam, message);
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x00055355 File Offset: 0x00053555
		public static void Spam(ref <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Spam, ref message.handler);
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x00055363 File Offset: 0x00053563
		public static void Trace(string message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Trace, message);
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x0005536C File Offset: 0x0005356C
		public static void Trace(ref <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Trace, ref message.handler);
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x0005537A File Offset: 0x0005357A
		public static void Info(string message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Info, message);
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x00055383 File Offset: 0x00053583
		public static void Info(ref <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogInfoStringHandler message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Info, ref message.handler);
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x00055391 File Offset: 0x00053591
		public static void Warning(string message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Warning, message);
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x0005539A File Offset: 0x0005359A
		public static void Warning(ref <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Warning, ref message.handler);
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000553A8 File Offset: 0x000535A8
		public static void Error(string message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Error, message);
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x000553B1 File Offset: 0x000535B1
		public static void Error(ref <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler message)
		{
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Log(LogLevel.Error, ref message.handler);
		}

		// Token: 0x020004B3 RID: 1203
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogSpamStringHandler
		{
			// Token: 0x06001A36 RID: 6710 RVA: 0x000553BF File Offset: 0x000535BF
			public DebugLogSpamStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Spam, out isEnabled);
			}

			// Token: 0x06001A37 RID: 6711 RVA: 0x000553D0 File Offset: 0x000535D0
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x06001A38 RID: 6712 RVA: 0x000553E3 File Offset: 0x000535E3
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x06001A39 RID: 6713 RVA: 0x000553F0 File Offset: 0x000535F0
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x06001A3A RID: 6714 RVA: 0x000553FE File Offset: 0x000535FE
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A3B RID: 6715 RVA: 0x0005540C File Offset: 0x0005360C
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A3C RID: 6716 RVA: 0x0005541C File Offset: 0x0005361C
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A3D RID: 6717 RVA: 0x0005542A File Offset: 0x0005362A
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A3E RID: 6718 RVA: 0x0005543A File Offset: 0x0005363A
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x06001A3F RID: 6719 RVA: 0x00055448 File Offset: 0x00053648
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x06001A40 RID: 6720 RVA: 0x00055457 File Offset: 0x00053657
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x06001A41 RID: 6721 RVA: 0x00055466 File Offset: 0x00053666
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x040010B7 RID: 4279
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020004B4 RID: 1204
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogTraceStringHandler
		{
			// Token: 0x06001A42 RID: 6722 RVA: 0x00055476 File Offset: 0x00053676
			public DebugLogTraceStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Trace, out isEnabled);
			}

			// Token: 0x06001A43 RID: 6723 RVA: 0x00055487 File Offset: 0x00053687
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x06001A44 RID: 6724 RVA: 0x0005549A File Offset: 0x0005369A
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x06001A45 RID: 6725 RVA: 0x000554A7 File Offset: 0x000536A7
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x06001A46 RID: 6726 RVA: 0x000554B5 File Offset: 0x000536B5
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A47 RID: 6727 RVA: 0x000554C3 File Offset: 0x000536C3
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A48 RID: 6728 RVA: 0x000554D3 File Offset: 0x000536D3
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A49 RID: 6729 RVA: 0x000554E1 File Offset: 0x000536E1
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A4A RID: 6730 RVA: 0x000554F1 File Offset: 0x000536F1
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x06001A4B RID: 6731 RVA: 0x000554FF File Offset: 0x000536FF
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x06001A4C RID: 6732 RVA: 0x0005550E File Offset: 0x0005370E
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x06001A4D RID: 6733 RVA: 0x0005551D File Offset: 0x0005371D
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x040010B8 RID: 4280
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020004B5 RID: 1205
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogInfoStringHandler
		{
			// Token: 0x06001A4E RID: 6734 RVA: 0x0005552D File Offset: 0x0005372D
			public DebugLogInfoStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Info, out isEnabled);
			}

			// Token: 0x06001A4F RID: 6735 RVA: 0x0005553E File Offset: 0x0005373E
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x06001A50 RID: 6736 RVA: 0x00055551 File Offset: 0x00053751
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x06001A51 RID: 6737 RVA: 0x0005555E File Offset: 0x0005375E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x06001A52 RID: 6738 RVA: 0x0005556C File Offset: 0x0005376C
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A53 RID: 6739 RVA: 0x0005557A File Offset: 0x0005377A
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A54 RID: 6740 RVA: 0x0005558A File Offset: 0x0005378A
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A55 RID: 6741 RVA: 0x00055598 File Offset: 0x00053798
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A56 RID: 6742 RVA: 0x000555A8 File Offset: 0x000537A8
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x06001A57 RID: 6743 RVA: 0x000555B6 File Offset: 0x000537B6
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x06001A58 RID: 6744 RVA: 0x000555C5 File Offset: 0x000537C5
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x06001A59 RID: 6745 RVA: 0x000555D4 File Offset: 0x000537D4
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x040010B9 RID: 4281
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020004B6 RID: 1206
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogWarningStringHandler
		{
			// Token: 0x06001A5A RID: 6746 RVA: 0x000555E4 File Offset: 0x000537E4
			public DebugLogWarningStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Warning, out isEnabled);
			}

			// Token: 0x06001A5B RID: 6747 RVA: 0x000555F5 File Offset: 0x000537F5
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x06001A5C RID: 6748 RVA: 0x00055608 File Offset: 0x00053808
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x06001A5D RID: 6749 RVA: 0x00055615 File Offset: 0x00053815
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x06001A5E RID: 6750 RVA: 0x00055623 File Offset: 0x00053823
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A5F RID: 6751 RVA: 0x00055631 File Offset: 0x00053831
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A60 RID: 6752 RVA: 0x00055641 File Offset: 0x00053841
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A61 RID: 6753 RVA: 0x0005564F File Offset: 0x0005384F
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A62 RID: 6754 RVA: 0x0005565F File Offset: 0x0005385F
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x06001A63 RID: 6755 RVA: 0x0005566D File Offset: 0x0005386D
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x06001A64 RID: 6756 RVA: 0x0005567C File Offset: 0x0005387C
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x06001A65 RID: 6757 RVA: 0x0005568B File Offset: 0x0005388B
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x040010BA RID: 4282
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020004B7 RID: 1207
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogErrorStringHandler
		{
			// Token: 0x06001A66 RID: 6758 RVA: 0x0005569B File Offset: 0x0005389B
			public DebugLogErrorStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Error, out isEnabled);
			}

			// Token: 0x06001A67 RID: 6759 RVA: 0x000556AC File Offset: 0x000538AC
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x06001A68 RID: 6760 RVA: 0x000556BF File Offset: 0x000538BF
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x06001A69 RID: 6761 RVA: 0x000556CC File Offset: 0x000538CC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x06001A6A RID: 6762 RVA: 0x000556DA File Offset: 0x000538DA
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A6B RID: 6763 RVA: 0x000556E8 File Offset: 0x000538E8
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A6C RID: 6764 RVA: 0x000556F8 File Offset: 0x000538F8
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06001A6D RID: 6765 RVA: 0x00055706 File Offset: 0x00053906
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06001A6E RID: 6766 RVA: 0x00055716 File Offset: 0x00053916
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x06001A6F RID: 6767 RVA: 0x00055724 File Offset: 0x00053924
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x06001A70 RID: 6768 RVA: 0x00055733 File Offset: 0x00053933
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x06001A71 RID: 6769 RVA: 0x00055742 File Offset: 0x00053942
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x040010BB RID: 4283
			internal DebugLogInterpolatedStringHandler handler;
		}
	}
}
