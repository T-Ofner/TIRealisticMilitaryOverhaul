using System;
using System.Runtime.CompilerServices;
using MonoMod.Logs;

namespace MonoMod.Core.Utils
{
	// Token: 0x020004C5 RID: 1221
	[NullableContext(1)]
	[Nullable(0)]
	internal static class AddressKindExtensions
	{
		// Token: 0x06001AA6 RID: 6822 RVA: 0x00055C2B File Offset: 0x00053E2B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsRelative(this AddressKind value)
		{
			return (value & AddressKind.Abs32) == AddressKind.Rel32;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x00055C33 File Offset: 0x00053E33
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAbsolute(this AddressKind value)
		{
			return !value.IsRelative();
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00055C3E File Offset: 0x00053E3E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Is32Bit(this AddressKind value)
		{
			return (value & AddressKind.Rel64) == AddressKind.Rel32;
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00055C46 File Offset: 0x00053E46
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Is64Bit(this AddressKind value)
		{
			return !value.Is32Bit();
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x00055C51 File Offset: 0x00053E51
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPrecodeFixup(this AddressKind value)
		{
			return (value & AddressKind.PrecodeFixupThunkRel32) > AddressKind.Rel32;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00055C59 File Offset: 0x00053E59
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsIndirect(this AddressKind value)
		{
			return (value & AddressKind.Indirect) > AddressKind.Rel32;
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x00055C61 File Offset: 0x00053E61
		public static void Validate(this AddressKind value, [CallerArgumentExpression("value")] string argName = "")
		{
			if ((value & ~(AddressKind.Rel64 | AddressKind.Abs32 | AddressKind.PrecodeFixupThunkRel32 | AddressKind.Indirect)) != AddressKind.Rel32)
			{
				throw new ArgumentOutOfRangeException(argName);
			}
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x00055C70 File Offset: 0x00053E70
		public static string FastToString(this AddressKind value)
		{
			FormatInterpolatedStringHandler formatInterpolatedStringHandler = new FormatInterpolatedStringHandler(0, 4);
			formatInterpolatedStringHandler.AppendFormatted(value.IsPrecodeFixup() ? "PrecodeFixupThunk" : "");
			formatInterpolatedStringHandler.AppendFormatted(value.IsRelative() ? "Rel" : "Abs");
			formatInterpolatedStringHandler.AppendFormatted(value.Is32Bit() ? "32" : "64");
			formatInterpolatedStringHandler.AppendFormatted(value.IsIndirect() ? "Indirect" : "");
			return DebugFormatter.Format(ref formatInterpolatedStringHandler);
		}

		// Token: 0x040010D3 RID: 4307
		public const AddressKind IsAbsoluteField = AddressKind.Abs32;

		// Token: 0x040010D4 RID: 4308
		public const AddressKind Is64BitField = AddressKind.Rel64;

		// Token: 0x040010D5 RID: 4309
		public const AddressKind IsPrecodeFixupField = AddressKind.PrecodeFixupThunkRel32;

		// Token: 0x040010D6 RID: 4310
		public const AddressKind IsIndirectField = AddressKind.Indirect;
	}
}
