using System;
using PavonisInteractive.TerraInvicta.Actions;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Entities
{
	// Token: 0x0200095C RID: 2396
	public class Player : MonoBehaviour, IPlayerActionRunner
	{
		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06005B2E RID: 23342 RVA: 0x002B3E27 File Offset: 0x002B2027
		// (set) Token: 0x06005B2F RID: 23343 RVA: 0x002B3E2F File Offset: 0x002B202F
		public TIPlayerState state { get; private set; }

		// Token: 0x06005B30 RID: 23344 RVA: 0x002B3E38 File Offset: 0x002B2038
		[Inject]
		public void Construct(TIPlayerState playerState)
		{
			this.state = playerState;
		}

		// Token: 0x06005B31 RID: 23345 RVA: 0x002B3E41 File Offset: 0x002B2041
		public void StartAction(PlayerAction action)
		{
			action.Execute();
		}

		// Token: 0x02001309 RID: 4873
		public class Factory : Factory<TIPlayerState, Player>
		{
		}
	}
}
