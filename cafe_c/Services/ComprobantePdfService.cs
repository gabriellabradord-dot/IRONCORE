using System.Globalization;
using System.Text;
using CafeC.Models;

namespace CafeC.Services;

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
        var ops = new StringBuilder(6144);

        // 1. Lienzo pastel crema / avena y doble marco artesanal
        FillRect(ops, 0, 0, 595, 842, 0.980, 0.957, 0.922);
        FillRect(ops, 24, 814, 547, 4, 0.851, 0.651, 0.541);
        FillRect(ops, 24, 24, 547, 4, 0.851, 0.651, 0.541);
        StrokeRect(ops, 24, 24, 547, 794, 1.2, 0.780, 0.580, 0.420);
        StrokeRect(ops, 29, 29, 537, 784, 0.5, 0.890, 0.780, 0.690);

        // 2. Cabecera con sombra suave, logo vectorial y caja de orden sin superposición
        FillRect(ops, 41, 715, 519, 86, 0.878, 0.816, 0.753);
        FillRect(ops, 38, 718, 519, 86, 0.290, 0.184, 0.125);
        FillRect(ops, 38, 800, 519, 4, 0.839, 0.624, 0.439);
        StrokeRect(ops, 38, 718, 519, 86, 0.8, 0.580, 0.400, 0.280);

        DrawLogoCafeCore(ops, 68, 760);

        DrawText(ops, "F2", 19, 100, 773, 0.992, 0.973, 0.945, "CAFÉCORE");
        DrawText(ops, "F1", 8.5, 100, 756, 0.941, 0.796, 0.663, "CAFETERÍA & PASTELERÍA ARTESANAL");
        DrawText(ops, "F1", 8, 100, 737, 0.898, 0.824, 0.753,
            Truncar($"Emitido: {DateTime.Now.ToString("dd/MM/yyyy HH:mm", ic)}  |  {pedido.ModalidadEntrega.ToDisplayName()}", 48));

        // Tarjeta derecha de número de orden (claramente separada del título)
        FillRect(ops, 388, 733, 156, 52, 0.210, 0.130, 0.088);
        FillRect(ops, 386, 735, 156, 52, 0.992, 0.969, 0.933);
        StrokeRect(ops, 386, 735, 156, 52, 1.0, 0.839, 0.624, 0.439);
        DrawText(ops, "F2", 7.5, 398, 770, 0.627, 0.404, 0.259, "NÚMERO DE ORDEN");
        DrawText(ops, "F2", 11.5, 398, 750, 0.227, 0.141, 0.098, Truncar(pedido.Codigo, 18));

        double cursorY = 702;

        // 3. Tarjeta de entrega y repartidor
        FillRect(ops, 41, cursorY - 113, 519, 110, 0.894, 0.839, 0.780);
        FillRect(ops, 38, cursorY - 110, 519, 110, 1.0, 0.992, 0.976);
        FillRect(ops, 38, cursorY - 24, 519, 24, 0.965, 0.914, 0.863);
        StrokeRect(ops, 38, cursorY - 110, 519, 110, 0.8, 0.855, 0.745, 0.643);

        DrawText(ops, "F2", 9.5, 52, cursorY - 16, 0.310, 0.192, 0.129, "DATOS DE ENTREGA Y DELIVERY ASIGNADO");

        DrawText(ops, "F2", 9, 52, cursorY - 40, 0.560, 0.410, 0.320, "Cliente:");
        DrawText(ops, "F1", 9.5, 144, cursorY - 40, 0.227, 0.141, 0.098,
            Truncar($"{pedido.NombreCliente}" + (string.IsNullOrWhiteSpace(pedido.TelefonoContacto) ? "" : $"  (Tel: {pedido.TelefonoContacto})"), 64));

        DrawText(ops, "F2", 9, 52, cursorY - 58, 0.560, 0.410, 0.320, "Dirección:");
        DrawText(ops, "F2", 9.5, 144, cursorY - 58, 0.227, 0.141, 0.098, Truncar(pedido.MesaODireccion, 62));

        DrawText(ops, "F2", 9, 52, cursorY - 76, 0.560, 0.410, 0.320, "Delivery:");
        DrawText(ops, "F1", 9.5, 144, cursorY - 76, 0.227, 0.141, 0.098,
            Truncar($"{repartidor.Codigo} - {repartidor.Nombre} ({repartidor.Vehiculo})", 64));

        DrawText(ops, "F2", 9, 52, cursorY - 94, 0.560, 0.410, 0.320, "Tlf Repartidor:");
        DrawText(ops, "F2", 10, 144, cursorY - 94, 0.690, 0.412, 0.235, repartidor.Telefono);

        cursorY -= 126;

        // 4. Petición especial con ajuste automático a 2 líneas sin truncado brusco
        var peticion = string.IsNullOrWhiteSpace(pedido.PeticionEspecial)
            ? "Sin peticiones especiales registradas."
            : pedido.PeticionEspecial.Trim();
        var lineasPeticion = EnvolverLineas(peticion, 78, 2);
        double altoPeticion = lineasPeticion.Count > 1 ? 62 : 52;

        FillRect(ops, 41, cursorY - altoPeticion - 3, 519, altoPeticion, 0.894, 0.839, 0.780);
        FillRect(ops, 38, cursorY - altoPeticion, 519, altoPeticion, 0.996, 0.965, 0.910);
        FillRect(ops, 38, cursorY - altoPeticion, 4, altoPeticion, 0.851, 0.541, 0.549);
        StrokeRect(ops, 38, cursorY - altoPeticion, 519, altoPeticion, 0.8, 0.855, 0.745, 0.643);

        DrawText(ops, "F2", 8.5, 52, cursorY - 17, 0.627, 0.404, 0.259, "PETICIÓN ESPECIAL / OBSERVACIONES DE PREPARACIÓN:");
        for (int i = 0; i < lineasPeticion.Count; i++)
        {
            DrawText(ops, "F1", 9.5, 52, cursorY - 34 - (i * 14), 0.227, 0.141, 0.098, lineasPeticion[i]);
        }

        cursorY -= altoPeticion + 16;

        // 5. Tabla de productos (columnas bien alineadas y espaciadas)
        FillRect(ops, 41, cursorY - 27, 519, 24, 0.894, 0.839, 0.780);
        FillRect(ops, 38, cursorY - 24, 519, 24, 0.380, 0.243, 0.169);
        StrokeRect(ops, 38, cursorY - 24, 519, 24, 0.6, 0.380, 0.243, 0.169);

        DrawText(ops, "F2", 8.5, 50, cursorY - 15, 0.992, 0.973, 0.945, "ITEM (MINÚSCULAS)");
        DrawText(ops, "F2", 8.5, 325, cursorY - 15, 0.992, 0.973, 0.945, "CANT.");
        DrawText(ops, "F2", 8.5, 385, cursorY - 15, 0.992, 0.973, 0.945, "UNITARIO");
        DrawText(ops, "F2", 8.5, 472, cursorY - 15, 0.992, 0.973, 0.945, "SUBTOTAL");

        cursorY -= 24;

        var items = pedido.Detalles.Take(10).ToList();
        for (int idx = 0; idx < items.Count; idx++)
        {
            var detalle = items[idx];
            bool par = idx % 2 == 0;
            FillRect(ops, 38, cursorY - 22, 519, 22, par ? 1.0 : 0.973, par ? 0.992 : 0.945, par ? 0.976 : 0.910);
            StrokeRect(ops, 38, cursorY - 22, 519, 22, 0.4, 0.890, 0.808, 0.733);

            var nombreLimpio = TextoNormalizador.NormalizarMinusculasSinEspeciales(detalle.NombreProducto);
            DrawText(ops, "F1", 9, 50, cursorY - 15, 0.227, 0.141, 0.098, Truncar(nombreLimpio, 44));
            DrawText(ops, "F1", 9, 334, cursorY - 15, 0.227, 0.141, 0.098, detalle.Cantidad.ToString(ic));
            DrawText(ops, "F1", 9, 385, cursorY - 15, 0.450, 0.320, 0.250, detalle.PrecioUnitarioCop.ToCop());
            DrawText(ops, "F2", 9, 472, cursorY - 15, 0.627, 0.384, 0.220, detalle.SubtotalFormateado);

            cursorY -= 22;
        }

        // 6. Barra de método de pago y total (cajas separadas sin colisión posible)
        FillRect(ops, 41, cursorY - 37, 519, 34, 0.894, 0.839, 0.780);
        FillRect(ops, 38, cursorY - 34, 519, 34, 0.957, 0.902, 0.843);
        StrokeRect(ops, 38, cursorY - 34, 519, 34, 0.8, 0.816, 0.678, 0.557);

        DrawText(ops, "F2", 9.5, 50, cursorY - 21, 0.310, 0.192, 0.129,
            Truncar($"MÉTODO: {pedido.MetodoPago.ToDisplayName().ToUpperInvariant()}", 42));

        FillRect(ops, 360, cursorY - 29, 188, 24, 0.290, 0.184, 0.125);
        DrawText(ops, "F2", 10.5, 372, cursorY - 21, 0.992, 0.973, 0.945, $"TOTAL: {pedido.TotalFormateado}");

        cursorY -= 52;

        // 7. Estado del pago (Pastel Matcha o Pastel Rosa Terracota)
        if (pedido.PagoConfirmado)
        {
            FillRect(ops, 41, cursorY - 115, 519, 112, 0.840, 0.880, 0.830);
            FillRect(ops, 38, cursorY - 112, 519, 112, 0.894, 0.949, 0.898);
            FillRect(ops, 38, cursorY - 112, 5, 112, 0.310, 0.498, 0.329);
            StrokeRect(ops, 38, cursorY - 112, 519, 112, 1.2, 0.345, 0.549, 0.369);

            DrawText(ops, "F2", 13, 54, cursorY - 25, 0.180, 0.365, 0.200, "ESTADO: PAGO CONFIRMADO");
            DrawText(ops, "F1", 9.5, 54, cursorY - 47, 0.227, 0.141, 0.098,
                $"Número de orden: {pedido.Codigo}   |   Tlf del repartidor: {repartidor.Telefono}");
            DrawText(ops, "F1", 9.5, 54, cursorY - 65, 0.227, 0.141, 0.098,
                Truncar($"Dirección de entrega: {pedido.MesaODireccion}", 74));
            DrawText(ops, "F2", 15, 54, cursorY - 93, 0.627, 0.384, 0.220, "¡GRACIAS POR SU COMPRA!");
        }
        else
        {
            FillRect(ops, 41, cursorY - 115, 519, 112, 0.900, 0.820, 0.810);
            FillRect(ops, 38, cursorY - 112, 519, 112, 0.988, 0.914, 0.906);
            FillRect(ops, 38, cursorY - 112, 5, 112, 0.765, 0.380, 0.376);
            StrokeRect(ops, 38, cursorY - 112, 519, 112, 1.2, 0.765, 0.380, 0.376);

            DrawText(ops, "F2", 13.5, 54, cursorY - 26, 0.580, 0.180, 0.190,
                $"PAGO CONTRA-ENTREGA , PENDIENTE {pedido.TotalFormateado}");
            DrawText(ops, "F1", 9.5, 54, cursorY - 49, 0.227, 0.141, 0.098,
                $"Número de orden: {pedido.Codigo}   |   Tlf del repartidor: {repartidor.Telefono}");
            DrawText(ops, "F1", 9.5, 54, cursorY - 67, 0.227, 0.141, 0.098,
                Truncar($"Dirección de entrega: {pedido.MesaODireccion}", 74));
            DrawText(ops, "F2", 10, 54, cursorY - 92, 0.550, 0.220, 0.220,
                $"El repartidor recaudará {pedido.TotalFormateado} al momento de entregar el pedido.");
        }

        // 8. Pie de página centrado visualmente
        StrokeLine(ops, 48, 60, 547, 60, 0.6, 0.855, 0.745, 0.643);
        DrawText(ops, "F1", 8.5, 122, 42, 0.520, 0.380, 0.290,
            "CAFÉCORE · Cafetería & Pastelería Virtual Colombiana · Comprobante oficial de despacho.");

        return EnsamblarDocumentoPdf(ops.ToString());
    }

    private static void DrawLogoCafeCore(StringBuilder sb, double cx, double cy)
    {
        var ic = CultureInfo.InvariantCulture;

        // Sello circular crema con borde caramelo
        FillCircle(sb, cx, cy, 20, 0.992, 0.969, 0.933);
        StrokeCircle(sb, cx, cy, 20, 1.2, 0.839, 0.624, 0.439);

        // Vapor de café (2 ondas suaves)
        sb.AppendFormat(ic, "1.1 w 1 J 0.851 0.541 0.549 RG {0:0.##} {1:0.##} m {2:0.##} {3:0.##} {4:0.##} {5:0.##} {6:0.##} {7:0.##} c S\n",
            cx - 4, cy + 5, cx - 6, cy + 9, cx - 2, cy + 11, cx - 4, cy + 14);
        sb.AppendFormat(ic, "1.1 w 1 J 0.690 0.451 0.290 RG {0:0.##} {1:0.##} m {2:0.##} {3:0.##} {4:0.##} {5:0.##} {6:0.##} {7:0.##} c S\n",
            cx + 2, cy + 5, cx + 0, cy + 9, cx + 4, cy + 12, cx + 2, cy + 15);

        // Plato de pastelería
        sb.AppendFormat(ic, "0.780 0.550 0.390 rg {0:0.##} {1:0.##} {2:0.##} {3:0.##} re f\n",
            cx - 12, cy - 11, 24, 2.2);

        // Asa de la taza
        sb.AppendFormat(ic, "1.6 w 0.550 0.325 0.196 RG {0:0.##} {1:0.##} m {2:0.##} {3:0.##} {4:0.##} {5:0.##} {6:0.##} {7:0.##} c S\n",
            cx + 8, cy + 1, cx + 14, cy + 1, cx + 14, cy - 7, cx + 7, cy - 7);

        // Cuerpo de la taza
        sb.AppendFormat(ic, "0.690 0.451 0.290 rg {0:0.##} {1:0.##} m {2:0.##} {3:0.##} l {4:0.##} {5:0.##} l {6:0.##} {7:0.##} l h f\n",
            cx - 9, cy + 2, cx + 9, cy + 2, cx + 6.5, cy - 9, cx - 6.5, cy - 9);

        // Grano de café decorativo en el centro de la taza
        FillCircle(sb, cx, cy - 3.5, 2.5, 0.980, 0.940, 0.890);
    }

    private static void FillCircle(StringBuilder sb, double cx, double cy, double r, double red, double green, double blue)
    {
        var ic = CultureInfo.InvariantCulture;
        double k = r * 0.55228475;
        sb.AppendFormat(ic,
            "{0:0.###} {1:0.###} {2:0.###} rg {3:0.##} {4:0.##} m " +
            "{5:0.##} {4:0.##} {6:0.##} {7:0.##} {6:0.##} {8:0.##} c " +
            "{6:0.##} {9:0.##} {5:0.##} {10:0.##} {3:0.##} {10:0.##} c " +
            "{11:0.##} {10:0.##} {12:0.##} {9:0.##} {12:0.##} {8:0.##} c " +
            "{12:0.##} {7:0.##} {11:0.##} {4:0.##} {3:0.##} {4:0.##} c f\n",
            red, green, blue,
            cx, cy + r,
            cx + k, cx + r, cy + k, cy,
            cy - k, cy - r,
            cx - k, cx - r);
    }

    private static void StrokeCircle(StringBuilder sb, double cx, double cy, double r, double lw, double red, double green, double blue)
    {
        var ic = CultureInfo.InvariantCulture;
        double k = r * 0.55228475;
        sb.AppendFormat(ic,
            "{0:0.##} w {1:0.###} {2:0.###} {3:0.###} RG {4:0.##} {5:0.##} m " +
            "{6:0.##} {5:0.##} {7:0.##} {8:0.##} {7:0.##} {9:0.##} c " +
            "{7:0.##} {10:0.##} {6:0.##} {11:0.##} {4:0.##} {11:0.##} c " +
            "{12:0.##} {11:0.##} {13:0.##} {10:0.##} {13:0.##} {9:0.##} c " +
            "{13:0.##} {8:0.##} {12:0.##} {5:0.##} {4:0.##} {5:0.##} c S\n",
            lw, red, green, blue,
            cx, cy + r,
            cx + k, cx + r, cy + k, cy,
            cy - k, cy - r,
            cx - k, cx - r);
    }

    private static void StrokeLine(StringBuilder sb, double x1, double y1, double x2, double y2, double lineWidth, double r, double g, double b)
    {
        var ic = CultureInfo.InvariantCulture;
        sb.AppendFormat(ic, "{0:0.##} w {1:0.###} {2:0.###} {3:0.###} RG {4:0.##} {5:0.##} m {6:0.##} {7:0.##} l S\n",
            lineWidth, r, g, b, x1, y1, x2, y2);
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

    private static List<string> EnvolverLineas(string texto, int maxPorLinea, int maxLineas)
    {
        var resultado = new List<string>();
        if (string.IsNullOrWhiteSpace(texto))
        {
            return resultado;
        }

        var palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var actual = new StringBuilder();

        for (int i = 0; i < palabras.Length; i++)
        {
            var palabra = palabras[i];
            if (actual.Length == 0)
            {
                actual.Append(palabra.Length > maxPorLinea ? Truncar(palabra, maxPorLinea) : palabra);
            }
            else if (actual.Length + 1 + palabra.Length <= maxPorLinea)
            {
                actual.Append(' ').Append(palabra);
            }
            else
            {
                resultado.Add(actual.ToString());
                actual.Clear();
                if (resultado.Count == maxLineas - 1)
                {
                    var resto = string.Join(' ', palabras[i..]);
                    actual.Append(Truncar(resto, maxPorLinea));
                    break;
                }
                actual.Append(palabra.Length > maxPorLinea ? Truncar(palabra, maxPorLinea) : palabra);
            }
        }

        if (actual.Length > 0 && resultado.Count < maxLineas)
        {
            resultado.Add(Truncar(actual.ToString(), maxPorLinea));
        }

        return resultado;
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

        offsets[1] = ms.Position;
        WriteAscii("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

        offsets[2] = ms.Position;
        WriteAscii("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

        offsets[3] = ms.Position;
        WriteAscii("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>\nendobj\n");

        offsets[4] = ms.Position;
        WriteAscii("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n");

        offsets[5] = ms.Position;
        WriteAscii("5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n");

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
