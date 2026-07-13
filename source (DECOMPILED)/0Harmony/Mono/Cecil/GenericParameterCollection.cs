using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000223 RID: 547
	internal sealed class GenericParameterCollection : Collection<GenericParameter>
	{
		// Token: 0x06000C03 RID: 3075 RVA: 0x00028DC0 File Offset: 0x00026FC0
		internal GenericParameterCollection(IGenericParameterProvider owner)
		{
			this.owner = owner;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00028DCF File Offset: 0x00026FCF
		internal GenericParameterCollection(IGenericParameterProvider owner, int capacity)
			: base(capacity)
		{
			this.owner = owner;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00028DDF File Offset: 0x00026FDF
		protected override void OnAdd(GenericParameter item, int index)
		{
			this.UpdateGenericParameter(item, index);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00028DEC File Offset: 0x00026FEC
		protected override void OnInsert(GenericParameter item, int index)
		{
			this.UpdateGenericParameter(item, index);
			for (int i = index; i < this.size; i++)
			{
				this.items[i].position = i + 1;
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00028DDF File Offset: 0x00026FDF
		protected override void OnSet(GenericParameter item, int index)
		{
			this.UpdateGenericParameter(item, index);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00028E22 File Offset: 0x00027022
		private void UpdateGenericParameter(GenericParameter item, int index)
		{
			item.owner = this.owner;
			item.position = index;
			item.type = this.owner.GenericParameterType;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00028E48 File Offset: 0x00027048
		protected override void OnRemove(GenericParameter item, int index)
		{
			item.owner = null;
			item.position = -1;
			item.type = GenericParameterType.Type;
			for (int i = index + 1; i < this.size; i++)
			{
				this.items[i].position = i - 1;
			}
		}

		// Token: 0x04000352 RID: 850
		private readonly IGenericParameterProvider owner;
	}
}
