using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000287 RID: 647
	internal class InterfaceImplementationCollection : Collection<InterfaceImplementation>
	{
		// Token: 0x06000FEC RID: 4076 RVA: 0x0002FF09 File Offset: 0x0002E109
		internal InterfaceImplementationCollection(TypeDefinition type)
		{
			this.type = type;
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0002FF18 File Offset: 0x0002E118
		internal InterfaceImplementationCollection(TypeDefinition type, int length)
			: base(length)
		{
			this.type = type;
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0002FF28 File Offset: 0x0002E128
		protected override void OnAdd(InterfaceImplementation item, int index)
		{
			item.type = this.type;
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0002FF28 File Offset: 0x0002E128
		protected override void OnInsert(InterfaceImplementation item, int index)
		{
			item.type = this.type;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0002FF28 File Offset: 0x0002E128
		protected override void OnSet(InterfaceImplementation item, int index)
		{
			item.type = this.type;
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0002FF36 File Offset: 0x0002E136
		protected override void OnRemove(InterfaceImplementation item, int index)
		{
			item.type = null;
		}

		// Token: 0x04000565 RID: 1381
		private readonly TypeDefinition type;
	}
}
