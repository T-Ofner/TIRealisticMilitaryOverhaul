using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace ModelShark
{
	// Token: 0x020004A8 RID: 1192
	public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x0009084A File Offset: 0x0008EA4A
		// (set) Token: 0x06001AB8 RID: 6840 RVA: 0x00090852 File Offset: 0x0008EA52
		public Tooltip Tooltip { get; private set; }

		// Token: 0x06001AB9 RID: 6841 RVA: 0x0009085C File Offset: 0x0008EA5C
		public void Start()
		{
			string name = SceneManager.GetActiveScene().name;
			if (name != null && (name == "SolarSystemScene" || name == "StartScreenScene"))
			{
				this.Initialize();
				this.Initialize();
				return;
			}
			base.enabled = false;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000908AC File Offset: 0x0008EAAC
		private void Initialize()
		{
			if (this.isInitialized)
			{
				return;
			}
			if (this.tooltipStyle != null)
			{
				if (!TooltipManager.Instance.Tooltips.ContainsKey(this.tooltipStyle))
				{
					TooltipStyle tooltipStyle = global::UnityEngine.Object.Instantiate<TooltipStyle>(this.tooltipStyle);
					tooltipStyle.name = this.tooltipStyle.name;
					tooltipStyle.transform.SetParent(TooltipManager.Instance.TooltipContainer.transform, false);
					Tooltip tooltip = new Tooltip
					{
						GameObject = tooltipStyle.gameObject
					};
					Loc.SwapFonts(tooltipStyle.gameObject);
					tooltip.Initialize();
					tooltip.Deactivate(false);
					tooltip.RectTransform.localScale = Vector3.one;
					TooltipManager.Instance.Tooltips.Add(this.tooltipStyle, tooltip);
				}
				this.Tooltip = TooltipManager.Instance.Tooltips[this.tooltipStyle];
				this.tooltipDelay = ((this.tooltipType == TooltipType.Primary) ? TooltipManager.Instance.tooltipDelayPrimary : TooltipManager.Instance.tooltipDelaySupplemental);
			}
			else
			{
				Debug.LogError("Missing tooltipStyle in inspector for " + base.transform.name);
			}
			this.isInitialized = true;
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x000909D8 File Offset: 0x0008EBD8
		private void Update()
		{
			if (this.hoverTimer > 0f)
			{
				this.hoverTimer += Time.unscaledDeltaTime;
			}
			if (this.hoverTimer > this.tooltipDelay)
			{
				this.hoverTimer = 0f;
				this.StartHover();
			}
			if (this.popupTimer > 0f)
			{
				this.popupTimer += Time.unscaledDeltaTime;
				if (this.popupTimer > this.popupTime && this.Tooltip != null && !this.Tooltip.StaysOpen)
				{
					this.popupTimer = 0f;
					this.Tooltip.Deactivate(false);
				}
			}
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x00090A7C File Offset: 0x0008EC7C
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (TooltipManager.Instance.touchSupport)
			{
				return;
			}
			if (this.isRemotelyActivated || TooltipManager.Instance.BlockingTooltip != null)
			{
				return;
			}
			if (this.Tooltip == null)
			{
				Debug.LogError("Missing Tooltip for " + base.transform.name + ", check tooltipstyle in the inspector");
				if (!this.isInitialized)
				{
					Debug.LogError("No Tooltip due to no Initialization");
				}
				return;
			}
			if (this.Tooltip.GameObject == null)
			{
				Log.Warn("Missing GameObject for Tooltip", Array.Empty<object>());
				this.CreateTooltipRuntime(this.tooltipStyle);
				this.Tooltip.Deactivate(false);
				return;
			}
			if (this.Tooltip.GameObject.activeInHierarchy && this.Tooltip.TooltipTrigger == this)
			{
				return;
			}
			this.tooltipDelay = ((this.tooltipType == TooltipType.Primary) ? TooltipManager.Instance.tooltipDelayPrimary : TooltipManager.Instance.tooltipDelaySupplemental);
			this.hoverTimer = 0.001f;
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x00090B78 File Offset: 0x0008ED78
		public void OnMouseOver()
		{
			if (EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			if (this.isMouseOver)
			{
				return;
			}
			if (TooltipManager.Instance.touchSupport)
			{
				return;
			}
			if (this.isRemotelyActivated || TooltipManager.Instance.BlockingTooltip != null)
			{
				return;
			}
			if (this.Tooltip.GameObject == null)
			{
				Log.Warn("Missing GameObject for Tooltip", Array.Empty<object>());
				this.CreateTooltipRuntime(this.tooltipStyle);
				this.Tooltip.Deactivate(false);
				return;
			}
			if (this.Tooltip.GameObject.activeInHierarchy && this.Tooltip.TooltipTrigger == this)
			{
				return;
			}
			this.hoverTimer = 0.001f;
			this.isMouseOver = true;
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00090C30 File Offset: 0x0008EE30
		private void CreateTooltipRuntime(TooltipStyle tooltipStyle)
		{
			if (TooltipManager.Instance.Tooltips.ContainsKey(tooltipStyle))
			{
				TooltipManager.Instance.Tooltips.Remove(tooltipStyle);
			}
			if (!TooltipManager.Instance.Tooltips.ContainsKey(tooltipStyle))
			{
				TooltipStyle tooltipStyle2 = global::UnityEngine.Object.Instantiate<TooltipStyle>(tooltipStyle);
				tooltipStyle2.name = tooltipStyle.name;
				tooltipStyle2.transform.SetParent(TooltipManager.Instance.TooltipContainer.transform, false);
				Tooltip tooltip = new Tooltip
				{
					GameObject = tooltipStyle2.gameObject
				};
				Loc.SwapFonts(tooltipStyle2.gameObject);
				tooltip.Initialize();
				tooltip.Deactivate(false);
				tooltip.RectTransform.localScale = Vector3.one;
				TooltipManager.Instance.Tooltips.Add(tooltipStyle, tooltip);
				this.Tooltip = TooltipManager.Instance.Tooltips[tooltipStyle];
				Debug.LogWarning("Recreating Destroyed Tooltip");
			}
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00090D10 File Offset: 0x0008EF10
		public void OnMouseDown()
		{
			if (this.isMouseDown)
			{
				return;
			}
			if (!TooltipManager.Instance.touchSupport)
			{
				return;
			}
			if (this.isRemotelyActivated || TooltipManager.Instance.BlockingTooltip != null)
			{
				return;
			}
			if (this.Tooltip.GameObject.activeInHierarchy && this.Tooltip.TooltipTrigger == this)
			{
				return;
			}
			this.hoverTimer = 0.001f;
			this.isMouseDown = true;
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x00090D80 File Offset: 0x0008EF80
		public void OnMouseExit()
		{
			if (EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			if (TooltipManager.Instance.touchSupport)
			{
				return;
			}
			this.isMouseOver = false;
			this.StopHover(false);
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x00090DAC File Offset: 0x0008EFAC
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!TooltipManager.Instance.touchSupport)
			{
				return;
			}
			if (this.isRemotelyActivated || TooltipManager.Instance.BlockingTooltip != null)
			{
				return;
			}
			if (this.Tooltip.GameObject.activeInHierarchy && this.Tooltip.TooltipTrigger == this)
			{
				return;
			}
			this.hoverTimer = 0.001f;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x00090E0C File Offset: 0x0008F00C
		public void OnSelect(BaseEventData eventData)
		{
			if (TooltipManager.Instance.touchSupport)
			{
				return;
			}
			if (this.isRemotelyActivated || TooltipManager.Instance.BlockingTooltip != null)
			{
				return;
			}
			if (this.Tooltip.GameObject.activeInHierarchy && this.Tooltip.TooltipTrigger == this)
			{
				return;
			}
			this.hoverTimer = 0.001f;
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x00090E6C File Offset: 0x0008F06C
		public void OnPointerExit(PointerEventData eventData)
		{
			if (TooltipManager.Instance != null && TooltipManager.Instance.touchSupport)
			{
				return;
			}
			this.StopHover(false);
			if (this.disablePendingTooltipsOnMouseExit)
			{
				this.DisablePendingTooltips();
			}
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x00090E9D File Offset: 0x0008F09D
		public void OnPointerUp(PointerEventData eventData)
		{
			if (!TooltipManager.Instance.touchSupport)
			{
				return;
			}
			this.StopHover(false);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x00090EB3 File Offset: 0x0008F0B3
		public void OnMouseUp()
		{
			if (!TooltipManager.Instance.touchSupport)
			{
				return;
			}
			this.isMouseDown = false;
			this.StopHover(false);
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x00090ED0 File Offset: 0x0008F0D0
		public void OnDeselect(BaseEventData eventData)
		{
			if (TooltipManager.Instance != null && TooltipManager.Instance.touchSupport)
			{
				return;
			}
			this.StopHover(false);
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x00090EF4 File Offset: 0x0008F0F4
		public void StartHover()
		{
			if (!TooltipManager.Instance.tooltipsEnabled)
			{
				return;
			}
			if (this.minTextWidth > this.maxTextWidth)
			{
				this.maxTextWidth = this.minTextWidth;
			}
			this.Tooltip.WarmUp();
			this.Tooltip.ResetParameterizedFields();
			this.Tooltip.StaysOpen = this.staysOpen;
			this.Tooltip.NeverRotate = this.neverRotate;
			this.Tooltip.IsBlocking = this.isBlocking;
			TooltipManager.Instance.SetTextAndSize(this);
			base.StartCoroutine(TooltipManager.Instance.Show(this));
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x00090F90 File Offset: 0x0008F190
		public void ForceRefreshTooltip()
		{
			if (this.Tooltip != null && this.Tooltip.GameObject != null && base.enabled && base.gameObject.activeInHierarchy)
			{
				this.Tooltip.Deactivate(false);
				this.Tooltip.WarmUp();
				this.Tooltip.ResetParameterizedFields();
				this.Tooltip.StaysOpen = this.staysOpen;
				this.Tooltip.NeverRotate = this.neverRotate;
				this.Tooltip.IsBlocking = this.isBlocking;
				TooltipManager.Instance.SetTextAndSize(this);
				base.StartCoroutine(TooltipManager.Instance.Show(this));
			}
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x00091048 File Offset: 0x0008F248
		public void ForceRefreshTooltipIfOpen()
		{
			if (this.Tooltip != null && this.Tooltip.GameObject != null && base.enabled && base.gameObject.activeInHierarchy && TooltipManager.Instance.lastTooltipTrigger == this)
			{
				TooltipManager.Instance.SetTextAndSize(this);
			}
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x000910A4 File Offset: 0x0008F2A4
		public void ForceHideTooltip()
		{
			this.hoverTimer = (this.popupTimer = 0f);
			if (this.Tooltip != null)
			{
				this.Tooltip.Deactivate(false);
			}
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x000910D9 File Offset: 0x0008F2D9
		public void DisablePendingTooltips()
		{
			TooltipManager.Instance.attemptingToShowTooltip = false;
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x000910E8 File Offset: 0x0008F2E8
		public void StopHover(bool delayReparentOneFrame = false)
		{
			if (this.Tooltip == null || this.Tooltip.GameObject == null)
			{
				return;
			}
			if (this.isRemotelyActivated || (this.Tooltip.StaysOpen && this.Tooltip.IsBlocking))
			{
				return;
			}
			if (this.Tooltip.StaysOpen && this.Tooltip.TooltipTrigger == this)
			{
				return;
			}
			this.hoverTimer = 0f;
			if (this.Tooltip != null)
			{
				this.Tooltip.Deactivate(delayReparentOneFrame);
			}
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x00091174 File Offset: 0x0008F374
		public void Popup(float duration, GameObject triggeredBy)
		{
			if (!TooltipManager.Instance.tooltipsEnabled)
			{
				return;
			}
			if (this.popupTimer > 0f || TooltipManager.Instance.BlockingTooltip != null)
			{
				return;
			}
			this.Initialize();
			if (this.minTextWidth > this.maxTextWidth)
			{
				this.maxTextWidth = this.minTextWidth;
			}
			this.Tooltip.WarmUp();
			this.Tooltip.StaysOpen = this.staysOpen;
			this.Tooltip.NeverRotate = this.neverRotate;
			this.Tooltip.IsBlocking = this.isBlocking;
			TooltipManager.Instance.SetTextAndSize(this);
			base.StartCoroutine(TooltipManager.Instance.Show(this));
			this.popupTimer = 0.001f;
			this.popupTime = duration;
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00091238 File Offset: 0x0008F438
		public void SetDelegate(string parameterName, ParameterizedTextField.BuildStringOnTooltipHover del)
		{
			this.SetText(parameterName, new StringBuilder(base.name).Append(":").Append(parameterName).Append(" delegate")
				.ToString());
			foreach (ParameterizedTextField parameterizedTextField in this.parameterizedTextFields)
			{
				if (!(parameterizedTextField.name != parameterName))
				{
					parameterizedTextField.del = del;
					parameterizedTextField.valueOnDemand = true;
				}
			}
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x000912D4 File Offset: 0x0008F4D4
		public void SetText(string parameterName, string text)
		{
			if (this.parameterizedTextFields == null)
			{
				this.parameterizedTextFields = new List<ParameterizedTextField>();
			}
			for (int i = 0; i < this.parameterizedTextFields.Count; i++)
			{
				ParameterizedTextField parameterizedTextField = this.parameterizedTextFields[i];
				if (parameterizedTextField.name == parameterName)
				{
					parameterizedTextField.value = text;
					return;
				}
			}
			this.parameterizedTextFields.Add(new ParameterizedTextField
			{
				name = parameterName,
				placeholder = string.Format("{0}{1}{0}", TooltipManager.Instance.TextFieldDelimiter, parameterName),
				value = text
			});
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00091368 File Offset: 0x0008F568
		public void SetImage(string parameterName, Sprite sprite)
		{
			if (this.dynamicImageFields == null)
			{
				this.dynamicImageFields = new List<DynamicImageField>();
			}
			bool flag = false;
			foreach (DynamicImageField dynamicImageField in this.dynamicImageFields)
			{
				if (!(dynamicImageField.name != parameterName))
				{
					dynamicImageField.replacementSprite = sprite;
					flag = true;
				}
			}
			if (!flag)
			{
				this.dynamicImageFields.Add(new DynamicImageField
				{
					name = parameterName,
					placeholderSprite = null,
					replacementSprite = sprite
				});
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00091408 File Offset: 0x0008F608
		public void TurnSectionOn(string parameterName)
		{
			this.ToggleSection(parameterName, true);
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00091412 File Offset: 0x0008F612
		public void TurnSectionOff(string parameterName)
		{
			this.ToggleSection(parameterName, false);
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0009141C File Offset: 0x0008F61C
		private void ToggleSection(string parameterName, bool isOn)
		{
			if (this.dynamicSectionFields == null)
			{
				this.dynamicSectionFields = new List<DynamicSectionField>();
			}
			bool flag = false;
			foreach (DynamicSectionField dynamicSectionField in this.dynamicSectionFields)
			{
				if (!(dynamicSectionField.name != parameterName))
				{
					dynamicSectionField.isOn = isOn;
					flag = true;
				}
			}
			if (!flag)
			{
				this.dynamicSectionFields.Add(new DynamicSectionField
				{
					name = parameterName,
					isOn = isOn
				});
			}
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x000914B8 File Offset: 0x0008F6B8
		public void OnDisable()
		{
			if (!base.gameObject.scene.isLoaded || !GameControl.loadcycle100)
			{
				return;
			}
			if (TooltipManager.Instance != null)
			{
				if (TooltipManager.Instance.touchSupport)
				{
					return;
				}
				if (TooltipManager.Instance.lastTooltipTrigger != null && TooltipManager.Instance.lastTooltipTrigger == this)
				{
					this.StopHover(true);
				}
			}
		}

		// Token: 0x0400167D RID: 5757
		[HideInInspector]
		public TooltipStyle tooltipStyle;

		// Token: 0x0400167E RID: 5758
		[HideInInspector]
		public List<ParameterizedTextField> parameterizedTextFields;

		// Token: 0x0400167F RID: 5759
		[HideInInspector]
		public List<DynamicImageField> dynamicImageFields;

		// Token: 0x04001680 RID: 5760
		[HideInInspector]
		public List<DynamicSectionField> dynamicSectionFields;

		// Token: 0x04001681 RID: 5761
		[HideInInspector]
		public bool isRemotelyActivated;

		// Token: 0x04001683 RID: 5763
		public bool worldSpace;

		// Token: 0x04001684 RID: 5764
		public TooltipType tooltipType = TooltipType.Supplemental;

		// Token: 0x04001685 RID: 5765
		[Tooltip("Controls the color and fade amount of the tooltip background.")]
		public Color backgroundTint = Color.white;

		// Token: 0x04001686 RID: 5766
		public TipPosition tipPosition;

		// Token: 0x04001687 RID: 5767
		public int minTextWidth;

		// Token: 0x04001688 RID: 5768
		public int maxTextWidth = 300;

		// Token: 0x04001689 RID: 5769
		[Tooltip("JC - prevents essential tooltip elements from being destroyed when dropdowns are closed and destroyed by TMP")]
		public bool disablePendingTooltipsOnMouseExit;

		// Token: 0x0400168A RID: 5770
		[HideInInspector]
		[Tooltip("Once open, this tooltip will stay open until the user hovers over another tooltip trigger or something (like a script) manually closes it.")]
		public bool staysOpen;

		// Token: 0x0400168B RID: 5771
		[HideInInspector]
		[Tooltip("If true, this tooltip will not be angled/rotated along with other tooltips (see MatchRotationTo on TooltipManager).")]
		public bool neverRotate;

		// Token: 0x0400168C RID: 5772
		[HideInInspector]
		[Tooltip("While open, this tooltip will prevent any other tooltips from triggering. Something (like a script) will need to manually close it.")]
		public bool isBlocking;

		// Token: 0x0400168D RID: 5773
		private float hoverTimer;

		// Token: 0x0400168E RID: 5774
		private float popupTimer;

		// Token: 0x0400168F RID: 5775
		private float tooltipDelay = 0.2f;

		// Token: 0x04001690 RID: 5776
		private float popupTime = 2f;

		// Token: 0x04001691 RID: 5777
		private bool isInitialized;

		// Token: 0x04001692 RID: 5778
		private bool isMouseOver;

		// Token: 0x04001693 RID: 5779
		private bool isMouseDown;
	}
}
