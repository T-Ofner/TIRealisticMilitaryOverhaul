using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001D5 RID: 469
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class ContextMenu : Attribute
	{
		// Token: 0x060014D0 RID: 5328 RVA: 0x00021C07 File Offset: 0x0001FE07
		public ContextMenu(string itemName)
			: this(itemName, false)
		{
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x00021C13 File Offset: 0x0001FE13
		public ContextMenu(string itemName, bool isValidateFunction)
			: this(itemName, isValidateFunction, 1000000)
		{
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x00021C24 File Offset: 0x0001FE24
		public ContextMenu(string itemName, bool isValidateFunction, int priority)
		{
			this.menuItem = itemName;
			this.validate = isValidateFunction;
			this.priority = priority;
		}

		// Token: 0x0400074A RID: 1866
		public readonly string menuItem;

		// Token: 0x0400074B RID: 1867
		public readonly bool validate;

		// Token: 0x0400074C RID: 1868
		public readonly int priority;
	}
}
