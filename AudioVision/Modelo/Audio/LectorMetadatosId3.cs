using System.Text;

namespace AudioVision.Modelo.Audio
{
    /// <summary>
    /// Contenedor inmutable de metadatos musicales y carátula extraídos de un archivo de audio.
    /// </summary>
    public sealed class MetadatosAudio
    {
        public string StrTitulo { get; init; } = string.Empty;
        public string StrArtista { get; init; } = string.Empty;
        public string StrAlbum { get; init; } = string.Empty;
        public byte[]? ArrBytesCaratula { get; init; }
    }

    /// <summary>
    /// Lector propio en C# puro para etiquetas ID3v2 (v2.2, v2.3, v2.4), ID3v1 y bloques RIFF INFO (WAV),
    /// incluyendo extracción de carátula embebida (frames APIC / PIC) sin bibliotecas externas.
    /// </summary>
    public static class LectorMetadatosId3
    {
        private const int IntLimiteTamanoEtiqueta = 16 * 1024 * 1024;

        public static MetadatosAudio LeerDesdeArchivo(string strRutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(strRutaArchivo) || !File.Exists(strRutaArchivo))
            {
                return new MetadatosAudio();
            }

            try
            {
                using FileStream objFlujo = new FileStream(strRutaArchivo, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                return LeerDesdeFlujo(objFlujo);
            }
            catch
            {
                return new MetadatosAudio();
            }
        }

        public static MetadatosAudio LeerDesdeFlujo(Stream objFlujo)
        {
            ArgumentNullException.ThrowIfNull(objFlujo);

            if (!objFlujo.CanRead || objFlujo.Length < 10)
            {
                return new MetadatosAudio();
            }

            string strTitulo = string.Empty;
            string strArtista = string.Empty;
            string strArtistaRespaldo = string.Empty;
            string strAlbum = string.Empty;
            byte[]? arrCaratulaPreferida = null;
            byte[]? arrCaratulaAlternativa = null;

            try
            {
                objFlujo.Position = 0;
                Span<byte> arrCabecera = stackalloc byte[10];
                int intLeidos = LeerExacto(objFlujo, arrCabecera);

                if (intLeidos == 10 && arrCabecera[0] == (byte)'I' && arrCabecera[1] == (byte)'D' && arrCabecera[2] == (byte)'3')
                {
                    int intVersionMayor = arrCabecera[3];
                    byte byBanderas = arrCabecera[5];
                    int intTamanoEtiqueta = LeerEnteroSynchsafe(arrCabecera.Slice(6, 4));
                    int intBytesPorLeer = (int)Math.Min(intTamanoEtiqueta, Math.Min(IntLimiteTamanoEtiqueta, objFlujo.Length - 10));

                    if (intBytesPorLeer > 0 && intVersionMayor is >= 2 and <= 4)
                    {
                        byte[] arrCuerpo = new byte[intBytesPorLeer];
                        int intCuerpoLeido = LeerExacto(objFlujo, arrCuerpo);
                        if (intCuerpoLeido < arrCuerpo.Length)
                        {
                            Array.Resize(ref arrCuerpo, intCuerpoLeido);
                        }

                        if ((byBanderas & 0x80) != 0 && intVersionMayor <= 3)
                        {
                            arrCuerpo = RevertirDesincronizacion(arrCuerpo);
                        }

                        int intPosicion = 0;
                        if ((byBanderas & 0x40) != 0 && intVersionMayor >= 3 && arrCuerpo.Length >= 4)
                        {
                            int intTamExt = intVersionMayor == 4
                                ? LeerEnteroSynchsafe(arrCuerpo.AsSpan(0, 4))
                                : LeerEnteroBigEndian(arrCuerpo.AsSpan(0, 4));
                            intPosicion = intVersionMayor == 4 ? Math.Max(4, intTamExt) : 4 + Math.Max(0, intTamExt);
                        }

                        if (intVersionMayor == 2)
                        {
                            ProcesarFramesV22(
                                arrCuerpo,
                                intPosicion,
                                ref strTitulo,
                                ref strArtista,
                                ref strArtistaRespaldo,
                                ref strAlbum,
                                ref arrCaratulaPreferida,
                                ref arrCaratulaAlternativa);
                        }
                        else
                        {
                            ProcesarFramesV23V24(
                                arrCuerpo,
                                intPosicion,
                                intVersionMayor,
                                ref strTitulo,
                                ref strArtista,
                                ref strArtistaRespaldo,
                                ref strAlbum,
                                ref arrCaratulaPreferida,
                                ref arrCaratulaAlternativa);
                        }
                    }
                }
                else if (intLeidos >= 4 && arrCabecera[0] == (byte)'R' && arrCabecera[1] == (byte)'I' && arrCabecera[2] == (byte)'F' && arrCabecera[3] == (byte)'F')
                {
                    LeerRiffInfoWav(objFlujo, ref strTitulo, ref strArtista, ref strAlbum);
                }

                if (string.IsNullOrWhiteSpace(strArtista) && !string.IsNullOrWhiteSpace(strArtistaRespaldo))
                {
                    strArtista = strArtistaRespaldo;
                }

                // Respaldo ID3v1 al final del archivo si faltan textos
                if (objFlujo.CanSeek && objFlujo.Length >= 128 &&
                    (string.IsNullOrWhiteSpace(strTitulo) || string.IsNullOrWhiteSpace(strArtista) || string.IsNullOrWhiteSpace(strAlbum)))
                {
                    LeerRespaldoId3v1(objFlujo, ref strTitulo, ref strArtista, ref strAlbum);
                }
            }
            catch
            {
                // Si la etiqueta tiene bytes corruptos, devolvemos lo que se haya logrado extraer sin fallar.
            }

            return new MetadatosAudio
            {
                StrTitulo = LimpiarTexto(strTitulo),
                StrArtista = LimpiarTexto(strArtista),
                StrAlbum = LimpiarTexto(strAlbum),
                ArrBytesCaratula = arrCaratulaPreferida ?? arrCaratulaAlternativa
            };
        }

