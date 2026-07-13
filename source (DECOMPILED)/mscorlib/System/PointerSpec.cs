using System;
using System.Text;

namespace System
{
	// Token: 0x02000249 RID: 585
	internal class PointerSpec : ModifierSpec
	{
		// Token: 0x06001B5B RID: 7003 RVA: 0x000674BE File Offset: 0x000656BE
		internal PointerSpec(int pointer_level)
		{
			this.pointer_level = pointer_level;
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x000674D0 File Offset: 0x000656D0
		public Type Resolve(Type type)
		{
			for (int i = 0; i < this.pointer_level; i++)
			{
				type = type.MakePointerType();
			}
			return type;
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000674F7 File Offset: 0x000656F7
		public StringBuilder Append(StringBuilder sb)
		{
			return sb.Append('*', this.pointer_level);
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00067507 File Offset: 0x00065707
		public override string ToString()
		{
			return this.Append(new StringBuilder()).ToString();
		}

		// Token: 0x04000F5D RID: 3933
		private int pointer_level;
	}
}
