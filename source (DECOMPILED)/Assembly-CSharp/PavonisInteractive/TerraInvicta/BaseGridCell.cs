using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200085D RID: 2141
	public class BaseGridCell : HabGridCell
	{
		// Token: 0x06004F36 RID: 20278 RVA: 0x0022255F File Offset: 0x0022075F
		protected override void CacheComponents()
		{
			base.CommonCacheComponents();
			if (this.moduleCellRectTransform != null)
			{
				this.moduleCellRotation = this.moduleCellRectTransform.localEulerAngles.z;
			}
			this.habType = HabType.Base;
		}

		// Token: 0x06004F37 RID: 20279 RVA: 0x00222594 File Offset: 0x00220794
		protected override void AddListeners()
		{
			if (this.connectionSectorOnly)
			{
				this.cellButton.interactable = false;
				this.cellImage.color = this.hiddenColor;
				return;
			}
			this.cellButton.onClick.AddListener(new UnityAction(base.OnSelected));
		}

		// Token: 0x06004F38 RID: 20280 RVA: 0x002225E3 File Offset: 0x002207E3
		public override void SetPreviewer(IHabitatsPreviewer previewer)
		{
			this.Previewer = previewer;
		}

		// Token: 0x06004F39 RID: 20281 RVA: 0x002225EC File Offset: 0x002207EC
		public override void SetInteractable(bool interactable)
		{
			if (!this.connectionSectorOnly)
			{
				base.SetInteractable(interactable);
			}
		}

		// Token: 0x06004F3A RID: 20282 RVA: 0x00222600 File Offset: 0x00220800
		public override void SetModule(string imageName, bool playerControlled, bool alien, TIHabModuleState moduleState, TIHabState hab)
		{
			if (!this.connectionSectorOnly)
			{
				this.sectorIsPlayerControlled = playerControlled;
				base.habModule = moduleState;
				if (imageName == "blank")
				{
					base.Hide();
					return;
				}
				if (moduleState.moduleTemplate != null)
				{
					this.tier = moduleState.moduleTemplate.tier;
				}
				else
				{
					this.tier = base.GetTier(imageName);
				}
				this.isEmpty = imageName.Contains("Empty");
				if (this.moduleCellConnectorImage != null)
				{
					this.moduleCellConnectorImage.enabled = false;
				}
				if (moduleState.moduleTemplate != null && moduleState.mineLocation)
				{
					if (moduleState.moduleTemplate.tier == 1)
					{
						this.moduleCellRectTransform.localScale = Vector3.one * 5f;
					}
					else
					{
						this.moduleCellRectTransform.localScale = Vector3.one * 5f;
					}
				}
				else
				{
					this.moduleCellRectTransform.localScale = Vector3.one * (float)(this.tier * 2 - 1);
				}
				this.moduleCellRectTransform.localEulerAngles = new Vector3(0f, 0f, this.isEmpty ? (-this.moduleCellRectTransform.parent.localEulerAngles.z) : this.moduleCellRotation);
				if (moduleState.underConstruction)
				{
					string text = moduleState.moduleTemplate.constructionIconResource(HabType.Base);
					GameControl.assetLoader.LoadAssetForImageAssignment(text, this.moduleImage);
				}
				else
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(imageName, this.moduleImage);
				}
				base.SetAllConnectionSprites(hab.IsAlien());
				base.SetPowerIcon(false);
				this.factionIcon.enabled = false;
				if (this.tooltip != null)
				{
					this.tooltip.SetDelegate("BodyText", () => base.SetTooltip());
				}
				base.Show();
			}
		}

		// Token: 0x06004F3B RID: 20283 RVA: 0x002227D4 File Offset: 0x002209D4
		public override void SetGridCellSize(Vector2 size)
		{
			if (!this.isEmpty && TIHabState.IsMineSlot(this.sector, this.module, HabType.Base))
			{
				this.gridLayoutGroup.cellSize = size;
				if (this.moduleCellRectTransform != null)
				{
					this.moduleCellRectTransform.sizeDelta = new Vector2(size.x * 4f, size.y);
					return;
				}
			}
			else
			{
				base.SetGridCellSize(size);
			}
		}

		// Token: 0x06004F3C RID: 20284 RVA: 0x00222841 File Offset: 0x00220A41
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (!this.connectionSectorOnly)
			{
				base.OnPointerEnter(eventData);
			}
		}

		// Token: 0x06004F3D RID: 20285 RVA: 0x00222852 File Offset: 0x00220A52
		public override void OnPointerExit(PointerEventData eventData)
		{
			if (!this.connectionSectorOnly)
			{
				base.OnPointerExit(eventData);
			}
		}

		// Token: 0x06004F3E RID: 20286 RVA: 0x00222863 File Offset: 0x00220A63
		protected override bool CanDropItemHere()
		{
			return !this.connectionSectorOnly && base.CanDropItemHere();
		}

		// Token: 0x0400328F RID: 12943
		private float moduleCellRotation;
	}
}
