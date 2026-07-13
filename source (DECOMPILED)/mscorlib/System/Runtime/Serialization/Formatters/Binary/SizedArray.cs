using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200073F RID: 1855
	[Serializable]
	internal sealed class SizedArray : ICloneable
	{
		// Token: 0x06004D0A RID: 19722 RVA: 0x00116592 File Offset: 0x00114792
		internal SizedArray()
		{
			this.objects = new object[16];
			this.negObjects = new object[4];
		}

		// Token: 0x06004D0B RID: 19723 RVA: 0x001165B3 File Offset: 0x001147B3
		internal SizedArray(int length)
		{
			this.objects = new object[length];
			this.negObjects = new object[length];
		}

		// Token: 0x06004D0C RID: 19724 RVA: 0x001165D4 File Offset: 0x001147D4
		private SizedArray(SizedArray sizedArray)
		{
			this.objects = new object[sizedArray.objects.Length];
			sizedArray.objects.CopyTo(this.objects, 0);
			this.negObjects = new object[sizedArray.negObjects.Length];
			sizedArray.negObjects.CopyTo(this.negObjects, 0);
		}

		// Token: 0x06004D0D RID: 19725 RVA: 0x00116631 File Offset: 0x00114831
		public object Clone()
		{
			return new SizedArray(this);
		}

		// Token: 0x17000CD8 RID: 3288
		internal object this[int index]
		{
			get
			{
				if (index < 0)
				{
					if (-index > this.negObjects.Length - 1)
					{
						return null;
					}
					return this.negObjects[-index];
				}
				else
				{
					if (index > this.objects.Length - 1)
					{
						return null;
					}
					return this.objects[index];
				}
			}
			set
			{
				if (index < 0)
				{
					if (-index > this.negObjects.Length - 1)
					{
						this.IncreaseCapacity(index);
					}
					this.negObjects[-index] = value;
					return;
				}
				if (index > this.objects.Length - 1)
				{
					this.IncreaseCapacity(index);
				}
				object obj = this.objects[index];
				this.objects[index] = value;
			}
		}

		// Token: 0x06004D10 RID: 19728 RVA: 0x001166C8 File Offset: 0x001148C8
		internal void IncreaseCapacity(int index)
		{
			try
			{
				if (index < 0)
				{
					object[] array = new object[Math.Max(this.negObjects.Length * 2, -index + 1)];
					Array.Copy(this.negObjects, 0, array, 0, this.negObjects.Length);
					this.negObjects = array;
				}
				else
				{
					object[] array2 = new object[Math.Max(this.objects.Length * 2, index + 1)];
					Array.Copy(this.objects, 0, array2, 0, this.objects.Length);
					this.objects = array2;
				}
			}
			catch (Exception)
			{
				throw new SerializationException(Environment.GetResourceString("Invalid BinaryFormatter stream."));
			}
		}

		// Token: 0x04002960 RID: 10592
		internal object[] objects;

		// Token: 0x04002961 RID: 10593
		internal object[] negObjects;
	}
}
