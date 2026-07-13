using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Iced.Intel
{
	// Token: 0x0200060F RID: 1551
	[NullableContext(1)]
	[Nullable(0)]
	[Serializable]
	internal class EncoderException : Exception
	{
		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x00068ACB File Offset: 0x00066CCB
		public Instruction Instruction { get; }

		// Token: 0x06001FFE RID: 8190 RVA: 0x00068AD3 File Offset: 0x00066CD3
		public EncoderException(string message, in Instruction instruction)
			: base(message)
		{
			this.Instruction = instruction;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x0002A941 File Offset: 0x00028B41
		protected EncoderException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
