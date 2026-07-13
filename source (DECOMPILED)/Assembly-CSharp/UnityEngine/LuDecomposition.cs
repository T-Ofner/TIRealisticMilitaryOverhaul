using System;

namespace UnityEngine
{
	// Token: 0x020004E7 RID: 1255
	public class LuDecomposition
	{
		// Token: 0x06001E03 RID: 7683 RVA: 0x0009D5E4 File Offset: 0x0009B7E4
		public LuDecomposition(Matrix value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.LU = value.Clone();
			double[][] array = this.LU.Array;
			int rows = value.Rows;
			int columns = value.Columns;
			this.pivotVector = new int[rows];
			for (int i = 0; i < rows; i++)
			{
				this.pivotVector[i] = i;
			}
			this.pivotSign = 1;
			double[] array2 = new double[rows];
			for (int j = 0; j < columns; j++)
			{
				for (int k = 0; k < rows; k++)
				{
					array2[k] = array[k][j];
				}
				for (int l = 0; l < rows; l++)
				{
					double[] array3 = array[l];
					int num = Math.Min(l, j);
					double num2 = 0.0;
					for (int m = 0; m < num; m++)
					{
						num2 += array3[m] * array2[m];
					}
					array3[j] = (array2[l] -= num2);
				}
				int num3 = j;
				for (int n = j + 1; n < rows; n++)
				{
					if (Math.Abs(array2[n]) > Math.Abs(array2[num3]))
					{
						num3 = n;
					}
				}
				if (num3 != j)
				{
					for (int num4 = 0; num4 < columns; num4++)
					{
						double num5 = array[num3][num4];
						array[num3][num4] = array[j][num4];
						array[j][num4] = num5;
					}
					int num6 = this.pivotVector[num3];
					this.pivotVector[num3] = this.pivotVector[j];
					this.pivotVector[j] = num6;
					this.pivotSign = -this.pivotSign;
				}
				if ((j < rows) & (array[j][j] != 0.0))
				{
					for (int num7 = j + 1; num7 < rows; num7++)
					{
						array[num7][j] /= array[j][j];
					}
				}
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x0009D7E0 File Offset: 0x0009B9E0
		public bool NonSingular
		{
			get
			{
				for (int i = 0; i < this.LU.Columns; i++)
				{
					if (this.LU[i, i] == 0.0)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x0009D820 File Offset: 0x0009BA20
		public double Determinant
		{
			get
			{
				if (this.LU.Rows != this.LU.Columns)
				{
					throw new ArgumentException("Matrix must be square.");
				}
				double num = (double)this.pivotSign;
				for (int i = 0; i < this.LU.Columns; i++)
				{
					num *= this.LU[i, i];
				}
				return num;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x0009D880 File Offset: 0x0009BA80
		public Matrix LowerTriangularFactor
		{
			get
			{
				int rows = this.LU.Rows;
				int columns = this.LU.Columns;
				Matrix matrix = new Matrix(rows, columns);
				for (int i = 0; i < rows; i++)
				{
					for (int j = 0; j < columns; j++)
					{
						if (i > j)
						{
							matrix[i, j] = this.LU[i, j];
						}
						else if (i == j)
						{
							matrix[i, j] = 1.0;
						}
						else
						{
							matrix[i, j] = 0.0;
						}
					}
				}
				return matrix;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x0009D914 File Offset: 0x0009BB14
		public Matrix UpperTriangularFactor
		{
			get
			{
				int rows = this.LU.Rows;
				int columns = this.LU.Columns;
				Matrix matrix = new Matrix(rows, columns);
				for (int i = 0; i < rows; i++)
				{
					for (int j = 0; j < columns; j++)
					{
						if (i <= j)
						{
							matrix[i, j] = this.LU[i, j];
						}
						else
						{
							matrix[i, j] = 0.0;
						}
					}
				}
				return matrix;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x0009D990 File Offset: 0x0009BB90
		public double[] PivotPermutationVector
		{
			get
			{
				int rows = this.LU.Rows;
				double[] array = new double[rows];
				for (int i = 0; i < rows; i++)
				{
					array[i] = (double)this.pivotVector[i];
				}
				return array;
			}
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x0009D9CC File Offset: 0x0009BBCC
		public Matrix Solve(Matrix value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Rows != this.LU.Rows)
			{
				throw new ArgumentException("Invalid matrix dimensions.", "value");
			}
			if (!this.NonSingular)
			{
				throw new InvalidOperationException("Matrix is singular");
			}
			int columns = value.Columns;
			Matrix matrix = value.Submatrix(this.pivotVector, 0, columns - 1);
			int columns2 = this.LU.Columns;
			double[][] array = this.LU.Array;
			for (int i = 0; i < columns2; i++)
			{
				for (int j = i + 1; j < columns2; j++)
				{
					for (int k = 0; k < columns; k++)
					{
						Matrix matrix2 = matrix;
						int num = j;
						int num2 = k;
						matrix2[num, num2] -= matrix[i, k] * array[j][i];
					}
				}
			}
			for (int l = columns2 - 1; l >= 0; l--)
			{
				for (int m = 0; m < columns; m++)
				{
					Matrix matrix2 = matrix;
					int num2 = l;
					int num = m;
					matrix2[num2, num] /= array[l][l];
				}
				for (int n = 0; n < l; n++)
				{
					for (int num3 = 0; num3 < columns; num3++)
					{
						Matrix matrix2 = matrix;
						int num = n;
						int num2 = num3;
						matrix2[num, num2] -= matrix[l, num3] * array[n][l];
					}
				}
			}
			return matrix;
		}

		// Token: 0x0400177D RID: 6013
		private Matrix LU;

		// Token: 0x0400177E RID: 6014
		private int pivotSign;

		// Token: 0x0400177F RID: 6015
		private int[] pivotVector;
	}
}