        private static void ProcesarFramesV22(
            byte[] arrCuerpo,
            int intInicio,
            ref string strTitulo,
            ref string strArtista,
            ref string strArtistaRespaldo,
            ref string strAlbum,
            ref byte[]? arrCaratulaPreferida,
            ref byte[]? arrCaratulaAlternativa)
        {
            int intPos = intInicio;
            while (intPos + 6 <= arrCuerpo.Length)
            {
                if (arrCuerpo[intPos] == 0)
                {
                    break;
                }

                string strId = Encoding.ASCII.GetString(arrCuerpo, intPos, 3);
                int intTamFrame = (arrCuerpo[intPos + 3] << 16) | (arrCuerpo[intPos + 4] << 8) | arrCuerpo[intPos + 5];
                intPos += 6;

                if (intTamFrame <= 0 || intPos + intTamFrame > arrCuerpo.Length)
                {
                    break;
                }

                ReadOnlySpan<byte> spnDatos = arrCuerpo.AsSpan(intPos, intTamFrame);
                switch (strId)
                {
                    case "TT2":
                        if (string.IsNullOrWhiteSpace(strTitulo)) strTitulo = DecodificarTextoId3(spnDatos);
                        break;
                    case "TP1":
                        if (string.IsNullOrWhiteSpace(strArtista)) strArtista = DecodificarTextoId3(spnDatos);
                        break;
                    case "TP2":
                        if (string.IsNullOrWhiteSpace(strArtistaRespaldo)) strArtistaRespaldo = DecodificarTextoId3(spnDatos);
                        break;
                    case "TAL":
                        if (string.IsNullOrWhiteSpace(strAlbum)) strAlbum = DecodificarTextoId3(spnDatos);
                        break;
                    case "PIC":
                        byte[]? arrImg = ExtraerImagenPicV22(spnDatos, out byte byTipo);
                        if (arrImg is not null)
                        {
                            if (byTipo == 0x03 && arrCaratulaPreferida is null) arrCaratulaPreferida = arrImg;
                            else arrCaratulaAlternativa ??= arrImg;
                        }
                        break;
                }

                intPos += intTamFrame;
            }
        }

