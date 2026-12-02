using CSUtilities.Converters;
using Xunit;

namespace CSUtilities.Tests.Converters;

public class BigEndianConverterTests : BaseEndianConverterTests<BigEndianConverter>
{
	[Fact]
	public void GetBytes_Int_BigEndianByteOrder()
	{
		int value = 0x01020304;
		var bytes = converter.GetBytes(value);
		Assert.Equal(new byte[] { 0x01, 0x02, 0x03, 0x04 }, bytes);
	}
}