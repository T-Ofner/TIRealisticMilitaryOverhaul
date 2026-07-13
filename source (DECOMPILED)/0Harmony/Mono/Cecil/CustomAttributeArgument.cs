using System;

namespace Mono.Cecil
{
	// Token: 0x0200020D RID: 525
	internal struct CustomAttributeArgument
	{
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000272B9 File Offset: 0x000254B9
		public TypeReference Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x000272C1 File Offset: 0x000254C1
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x000272C9 File Offset: 0x000254C9
		public CustomAttributeArgument(TypeReference type, object value)
		{
			Mixin.CheckType(type);
			this.type = type;
			this.value = value;
		}

		// Token: 0x040002FD RID: 765
		private readonly TypeReference type;

		// Token: 0x040002FE RID: 766
		private readonly object value;
	}
}