        private static void ProcesarFramesV23V24(
            byte[] arrCuerpo,
            int intInicio,
            int intVersionMayor,
            ref string strTitulo,
            ref string strArtista,
            ref string strArtistaRespaldo,
            ref string strAlbum,
            ref byte[]? arrCaratulaPreferida,
            ref byte[]? arrCaratulaAlternativa)
        {
            int intPos = intInicio;
            while (intPos + 10 <= arrCuerpo.Length)
            {
                if (arrCuerpo[intPos] == 0)
                {
                    break;
                }

                if (!EsIdentificadorFrameValido(arrCuerpo.AsSpan(intPos, 4)))
                {
                    break;
                }

                string strId = Encoding.ASCII.GetString(arrCuerpo, intPos, 4);
                ReadOnlySpan<byte> spnTam = arrCuerpo.AsSpan(intPos + 4, 4);
                int intTamFrame = (intVersionMayor == 4 && EsSynchsafeValido(spnTam))
                    ? LeerEnteroSynchsafe(spnTam)
                    : LeerEnteroBigEndian(spnTam);

                byte byFlagsFormato = arrCuerpo[intPos + 9];
                intPos += 10;

                if (intTamFrame <= 0 || intPos + intTamFrame > arrCuerpo.Length)
                {
                    break;
                }

                ReadOnlySpan<byte> spnDatos = arrCuerpo.AsSpan(intPos, intTamFrame);
                byte[]? arrTempDesinc = null;

                if (intVersionMayor == 4)
                {
                    if ((byFlagsFormato & 0x01) != 0 && spnDatos.Length > 4)
                    {
                        spnDatos = spnDatos.Slice(4);
                    }

                    if ((byFlagsFormato & 0x02) != 0)
                    {
                        arrTempDesinc = RevertirDesincronizacion(spnDatos);
                        spnDatos = arrTempDesinc;
                    }
                }

                switch (strId)
                {
                    case "TIT2":
                        if (string.IsNullOrWhiteSpace(strTitulo)) strTitulo = DecodificarTextoId3(spnDatos);
                        break;
                    case "TPE1":
                        if (string.IsNullOrWhiteSpace(strArtista)) strArtista = DecodificarTextoId3(spnDatos);
                        break;
                    case "TPE2":
                        if (string.IsNullOrWhiteSpace(strArtistaRespaldo)) strArtistaRespaldo = DecodificarTextoId3(spnDatos);
                        break;
                    case "TALB":
                        if (string.IsNullOrWhiteSpace(strAlbum)) strAlbum = DecodificarTextoId3(spnDatos);
                        break;
                    case "APIC":
                        byte[]? arrImg = ExtraerImagenApic(spnDatos, out byte byTipo);
                        if (arrImg is not null)
                        {
                            if (byTipo == 0x03 && arrCaratulaPreferida is null) arrCaratulaPreferida = arrImg;
                            else arrCaratulaAlternativa ??= arrImg;
                        }
                        break;
                }

                intPos += intTamFrame;
            }
        }

        private static string DecodificarTextoId3(ReadOnlySpan<byte> spnDatos)
        {
            if (spnDatos.Length <= 1)
            {
                return string.Empty;
            }

            byte byCodificacion = spnDatos[0];
            ReadOnlySpan<byte> spnTexto = spnDatos.Slice(1);

            string strCrudo = byCodificacion switch
            {
                0 => Encoding.Latin1.GetString(spnTexto),
                1 => DecodificarUtf16ConBom(spnTexto),
                2 => Encoding.BigEndianUnicode.GetString(spnTexto),
                3 => Encoding.UTF8.GetString(spnTexto),
                _ => Encoding.UTF8.GetString(spnTexto)
            };

            int intFinNulo = strCrudo.IndexOf('\0');
            if (intFinNulo >= 0)
            {
                strCrudo = strCrudo.Substring(0, intFinNulo);
            }

            return LimpiarTexto(strCrudo);
        }

