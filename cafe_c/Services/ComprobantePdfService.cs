using System.Globalization;
using System.Text;
using CafeC.Models;

namespace CafeC.Services;

/// <summary>
/// Genera comprobantes de entrega en formato PDF 1.4 nativo con la estética oscura/dorada
/// de CAFÉCORE (#120d09, #1b140f, #d4a017, #8b5e34), sin dependencias externas pesadas.
/// </summary>
public sealed class ComprobantePdfService
{
    private readonly IWebHostEnvironment _env;

    public ComprobantePdfService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> GuardarComprobanteGeneradoAsync(Pedido pedido, Repartidor repartidor)
    {
        var bytes = GenerarPdfBytes(pedido, repartidor);
        var carpeta = Path.Combine(_env.WebRootPath, "comprobantes", "generados");
        Directory.CreateDirectory(carpeta);

        var codigoSeguro = SanitizarNombreArchivo(pedido.Codigo);
        var nombreArchivo = $"comprobante-{codigoSeguro}.pdf";
        var rutaFisica = Path.Combine(carpeta, nombreArchivo);

        await File.WriteAllBytesAsync(rutaFisica, bytes);
        return $"/comprobantes/generados/{nombreArchivo}";
    }

    public byte[] GenerarPdfBytes(Pedido pedido, Repartidor repartidor)
    {
        var ic = CultureInfo.InvariantCulture;
        var ops = new StringBuilder(4096);

        // 1. Fondo completo espresso oscuro (#120d09) y marco dorado (#d4a017)
        FillRect(ops, 0, 0, 595, 842, 0.071, 0.051, 0.035);
        StrokeRect(ops, 22, 22, 551, 798, 1.2, 0.831, 0.627, 0.090);
        StrokeRect(ops, 26, 26, 543, 790, 0.4, 0.545, 0.369, 0.204);

        // 2. Franja superior café tostado + dorado (encabezado de marca CAFÉCORE)
        FillRect(ops, 36, 728, 523, 78, 0.135, 0.098, 0.071);
        FillRect(ops, 36, 802, 523, 4, 0.831, 0.627, 0.090);
        StrokeRect(ops, 36, 728, 523, 78, 0.8, 0.831, 0.627, 0.090);

        DrawText(ops, "F2", 24, 52, 774, 0.961, 0.937, 0.902, "CAFÉCORE · CAFETERÍA VIRTUAL");
        DrawText(ops, "F1", 10, 52, 756, 0.831, 0.627, 0.090, "COMPROBANTE OFICIAL DE ENTREGA Y DESPACHO");
        DrawText(ops, "F1", 9, 52, 740, 0.780, 0.722, 0.647,
            $"Emitido: {DateTime.Now.ToString("dd/MM/yyyy HH:mm", ic)}   |   Modalidad: {pedido.ModalidadEntrega.ToDisplayName()}");

        // Chip de número de orden arriba a la derecha
        FillRect(ops, 392, 744, 152, 44, 0.220, 0.145, 0.086);
        StrokeRect(ops, 392, 744, 152, 44, 0.9, 0.941, 0.757, 0.294);
        DrawText(ops, "F1", 8, 404, 773, 0.831, 0.627, 0.090, "NÚMERO DE ORDEN");
        DrawText(ops, "F2", 12, 404, 755, 1.0, 1.0, 1.0, pedido.Codigo);

        double cursorY = 708;

        // 3. Panel de Datos de Entrega y Repartidor Asignado
        FillRect(ops, 36, cursorY - 108, 523, 108, 0.106, 0.078, 0.059);
        StrokeRect(ops, 36, cursorY - 108, 523, 108, 0.7, 0.545, 0.369, 0.204);
        DrawText(ops, "F2", 10, 50, cursorY - 18, 0.941, 0.757, 0.294, "DATOS DE ENTREGA Y DELIVERY ASIGNADO");

        DrawText(ops, "F2", 9.5, 50, cursorY - 38, 0.780, 0.722, 0.647, "Cliente:");
        DrawText(ops, "F1", 9.5, 145, cursorY - 38, 0.961, 0.937, 0.902,
            Truncar($"{pedido.NombreCliente}" + (string.IsNullOrWhiteSpace(pedido.TelefonoContacto) ? "" : $"  (Tel: {pedido.TelefonoContacto})"), 68));

        DrawText(ops, "F2", 9.5, 50, cursorY - 56, 0.780, 0.722, 0.647, "Dirección:");
        DrawText(ops, "F2", 10, 145, cursorY - 56, 1.0, 1.0, 1.0, Truncar(pedido.MesaODireccion, 65));

        DrawText(ops, "F2", 9.5, 50, cursorY - 74, 0.780, 0.722, 0.647, "Delivery:");
        DrawText(ops, "F1", 9.5, 145, cursorY - 74, 0.961, 0.937, 0.902,
            Truncar($"{repartidor.Codigo} - {repartidor.Nombre} ({repartidor.Vehiculo})", 68));

        DrawText(ops, "F2", 9.5, 50, cursorY - 92, 0.780, 0.722, 0.647, "Tlf Repartidor:");
        DrawText(ops, "F2", 10.5, 145, cursorY - 92, 0.941, 0.757, 0.294, repartidor.Telefono);

        cursorY -= 124;

        // 4. Cuadro de Petición Especial (ej. alérgico a las nueces)
        var peticion = string.IsNullOrWhiteSpace(pedido.PeticionEspecial)
            ? "Sin peticiones especiales registradas."
            : pedido.PeticionEspecial.Trim();

        FillRect(ops, 36, cursorY - 52, 523, 52, 0.180, 0.125, 0.055);
        StrokeRect(ops, 36, cursorY - 52, 523, 52, 0.8, 0.831, 0.627, 0.090);
        DrawText(ops, "F2", 9, 50, cursorY - 18, 0.941, 0.757, 0.294, "PETICIÓN ESPECIAL / OBSERVACIONES DE PREPARACIÓN:");
        DrawText(ops, "F1", 9.5, 50, cursorY - 36, 0.961, 0.937, 0.902, Truncar(peticion, 82));

        cursorY -= 68;

        // 5. Tabla de Items (en minúsculas y sin caracteres especiales)
        FillRect(ops, 36, cursorY - 24, 523, 24, 0.200, 0.135, 0.085);
        StrokeRect(ops, 36, cursorY - 24, 523, 24, 0.6, 0.831, 0.627, 0.090);
        DrawText(ops, "F2", 9, 50, cursorY - 16, 0.941, 0.757, 0.294, "ITEM (MINÚSCULAS)");
        DrawText(ops, "F2", 9, 330, cursorY - 16, 0.941, 0.757, 0.294, "CANT.");
        DrawText(ops, "F2", 9, 390, cursorY - 16, 0.941, 0.757, 0.294, "UNITARIO");
        DrawText(ops, "F2", 9, 475, cursorY - 16, 0.941, 0.757, 0.294, "SUBTOTAL");

        cursorY -= 24;

        var items = pedido.Detalles.Take(10).ToList();
        foreach (var detalle in items)
        {
            FillRect(ops, 36, cursorY - 22, 523, 22, 0.095, 0.070, 0.052);
            StrokeRect(ops, 36, cursorY - 22, 523, 22, 0.3, 0.35, 0.26, 0.18);

            var nombreLimpio = TextoNormalizador.NormalizarMinusculasSinEspeciales(detalle.NombreProducto);
            DrawText(ops, "F1", 9, 50, cursorY - 15, 0.961, 0.937, 0.902, Truncar(nombreLimpio, 46));
            DrawText(ops, "F1", 9, 336, cursorY - 15, 0.961, 0.937, 0.902, detalle.Cantidad.ToString(ic));
            DrawText(ops, "F1", 9, 390, cursorY - 15, 0.780, 0.722, 0.647, detalle.PrecioUnitarioCop.ToCop());
            DrawText(ops, "F2", 9, 475, cursorY - 15, 0.941, 0.757, 0.294, detalle.SubtotalFormateado);

            cursorY -= 22;
        }

        // Fila Total en COP
        FillRect(ops, 36, cursorY - 30, 523, 30, 0.165, 0.115, 0.075);
        StrokeRect(ops, 36, cursorY - 30, 523, 30, 0.8, 0.831, 0.627, 0.090);
        DrawText(ops, "F2", 11, 50, cursorY - 19, 0.961, 0.937, 0.902,
            $"MÉTODO REGISTRADO: {pedido.MetodoPago.ToDisplayName().ToUpperInvariant()}");
        DrawText(ops, "F2", 12, 390, cursorY - 19, 0.941, 0.757, 0.294, $"TOTAL: {pedido.TotalFormateado}");

        cursorY -= 48;

        // 6. Bloque Condicional Principal exigido por negocio (PAGA vs NO PAGA / CONTRA-ENTREGA)
        if (pedido.PagoConfirmado)
        {
            // Orden PAGA: Número de orden, dirección, tlf del repartidor y "Gracias por su compra"
            FillRect(ops, 36, cursorY - 108, 523, 108, 0.086, 0.245, 0.155);
            StrokeRect(ops, 36, cursorY - 108, 523, 108, 1.4, 0.608, 0.824, 0.478);

            DrawText(ops, "F2", 13, 52, cursorY - 24, 0.608, 0.824, 0.478,
                "ESTADO: PAGO CONFIRMADO");
            DrawText(ops, "F1", 10, 52, cursorY - 44, 0.961, 0.937, 0.902,
                $"Número de orden: {pedido.Codigo}   |   Tlf del repartidor: {repartidor.Telefono}");
            DrawText(ops, "F1", 10, 52, cursorY - 62, 0.961, 0.937, 0.902,
                Truncar($"Dirección de entrega: {pedido.MesaODireccion}", 76));
            DrawText(ops, "F2", 16, 52, cursorY - 90, 0.941, 0.757, 0.294,
                "¡GRACIAS POR SU COMPRA!");
        }
        else
        {
            // Orden NO PAGA: "pago contra-entrega , pendiente **** cop"
            FillRect(ops, 36, cursorY - 108, 523, 108, 0.340, 0.086, 0.110);
            StrokeRect(ops, 36, cursorY - 108, 523, 108, 1.4, 0.941, 0.757, 0.294);

            DrawText(ops, "F2", 15, 52, cursorY - 26, 0.941, 0.757, 0.294,
                $"PAGO CONTRA-ENTREGA , PENDIENTE {pedido.TotalFormateado}");
            DrawText(ops, "F1", 10, 52, cursorY - 50, 0.961, 0.937, 0.902,
                $"Número de orden: {pedido.Codigo}   |   Tlf del repartidor: {repartidor.Telefono}");
            DrawText(ops, "F1", 10, 52, cursorY - 68, 0.961, 0.937, 0.902,
                Truncar($"Dirección de entrega: {pedido.MesaODireccion}", 76));
            DrawText(ops, "F2", 10.5, 52, cursorY - 90, 1.0, 0.82, 0.82,
                $"El repartidor recaudará {pedido.TotalFormateado} al momento de entregar el pedido.");
        }

        // Pie del comprobante
        DrawText(ops, "F1", 8.5, 52, 42, 0.62, 0.56, 0.49,
            "CAFÉCORE · Cafetería Virtual Colombiana · Documento generado automáticamente al asignar delivery.");

        return EnsamblarDocumentoPdf(ops.ToString());
    }

