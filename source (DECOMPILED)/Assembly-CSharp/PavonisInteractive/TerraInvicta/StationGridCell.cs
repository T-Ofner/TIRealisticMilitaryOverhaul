using System;
using UnityEngine;
using UnityEngine.Events;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000868 RID: 2152
	public class StationGridCell : HabGridCell
	{
		// Token: 0x06005080 RID: 20608 RVA: 0x002324FD File Offset: 0x002306FD
		protected override void CacheComponents()
		{
			base.CommonCacheComponents();
			this.habType = HabType.Station;
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x0023250C File Offset: 0x0023070C
		protected override void AddListeners()
		{
			this.cellButton.onClick.AddListener(new UnityAction(base.OnSelected));
		}

		// Token: 0x06005082 RID: 20610 RVA: 0x0023252A File Offset: 0x0023072A
		public override void SetPreviewer(IHabitatsPreviewer previewer)
		{
			this.Previewer = previewer;
		}

		// Token: 0x06005083 RID: 20611 RVA: 0x00232534 File Offset: 0x00230734
		public override void SetModule(string imageName, bool playerControlled, bool alien, TIHabModuleState module, TIHabState hab)
		{
			this.sectorIsPlayerControlled = playerControlled;
			base.habModule = module;
			if (imageName == "blank")
			{
				base.Hide();
				return;
			}
			if (module.moduleTemplate != null)
			{
				this.tier = module.moduleTemplate.tier;
			}
			else
			{
				this.tier = base.GetTier(imageName);
			}
			this.isEmpty = imageName.Contains("Empty");
			this.moduleCellConnectorImage.enabled = false;
			this.moduleCellRectTransform.localScale = Vector3.one * (float)(this.tier * 2 - 1);
			this.moduleCellRectTransform.localEulerAngles = new Vector3(0f, 0f, this.isEmpty ? (-this.moduleCellRectTransform.parent.localEulerAngles.z) : 0f);
			if (module.underConstruction)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(base.habModule.moduleTemplate.constructionIconResource(HabType.Station), this.moduleImage);
			}
			else
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(imageName, this.moduleImage);
			}
			base.SetPowerIcon(false);
			this.factionIcon.enabled = false;
			base.SetAllConnectionSprites(hab.IsAlien());
			if (this.tooltip != null)
			{
				this.tooltip.SetDelegate("BodyText", () => base.SetTooltip());
			}
			base.Show();
		}
	}
}
