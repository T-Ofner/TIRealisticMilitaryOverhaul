using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000461 RID: 1121
	[NullableContext(1)]
	[Nullable(0)]
	internal static class StringExtensions
	{
		// Token: 0x0600184E RID: 6222 RVA: 0x00050FC4 File Offset: 0x0004F1C4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string Replace(this string self, string oldValue, string newValue, StringComparison comparison)
		{
			ThrowHelper.ThrowIfArgumentNull(self, ExceptionArgument.self);
			ThrowHelper.ThrowIfArgumentNull(oldValue, ExceptionArgument.oldValue);
			ThrowHelper.ThrowIfArgumentNull(newValue, ExceptionArgument.newValue);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(oldValue.Length, 0);
			global::System.ReadOnlySpan<char> readOnlySpan = self.AsSpan();
			global::System.ReadOnlySpan<char> readOnlySpan2 = oldValue.AsSpan();
			for (;;)
			{
				int num = readOnlySpan.IndexOf(readOnlySpan2, comparison);
				if (num < 0)
				{
					break;
				}
				defaultInterpolatedStringHandler.AppendFormatted(readOnlySpan.Slice(0, num));
				defaultInterpolatedStringHandler.AppendLiteral(newValue);
				readOnlySpan = readOnlySpan.Slice(num + readOnlySpan2.Length);
			}
			defaultInterpolatedStringHandler.AppendFormatted(readOnlySpan);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0005104E File Offset: 0x0004F24E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Contains(this string self, string value, StringComparison comparison)
		{
			ThrowHelper.ThrowIfArgumentNull(self, ExceptionArgument.self);
			ThrowHelper.ThrowIfArgumentNull(value, ExceptionArgument.value);
			return self.IndexOf(value, comparison) >= 0;
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0005106E File Offset: 0x0004F26E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Contains(this string self, char value, StringComparison comparison)
		{
			ThrowHelper.ThrowIfArgumentNull(self, ExceptionArgument.self);
			return self.IndexOf(value, comparison) >= 0;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x00051086 File Offset: 0x0004F286
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetHashCode(this string self, StringComparison comparison)
		{
			ThrowHelper.ThrowIfArgumentNull(self, ExceptionArgument.self);
			return StringComparerEx.FromComparison(comparison).GetHashCode(self);
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x0005109C File Offset: 0x0004F29C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int IndexOf(this string self, char value, StringComparison comparison)
		{
			ThrowHelper.ThrowIfArgumentNull(self, ExceptionArgument.self);
			return self.IndexOf(new string(value, 1), comparison);
		}
	}
}
