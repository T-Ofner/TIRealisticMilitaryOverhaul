using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x0200027B RID: 635
	internal sealed class SentinelType : TypeSpecification
	{
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x00019722 File Offset: 0x00017922
		public override bool IsValueType
		{
			get
			{
				return false;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsSentinel
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x0002F13F File Offset: 0x0002D33F
		public SentinelType(TypeReference type)
			: base(type)
		{
			Mixin.CheckType(type);
			this.etype = Mono.Cecil.Metadata.ElementType.Sentinel;
		}
	}
}
