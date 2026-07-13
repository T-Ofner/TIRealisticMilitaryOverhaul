using System;

namespace Iced.Intel
{
	// Token: 0x02000619 RID: 1561
	internal interface IVARegisterValueProvider
	{
		// Token: 0x06002187 RID: 8583
		ulong GetRegisterValue(Register register, int elementIndex, int elementSize);
	}
}
