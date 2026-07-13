using System;
using UnityEngine.Scripting;

namespace UnityEngine.Serialization
{
	// Token: 0x020002A7 RID: 679
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
	[RequiredByNativeCode]
	public class FormerlySerializedAsAttribute : Attribute
	{
		// Token: 0x06001BF1 RID: 7153 RVA: 0x0002D4D8 File Offset: 0x0002B6D8
		public FormerlySerializedAsAttribute(string oldName)
		{
			this.m_oldName = oldName;
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x0002D4EC File Offset: 0x0002B6EC
		public string oldName
		{
			get
			{
				return this.m_oldName;
			}
		}

		// Token: 0x04000908 RID: 2312
		private string m_oldName;
	}
}
