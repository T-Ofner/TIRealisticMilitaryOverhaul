using System;

namespace UnityEngine
{
	// Token: 0x0200020B RID: 523
	public class WaitForSecondsRealtime : CustomYieldInstruction
	{
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x00024369 File Offset: 0x00022569
		// (set) Token: 0x0600164A RID: 5706 RVA: 0x00024371 File Offset: 0x00022571
		public float waitTime { get; set; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600164B RID: 5707 RVA: 0x0002437C File Offset: 0x0002257C
		public override bool keepWaiting
		{
			get
			{
				bool flag = this.m_WaitUntilTime < 0f;
				if (flag)
				{
					this.m_WaitUntilTime = Time.realtimeSinceStartup + this.waitTime;
				}
				bool flag2 = Time.realtimeSinceStartup < this.m_WaitUntilTime;
				bool flag3 = !flag2;
				if (flag3)
				{
					this.Reset();
				}
				return flag2;
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000243D3 File Offset: 0x000225D3
		public WaitForSecondsRealtime(float time)
		{
			this.waitTime = time;
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x000243F0 File Offset: 0x000225F0
		public override void Reset()
		{
			this.m_WaitUntilTime = -1f;
		}

		// Token: 0x04000796 RID: 1942
		private float m_WaitUntilTime = -1f;
	}
}
