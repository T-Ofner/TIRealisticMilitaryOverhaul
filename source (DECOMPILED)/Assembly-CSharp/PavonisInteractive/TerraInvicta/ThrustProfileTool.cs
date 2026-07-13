using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Components;
using PavonisInteractive.TerraInvicta.Systems;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008AE RID: 2222
	public class ThrustProfileTool : MonoBehaviour
	{
		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x0600549B RID: 21659 RVA: 0x00265FB3 File Offset: 0x002641B3
		public double LowestDVFound_kps
		{
			get
			{
				return this.lowestDVFound_kps;
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x0600549C RID: 21660 RVA: 0x00265FBB File Offset: 0x002641BB
		public Trajectory CurrentTrajectory
		{
			get
			{
				return this.currentTrajectory;
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x0600549D RID: 21661 RVA: 0x00265FC3 File Offset: 0x002641C3
		public bool CanReachTarget
		{
			get
			{
				return this.transferResult != null && this.transferResult.Result == TransferResult.Outcome.Success && this.candidateTrajectories != null && this.candidateTrajectories.Length != 0;
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x0600549E RID: 21662 RVA: 0x00265FEE File Offset: 0x002641EE
		// (set) Token: 0x0600549F RID: 21663 RVA: 0x00265FF6 File Offset: 0x002641F6
		public IMobileAsset Actor
		{
			get
			{
				return this.actor;
			}
			set
			{
				if (this.actor == value)
				{
					return;
				}
				this.actor = value;
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x060054A0 RID: 21664 RVA: 0x00266009 File Offset: 0x00264209
		private TISpaceFleetState Fleet
		{
			get
			{
				return this.Actor as TISpaceFleetState;
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x060054A1 RID: 21665 RVA: 0x00266016 File Offset: 0x00264216
		private bool isActorAFleet
		{
			get
			{
				return this.Fleet != null;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x060054A2 RID: 21666 RVA: 0x00266024 File Offset: 0x00264224
		// (set) Token: 0x060054A3 RID: 21667 RVA: 0x0026602C File Offset: 0x0026422C
		public TIGameState Target
		{
			get
			{
				return this.target;
			}
			set
			{
				if (this.target == value)
				{
					return;
				}
				this.target = value;
				this.ComputeCandidateTrajectories();
			}
		}

		// Token: 0x060054A4 RID: 21668 RVA: 0x0026604A File Offset: 0x0026424A
		public void UpdateTargetWithoutComputingNewTrajectories(TIGameState newTarget)
		{
			this.target = newTarget;
		}

		// Token: 0x060054A5 RID: 21669 RVA: 0x00266054 File Offset: 0x00264254
		private void Awake()
		{
			this.thrustPanelSortByHeaderText.SetText(Loc.T("UI.Operations.SortByHeader"));
			this.thrustPanelSortByLaunchDateText.SetText(Loc.T("UI.Operations.SortByLaunchDate"));
			this.thrustPanelSortByArrivalDateText.SetText(Loc.T("UI.Operations.SortByArrivalDate"));
			this.thrustPanelSortByDeltaVCostText.SetText(Loc.T("UI.Operations.SortByDeltaVCost"));
			this.thrustPanelSpecialManeuverText.SetText(Loc.T("UI.Operations.SpecialOrdersHeader"));
			this.thrustProfilePanelAeroCaptureText.SetText(Loc.T("UI.Operations.Aerocapture"));
			this.thrustProfilePanelFlyByText.SetText(Loc.T("UI.Operations.FlyBy"));
			this.thurstProfileRepairandResupplyText.SetText(Loc.T("UI.Operations.ROA"));
			this.fleetFollowWarning.SetText(new StringBuilder(TIGlobalConfig.globalConfig.warningInlineSpritePath).Append(TIUtilities.RedLine(Loc.T("UI.Operations.CantFollowTargetFleet"))).Append(TIGlobalConfig.globalConfig.warningInlineSpritePath));
			this.thrustPanelAllowAerocaptureToggle.gameObject.SetActive(false);
			this.thrustPanelFlyByToggle.gameObject.SetActive(false);
			this.thrustProfilePanelAeroCaptureText.gameObject.SetActive(false);
			this.thrustProfilePanelFlyByText.gameObject.SetActive(false);
			this.thrustPanelSpecialManeuverText.gameObject.SetActive(false);
			this.DVSlider.gameObject.SetActive(false);
			this.interceptionWarningObject.SetActive(false);
		}

		// Token: 0x060054A6 RID: 21670 RVA: 0x002661B8 File Offset: 0x002643B8
		public void UpdateUI()
		{
			if (this.transferComputationError)
			{
				this.DisplayFailureReport("An error occured while computing transfers.");
				return;
			}
			if (this.transferResult == null && !this.isChangeTrajectory && (this.candidateTrajectories == null || this.candidateTrajectories.Length == 0))
			{
				return;
			}
			if (this.transferResult != null && this.transferResult.Result != TransferResult.Outcome.Success)
			{
				double num;
				if (this.transferResult.TryGetMinimumAccelerationNeeded(out num, (double)this.Actor.cruiseAcceleration_mps2))
				{
					double num2 = Mathd.Round(num * 10000.0 / 9.806650161743164 + 0.5) / 10.0;
					this.DisplayFailureReport(Loc.T("UI.TransferResult.Fail_InsufficientAcceleration", new object[] { num2 }));
				}
				else if (this.transferResult.Result == TransferResult.Outcome.Fail_AttemptedFleetInterceptThatWouldCauseTargetingLoop)
				{
					string text = "UI.TransferResult.Fail_Loop";
					object[] array = new object[1];
					int num3 = 0;
					TISpaceFleetState tispaceFleetState = this.actor as TISpaceFleetState;
					array[num3] = ((tispaceFleetState != null) ? tispaceFleetState.GetDisplayName(GameControl.control.activePlayer) : null) ?? "";
					this.DisplayFailureReport(Loc.T(text, array));
				}
				else
				{
					this.DisplayFailureReport(this.transferResult.ToString());
				}
			}
			else if (base.gameObject.activeSelf && this.Actor != null && this.Target != null && this.Target.exists && this.candidateTrajectories != null)
			{
				this.availDV = (double)this.Actor.currentDeltaV_mps / 1000.0;
				this.availDVstr = this.availDV.ToString(TIUtilities.DecimalPlaces(this.availDV, 7, 0));
				TIInputManager.blockSelectionRaycasts = true;
				float num4 = this.Actor.cruiseAcceleration_mps2 / 9.80665f;
				this.accelerationText.SetText(Loc.T("UI.Operations.Acceleration", new object[] { num4.ToString(TIUtilities.DecimalPlaces((double)num4, 7, 0)) }));
				this.thrustProfileSelectionPanel.SetActive(true);
				this.thrustProfileImpossiblePanel.SetActive(false);
				this.currentTrajectory = this.candidateTrajectories[0];
				if (this.candidateTrajectories.Length > 1)
				{
					this.DVSlider.enabled = false;
					this.DVSlider.gameObject.SetActive(false);
					this.DVSlider.minValue = 0f;
					this.DVSlider.maxValue = (float)(this.candidateTrajectories.Length - 1);
					this.DVSlider.wholeNumbers = true;
					this.DVSlider.gameObject.SetActive(true);
					this.DVSlider.enabled = true;
					this.DVSlider.value = 0f;
				}
				else
				{
					this.DVSlider.gameObject.SetActive(false);
					this.DVSlider.enabled = false;
				}
				this.UpdateDVDetails();
			}
			if (this.GetHeaderString != null)
			{
				this.thrustProfilePanelHeader.text = this.GetHeaderString(this);
			}
		}

		// Token: 0x060054A7 RID: 21671 RVA: 0x002664AC File Offset: 0x002646AC
		public void UpdateDVDetails()
		{
			if (this.Fleet != null && this.Fleet.controller.orbitTrailLink != null)
			{
				global::UnityEngine.Object.Destroy(this.Fleet.controller.orbitTrailLink);
			}
			double dv_kps = this.currentTrajectory.DV_kps;
			string text = dv_kps.ToString(TIUtilities.DecimalPlaces(dv_kps, 7, 0));
			if (dv_kps >= this.availDV * 0.8999999761581421)
			{
				text = TIUtilities.RedLine(text);
			}
			else if (dv_kps >= this.availDV * 0.5)
			{
				text = TIUtilities.YellowLine(text);
			}
			this.DVText.SetText(Loc.T("UI.Operations.DV", new object[] { text, this.availDVstr }));
			this.tripDurationText.SetText(Loc.T("UI.Operations.FlightTime", new object[] { ThrustProfileTool.DigestibleTimeStr(this.currentTrajectory.duration) }));
			int num = Mathd.FloorToInt(this.currentTrajectory.launchTime.DifferenceInSeconds(this.currentTrajectory.assignedTime));
			if (num < 60)
			{
				num = 0;
			}
			this.loiterDurationText.SetText(Loc.T("UI.Operations.Loiter", new object[] { ThrustProfileTool.DigestibleTimeStr(new TimeSpan(0, 0, num)) }));
			TIDateTime launchTime = this.currentTrajectory.launchTime;
			this.launchDateText.SetText(Loc.T("UI.Operations.LaunchDate", new object[] { launchTime.ToCustomTimeDateString() }));
			TIDateTime arrivalTime = this.currentTrajectory.arrivalTime;
			this.arrivalDateText.SetText(Loc.T("UI.Operations.ArrivalDate", new object[] { arrivalTime.ToCustomTimeDateString() }));
			if (this.isActorAFleet)
			{
				FleetTransferPlan fleetTransferPlan;
				fleetTransferPlan.fleet = this.Fleet;
				fleetTransferPlan.planningOnly = true;
				fleetTransferPlan.StartPoint = this.Actor.GetGlobalPositionAtTime(launchTime);
				fleetTransferPlan.TotalSeconds = this.currentTrajectory.duration_s;
				fleetTransferPlan.StartTime = launchTime.ExportTime();
				fleetTransferPlan.EndTime = this.currentTrajectory.arrivalTime.ExportTime();
				fleetTransferPlan.EndPoint = this.currentTrajectory.DestinationPositionAtTime(new TIDateTime(fleetTransferPlan.EndTime), this.Fleet.faction);
				fleetTransferPlan.commonBarycenter = this.currentTrajectory.commonBarycenter;
				fleetTransferPlan.TransferSegments = new List<Orbit>();
				if (this.Fleet.controller.orbitTrailLink != null)
				{
					global::UnityEngine.Object.Destroy(this.Fleet.controller.orbitTrailLink);
				}
				fleetTransferPlan.TransferSegments.Add(new Orbit
				{
					Barycenter = this.currentTrajectory.commonBarycenter.gameObjectLink.GetComponent<TIGameObjectEntity>().Entity
				}.Fill(true).FillTransferOrbit(this.currentTrajectory.fleet, this.currentTrajectory, out this.Fleet.controller.orbitTrailLink));
				this.Fleet.gameObjectLink.GetOrAdd<TransferPlanComponent>().Value = fleetTransferPlan;
			}
			if (this.isActorAFleet && this.target.isSpaceFleetState && !this.target.ref_faction.permanentAlly(this.actor.faction))
			{
				if (this.currentTrajectory.NeedsPincerToCatchTargetFleet())
				{
					this.interceptionWarning.SetText(TIUtilities.RedLine(Loc.T("UI.Operations.EnemyFleetCanEscape")));
				}
				else
				{
					this.interceptionWarning.SetText(TIUtilities.GreenLine(Loc.T("UI.Operations.EnemyFleetCantEscape")));
				}
				this.interceptionWarningObject.SetActive(true);
			}
			else
			{
				this.interceptionWarningObject.SetActive(false);
			}
			this.fleetFollowWarningObject.SetActive(this.isActorAFleet && this.target.isSpaceFleetState && this.target.ref_fleet.transferAssigned && this.target.ref_fleet.trajectory.arrivalTime > arrivalTime && this.target.ref_fleet.trajectory.fleetCruiseAcceleration_mps2 > (double)this.actor.cruiseAcceleration_mps2 * 2.0);
			if (this.isActorAFleet && this.target.isHabState && this.target.ref_factions.Contains(this.actor.faction) && this.target.ref_hab.AllowsResupply(this.actor.faction, false, false))
			{
				this.thrustPanelRepairandResupplyGameObject.SetActive(true);
			}
			else
			{
				this.thrustPanelRepairandResupplyGameObject.SetActive(false);
			}
			World.Active.GetExistingManager<OrbitTrailRendering>().TriggerForceTransferUpdate(this.Fleet);
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x060054A8 RID: 21672 RVA: 0x00266937 File Offset: 0x00264B37
		// (set) Token: 0x060054A9 RID: 21673 RVA: 0x0026693F File Offset: 0x00264B3F
		public TransferResult transferResult { get; private set; }

		// Token: 0x060054AA RID: 21674 RVA: 0x00266948 File Offset: 0x00264B48
		public void ComputeCandidateTrajectories()
		{
			this.GenerateCandidateTrajectories();
			this.SortTrajectories();
		}

		// Token: 0x060054AB RID: 21675 RVA: 0x00266958 File Offset: 0x00264B58
		private void GenerateCandidateTrajectories()
		{
			if (this.Actor == null || this.Target == null || this.Actor.cruiseAcceleration_mps2 <= 0f)
			{
				this.candidateTrajectories = null;
				return;
			}
			this.transferResult = null;
			try
			{
				this.transferResult = MasterTransferPlanner.RequestTrajectories(this.Actor, this.Target, 64, delegate(Trajectory[] t)
				{
					this.transferComputationError = false;
					this.candidateTrajectories = t;
				}, out this.lowestDVFound_kps, false, false, 1.0);
			}
			catch (Exception ex)
			{
				this.transferComputationError = true;
				string text = "ThrustProfileTool - Exception while requesting trajectories : ";
				string message = ex.Message;
				IEnumerable<string> enumerable = ex.StackTrace.SplitLines();
				Log.Error(text + message + ((enumerable != null) ? enumerable.ToString() : null), Array.Empty<object>());
				this.candidateTrajectories = null;
			}
		}

		// Token: 0x060054AC RID: 21676 RVA: 0x00266A28 File Offset: 0x00264C28
		private void SortTrajectories()
		{
			if (this.candidateTrajectories != null && this.candidateTrajectories.Length > 1)
			{
				if (this.thrustPanelSortByLaunchDateToggle.isOn)
				{
					this.SortByStartDate();
				}
				else if (this.thrustPanelSortByArrivalDateToggle.isOn)
				{
					this.SortByArrival();
				}
				else if (this.thrustPanelSortByDeltaVCostToggle.isOn)
				{
					this.SortByDeltaV();
				}
			}
			this.UpdateUI();
			if (this.onCandidateTrajectoriesComputed != null)
			{
				this.onCandidateTrajectoriesComputed();
			}
		}

		// Token: 0x060054AD RID: 21677 RVA: 0x00266A9E File Offset: 0x00264C9E
		public void DisplayFailureReport(string errorReport)
		{
			this.thrustProfileSelectionPanel.SetActive(false);
			this.thrustProfileImpossiblePanel.SetActive(true);
			this.thrustProfileImpossibleReportText.text = errorReport;
		}

		// Token: 0x060054AE RID: 21678 RVA: 0x00266AC4 File Offset: 0x00264CC4
		public void Open(IMobileAsset mobileSpaceAsset, TIGameState target, Trajectory[] precomputedTrajectories = null)
		{
			this.Actor = mobileSpaceAsset;
			if (precomputedTrajectories != null && precomputedTrajectories.Length >= 1)
			{
				this.UpdateTargetWithoutComputingNewTrajectories(target);
				this.candidateTrajectories = precomputedTrajectories;
				this.transferComputationError = false;
				this.transferResult = new TransferResult(TransferResult.Outcome.Success, 0.0, 0.0);
			}
			else
			{
				this.Target = target;
				this.GenerateCandidateTrajectories();
			}
			this.SortTrajectories();
			base.gameObject.SetActive(true);
			this.UpdateUI();
		}

		// Token: 0x060054AF RID: 21679 RVA: 0x00266B3B File Offset: 0x00264D3B
		public void Open()
		{
			base.gameObject.SetActive(true);
			this.UpdateUI();
		}

		// Token: 0x060054B0 RID: 21680 RVA: 0x00266B50 File Offset: 0x00264D50
		public void Close()
		{
			base.gameObject.SetActive(false);
			if (this.Fleet != null && !this.Fleet.deleted)
			{
				if (this.Fleet.controller != null && this.Fleet.controller.orbitTrailLink != null)
				{
					global::UnityEngine.Object.Destroy(this.Fleet.controller.orbitTrailLink);
				}
				if (this.Fleet.gameObjectLink != null)
				{
					if (!this.Fleet.transferAssigned)
					{
						this.Fleet.gameObjectLink.Remove<TransferPlanComponent>(true);
					}
					else
					{
						TransferPlanComponent component = this.Fleet.gameObjectLink.GetComponent<TransferPlanComponent>();
						if (this.isChangeTrajectory)
						{
							if (component != null)
							{
								component.Value.planningOnly = false;
							}
							this.Fleet.trajectory.DeTargetFleet();
							this.Fleet.LaunchFleet(false);
						}
						else if (this.Fleet.trajectory.involuntary && component != null)
						{
							this.Fleet.gameObjectLink.GetComponent<TransferPlanComponent>().Value.planningOnly = false;
						}
					}
				}
			}
			this.isChangeTrajectory = false;
		}

		// Token: 0x060054B1 RID: 21681 RVA: 0x00266C8C File Offset: 0x00264E8C
		public void OnDVSliderChangedValue()
		{
			this.currentTrajectory = this.candidateTrajectories[(int)this.DVSlider.value];
			this.UpdateDVDetails();
		}

		// Token: 0x060054B2 RID: 21682 RVA: 0x00266CAD File Offset: 0x00264EAD
		public void SortByStartDate()
		{
			Array.Sort<Trajectory>(this.candidateTrajectories, delegate(Trajectory a, Trajectory b)
			{
				int num = a.launchTime.CompareTo(b.launchTime);
				if (num == 0)
				{
					num = a.arrivalTime.CompareTo(b.arrivalTime);
				}
				return num;
			});
		}

		// Token: 0x060054B3 RID: 21683 RVA: 0x00266CD9 File Offset: 0x00264ED9
		public void SortByArrival()
		{
			Array.Sort<Trajectory>(this.candidateTrajectories, (Trajectory a, Trajectory b) => a.arrivalTime.CompareTo(b.arrivalTime));
		}

		// Token: 0x060054B4 RID: 21684 RVA: 0x00266D05 File Offset: 0x00264F05
		public void SortByDeltaV()
		{
			Array.Sort<Trajectory>(this.candidateTrajectories, delegate(Trajectory a, Trajectory b)
			{
				int num = a.DV_mps.CompareTo(b.DV_mps);
				if (num == 0)
				{
					num = a.duration_s.CompareTo(b.duration_s);
				}
				return num;
			});
		}

		// Token: 0x060054B5 RID: 21685 RVA: 0x00266D31 File Offset: 0x00264F31
		public void OnSortByStartDateSelected(bool value)
		{
			if (value)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			this.SortByStartDate();
			this.UpdateUI();
		}

		// Token: 0x060054B6 RID: 21686 RVA: 0x00266D4E File Offset: 0x00264F4E
		public void OnSortByArrivalDateSelected(bool value)
		{
			if (value)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			this.SortByArrival();
			this.UpdateUI();
		}

		// Token: 0x060054B7 RID: 21687 RVA: 0x00266D6B File Offset: 0x00264F6B
		public void OnSortByDeltaVSelected(bool value)
		{
			if (value)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			this.SortByDeltaV();
			this.UpdateUI();
		}

		// Token: 0x060054B8 RID: 21688 RVA: 0x00266D88 File Offset: 0x00264F88
		public void OnAerocaptureSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.ComputeCandidateTrajectories();
		}

		// Token: 0x060054B9 RID: 21689 RVA: 0x00266D9C File Offset: 0x00264F9C
		public void OnFlyBySelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.ComputeCandidateTrajectories();
		}

		// Token: 0x060054BA RID: 21690 RVA: 0x00266DB0 File Offset: 0x00264FB0
		public void OnRepairAndResupplySelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			bool isOn = this.thrustPanelRepairandResupplyToggle.isOn;
		}

		// Token: 0x060054BB RID: 21691 RVA: 0x00266DCC File Offset: 0x00264FCC
		public static string DigestibleTimeStr(TimeSpan duration)
		{
			if (duration.TotalDays < 1.0)
			{
				return Loc.T("UI.Operations.Duration_hours", new object[] { duration.TotalHours.ToString(TIUtilities.DecimalPlaces(duration.TotalHours, 7, 0)) });
			}
			if (duration.TotalDays < 7.0)
			{
				return Loc.T("UI.Operations.Duration_days", new object[] { duration.TotalDays.ToString("N2") });
			}
			return Loc.T("UI.Operations.Duration_weeks", new object[] { (duration.TotalDays / 7.0).ToString("N2") });
		}

		// Token: 0x04003AB9 RID: 15033
		public GameObject thrustProfileSelectionPanel;

		// Token: 0x04003ABA RID: 15034
		public GameObject thrustProfileImpossiblePanel;

		// Token: 0x04003ABB RID: 15035
		public TMP_Text thrustProfilePanelHeader;

		// Token: 0x04003ABC RID: 15036
		public TMP_Text thrustProfileImpossibleReportText;

		// Token: 0x04003ABD RID: 15037
		public Slider DVSlider;

		// Token: 0x04003ABE RID: 15038
		public TMP_Text accelerationText;

		// Token: 0x04003ABF RID: 15039
		public TMP_Text DVText;

		// Token: 0x04003AC0 RID: 15040
		public TMP_Text tripDurationText;

		// Token: 0x04003AC1 RID: 15041
		public TMP_Text loiterDurationText;

		// Token: 0x04003AC2 RID: 15042
		public TMP_Text launchDateText;

		// Token: 0x04003AC3 RID: 15043
		public TMP_Text arrivalDateText;

		// Token: 0x04003AC4 RID: 15044
		public GameObject interceptionWarningObject;

		// Token: 0x04003AC5 RID: 15045
		public TMP_Text interceptionWarning;

		// Token: 0x04003AC6 RID: 15046
		public GameObject fleetFollowWarningObject;

		// Token: 0x04003AC7 RID: 15047
		public TMP_Text fleetFollowWarning;

		// Token: 0x04003AC8 RID: 15048
		public Toggle thrustPanelSortByLaunchDateToggle;

		// Token: 0x04003AC9 RID: 15049
		public Toggle thrustPanelSortByArrivalDateToggle;

		// Token: 0x04003ACA RID: 15050
		public Toggle thrustPanelSortByDeltaVCostToggle;

		// Token: 0x04003ACB RID: 15051
		public Toggle thrustPanelAllowAerocaptureToggle;

		// Token: 0x04003ACC RID: 15052
		public Toggle thrustPanelFlyByToggle;

		// Token: 0x04003ACD RID: 15053
		public GameObject thrustPanelRepairandResupplyGameObject;

		// Token: 0x04003ACE RID: 15054
		public Toggle thrustPanelRepairandResupplyToggle;

		// Token: 0x04003ACF RID: 15055
		public TMP_Text thrustPanelSortByHeaderText;

		// Token: 0x04003AD0 RID: 15056
		public TMP_Text thrustPanelSortByLaunchDateText;

		// Token: 0x04003AD1 RID: 15057
		public TMP_Text thrustPanelSortByArrivalDateText;

		// Token: 0x04003AD2 RID: 15058
		public TMP_Text thrustPanelSortByDeltaVCostText;

		// Token: 0x04003AD3 RID: 15059
		public TMP_Text thrustPanelSpecialManeuverText;

		// Token: 0x04003AD4 RID: 15060
		public TMP_Text thrustProfilePanelAeroCaptureText;

		// Token: 0x04003AD5 RID: 15061
		public TMP_Text thrustProfilePanelFlyByText;

		// Token: 0x04003AD6 RID: 15062
		public TMP_Text thurstProfileRepairandResupplyText;

		// Token: 0x04003AD7 RID: 15063
		private Trajectory currentTrajectory;

		// Token: 0x04003AD8 RID: 15064
		private Trajectory[] candidateTrajectories;

		// Token: 0x04003AD9 RID: 15065
		private double availDV;

		// Token: 0x04003ADA RID: 15066
		private string availDVstr;

		// Token: 0x04003ADB RID: 15067
		private double lowestDVFound_kps;

		// Token: 0x04003ADC RID: 15068
		public bool isChangeTrajectory;

		// Token: 0x04003ADD RID: 15069
		private IMobileAsset actor;

		// Token: 0x04003ADE RID: 15070
		private TIGameState target;

		// Token: 0x04003ADF RID: 15071
		public Func<ThrustProfileTool, string> GetHeaderString;

		// Token: 0x04003AE0 RID: 15072
		public ThrustProfileTool.OnCandidateTrajectoriesComputed onCandidateTrajectoriesComputed;

		// Token: 0x04003AE1 RID: 15073
		public bool transferComputationError;

		// Token: 0x02001169 RID: 4457
		// (Invoke) Token: 0x060086D2 RID: 34514
		public delegate void OnCandidateTrajectoriesComputed();
	}
}
