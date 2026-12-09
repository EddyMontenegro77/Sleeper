using Sleeper.Converters;
using System.Globalization;
using System.Windows.Media.Imaging;
using Xunit;

namespace Sleeper.Tests.Converters;

public class UrlToQrConverterTests
{
    private readonly UrlToQrConverter _converter = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Convert_WhenUrlIsMissing_ReturnsNull(object? value)
    {
        var result = _converter.Convert(value, typeof(BitmapImage), null, CultureInfo.InvariantCulture);

        Assert.Null(result);
    }

    [Fact]
    public void Convert_WhenValueIsNotAString_ReturnsNull()
    {
        var result = _converter.Convert(42, typeof(BitmapImage), null, CultureInfo.InvariantCulture);

        Assert.Null(result);
    }

    [Fact]
    public void Convert_WhenUrlIsValid_ReturnsFrozenBitmapImage()
    {
        var result = _converter.Convert(
            "http://192.168.1.20:8000/?t=ABCDEF1234567890",
            typeof(BitmapImage),
            null,
            CultureInfo.InvariantCulture);

        var image = Assert.IsType<BitmapImage>(result);
        Assert.True(image.IsFrozen);
        Assert.True(image.PixelWidth > 0);
        Assert.True(image.PixelHeight > 0);
    }
}
