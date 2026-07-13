using System;

namespace Mono.Cecil
{
	// Token: 0x02000265 RID: 613
	internal class ModuleReference : IMetadataScope, IMetadataTokenProvider
	{
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0002E25C File Offset: 0x0002C45C
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x0002E264 File Offset: 0x0002C464
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x000196B5 File Offset: 0x000178B5
		public virtual MetadataScopeType MetadataScopeType
		{
			get
			{
				return MetadataScopeType.ModuleReference;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x0002E26D File Offset: 0x0002C46D
		// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x0002E275 File Offset: 0x0002C475
		public MetadataToken MetadataToken
		{
			get
			{
				return this.token;
			}
			set
			{
				this.token = value;
			}
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0002E27E File Offset: 0x0002C47E
		internal ModuleReference()
		{
			this.token = new MetadataToken(TokenType.ModuleRef);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0002E296 File Offset: 0x0002C496
		public ModuleReference(string name)
			: this()
		{
			this.name = name;
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0002E25C File Offset: 0x0002C45C
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x04000479 RID: 1145
		private string name;

		// Token: 0x0400047A RID: 1146
		internal MetadataToken token;
	}
}
