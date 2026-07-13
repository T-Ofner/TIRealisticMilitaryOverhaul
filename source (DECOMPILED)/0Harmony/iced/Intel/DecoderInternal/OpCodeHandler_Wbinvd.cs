using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000769 RID: 1897
	internal sealed class OpCodeHandler_Wbinvd : OpCodeHandler
	{
		// Token: 0x060024B0 RID: 9392 RVA: 0x0007D778 File Offset: 0x0007B978
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.options & DecoderOptions.NoWbnoinvd) != DecoderOptions.None || decoder.state.zs.mandatoryPrefix != MandatoryPrefixByte.PF3)
			{
				instruction.InternalSetCodeNoCheck(Code.Wbinvd);
				return;
			}
			decoder.ClearMandatoryPrefixF3(ref instruction);
			instruction.InternalSetCodeNoCheck(Code.Wbnoinvd);
		}
	}
}