        private static string DecodificarUtf16ConBom(ReadOnlySpan<byte> spnTexto)
        {
            if (spnTexto.Length >= 2)
            {
                if (spnTexto[0] == 0xFF && spnTexto[1] == 0xFE)
                {
                    return Encoding.Unicode.GetString(spnTexto.Slice(2));
                }

                if (spnTexto[0] == 0xFE && spnTexto[1] == 0xFF)
                {
                    return Encoding.BigEndianUnicode.GetString(spnTexto.Slice(2));
                }
            }

            return Encoding.Unicode.GetString(spnTexto);
        }

        private static byte[]? ExtraerImagenApic(ReadOnlySpan<byte> spnDatos, out byte byTipoImagen)
        {
            byTipoImagen = 0;
            if (spnDatos.Length < 16)
            {
                return null;
            }

            byte byCodificacion = spnDatos[0];
            int intIdx = 1;

            // Saltar MIME type terminado en 0x00
            while (intIdx < spnDatos.Length && spnDatos[intIdx] != 0)
            {
                intIdx++;
            }

            intIdx++; // Saltar el 0x00 del MIME
            if (intIdx >= spnDatos.Length)
            {
                return null;
            }

            byTipoImagen = spnDatos[intIdx];
            intIdx++;

            // Saltar descripción terminada en nulo (1 byte o 2 bytes según codificación)
            if (byCodificacion is 1 or 2)
            {
                while (intIdx + 1 < spnDatos.Length && !(spnDatos[intIdx] == 0 && spnDatos[intIdx + 1] == 0))
                {
                    intIdx += 2;
                }

                intIdx += 2;
            }
            else
            {
                while (intIdx < spnDatos.Length && spnDatos[intIdx] != 0)
                {
                    intIdx++;
                }

                intIdx++;
            }

            if (intIdx >= spnDatos.Length)
            {
                return null;
            }

            ReadOnlySpan<byte> spnCandidato = spnDatos.Slice(intIdx);
            return ExtraerBytesImagenVerificados(spnCandidato, spnDatos);
        }

        private static byte[]? ExtraerImagenPicV22(ReadOnlySpan<byte> spnDatos, out byte byTipoImagen)
        {
            byTipoImagen = 0;
            if (spnDatos.Length < 16)
            {
                return null;
            }

            byte byCodificacion = spnDatos[0];
            byTipoImagen = spnDatos[4];
            int intIdx = 5;

            if (byCodificacion is 1 or 2)
            {
                while (intIdx + 1 < spnDatos.Length && !(spnDatos[intIdx] == 0 && spnDatos[intIdx + 1] == 0))
                {
                    intIdx += 2;
                }

                intIdx += 2;
            }
            else
            {
                while (intIdx < spnDatos.Length && spnDatos[intIdx] != 0)
                {
                    intIdx++;
                }

                intIdx++;
            }

            if (intIdx >= spnDatos.Length)
            {
                return null;
            }

            return ExtraerBytesImagenVerificados(spnDatos.Slice(intIdx), spnDatos);
        }

        private static byte[]? ExtraerBytesImagenVerificados(ReadOnlySpan<byte> spnCandidato, ReadOnlySpan<byte> spnCompleto)
        {
            // Quitar posibles ceros de relleno iniciales
            int intOffset = 0;
            while (intOffset < spnCandidato.Length && spnCandidato[intOffset] == 0)
            {
                intOffset++;
            }

            ReadOnlySpan<byte> spnLimpio = spnCandidato.Slice(intOffset);
            if (TieneFirmaImagenConocida(spnLimpio))
            {
                return spnLimpio.ToArray();
            }

            // Respaldo: buscar firma JPEG o PNG dentro del frame por si el codificador desalineó la descripción
            int intInicioFirma = BuscarFirmaImagen(spnCompleto);
            if (intInicioFirma >= 0 && spnCompleto.Length - intInicioFirma >= 16)
            {
                return spnCompleto.Slice(intInicioFirma).ToArray();
            }

            return null;
        }

