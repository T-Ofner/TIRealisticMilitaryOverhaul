using System;

namespace UnityEngine
{
	// Token: 0x02000193 RID: 403
	public static class HashUnsafeUtilities
	{
		// Token: 0x06001193 RID: 4499 RVA: 0x00017F9F File Offset: 0x0001619F
		public unsafe static void ComputeHash128(void* data, ulong dataSize, ulong* hash1, ulong* hash2)
		{
			SpookyHash.Hash(data, dataSize, hash1, hash2);
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x00017FAC File Offset: 0x000161AC
		public unsafe static void ComputeHash128(void* data, ulong dataSize, Hash128* hash)
		{
			ulong u64_ = hash->u64_0;
			ulong u64_2 = hash->u64_1;
			HashUnsafeUtilities.ComputeHash128(data, dataSize, &u64_, &u64_2);
			*hash = new Hash128(u64_, u64_2);
		}
	}
}
