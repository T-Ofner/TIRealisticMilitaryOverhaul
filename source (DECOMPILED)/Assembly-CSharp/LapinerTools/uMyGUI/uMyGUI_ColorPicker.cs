using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x0200051A RID: 1306
	public class uMyGUI_ColorPicker : MonoBehaviour
	{
		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x000A761B File Offset: 0x000A581B
		// (set) Token: 0x06002034 RID: 8244 RVA: 0x000A7623 File Offset: 0x000A5823
		public Slider RedSlider
		{
			get
			{
				return this.m_redSlider;
			}
			set
			{
				this.m_redSlider = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06002035 RID: 8245 RVA: 0x000A762C File Offset: 0x000A582C
		// (set) Token: 0x06002036 RID: 8246 RVA: 0x000A7634 File Offset: 0x000A5834
		public Slider GreenSlider
		{
			get
			{
				return this.m_greenSlider;
			}
			set
			{
				this.m_greenSlider = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06002037 RID: 8247 RVA: 0x000A763D File Offset: 0x000A583D
		// (set) Token: 0x06002038 RID: 8248 RVA: 0x000A7645 File Offset: 0x000A5845
		public Slider BlueSlider
		{
			get
			{
				return this.m_blueSlider;
			}
			set
			{
				this.m_blueSlider = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x000A764E File Offset: 0x000A584E
		// (set) Token: 0x0600203A RID: 8250 RVA: 0x000A7656 File Offset: 0x000A5856
		public Color PickedColor
		{
			get
			{
				return this.m_pickedColor;
			}
			set
			{
				if (this.m_pickedColor != value)
				{
					this.m_pickedColor = value;
					this.UpdateColor();
					if (this.m_onChanged != null)
					{
						this.m_onChanged(this, new uMyGUI_ColorPicker.ColorEventArgs(this.m_pickedColor));
					}
				}
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x000A7692 File Offset: 0x000A5892
		// (set) Token: 0x0600203C RID: 8252 RVA: 0x000A769A File Offset: 0x000A589A
		public Graphic ColorPreview
		{
			get
			{
				return this.m_colorPreview;
			}
			set
			{
				this.m_colorPreview = value;
			}
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000A76A4 File Offset: 0x000A58A4
		private void Start()
		{
			if (this.m_redSlider == null || this.m_greenSlider == null || this.m_blueSlider == null)
			{
				Debug.LogError("uMyGUI_ColorPicker: all three sliders (RGB) must be set in inspector!");
				base.enabled = false;
				return;
			}
			this.UpdateColor();
			this.m_redSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetRedValue));
			this.m_greenSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetGreenValue));
			this.m_blueSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetBlueValue));
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000A7748 File Offset: 0x000A5948
		private void OnDestroy()
		{
			this.m_onChanged = null;
			this.m_redSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.SetRedValue));
			this.m_greenSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.SetGreenValue));
			this.m_blueSlider.onValueChanged.RemoveListener(new UnityAction<float>(this.SetBlueValue));
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000A77B0 File Offset: 0x000A59B0
		private void SetRedValue(float p_redValue)
		{
			if (this.m_pickedColor.r != p_redValue)
			{
				this.m_pickedColor.r = p_redValue;
				this.UpdateColor();
				if (this.m_onChanged != null)
				{
					this.m_onChanged(this, new uMyGUI_ColorPicker.ColorEventArgs(this.m_pickedColor));
				}
			}
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000A77FC File Offset: 0x000A59FC
		private void SetGreenValue(float p_greenValue)
		{
			if (this.m_pickedColor.g != p_greenValue)
			{
				this.m_pickedColor.g = p_greenValue;
				this.UpdateColor();
				if (this.m_onChanged != null)
				{
					this.m_onChanged(this, new uMyGUI_ColorPicker.ColorEventArgs(this.m_pickedColor));
				}
			}
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000A7848 File Offset: 0x000A5A48
		private void SetBlueValue(float p_blueValue)
		{
			if (this.m_pickedColor.b != p_blueValue)
			{
				this.m_pickedColor.b = p_blueValue;
				this.UpdateColor();
				if (this.m_onChanged != null)
				{
					this.m_onChanged(this, new uMyGUI_ColorPicker.ColorEventArgs(this.m_pickedColor));
				}
			}
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000A7894 File Offset: 0x000A5A94
		private void UpdateColor()
		{
			this.m_redSlider.value = this.m_pickedColor.r;
			this.m_greenSlider.value = this.m_pickedColor.g;
			this.m_blueSlider.value = this.m_pickedColor.b;
			if (this.m_colorPreview != null)
			{
				this.m_colorPreview.color = this.m_pickedColor;
			}
		}

		// Token: 0x040018A3 RID: 6307
		[SerializeField]
		private Slider m_redSlider;

		// Token: 0x040018A4 RID: 6308
		[SerializeField]
		private Slider m_greenSlider;

		// Token: 0x040018A5 RID: 6309
		[SerializeField]
		private Slider m_blueSlider;

		// Token: 0x040018A6 RID: 6310
		[SerializeField]
		private Color m_pickedColor = Color.gray;

		// Token: 0x040018A7 RID: 6311
		[SerializeField]
		private Graphic m_colorPreview;

		// Token: 0x040018A8 RID: 6312
		public EventHandler<uMyGUI_ColorPicker.ColorEventArgs> m_onChanged;

		// Token: 0x02000C80 RID: 3200
		public class ColorEventArgs : EventArgs
		{
			// Token: 0x06006C96 RID: 27798 RVA: 0x002FEBCB File Offset: 0x002FCDCB
			public ColorEventArgs(Color p_value)
			{
				this.Value = p_value;
			}

			// Token: 0x04004E47 RID: 20039
			public readonly Color Value;
		}
	}
}
