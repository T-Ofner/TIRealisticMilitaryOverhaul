using System;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000983 RID: 2435
	[Serializable]
	public struct Nation : IComponentData
	{
		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06005C57 RID: 23639 RVA: 0x002B84F6 File Offset: 0x002B66F6
		public TINationState State
		{
			get
			{
				return this.ID.GetState<TINationState>(false);
			}
		}

		// Token: 0x04004190 RID: 16784
		public GameStateID ID;
	}
}
