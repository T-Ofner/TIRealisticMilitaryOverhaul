using System;
using System.Globalization;
using System.IO;

namespace UnityEngine
{
	// Token: 0x020004E9 RID: 1257
	public class Matrix
	{
		// Token: 0x06001E51 RID: 7761 RVA: 0x0009E50C File Offset: 0x0009C70C
		public Matrix(int rows, int columns)
		{
			this.rows = rows;
			this.columns = columns;
			this.data = new double[rows][];
			for (int i = 0; i < rows; i++)
			{
				this.data[i] = new double[columns];
			}
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0009E554 File Offset: 0x0009C754
		public Matrix(int rows, int columns, double value)
		{
			this.rows = rows;
			this.columns = columns;
			this.data = new double[rows][];
			for (int i = 0; i < rows; i++)
			{
				this.data[i] = new double[columns];
			}
			for (int j = 0; j < rows; j++)
			{
				this.data[j][j] = value;
			}
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0009E5B4 File Offset: 0x0009C7B4
		public Matrix(double[][] value)
		{
			this.rows = value.Length;
			this.columns = value[0].Length;
			for (int i = 0; i < this.rows; i++)
			{
				if (value[i].Length != this.columns)
				{
					throw new ArgumentException("Argument out of range.");
				}
			}
			this.data = value;
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x0009E60B File Offset: 0x0009C80B
		public override bool Equals(object obj)
		{
			return Matrix.Equals(this, (Matrix)obj);
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x0009E61C File Offset: 0x0009C81C
		public static bool Equals(Matrix left, Matrix right)
		{
			if (left == right)
			{
				return true;
			}
			if (left == null || right == null)
			{
				return false;
			}
			if (left.Rows != right.Rows || left.Columns != right.Columns)
			{
				return false;
			}
			for (int i = 0; i < left.Rows; i++)
			{
				for (int j = 0; j < left.Columns; j++)
				{
					if (left[i, j] != right[i, j])
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0009E68C File Offset: 0x0009C88C
		public override int GetHashCode()
		{
			return this.Rows + this.Columns;
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001E57 RID: 7767 RVA: 0x0009E69B File Offset: 0x0009C89B
		internal double[][] Array
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x0009E6A3 File Offset: 0x0009C8A3
		public int Rows
		{
			get
			{
				return this.rows;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x0009E6AB File Offset: 0x0009C8AB
		public int Columns
		{
			get
			{
				return this.columns;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x0009E6B3 File Offset: 0x0009C8B3
		public bool Square
		{
			get
			{
				return this.rows == this.columns;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001E5B RID: 7771 RVA: 0x0009E6C4 File Offset: 0x0009C8C4
		public bool Symmetric
		{
			get
			{
				if (this.Square)
				{
					for (int i = 0; i < this.rows; i++)
					{
						for (int j = 0; j <= i; j++)
						{
							if (this.data[i][j] != this.data[j][i])
							{
								return false;
							}
						}
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x17000446 RID: 1094
		public double this[int row, int column]
		{
			get
			{
				return this.data[row][column];
			}
			set
			{
				this.data[row][column] = value;
			}
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0009E72C File Offset: 0x0009C92C
		public Matrix Submatrix(int startRow, int endRow, int startColumn, int endColumn)
		{
			if (startRow > endRow || startColumn > endColumn || startRow < 0 || startRow >= this.rows || endRow < 0 || endRow >= this.rows || startColumn < 0 || startColumn >= this.columns || endColumn < 0 || endColumn >= this.columns)
			{
				throw new ArgumentException("Argument out of range.");
			}
			Matrix matrix = new Matrix(endRow - startRow + 1, endColumn - startColumn + 1);
			double[][] array = matrix.Array;
			for (int i = startRow; i <= endRow; i++)
			{
				for (int j = startColumn; j <= endColumn; j++)
				{
					array[i - startRow][j - startColumn] = this.data[i][j];
				}
			}
			return matrix;
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x0009E7C8 File Offset: 0x0009C9C8
		public Matrix Submatrix(int[] rowIndexes, int[] columnIndexes)
		{
			Matrix matrix = new Matrix(rowIndexes.Length, columnIndexes.Length);
			double[][] array = matrix.Array;
			for (int i = 0; i < rowIndexes.Length; i++)
			{
				for (int j = 0; j < columnIndexes.Length; j++)
				{
					if (rowIndexes[i] < 0 || rowIndexes[i] >= this.rows || columnIndexes[j] < 0 || columnIndexes[j] >= this.columns)
					{
						throw new ArgumentException("Argument out of range.");
					}
					array[i][j] = this.data[rowIndexes[i]][columnIndexes[j]];
				}
			}
			return matrix;
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0009E848 File Offset: 0x0009CA48
		public Matrix Submatrix(int i0, int i1, int[] c)
		{
			if (i0 > i1 || i0 < 0 || i0 >= this.rows || i1 < 0 || i1 >= this.rows)
			{
				throw new ArgumentException("Argument out of range.");
			}
			Matrix matrix = new Matrix(i1 - i0 + 1, c.Length);
			double[][] array = matrix.Array;
			for (int j = i0; j <= i1; j++)
			{
				for (int k = 0; k < c.Length; k++)
				{
					if (c[k] < 0 || c[k] >= this.columns)
					{
						throw new ArgumentException("Argument out of range.");
					}
					array[j - i0][k] = this.data[j][c[k]];
				}
			}
			return matrix;
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x0009E8E0 File Offset: 0x0009CAE0
		public Matrix Submatrix(int[] r, int j0, int j1)
		{
			if (j0 > j1 || j0 < 0 || j0 >= this.columns || j1 < 0 || j1 >= this.columns)
			{
				throw new ArgumentException("Argument out of range.");
			}
			Matrix matrix = new Matrix(r.Length, j1 - j0 + 1);
			double[][] array = matrix.Array;
			for (int i = 0; i < r.Length; i++)
			{
				for (int k = j0; k <= j1; k++)
				{
					if (r[i] < 0 || r[i] >= this.rows)
					{
						throw new ArgumentException("Argument out of range.");
					}
					array[i][k - j0] = this.data[r[i]][k];
				}
			}
			return matrix;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0009E978 File Offset: 0x0009CB78
		public Matrix Clone()
		{
			Matrix matrix = new Matrix(this.rows, this.columns);
			double[][] array = matrix.Array;
			for (int i = 0; i < this.rows; i++)
			{
				for (int j = 0; j < this.columns; j++)
				{
					array[i][j] = this.data[i][j];
				}
			}
			return matrix;
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0009E9D0 File Offset: 0x0009CBD0
		public Matrix Transpose()
		{
			Matrix matrix = new Matrix(this.columns, this.rows);
			double[][] array = matrix.Array;
			for (int i = 0; i < this.rows; i++)
			{
				for (int j = 0; j < this.columns; j++)
				{
					array[j][i] = this.data[i][j];
				}
			}
			return matrix;
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x0009EA28 File Offset: 0x0009CC28
		public double Norm1
		{
			get
			{
				double num = 0.0;
				for (int i = 0; i < this.columns; i++)
				{
					double num2 = 0.0;
					for (int j = 0; j < this.rows; j++)
					{
						num2 += Math.Abs(this.data[j][i]);
					}
					num = Math.Max(num, num2);
				}
				return num;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001E65 RID: 7781 RVA: 0x0009EA88 File Offset: 0x0009CC88
		public double InfinityNorm
		{
			get
			{
				double num = 0.0;
				for (int i = 0; i < this.rows; i++)
				{
					double num2 = 0.0;
					for (int j = 0; j < this.columns; j++)
					{
						num2 += Math.Abs(this.data[i][j]);
					}
					num = Math.Max(num, num2);
				}
				return num;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001E66 RID: 7782 RVA: 0x0009EAE8 File Offset: 0x0009CCE8
		public double FrobeniusNorm
		{
			get
			{
				double num = 0.0;
				for (int i = 0; i < this.rows; i++)
				{
					for (int j = 0; j < this.columns; j++)
					{
						num = Matrix.Hypotenuse(num, this.data[i][j]);
					}
				}
				return num;
			}
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0009EB34 File Offset: 0x0009CD34
		public static Matrix Negate(Matrix value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num = value.Rows;
			int num2 = value.Columns;
			double[][] array = value.Array;
			Matrix matrix = new Matrix(num, num2);
			double[][] array2 = matrix.Array;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					array2[i][j] = -array[i][j];
				}
			}
			return matrix;
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x0009EBAB File Offset: 0x0009CDAB
		public static Matrix operator -(Matrix value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return Matrix.Negate(value);
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x0009EBC7 File Offset: 0x0009CDC7
		public static bool operator ==(Matrix left, Matrix right)
		{
			return Matrix.Equals(left, right);
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0009EBD0 File Offset: 0x0009CDD0
		public static bool operator !=(Matrix left, Matrix right)
		{
			return !Matrix.Equals(left, right);
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0009EBDC File Offset: 0x0009CDDC
		public static Matrix Add(Matrix left, Matrix right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			if (right == null)
			{
				throw new ArgumentNullException("right");
			}
			int num = left.Rows;
			int num2 = left.Columns;
			double[][] array = left.Array;
			if (num != right.Rows || num2 != right.Columns)
			{
				throw new ArgumentException("Matrix dimension do not match.");
			}
			Matrix matrix = new Matrix(num, num2);
			double[][] array2 = matrix.Array;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					array2[i][j] = array[i][j] + right[i, j];
				}
			}
			return matrix;
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x0009EC8E File Offset: 0x0009CE8E
		public static Matrix operator +(Matrix left, Matrix right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			if (right == null)
			{
				throw new ArgumentNullException("right");
			}
			return Matrix.Add(left, right);
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x0009ECC0 File Offset: 0x0009CEC0
		public static Matrix Subtract(Matrix left, Matrix right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			if (right == null)
			{
				throw new ArgumentNullException("right");
			}
			int num = left.Rows;
			int num2 = left.Columns;
			double[][] array = left.Array;
			if (num != right.Rows || num2 != right.Columns)
			{
				throw new ArgumentException("Matrix dimension do not match.");
			}
			Matrix matrix = new Matrix(num, num2);
			double[][] array2 = matrix.Array;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					array2[i][j] = array[i][j] - right[i, j];
				}
			}
			return matrix;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x0009ED72 File Offset: 0x0009CF72
		public static Matrix operator -(Matrix left, Matrix right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			if (right == null)
			{
				throw new ArgumentNullException("right");
			}
			return Matrix.Subtract(left, right);
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x0009EDA4 File Offset: 0x0009CFA4
		public static Matrix Multiply(Matrix left, double right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			int num = left.Rows;
			int num2 = left.Columns;
			double[][] array = left.Array;
			Matrix matrix = new Matrix(num, num2);
			double[][] array2 = matrix.Array;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					array2[i][j] = array[i][j] * right;
				}
			}
			return matrix;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0009EE1C File Offset: 0x0009D01C
		public static Matrix operator *(Matrix left, double right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			return Matrix.Multiply(left, right);
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x0009EE39 File Offset: 0x0009D039
		public static Matrix operator *(double left, Matrix right)
		{
			if (right == null)
			{
				throw new ArgumentNullException("right");
			}
			return Matrix.Multiply(right, left);
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x0009EE58 File Offset: 0x0009D058
		public static Matrix Multiply(Matrix left, Matrix right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			if (right == null)
			{
				throw new ArgumentNullException("right");
			}
			int num = left.Rows;
			double[][] array = left.Array;
			if (right.Rows != left.columns)
			{
				throw new ArgumentException("Matrix dimensions are not valid.");
			}
			int num2 = right.Columns;
			Matrix matrix = new Matrix(num, num2);
			double[][] array2 = matrix.Array;
			int num3 = left.columns;
			double[] array3 = new double[num3];
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num3; j++)
				{
					array3[j] = right[j, i];
				}
				for (int k = 0; k < num; k++)
				{
					double[] array4 = array[k];
					double num4 = 0.0;
					for (int l = 0; l < num3; l++)
					{
						num4 += array4[l] * array3[l];
					}
					array2[k][i] = num4;
				}
			}
			return matrix;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x0009EF59 File Offset: 0x0009D159
		public static Matrix operator *(Matrix left, Matrix right)
		{
			if (left == null)
			{
				throw new ArgumentNullException("left");
			}
			if (right == null)
			{
				throw new ArgumentNullException("right");
			}
			return Matrix.Multiply(left, right);
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x0009EF8A File Offset: 0x0009D18A
		public Matrix Solve(Matrix rightHandSide)
		{
			if (this.rows != this.columns)
			{
				return new QrDecomposition(this).Solve(rightHandSide);
			}
			return new LuDecomposition(this).Solve(rightHandSide);
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001E75 RID: 7797 RVA: 0x0009EFB3 File Offset: 0x0009D1B3
		public Matrix Inverse
		{
			get
			{
				return this.Solve(Matrix.Diagonal(this.rows, this.rows, 1.0));
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x0009EFD5 File Offset: 0x0009D1D5
		public double Determinant
		{
			get
			{
				return new LuDecomposition(this).Determinant;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x0009EFE4 File Offset: 0x0009D1E4
		public double Trace
		{
			get
			{
				double num = 0.0;
				for (int i = 0; i < Math.Min(this.rows, this.columns); i++)
				{
					num += this.data[i][i];
				}
				return num;
			}
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x0009F028 File Offset: 0x0009D228
		public static Matrix Diagonal(int rows, int columns, double value)
		{
			Matrix matrix = new Matrix(rows, columns);
			double[][] array = matrix.Array;
			for (int i = 0; i < rows; i++)
			{
				for (int j = 0; j < columns; j++)
				{
					array[i][j] = ((i == j) ? value : 0.0);
				}
			}
			return matrix;
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x0009F074 File Offset: 0x0009D274
		public override string ToString()
		{
			string text;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				for (int i = 0; i < this.rows; i++)
				{
					for (int j = 0; j < this.columns; j++)
					{
						stringWriter.Write(this.data[i][j].ToString() + " ");
					}
					stringWriter.WriteLine();
				}
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x0009F0FC File Offset: 0x0009D2FC
		private static double Hypotenuse(double a, double b)
		{
			if (Math.Abs(a) > Math.Abs(b))
			{
				double num = b / a;
				return Math.Abs(a) * Math.Sqrt(1.0 + num * num);
			}
			if (b != 0.0)
			{
				double num2 = a / b;
				return Math.Abs(b) * Math.Sqrt(1.0 + num2 * num2);
			}
			return 0.0;
		}

		// Token: 0x0400178B RID: 6027
		private double[][] data;

		// Token: 0x0400178C RID: 6028
		private int rows;

		// Token: 0x0400178D RID: 6029
		private int columns;
	}
}
