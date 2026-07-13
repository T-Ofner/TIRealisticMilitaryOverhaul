using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008FA RID: 2298
	public class RectTransformChangeListener : LayoutElement
	{
		// Token: 0x060057DD RID: 22493 RVA: 0x0028357C File Offset: 0x0028177C
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			UnityEvent onDimensionsChanged = this.OnDimensionsChanged;
			if (onDimensionsChanged == null)
			{
				return;
			}
			onDimensionsChanged.Invoke();
		}

		// Token: 0x04003F79 RID: 16249
		public UnityEvent OnDimensionsChanged;
	}
}
