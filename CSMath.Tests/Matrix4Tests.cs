using CSMath.Extensions;
using System;
using System.Linq;
using System.Threading;
using Xunit;

namespace CSMath.Tests;

public class Matrix4Tests
{
	private const int Precision = 10;

	[Fact]
	public void ColumnRowIndexerMapsToTheLinearIndex()
	{
		Matrix4 m = Sequential();

		for (int c = 0; c < 4; c++)
		{
			for (int r = 0; r < 4; r++)
			{
				Assert.Equal(m[c * 4 + r], m[c, r]);
			}
		}

		m[2, 1] = 99;
		Assert.Equal(99, m.M21);
	}

	[Fact]
	public void ConstructorAssignsEachElement()
	{
		var m = new Matrix4(
			1, 2, 3, 4,
			5, 6, 7, 8,
			9, 10, 11, 12,
			13, 14, 15, 16);

		Assert.Equal(1, m.M00);
		Assert.Equal(2, m.M10);
		Assert.Equal(3, m.M20);
		Assert.Equal(4, m.M30);
		Assert.Equal(5, m.M01);
		Assert.Equal(6, m.M11);
		Assert.Equal(7, m.M21);
		Assert.Equal(8, m.M31);
		Assert.Equal(9, m.M02);
		Assert.Equal(10, m.M12);
		Assert.Equal(11, m.M22);
		Assert.Equal(12, m.M32);
		Assert.Equal(13, m.M03);
		Assert.Equal(14, m.M13);
		Assert.Equal(15, m.M23);
		Assert.Equal(16, m.M33);
	}

	[Fact]
	public void ConstructorFromArrayMatchesTheElementConstructor()
	{
		var expected = new Matrix4(
			1, 2, 3, 4,
			5, 6, 7, 8,
			9, 10, 11, 12,
			13, 14, 15, 16);

		Assert.Equal(expected, Sequential());
	}

	[Fact]
	public void ConstructorFromArrayThrowsWhenTheArrayIsTooShort()
	{
		Assert.Throws<IndexOutOfRangeException>(() => new Matrix4(new double[15]));
	}

	[Fact]
	public void CreateFromAxisAngleKeepsTheAxisInvariant()
	{
		XYZ axis = new XYZ(1, 2, 3).Normalize();

		AssertUtils.AreEqual(axis, Matrix4.CreateFromAxisAngle(axis, 1.1) * axis);
	}

	[Fact]
	public void CreateFromAxisAngleNormalizesTheAxis()
	{
		AssertMatrix(
			Matrix4.CreateFromAxisAngle(XYZ.AxisZ, 0.7),
			Matrix4.CreateFromAxisAngle(new XYZ(0, 0, 5), 0.7));
	}

	[Fact]
	public void CreateFromAxisAngleRotatesAroundTheZAxis()
	{
		Matrix4 m = Matrix4.CreateFromAxisAngle(XYZ.AxisZ, Math.PI / 2);

		AssertUtils.AreEqual(XYZ.AxisY, m * XYZ.AxisX);
		AssertUtils.AreEqual(-XYZ.AxisX, m * XYZ.AxisY);
		AssertUtils.AreEqual(XYZ.AxisZ, m * XYZ.AxisZ);
	}

	[Fact]
	public void CreateFromAxisAngleWithZeroAngleIsIdentity()
	{
		AssertMatrix(Matrix4.Identity, Matrix4.CreateFromAxisAngle(new XYZ(1, 2, 3), 0));
	}

	[Fact]
	public void CreateFromQuaternionMatchesTheAxisAngleRotation()
	{
		double angle = Math.PI / 2;
		var q = new Quaternion(0, 0, Math.Sin(angle / 2), Math.Cos(angle / 2));

		AssertMatrix(
			Matrix4.CreateFromAxisAngle(XYZ.AxisZ, angle),
			Matrix4.CreateFromQuaternion(q));
	}

	[Fact]
	public void CreateFromQuaternionWithIdentityQuaternionIsIdentity()
	{
		AssertMatrix(Matrix4.Identity, Matrix4.CreateFromQuaternion(new Quaternion(0, 0, 0, 1)));
	}

	[Fact]
	public void CreateRotationMatrixFromVectorMatchesTheComponentOverload()
	{
		AssertMatrix(
			Matrix4.CreateRotationMatrix(0.1, 0.2, 0.3),
			Matrix4.CreateRotationMatrix(new XYZ(0.1, 0.2, 0.3)));
	}

