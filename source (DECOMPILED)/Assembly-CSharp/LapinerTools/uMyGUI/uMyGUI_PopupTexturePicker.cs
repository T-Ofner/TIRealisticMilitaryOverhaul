using System;
using UnityEngine;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000523 RID: 1315
	public class uMyGUI_PopupTexturePicker : uMyGUI_PopupText
	{
		// Token: 0x060020B1 RID: 8369 RVA: 0x000A9533 File Offset: 0x000A7733
		public override void Hide()
		{
			base.Hide();
			if (this.m_picker != null)
			{
				this.m_picker.ButtonCallback = null;
			}
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000A9558 File Offset: 0x000A7758
		public virtual uMyGUI_PopupText SetPicker(Texture2D[] p_textures, int p_selectedIndex, Action<int> p_buttonCallback)
		{
			if (this.m_picker != null)
			{
				this.m_picker.ButtonCallback = delegate(int p_clickedIndex)
				{
					p_buttonCallback(p_clickedIndex);
					this.Hide();
				};
				this.m_picker.SetTextures(p_textures, p_selectedIndex);
			}
			return this;
		}

		// Token: 0x040018F0 RID: 6384
		[SerializeField]
		protected uMyGUI_TexturePicker m_picker;
	}
}
