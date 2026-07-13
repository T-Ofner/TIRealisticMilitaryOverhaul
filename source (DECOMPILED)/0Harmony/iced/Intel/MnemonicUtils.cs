using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x0200062C RID: 1580
	internal static class MnemonicUtils
	{
		// Token: 0x06002203 RID: 8707 RVA: 0x0006E571 File Offset: 0x0006C771
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Mnemonic Mnemonic(this Code code)
		{
			return (Mnemonic)MnemonicUtilsData.toMnemonic[(int)code];
		}
	}
}
