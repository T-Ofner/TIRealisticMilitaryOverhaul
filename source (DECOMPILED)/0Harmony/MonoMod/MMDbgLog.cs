using System;
using System.Runtime.CompilerServices;
using MonoMod.Logs;

namespace MonoMod
{
	// Token: 0x020007DE RID: 2014
	[NullableContext(1)]
	[Nullable(0)]
	internal static class MMDbgLog
	{
		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060025D1 RID: 9681 RVA: 0x0005531D File Offset: 0x0005351D
		public static bool IsWritingLog
		{
			get
			{
				return DebugLog.IsWritingLog;
			}
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000834B8 File Offset: 0x000816B8
		[ModuleInitializer]
		internal static void LogVersion()
		{
			MMDbgLog.Info("Version 25.0.8");
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000834C4 File Offset: 0x000816C4
		public static void Log(LogLevel level, string message)
		{
			DebugLog.Log("MonoMod.Utils", level, message);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x000834D2 File Offset: 0x000816D2
		public static void Log(LogLevel level, [InterpolatedStringHandlerArgument("level")] ref DebugLogInterpolatedStringHandler message)
		{
			DebugLog.Log("MonoMod.Utils", level, ref message);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000834E0 File Offset: 0x000816E0
		public static void Spam(string message)
		{
			MMDbgLog.Log(LogLevel.Spam, message);
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000834E9 File Offset: 0x000816E9
		public static void Spam(ref MMDbgLog.DebugLogSpamStringHandler message)
		{
			MMDbgLog.Log(LogLevel.Spam, ref message.handler);
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x000834F7 File Offset: 0x000816F7
		public static void Trace(string message)
		{
			MMDbgLog.Log(LogLevel.Trace, message);
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x00083500 File Offset: 0x00081700
		public static void Trace(ref MMDbgLog.DebugLogTraceStringHandler message)
		{
			MMDbgLog.Log(LogLevel.Trace, ref message.handler);
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x0008350E File Offset: 0x0008170E
		public static void Info(string message)
		{
			MMDbgLog.Log(LogLevel.Info, message);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x00083517 File Offset: 0x00081717
		public static void Info(ref MMDbgLog.DebugLogInfoStringHandler message)
		{
			MMDbgLog.Log(LogLevel.Info, ref message.handler);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x00083525 File Offset: 0x00081725
		public static void Warning(string message)
		{
			MMDbgLog.Log(LogLevel.Warning, message);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x0008352E File Offset: 0x0008172E
		public static void Warning(ref MMDbgLog.DebugLogWarningStringHandler message)
		{
			MMDbgLog.Log(LogLevel.Warning, ref message.handler);
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0008353C File Offset: 0x0008173C
		public static void Error(string message)
		{
			MMDbgLog.Log(LogLevel.Error, message);
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x00083545 File Offset: 0x00081745
		public static void Error(ref MMDbgLog.DebugLogErrorStringHandler message)
		{
			MMDbgLog.Log(LogLevel.Error, ref message.handler);
		}

		// Token: 0x020007DF RID: 2015
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogSpamStringHandler
		{
			// Token: 0x060025DF RID: 9695 RVA: 0x00083553 File Offset: 0x00081753
			public DebugLogSpamStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Spam, out isEnabled);
			}

			// Token: 0x060025E0 RID: 9696 RVA: 0x00083564 File Offset: 0x00081764
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x060025E1 RID: 9697 RVA: 0x00083577 File Offset: 0x00081777
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x060025E2 RID: 9698 RVA: 0x00083584 File Offset: 0x00081784
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x060025E3 RID: 9699 RVA: 0x00083592 File Offset: 0x00081792
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x060025E4 RID: 9700 RVA: 0x000835A0 File Offset: 0x000817A0
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x060025E5 RID: 9701 RVA: 0x000835B0 File Offset: 0x000817B0
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x060025E6 RID: 9702 RVA: 0x000835BE File Offset: 0x000817BE
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x060025E7 RID: 9703 RVA: 0x000835CE File Offset: 0x000817CE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x060025E8 RID: 9704 RVA: 0x000835DC File Offset: 0x000817DC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x060025E9 RID: 9705 RVA: 0x000835EB File Offset: 0x000817EB
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x060025EA RID: 9706 RVA: 0x000835FA File Offset: 0x000817FA
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x0400390B RID: 14603
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020007E0 RID: 2016
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogTraceStringHandler
		{
			// Token: 0x060025EB RID: 9707 RVA: 0x0008360A File Offset: 0x0008180A
			public DebugLogTraceStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Trace, out isEnabled);
			}

			// Token: 0x060025EC RID: 9708 RVA: 0x0008361B File Offset: 0x0008181B
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x060025ED RID: 9709 RVA: 0x0008362E File Offset: 0x0008182E
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x060025EE RID: 9710 RVA: 0x0008363B File Offset: 0x0008183B
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x060025EF RID: 9711 RVA: 0x00083649 File Offset: 0x00081849
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x060025F0 RID: 9712 RVA: 0x00083657 File Offset: 0x00081857
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x060025F1 RID: 9713 RVA: 0x00083667 File Offset: 0x00081867
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x060025F2 RID: 9714 RVA: 0x00083675 File Offset: 0x00081875
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x060025F3 RID: 9715 RVA: 0x00083685 File Offset: 0x00081885
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x060025F4 RID: 9716 RVA: 0x00083693 File Offset: 0x00081893
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x060025F5 RID: 9717 RVA: 0x000836A2 File Offset: 0x000818A2
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x060025F6 RID: 9718 RVA: 0x000836B1 File Offset: 0x000818B1
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x0400390C RID: 14604
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020007E1 RID: 2017
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogInfoStringHandler
		{
			// Token: 0x060025F7 RID: 9719 RVA: 0x000836C1 File Offset: 0x000818C1
			public DebugLogInfoStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Info, out isEnabled);
			}

			// Token: 0x060025F8 RID: 9720 RVA: 0x000836D2 File Offset: 0x000818D2
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x060025F9 RID: 9721 RVA: 0x000836E5 File Offset: 0x000818E5
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x060025FA RID: 9722 RVA: 0x000836F2 File Offset: 0x000818F2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x060025FB RID: 9723 RVA: 0x00083700 File Offset: 0x00081900
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x060025FC RID: 9724 RVA: 0x0008370E File Offset: 0x0008190E
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x060025FD RID: 9725 RVA: 0x0008371E File Offset: 0x0008191E
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x060025FE RID: 9726 RVA: 0x0008372C File Offset: 0x0008192C
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x060025FF RID: 9727 RVA: 0x0008373C File Offset: 0x0008193C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x06002600 RID: 9728 RVA: 0x0008374A File Offset: 0x0008194A
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x06002601 RID: 9729 RVA: 0x00083759 File Offset: 0x00081959
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x06002602 RID: 9730 RVA: 0x00083768 File Offset: 0x00081968
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x0400390D RID: 14605
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020007E2 RID: 2018
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogWarningStringHandler
		{
			// Token: 0x06002603 RID: 9731 RVA: 0x00083778 File Offset: 0x00081978
			public DebugLogWarningStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Warning, out isEnabled);
			}

			// Token: 0x06002604 RID: 9732 RVA: 0x00083789 File Offset: 0x00081989
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x06002605 RID: 9733 RVA: 0x0008379C File Offset: 0x0008199C
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x06002606 RID: 9734 RVA: 0x000837A9 File Offset: 0x000819A9
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x06002607 RID: 9735 RVA: 0x000837B7 File Offset: 0x000819B7
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06002608 RID: 9736 RVA: 0x000837C5 File Offset: 0x000819C5
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06002609 RID: 9737 RVA: 0x000837D5 File Offset: 0x000819D5
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x0600260A RID: 9738 RVA: 0x000837E3 File Offset: 0x000819E3
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x0600260B RID: 9739 RVA: 0x000837F3 File Offset: 0x000819F3
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x0600260C RID: 9740 RVA: 0x00083801 File Offset: 0x00081A01
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x0600260D RID: 9741 RVA: 0x00083810 File Offset: 0x00081A10
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x0600260E RID: 9742 RVA: 0x0008381F File Offset: 0x00081A1F
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x0400390E RID: 14606
			internal DebugLogInterpolatedStringHandler handler;
		}

		// Token: 0x020007E3 RID: 2019
		[Nullable(0)]
		[InterpolatedStringHandler]
		internal ref struct DebugLogErrorStringHandler
		{
			// Token: 0x0600260F RID: 9743 RVA: 0x0008382F File Offset: 0x00081A2F
			public DebugLogErrorStringHandler(int literalLen, int formattedCount, out bool isEnabled)
			{
				this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, LogLevel.Error, out isEnabled);
			}

			// Token: 0x06002610 RID: 9744 RVA: 0x00083840 File Offset: 0x00081A40
			public override string ToString()
			{
				return this.handler.ToString();
			}

			// Token: 0x06002611 RID: 9745 RVA: 0x00083853 File Offset: 0x00081A53
			public string ToStringAndClear()
			{
				return this.handler.ToStringAndClear();
			}

			// Token: 0x06002612 RID: 9746 RVA: 0x00083860 File Offset: 0x00081A60
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendLiteral(string s)
			{
				this.handler.AppendLiteral(s);
			}

			// Token: 0x06002613 RID: 9747 RVA: 0x0008386E File Offset: 0x00081A6E
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06002614 RID: 9748 RVA: 0x0008387C File Offset: 0x00081A7C
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(string s, int alignment = 0, string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06002615 RID: 9749 RVA: 0x0008388C File Offset: 0x00081A8C
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s)
			{
				this.handler.AppendFormatted(s);
			}

			// Token: 0x06002616 RID: 9750 RVA: 0x0008389A File Offset: 0x00081A9A
			[NullableContext(0)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
			{
				this.handler.AppendFormatted(s, alignment, format);
			}

			// Token: 0x06002617 RID: 9751 RVA: 0x000838AA File Offset: 0x00081AAA
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value)
			{
				this.handler.AppendFormatted<T>(value);
			}

			// Token: 0x06002618 RID: 9752 RVA: 0x000838B8 File Offset: 0x00081AB8
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
			{
				this.handler.AppendFormatted<T>(value, alignment);
			}

			// Token: 0x06002619 RID: 9753 RVA: 0x000838C7 File Offset: 0x00081AC7
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, string format)
			{
				this.handler.AppendFormatted<T>(value, format);
			}

			// Token: 0x0600261A RID: 9754 RVA: 0x000838D6 File Offset: 0x00081AD6
			[NullableContext(2)]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
			{
				this.handler.AppendFormatted<T>(value, alignment, format);
			}

			// Token: 0x0400390F RID: 14607
			internal DebugLogInterpolatedStringHandler handler;
		}
	}
}
