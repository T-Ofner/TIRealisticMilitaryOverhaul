using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x0200040B RID: 1035
	[ComVisible(true)]
	[Serializable]
	public class DaylightTime
	{
		// Token: 0x06003127 RID: 12583 RVA: 0x00002111 File Offset: 0x00000311
		private DaylightTime()
		{
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000B0EEC File Offset: 0x000AF0EC
		public DaylightTime(DateTime start, DateTime end, TimeSpan delta)
		{
			this.m_start = start;
			this.m_end = end;
			this.m_delta = delta;
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x000B0F09 File Offset: 0x000AF109
		public DateTime Start
		{
			get
			{
				return this.m_start;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600312A RID: 12586 RVA: 0x000B0F11 File Offset: 0x000AF111
		public DateTime End
		{
			get
			{
				return this.m_end;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x000B0F19 File Offset: 0x000AF119
		public TimeSpan Delta
		{
			get
			{
				return this.m_delta;
			}
		}

		// Token: 0x040019F1 RID: 6641
		internal DateTime m_start;

		// Token: 0x040019F2 RID: 6642
		internal DateTime m_end;

		// Token: 0x040019F3 RID: 6643
		internal TimeSpan m_delta;
	}
}
