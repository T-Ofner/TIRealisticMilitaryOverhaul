using System;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000552 RID: 1362
	public abstract class SingleMarkerController : MonoBehaviour, IMarkerControl
	{
		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x000BF80D File Offset: 0x000BDA0D
		// (set) Token: 0x060023FE RID: 9214 RVA: 0x000BF815 File Offset: 0x000BDA15
		private protected TIFactionState activePlayer { protected get; private set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x000BF81E File Offset: 0x000BDA1E
		// (set) Token: 0x06002400 RID: 9216 RVA: 0x000BF826 File Offset: 0x000BDA26
		private protected RegionController regionController { protected get; private set; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x000BF82F File Offset: 0x000BDA2F
		// (set) Token: 0x06002402 RID: 9218 RVA: 0x000BF837 File Offset: 0x000BDA37
		private protected TIRegionState region { protected get; private set; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06002403 RID: 9219 RVA: 0x000BF840 File Offset: 0x000BDA40
		// (set) Token: 0x06002404 RID: 9220 RVA: 0x000BF848 File Offset: 0x000BDA48
		private protected MarkerContainerController container { protected get; private set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06002405 RID: 9221 RVA: 0x000BF851 File Offset: 0x000BDA51
		// (set) Token: 0x06002406 RID: 9222 RVA: 0x000BF859 File Offset: 0x000BDA59
		private protected CameraManager cameraManager { protected get; private set; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x000BF862 File Offset: 0x000BDA62
		protected TINationState nation
		{
			get
			{
				return this.region.nation;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x000BF86F File Offset: 0x000BDA6F
		protected TIGameState globalCurrentTarget
		{
			get
			{
				return GeneralControlsController.UITargetedState;
			}
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x000BF876 File Offset: 0x000BDA76
		public virtual void InitializeWithRegion(RegionController regionController, MarkerContainerController container)
		{
			this.regionController = regionController;
			this.region = regionController.region;
			this.container = container;
			this.cameraManager = World.Active.GetExistingManager<CameraManager>();
			this.SetActivePlayer(true);
		}

		// Token: 0x0600240A RID: 9226
		public abstract void UpdateMarker();

		// Token: 0x0600240B RID: 9227 RVA: 0x000BF8A9 File Offset: 0x000BDAA9
		public void SetActivePlayer(bool startup)
		{
			this.activePlayer = GameControl.control.activePlayer;
			if (!startup)
			{
				this.UpdateMarker();
			}
		}
	}
}
