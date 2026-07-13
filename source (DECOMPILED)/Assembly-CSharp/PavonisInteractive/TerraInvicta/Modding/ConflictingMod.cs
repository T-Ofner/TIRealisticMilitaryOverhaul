using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Modding
{
	// Token: 0x02000950 RID: 2384
	public class ConflictingMod
	{
		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06005AAA RID: 23210 RVA: 0x002B319C File Offset: 0x002B139C
		// (set) Token: 0x06005AAB RID: 23211 RVA: 0x002B31A4 File Offset: 0x002B13A4
		public object Mod { get; set; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06005AAC RID: 23212 RVA: 0x002B31AD File Offset: 0x002B13AD
		// (set) Token: 0x06005AAD RID: 23213 RVA: 0x002B31B5 File Offset: 0x002B13B5
		public List<string> Description { get; set; } = new List<string>();
	}
}
