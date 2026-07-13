using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002B4 RID: 692
	internal sealed class UserStringHeapBuffer : StringHeapBuffer
	{
		// Token: 0x060011AB RID: 4523 RVA: 0x00038070 File Offset: 0x00036270
		public override uint GetStringIndex(string @string)
		{
			uint position;
			if (this.strings.TryGetValue(@string, out position))
			{
				return position;
			}
			position = (uint)this.position;
			this.WriteString(@string);
			this.strings.Add(@string, position);
			return position;
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x000380AC File Offset: 0x000362AC
		protected override void WriteString(string @string)
		{
			base.WriteCompressedUInt32((uint)(@string.Length * 2 + 1));
			byte b = 0;
			foreach (char c in @string)
			{
				base.WriteUInt16((ushort)c);
				if (b != 1 && (c < ' ' || c > '~') && (c > '~' || (c >= '\u0001' && c <= '\b') || (c >= '\u000e' && c <= '\u001f') || c == '\'' || c == '-'))
				{
					b = 1;
				}
			}
			base.WriteByte(b);
		}
	}
}
