using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x0200061E RID: 1566
	internal sealed class VATryGetRegisterValueDelegateImpl : IVATryGetRegisterValueProvider
	{
		// Token: 0x06002191 RID: 8593 RVA: 0x0006D477 File Offset: 0x0006B677
		[NullableContext(1)]
		public VATryGetRegisterValueDelegateImpl(VATryGetRegisterValue getRegisterValue)
		{
			this.getRegisterValue = getRegisterValue;
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x0006D486 File Offset: 0x0006B686
		public bool TryGetRegisterValue(Register register, int elementIndex, int elementSize, out ulong value)
		{
			return this.getRegisterValue(register, elementIndex, elementSize, out value);
		}

		// Token: 0x04002A1C RID: 10780
		private readonly VATryGetRegisterValue getRegisterValue;
	}
}
