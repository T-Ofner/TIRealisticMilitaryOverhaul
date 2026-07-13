using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Logs
{
	// Token: 0x020007EB RID: 2027
	[NullableContext(1)]
	[Nullable(0)]
	[InterpolatedStringHandler]
	internal ref struct FormatInterpolatedStringHandler
	{
		// Token: 0x06002631 RID: 9777 RVA: 0x0008490C File Offset: 0x00082B0C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public FormatInterpolatedStringHandler(int literalLen, int formattedCount)
		{
			bool flag;
			this.handler = new DebugLogInterpolatedStringHandler(literalLen, formattedCount, true, false, out flag);
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x0008492A File Offset: 0x00082B2A
		public override string ToString()
		{
			return this.handler.ToString();
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x0008493D File Offset: 0x00082B3D
		public string ToStringAndClear()
		{
			return this.handler.ToStringAndClear();
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x0008494A File Offset: 0x00082B4A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendLiteral(string s)
		{
			this.handler.AppendLiteral(s);
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x00084958 File Offset: 0x00082B58
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(string s)
		{
			this.handler.AppendFormatted(s);
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x00084966 File Offset: 0x00082B66
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(string s, int alignment = 0, string format = null)
		{
			this.handler.AppendFormatted(s, alignment, format);
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x00084976 File Offset: 0x00082B76
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(global::System.ReadOnlySpan<char> s)
		{
			this.handler.AppendFormatted(s);
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x00084984 File Offset: 0x00082B84
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(global::System.ReadOnlySpan<char> s, int alignment = 0, [Nullable(2)] string format = null)
		{
			this.handler.AppendFormatted(s, alignment, format);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00084994 File Offset: 0x00082B94
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<[Nullable(2)] T>(T value)
		{
			this.handler.AppendFormatted<T>(value);
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x000849A2 File Offset: 0x00082BA2
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<[Nullable(2)] T>(T value, int alignment)
		{
			this.handler.AppendFormatted<T>(value, alignment);
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x000849B1 File Offset: 0x00082BB1
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<T>([Nullable(1)] T value, string format)
		{
			this.handler.AppendFormatted<T>(value, format);
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000849C0 File Offset: 0x00082BC0
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted<T>([Nullable(1)] T value, int alignment, string format)
		{
			this.handler.AppendFormatted<T>(value, alignment, format);
		}

		// Token: 0x04003917 RID: 14615
		private DebugLogInterpolatedStringHandler handler;
	}
}
