using System;
using System.Diagnostics.CodeAnalysis;

namespace Iced.Intel
{
	// Token: 0x02000635 RID: 1589
	internal static class ThrowHelper
	{
		// Token: 0x0600221D RID: 8733 RVA: 0x0006E749 File Offset: 0x0006C949
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentException()
		{
			throw new ArgumentException();
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x00019722 File Offset: 0x00017922
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowInvalidOperationException()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x0006E750 File Offset: 0x0006C950
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_codeWriter()
		{
			throw new ArgumentNullException("codeWriter");
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x0006E75C File Offset: 0x0006C95C
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_data()
		{
			throw new ArgumentNullException("data");
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x0006E768 File Offset: 0x0006C968
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_writer()
		{
			throw new ArgumentNullException("writer");
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x0006E774 File Offset: 0x0006C974
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_options()
		{
			throw new ArgumentNullException("options");
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0006E780 File Offset: 0x0006C980
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_value()
		{
			throw new ArgumentNullException("value");
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0006E78C File Offset: 0x0006C98C
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_list()
		{
			throw new ArgumentNullException("list");
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x0006E798 File Offset: 0x0006C998
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_collection()
		{
			throw new ArgumentNullException("collection");
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x0006E7A4 File Offset: 0x0006C9A4
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_array()
		{
			throw new ArgumentNullException("array");
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x0006E7B0 File Offset: 0x0006C9B0
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_sb()
		{
			throw new ArgumentNullException("sb");
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x0006E7BC File Offset: 0x0006C9BC
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentNullException_output()
		{
			throw new ArgumentNullException("output");
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x0006E7C8 File Offset: 0x0006C9C8
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_value()
		{
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x0006E7D4 File Offset: 0x0006C9D4
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_index()
		{
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x0006E7E0 File Offset: 0x0006C9E0
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_count()
		{
			throw new ArgumentOutOfRangeException("count");
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x0006E7EC File Offset: 0x0006C9EC
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_length()
		{
			throw new ArgumentOutOfRangeException("length");
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x0006E7F8 File Offset: 0x0006C9F8
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_operand()
		{
			throw new ArgumentOutOfRangeException("operand");
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x0006E804 File Offset: 0x0006CA04
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_instructionOperand()
		{
			throw new ArgumentOutOfRangeException("instructionOperand");
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x0006E810 File Offset: 0x0006CA10
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_capacity()
		{
			throw new ArgumentOutOfRangeException("capacity");
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x0006E81C File Offset: 0x0006CA1C
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_memorySize()
		{
			throw new ArgumentOutOfRangeException("memorySize");
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x0006E828 File Offset: 0x0006CA28
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_size()
		{
			throw new ArgumentOutOfRangeException("size");
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x0006E834 File Offset: 0x0006CA34
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_elementSize()
		{
			throw new ArgumentOutOfRangeException("elementSize");
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x0006E840 File Offset: 0x0006CA40
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_register()
		{
			throw new ArgumentOutOfRangeException("register");
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x0006E84C File Offset: 0x0006CA4C
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_code()
		{
			throw new ArgumentOutOfRangeException("code");
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x0006E858 File Offset: 0x0006CA58
		[<4fe1c23c-62e9-4d46-86e6-3981b46c9304>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_data()
		{
			throw new ArgumentOutOfRangeException("data");
		}
	}
}
