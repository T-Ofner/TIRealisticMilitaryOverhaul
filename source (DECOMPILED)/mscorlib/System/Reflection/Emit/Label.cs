using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000367 RID: 871
	[ComVisible(true)]
	[Serializable]
	public struct Label
	{
		// Token: 0x06002746 RID: 10054 RVA: 0x0008BD5C File Offset: 0x00089F5C
		internal Label(int val)
		{
			this.label = val;
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x0008BD68 File Offset: 0x00089F68
		public override bool Equals(object obj)
		{
			bool flag = obj is Label;
			if (flag)
			{
				Label label = (Label)obj;
				flag = this.label == label.label;
			}
			return flag;
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x0008BD99 File Offset: 0x00089F99
		public bool Equals(Label obj)
		{
			return this.label == obj.label;
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0008BDA9 File Offset: 0x00089FA9
		public static bool operator ==(Label a, Label b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x0008BDB3 File Offset: 0x00089FB3
		public static bool operator !=(Label a, Label b)
		{
			return !(a == b);
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0008BDBF File Offset: 0x00089FBF
		public override int GetHashCode()
		{
			return this.label.GetHashCode();
		}

		// Token: 0x04001460 RID: 5216
		internal int label;
	}
}
