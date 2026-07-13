using System;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200087F RID: 2175
	public class TransferPlanner : MonoBehaviour
	{
		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x0600512C RID: 20780 RVA: 0x0023A3F5 File Offset: 0x002385F5
		public ITransferTarget Origin
		{
			get
			{
				return this.originButton.SelectedLocation;
			}
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x0600512D RID: 20781 RVA: 0x0023A402 File Offset: 0x00238602
		public ITransferTarget Destination
		{
			get
			{
				return this.destinationButton.SelectedLocation;
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x0600512E RID: 20782 RVA: 0x0023A40F File Offset: 0x0023860F
		public bool CanParseAcceleration
		{
			get
			{
				return this.accelerationInputField.text.CanParseAsFloat();
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x0600512F RID: 20783 RVA: 0x0023A421 File Offset: 0x00238621
		public float Acceleration
		{
			get
			{
				return Mathf.Max(float.Parse(this.accelerationInputField.text), 0.0001f);
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06005130 RID: 20784 RVA: 0x0023A43D File Offset: 0x0023863D
		public bool CanParseDV
		{
			get
			{
				return this.dvInputField.text.CanParseAsFloat();
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06005131 RID: 20785 RVA: 0x0023A44F File Offset: 0x0023864F
		public float DV
		{
			get
			{
				return float.Parse(this.dvInputField.text);
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06005132 RID: 20786 RVA: 0x0023A461 File Offset: 0x00238661
		public bool CanParseDeparture
		{
			get
			{
				return this.departureInputField.text.CanParseAsFloat();
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06005133 RID: 20787 RVA: 0x0023A473 File Offset: 0x00238673
		public float minDaysToDeparture
		{
			get
			{
				return float.Parse(this.departureInputField.text);
			}
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x0023A488 File Offset: 0x00238688
		private void Awake()
		{
			this.originButton.Select();
			this.targetSelectionTool.Filter = GameStateManager.Earth();
			this.InitializeLocalization();
			this.targetSelectionTool.Open();
			this.thrustProfileTool.Open();
			IntelScreenController componentInParent = base.GetComponentInParent<IntelScreenController>();
			componentInParent.OnExit = (IntelScreenController.OnExitCallback)Delegate.Combine(componentInParent.OnExit, new IntelScreenController.OnExitCallback(delegate
			{
				if (this.OnNextClose != null)
				{
					Action onNextClose = this.OnNextClose;
					this.OnNextClose = null;
					if (this.tabbedPaneController.IsSelected)
					{
						onNextClose();
					}
				}
			}));
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x0023A4F4 File Offset: 0x002386F4
		private void Update()
		{
			Action<TMP_InputField> action = delegate(TMP_InputField inputField)
			{
				if (inputField.text.Length > 8)
				{
					inputField.text = inputField.text.Substring(0, 8);
				}
			};
			action(this.accelerationInputField);
			action(this.dvInputField);
			action(this.departureInputField);
		}

		// Token: 0x06005136 RID: 20790 RVA: 0x0023A544 File Offset: 0x00238744
		public void UpdateThrustProfile()
		{
			if (this.Origin == null || this.Destination == null || !TIGameState.Valid(this.Origin.selfState()) || !TIGameState.Valid(this.Destination.selfState()) || !this.CanParseAcceleration || !this.CanParseDV)
			{
				return;
			}
			float num = this.Acceleration * 0.00980665f;
			float num2 = this.DV * 1000f;
			TIFactionState ref_faction = GameControl.control.activePlayer.ref_faction;
			TISpaceAssetState tispaceAssetState = this.Origin as TISpaceAssetState;
			TIVirtualSpaceFleet tivirtualSpaceFleet;
			if (tispaceAssetState != null)
			{
				tivirtualSpaceFleet = new TIVirtualSpaceFleet(tispaceAssetState, num, num2, ref_faction);
			}
			else
			{
				TIOrbitState tiorbitState = this.Origin as TIOrbitState;
				if (tiorbitState == null)
				{
					return;
				}
				tivirtualSpaceFleet = new TIVirtualSpaceFleet(tiorbitState, num, num2, ref_faction, null, 0.0);
			}
			this.thrustProfileTool.Target = this.Destination as TIGameState;
			this.thrustProfileTool.Actor = tivirtualSpaceFleet;
			this.thrustProfileTool.ComputeCandidateTrajectories();
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x0023A634 File Offset: 0x00238834
		public void OnHideTab()
		{
			this.OnNextClose = null;
		}

		// Token: 0x06005138 RID: 20792 RVA: 0x0023A640 File Offset: 0x00238840
		private void InitializeLocalization()
		{
			this.headerLabel.text = Loc.T("UI.Intel.TransferPlannerHeader");
			this.originLabel.text = Loc.T("UI.Intel.Origin");
			this.destinationLabel.text = Loc.T("UI.Intel.Destination");
			this.accelerationLabel.text = Loc.T("UI.Intel.Acceleration");
			this.accelerationUnits.text = Loc.T("UI.Intel.Milligees");
			this.dvLabel.text = Loc.T("UI.Intel.DV");
			this.dvUnits.text = Loc.T("UI.Intel.KilometersPerSecond");
			this.departureLabel.text = Loc.T("UI.Intel.EarliestDeparture");
			this.departureUnits.text = Loc.T("UI.Intel.Days");
			this.thrustProfileHeaderLabel.text = Loc.T("UI.Intel.ThrustProfileHeader");
			this.targetSelectionTool.GetHeaderString = delegate(TargetSelectionTool targetSelectionTool_)
			{
				string displayName = targetSelectionTool_.Filter.ref_naturalSpaceObject.displayName;
				if (TransferPlannerLocationButton.SelectedLocationButton.isOrigin)
				{
					return Loc.T("UI.Intel.SelectOriginAround", new object[] { displayName });
				}
				return Loc.T("UI.Intel.SelectDestinationAround", new object[] { displayName });
			};
			this.thrustProfileTool.GetHeaderString = (ThrustProfileTool thrustProfileTool_) => Loc.T("UI.Intel.ThrustProfileHeader");
			this.thrustProfileTool.DisplayFailureReport(Loc.T("UI.Intel.MissingTrjectoryInfo"));
		}

		// Token: 0x040035B9 RID: 13753
		public TabbedPaneController tabbedPaneController;

		// Token: 0x040035BA RID: 13754
		public TargetSelectionTool targetSelectionTool;

		// Token: 0x040035BB RID: 13755
		public ThrustProfileTool thrustProfileTool;

		// Token: 0x040035BC RID: 13756
		public TransferPlannerLocationButton originButton;

		// Token: 0x040035BD RID: 13757
		public TransferPlannerLocationButton destinationButton;

		// Token: 0x040035BE RID: 13758
		public TMP_InputField accelerationInputField;

		// Token: 0x040035BF RID: 13759
		public TMP_InputField dvInputField;

		// Token: 0x040035C0 RID: 13760
		public TMP_InputField departureInputField;

		// Token: 0x040035C1 RID: 13761
		public TMP_Text headerLabel;

		// Token: 0x040035C2 RID: 13762
		public TMP_Text originLabel;

		// Token: 0x040035C3 RID: 13763
		public TMP_Text destinationLabel;

		// Token: 0x040035C4 RID: 13764
		public TMP_Text accelerationLabel;

		// Token: 0x040035C5 RID: 13765
		public TMP_Text accelerationUnits;

		// Token: 0x040035C6 RID: 13766
		public TMP_Text dvLabel;

		// Token: 0x040035C7 RID: 13767
		public TMP_Text dvUnits;

		// Token: 0x040035C8 RID: 13768
		public TMP_Text departureLabel;

		// Token: 0x040035C9 RID: 13769
		public TMP_Text departureUnits;

		// Token: 0x040035CA RID: 13770
		public TMP_Text thrustProfileHeaderLabel;

		// Token: 0x040035CB RID: 13771
		public GameObject[] transferWaypointPanels;

		// Token: 0x040035CC RID: 13772
		public GameObject[] transferWaypointArrows;

		// Token: 0x040035CD RID: 13773
		public Action OnNextClose;

		// Token: 0x040035CE RID: 13774
		private const int maxInputLength = 8;
	}
}
