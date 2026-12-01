using CSUtilities.Converters;
using Xunit;

namespace CSUtilities.Tests.Converters;

public class LittleEndianConverterTests : BaseEndianConverterTests<LittleEndianConverter>
{
	[Fact]
	public void GetBytes_Int_LittleEndianByteOrder()
	{
		int value = 0x01020304;
		var bytes = converter.GetBytes(value);
		Assert.Equal(new byte[] { 0x04, 0x03, 0x02, 0x01 }, bytes);
	}
}