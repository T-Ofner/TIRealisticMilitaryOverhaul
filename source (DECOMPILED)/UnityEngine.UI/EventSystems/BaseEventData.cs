using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200004E RID: 78
	public class BaseEventData : AbstractEventData
	{
		// Token: 0x06000508 RID: 1288 RVA: 0x00017228 File Offset: 0x00015428
		public BaseEventData(EventSystem eventSystem)
		{
			this.m_EventSystem = eventSystem;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00017237 File Offset: 0x00015437
		public BaseInputModule currentInputModule
		{
			get
			{
				return this.m_EventSystem.currentInputModule;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00017244 File Offset: 0x00015444
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00017251 File Offset: 0x00015451
		public GameObject selectedObject
		{
			get
			{
				return this.m_EventSystem.currentSelectedGameObject;
			}
			set
			{
				this.m_EventSystem.SetSelectedGameObject(value, this);
			}
		}

		// Token: 0x040001AC RID: 428
		private readonly EventSystem m_EventSystem;
	}
}
