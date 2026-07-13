using System;

namespace UnityEngine
{
	// Token: 0x020001B9 RID: 441
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = true)]
	public class ContextMenuItemAttribute : PropertyAttribute
	{
		// Token: 0x06001444 RID: 5188 RVA: 0x00020E4E File Offset: 0x0001F04E
		public ContextMenuItemAttribute(string name, string function)
		{
			this.name = name;
			this.function = function;
		}

		// Token: 0x04000722 RID: 1826
		public readonly string name;

		// Token: 0x04000723 RID: 1827
		public readonly string function;
	}
}
