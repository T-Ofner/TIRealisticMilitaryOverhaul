using System;
using System.Runtime.CompilerServices;
using MonoMod.Logs;

namespace MonoMod.Utils
{
	// Token: 0x020008A0 RID: 2208
	[NullableContext(1)]
	[Nullable(0)]
	[InterpolatedStringHandler]
	internal ref struct AssertionInterpolatedStringHandler
	{
		// Token: 0x06002D4A RID: 11594 RVA: 0x0009C91F File Offset: 0x0009AB1F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public AssertionInterpolatedStringHandler(int literalLen, int formattedCount, bool assertValue, out bool isEnabled)
		{
			this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, !assertValue, false, out isEnabled);
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x0009C935 File Offset: 0x0009AB35
		public override string ToString()
		{
			return this.handler.ToString();
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x0009C948 File Offset: 0x0009AB48
		public string ToStringAndClear()
		{
			return this.handler.ToStringAndClear();
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x0009C955 File Offset: 0x0009AB55
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendLiteral(string s)
		{
			this.handler.AppendLiteral(s);
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x0009C963 File Offset: 0x0009AB63
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(string s)
		{
			this.handler.AppendFormatted(s);
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x0009C971 File Offset: 0x0009AB71
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(string s, int alignment = 0, string format = null)
		{
			this.handler.AppendFormatted(s, alignment, format);
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x0009C981 File Offset: 0x0009AB81
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(global::System.ReadOnlySpan<char> s)
		{
			this.handler.AppendFormatted(s);
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x0009C98F File Offset: 0x0009AB8F
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
		{
			this.handler.AppendFormatted(s, alignment, format);
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x0009C99F File Offset: 0x0009AB9F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<[Nullable(2)] T>(T value)
		{
			this.handler.AppendFormatted<T>(value);
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x0009C9AD File Offset: 0x0009ABAD
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
		{
			this.handler.AppendFormatted<T>(value, alignment);
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x0009C9BC File Offset: 0x0009ABBC
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<T>([Nullable(1)] T value, string format)
		{
			this.handler.AppendFormatted<T>(value, format);
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x0009C9CB File Offset: 0x0009ABCB
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
		{
			this.handler.AppendFormatted<T>(value, alignment, format);
		}

		// Token: 0x04003A72 RID: 14962
		private DebugLogInterpolatedStringHandler handler;
	}
}
