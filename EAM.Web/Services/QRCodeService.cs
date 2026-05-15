using QRCoder;

namespace EAM.Web.Services;

public class QRCodeService
{
    public byte[] GenerateQRCode(string content, int pixelsPerModule = 10)
    {
        using var generator = new QRCodeGenerator();
        var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(data);
        return qrCode.GetGraphic(pixelsPerModule);
    }
}
