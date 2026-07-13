using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public struct MultipleSubstitutionRecord
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000023F5 File Offset: 0x000005F5
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000023FD File Offset: 0x000005FD
		public uint targetGlyphID
		{
			get
			{
				return this.m_TargetGlyphID;
			}
			set
			{
				this.m_TargetGlyphID = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002406 File Offset: 0x00000606
		// (set) Token: 0x0600002D RID: 45 RVA: 0x0000240E File Offset: 0x0000060E
		public uint[] substituteGlyphIDs
		{
			get
			{
				return this.m_SubstituteGlyphIDs;
			}
			set
			{
				this.m_SubstituteGlyphIDs = value;
			}
		}

		// Token: 0x0400001A RID: 26
		[SerializeField]
		private uint m_TargetGlyphID;

		// Token: 0x0400001B RID: 27
		[SerializeField]
		private uint[] m_SubstituteGlyphIDs;
	}
}
