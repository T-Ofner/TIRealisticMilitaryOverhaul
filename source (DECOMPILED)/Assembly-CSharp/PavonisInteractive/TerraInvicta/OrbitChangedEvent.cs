using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B5 RID: 1461
	public class OrbitChangedEvent : GameEvent
	{
		// Token: 0x060027AD RID: 10157 RVA: 0x000D8A21 File Offset: 0x000D6C21
		public OrbitChangedEvent(TISpaceObjectState selectedObject)
		{
			this.orbitChangedObject = selectedObject;
		}

		// Token: 0x04001D61 RID: 7521
		public TISpaceObjectState orbitChangedObject;
	}
}
