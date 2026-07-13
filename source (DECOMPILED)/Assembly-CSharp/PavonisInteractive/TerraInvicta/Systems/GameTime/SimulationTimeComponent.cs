using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.GameTime
{
	// Token: 0x020009A3 RID: 2467
	public class SimulationTimeComponent : MonoBehaviour
	{
		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06005CF4 RID: 23796 RVA: 0x002BCFF8 File Offset: 0x002BB1F8
		public TIDateTime now
		{
			get
			{
				return this.state.Time_Now();
			}
		}

		// Token: 0x04004238 RID: 16952
		public TITimeState state;
	}
}
