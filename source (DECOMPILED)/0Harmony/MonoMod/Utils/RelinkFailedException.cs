using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mono.Cecil;

namespace MonoMod.Utils
{
	// Token: 0x020008B8 RID: 2232
	[NullableContext(1)]
	[Nullable(0)]
	[Serializable]
	internal class RelinkFailedException : Exception
	{
		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06002DEC RID: 11756 RVA: 0x000A05E2 File Offset: 0x0009E7E2
		public IMetadataTokenProvider MTP { get; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x000A05EA File Offset: 0x0009E7EA
		[Nullable(2)]
		public IMetadataTokenProvider Context
		{
			[NullableContext(2)]
			get;
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x000A05F2 File Offset: 0x0009E7F2
		public RelinkFailedException(IMetadataTokenProvider mtp, [Nullable(2)] IMetadataTokenProvider context = null)
			: this(RelinkFailedException.Format("MonoMod failed relinking", mtp, context), mtp, context)
		{
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000A0608 File Offset: 0x0009E808
		public RelinkFailedException(string message, IMetadataTokenProvider mtp, [Nullable(2)] IMetadataTokenProvider context = null)
			: base(message)
		{
			this.MTP = mtp;
			this.Context = context;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000A061F File Offset: 0x0009E81F
		public RelinkFailedException(string message, Exception innerException, IMetadataTokenProvider mtp, [Nullable(2)] IMetadataTokenProvider context = null)
			: base(message ?? RelinkFailedException.Format("MonoMod failed relinking", mtp, context), innerException)
		{
			this.MTP = mtp;
			this.Context = context;
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x000A064C File Offset: 0x0009E84C
		protected static string Format(string message, IMetadataTokenProvider mtp, [Nullable(2)] IMetadataTokenProvider context)
		{
			if (mtp == null && context == null)
			{
				return message;
			}
			StringBuilder stringBuilder = new StringBuilder(message);
			stringBuilder.Append(' ');
			if (mtp != null)
			{
				stringBuilder.Append(mtp.ToString());
			}
			if (context != null)
			{
				stringBuilder.Append(' ');
			}
			if (context != null)
			{
				stringBuilder.Append("(context: ").Append(context.ToString()).Append(')');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04003ACF RID: 15055
		public const string DefaultMessage = "MonoMod failed relinking";
	}
}
