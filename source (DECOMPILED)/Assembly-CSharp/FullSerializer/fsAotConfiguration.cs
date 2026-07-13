using System;
using System.Collections.Generic;
using UnityEngine;

namespace FullSerializer
{
	// Token: 0x02000450 RID: 1104
	public class fsAotConfiguration : ScriptableObject
	{
		// Token: 0x06001751 RID: 5969 RVA: 0x0007952C File Offset: 0x0007772C
		public bool TryFindEntry(Type type, out fsAotConfiguration.Entry result)
		{
			string fullName = type.FullName;
			foreach (fsAotConfiguration.Entry entry in this.aotTypes)
			{
				if (entry.FullTypeName == fullName)
				{
					result = entry;
					return true;
				}
			}
			result = default(fsAotConfiguration.Entry);
			return false;
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000795A4 File Offset: 0x000777A4
		public void UpdateOrAddEntry(fsAotConfiguration.Entry entry)
		{
			for (int i = 0; i < this.aotTypes.Count; i++)
			{
				if (this.aotTypes[i].FullTypeName == entry.FullTypeName)
				{
					this.aotTypes[i] = entry;
					return;
				}
			}
			this.aotTypes.Add(entry);
		}

		// Token: 0x0400154E RID: 5454
		public List<fsAotConfiguration.Entry> aotTypes = new List<fsAotConfiguration.Entry>();

		// Token: 0x0400154F RID: 5455
		public string outputDirectory = "Assets/AotModels";

		// Token: 0x02000C3F RID: 3135
		public enum AotState
		{
			// Token: 0x04004D58 RID: 19800
			Default,
			// Token: 0x04004D59 RID: 19801
			Enabled,
			// Token: 0x04004D5A RID: 19802
			Disabled
		}

		// Token: 0x02000C40 RID: 3136
		[Serializable]
		public struct Entry
		{
			// Token: 0x06006BB9 RID: 27577 RVA: 0x002FAB0B File Offset: 0x002F8D0B
			public Entry(Type type)
			{
				this.FullTypeName = type.FullName;
				this.State = fsAotConfiguration.AotState.Default;
			}

			// Token: 0x06006BBA RID: 27578 RVA: 0x002FAB20 File Offset: 0x002F8D20
			public Entry(Type type, fsAotConfiguration.AotState state)
			{
				this.FullTypeName = type.FullName;
				this.State = state;
			}

			// Token: 0x04004D5B RID: 19803
			public fsAotConfiguration.AotState State;

			// Token: 0x04004D5C RID: 19804
			public string FullTypeName;
		}
	}
}
