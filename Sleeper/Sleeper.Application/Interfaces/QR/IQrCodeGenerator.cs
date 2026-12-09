namespace Sleeper.Application.Interfaces.QR
{
    internal interface IQrCodeGenerator
    {
        byte[] GeneratePng(string content, int pixelsPerModule = 10);
    }
}
