using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000225 RID: 549
	internal class GenericParameterConstraintCollection : Collection<GenericParameterConstraint>
	{
		// Token: 0x06000C12 RID: 3090 RVA: 0x00028F79 File Offset: 0x00027179
		internal GenericParameterConstraintCollection(GenericParameter genericParameter)
		{
			this.generic_parameter = genericParameter;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00028F88 File Offset: 0x00027188
		internal GenericParameterConstraintCollection(GenericParameter genericParameter, int length)
			: base(length)
		{
			this.generic_parameter = genericParameter;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00028F98 File Offset: 0x00027198
		protected override void OnAdd(GenericParameterConstraint item, int index)
		{
			item.generic_parameter = this.generic_parameter;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00028F98 File Offset: 0x00027198
		protected override void OnInsert(GenericParameterConstraint item, int index)
		{
			item.generic_parameter = this.generic_parameter;
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00028F98 File Offset: 0x00027198
		protected override void OnSet(GenericParameterConstraint item, int index)
		{
			item.generic_parameter = this.generic_parameter;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00028FA6 File Offset: 0x000271A6
		protected override void OnRemove(GenericParameterConstraint item, int index)
		{
			item.generic_parameter = null;
		}

		// Token: 0x04000357 RID: 855
		private readonly GenericParameter generic_parameter;
	}
}
