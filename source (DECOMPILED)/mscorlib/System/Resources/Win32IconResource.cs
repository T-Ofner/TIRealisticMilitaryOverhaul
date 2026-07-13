using System;
using System.IO;

namespace System.Resources
{
	// Token: 0x020002B8 RID: 696
	internal class Win32IconResource : Win32Resource
	{
		// Token: 0x06001FC2 RID: 8130 RVA: 0x0007CF4E File Offset: 0x0007B14E
		public Win32IconResource(int id, int language, ICONDIRENTRY icon)
			: base(Win32ResourceType.RT_ICON, id, language)
		{
			this.icon = icon;
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x0007CF60 File Offset: 0x0007B160
		public ICONDIRENTRY Icon
		{
			get
			{
				return this.icon;
			}
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x0007CF68 File Offset: 0x0007B168
		public override void WriteTo(Stream s)
		{
			s.Write(this.icon.image, 0, this.icon.image.Length);
		}

		// Token: 0x04001148 RID: 4424
		private ICONDIRENTRY icon;
	}
}