        private static bool TieneFirmaImagenConocida(ReadOnlySpan<byte> spn)
        {
            if (spn.Length < 12)
            {
                return false;
            }

            // JPEG: FF D8 FF
            if (spn[0] == 0xFF && spn[1] == 0xD8 && spn[2] == 0xFF)
            {
                return true;
            }

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (spn[0] == 0x89 && spn[1] == 0x50 && spn[2] == 0x4E && spn[3] == 0x47)
            {
                return true;
            }

            // BMP: 42 4D
            if (spn[0] == 0x42 && spn[1] == 0x4D)
            {
                return true;
            }

            // GIF: 47 49 46 38
            if (spn[0] == 0x47 && spn[1] == 0x49 && spn[2] == 0x46 && spn[3] == 0x38)
            {
                return true;
            }

            return false;
        }

        private static int BuscarFirmaImagen(ReadOnlySpan<byte> spn)
        {
            int intMaxBusqueda = Math.Min(spn.Length - 4, 512);
            for (int intI = 4; intI <= intMaxBusqueda; intI++)
            {
                if (spn[intI] == 0xFF && spn[intI + 1] == 0xD8 && spn[intI + 2] == 0xFF)
                {
                    return intI;
                }

                if (spn[intI] == 0x89 && spn[intI + 1] == 0x50 && spn[intI + 2] == 0x4E && spn[intI + 3] == 0x47)
                {
                    return intI;
                }
            }

            return -1;
        }

        private static void LeerRespaldoId3v1(Stream objFlujo, ref string strTitulo, ref string strArtista, ref string strAlbum)
        {
            objFlujo.Position = objFlujo.Length - 128;
            Span<byte> spnV1 = stackalloc byte[128];
            if (LeerExacto(objFlujo, spnV1) != 128)
            {
                return;
            }

            if (spnV1[0] != (byte)'T' || spnV1[1] != (byte)'A' || spnV1[2] != (byte)'G')
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(strTitulo))
            {
                strTitulo = LimpiarCampoFijoLatin1(spnV1.Slice(3, 30));
            }

            if (string.IsNullOrWhiteSpace(strArtista))
            {
                strArtista = LimpiarCampoFijoLatin1(spnV1.Slice(33, 30));
            }

            if (string.IsNullOrWhiteSpace(strAlbum))
            {
                strAlbum = LimpiarCampoFijoLatin1(spnV1.Slice(63, 30));
            }
        }

        private static void LeerRiffInfoWav(Stream objFlujo, ref string strTitulo, ref string strArtista, ref string strAlbum)
        {
            if (!objFlujo.CanSeek || objFlujo.Length < 20)
            {
                return;
            }

            objFlujo.Position = 12;
            Span<byte> spnChunk = stackalloc byte[8];
            Span<byte> spnTipoLista = stackalloc byte[4];
            while (objFlujo.Position + 8 <= objFlujo.Length)
            {
                if (LeerExacto(objFlujo, spnChunk) != 8)
                {
                    break;
                }

                string strChunkId = Encoding.ASCII.GetString(spnChunk.Slice(0, 4));
                uint uiTamChunk = BitConverter.ToUInt32(spnChunk.Slice(4, 4));
                long lngFinChunk = objFlujo.Position + uiTamChunk + (uiTamChunk % 2);

                if (strChunkId == "LIST" && uiTamChunk >= 4 && objFlujo.Position + uiTamChunk <= objFlujo.Length)
                {
                    if (LeerExacto(objFlujo, spnTipoLista) == 4 && Encoding.ASCII.GetString(spnTipoLista) == "INFO")
                    {
                        int intRestante = (int)Math.Min(uiTamChunk - 4, 65536);
                        byte[] arrInfo = new byte[intRestante];
                        int intLeido = LeerExacto(objFlujo, arrInfo);
                        int intPos = 0;
                        while (intPos + 8 <= intLeido)
                        {
                            string strSubId = Encoding.ASCII.GetString(arrInfo, intPos, 4);
                            int intSubTam = BitConverter.ToInt32(arrInfo, intPos + 4);
                            intPos += 8;
                            if (intSubTam <= 0 || intPos + intSubTam > intLeido)
                            {
                                break;
                            }

                            string strVal = LimpiarCampoFijoLatin1(arrInfo.AsSpan(intPos, intSubTam));
                            if (strSubId == "INAM" && string.IsNullOrWhiteSpace(strTitulo)) strTitulo = strVal;
                            else if (strSubId == "IART" && string.IsNullOrWhiteSpace(strArtista)) strArtista = strVal;
                            else if (strSubId == "IPRD" && string.IsNullOrWhiteSpace(strAlbum)) strAlbum = strVal;

                            intPos += intSubTam + (intSubTam % 2);
                        }
                    }
                }

                if (lngFinChunk <= objFlujo.Position || lngFinChunk > objFlujo.Length)
                {
                    break;
                }

                objFlujo.Position = lngFinChunk;
            }
        }

