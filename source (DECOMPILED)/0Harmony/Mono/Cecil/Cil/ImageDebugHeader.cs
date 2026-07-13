using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002EA RID: 746
	internal sealed class ImageDebugHeader
	{
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001317 RID: 4887 RVA: 0x0003D937 File Offset: 0x0003BB37
		public bool HasEntries
		{
			get
			{
				return !this.entries.IsNullOrEmpty<ImageDebugHeaderEntry>();
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x0003D947 File Offset: 0x0003BB47
		public ImageDebugHeaderEntry[] Entries
		{
			get
			{
				return this.entries;
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0003D94F File Offset: 0x0003BB4F
		public ImageDebugHeader(ImageDebugHeaderEntry[] entries)
		{
			this.entries = entries ?? Empty<ImageDebugHeaderEntry>.Array;
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0003D967 File Offset: 0x0003BB67
		public ImageDebugHeader()
			: this(Empty<ImageDebugHeaderEntry>.Array)
		{
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0003D974 File Offset: 0x0003BB74
		public ImageDebugHeader(ImageDebugHeaderEntry entry)
			: this(new ImageDebugHeaderEntry[] { entry })
		{
		}

		// Token: 0x04000980 RID: 2432
		private readonly ImageDebugHeaderEntry[] entries;
	}
}
