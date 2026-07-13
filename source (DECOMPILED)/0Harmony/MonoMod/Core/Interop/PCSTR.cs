using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Core.Interop
{
	// Token: 0x020005C5 RID: 1477
	[DebuggerDisplay("{DebuggerDisplay}")]
	internal readonly struct PCSTR : IEquatable<PCSTR>
	{
		// Token: 0x06001EE4 RID: 7908 RVA: 0x000637DF File Offset: 0x000619DF
		internal unsafe PCSTR(byte* value)
		{
			this.Value = value;
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000637E8 File Offset: 0x000619E8
		public unsafe static implicit operator byte*(PCSTR value)
		{
			return value.Value;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000637F0 File Offset: 0x000619F0
		public unsafe static explicit operator PCSTR(byte* value)
		{
			return new PCSTR(value);
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000637F8 File Offset: 0x000619F8
		public bool Equals(PCSTR other)
		{
			return this.Value == other.Value;
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x00063808 File Offset: 0x00061A08
		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			if (obj is PCSTR)
			{
				PCSTR pcstr = (PCSTR)obj;
				return this.Equals(pcstr);
			}
			return false;
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x0006382D File Offset: 0x00061A2D
		public override int GetHashCode()
		{
			return this.Value;
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x00063838 File Offset: 0x00061A38
		internal unsafe int Length
		{
			get
			{
				byte* ptr = this.Value;
				if (ptr == null)
				{
					return 0;
				}
				while (*ptr != 0)
				{
					ptr++;
				}
				checked
				{
					return (int)(unchecked((long)(ptr - this.Value)));
				}
			}
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x00063867 File Offset: 0x00061A67
		[NullableContext(2)]
		public unsafe override string ToString()
		{
			if (this.Value != null)
			{
				return new string((sbyte*)this.Value, 0, this.Length, Encoding.UTF8);
			}
			return null;
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001EEC RID: 7916 RVA: 0x0006388C File Offset: 0x00061A8C
		[Nullable(2)]
		private string DebuggerDisplay
		{
			[NullableContext(2)]
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x0006389C File Offset: 0x00061A9C
		internal unsafe global::System.ReadOnlySpan<byte> AsSpan()
		{
			if (this.Value != null)
			{
				return new global::System.ReadOnlySpan<byte>((void*)this.Value, this.Length);
			}
			return default(global::System.ReadOnlySpan<byte>);
		}

		// Token: 0x040014CF RID: 5327
		internal unsafe readonly byte* Value;
	}
}
