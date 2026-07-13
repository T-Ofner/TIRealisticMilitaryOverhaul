using System;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200096B RID: 2411
	public abstract class BaseComponent : IComponent
	{
		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06005BB1 RID: 23473 RVA: 0x002B5072 File Offset: 0x002B3272
		// (set) Token: 0x06005BB2 RID: 23474 RVA: 0x002B507A File Offset: 0x002B327A
		public ComponentMap map { get; private set; }

		// Token: 0x06005BB3 RID: 23475 RVA: 0x002B5083 File Offset: 0x002B3283
		protected BaseComponent()
			: this(ComponentMap.single)
		{
		}

		// Token: 0x06005BB4 RID: 23476 RVA: 0x002B5090 File Offset: 0x002B3290
		protected BaseComponent(ComponentMap map)
		{
			this.map = map;
		}
	}
}
