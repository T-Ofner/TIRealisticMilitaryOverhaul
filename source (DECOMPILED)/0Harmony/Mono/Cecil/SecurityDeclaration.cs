using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000279 RID: 633
	internal sealed class SecurityDeclaration
	{
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0002EF73 File Offset: 0x0002D173
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x0002EF7B File Offset: 0x0002D17B
		public SecurityAction Action
		{
			get
			{
				return this.action;
			}
			set
			{
				this.action = value;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0002EF84 File Offset: 0x0002D184
		public bool HasSecurityAttributes
		{
			get
			{
				this.Resolve();
				return !this.security_attributes.IsNullOrEmpty<SecurityAttribute>();
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x0002EF9A File Offset: 0x0002D19A
		public Collection<SecurityAttribute> SecurityAttributes
		{
			get
			{
				this.Resolve();
				if (this.security_attributes == null)
				{
					Interlocked.CompareExchange<Collection<SecurityAttribute>>(ref this.security_attributes, new Collection<SecurityAttribute>(), null);
				}
				return this.security_attributes;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x0002EFC2 File Offset: 0x0002D1C2
		internal bool HasImage
		{
			get
			{
				return this.module != null && this.module.HasImage;
			}
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0002EFD9 File Offset: 0x0002D1D9
		internal SecurityDeclaration(SecurityAction action, uint signature, ModuleDefinition module)
		{
			this.action = action;
			this.signature = signature;
			this.module = module;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x0002EFF6 File Offset: 0x0002D1F6
		public SecurityDeclaration(SecurityAction action)
		{
			this.action = action;
			this.resolved = true;
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0002F00C File Offset: 0x0002D20C
		public SecurityDeclaration(SecurityAction action, byte[] blob)
		{
			this.action = action;
			this.resolved = false;
			this.blob = blob;
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x0002F02C File Offset: 0x0002D22C
		public byte[] GetBlob()
		{
			if (this.blob != null)
			{
				return this.blob;
			}
			if (!this.HasImage || this.signature == 0U)
			{
				throw new NotSupportedException();
			}
			return this.module.Read<SecurityDeclaration, byte[]>(ref this.blob, this, (SecurityDeclaration declaration, MetadataReader reader) => reader.ReadSecurityDeclarationBlob(declaration.signature));
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0002F090 File Offset: 0x0002D290
		private void Resolve()
		{
			if (this.resolved || !this.HasImage)
			{
				return;
			}
			object syncRoot = this.module.SyncRoot;
			lock (syncRoot)
			{
				if (!this.resolved)
				{
					this.module.Read<SecurityDeclaration>(this, delegate(SecurityDeclaration declaration, MetadataReader reader)
					{
						reader.ReadSecurityDeclarationSignature(declaration);
					});
					this.resolved = true;
				}
			}
		}

		// Token: 0x040004F5 RID: 1269
		internal readonly uint signature;

		// Token: 0x040004F6 RID: 1270
		private byte[] blob;

		// Token: 0x040004F7 RID: 1271
		private readonly ModuleDefinition module;

		// Token: 0x040004F8 RID: 1272
		internal bool resolved;

		// Token: 0x040004F9 RID: 1273
		private SecurityAction action;

		// Token: 0x040004FA RID: 1274
		internal Collection<SecurityAttribute> security_attributes;
	}
}