	[Theory]
	[InlineData(0.4, 0, 0)]
	[InlineData(0, 0.4, 0)]
	[InlineData(0, 0, 0.4)]
	[InlineData(0.4, 0.5, 0.6)]
	public void CreateRotationMatrixIsAProperRotation(double x, double y, double z)
	{
		Matrix4 m = Matrix4.CreateRotationMatrix(x, y, z);
		XYZ v = new XYZ(1, 2, 3);

		Assert.Equal(1.0, m.GetDeterminant(), Precision);
		Assert.Equal(v.GetLength(), (m * v).GetLength(), Precision);
		AssertMatrix(Matrix4.Identity, m * m.Transpose());
	}

	[Fact]
	public void CreateRotationMatrixRotatesAroundTheZAxis()
	{
		Matrix4 m = Matrix4.CreateRotationMatrix(0, 0, Math.PI / 2);

		AssertUtils.AreEqual(XYZ.AxisY, m * XYZ.AxisX);
		AssertUtils.AreEqual(XYZ.AxisZ, m * XYZ.AxisZ);
	}

	[Fact]
	public void CreateRotationMatrixWithZeroAnglesIsIdentity()
	{
		AssertMatrix(Matrix4.Identity, Matrix4.CreateRotationMatrix(0, 0, 0));
	}

	[Fact]
	public void CreateScaleScalesEachAxis()
	{
		Matrix4 m = Matrix4.CreateScale(new XYZ(2, 3, 4));

		AssertUtils.AreEqual(new XYZ(2, 6, 12), m * new XYZ(1, 2, 3));
	}

	[Fact]
	public void CreateScaleUniformScalesEveryAxisEqually()
	{
		Matrix4 m = Matrix4.CreateScale(3);

		AssertUtils.AreEqual(new XYZ(3, 6, 9), m * new XYZ(1, 2, 3));
	}

	[Fact]
	public void CreateScaleUniformWithCenterPointKeepsTheCenterFixed()
	{
		XYZ center = new XYZ(1, 2, 3);
		Matrix4 m = Matrix4.CreateScale(2, center);

		AssertUtils.AreEqual(center, m * center);
		AssertUtils.AreEqual(new XYZ(3, 2, 3), m * new XYZ(2, 2, 3));
	}

	[Fact]
	public void CreateScaleWithCenterPointKeepsTheCenterFixed()
	{
		XYZ center = new XYZ(1, 2, 3);
		Matrix4 m = Matrix4.CreateScale(new XYZ(2, 3, 4), center);

		AssertUtils.AreEqual(center, m * center);
		AssertUtils.AreEqual(new XYZ(3, 5, 7), m * new XYZ(2, 3, 4));
	}

	[Fact]
	public void CreateScalingMatrixPlacesTheFactorsInTheDiagonal()
	{
		var expected = new Matrix4(
			2, 0, 0, 0,
			0, 3, 0, 0,
			0, 0, 4, 0,
			0, 0, 0, 1);

		Assert.Equal(expected, Matrix4.CreateScalingMatrix(2, 3, 4));
	}

	[Fact]
	public void CreateTranslationDoesNotMoveDirections()
	{
		Matrix4 m = Matrix4.CreateTranslation(1, 2, 3);

		AssertXYZM(new XYZM(1, 2, 3, 0), m * new XYZM(1, 2, 3, 0));
	}

	[Fact]
	public void CreateTranslationFromVectorMatchesTheComponentOverload()
	{
		Assert.Equal(
			Matrix4.CreateTranslation(1, 2, 3),
			Matrix4.CreateTranslation(new XYZ(1, 2, 3)));
	}

	[Fact]
	public void CreateTranslationMovesPoints()
	{
		Matrix4 m = Matrix4.CreateTranslation(1, 2, 3);

		AssertUtils.AreEqual(new XYZ(2, 4, 6), m * new XYZ(1, 2, 3));
		Assert.Equal(1, m.M30);
		Assert.Equal(2, m.M31);
		Assert.Equal(3, m.M32);
		Assert.Equal(1, m.M33);
	}

