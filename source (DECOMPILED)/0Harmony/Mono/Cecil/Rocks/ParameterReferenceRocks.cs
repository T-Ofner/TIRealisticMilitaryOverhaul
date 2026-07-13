using System;

namespace Mono.Cecil.Rocks
{
	// Token: 0x0200043B RID: 1083
	internal static class ParameterReferenceRocks
	{
		// Token: 0x0600170B RID: 5899 RVA: 0x000497FB File Offset: 0x000479FB
		public static int GetSequence(this ParameterReference self)
		{
			return self.Index + 1;
		}
	}
}
