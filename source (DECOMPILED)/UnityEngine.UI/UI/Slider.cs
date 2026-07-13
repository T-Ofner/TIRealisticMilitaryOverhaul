using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000036 RID: 54
	[AddComponentMenu("UI/Slider", 33)]
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public class Slider : Selectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00013BF5 File Offset: 0x00011DF5
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x00013BFD File Offset: 0x00011DFD
		public RectTransform fillRect
		{
			get
			{
				return this.m_FillRect;
			}
			set
			{
				if (SetPropertyUtility.SetClass<RectTransform>(ref this.m_FillRect, value))
				{
					this.UpdateCachedReferences();
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00013C19 File Offset: 0x00011E19
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00013C21 File Offset: 0x00011E21
		public RectTransform handleRect
		{
			get
			{
				return this.m_HandleRect;
			}
			set
			{
				if (SetPropertyUtility.SetClass<RectTransform>(ref this.m_HandleRect, value))
				{
					this.UpdateCachedReferences();
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00013C3D File Offset: 0x00011E3D
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00013C45 File Offset: 0x00011E45
		public Slider.Direction direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<Slider.Direction>(ref this.m_Direction, value))
				{
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00013C5B File Offset: 0x00011E5B
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00013C63 File Offset: 0x00011E63
		public float minValue
		{
			get
			{
				return this.m_MinValue;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_MinValue, value))
				{
					this.Set(this.m_Value, true);
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00013C86 File Offset: 0x00011E86
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00013C8E File Offset: 0x00011E8E
		public float maxValue
		{
			get
			{
				return this.m_MaxValue;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_MaxValue, value))
				{
					this.Set(this.m_Value, true);
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00013CB1 File Offset: 0x00011EB1
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00013CB9 File Offset: 0x00011EB9
		public bool wholeNumbers
		{
			get
			{
				return this.m_WholeNumbers;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<bool>(ref this.m_WholeNumbers, value))
				{
					this.Set(this.m_Value, true);
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00013CDC File Offset: 0x00011EDC
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00013CF8 File Offset: 0x00011EF8
		public virtual float value
		{
			get
			{
				if (!this.wholeNumbers)
				{
					return this.m_Value;
				}
				return Mathf.Round(this.m_Value);
			}
			set
			{
				this.Set(value, true);
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00013D02 File Offset: 0x00011F02
		public virtual void SetValueWithoutNotify(float input)
		{
			this.Set(input, false);
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00013D0C File Offset: 0x00011F0C
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00013D3E File Offset: 0x00011F3E
		public float normalizedValue
		{
			get
			{
				if (Mathf.Approximately(this.minValue, this.maxValue))
				{
					return 0f;
				}
				return Mathf.InverseLerp(this.minValue, this.maxValue, this.value);
			}
			set
			{
				this.value = Mathf.Lerp(this.minValue, this.maxValue, value);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00013D58 File Offset: 0x00011F58
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00013D60 File Offset: 0x00011F60
		public Slider.SliderEvent onValueChanged
		{
			get
			{
				return this.m_OnValueChanged;
			}
			set
			{
				this.m_OnValueChanged = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00013D69 File Offset: 0x00011F69
		private float stepSize
		{
			get
			{
				if (!this.wholeNumbers)
				{
					return (this.maxValue - this.minValue) * 0.1f;
				}
				return 1f;
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00013D8C File Offset: 0x00011F8C
		protected Slider()
		{
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00013DB5 File Offset: 0x00011FB5
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00013DB7 File Offset: 0x00011FB7
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00013DB9 File Offset: 0x00011FB9
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00013DBB File Offset: 0x00011FBB
		protected override void OnEnable()
		{
			base.OnEnable();
			this.UpdateCachedReferences();
			this.Set(this.m_Value, false);
			this.UpdateVisuals();
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00013DDC File Offset: 0x00011FDC
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			base.OnDisable();
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00013DEF File Offset: 0x00011FEF
		protected virtual void Update()
		{
			if (this.m_DelayedUpdateVisuals)
			{
				this.m_DelayedUpdateVisuals = false;
				this.Set(this.m_Value, false);
				this.UpdateVisuals();
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00013E14 File Offset: 0x00012014
		protected override void OnDidApplyAnimationProperties()
		{
			this.m_Value = this.ClampValue(this.m_Value);
			float num = this.normalizedValue;
			if (this.m_FillContainerRect != null)
			{
				if (this.m_FillImage != null && this.m_FillImage.type == Image.Type.Filled)
				{
					num = this.m_FillImage.fillAmount;
				}
				else
				{
					num = (this.reverseValue ? (1f - this.m_FillRect.anchorMin[(int)this.axis]) : this.m_FillRect.anchorMax[(int)this.axis]);
				}
			}
			else if (this.m_HandleContainerRect != null)
			{
				num = (this.reverseValue ? (1f - this.m_HandleRect.anchorMin[(int)this.axis]) : this.m_HandleRect.anchorMin[(int)this.axis]);
			}
			this.UpdateVisuals();
			if (num != this.normalizedValue)
			{
				UISystemProfilerApi.AddMarker("Slider.value", this);
				this.onValueChanged.Invoke(this.m_Value);
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00013F38 File Offset: 0x00012138
		private void UpdateCachedReferences()
		{
			if (this.m_FillRect && this.m_FillRect != (RectTransform)base.transform)
			{
				this.m_FillTransform = this.m_FillRect.transform;
				this.m_FillImage = this.m_FillRect.GetComponent<Image>();
				if (this.m_FillTransform.parent != null)
				{
					this.m_FillContainerRect = this.m_FillTransform.parent.GetComponent<RectTransform>();
				}
			}
			else
			{
				this.m_FillRect = null;
				this.m_FillContainerRect = null;
				this.m_FillImage = null;
			}
			if (this.m_HandleRect && this.m_HandleRect != (RectTransform)base.transform)
			{
				this.m_HandleTransform = this.m_HandleRect.transform;
				if (this.m_HandleTransform.parent != null)
				{
					this.m_HandleContainerRect = this.m_HandleTransform.parent.GetComponent<RectTransform>();
					return;
				}
			}
			else
			{
				this.m_HandleRect = null;
				this.m_HandleContainerRect = null;
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001403C File Offset: 0x0001223C
		private float ClampValue(float input)
		{
			float num = Mathf.Clamp(input, this.minValue, this.maxValue);
			if (this.wholeNumbers)
			{
				num = Mathf.Round(num);
			}
			return num;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0001406C File Offset: 0x0001226C
		protected virtual void Set(float input, bool sendCallback = true)
		{
			float num = this.ClampValue(input);
			if (this.m_Value == num)
			{
				return;
			}
			this.m_Value = num;
			this.UpdateVisuals();
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Slider.value", this);
				this.m_OnValueChanged.Invoke(num);
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000140B2 File Offset: 0x000122B2
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			if (!this.IsActive())
			{
				return;
			}
			this.UpdateVisuals();
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000140C9 File Offset: 0x000122C9
		private Slider.Axis axis
		{
			get
			{
				if (this.m_Direction != Slider.Direction.LeftToRight && this.m_Direction != Slider.Direction.RightToLeft)
				{
					return Slider.Axis.Vertical;
				}
				return Slider.Axis.Horizontal;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000140DF File Offset: 0x000122DF
		private bool reverseValue
		{
			get
			{
				return this.m_Direction == Slider.Direction.RightToLeft || this.m_Direction == Slider.Direction.TopToBottom;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000140F8 File Offset: 0x000122F8
		private void UpdateVisuals()
		{
			this.m_Tracker.Clear();
			if (this.m_FillContainerRect != null)
			{
				this.m_Tracker.Add(this, this.m_FillRect, DrivenTransformProperties.Anchors);
				Vector2 zero = Vector2.zero;
				Vector2 one = Vector2.one;
				if (this.m_FillImage != null && this.m_FillImage.type == Image.Type.Filled)
				{
					this.m_FillImage.fillAmount = this.normalizedValue;
				}
				else if (this.reverseValue)
				{
					zero[(int)this.axis] = 1f - this.normalizedValue;
				}
				else
				{
					one[(int)this.axis] = this.normalizedValue;
				}
				this.m_FillRect.anchorMin = zero;
				this.m_FillRect.anchorMax = one;
			}
			if (this.m_HandleContainerRect != null)
			{
				this.m_Tracker.Add(this, this.m_HandleRect, DrivenTransformProperties.Anchors);
				Vector2 zero2 = Vector2.zero;
				Vector2 one2 = Vector2.one;
				zero2[(int)this.axis] = (one2[(int)this.axis] = (this.reverseValue ? (1f - this.normalizedValue) : this.normalizedValue));
				this.m_HandleRect.anchorMin = zero2;
				this.m_HandleRect.anchorMax = one2;
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00014248 File Offset: 0x00012448
		private void UpdateDrag(PointerEventData eventData, Camera cam)
		{
			RectTransform rectTransform = this.m_HandleContainerRect ?? this.m_FillContainerRect;
			if (rectTransform != null && rectTransform.rect.size[(int)this.axis] > 0f)
			{
				Vector2 zero = Vector2.zero;
				if (!MultipleDisplayUtilities.GetRelativeMousePositionForDrag(eventData, ref zero))
				{
					return;
				}
				Vector2 vector;
				if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, zero, cam, out vector))
				{
					return;
				}
				vector -= rectTransform.rect.position;
				float num = Mathf.Clamp01((vector - this.m_Offset)[(int)this.axis] / rectTransform.rect.size[(int)this.axis]);
				this.normalizedValue = (this.reverseValue ? (1f - num) : num);
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00014326 File Offset: 0x00012526
		private bool MayDrag(PointerEventData eventData)
		{
			return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00014344 File Offset: 0x00012544
		public override void OnPointerDown(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			base.OnPointerDown(eventData);
			this.m_Offset = Vector2.zero;
			if (this.m_HandleContainerRect != null && RectTransformUtility.RectangleContainsScreenPoint(this.m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.enterEventCamera))
			{
				Vector2 vector;
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.pressEventCamera, out vector))
				{
					this.m_Offset = vector;
					return;
				}
			}
			else
			{
				this.UpdateDrag(eventData, eventData.pressEventCamera);
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000143CE File Offset: 0x000125CE
		public virtual void OnDrag(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			this.UpdateDrag(eventData, eventData.pressEventCamera);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000143E8 File Offset: 0x000125E8
		public override void OnMove(AxisEventData eventData)
		{
			if (!this.IsActive() || !this.IsInteractable())
			{
				base.OnMove(eventData);
				return;
			}
			switch (eventData.moveDir)
			{
			case MoveDirection.Left:
				if (this.axis == Slider.Axis.Horizontal && this.FindSelectableOnLeft() == null)
				{
					this.Set(this.reverseValue ? (this.value + this.stepSize) : (this.value - this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Up:
				if (this.axis == Slider.Axis.Vertical && this.FindSelectableOnUp() == null)
				{
					this.Set(this.reverseValue ? (this.value - this.stepSize) : (this.value + this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Right:
				if (this.axis == Slider.Axis.Horizontal && this.FindSelectableOnRight() == null)
				{
					this.Set(this.reverseValue ? (this.value - this.stepSize) : (this.value + this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Down:
				if (this.axis == Slider.Axis.Vertical && this.FindSelectableOnDown() == null)
				{
					this.Set(this.reverseValue ? (this.value + this.stepSize) : (this.value - this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00014554 File Offset: 0x00012754
		public override Selectable FindSelectableOnLeft()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Horizontal)
			{
				return null;
			}
			return base.FindSelectableOnLeft();
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00014584 File Offset: 0x00012784
		public override Selectable FindSelectableOnRight()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Horizontal)
			{
				return null;
			}
			return base.FindSelectableOnRight();
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000145B4 File Offset: 0x000127B4
		public override Selectable FindSelectableOnUp()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Vertical)
			{
				return null;
			}
			return base.FindSelectableOnUp();
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000145E4 File Offset: 0x000127E4
		public override Selectable FindSelectableOnDown()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Vertical)
			{
				return null;
			}
			return base.FindSelectableOnDown();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00014613 File Offset: 0x00012813
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			eventData.useDragThreshold = false;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001461C File Offset: 0x0001281C
		public void SetDirection(Slider.Direction direction, bool includeRectLayouts)
		{
			Slider.Axis axis = this.axis;
			bool reverseValue = this.reverseValue;
			this.direction = direction;
			if (!includeRectLayouts)
			{
				return;
			}
			if (this.axis != axis)
			{
				RectTransformUtility.FlipLayoutAxes(base.transform as RectTransform, true, true);
			}
			if (this.reverseValue != reverseValue)
			{
				RectTransformUtility.FlipLayoutOnAxis(base.transform as RectTransform, (int)this.axis, true, true);
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0001467E File Offset: 0x0001287E
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04000159 RID: 345
		[SerializeField]
		private RectTransform m_FillRect;

		// Token: 0x0400015A RID: 346
		[SerializeField]
		private RectTransform m_HandleRect;

		// Token: 0x0400015B RID: 347
		[Space]
		[SerializeField]
		private Slider.Direction m_Direction;

		// Token: 0x0400015C RID: 348
		[SerializeField]
		private float m_MinValue;

		// Token: 0x0400015D RID: 349
		[SerializeField]
		private float m_MaxValue = 1f;

		// Token: 0x0400015E RID: 350
		[SerializeField]
		private bool m_WholeNumbers;

		// Token: 0x0400015F RID: 351
		[SerializeField]
		protected float m_Value;

		// Token: 0x04000160 RID: 352
		[Space]
		[SerializeField]
		private Slider.SliderEvent m_OnValueChanged = new Slider.SliderEvent();

		// Token: 0x04000161 RID: 353
		private Image m_FillImage;

		// Token: 0x04000162 RID: 354
		private Transform m_FillTransform;

		// Token: 0x04000163 RID: 355
		private RectTransform m_FillContainerRect;

		// Token: 0x04000164 RID: 356
		private Transform m_HandleTransform;

		// Token: 0x04000165 RID: 357
		private RectTransform m_HandleContainerRect;

		// Token: 0x04000166 RID: 358
		private Vector2 m_Offset = Vector2.zero;

		// Token: 0x04000167 RID: 359
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x04000168 RID: 360
		private bool m_DelayedUpdateVisuals;

		// Token: 0x020000A8 RID: 168
		public enum Direction
		{
			// Token: 0x040002F4 RID: 756
			LeftToRight,
			// Token: 0x040002F5 RID: 757
			RightToLeft,
			// Token: 0x040002F6 RID: 758
			BottomToTop,
			// Token: 0x040002F7 RID: 759
			TopToBottom
		}

		// Token: 0x020000A9 RID: 169
		[Serializable]
		public class SliderEvent : UnityEvent<float>
		{
		}

		// Token: 0x020000AA RID: 170
		private enum Axis
		{
			// Token: 0x040002F9 RID: 761
			Horizontal,
			// Token: 0x040002FA RID: 762
			Vertical
		}
	}
}
