using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace CSMath.Tests;

public class Matrix4Tests
{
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
}