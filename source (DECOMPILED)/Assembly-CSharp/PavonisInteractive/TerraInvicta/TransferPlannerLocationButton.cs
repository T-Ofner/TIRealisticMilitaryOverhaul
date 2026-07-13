using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000880 RID: 2176
	public class TransferPlannerLocationButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x0600513B RID: 20795 RVA: 0x0023A7C6 File Offset: 0x002389C6
		public bool isDestination
		{
			get
			{
				return !this.isOrigin;
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x0600513C RID: 20796 RVA: 0x0023A7D1 File Offset: 0x002389D1
		public TransferPlanner TransferPlanner
		{
			get
			{
				return base.GetComponentInParent<TransferPlanner>();
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x0600513D RID: 20797 RVA: 0x0023A7D9 File Offset: 0x002389D9
		// (set) Token: 0x0600513E RID: 20798 RVA: 0x0023A7E4 File Offset: 0x002389E4
		public ITransferTarget SelectedLocation
		{
			get
			{
				return this.selectedLocation;
			}
			set
			{
				if (value == this.selectedLocation)
				{
					return;
				}
				this.selectedLocation = value;
				if (this.isOrigin && this.SelectionIsFleet)
				{
					this.TransferPlanner.accelerationInputField.text = (this.SelectedFleet.cruiseAcceleration_gs * 1000f).ToString("N1");
					this.TransferPlanner.dvInputField.text = this.SelectedFleet.currentDeltaV_kps.ToString("N1");
				}
				this.TransferPlanner.UpdateThrustProfile();
				if (this.SelectedGameState.ref_orbit != null)
				{
					string text = null;
					if (this.SelectionIsFleet)
					{
						text = "UI.Intel.FleetInOrbit";
					}
					else if (this.SelectionIsHab)
					{
						text = "UI.Intel.StationInOrbit";
					}
					if (text != null)
					{
						this.text.text = Loc.T(text, new object[]
						{
							this.SelectedGameState.GetDisplayName(GameControl.control.activePlayer),
							this.SelectedGameState.ref_orbit.displayName
						});
						return;
					}
					this.text.text = this.SelectedGameState.GetDisplayName(GameControl.control.activePlayer);
					return;
				}
				else
				{
					if (this.SelectionIsHab)
					{
						this.text.text = Loc.T("UI.Intel.BaseOnSpaceBody", new object[]
						{
							this.SelectedGameState.GetDisplayName(GameControl.control.activePlayer),
							this.SelectedGameState.ref_naturalSpaceObject.displayName
						});
						return;
					}
					this.text.text = Loc.T(this.SelectedGameState.GetDisplayName(GameControl.control.activePlayer));
					return;
				}
			}
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x0600513F RID: 20799 RVA: 0x0023A984 File Offset: 0x00238B84
		public TIGameState SelectedGameState
		{
			get
			{
				return this.selectedLocation as TIGameState;
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06005140 RID: 20800 RVA: 0x0023A991 File Offset: 0x00238B91
		public TISpaceFleetState SelectedFleet
		{
			get
			{
				return this.selectedLocation as TISpaceFleetState;
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06005141 RID: 20801 RVA: 0x0023A99E File Offset: 0x00238B9E
		public bool SelectionIsFleet
		{
			get
			{
				return this.SelectedFleet != null;
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06005142 RID: 20802 RVA: 0x0023A9AC File Offset: 0x00238BAC
		public TIHabState SelectedHab
		{
			get
			{
				return this.selectedLocation as TIHabState;
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06005143 RID: 20803 RVA: 0x0023A9B9 File Offset: 0x00238BB9
		public bool SelectionIsHab
		{
			get
			{
				return this.SelectedHab != null;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06005144 RID: 20804 RVA: 0x0023A9C7 File Offset: 0x00238BC7
		public TIOrbitState SelectedOrbit
		{
			get
			{
				return this.selectedLocation as TIOrbitState;
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06005145 RID: 20805 RVA: 0x0023A9D4 File Offset: 0x00238BD4
		public bool SelectionIsOrbit
		{
			get
			{
				return this.SelectedOrbit != null;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06005146 RID: 20806 RVA: 0x0023A9E2 File Offset: 0x00238BE2
		// (set) Token: 0x06005147 RID: 20807 RVA: 0x0023A9E9 File Offset: 0x00238BE9
		public static TransferPlannerLocationButton SelectedLocationButton { get; private set; }

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06005148 RID: 20808 RVA: 0x0023A9F1 File Offset: 0x00238BF1
		public bool IsSelected
		{
			get
			{
				return TransferPlannerLocationButton.SelectedLocationButton == this;
			}
		}

		// Token: 0x06005149 RID: 20809 RVA: 0x0023A9FE File Offset: 0x00238BFE
		private void Start()
		{
			this.UpdateText();
		}

		// Token: 0x0600514A RID: 20810 RVA: 0x0023AA08 File Offset: 0x00238C08
		private void Update()
		{
			if (this.isHovered)
			{
				this.BackgroundImage.color = this.HoveredColor;
				return;
			}
			if (this.IsSelected)
			{
				this.BackgroundImage.color = this.SelectedColor;
				return;
			}
			this.BackgroundImage.color = this.RestColor;
		}

		// Token: 0x0600514B RID: 20811 RVA: 0x0023AA5C File Offset: 0x00238C5C
		public void Select()
		{
			this.targetSelectionTool.SetTargetsToAllOrbitsAndSpaceAssets();
			this.targetSelectionTool.onTargetSelected = new TargetSelectionTool.OnTargetSelected(this.OnLocationSelected);
			Color lightOrange = Colors.LightOrange;
			lightOrange.a = 0.3f;
			this.targetSelectionTool.highlightImage.Blink(0.7f, 2, lightOrange);
			this.UpdateText();
			TransferPlannerLocationButton.SelectedLocationButton = this;
			this.targetSelectionTool.UpdateLabels();
		}

		// Token: 0x0600514C RID: 20812 RVA: 0x0023AACC File Offset: 0x00238CCC
		private void UpdateText()
		{
			if (this.SelectedLocation == null)
			{
				if (this.isOrigin)
				{
					this.text.text = Loc.T("UI.Intel.SelectOrigin");
				}
				else
				{
					this.text.text = Loc.T("UI.Intel.SelectDestination");
				}
				if (TransferPlannerLocationButton.SelectedLocationButton != null)
				{
					if (this.isOrigin)
					{
						this.text.text = Loc.T("UI.Intel.NoOrigin");
						return;
					}
					this.text.text = Loc.T("UI.Intel.NoDestination");
				}
			}
		}

		// Token: 0x0600514D RID: 20813 RVA: 0x0023AB58 File Offset: 0x00238D58
		public void OnLocationSelected(TIGameState gameState)
		{
			ITransferTarget transferTarget;
			if (this.isOrigin)
			{
				transferTarget = this.TransferPlanner.destinationButton.selectedLocation;
			}
			else
			{
				transferTarget = this.TransferPlanner.originButton.selectedLocation;
			}
			if (gameState == ((transferTarget != null) ? transferTarget.selfState() : null))
			{
				return;
			}
			this.SelectedLocation = gameState as ITransferTarget;
		}

		// Token: 0x0600514E RID: 20814 RVA: 0x0023ABB2 File Offset: 0x00238DB2
		public void OnPointerClick(PointerEventData eventData)
		{
			this.Select();
		}

		// Token: 0x0600514F RID: 20815 RVA: 0x0023ABBA File Offset: 0x00238DBA
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.isHovered = true;
		}

		// Token: 0x06005150 RID: 20816 RVA: 0x0023ABC3 File Offset: 0x00238DC3
		public void OnPointerExit(PointerEventData eventData)
		{
			this.isHovered = false;
		}

		// Token: 0x040035CF RID: 13775
		private bool isHovered;

		// Token: 0x040035D0 RID: 13776
		public bool isOrigin;

		// Token: 0x040035D1 RID: 13777
		public TargetSelectionTool targetSelectionTool;

		// Token: 0x040035D2 RID: 13778
		public TMP_Text text;

		// Token: 0x040035D3 RID: 13779
		public Image BackgroundImage;

		// Token: 0x040035D4 RID: 13780
		public Color RestColor;

		// Token: 0x040035D5 RID: 13781
		public Color HoveredColor;

		// Token: 0x040035D6 RID: 13782
		public Color SelectedColor;

		// Token: 0x040035D7 RID: 13783
		private ITransferTarget selectedLocation;
	}
}
