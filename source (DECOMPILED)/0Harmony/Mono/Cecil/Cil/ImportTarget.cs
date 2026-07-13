using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F4 RID: 756
	internal sealed class ImportTarget
	{
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x0003DDE4 File Offset: 0x0003BFE4
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x0003DDEC File Offset: 0x0003BFEC
		public string Namespace
		{
			get
			{
				return this.@namespace;
			}
			set
			{
				this.@namespace = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0003DDF5 File Offset: 0x0003BFF5
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x0003DDFD File Offset: 0x0003BFFD
		public TypeReference Type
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

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x0003DE06 File Offset: 0x0003C006
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x0003DE0E File Offset: 0x0003C00E
		public AssemblyNameReference AssemblyReference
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

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0003DE17 File Offset: 0x0003C017
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x0003DE1F File Offset: 0x0003C01F
		public string Alias
		{
			get
			{
				return this.alias;
			}
			set
			{
				this.alias = value;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0003DE28 File Offset: 0x0003C028
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x0003DE30 File Offset: 0x0003C030
		public ImportTargetKind Kind
		{
			get
			{
				return this.kind;
			}
			set
			{
				this.kind = value;
			}
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x0003DE39 File Offset: 0x0003C039
		public ImportTarget(ImportTargetKind kind)
		{
			this.kind = kind;
		}

		// Token: 0x040009A2 RID: 2466
		internal ImportTargetKind kind;

		// Token: 0x040009A3 RID: 2467
		internal string @namespace;

		// Token: 0x040009A4 RID: 2468
		internal TypeReference type;

		// Token: 0x040009A5 RID: 2469
		internal AssemblyNameReference reference;

		// Token: 0x040009A6 RID: 2470
		internal string alias;
	}
}
