using System;
using System.IO;

namespace System.Resources
{
	// Token: 0x020002B7 RID: 695
	internal class Win32EncodedResource : Win32Resource
	{
		// Token: 0x06001FBF RID: 8127 RVA: 0x0007CF1C File Offset: 0x0007B11C
		internal Win32EncodedResource(NameOrId type, NameOrId name, int language, byte[] data)
			: base(type, name, language)
		{
			this.data = data;
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001FC0 RID: 8128 RVA: 0x0007CF2F File Offset: 0x0007B12F
		public byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x0007CF37 File Offset: 0x0007B137
		public override void WriteTo(Stream s)
		{
			s.Write(this.data, 0, this.data.Length);
		}

		// Token: 0x04001147 RID: 4423
		private byte[] data;
	}
}
