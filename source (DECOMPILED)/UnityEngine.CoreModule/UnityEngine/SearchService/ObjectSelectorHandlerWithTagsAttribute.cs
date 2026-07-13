using System;

namespace UnityEngine.SearchService
{
	// Token: 0x020002AC RID: 684
	[AttributeUsage(AttributeTargets.Field)]
	public class ObjectSelectorHandlerWithTagsAttribute : Attribute
	{
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x0002D7B2 File Offset: 0x0002B9B2
		public string[] tags { get; }

		// Token: 0x06001C04 RID: 7172 RVA: 0x0002D7BA File Offset: 0x0002B9BA
		public ObjectSelectorHandlerWithTagsAttribute(params string[] tags)
		{
			this.tags = tags;
		}
	}
}
