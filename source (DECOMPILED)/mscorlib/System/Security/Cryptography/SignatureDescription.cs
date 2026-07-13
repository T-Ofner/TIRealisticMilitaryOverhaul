using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200068A RID: 1674
	[ComVisible(true)]
	public class SignatureDescription
	{
		// Token: 0x060047DE RID: 18398 RVA: 0x00002111 File Offset: 0x00000311
		public SignatureDescription()
		{
		}

		// Token: 0x060047DF RID: 18399 RVA: 0x00101074 File Offset: 0x000FF274
		public SignatureDescription(SecurityElement el)
		{
			if (el == null)
			{
				throw new ArgumentNullException("el");
			}
			this._strKey = el.SearchForTextOfTag("Key");
			this._strDigest = el.SearchForTextOfTag("Digest");
			this._strFormatter = el.SearchForTextOfTag("Formatter");
			this._strDeformatter = el.SearchForTextOfTag("Deformatter");
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060047E0 RID: 18400 RVA: 0x001010D9 File Offset: 0x000FF2D9
		// (set) Token: 0x060047E1 RID: 18401 RVA: 0x001010E1 File Offset: 0x000FF2E1
		public string KeyAlgorithm
		{
			get
			{
				return this._strKey;
			}
			set
			{
				this._strKey = value;
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060047E2 RID: 18402 RVA: 0x001010EA File Offset: 0x000FF2EA
		// (set) Token: 0x060047E3 RID: 18403 RVA: 0x001010F2 File Offset: 0x000FF2F2
		public string DigestAlgorithm
		{
			get
			{
				return this._strDigest;
			}
			set
			{
				this._strDigest = value;
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060047E4 RID: 18404 RVA: 0x001010FB File Offset: 0x000FF2FB
		// (set) Token: 0x060047E5 RID: 18405 RVA: 0x00101103 File Offset: 0x000FF303
		public string FormatterAlgorithm
		{
			get
			{
				return this._strFormatter;
			}
			set
			{
				this._strFormatter = value;
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060047E6 RID: 18406 RVA: 0x0010110C File Offset: 0x000FF30C
		// (set) Token: 0x060047E7 RID: 18407 RVA: 0x00101114 File Offset: 0x000FF314
		public string DeformatterAlgorithm
		{
			get
			{
				return this._strDeformatter;
			}
			set
			{
				this._strDeformatter = value;
			}
		}

		// Token: 0x060047E8 RID: 18408 RVA: 0x0010111D File Offset: 0x000FF31D
		public virtual AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key)
		{
			AsymmetricSignatureDeformatter asymmetricSignatureDeformatter = (AsymmetricSignatureDeformatter)CryptoConfig.CreateFromName(this._strDeformatter);
			asymmetricSignatureDeformatter.SetKey(key);
			return asymmetricSignatureDeformatter;
		}

		// Token: 0x060047E9 RID: 18409 RVA: 0x00101136 File Offset: 0x000FF336
		public virtual AsymmetricSignatureFormatter CreateFormatter(AsymmetricAlgorithm key)
		{
			AsymmetricSignatureFormatter asymmetricSignatureFormatter = (AsymmetricSignatureFormatter)CryptoConfig.CreateFromName(this._strFormatter);
			asymmetricSignatureFormatter.SetKey(key);
			return asymmetricSignatureFormatter;
		}

		// Token: 0x060047EA RID: 18410 RVA: 0x0010114F File Offset: 0x000FF34F
		public virtual HashAlgorithm CreateDigest()
		{
			return (HashAlgorithm)CryptoConfig.CreateFromName(this._strDigest);
		}

		// Token: 0x040024C7 RID: 9415
		private string _strKey;

		// Token: 0x040024C8 RID: 9416
		private string _strDigest;

		// Token: 0x040024C9 RID: 9417
		private string _strFormatter;

		// Token: 0x040024CA RID: 9418
		private string _strDeformatter;
	}
}
