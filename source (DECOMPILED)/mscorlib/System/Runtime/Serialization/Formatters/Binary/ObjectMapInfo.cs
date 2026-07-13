using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000730 RID: 1840
	internal sealed class ObjectMapInfo
	{
		// Token: 0x06004C3E RID: 19518 RVA: 0x00110739 File Offset: 0x0010E939
		internal ObjectMapInfo(int objectId, int numMembers, string[] memberNames, Type[] memberTypes)
		{
			this.objectId = objectId;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.memberTypes = memberTypes;
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x00110760 File Offset: 0x0010E960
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

		// Token: 0x0400289E RID: 10398
		internal int objectId;

		// Token: 0x0400289F RID: 10399
		private int numMembers;

		// Token: 0x040028A0 RID: 10400
		private string[] memberNames;

		// Token: 0x040028A1 RID: 10401
		private Type[] memberTypes;
	}
}
