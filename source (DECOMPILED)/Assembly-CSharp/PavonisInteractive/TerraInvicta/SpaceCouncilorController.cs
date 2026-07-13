using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200059A RID: 1434
	public class SpaceCouncilorController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600269B RID: 9883 RVA: 0x000D2430 File Offset: 0x000D0630
		// (set) Token: 0x0600269C RID: 9884 RVA: 0x000D2438 File Offset: 0x000D0638
		public MarkerController.MarkerAnimations currentSelectionAnimation { get; private set; }

		// Token: 0x0600269D RID: 9885 RVA: 0x000D2441 File Offset: 0x000D0641
		public void Awake()
		{
			this.cameraManager = World.Active.GetExistingManager<CameraManager>();
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000D2460 File Offset: 0x000D0660
		private void InitializeCommon()
		{
			this.parentMesh = base.transform.parent.transform.parent.GetComponent<MeshRenderer>();
			this.activePlayer = GameControl.control.activePlayer;
			this.spaceObjectSelection = World.Active.GetExistingManager<SpaceObjectSelection>();
			this.selectionAnimObject.SetActive(false);
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000D24C5 File Offset: 0x000D06C5
		public void Initialize(HabModelController modelController, TIHabState habState)
		{
			this.InitializeCommon();
			this.habModelController = modelController;
			this.parentState = habState;
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x000D24DB File Offset: 0x000D06DB
		public void Initialize(ShipModelController modelController, TISpaceShipState shipState)
		{
			this.InitializeCommon();
			this.parentState = shipState;
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x000D24EC File Offset: 0x000D06EC
		public void UpdateController(TICouncilorState councilor)
		{
			this.ClearCouncilor();
			if (!TIGameState.Valid(councilor) || councilor.faction == null)
			{
				return;
			}
			base.gameObject.SetActive(true);
			this.councilor = councilor;
			CouncilorView viewofCouncilor = this.activePlayer.GetViewofCouncilor(councilor);
			GameControl.assetLoader.LoadAssetForImageAssignment(viewofCouncilor.mapIconResourcePathCurrent, this.councilorIcon);
			if (viewofCouncilor.factionCurrent != null)
			{
				this.councilorBackground.color = councilor.faction.template.color;
				this.councilorBackground.enabled = true;
				this.factionIcon.sprite = councilor.faction.factionIcon64;
				this.factionIcon.enabled = true;
			}
			else
			{
				this.councilorBackground.enabled = false;
				this.factionIcon.enabled = false;
			}
			this.councilorName.SetText(viewofCouncilor.displayNameCurrent);
			this.primaryCanvas.enabled = true;
			this.currentlyActive = true;
			this.councilorName.enabled = false;
			this.hoverImage.enabled = false;
			this.SetHoverSpriteByFaction(viewofCouncilor.factionCurrent);
			if (viewofCouncilor.HasMission)
			{
				this.AssignAnimationToCentralIconSprite(viewofCouncilor.GetActiveMission.missionTemplate, true);
				this.StartCentralIconAnimation("Pending");
			}
			else if (viewofCouncilor.GetCompletedMission != null && viewofCouncilor.GetCompletedMission.missionTemplate.persistentEffect)
			{
				this.AssignAnimationToCentralIconSprite(viewofCouncilor.GetCompletedMission.missionTemplate, false);
				this.StartCentralIconAnimation("Resolving");
			}
			else
			{
				this.StopCentralIconAnimation();
			}
			if (GeneralControlsController.UISelectedAssetState == councilor)
			{
				this.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.GreenSquare);
				this.StartSelectionAnimation();
				GameControl.eventManager.AddListener<CurrentAssetDeSelected>(new EventManager.EventDelegate<CurrentAssetDeSelected>(this.OnCouncilorAssetDeselected), null, null, true, true);
			}
			else if (GeneralControlsController.UIOtherSelectedState == councilor)
			{
				if (councilor.agentForFaction == this.activePlayer)
				{
					this.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.GreenSquare);
				}
				else
				{
					this.AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations.RedSquare);
				}
				this.StartSelectionAnimation();
				GameControl.eventManager.AddListener<CurrentOtherStateDeselected>(new EventManager.EventDelegate<CurrentOtherStateDeselected>(this.OnCouncilorOtherStateDeselected), null, null, true, true);
			}
			else
			{
				this.StopSelectionAnimation();
			}
			this.SetTooltip(() => this.SetStackTooltip(councilor));
			if (viewofCouncilor.HasMission)
			{
				TIMissionState getActiveMission = viewofCouncilor.GetActiveMission;
				float successChance = getActiveMission.missionTemplate.resolutionMethod.GetSuccessChance(getActiveMission.missionTemplate, councilor, getActiveMission.target, getActiveMission.resources, true);
				string text;
				if (getActiveMission.missionTemplate.resolutionMethod.automaticSuccess)
				{
					if (successChance >= 1f)
					{
						text = "100%";
					}
					else
					{
						text = "<sprite=4>";
					}
				}
				else
				{
					text = successChance.ToPercent("P0");
				}
				this.tohitValue.enabled = true;
				this.tohitValue.SetText(text);
			}
			else
			{
				this.tohitValue.enabled = false;
			}
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateMarker), null, councilor, false, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateMarker), null, councilor, false, false);
			GameControl.eventManager.AddListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateMarker), null, councilor, false, false);
			GameControl.eventManager.AddListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.UpdateMarker), null, councilor, false, false);
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x000D2878 File Offset: 0x000D0A78
		public void ClearListeners()
		{
			GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateMarker), null);
			GameControl.eventManager.RemoveListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.UpdateMarker), null);
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x000D28E1 File Offset: 0x000D0AE1
		public void ClearCouncilor()
		{
			if (this != null)
			{
				base.gameObject.SetActive(false);
			}
			this.councilor = null;
			this.currentlyActive = false;
			this.ClearListeners();
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000D290C File Offset: 0x000D0B0C
		public void OnDestroy()
		{
			this.ClearListeners();
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000D2914 File Offset: 0x000D0B14
		private void UpdateMarker(CouncilorPositionUpdated e)
		{
			if (e.councilor.location != this.parentState)
			{
				this.ClearCouncilor();
				return;
			}
			this.councilorDataDirty = true;
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000D293C File Offset: 0x000D0B3C
		private void UpdateMarker(CouncilCompositionChanged e)
		{
			this.councilorDataDirty = true;
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000D2945 File Offset: 0x000D0B45
		private void UpdateMarker(CouncilorVisibilityChanged e)
		{
			this.councilorDataDirty = true;
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x000D294E File Offset: 0x000D0B4E
		private void UpdateMarker(CouncilorMissionUpdated e)
		{
			this.councilorDataDirty = true;
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000D2957 File Offset: 0x000D0B57
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.habModelController != null)
			{
				this.habModelController.mouseOverHabUIIcon = true;
			}
			this.hoverImage.enabled = true;
			this.councilorName.enabled = true;
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000D298B File Offset: 0x000D0B8B
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.habModelController != null)
			{
				this.habModelController.mouseOverHabUIIcon = false;
			}
			this.hoverImage.enabled = false;
			this.councilorName.enabled = false;
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000D29BF File Offset: 0x000D0BBF
		public void OnClicked()
		{
			this.spaceObjectSelection.BlockThisFrame = true;
			this.UpdateController(this.councilor);
			if (TIGameState.Valid(this.councilor))
			{
				SoundEffectController.PlaySelectSound(this.councilor);
				TIUtilities.GotoGameState(this.councilor, false, true, true);
			}
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000D29FF File Offset: 0x000D0BFF
		public void SetTooltip(ParameterizedTextField.BuildStringOnTooltipHover del)
		{
			this.markerTooltipTrigger.SetDelegate("BodyText", del);
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000D2A14 File Offset: 0x000D0C14
		private string SetStackTooltip(TICouncilorState councilor)
		{
			StringBuilder stringBuilder = new StringBuilder();
			CouncilorView viewofCouncilor = this.activePlayer.GetViewofCouncilor(councilor);
			if (councilor.HasMission && this.activePlayer.HasIntelOnCouncilorMission(councilor))
			{
				if (councilor.activeMission.resolveTimeAssigned)
				{
					stringBuilder.AppendLine(Loc.T("UI.Markers.CouncilorMarker.TooltipWithMissionResolveTime", new object[]
					{
						councilor.faction.template.inlineColorString,
						viewofCouncilor.displayNameCurrent,
						viewofCouncilor.councilorJobStringCurrent,
						viewofCouncilor.currentMissionDisplayName,
						viewofCouncilor.currentMissionTargetDisplayName,
						viewofCouncilor.currentMissionResolveTime
					}));
				}
				else
				{
					stringBuilder.AppendLine(Loc.T("UI.Markers.CouncilorMarker.TooltipWithMission", new object[]
					{
						councilor.faction.template.inlineColorString,
						viewofCouncilor.displayNameCurrent,
						viewofCouncilor.councilorJobStringCurrent,
						viewofCouncilor.currentMissionDisplayName,
						viewofCouncilor.currentMissionTargetDisplayName
					}));
				}
			}
			else if (this.activePlayer.HasIntelOnCouncilorBasicData(councilor))
			{
				stringBuilder.AppendLine(Loc.T("UI.Markers.CouncilorMarker.Tooltip", new object[]
				{
					councilor.faction.template.inlineColorString,
					viewofCouncilor.displayNameCurrent,
					viewofCouncilor.councilorJobStringCurrent
				}));
			}
			else
			{
				stringBuilder.AppendLine(viewofCouncilor.displayNameCurrent);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000D2B74 File Offset: 0x000D0D74
		public void AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations animationValue)
		{
			if (this.currentSelectionAnimation != animationValue)
			{
				Sprite sprite;
				RuntimeAnimatorController runtimeAnimatorController;
				switch (animationValue)
				{
				case MarkerController.MarkerAnimations.Targeting:
					sprite = Resources.Load<Sprite>("Selection Reticle/ReticleSpriteSheet");
					runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Selection Reticle/TI_selection_reticle");
					this.selectionAnimatorController = runtimeAnimatorController;
					this.selectionRenderer.sprite = sprite;
					goto IL_0134;
				case MarkerController.MarkerAnimations.RedSquare:
					sprite = Resources.Load<Sprite>("Square Reticle/RedSquare/RedSquareReticleSS");
					runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/RedSquare/RedAnimator");
					this.selectionAnimatorController = runtimeAnimatorController;
					this.selectionRenderer.sprite = sprite;
					goto IL_0134;
				case MarkerController.MarkerAnimations.GreenSquare:
					sprite = Resources.Load<Sprite>("Square Reticle/GreenSquare/GreenSquareReticleSS");
					runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/GreenSquare/GreenAnimator");
					this.selectionAnimatorController = runtimeAnimatorController;
					this.selectionRenderer.sprite = sprite;
					goto IL_0134;
				case MarkerController.MarkerAnimations.AlienChevron:
					sprite = Resources.Load<Sprite>("AlienReticle/AlienReticle_Anim_SS");
					runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("AlienReticle/AlienReticle_Anim_Animator");
					this.selectionAnimatorController = runtimeAnimatorController;
					this.selectionRenderer.sprite = sprite;
					goto IL_0134;
				case MarkerController.MarkerAnimations.RedTargetSquare:
					sprite = Resources.Load<Sprite>("Square Reticle/RedTarget/RedTargetZoomSS");
					runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/RedTarget/RedAnimator");
					this.selectionAnimatorController = runtimeAnimatorController;
					this.selectionRenderer.sprite = sprite;
					goto IL_0134;
				}
				sprite = Resources.Load<Sprite>("Square Reticle/CyanSquare/CyanSquareReticleSS");
				runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/CyanSquare/CyanAnimator");
				this.selectionAnimatorController = runtimeAnimatorController;
				this.selectionRenderer.sprite = sprite;
				IL_0134:
				this.selectionAnim.runtimeAnimatorController = runtimeAnimatorController;
			}
			this.currentSelectionAnimation = animationValue;
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000D2CC8 File Offset: 0x000D0EC8
		public void StartSelectionAnimation()
		{
			if (this.selectionAnimating)
			{
				this.StopSelectionAnimation();
			}
			this.selectionAnimObject.SetActive(true);
			if (this.selectionAnimObject.activeInHierarchy)
			{
				this.selectionAnim.SetTrigger("Active");
				this.selectionAnimating = true;
			}
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x000D2D08 File Offset: 0x000D0F08
		public void StopSelectionAnimation()
		{
			if (this.selectionAnimating)
			{
				if (this.selectionAnimObject.activeInHierarchy)
				{
					this.selectionAnim.SetTrigger("Exit");
				}
				this.selectionAnimObject.SetActive(false);
				this.selectionAnimating = false;
			}
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x000D2D44 File Offset: 0x000D0F44
		public void AssignAnimationToCentralIconSprite(TIMissionTemplate mission, bool pending)
		{
			string iconAnimationController = mission.iconAnimationController;
			Sprite sprite = Resources.Load<Sprite>(pending ? mission.pendingAnimation : mission.resolvingAnimation);
			RuntimeAnimatorController runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(iconAnimationController);
			this.centralIconAnimatorController = runtimeAnimatorController;
			this.centralIconAnimator.runtimeAnimatorController = this.centralIconAnimatorController;
			this.centralIconSpriteRenderer.sprite = sprite;
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x000D2D98 File Offset: 0x000D0F98
		public void StartCentralIconAnimation(string trigger)
		{
			if (this.centralIconAnimating)
			{
				this.StopCentralIconAnimation();
			}
			this.centralIconAnimObject.SetActive(true);
			if (this.centralIconAnimObject.activeInHierarchy)
			{
				this.centralIconAnimator.SetTrigger(trigger);
				this.centralIconAnimating = true;
			}
			this.cachedAnimTrigger = trigger;
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x000D2DE6 File Offset: 0x000D0FE6
		public void StopCentralIconAnimation()
		{
			if (this.centralIconAnimating)
			{
				if (this.centralIconAnimObject.activeInHierarchy)
				{
					this.centralIconAnimator.SetTrigger("Exit");
				}
				this.centralIconAnimObject.SetActive(false);
				this.centralIconAnimating = false;
			}
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x000D2E20 File Offset: 0x000D1020
		private void OnCouncilorAssetDeselected(CurrentAssetDeSelected e)
		{
			this.councilorDataDirty = true;
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x000D2E29 File Offset: 0x000D1029
		private void OnCouncilorOtherStateDeselected(CurrentOtherStateDeselected e)
		{
			this.councilorDataDirty = true;
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x000D2E34 File Offset: 0x000D1034
		public void SetHoverSprite(int setting)
		{
			switch (setting)
			{
			default:
				this.hoverImage.sprite = GeneralControlsController.cyanReticle;
				return;
			case 1:
				this.hoverImage.sprite = GeneralControlsController.redReticle;
				return;
			case 2:
				this.hoverImage.sprite = GeneralControlsController.greenReticle;
				return;
			}
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x000D2E85 File Offset: 0x000D1085
		public void SetHoverSpriteByFaction(TIFactionState faction)
		{
			if (faction == this.activePlayer)
			{
				this.SetHoverSprite(2);
				return;
			}
			if (faction != null)
			{
				this.SetHoverSprite(1);
				return;
			}
			this.SetHoverSprite(0);
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x000D2EB8 File Offset: 0x000D10B8
		public void Update()
		{
			if (!TIGlobalValuesState.isSpaceCombatEnabled && this.primaryCanvas.enabled)
			{
				if (this.councilorDataDirty)
				{
					this.UpdateController(this.councilor);
					this.councilorDataDirty = false;
				}
				base.transform.rotation = this.cameraManager.BillboardRotation;
			}
		}

		// Token: 0x04001C60 RID: 7264
		private CameraManager cameraManager;

		// Token: 0x04001C61 RID: 7265
		[HideInInspector]
		public TICouncilorState councilor;

		// Token: 0x04001C62 RID: 7266
		private TIFactionState activePlayer;

		// Token: 0x04001C63 RID: 7267
		private SpaceObjectSelection spaceObjectSelection;

		// Token: 0x04001C64 RID: 7268
		private HabModelController habModelController;

		// Token: 0x04001C65 RID: 7269
		private TIGameState parentState;

		// Token: 0x04001C66 RID: 7270
		public Canvas primaryCanvas;

		// Token: 0x04001C67 RID: 7271
		public Image councilorIcon;

		// Token: 0x04001C68 RID: 7272
		public Image councilorBackground;

		// Token: 0x04001C69 RID: 7273
		public TMP_Text councilorName;

		// Token: 0x04001C6A RID: 7274
		public TMP_Text tohitValue;

		// Token: 0x04001C6B RID: 7275
		public Image factionIcon;

		// Token: 0x04001C6C RID: 7276
		public TooltipTrigger markerTooltipTrigger;

		// Token: 0x04001C6D RID: 7277
		public GameObject centralIconAnimObject;

		// Token: 0x04001C6E RID: 7278
		public Animator centralIconAnimator;

		// Token: 0x04001C6F RID: 7279
		public SpriteRenderer centralIconSpriteRenderer;

		// Token: 0x04001C70 RID: 7280
		private RuntimeAnimatorController centralIconAnimatorController;

		// Token: 0x04001C71 RID: 7281
		public bool centralIconAnimating;

		// Token: 0x04001C72 RID: 7282
		public Animator selectionAnim;

		// Token: 0x04001C73 RID: 7283
		public SpriteRenderer selectionRenderer;

		// Token: 0x04001C74 RID: 7284
		private RuntimeAnimatorController selectionAnimatorController;

		// Token: 0x04001C75 RID: 7285
		public bool selectionAnimating;

		// Token: 0x04001C76 RID: 7286
		public GameObject selectionAnimObject;

		// Token: 0x04001C77 RID: 7287
		private string cachedAnimTrigger;

		// Token: 0x04001C78 RID: 7288
		private bool councilorDataDirty;

		// Token: 0x04001C79 RID: 7289
		public Image hoverImage;

		// Token: 0x04001C7B RID: 7291
		[HideInInspector]
		public MeshRenderer parentMesh;

		// Token: 0x04001C7C RID: 7292
		[HideInInspector]
		public bool currentlyActive;

		// Token: 0x04001C7D RID: 7293
		public int tier;
	}
}
