using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020007D2 RID: 2002
	internal sealed class ObjectMapInfo
	{
		// Token: 0x0600471C RID: 18204 RVA: 0x000F3583 File Offset: 0x000F2583
		internal ObjectMapInfo(int objectId, int numMembers, string[] memberNames, Type[] memberTypes)
		{
			this.objectId = objectId;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.memberTypes = memberTypes;
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x000F35A8 File Offset: 0x000F25A8
		internal bool isCompatible(int numMembers, string[] memberNames, Type[] memberTypes)
		{
			bool flag = true;
			if (this.numMembers == numMembers)
			{
				for (int i = 0; i < numMembers; i++)
				{
					if (!this.memberNames[i].Equals(memberNames[i]))
					{
						flag = false;
						break;
					}
					if (memberTypes != null && this.memberTypes[i] != memberTypes[i])
					{
						flag = false;
						break;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x040023EB RID: 9195
		internal int objectId;

		// Token: 0x040023EC RID: 9196
		private int numMembers;

		// Token: 0x040023ED RID: 9197
		private string[] memberNames;

		// Token: 0x040023EE RID: 9198
		private Type[] memberTypes;
	}
}