    private static void FillRect(StringBuilder sb, double x, double y, double w, double h, double r, double g, double b)
    {
        var ic = CultureInfo.InvariantCulture;
        sb.AppendFormat(ic, "{0:0.###} {1:0.###} {2:0.###} rg {3:0.##} {4:0.##} {5:0.##} {6:0.##} re f\n", r, g, b, x, y, w, h);
    }

    private static void StrokeRect(StringBuilder sb, double x, double y, double w, double h, double lineWidth, double r, double g, double b)
    {
        var ic = CultureInfo.InvariantCulture;
        sb.AppendFormat(ic, "{0:0.##} w {1:0.###} {2:0.###} {3:0.###} RG {4:0.##} {5:0.##} {6:0.##} {7:0.##} re S\n", lineWidth, r, g, b, x, y, w, h);
    }

    private static void DrawText(StringBuilder sb, string fontAlias, double fontSize, double x, double y, double r, double g, double b, string text)
    {
        var ic = CultureInfo.InvariantCulture;
        var escaped = EscaparTextoPdf(text);
        sb.AppendFormat(ic, "BT /{0} {1:0.##} Tf {2:0.###} {3:0.###} {4:0.###} rg {5:0.##} {6:0.##} Td ({7}) Tj ET\n",
            fontAlias, fontSize, r, g, b, x, y, escaped);
    }

