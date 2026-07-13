using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x0200005A RID: 90
	[AttributeUsage(AttributeTargets.Interface)]
	public sealed class JobProducerTypeAttribute : Attribute
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00003595 File Offset: 0x00001795
		public Type ProducerType { get; }

		// Token: 0x06000159 RID: 345 RVA: 0x0000359D File Offset: 0x0000179D
		public JobProducerTypeAttribute(Type producerType)
		{
			this.ProducerType = producerType;
		}
	}
}
