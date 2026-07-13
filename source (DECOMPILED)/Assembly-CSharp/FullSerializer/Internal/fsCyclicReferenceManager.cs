using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace FullSerializer.Internal
{
	// Token: 0x02000479 RID: 1145
	public class fsCyclicReferenceManager
	{
		// Token: 0x0600186C RID: 6252 RVA: 0x0007EB71 File Offset: 0x0007CD71
		public void Enter()
		{
			this._depth++;
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0007EB84 File Offset: 0x0007CD84
		public bool Exit()
		{
			this._depth--;
			if (this._depth == 0)
			{
				this._objectIds = new Dictionary<object, int>(fsCyclicReferenceManager.ObjectReferenceEqualityComparator.Instance);
				this._nextId = 0;
				this._marked = new Dictionary<int, object>();
			}
			if (this._depth < 0)
			{
				this._depth = 0;
				throw new InvalidOperationException("Internal Error - Mismatched Enter/Exit. Please report a bug at https://github.com/jacobdufault/fullserializer/issues with the serialization data.");
			}
			return this._depth == 0;
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0007EBED File Offset: 0x0007CDED
		public object GetReferenceObject(int id)
		{
			if (!this._marked.ContainsKey(id))
			{
				throw new InvalidOperationException("Internal Deserialization Error - Object definition has not been encountered for object with id=" + id.ToString() + "; have you reordered or modified the serialized data? If this is an issue with an unmodified Full Serializer implementation and unmodified serialization data, please report an issue with an included test case.");
			}
			return this._marked[id];
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0007EC25 File Offset: 0x0007CE25
		public void AddReferenceWithId(int id, object reference)
		{
			this._marked[id] = reference;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0007EC34 File Offset: 0x0007CE34
		public int GetReferenceId(object item)
		{
			int num;
			if (!this._objectIds.TryGetValue(item, out num))
			{
				int nextId = this._nextId;
				this._nextId = nextId + 1;
				num = nextId;
				this._objectIds[item] = num;
			}
			return num;
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0007EC71 File Offset: 0x0007CE71
		public bool IsReference(object item)
		{
			return this._marked.ContainsKey(this.GetReferenceId(item));
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0007EC88 File Offset: 0x0007CE88
		public void MarkSerialized(object item)
		{
			int referenceId = this.GetReferenceId(item);
			if (this._marked.ContainsKey(referenceId))
			{
				throw new InvalidOperationException("Internal Error - " + ((item != null) ? item.ToString() : null) + " has already been marked as serialized");
			}
			this._marked[referenceId] = item;
		}

		// Token: 0x040015A3 RID: 5539
		private Dictionary<object, int> _objectIds = new Dictionary<object, int>(fsCyclicReferenceManager.ObjectReferenceEqualityComparator.Instance);

		// Token: 0x040015A4 RID: 5540
		private int _nextId;

		// Token: 0x040015A5 RID: 5541
		private Dictionary<int, object> _marked = new Dictionary<int, object>();

		// Token: 0x040015A6 RID: 5542
		private int _depth;

		// Token: 0x02000C4A RID: 3146
		private class ObjectReferenceEqualityComparator : IEqualityComparer<object>
		{
			// Token: 0x06006BD5 RID: 27605 RVA: 0x002FAE19 File Offset: 0x002F9019
			bool IEqualityComparer<object>.Equals(object x, object y)
			{
				return x == y;
			}

			// Token: 0x06006BD6 RID: 27606 RVA: 0x002FAE1F File Offset: 0x002F901F
			int IEqualityComparer<object>.GetHashCode(object obj)
			{
				return RuntimeHelpers.GetHashCode(obj);
			}

			// Token: 0x04004D6B RID: 19819
			public static readonly IEqualityComparer<object> Instance = new fsCyclicReferenceManager.ObjectReferenceEqualityComparator();
		}
	}
}
