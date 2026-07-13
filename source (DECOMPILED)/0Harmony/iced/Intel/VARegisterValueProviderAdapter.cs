using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x0200061D RID: 1565
	internal sealed class VARegisterValueProviderAdapter : IVATryGetRegisterValueProvider
	{
		// Token: 0x0600218F RID: 8591 RVA: 0x0006D454 File Offset: 0x0006B654
		[NullableContext(1)]
		public VARegisterValueProviderAdapter(IVARegisterValueProvider provider)
		{
			this.provider = provider;
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x0006D463 File Offset: 0x0006B663
		public bool TryGetRegisterValue(Register register, int elementIndex, int elementSize, out ulong value)
		{
			value = this.provider.GetRegisterValue(register, elementIndex, elementSize);
			return true;
		}

		// Token: 0x04002A1B RID: 10779
		private readonly IVARegisterValueProvider provider;
	}
}
