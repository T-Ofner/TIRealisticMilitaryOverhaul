using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002FD RID: 765
	internal sealed class EmbeddedSourceDebugInformation : CustomDebugInformation
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x0003E087 File Offset: 0x0003C287
		// (set) Token: 0x0600137D RID: 4989 RVA: 0x0003E09D File Offset: 0x0003C29D
		public byte[] Content
		{
			get
			{
				if (!this.resolved)
				{
					this.Resolve();
				}
				return this.content;
			}
			set
			{
				this.content = value;
				this.resolved = true;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x0003E0AD File Offset: 0x0003C2AD
		// (set) Token: 0x0600137F RID: 4991 RVA: 0x0003E0C3 File Offset: 0x0003C2C3
		public bool Compress
		{
			get
			{
				if (!this.resolved)
				{
					this.Resolve();
				}
				return this.compress;
			}
			set
			{
				this.compress = value;
				this.resolved = true;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x0003E0D3 File Offset: 0x0003C2D3
		public override CustomDebugInformationKind Kind
		{
			get
			{
				return CustomDebugInformationKind.EmbeddedSource;
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0003E0D6 File Offset: 0x0003C2D6
		internal EmbeddedSourceDebugInformation(uint index, MetadataReader debug_reader)
			: base(EmbeddedSourceDebugInformation.KindIdentifier)
		{
			this.index = index;
			this.debug_reader = debug_reader;
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x0003E0F1 File Offset: 0x0003C2F1
		public EmbeddedSourceDebugInformation(byte[] content, bool compress)
			: base(EmbeddedSourceDebugInformation.KindIdentifier)
		{
			this.resolved = true;
			this.content = content;
			this.compress = compress;
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x0003E113 File Offset: 0x0003C313
		internal byte[] ReadRawEmbeddedSourceDebugInformation()
		{
			if (this.debug_reader == null)
			{
				throw new InvalidOperationException();
			}
			return this.debug_reader.ReadRawEmbeddedSourceDebugInformation(this.index);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x0003E134 File Offset: 0x0003C334
		private void Resolve()
		{
			if (this.resolved)
			{
				return;
			}
			if (this.debug_reader == null)
			{
				throw new InvalidOperationException();
			}
			Row<byte[], bool> row = this.debug_reader.ReadEmbeddedSourceDebugInformation(this.index);
			this.content = row.Col1;
			this.compress = row.Col2;
			this.resolved = true;
		}

		// Token: 0x040009BC RID: 2492
		internal uint index;

		// Token: 0x040009BD RID: 2493
		internal MetadataReader debug_reader;

		// Token: 0x040009BE RID: 2494
		internal bool resolved;

		// Token: 0x040009BF RID: 2495
		internal byte[] content;

		// Token: 0x040009C0 RID: 2496
		internal bool compress;

		// Token: 0x040009C1 RID: 2497
		public static Guid KindIdentifier = new Guid("{0E8A571B-6926-466E-B4AD-8AB04611F5FE}");
	}
}
