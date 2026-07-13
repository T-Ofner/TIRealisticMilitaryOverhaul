using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000B9 RID: 185
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property)]
	public sealed class CollectionAccessAttribute : Attribute
	{
		// Token: 0x06000309 RID: 777 RVA: 0x000057F8 File Offset: 0x000039F8
		public CollectionAccessAttribute(CollectionAccessType collectionAccessType)
		{
			this.CollectionAccessType = collectionAccessType;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00005809 File Offset: 0x00003A09
		public CollectionAccessType CollectionAccessType { get; }
	}
}
