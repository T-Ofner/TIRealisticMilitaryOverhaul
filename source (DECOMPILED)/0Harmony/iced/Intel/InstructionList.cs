using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000620 RID: 1568
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(InstructionListDebugView))]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class InstructionList : IList<Instruction>, ICollection<Instruction>, IEnumerable<Instruction>, IEnumerable, IReadOnlyList<Instruction>, IReadOnlyCollection<Instruction>, IList, ICollection
	{
		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x0006D597 File Offset: 0x0006B797
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x0006D597 File Offset: 0x0006B797
		int ICollection<Instruction>.Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x0006D597 File Offset: 0x0006B797
		int ICollection.Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x0006D597 File Offset: 0x0006B797
		int IReadOnlyCollection<Instruction>.Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x0006D59F File Offset: 0x0006B79F
		public int Capacity
		{
			get
			{
				return this.elements.Length;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x0001908C File Offset: 0x0001728C
		bool ICollection<Instruction>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x0001908C File Offset: 0x0001728C
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x0001908C File Offset: 0x0001728C
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x0001908C File Offset: 0x0001728C
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x000190F4 File Offset: 0x000172F4
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170007AF RID: 1967
		public ref Instruction this[int index]
		{
			get
			{
				return ref this.elements[index];
			}
		}

		// Token: 0x170007B0 RID: 1968
		Instruction IList<Instruction>.this[int index]
		{
			get
			{
				return this.elements[index];
			}
			set
			{
				this.elements[index] = value;
			}
		}

		// Token: 0x170007B1 RID: 1969
		Instruction IReadOnlyList<Instruction>.this[int index]
		{
			get
			{
				return this.elements[index];
			}
		}

		// Token: 0x170007B2 RID: 1970
		[Nullable(2)]
		object IList.this[int index]
		{
			get
			{
				return this.elements[index];
			}
			set
			{
				if (value == null)
				{
					ThrowHelper.ThrowArgumentNullException_value();
				}
				if (!(value is Instruction))
				{
					ThrowHelper.ThrowArgumentException();
				}
				this.elements[index] = (Instruction)value;
			}
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x0006D610 File Offset: 0x0006B810
		public InstructionList()
		{
			this.elements = Array2.Empty<Instruction>();
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x0006D623 File Offset: 0x0006B823
		public InstructionList(int capacity)
		{
			if (capacity < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_capacity();
			}
			this.elements = ((capacity == 0) ? Array2.Empty<Instruction>() : new Instruction[capacity]);
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x0006D64C File Offset: 0x0006B84C
		public InstructionList(InstructionList list)
		{
			if (list == null)
			{
				ThrowHelper.ThrowArgumentNullException_list();
			}
			int num = list.count;
			if (num == 0)
			{
				this.elements = Array2.Empty<Instruction>();
				return;
			}
			Instruction[] array = new Instruction[num];
			this.elements = array;
			this.count = num;
			Array.Copy(list.elements, 0, array, 0, num);
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0006D6A4 File Offset: 0x0006B8A4
		public InstructionList(IEnumerable<Instruction> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException_collection();
			}
			ICollection<Instruction> collection2 = collection as ICollection<Instruction>;
			if (collection2 == null)
			{
				this.elements = Array2.Empty<Instruction>();
				foreach (Instruction instruction in collection)
				{
					this.Add(in instruction);
				}
				return;
			}
			int num = collection2.Count;
			if (num == 0)
			{
				this.elements = Array2.Empty<Instruction>();
				return;
			}
			Instruction[] array = new Instruction[num];
			this.elements = array;
			collection2.CopyTo(array, 0);
			this.count = num;
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x0006D748 File Offset: 0x0006B948
		private void SetMinCapacity(int minCapacity)
		{
			Instruction[] array = this.elements;
			uint num = (uint)array.Length;
			if (minCapacity <= (int)num)
			{
				return;
			}
			uint num2 = num * 2U;
			if (num2 < 4U)
			{
				num2 = 4U;
			}
			if (num2 < (uint)minCapacity)
			{
				num2 = (uint)minCapacity;
			}
			if (num2 > 2146435071U)
			{
				num2 = 2146435071U;
			}
			Instruction[] array2 = new Instruction[num2];
			Array.Copy(array, 0, array2, 0, this.count);
			this.elements = array2;
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x0006D7A0 File Offset: 0x0006B9A0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref Instruction AllocUninitializedElement()
		{
			int num = this.count;
			Instruction[] array = this.elements;
			if (num == array.Length)
			{
				this.SetMinCapacity(num + 1);
				array = this.elements;
			}
			this.count = num + 1;
			return ref array[num];
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x0006D7E4 File Offset: 0x0006B9E4
		private void MakeRoom(int index, int extraLength)
		{
			this.SetMinCapacity(this.count + extraLength);
			int num = this.count - index;
			if (num != 0)
			{
				Instruction[] array = this.elements;
				Array.Copy(array, index, array, index + extraLength, num);
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x0006D820 File Offset: 0x0006BA20
		public void Insert(int index, in Instruction instruction)
		{
			int num = this.count;
			if (index > num)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			this.MakeRoom(index, 1);
			this.elements[index] = instruction;
			this.count = num + 1;
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x0006D860 File Offset: 0x0006BA60
		void IList<Instruction>.Insert(int index, Instruction instruction)
		{
			this.Insert(index, in instruction);
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x0006D86C File Offset: 0x0006BA6C
		void IList.Insert(int index, object value)
		{
			if (value == null)
			{
				ThrowHelper.ThrowArgumentNullException_value();
			}
			if (!(value is Instruction))
			{
				ThrowHelper.ThrowArgumentException();
			}
			Instruction instruction = (Instruction)value;
			this.Insert(index, in instruction);
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x0006D8A0 File Offset: 0x0006BAA0
		public void RemoveAt(int index)
		{
			int num = this.count;
			if (index >= num)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			num--;
			this.count = num;
			int num2 = num - index;
			if (num2 != 0)
			{
				Instruction[] array = this.elements;
				Array.Copy(array, index + 1, array, index, num2);
			}
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x0006D8E2 File Offset: 0x0006BAE2
		void IList<Instruction>.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x0006D8E2 File Offset: 0x0006BAE2
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x0006D8EB File Offset: 0x0006BAEB
		public void AddRange(IEnumerable<Instruction> collection)
		{
			this.InsertRange(this.count, collection);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x0006D8FC File Offset: 0x0006BAFC
		public void InsertRange(int index, IEnumerable<Instruction> collection)
		{
			if (index > this.count)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException_collection();
			}
			InstructionList instructionList = collection as InstructionList;
			if (instructionList != null)
			{
				int num = instructionList.count;
				if (num != 0)
				{
					this.MakeRoom(index, num);
					this.count += num;
					Array.Copy(instructionList.elements, 0, this.elements, index, num);
					return;
				}
			}
			else
			{
				IList<Instruction> list = collection as IList<Instruction>;
				if (list != null)
				{
					int num2 = list.Count;
					if (num2 != 0)
					{
						this.MakeRoom(index, num2);
						this.count += num2;
						Instruction[] array = this.elements;
						for (int i = 0; i < num2; i++)
						{
							array[index + i] = list[i];
						}
						return;
					}
				}
				else
				{
					IReadOnlyList<Instruction> readOnlyList = collection as IReadOnlyList<Instruction>;
					if (readOnlyList != null)
					{
						int num3 = readOnlyList.Count;
						if (num3 != 0)
						{
							this.MakeRoom(index, num3);
							this.count += num3;
							Instruction[] array2 = this.elements;
							for (int j = 0; j < num3; j++)
							{
								array2[index + j] = readOnlyList[j];
							}
							return;
						}
					}
					else
					{
						foreach (Instruction instruction in collection)
						{
							this.Insert(index++, in instruction);
						}
					}
				}
			}
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x0006DA64 File Offset: 0x0006BC64
		public void RemoveRange(int index, int count)
		{
			if (index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			if (count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			if (index + count > this.count)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			int num = this.count;
			num -= count;
			this.count = num;
			int num2 = num - index;
			if (num2 != 0)
			{
				Instruction[] array = this.elements;
				Array.Copy(array, index + count, array, index, num2);
			}
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x0006DAC0 File Offset: 0x0006BCC0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Add(in Instruction instruction)
		{
			int num = this.count;
			Instruction[] array = this.elements;
			if (num == array.Length)
			{
				this.SetMinCapacity(num + 1);
				array = this.elements;
			}
			array[num] = instruction;
			this.count = num + 1;
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0006DB07 File Offset: 0x0006BD07
		void ICollection<Instruction>.Add(Instruction instruction)
		{
			this.Add(in instruction);
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x0006DB14 File Offset: 0x0006BD14
		int IList.Add(object value)
		{
			if (value == null)
			{
				ThrowHelper.ThrowArgumentNullException_value();
			}
			if (!(value is Instruction))
			{
				ThrowHelper.ThrowArgumentException();
			}
			Instruction instruction = (Instruction)value;
			this.Add(in instruction);
			return this.count - 1;
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x0006DB4D File Offset: 0x0006BD4D
		public void Clear()
		{
			this.count = 0;
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x0006DB56 File Offset: 0x0006BD56
		void ICollection<Instruction>.Clear()
		{
			this.Clear();
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x0006DB56 File Offset: 0x0006BD56
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x0006DB5E File Offset: 0x0006BD5E
		public bool Contains(in Instruction instruction)
		{
			return this.IndexOf(in instruction) >= 0;
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x0006DB6D File Offset: 0x0006BD6D
		bool ICollection<Instruction>.Contains(Instruction instruction)
		{
			return this.Contains(in instruction);
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x0006DB78 File Offset: 0x0006BD78
		bool IList.Contains(object value)
		{
			if (value is Instruction)
			{
				Instruction instruction = (Instruction)value;
				return this.Contains(in instruction);
			}
			return false;
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x0006DBA0 File Offset: 0x0006BDA0
		public int IndexOf(in Instruction instruction)
		{
			Instruction[] array = this.elements;
			int num = this.count;
			for (int i = 0; i < num; i++)
			{
				if ((in array[i]) == (in instruction))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x0006DBD9 File Offset: 0x0006BDD9
		int IList<Instruction>.IndexOf(Instruction instruction)
		{
			return this.IndexOf(in instruction);
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x0006DBE4 File Offset: 0x0006BDE4
		int IList.IndexOf(object value)
		{
			if (value is Instruction)
			{
				Instruction instruction = (Instruction)value;
				return this.IndexOf(in instruction);
			}
			return -1;
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x0006DC0C File Offset: 0x0006BE0C
		public int IndexOf(in Instruction instruction, int index)
		{
			int num = this.count;
			if (index > num)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction[] array = this.elements;
			for (int i = index; i < num; i++)
			{
				if ((in array[i]) == (in instruction))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x0006DC50 File Offset: 0x0006BE50
		public int IndexOf(in Instruction instruction, int index, int count)
		{
			if (index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			if (count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			int num = index + count;
			if (num > this.count)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			Instruction[] array = this.elements;
			for (int i = index; i < num; i++)
			{
				if ((in array[i]) == (in instruction))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x0006DCA8 File Offset: 0x0006BEA8
		public int LastIndexOf(in Instruction instruction)
		{
			for (int i = this.count - 1; i >= 0; i--)
			{
				if ((in this.elements[i]) == (in instruction))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x0006DCE0 File Offset: 0x0006BEE0
		public int LastIndexOf(in Instruction instruction, int index)
		{
			int num = this.count;
			if (index > num)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction[] array = this.elements;
			for (int i = num - 1; i >= index; i--)
			{
				if ((in array[i]) == (in instruction))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x0006DD24 File Offset: 0x0006BF24
		public int LastIndexOf(in Instruction instruction, int index, int count)
		{
			if (index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			if (count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			int num = index + count;
			if (num > this.count)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			Instruction[] array = this.elements;
			for (int i = num - 1; i >= index; i--)
			{
				if ((in array[i]) == (in instruction))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x0006DD7C File Offset: 0x0006BF7C
		public bool Remove(in Instruction instruction)
		{
			int num = this.IndexOf(in instruction);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
			return num >= 0;
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x0006DDA3 File Offset: 0x0006BFA3
		bool ICollection<Instruction>.Remove(Instruction instruction)
		{
			return this.Remove(in instruction);
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x0006DDB0 File Offset: 0x0006BFB0
		void IList.Remove(object value)
		{
			if (value is Instruction)
			{
				Instruction instruction = (Instruction)value;
				this.Remove(in instruction);
			}
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x0006DDD5 File Offset: 0x0006BFD5
		public void CopyTo(Instruction[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x0006DDDF File Offset: 0x0006BFDF
		public void CopyTo(Instruction[] array, int arrayIndex)
		{
			Array.Copy(this.elements, 0, array, arrayIndex, this.count);
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x0006DDF5 File Offset: 0x0006BFF5
		void ICollection<Instruction>.CopyTo(Instruction[] array, int arrayIndex)
		{
			this.CopyTo(array, arrayIndex);
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x0006DE00 File Offset: 0x0006C000
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException_array();
				return;
			}
			Instruction[] array2 = array as Instruction[];
			if (array2 != null)
			{
				this.CopyTo(array2, index);
				return;
			}
			ThrowHelper.ThrowArgumentException();
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x0006DE2E File Offset: 0x0006C02E
		public void CopyTo(int index, Instruction[] array, int arrayIndex, int count)
		{
			Array.Copy(this.elements, index, array, arrayIndex, count);
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x0006DE40 File Offset: 0x0006C040
		public InstructionList GetRange(int index, int count)
		{
			if (index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			if (count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			if (index + count > this.count)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			InstructionList instructionList = new InstructionList(count);
			Array.Copy(this.elements, index, instructionList.elements, 0, count);
			instructionList.count = count;
			return instructionList;
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x0006DE92 File Offset: 0x0006C092
		public InstructionList.Enumerator GetEnumerator()
		{
			return new InstructionList.Enumerator(this);
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x0006DE9A File Offset: 0x0006C09A
		IEnumerator<Instruction> IEnumerable<Instruction>.GetEnumerator()
		{
			return new InstructionList.Enumerator(this);
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x0006DE9A File Offset: 0x0006C09A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new InstructionList.Enumerator(this);
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x0006DEA7 File Offset: 0x0006C0A7
		public ReadOnlyCollection<Instruction> AsReadOnly()
		{
			return new ReadOnlyCollection<Instruction>(this);
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x0006DEB0 File Offset: 0x0006C0B0
		public Instruction[] ToArray()
		{
			int num = this.count;
			if (num == 0)
			{
				return Array2.Empty<Instruction>();
			}
			Instruction[] array = new Instruction[num];
			Array.Copy(this.elements, 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x04002A1D RID: 10781
		private Instruction[] elements;

		// Token: 0x04002A1E RID: 10782
		private int count;

		// Token: 0x02000621 RID: 1569
		[NullableContext(0)]
		public struct Enumerator : IEnumerator<Instruction>, IDisposable, IEnumerator
		{
			// Token: 0x170007B3 RID: 1971
			// (get) Token: 0x060021D5 RID: 8661 RVA: 0x0006DEE6 File Offset: 0x0006C0E6
			public ref Instruction Current
			{
				get
				{
					return ref this.list.elements[this.index];
				}
			}

			// Token: 0x170007B4 RID: 1972
			// (get) Token: 0x060021D6 RID: 8662 RVA: 0x0006DEFE File Offset: 0x0006C0FE
			Instruction IEnumerator<Instruction>.Current
			{
				get
				{
					return this.list.elements[this.index];
				}
			}

			// Token: 0x170007B5 RID: 1973
			// (get) Token: 0x060021D7 RID: 8663 RVA: 0x0006DF16 File Offset: 0x0006C116
			[Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return this.list.elements[this.index];
				}
			}

			// Token: 0x060021D8 RID: 8664 RVA: 0x0006DF33 File Offset: 0x0006C133
			[NullableContext(1)]
			internal Enumerator(InstructionList list)
			{
				this.list = list;
				this.index = -1;
			}

			// Token: 0x060021D9 RID: 8665 RVA: 0x0006DF43 File Offset: 0x0006C143
			public bool MoveNext()
			{
				this.index++;
				return this.index < this.list.count;
			}

			// Token: 0x060021DA RID: 8666 RVA: 0x00003BBE File Offset: 0x00001DBE
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060021DB RID: 8667 RVA: 0x000193CD File Offset: 0x000175CD
			public void Dispose()
			{
			}

			// Token: 0x04002A1F RID: 10783
			private readonly InstructionList list;

			// Token: 0x04002A20 RID: 10784
			private int index;
		}
	}
}
