using System;

namespace Mono.Cecil
{
	// Token: 0x0200020E RID: 526
	internal struct CustomAttributeNamedArgument
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x000272DF File Offset: 0x000254DF
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x000272E7 File Offset: 0x000254E7
		public CustomAttributeArgument Argument
		{
			get
			{
				return this.argument;
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000272EF File Offset: 0x000254EF
		public CustomAttributeNamedArgument(string name, CustomAttributeArgument argument)
		{
			Mixin.CheckName(name);
			this.name = name;
			this.argument = argument;
		}

		// Token: 0x040002FF RID: 767
		private readonly string name;

		// Token: 0x04000300 RID: 768
		private readonly CustomAttributeArgument argument;
	}
}
