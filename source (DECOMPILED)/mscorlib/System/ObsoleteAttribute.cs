using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020001AA RID: 426
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[Serializable]
	public sealed class ObsoleteAttribute : Attribute
	{
		// Token: 0x060011E9 RID: 4585 RVA: 0x000497AD File Offset: 0x000479AD
		public ObsoleteAttribute()
		{
			this._message = null;
			this._error = false;
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000497C3 File Offset: 0x000479C3
		public ObsoleteAttribute(string message)
		{
			this._message = message;
			this._error = false;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000497D9 File Offset: 0x000479D9
		public ObsoleteAttribute(string message, bool error)
		{
			this._message = message;
			this._error = error;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x000497EF File Offset: 0x000479EF
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x000497F7 File Offset: 0x000479F7
		public bool IsError
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x04000A4A RID: 2634
		private string _message;

		// Token: 0x04000A4B RID: 2635
		private bool _error;
	}
}
