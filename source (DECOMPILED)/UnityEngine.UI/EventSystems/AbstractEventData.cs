using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200004D RID: 77
	public abstract class AbstractEventData
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x00017206 File Offset: 0x00015406
		public virtual void Reset()
		{
			this.m_Used = false;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001720F File Offset: 0x0001540F
		public virtual void Use()
		{
			this.m_Used = true;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00017218 File Offset: 0x00015418
		public virtual bool used
		{
			get
			{
				return this.m_Used;
			}
		}

		// Token: 0x040001AB RID: 427
		protected bool m_Used;
	}
}
