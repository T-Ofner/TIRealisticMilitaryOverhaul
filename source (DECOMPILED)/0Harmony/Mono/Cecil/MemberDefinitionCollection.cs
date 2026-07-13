using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000244 RID: 580
	internal sealed class MemberDefinitionCollection<T> : Collection<T> where T : IMemberDefinition
	{
		// Token: 0x06000CB3 RID: 3251 RVA: 0x0002A6C4 File Offset: 0x000288C4
		internal MemberDefinitionCollection(TypeDefinition container)
		{
			this.container = container;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0002A6D3 File Offset: 0x000288D3
		internal MemberDefinitionCollection(TypeDefinition container, int capacity)
			: base(capacity)
		{
			this.container = container;
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0002A6E3 File Offset: 0x000288E3
		protected override void OnAdd(T item, int index)
		{
			this.Attach(item);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0002A6E3 File Offset: 0x000288E3
		protected sealed override void OnSet(T item, int index)
		{
			this.Attach(item);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0002A6E3 File Offset: 0x000288E3
		protected sealed override void OnInsert(T item, int index)
		{
			this.Attach(item);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0002A6EC File Offset: 0x000288EC
		protected sealed override void OnRemove(T item, int index)
		{
			MemberDefinitionCollection<T>.Detach(item);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0002A6F4 File Offset: 0x000288F4
		protected sealed override void OnClear()
		{
			foreach (T t in this)
			{
				MemberDefinitionCollection<T>.Detach(t);
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0002A740 File Offset: 0x00028940
		private void Attach(T element)
		{
			if (element.DeclaringType == this.container)
			{
				return;
			}
			if (element.DeclaringType != null)
			{
				throw new ArgumentException("Member already attached");
			}
			element.DeclaringType = this.container;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0002A790 File Offset: 0x00028990
		private static void Detach(T element)
		{
			element.DeclaringType = null;
		}

		// Token: 0x04000382 RID: 898
		private TypeDefinition container;
	}
}
