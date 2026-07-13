using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200069C RID: 1692
	public class TimeEventStart : GameEvent
	{
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06002897 RID: 10391 RVA: 0x000D9AD6 File Offset: 0x000D7CD6
		public TIGameState eventObject
		{
			get
			{
				return this.timeEvent.eventObject;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x000D9AE3 File Offset: 0x000D7CE3
		public TIGameState eventObject2
		{
			get
			{
				return this.timeEvent.eventObject2;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06002899 RID: 10393 RVA: 0x000D9AF0 File Offset: 0x000D7CF0
		public TIDataTemplate eventDataTemplate
		{
			get
			{
				return this.timeEvent.eventDataTemplate;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x000D9AFD File Offset: 0x000D7CFD
		public TIDateTime startTime
		{
			get
			{
				return this.timeEvent.time;
			}
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x000D9B0A File Offset: 0x000D7D0A
		public TimeEventStart(TITimeEvent timeEvent)
		{
			this.timeEvent = timeEvent;
		}

		// Token: 0x04001E96 RID: 7830
		public TITimeEvent timeEvent;
	}
}
