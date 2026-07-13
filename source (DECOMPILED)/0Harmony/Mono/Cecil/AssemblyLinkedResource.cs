using System;

namespace Mono.Cecil
{
	// Token: 0x020001CC RID: 460
	internal sealed class AssemblyLinkedResource : Resource
	{
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001BBF2 File Offset: 0x00019DF2
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0001BBFA File Offset: 0x00019DFA
		public AssemblyNameReference Assembly
		{
			get
			{
				return this.reference;
			}
			set
			{
				this.reference = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0001BC03 File Offset: 0x00019E03
		public override ResourceType ResourceType
		{
			get
			{
				return ResourceType.AssemblyLinked;
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0001BC06 File Offset: 0x00019E06
		public AssemblyLinkedResource(string name, ManifestResourceAttributes flags)
			: base(name, flags)
		{
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0001BC10 File Offset: 0x00019E10
		public AssemblyLinkedResource(string name, ManifestResourceAttributes flags, AssemblyNameReference reference)
			: base(name, flags)
		{
			this.reference = reference;
		}

		// Token: 0x0400029D RID: 669
		private AssemblyNameReference reference;
	}
}
