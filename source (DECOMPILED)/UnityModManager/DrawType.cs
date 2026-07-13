using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// [0.18.0]
	/// </summary>
	// Token: 0x02000011 RID: 17
	public enum DrawType
	{
		/// <summary>
		/// Automatically detects which GUI to render.
		/// </summary>
		// Token: 0x0400003D RID: 61
		Auto,
		/// <summary>
		/// Do not render.
		/// </summary>
		// Token: 0x0400003E RID: 62
		Ignore,
		/// <summary>
		/// Text field or area text field. Supports parameter TextArea.
		/// </summary>
		// Token: 0x0400003F RID: 63
		Field,
		/// <summary>
		/// Integer and float number slider. Supports parameters Min, Max and Precision.
		/// </summary>
		// Token: 0x04000040 RID: 64
		Slider,
		/// <summary>
		/// Boolean checkbox.
		/// </summary>
		// Token: 0x04000041 RID: 65
		Toggle,
		/// <summary>
		/// Enum group checkbox.
		/// </summary>
		// Token: 0x04000042 RID: 66
		ToggleGroup,
		/// <summary>
		/// Enum multi checkbox. Use only with bits. [0.31.0]
		/// </summary>
		// Token: 0x04000043 RID: 67
		ToggleMulti,
		/// <summary>
		/// Enum multi checkbox popup. Use only with bits. [0.31.0]
		/// </summary>
		// Token: 0x04000044 RID: 68
		PopupToggleMulti,
		/// <summary>
		/// Enum group checklist popup.
		/// </summary>
		// Token: 0x04000045 RID: 69
		PopupList,
		/// <summary>
		/// GUI for creating key bindings.
		/// </summary>
		// Token: 0x04000046 RID: 70
		KeyBinding,
		/// <summary>
		/// GUI for creating key bindings without modifiers. [0.27.5]
		/// </summary>
		// Token: 0x04000047 RID: 71
		KeyBindingNoMod,
		/// <summary>
		/// Action delegate with or without argument to declaring class. Use it for a customized GUI [0.29.0]
		/// </summary>
		// Token: 0x04000048 RID: 72
		CustomGUI
	}
}
