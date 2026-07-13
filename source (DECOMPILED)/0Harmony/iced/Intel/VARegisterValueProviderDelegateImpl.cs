using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x0200061C RID: 1564
	internal sealed class VARegisterValueProviderDelegateImpl : IVATryGetRegisterValueProvider
	{
		// Token: 0x0600218D RID: 8589 RVA: 0x0006D422 File Offset: 0x0006B622
		[NullableContext(1)]
		public VARegisterValueProviderDelegateImpl(VAGetRegisterValue getRegisterValue)
		{
			if (getRegisterValue == null)
			{
				throw new ArgumentNullException("getRegisterValue");
			}
			this.getRegisterValue = getRegisterValue;
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x0006D440 File Offset: 0x0006B640
		public bool TryGetRegisterValue(Register register, int elementIndex, int elementSize, out ulong value)
		{
			value = this.getRegisterValue(register, elementIndex, elementSize);
			return true;
		}

		// Token: 0x04002A1A RID: 10778
		private readonly VAGetRegisterValue getRegisterValue;
	}
}
