using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200003A RID: 58
	[AddComponentMenu("UI/Toggle", 31)]
	[RequireComponent(typeof(RectTransform))]
	public class Toggle : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0001553E File Offset: 0x0001373E
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00015546 File Offset: 0x00013746
		public ToggleGroup group
		{
			get
			{
				return this.m_Group;
			}
			set
			{
				this.SetToggleGroup(value, true);
				this.PlayEffect(true);
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00015557 File Offset: 0x00013757
		protected Toggle()
		{
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00015571 File Offset: 0x00013771
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00015573 File Offset: 0x00013773
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00015575 File Offset: 0x00013775
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00015577 File Offset: 0x00013777
		protected override void OnDestroy()
		{
			if (this.m_Group != null)
			{
				this.m_Group.EnsureValidState();
			}
			base.OnDestroy();
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00015598 File Offset: 0x00013798
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetToggleGroup(this.m_Group, false);
			this.PlayEffect(true);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000155B4 File Offset: 0x000137B4
		protected override void OnDisable()
		{
			this.SetToggleGroup(null, false);
			base.OnDisable();
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000155C4 File Offset: 0x000137C4
		protected override void OnDidApplyAnimationProperties()
		{
			if (this.graphic != null)
			{
				bool flag = !Mathf.Approximately(this.graphic.canvasRenderer.GetColor().a, 0f);
				if (this.m_IsOn != flag)
				{
					this.m_IsOn = flag;
					this.Set(!flag, true);
				}
			}
			base.OnDidApplyAnimationProperties();
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00015624 File Offset: 0x00013824
		private void SetToggleGroup(ToggleGroup newGroup, bool setMemberValue)
		{
			if (this.m_Group != null)
			{
				this.m_Group.UnregisterToggle(this);
			}
			if (setMemberValue)
			{
				this.m_Group = newGroup;
			}
			if (newGroup != null && this.IsActive())
			{
				newGroup.RegisterToggle(this);
			}
			if (newGroup != null && this.isOn && this.IsActive())
			{
				newGroup.NotifyToggleOn(this, true);
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0001568E File Offset: 0x0001388E
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00015696 File Offset: 0x00013896
		public bool isOn
		{
			get
			{
				return this.m_IsOn;
			}
			set
			{
				this.Set(value, true);
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000156A0 File Offset: 0x000138A0
		public void SetIsOnWithoutNotify(bool value)
		{
			this.Set(value, false);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000156AC File Offset: 0x000138AC
		private void Set(bool value, bool sendCallback = true)
		{
			if (this.m_IsOn == value)
			{
				return;
			}
			this.m_IsOn = value;
			if (this.m_Group != null && this.m_Group.isActiveAndEnabled && this.IsActive() && (this.m_IsOn || (!this.m_Group.AnyTogglesOn() && !this.m_Group.allowSwitchOff)))
			{
				this.m_IsOn = true;
				this.m_Group.NotifyToggleOn(this, sendCallback);
			}
			this.PlayEffect(this.toggleTransition == Toggle.ToggleTransition.None);
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Toggle.value", this);
				this.onValueChanged.Invoke(this.m_IsOn);
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00015751 File Offset: 0x00013951
		private void PlayEffect(bool instant)
		{
			if (this.graphic == null)
			{
				return;
			}
			this.graphic.CrossFadeAlpha(this.m_IsOn ? 1f : 0f, instant ? 0f : 0.1f, true);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00015791 File Offset: 0x00013991
		protected override void Start()
		{
			this.PlayEffect(true);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001579A File Offset: 0x0001399A
		private void InternalToggle()
		{
			if (!this.IsActive() || !this.IsInteractable())
			{
				return;
			}
			this.isOn = !this.isOn;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000157BC File Offset: 0x000139BC
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			this.InternalToggle();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000157CD File Offset: 0x000139CD
		public virtual void OnSubmit(BaseEventData eventData)
		{
			this.InternalToggle();
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000157D5 File Offset: 0x000139D5
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04000175 RID: 373
		public Toggle.ToggleTransition toggleTransition = Toggle.ToggleTransition.Fade;

		// Token: 0x04000176 RID: 374
		public Graphic graphic;

		// Token: 0x04000177 RID: 375
		[SerializeField]
		private ToggleGroup m_Group;

		// Token: 0x04000178 RID: 376
		public Toggle.ToggleEvent onValueChanged = new Toggle.ToggleEvent();

		// Token: 0x04000179 RID: 377
		[Tooltip("Is the toggle currently on or off?")]
		[SerializeField]
		private bool m_IsOn;

		// Token: 0x020000AC RID: 172
		public enum ToggleTransition
		{
			// Token: 0x04000306 RID: 774
			None,
			// Token: 0x04000307 RID: 775
			Fade
		}

		// Token: 0x020000AD RID: 173
		[Serializable]
		public class ToggleEvent : UnityEvent<bool>
		{
		}
	}
}
