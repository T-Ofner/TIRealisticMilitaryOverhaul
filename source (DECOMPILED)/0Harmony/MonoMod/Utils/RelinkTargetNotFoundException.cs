using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils
{
	// Token: 0x020008B9 RID: 2233
	[NullableContext(1)]
	[Nullable(0)]
	[Serializable]
	internal class RelinkTargetNotFoundException : RelinkFailedException
	{
		// Token: 0x06002DF2 RID: 11762 RVA: 0x000A06B4 File Offset: 0x0009E8B4
		public RelinkTargetNotFoundException(IMetadataTokenProvider mtp, [Nullable(2)] IMetadataTokenProvider context = null)
			: base(RelinkFailedException.Format("MonoMod relinker failed finding", mtp, context), mtp, context)
		{
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000A06CA File Offset: 0x0009E8CA
		public RelinkTargetNotFoundException(string message, IMetadataTokenProvider mtp, [Nullable(2)] IMetadataTokenProvider context = null)
			: base(message ?? "MonoMod relinker failed finding", mtp, context)
		{
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000A06DE File Offset: 0x0009E8DE
		public RelinkTargetNotFoundException(string message, Exception innerException, IMetadataTokenProvider mtp, [Nullable(2)] IMetadataTokenProvider context = null)
			: base(message ?? "MonoMod relinker failed finding", innerException, mtp, context)
		{
		}

		// Token: 0x04003AD2 RID: 15058
		public new const string DefaultMessage = "MonoMod relinker failed finding";
	}
}
