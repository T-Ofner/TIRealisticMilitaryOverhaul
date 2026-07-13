using System;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x0200091C RID: 2332
	public interface IListPaneItem<T>
	{
		// Token: 0x060058FA RID: 22778
		void Initialize(T item);

		// Token: 0x060058FB RID: 22779
		void Refresh();
	}
}
