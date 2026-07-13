using System;

namespace Iced.Intel
{
	// Token: 0x0200061B RID: 1563
	internal interface IVATryGetRegisterValueProvider
	{
		// Token: 0x0600218C RID: 8588
		bool TryGetRegisterValue(Register register, int elementIndex, int elementSize, out ulong value);
	}
}
