using System;

namespace Mono.Cecil
{
	// Token: 0x020001CD RID: 461
	internal sealed class AssemblyNameDefinition : AssemblyNameReference
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0001BC21 File Offset: 0x00019E21
		public override byte[] Hash
		{
			get
			{
				return Empty<byte>.Array;
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0001BC28 File Offset: 0x00019E28
		internal AssemblyNameDefinition()
		{
			this.token = new MetadataToken(TokenType.Assembly, 1);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0001BC41 File Offset: 0x00019E41
		public AssemblyNameDefinition(string name, Version version)
			: base(name, version)
		{
			this.token = new MetadataToken(TokenType.Assembly, 1);
		}
	}
}
