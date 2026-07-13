using System;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200095E RID: 2398
	public class ComponentMap : IEquatable<ComponentMap>, ICloneable
	{
		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06005B3C RID: 23356 RVA: 0x002B406F File Offset: 0x002B226F
		public static ComponentMap single
		{
			get
			{
				return new ComponentMap(1, 1, 1UL);
			}
		}

		// Token: 0x06005B3D RID: 23357 RVA: 0x002B407A File Offset: 0x002B227A
		private static ulong ToUInt64(string map)
		{
			map = map.Replace(" ", string.Empty).Replace("_", string.Empty);
			return Convert.ToUInt64(map, 2);
		}

		// Token: 0x06005B3E RID: 23358 RVA: 0x002B40A4 File Offset: 0x002B22A4
		public ComponentMap(int height, int width, ulong map)
		{
			this.height = height;
			this.width = width;
			this.map = map;
			this.size = Utilities.CountBits(map);
		}

		// Token: 0x06005B3F RID: 23359 RVA: 0x002B40CD File Offset: 0x002B22CD
		public ComponentMap(int height, int width, string map)
			: this(height, width, ComponentMap.ToUInt64(map))
		{
		}

		// Token: 0x06005B40 RID: 23360 RVA: 0x002B40DD File Offset: 0x002B22DD
		public ComponentMap(ComponentMap other)
		{
			this.height = other.height;
			this.width = other.width;
			this.size = other.size;
			this.map = other.map;
		}

		// Token: 0x06005B41 RID: 23361 RVA: 0x002B4118 File Offset: 0x002B2318
		public bool CanAttach(ComponentMap item)
		{
			return !Error.IsNull<ComponentMap>(item) && item.height <= this.height && item.width <= this.width && item.size <= this.size && (item.size == 1 || this.FindMatch(item));
		}

		// Token: 0x06005B42 RID: 23362 RVA: 0x002B416D File Offset: 0x002B236D
		public bool CanAttach(ComponentMap item, int heightOffset, int widthOffset)
		{
			return !Error.IsNull<ComponentMap>(item) && this.CheckAttach(item, heightOffset, widthOffset);
		}

		// Token: 0x06005B43 RID: 23363 RVA: 0x002B4182 File Offset: 0x002B2382
		public bool Attach(ComponentMap item, int heightOffset, int widthOffset)
		{
			if (this.CanAttach(item, heightOffset, widthOffset))
			{
				this.map ^= item.BuildMask(this.width, heightOffset, widthOffset);
				this.size -= item.size;
				return true;
			}
			return false;
		}

		// Token: 0x06005B44 RID: 23364 RVA: 0x002B41C0 File Offset: 0x002B23C0
		public bool Detach(ComponentMap item, int heightOffset, int widthOffset)
		{
			if (this.CheckDetach(item, heightOffset, widthOffset))
			{
				this.map |= item.BuildMask(this.width, heightOffset, widthOffset);
				this.size += item.size;
				return true;
			}
			return false;
		}

		// Token: 0x06005B45 RID: 23365 RVA: 0x002B41FE File Offset: 0x002B23FE
		public override string ToString()
		{
			return string.Format("({0},{1}) : {2}", this.height, this.width, this.map);
		}

		// Token: 0x06005B46 RID: 23366 RVA: 0x002B422B File Offset: 0x002B242B
		public object Clone()
		{
			return new ComponentMap(this);
		}

		// Token: 0x06005B47 RID: 23367 RVA: 0x002B4233 File Offset: 0x002B2433
		public bool Equals(ComponentMap other)
		{
			return other.map == this.map && other.height == this.height && other.width == this.width;
		}

		// Token: 0x06005B48 RID: 23368 RVA: 0x002B4264 File Offset: 0x002B2464
		private ulong BuildMask(int width, int heightOffset, int widthOffset)
		{
			ulong num = 0UL;
			for (int i = 0; i < this.height; i++)
			{
				num |= this.Row(i) << (i + heightOffset) * width + widthOffset;
			}
			return num;
		}

		// Token: 0x06005B49 RID: 23369 RVA: 0x002B429C File Offset: 0x002B249C
		private bool FindMatch(ComponentMap item)
		{
			for (int i = 0; i <= this.height - item.height; i++)
			{
				for (int j = 0; j <= this.width - item.width; j++)
				{
					if (this.CheckAttach(item, i, j))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06005B4A RID: 23370 RVA: 0x002B42E8 File Offset: 0x002B24E8
		private bool CheckDetach(ComponentMap item, int heightOffset, int widthOffset)
		{
			ulong num = item.BuildMask(this.width, heightOffset, widthOffset);
			return (this.map & num) == 0UL;
		}

		// Token: 0x06005B4B RID: 23371 RVA: 0x002B4310 File Offset: 0x002B2510
		private bool CheckAttach(ComponentMap item, int heightOffset, int widthOffset)
		{
			ulong num = item.BuildMask(this.width, heightOffset, widthOffset);
			return (this.map & num) == num;
		}

		// Token: 0x06005B4C RID: 23372 RVA: 0x002B4338 File Offset: 0x002B2538
		private ulong Row(int i)
		{
			ulong num = (ulong)((ulong)((long)((1 << this.width) - 1)) << i * this.width);
			return (this.map & num) >> i * this.width;
		}

		// Token: 0x04004107 RID: 16647
		private ulong map;

		// Token: 0x04004108 RID: 16648
		private int height;

		// Token: 0x04004109 RID: 16649
		private int width;

		// Token: 0x0400410A RID: 16650
		private int size;
	}
}
