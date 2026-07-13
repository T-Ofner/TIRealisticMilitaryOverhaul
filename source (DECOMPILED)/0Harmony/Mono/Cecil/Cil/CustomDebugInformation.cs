using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F8 RID: 760
	internal abstract class CustomDebugInformation : DebugInformation
	{
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x0003DEA3 File Offset: 0x0003C0A3
		public Guid Identifier
		{
			get
			{
				return this.identifier;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001362 RID: 4962
		public abstract CustomDebugInformationKind Kind { get; }

		// Token: 0x06001363 RID: 4963 RVA: 0x0003DEAB File Offset: 0x0003C0AB
		internal CustomDebugInformation(Guid identifier)
		{
			this.identifier = identifier;
			this.token = new MetadataToken(TokenType.CustomDebugInformation);
		}

		// Token: 0x040009B1 RID: 2481
		private Guid identifier;
	}
}
