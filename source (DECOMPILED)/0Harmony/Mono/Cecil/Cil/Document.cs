using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002CE RID: 718
	internal sealed class Document : DebugInformation
	{
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x0003A2CE File Offset: 0x000384CE
		// (set) Token: 0x0600121F RID: 4639 RVA: 0x0003A2D6 File Offset: 0x000384D6
		public string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				this.url = value;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x0003A2DF File Offset: 0x000384DF
		// (set) Token: 0x06001221 RID: 4641 RVA: 0x0003A2EC File Offset: 0x000384EC
		public DocumentType Type
		{
			get
			{
				return this.type.ToType();
			}
			set
			{
				this.type = value.ToGuid();
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x0003A2FA File Offset: 0x000384FA
		// (set) Token: 0x06001223 RID: 4643 RVA: 0x0003A302 File Offset: 0x00038502
		public Guid TypeGuid
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0003A30B File Offset: 0x0003850B
		// (set) Token: 0x06001225 RID: 4645 RVA: 0x0003A318 File Offset: 0x00038518
		public DocumentHashAlgorithm HashAlgorithm
		{
			get
			{
				return this.hash_algorithm.ToHashAlgorithm();
			}
			set
			{
				this.hash_algorithm = value.ToGuid();
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0003A326 File Offset: 0x00038526
		// (set) Token: 0x06001227 RID: 4647 RVA: 0x0003A32E File Offset: 0x0003852E
		public Guid HashAlgorithmGuid
		{
			get
			{
				return this.hash_algorithm;
			}
			set
			{
				this.hash_algorithm = value;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x0003A337 File Offset: 0x00038537
		// (set) Token: 0x06001229 RID: 4649 RVA: 0x0003A344 File Offset: 0x00038544
		public DocumentLanguage Language
		{
			get
			{
				return this.language.ToLanguage();
			}
			set
			{
				this.language = value.ToGuid();
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x0003A352 File Offset: 0x00038552
		// (set) Token: 0x0600122B RID: 4651 RVA: 0x0003A35A File Offset: 0x0003855A
		public Guid LanguageGuid
		{
			get
			{
				return this.language;
			}
			set
			{
				this.language = value;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x0003A363 File Offset: 0x00038563
		// (set) Token: 0x0600122D RID: 4653 RVA: 0x0003A370 File Offset: 0x00038570
		public DocumentLanguageVendor LanguageVendor
		{
			get
			{
				return this.language_vendor.ToVendor();
			}
			set
			{
				this.language_vendor = value.ToGuid();
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x0003A37E File Offset: 0x0003857E
		// (set) Token: 0x0600122F RID: 4655 RVA: 0x0003A386 File Offset: 0x00038586
		public Guid LanguageVendorGuid
		{
			get
			{
				return this.language_vendor;
			}
			set
			{
				this.language_vendor = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x0003A38F File Offset: 0x0003858F
		// (set) Token: 0x06001231 RID: 4657 RVA: 0x0003A397 File Offset: 0x00038597
		public byte[] Hash
		{
			get
			{
				return this.hash;
			}
			set
			{
				this.hash = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x0003A3A0 File Offset: 0x000385A0
		// (set) Token: 0x06001233 RID: 4659 RVA: 0x0003A3A8 File Offset: 0x000385A8
		public byte[] EmbeddedSource
		{
			get
			{
				return this.embedded_source;
			}
			set
			{
				this.embedded_source = value;
			}
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x0003A3B1 File Offset: 0x000385B1
		public Document(string url)
		{
			this.url = url;
			this.hash = Empty<byte>.Array;
			this.embedded_source = Empty<byte>.Array;
			this.token = new MetadataToken(TokenType.Document);
		}

		// Token: 0x04000801 RID: 2049
		private string url;

		// Token: 0x04000802 RID: 2050
		private Guid type;

		// Token: 0x04000803 RID: 2051
		private Guid hash_algorithm;

		// Token: 0x04000804 RID: 2052
		private Guid language;

		// Token: 0x04000805 RID: 2053
		private Guid language_vendor;

		// Token: 0x04000806 RID: 2054
		private byte[] hash;

		// Token: 0x04000807 RID: 2055
		private byte[] embedded_source;
	}
}