    private static string EscaparTextoPdf(string texto)
    {
        var sb = new StringBuilder(texto.Length + 8);
        foreach (var ch in texto)
        {
            var c = ch > 255 ? '-' : ch;
            if (c == '\\' || c == '(' || c == ')')
            {
                sb.Append('\\');
            }
            sb.Append(c);
        }
        return sb.ToString();
    }

    private static string Truncar(string texto, int max)
    {
        if (string.IsNullOrEmpty(texto) || texto.Length <= max)
        {
            return texto;
        }
        return texto[..(max - 3)] + "...";
    }

    private static string SanitizarNombreArchivo(string codigo)
    {
        var limpio = new StringBuilder(codigo.Length);
        foreach (var c in codigo)
        {
            if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
            {
                limpio.Append(c);
            }
        }
        return limpio.Length > 0 ? limpio.ToString() : "orden";
    }

    private static byte[] EnsamblarDocumentoPdf(string contentStream)
    {
        var enc = Encoding.Latin1;
        var streamBytes = enc.GetBytes(contentStream);

        using var ms = new MemoryStream();
        void WriteAscii(string s)
        {
            var b = enc.GetBytes(s);
            ms.Write(b, 0, b.Length);
        }

        WriteAscii("%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");

        var offsets = new long[6];

        // 1: Catalog
        offsets[1] = ms.Position;
        WriteAscii("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

        // 2: Pages
        offsets[2] = ms.Position;
        WriteAscii("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

        // 3: Page (A4 595 x 842)
        offsets[3] = ms.Position;
        WriteAscii("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>\nendobj\n");

        // 4: Font Helvetica (WinAnsiEncoding para acentos en español)
        offsets[4] = ms.Position;
        WriteAscii("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n");

        // 5: Font Helvetica-Bold
        offsets[5] = ms.Position;
        WriteAscii("5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n");

        // 6: Content stream
        var offset6 = ms.Position;
        WriteAscii($"6 0 obj\n<< /Length {streamBytes.Length} >>\nstream\n");
        ms.Write(streamBytes, 0, streamBytes.Length);
        WriteAscii("\nendstream\nendobj\n");

        var xrefOffset = ms.Position;
        WriteAscii("xref\n0 7\n");
        WriteAscii("0000000000 65535 f \n");
        for (int i = 1; i <= 5; i++)
        {
            WriteAscii($"{offsets[i]:D10} 00000 n \n");
        }
        WriteAscii($"{offset6:D10} 00000 n \n");

        WriteAscii($"trailer\n<< /Size 7 /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
        return ms.ToArray();
    }
}
