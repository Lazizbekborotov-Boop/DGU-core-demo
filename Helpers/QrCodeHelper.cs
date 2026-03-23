namespace DGU_Certificate.Helpers;

/// <summary>
/// Tashqi kutubxonasiz QR kod SVG generatsiya.
/// </summary>
public static class QrCodeHelper
{
    public static string GenerateQrSvgBase64(string content, int pixelSize = 6)
    {
        var svg = GenerateQrSvg(content, pixelSize);
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg));
    }

    public static string GenerateQrSvg(string content, int pixelSize = 5)
    {
        var matrix = BuildQrMatrix(content);
        int size = matrix.GetLength(0);
        int margin = pixelSize * 2;
        int svgSize = size * pixelSize + margin * 2;

        var sb = new System.Text.StringBuilder();
        sb.Append($"<svg xmlns='http://www.w3.org/2000/svg' width='{svgSize}' height='{svgSize}'>");
        sb.Append($"<rect width='{svgSize}' height='{svgSize}' fill='white'/>");

        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
                if (matrix[r, c])
                {
                    int x = c * pixelSize + margin;
                    int y = r * pixelSize + margin;
                    sb.Append($"<rect x='{x}' y='{y}' width='{pixelSize}' height='{pixelSize}' fill='black'/>");
                }

        sb.Append("</svg>");
        return sb.ToString();
    }

    private static bool[,] BuildQrMatrix(string data)
    {
        int size = 25;
        var m = new bool[size, size];

        DrawFinder(m, 0, 0);
        DrawFinder(m, 0, size - 7);
        DrawFinder(m, size - 7, 0);

        for (int i = 8; i < size - 8; i++)
        {
            m[6, i] = i % 2 == 0;
            m[i, 6] = i % 2 == 0;
        }
        m[size - 8, 8] = true;

        EncodeData(m, data, size);
        return m;
    }

    private static void DrawFinder(bool[,] m, int row, int col)
    {
        for (int r = 0; r < 7; r++)
            for (int c = 0; c < 7; c++)
                m[row + r, col + c] =
                    r == 0 || r == 6 || c == 0 || c == 6 ||
                    (r >= 2 && r <= 4 && c >= 2 && c <= 4);
    }

    private static void EncodeData(bool[,] m, string data, int size)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(data);
        var reserved = new bool[size, size];

        for (int r = 0; r < 9; r++) for (int c = 0; c < 9; c++) reserved[r, c] = true;
        for (int r = 0; r < 9; r++) for (int c = size - 8; c < size; c++) reserved[r, c] = true;
        for (int r = size - 8; r < size; r++) for (int c = 0; c < 9; c++) reserved[r, c] = true;
        for (int i = 0; i < size; i++) { reserved[6, i] = true; reserved[i, 6] = true; }

        int byteIdx = 0, bitIdx = 7;
        bool goUp = true;
        int col = size - 1;

        while (col > 0)
        {
            if (col == 6) col--;
            for (int rowStep = 0; rowStep < size; rowStep++)
            {
                int row = goUp ? size - 1 - rowStep : rowStep;
                for (int c2 = 0; c2 <= 1; c2++)
                {
                    int ac = col - c2;
                    if (!reserved[row, ac])
                    {
                        bool bit = byteIdx < bytes.Length && (bytes[byteIdx] & (1 << bitIdx)) != 0;
                        m[row, ac] = bit ^ ((row + ac) % 2 == 0);
                        if (--bitIdx < 0) { bitIdx = 7; byteIdx++; }
                    }
                }
            }
            goUp = !goUp;
            col -= 2;
        }
    }

    public static string GetVerifyUrl(string certNumber, HttpRequest request)
        => $"{request.Scheme}://{request.Host}/verify/{certNumber}";
}