        private static string LimpiarCampoFijoLatin1(ReadOnlySpan<byte> spn)
        {
            int intLen = spn.IndexOf((byte)0);
            if (intLen < 0)
            {
                intLen = spn.Length;
            }

            return LimpiarTexto(Encoding.Latin1.GetString(spn.Slice(0, intLen)));
        }

        private static string LimpiarTexto(string strValor)
        {
            return string.IsNullOrWhiteSpace(strValor)
                ? string.Empty
                : strValor.Trim().Trim('\0').Trim();
        }

        private static bool EsIdentificadorFrameValido(ReadOnlySpan<byte> spnId)
        {
            for (int intI = 0; intI < spnId.Length; intI++)
            {
                byte by = spnId[intI];
                bool blnValido = (by >= (byte)'A' && by <= (byte)'Z') || (by >= (byte)'0' && by <= (byte)'9');
                if (!blnValido)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool EsSynchsafeValido(ReadOnlySpan<byte> spn)
        {
            return (spn[0] & 0x80) == 0 && (spn[1] & 0x80) == 0 && (spn[2] & 0x80) == 0 && (spn[3] & 0x80) == 0;
        }

        private static int LeerEnteroSynchsafe(ReadOnlySpan<byte> spn)
        {
            return ((spn[0] & 0x7F) << 21)
                 | ((spn[1] & 0x7F) << 14)
                 | ((spn[2] & 0x7F) << 7)
                 | (spn[3] & 0x7F);
        }

        private static int LeerEnteroBigEndian(ReadOnlySpan<byte> spn)
        {
            return (spn[0] << 24) | (spn[1] << 16) | (spn[2] << 8) | spn[3];
        }

        private static byte[] RevertirDesincronizacion(ReadOnlySpan<byte> spnEntrada)
        {
            byte[] arrSalida = new byte[spnEntrada.Length];
            int intEscritura = 0;
            for (int intI = 0; intI < spnEntrada.Length; intI++)
            {
                arrSalida[intEscritura++] = spnEntrada[intI];
                if (spnEntrada[intI] == 0xFF && intI + 1 < spnEntrada.Length && spnEntrada[intI + 1] == 0x00)
                {
                    intI++;
                }
            }

            if (intEscritura < arrSalida.Length)
            {
                Array.Resize(ref arrSalida, intEscritura);
            }

            return arrSalida;
        }

        private static int LeerExacto(Stream objFlujo, Span<byte> spnDestino)
        {
            int intTotal = 0;
            while (intTotal < spnDestino.Length)
            {
                int intLeido = objFlujo.Read(spnDestino.Slice(intTotal));
                if (intLeido <= 0)
                {
                    break;
                }

                intTotal += intLeido;
            }

            return intTotal;
        }
    }
}