	[Fact]
	public void EqualsReturnsFalseForOtherTypes()
	{
		Assert.False(Matrix4.Identity.Equals(null));
		Assert.False(Matrix4.Identity.Equals("identity"));
	}

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(3)]
	[InlineData(4)]
	[InlineData(5)]
	[InlineData(6)]
	[InlineData(7)]
	[InlineData(8)]
	[InlineData(9)]
	[InlineData(10)]
	[InlineData(11)]
	[InlineData(12)]
	[InlineData(13)]
	[InlineData(14)]
	[InlineData(15)]
	public void EqualsReturnsFalseWhenAnyElementDiffers(int index)
	{
		Matrix4 other = Sequential();
		other[index] += 1;

		Assert.False(Sequential().Equals(other));
	}

	[Fact]
	public void EqualsReturnsTrueForMatricesWithTheSameElements()
	{
		Assert.True(Sequential().Equals(Sequential()));
	}

	[Theory]
	[InlineData(1, 0, 0)]
	[InlineData(0, 1, 0)]
	[InlineData(0, 0, 5)]
	[InlineData(1, 2, 3)]
	[InlineData(-2, 1, -4)]
	[InlineData(0.001, 0.001, 1)]
	[InlineData(0.001, -0.001, -1)]
	public void GetArbitraryAxisMapsTheZAxisToTheNormalAndIsOrthonormal(double x, double y, double z)
	{
		XYZ normal = new XYZ(x, y, z).Normalize();

		Matrix4 m = Matrix4.GetArbitraryAxis(new XYZ(x, y, z));

		AssertUtils.AreEqual(normal, m * XYZ.AxisZ);
		Assert.Equal(1.0, m.GetDeterminant(), Precision);
		AssertMatrix(Matrix4.Identity, m * m.Transpose());
	}

	[Fact]
	public void GetArbitraryAxisMirrorsXAndZForANegatedZAxis()
	{
		Matrix4 m = Matrix4.GetArbitraryAxis(-XYZ.AxisZ);

		AssertUtils.AreEqual(new XYZ(-1, 2, -3), m * new XYZ(1, 2, 3));
	}

	[Fact]
	public void GetArbitraryAxisReturnsIdentityForTheZAxis()
	{
		Assert.Equal(Matrix4.Identity, Matrix4.GetArbitraryAxis(XYZ.AxisZ));
	}

	[Fact]
	public void GetArbitraryAxisWithAxesBuildsTheColumnsFromTheAxes()
	{
		Matrix4 m = Matrix4.GetArbitraryAxis(XYZ.AxisY, XYZ.AxisX);

		// The y axis is Cross(z, x) = Z
		AssertUtils.AreEqual(XYZ.AxisY, m * XYZ.AxisX);
		AssertUtils.AreEqual(XYZ.AxisZ, m * XYZ.AxisY);
		AssertUtils.AreEqual(XYZ.AxisX, m * XYZ.AxisZ);
	}

	[Fact]
	public void GetColsReturnsTheColumnsOfTheMatrix()
	{
		var cols = Sequential().GetCols();

		Assert.Equal(4, cols.Count);
		AssertXYZM(new XYZM(1, 5, 9, 13), cols[0]);
		AssertXYZM(new XYZM(2, 6, 10, 14), cols[1]);
		AssertXYZM(new XYZM(3, 7, 11, 15), cols[2]);
		AssertXYZM(new XYZM(4, 8, 12, 16), cols[3]);
	}

	[Fact]
	public void GetDeterminantChangesSignWhenTwoRowsAreSwapped()
	{
		var m = new Matrix4(
			2, 1, 3, 4,
			0, 3, 5, 6,
			0, 0, 4, 7,
			0, 0, 0, 5);
		var swapped = new Matrix4(
			0, 3, 5, 6,
			2, 1, 3, 4,
			0, 0, 4, 7,
			0, 0, 0, 5);

		Assert.Equal(-m.GetDeterminant(), swapped.GetDeterminant(), Precision);
	}

	[Fact]
	public void GetDeterminantOfAnUpperTriangularMatrixIsTheProductOfTheDiagonal()
	{
		var m = new Matrix4(
			2, 1, 3, 4,
			0, 3, 5, 6,
			0, 0, 4, 7,
			0, 0, 0, 5);

		Assert.Equal(120.0, m.GetDeterminant(), Precision);
	}

	[Fact]
	public void GetDeterminantOfARankDeficientMatrixIsZero()
	{
		var m = new Matrix4(
			1, 2, 3, 4,
			2, 4, 6, 8,
			0, 1, 0, 1,
			1, 0, 1, 0);

		Assert.Equal(0.0, m.GetDeterminant(), Precision);
	}

	[Fact]
	public void GetDeterminantOfIdentityIsOne()
	{
		Assert.Equal(1.0, Matrix4.Identity.GetDeterminant());
	}

	[Fact]
	public void GetDeterminantOfZeroIsZero()
	{
		Assert.Equal(0.0, Matrix4.Zero.GetDeterminant());
	}

	[Fact]
	public void GetHashCodeIsEqualForEqualMatrices()
	{
		Assert.Equal(Sequential().GetHashCode(), Sequential().GetHashCode());
	}

	[Fact]
	public void GetRowsReturnsTheRowsOfTheMatrix()
	{
		var rows = Sequential().GetRows();

		Assert.Equal(4, rows.Count);
		AssertXYZM(new XYZM(1, 2, 3, 4), rows[0]);
		AssertXYZM(new XYZM(5, 6, 7, 8), rows[1]);
		AssertXYZM(new XYZM(9, 10, 11, 12), rows[2]);
		AssertXYZM(new XYZM(13, 14, 15, 16), rows[3]);
	}

	[Fact]
	public void IdentityHasOnesInTheDiagonal()
	{
		for (int c = 0; c < 4; c++)
		{
			for (int r = 0; r < 4; r++)
			{
				Assert.Equal(c == r ? 1.0 : 0.0, Matrix4.Identity[c, r]);
			}
		}
	}

	[Fact]
	public void IndexerReadsColumnMajorOrder()
	{
		Matrix4 m = Sequential();

		Assert.Equal(m.M00, m[0]);
		Assert.Equal(m.M01, m[1]);
		Assert.Equal(m.M02, m[2]);
		Assert.Equal(m.M03, m[3]);
		Assert.Equal(m.M10, m[4]);
		Assert.Equal(m.M11, m[5]);
		Assert.Equal(m.M12, m[6]);
		Assert.Equal(m.M13, m[7]);
		Assert.Equal(m.M20, m[8]);
		Assert.Equal(m.M21, m[9]);
		Assert.Equal(m.M22, m[10]);
		Assert.Equal(m.M23, m[11]);
		Assert.Equal(m.M30, m[12]);
		Assert.Equal(m.M31, m[13]);
		Assert.Equal(m.M32, m[14]);
		Assert.Equal(m.M33, m[15]);
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(16)]
	public void IndexerThrowsWhenTheIndexIsOutOfRange(int index)
	{
		Matrix4 m = Matrix4.Identity;

		Assert.Throws<IndexOutOfRangeException>(() => m[index]);
		Assert.Throws<IndexOutOfRangeException>(() => m[index] = 1);
	}

	[Fact]
	public void IndexerWritesEveryElement()
	{
		Matrix4 m = Matrix4.Zero;

		for (int i = 0; i < 16; i++)
		{
			m[i] = i + 1;
		}

		Assert.Equal(1, m.M00);
		Assert.Equal(2, m.M01);
		Assert.Equal(3, m.M02);
		Assert.Equal(4, m.M03);
		Assert.Equal(5, m.M10);
		Assert.Equal(6, m.M11);
		Assert.Equal(7, m.M12);
		Assert.Equal(8, m.M13);
		Assert.Equal(9, m.M20);
		Assert.Equal(10, m.M21);
		Assert.Equal(11, m.M22);
		Assert.Equal(12, m.M23);
		Assert.Equal(13, m.M30);
		Assert.Equal(14, m.M31);
		Assert.Equal(15, m.M32);
		Assert.Equal(16, m.M33);
	}

	[Fact]
	public void InverseMultipliedByTheMatrixIsIdentity()
	{
		Matrix4 m = Matrix4.CreateRotationMatrix(0.3, 0.5, 0.7)
			* Matrix4.CreateScalingMatrix(2, 3, 4)
			* Matrix4.CreateTranslation(1, -2, 3);

		Assert.True(Matrix4.Inverse(m, out Matrix4 result));
		AssertMatrix(Matrix4.Identity, m * result);
		AssertMatrix(Matrix4.Identity, result * m);
	}

	[Fact]
	public void InverseOfASingularMatrixFailsAndReturnsNaN()
	{
		Assert.False(Matrix4.Inverse(Matrix4.Zero, out Matrix4 result));

		for (int i = 0; i < 16; i++)
		{
			Assert.True(double.IsNaN(result[i]));
		}
	}

	[Fact]
	public void InverseOfIdentityIsIdentity()
	{
		Assert.True(Matrix4.Inverse(Matrix4.Identity, out Matrix4 result));
		AssertMatrix(Matrix4.Identity, result);
	}

	[Fact]
	public void InverseOfScalingIsTheReciprocalScaling()
	{
		Assert.True(Matrix4.Inverse(Matrix4.CreateScalingMatrix(2, 4, 5), out Matrix4 result));
		AssertMatrix(Matrix4.CreateScalingMatrix(0.5, 0.25, 0.2), result);
	}

	[Fact]
	public void InverseOfTranslationIsTheOppositeTranslation()
	{
		Assert.True(Matrix4.Inverse(Matrix4.CreateTranslation(1, 2, 3), out Matrix4 result));
		AssertMatrix(Matrix4.CreateTranslation(-1, -2, -3), result);
	}

	[Fact]
	public void MultiplyAppliesTheRightMatrixFirst()
	{
		Matrix4 m = Matrix4.CreateTranslation(1, 0, 0) * Matrix4.CreateScalingMatrix(2, 2, 2);

		AssertUtils.AreEqual(new XYZ(3, 2, 2), m * new XYZ(1, 1, 1));
	}

	[Fact]
	public void MultiplyByIdentityReturnsTheSameMatrix()
	{
		Matrix4 m = Sequential();

		Assert.Equal(m, m * Matrix4.Identity);
		Assert.Equal(m, Matrix4.Identity * m);
	}

	[Fact]
	public void MultiplyByXYZDoesNotAllocate()
	{
		Matrix4 m = Sequential();
		XYZ v = new XYZ(1, 2, 3);
		double sum = 0;

		// Warm up, so the measure does not see the first call.
		sum += (m * v).X;

		long before = GC.GetAllocatedBytesForCurrentThread();
		for (int i = 0; i < 1000; i++)
		{
			sum += (m * v).X;
		}
		long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.Equal(0, allocated);
		Assert.Equal(1001 * 18.0, sum);
	}

	[Fact]
	public void MultiplyByXYZIsTheSameToTheLastBitAsTheRowDotProducts()
	{
		var random = new Random(4);

		for (int i = 0; i < 1000; i++)
		{
			Matrix4 m = NextMatrix(random);
			XYZ v = new XYZ(NextValue(random), NextValue(random), NextValue(random));

			var rows = m.GetRows();
			var xyzm = new XYZM(v.X, v.Y, v.Z, 1);

			XYZ result = m * v;

			AssertSameBits(rows[0].Dot(xyzm), result.X);
			AssertSameBits(rows[1].Dot(xyzm), result.Y);
			AssertSameBits(rows[2].Dot(xyzm), result.Z);
		}
	}

	[Fact]
	public void MultiplyByXYZMAppliesAllFourRows()
	{
		XYZM result = Sequential() * new XYZM(1, 1, 1, 1);

		AssertXYZM(new XYZM(10, 26, 42, 58), result);
	}

	[Fact]
	public void MultiplyByXYZMWithIdentityReturnsTheSameVector()
	{
		AssertXYZM(new XYZM(1, 2, 3, 4), Matrix4.Identity * new XYZM(1, 2, 3, 4));
	}

	[Fact]
	public void MultiplyByXYZUsesHomogeneousCoordinatesWithOne()
	{
		var m = new Matrix4(
			1, 0, 0, 10,
			0, 1, 0, 20,
			0, 0, 1, 30,
			0, 0, 0, 1);

		AssertUtils.AreEqual(new XYZ(11, 22, 33), m * new XYZ(1, 2, 3));
	}

	[Fact]
	public void MultiplyByZeroReturnsZero()
	{
		Assert.Equal(Matrix4.Zero, Sequential() * Matrix4.Zero);
	}

	[Fact]
	public void MultiplyComputesRowByColumnProducts()
	{
		Matrix4 a = Sequential();
		var b = new Matrix4(
			0, 1, 0, 0,
			1, 0, 0, 0,
			0, 0, 1, 0,
			0, 0, 0, 2);

		// b swaps the first two columns of a and doubles the last one.
		var expected = new Matrix4(
			2, 1, 3, 8,
			6, 5, 7, 16,
			10, 9, 11, 24,
			14, 13, 15, 32);

		Assert.Equal(expected, Matrix4.Multiply(a, b));
		Assert.Equal(expected, a * b);
	}

	[Fact]
	public void MultiplyDoesNotAllocate()
	{
		Matrix4 a = Sequential();
		Matrix4 b = Matrix4.CreateTranslation(1, 2, 3);
		double sum = 0;

		// Warm up, so the measure does not see the first call.
		sum += Matrix4.Multiply(a, b).M00 + (a * b).M00;

		long before = GC.GetAllocatedBytesForCurrentThread();
		for (int i = 0; i < 1000; i++)
		{
			sum += Matrix4.Multiply(a, b).M00 + (a * b).M00;
		}
		long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.Equal(0, allocated);
		Assert.Equal(2002.0, sum);
	}

	[Fact]
	public void MultiplyIsNotCommutative()
	{
		Matrix4 a = Matrix4.CreateTranslation(1, 2, 3);
		Matrix4 b = Matrix4.CreateScalingMatrix(2, 2, 2);

		Assert.NotEqual(a * b, b * a);
	}

	[Fact]
	public void MultiplyIsTheSameToTheLastBitAsTheRowByColumnDotProducts()
	{
		var random = new Random(4);

		for (int i = 0; i < 1000; i++)
		{
			Matrix4 a = NextMatrix(random);
			Matrix4 b = NextMatrix(random);

			var rows = a.GetRows();
			var cols = b.GetCols();

			Matrix4 result = Matrix4.Multiply(a, b);

			for (int c = 0; c < 4; c++)
			{
				for (int r = 0; r < 4; r++)
				{
					AssertSameBits(rows[r].Dot(cols[c]), result[c, r]);
				}
			}
		}
	}

	[Fact]
	public void ToStringWritesOneLinePerRow()
	{
		string sep = Thread.CurrentThread.CurrentCulture.TextInfo.ListSeparator;

		string[] lines = Matrix4.Identity.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.None);

		Assert.Equal(4, lines.Length);
		Assert.Equal($"|1{sep} 0{sep} 0{sep} 0|", lines[0]);
		Assert.Equal($"|0{sep} 1{sep} 0{sep} 0|", lines[1]);
		Assert.Equal($"|0{sep} 0{sep} 1{sep} 0|", lines[2]);
		Assert.Equal($"|0{sep} 0{sep} 0{sep} 1|", lines[3]);
	}

	[Fact]
	public void TransposeSwapsRowsAndColumns()
	{
		Matrix4 t = Sequential().Transpose();

		var expected = new Matrix4(
			1, 5, 9, 13,
			2, 6, 10, 14,
			3, 7, 11, 15,
			4, 8, 12, 16);

		Assert.Equal(expected, t);
	}

	[Fact]
	public void TransposeTwiceReturnsTheOriginalMatrix()
	{
		Matrix4 m = Sequential();

		Assert.Equal(m, m.Transpose().Transpose());
	}

	[Fact]
	public void ZeroHasAllElementsSetToZero()
	{
		for (int i = 0; i < 16; i++)
		{
			Assert.Equal(0.0, Matrix4.Zero[i]);
		}
	}

	private static void AssertMatrix(Matrix4 expected, Matrix4 actual)
	{
		for (int i = 0; i < 16; i++)
		{
			Assert.Equal(expected[i], actual[i], Precision);
		}
	}

	// A NaN is only compared as a NaN: the bits of its payload depend on the processor.
	private static void AssertSameBits(double expected, double actual)
	{
		if (double.IsNaN(expected))
		{
			Assert.True(double.IsNaN(actual));
		}
		else
		{
			Assert.Equal(BitConverter.DoubleToInt64Bits(expected), BitConverter.DoubleToInt64Bits(actual));
		}
	}

	private static void AssertXYZM(XYZM expected, XYZM actual)
	{
		Assert.Equal(expected.X, actual.X, Precision);
		Assert.Equal(expected.Y, actual.Y, Precision);
		Assert.Equal(expected.Z, actual.Z, Precision);
		Assert.Equal(expected.M, actual.M, Precision);
	}

	private static Matrix4 NextMatrix(Random random)
	{
		var elements = new double[16];
		for (int i = 0; i < elements.Length; i++)
		{
			elements[i] = NextValue(random);
		}

		return new Matrix4(elements);
	}

	// Mixes ordinary values of very different magnitudes with the values where
	// the order of the additions and the sign of a zero show.
	private static double NextValue(Random random)
	{
		switch (random.Next(10))
		{
			case 0:
				return 0.0;
			case 1:
				return -0.0;
			case 2:
				return 1.0;
			case 3:
				return double.PositiveInfinity;
			case 4:
				return (random.NextDouble() - 0.5) * 1e-12;
			case 5:
				return (random.NextDouble() - 0.5) * 1e12;
			default:
				return (random.NextDouble() - 0.5) * 200;
		}
	}

	// Constructor arguments follow the row layout: M00, M10, M20, M30, M01, ...
	private static Matrix4 Sequential()
	{
		return new Matrix4(Enumerable.Range(1, 16).Select(i => (double)i).ToArray());
	}
}