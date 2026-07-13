using System;

namespace Mono.Cecil
{
	// Token: 0x0200023C RID: 572
	internal sealed class LinkedResource : Resource
	{
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0002A549 File Offset: 0x00028749
		public byte[] Hash
		{
			get
			{
				return this.hash;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x0002A551 File Offset: 0x00028751
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x0002A559 File Offset: 0x00028759
		public string File
		{
			get
			{
				return this.file;
			}
			set
			{
				this.file = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0001908C File Offset: 0x0001728C
		public override ResourceType ResourceType
		{
			get
			{
				return ResourceType.Linked;
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0001BC06 File Offset: 0x00019E06
		public LinkedResource(string name, ManifestResourceAttributes flags)
			: base(name, flags)
		{
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0002A562 File Offset: 0x00028762
		public LinkedResource(string name, ManifestResourceAttributes flags, string file)
			: base(name, flags)
		{
			this.file = file;
		}

		// Token: 0x0400036F RID: 879
		internal byte[] hash;

		// Token: 0x04000370 RID: 880
		private string file;
	}
}
