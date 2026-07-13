using System;

namespace UnityEngine.SearchService
{
	// Token: 0x020002AB RID: 683
	[AttributeUsage(AttributeTargets.Field)]
	public class ObjectSelectorHandlerWithLabelsAttribute : Attribute
	{
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x0002D772 File Offset: 0x0002B972
		public string[] labels { get; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001C00 RID: 7168 RVA: 0x0002D77A File Offset: 0x0002B97A
		public bool matchAll { get; }

		// Token: 0x06001C01 RID: 7169 RVA: 0x0002D782 File Offset: 0x0002B982
		public ObjectSelectorHandlerWithLabelsAttribute(params string[] labels)
		{
			this.labels = labels;
			this.matchAll = true;
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x0002D79A File Offset: 0x0002B99A
		public ObjectSelectorHandlerWithLabelsAttribute(bool matchAll, params string[] labels)
		{
			this.labels = labels;
			this.matchAll = matchAll;
		}
	}
}
