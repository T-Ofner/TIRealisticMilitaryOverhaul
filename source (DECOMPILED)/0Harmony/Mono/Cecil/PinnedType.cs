using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x0200026B RID: 619
	internal sealed class PinnedType : TypeSpecification
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x00019722 File Offset: 0x00017922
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

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsPinned
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0002E64D File Offset: 0x0002C84D
		public PinnedType(TypeReference type)
			: base(type)
		{
			Mixin.CheckType(type);
			this.etype = Mono.Cecil.Metadata.ElementType.Pinned;
		}
	}
}
