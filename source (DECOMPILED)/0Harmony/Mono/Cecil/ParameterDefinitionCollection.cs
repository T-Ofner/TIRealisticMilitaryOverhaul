using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000269 RID: 617
	internal sealed class ParameterDefinitionCollection : Collection<ParameterDefinition>
	{
		// Token: 0x06000EE4 RID: 3812 RVA: 0x0002E528 File Offset: 0x0002C728
		internal ParameterDefinitionCollection(IMethodSignature method)
		{
			this.method = method;
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0002E537 File Offset: 0x0002C737
		internal ParameterDefinitionCollection(IMethodSignature method, int capacity)
			: base(capacity)
		{
			this.method = method;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0002E547 File Offset: 0x0002C747
		protected override void OnAdd(ParameterDefinition item, int index)
		{
			item.method = this.method;
			item.index = index;
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0002E55C File Offset: 0x0002C75C
		protected override void OnInsert(ParameterDefinition item, int index)
		{
			item.method = this.method;
			item.index = index;
			for (int i = index; i < this.size; i++)
			{
				this.items[i].index = i + 1;
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0002E547 File Offset: 0x0002C747
		protected override void OnSet(ParameterDefinition item, int index)
		{
			item.method = this.method;
			item.index = index;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0002E5A0 File Offset: 0x0002C7A0
		protected override void OnRemove(ParameterDefinition item, int index)
		{
			item.method = null;
			item.index = -1;
			for (int i = index + 1; i < this.size; i++)
			{
				this.items[i].index = i - 1;
			}
		}

		// Token: 0x040004B0 RID: 1200
		private readonly IMethodSignature method;
	}
}
