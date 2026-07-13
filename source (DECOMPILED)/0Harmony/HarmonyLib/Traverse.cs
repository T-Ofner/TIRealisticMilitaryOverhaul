using System;

namespace HarmonyLib
{
	// Token: 0x020001AE RID: 430
	public class Traverse<T>
	{
		// Token: 0x06000746 RID: 1862 RVA: 0x00002B15 File Offset: 0x00000D15
		private Traverse()
		{
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00017F88 File Offset: 0x00016188
		public Traverse(Traverse traverse)
		{
			this.traverse = traverse;
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00017F97 File Offset: 0x00016197
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00017FA4 File Offset: 0x000161A4
		public T Value
		{
			get
			{
				return this.traverse.GetValue<T>();
			}
			set
			{
				this.traverse.SetValue(value);
			}
		}

		// Token: 0x04000232 RID: 562
		private readonly Traverse traverse;
	}
}
