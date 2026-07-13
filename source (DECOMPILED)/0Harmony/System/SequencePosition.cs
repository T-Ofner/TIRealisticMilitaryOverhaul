using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200044B RID: 1099
	[NullableContext(2)]
	[Nullable(0)]
	internal readonly struct SequencePosition : IEquatable<SequencePosition>
	{
		// Token: 0x06001732 RID: 5938 RVA: 0x00049E54 File Offset: 0x00048054
		public SequencePosition(object @object, int integer)
		{
			this._object = @object;
			this._integer = integer;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00049E64 File Offset: 0x00048064
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object GetObject()
		{
			return this._object;
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x00049E6C File Offset: 0x0004806C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int GetInteger()
		{
			return this._integer;
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x00049E74 File Offset: 0x00048074
		public bool Equals(SequencePosition other)
		{
			return this._integer == other._integer && object.Equals(this._object, other._object);
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x00049E98 File Offset: 0x00048098
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			if (obj is SequencePosition)
			{
				SequencePosition sequencePosition = (SequencePosition)obj;
				return this.Equals(sequencePosition);
			}
			return false;
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x00049EBD File Offset: 0x000480BD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return HashCode.Combine<object, int>(this._object, this._integer);
		}

		// Token: 0x04000FEC RID: 4076
		private readonly object _object;

		// Token: 0x04000FED RID: 4077
		private readonly int _integer;
	}
}
