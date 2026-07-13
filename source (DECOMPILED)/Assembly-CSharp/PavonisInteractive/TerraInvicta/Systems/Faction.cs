using System;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000980 RID: 2432
	[Serializable]
	public struct Faction : IComponentData
	{
		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06005C56 RID: 23638 RVA: 0x002B84E8 File Offset: 0x002B66E8
		public TIFactionState State
		{
			get
			{
				return this.ID.GetState<TIFactionState>(false);
			}
		}

		// Token: 0x0400418F RID: 16783
		public GameStateID ID;
	}
}
