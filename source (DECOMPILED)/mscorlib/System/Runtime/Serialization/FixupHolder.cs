using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020006DC RID: 1756
	[Serializable]
	internal class FixupHolder
	{
		// Token: 0x06004A69 RID: 19049 RVA: 0x0010AC1E File Offset: 0x00108E1E
		internal FixupHolder(long id, object fixupInfo, int fixupType)
		{
			this.m_id = id;
			this.m_fixupInfo = fixupInfo;
			this.m_fixupType = fixupType;
		}

		// Token: 0x040026E2 RID: 9954
		internal const int ArrayFixup = 1;

		// Token: 0x040026E3 RID: 9955
		internal const int MemberFixup = 2;

		// Token: 0x040026E4 RID: 9956
		internal const int DelayedFixup = 4;

		// Token: 0x040026E5 RID: 9957
		internal long m_id;

		// Token: 0x040026E6 RID: 9958
		internal object m_fixupInfo;

		// Token: 0x040026E7 RID: 9959
		internal int m_fixupType;
	}
}
