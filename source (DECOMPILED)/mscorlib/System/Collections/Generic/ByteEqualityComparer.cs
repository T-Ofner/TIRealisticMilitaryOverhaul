using System;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x02000A47 RID: 2631
	[Serializable]
	internal class ByteEqualityComparer : EqualityComparer<byte>
	{
		// Token: 0x060060BB RID: 24763 RVA: 0x0013EA6A File Offset: 0x0013CC6A
		public override bool Equals(byte x, byte y)
		{
			return x == y;
		}

		// Token: 0x060060BC RID: 24764 RVA: 0x0013EA70 File Offset: 0x0013CC70
		public override int GetHashCode(byte b)
		{
			return b.GetHashCode();
		}

		// Token: 0x060060BD RID: 24765 RVA: 0x0013EA7C File Offset: 0x0013CC7C
		[SecuritySafeCritical]
		internal unsafe override int IndexOf(byte[] array, byte value, int startIndex, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("Count must be positive and count must refer to a location within the string/array/collection."));
			}
			if (count > array.Length - startIndex)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (count == 0)
			{
				return -1;
			}
			byte* ptr;
			if (array == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			return Buffer.IndexOfByte(ptr, value, startIndex, count);
		}

		// Token: 0x060060BE RID: 24766 RVA: 0x0013EB0C File Offset: 0x0013CD0C
		internal override int LastIndexOf(byte[] array, byte value, int startIndex, int count)
		{
			int num = startIndex - count + 1;
			for (int i = startIndex; i >= num; i--)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060060BF RID: 24767 RVA: 0x0013EB35 File Offset: 0x0013CD35
		public override bool Equals(object obj)
		{
			return obj is ByteEqualityComparer;
		}

		// Token: 0x060060C0 RID: 24768 RVA: 0x0013E26A File Offset: 0x0013C46A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
