using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200004C RID: 76
	public class AxisEventData : BaseEventData
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x000171C9 File Offset: 0x000153C9
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x000171D1 File Offset: 0x000153D1
		public Vector2 moveVector { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x000171DA File Offset: 0x000153DA
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x000171E2 File Offset: 0x000153E2
		public MoveDirection moveDir { get; set; }

		// Token: 0x06000503 RID: 1283 RVA: 0x000171EB File Offset: 0x000153EB
		public AxisEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
			this.moveVector = Vector2.zero;
			this.moveDir = MoveDirection.None;
		}
	}
}
