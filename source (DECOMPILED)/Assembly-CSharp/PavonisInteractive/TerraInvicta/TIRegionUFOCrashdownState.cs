using System;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200076F RID: 1903
	public class TIRegionUFOCrashdownState : TIRegionAlienEntityState
	{
		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06003AAB RID: 15019 RVA: 0x0015A01A File Offset: 0x0015821A
		// (set) Token: 0x06003AAC RID: 15020 RVA: 0x0015A022 File Offset: 0x00158222
		public bool crashdownPresent { get; private set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06003AAD RID: 15021 RVA: 0x0015A02B File Offset: 0x0015822B
		// (set) Token: 0x06003AAE RID: 15022 RVA: 0x0015A033 File Offset: 0x00158233
		public TIDateTime crashdownTime { get; private set; }

		// Token: 0x06003AAF RID: 15023 RVA: 0x0015A03C File Offset: 0x0015823C
		public override bool Extant()
		{
			return this.crashdownPresent;
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x0015A044 File Offset: 0x00158244
		public override string GetIconResourcePath(TIFactionState faction)
		{
			return TemplateManager.global.pathGeoscapeCrashdown;
		}

		// Token: 0x06003AB1 RID: 15025 RVA: 0x0015A050 File Offset: 0x00158250
		public override string GetIllustrationPath(TIFactionState faction)
		{
			return TemplateManager.global.illus_crashedUFO;
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06003AB2 RID: 15026 RVA: 0x0015A05C File Offset: 0x0015825C
		public override TIRegionUFOCrashdownState ref_UFOCrashdown
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06003AB3 RID: 15027 RVA: 0x0015A05F File Offset: 0x0015825F
		public override bool isRegionUFOCrashdown
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x0015A062 File Offset: 0x00158262
		public override void PostGlobalGameStateCreateInit_2()
		{
			base.PostGlobalGameStateCreateInit_2();
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x0015A07A File Offset: 0x0015827A
		public void InitWithRegionState(TIRegionState region)
		{
			if (!this.gameStateSubjectCreated)
			{
				this.templateName = region.template.dataName;
				base.region = region;
				this.gameStateSubjectCreated = true;
			}
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x0015A0A3 File Offset: 0x001582A3
		public void SetAsInitialCrashdownRegion()
		{
			this.crashdownPresent = true;
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x0015A0AC File Offset: 0x001582AC
		public void TriggerCrashdown()
		{
			this.crashdownPresent = true;
			this.crashdownTime = new TIDateTime(this.gameTime.currentTime);
			foreach (TIFactionState tifactionState in GameStateManager.IterateByClass<TIFactionState>(false))
			{
				tifactionState.SetIntel(this, 1f, null, false);
			}
			base.region.xenoforming.ChangeXenoformingLevel(0.001f);
			GameControl.eventManager.TriggerEvent(new AlienCrashdownInRegion(base.region), null, new object[] { base.region });
			TINotificationQueueState.LogAlienCrashdown(base.region);
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x0015A160 File Offset: 0x00158360
		public void ExpireCrashdownForFaction(TIFactionState faction)
		{
			faction.ExpireIntel(this, true);
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x0015A16C File Offset: 0x0015836C
		public void ExpireUFOCrashdownForAll()
		{
			this.crashdownPresent = false;
			foreach (TIFactionState tifactionState in GameStateManager.IterateByClass<TIFactionState>(false))
			{
				this.ExpireCrashdownForFaction(tifactionState);
			}
			GameControl.eventManager.TriggerEvent(new AlienRegionEntityUpdated(this, base.region), null, new object[] { base.region });
		}

		// Token: 0x04002537 RID: 9527
		private GameTimeManager gameTime;
	}
}
