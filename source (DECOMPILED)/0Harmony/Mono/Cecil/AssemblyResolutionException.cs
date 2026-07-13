using System;
using System.IO;
using System.Runtime.Serialization;

namespace Mono.Cecil
{
	// Token: 0x0200020A RID: 522
	[Serializable]
	internal sealed class AssemblyResolutionException : FileNotFoundException
	{
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x000268D5 File Offset: 0x00024AD5
		public AssemblyNameReference AssemblyReference
		{
			get
			{
				return this.reference;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x000268DD File Offset: 0x00024ADD
		public AssemblyResolutionException(AssemblyNameReference reference)
			: this(reference, null)
		{
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000268E7 File Offset: 0x00024AE7
		public AssemblyResolutionException(AssemblyNameReference reference, Exception innerException)
			: base(string.Format("Failed to resolve assembly: '{0}'", reference), innerException)
		{
			this.reference = reference;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00026902 File Offset: 0x00024B02
		private AssemblyResolutionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x040002F7 RID: 759
		private readonly AssemblyNameReference reference;
	}
}
