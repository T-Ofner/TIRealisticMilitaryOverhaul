using System;

namespace HarmonyLib
{
	// Token: 0x0200005C RID: 92
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Parameter, AllowMultiple = true)]
	public class HarmonyArgument : Attribute
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000B84D File Offset: 0x00009A4D
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000B855 File Offset: 0x00009A55
		public string OriginalName { get; private set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000B85E File Offset: 0x00009A5E
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000B866 File Offset: 0x00009A66
		public int Index { get; private set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000B86F File Offset: 0x00009A6F
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0000B877 File Offset: 0x00009A77
		public string NewName { get; private set; }

		// Token: 0x06000194 RID: 404 RVA: 0x0000B880 File Offset: 0x00009A80
		public HarmonyArgument(string originalName)
			: this(originalName, null)
		{
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000B88A File Offset: 0x00009A8A
		public HarmonyArgument(int index)
			: this(index, null)
		{
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000B894 File Offset: 0x00009A94
		public HarmonyArgument(string originalName, string newName)
		{
			this.OriginalName = originalName;
			this.Index = -1;
			this.NewName = newName;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000B8B1 File Offset: 0x00009AB1
		public HarmonyArgument(int index, string name)
		{
			this.OriginalName = null;
			this.Index = index;
			this.NewName = name;
		}
	}
}
