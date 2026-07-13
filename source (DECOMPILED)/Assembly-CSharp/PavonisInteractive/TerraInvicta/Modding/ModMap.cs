using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Modding
{
	// Token: 0x0200094E RID: 2382
	public class ModMap
	{
		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06005A96 RID: 23190 RVA: 0x002B2B0D File Offset: 0x002B0D0D
		// (set) Token: 0x06005A97 RID: 23191 RVA: 0x002B2B15 File Offset: 0x002B0D15
		public string FilePath { get; set; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06005A98 RID: 23192 RVA: 0x002B2B1E File Offset: 0x002B0D1E
		// (set) Token: 0x06005A99 RID: 23193 RVA: 0x002B2B26 File Offset: 0x002B0D26
		public string Hash { get; set; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06005A9A RID: 23194 RVA: 0x002B2B2F File Offset: 0x002B0D2F
		// (set) Token: 0x06005A9B RID: 23195 RVA: 0x002B2B37 File Offset: 0x002B0D37
		public bool Valid { get; set; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06005A9C RID: 23196 RVA: 0x002B2B40 File Offset: 0x002B0D40
		// (set) Token: 0x06005A9D RID: 23197 RVA: 0x002B2B48 File Offset: 0x002B0D48
		public List<string> errorMessages { get; set; } = new List<string>();
	}
}
