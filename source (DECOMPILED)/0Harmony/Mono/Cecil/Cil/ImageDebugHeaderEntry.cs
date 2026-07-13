using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002EB RID: 747
	internal sealed class ImageDebugHeaderEntry
	{
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x0003D986 File Offset: 0x0003BB86
		// (set) Token: 0x0600131D RID: 4893 RVA: 0x0003D98E File Offset: 0x0003BB8E
		public ImageDebugDirectory Directory
		{
			get
			{
				return this.directory;
			}
			internal set
			{
				this.directory = value;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x0003D997 File Offset: 0x0003BB97
		public byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x0003D99F File Offset: 0x0003BB9F
		public ImageDebugHeaderEntry(ImageDebugDirectory directory, byte[] data)
		{
			this.directory = directory;
			this.data = data ?? Empty<byte>.Array;
		}

		// Token: 0x04000981 RID: 2433
		private ImageDebugDirectory directory;

		// Token: 0x04000982 RID: 2434
		private readonly byte[] data;
	}
}
