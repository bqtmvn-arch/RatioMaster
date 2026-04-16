namespace RatioMaster_source
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Text;

    using BitTorrent;

    internal class TrackerResponse
    {
        internal bool doRedirect;
        internal string RedirectionURL;
        internal bool response_status_302;

        private bool chunkedEncoding;

        internal string Body            { get; private set; }
        internal string Charset         { get; private set; }
        internal string ContentEncoding { get; private set; }
        internal ValueDictionary Dict   { get; private set; }
        internal string Headers         { get; private set; }

        internal TrackerResponse(MemoryStream responseStream)
        {
            Headers         = string.Empty;
            Body            = string.Empty;
            ContentEncoding = string.Empty;
            Charset         = string.Empty;
            RedirectionURL  = string.Empty;

            responseStream.Position = 0;
            byte[] raw = responseStream.ToArray();

            // 1. Separer headers / body en binaire (chercher \r\n\r\n)
            int headerEnd = FindHeaderEnd(raw);
            if (headerEnd < 0)
            {
                Body = Encoding.UTF8.GetString(raw);
                return;
            }

            byte[] headerBytes = new byte[headerEnd];
            Array.Copy(raw, 0, headerBytes, 0, headerEnd);
            byte[] bodyBytes = new byte[raw.Length - headerEnd - 4];
            Array.Copy(raw, headerEnd + 4, bodyBytes, 0, bodyBytes.Length);

            Headers = Encoding.ASCII.GetString(headerBytes);

            // 2. Parser les headers
            string[] lines = Headers.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                if (line.IndexOf("302 Found", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    response_status_302 = true;
                }
                else if (line.StartsWith("Location:", StringComparison.OrdinalIgnoreCase))
                {
                    RedirectionURL = line.Substring("Location:".Length).Trim();
                }
                else if (line.StartsWith("Content-Encoding:", StringComparison.OrdinalIgnoreCase))
                {
                    ContentEncoding = line.Substring("Content-Encoding:".Length).Trim().ToLower();
                }
                else if (line.IndexOf("charset=", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    int idx = line.IndexOf("charset=", StringComparison.OrdinalIgnoreCase);
                    Charset = line.Substring(idx + 8).Trim().ToLower();
                }
                else if (line.IndexOf("Transfer-Encoding: chunked", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    chunkedEncoding = true;
                }
            }

            if (response_status_302 && RedirectionURL != string.Empty)
            {
                doRedirect = true;
                return;
            }

            // 3. Decoder le body (chunked si necessaire)
            byte[] decoded = chunkedEncoding ? DecodeChunked(bodyBytes) : bodyBytes;

            // 4. Decompresser gzip si necessaire
            byte[] decompressed = DecompressIfNeeded(decoded);

            // 5. Parser le BEncode
            using (var ms = new MemoryStream(decompressed))
            {
                ms.Position = 0;
                Dict = ParseBEncodeDict(ms);
                ms.Position = 0;
                Body = Encoding.UTF8.GetString(decompressed);
            }
        }

        private static int FindHeaderEnd(byte[] data)
        {
            for (int i = 0; i < data.Length - 3; i++)
            {
                if (data[i] == 0x0D && data[i+1] == 0x0A &&
                    data[i+2] == 0x0D && data[i+3] == 0x0A)
                    return i;
            }
            return -1;
        }

        private static byte[] DecodeChunked(byte[] chunked)
        {
            var result = new MemoryStream();
            int pos = 0;
            while (pos < chunked.Length)
            {
                int lineEnd = IndexOf(chunked, new byte[] { 0x0D, 0x0A }, pos);
                if (lineEnd < 0) break;
                string sizeLine = Encoding.ASCII.GetString(chunked, pos, lineEnd - pos).Trim();
                int semi = sizeLine.IndexOf(';');
                if (semi >= 0) sizeLine = sizeLine.Substring(0, semi);
                int chunkSize;
                if (!int.TryParse(sizeLine, System.Globalization.NumberStyles.HexNumber, null, out chunkSize))
                    break;
                if (chunkSize == 0) break;
                pos = lineEnd + 2;
                if (pos + chunkSize > chunked.Length) break;
                result.Write(chunked, pos, chunkSize);
                pos += chunkSize + 2;
            }
            return result.ToArray();
        }

        private static int IndexOf(byte[] data, byte[] pattern, int start)
        {
            for (int i = start; i <= data.Length - pattern.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < pattern.Length; j++)
                    if (data[i+j] != pattern[j]) { found = false; break; }
                if (found) return i;
            }
            return -1;
        }

        private byte[] DecompressIfNeeded(byte[] data)
        {
            if (ContentEncoding != "gzip" && ContentEncoding != "x-gzip")
                return data;
            try
            {
                using (var compressed = new MemoryStream(data))
                using (var gz = new GZipStream(compressed, CompressionMode.Decompress))
                using (var output = new MemoryStream())
                {
                    gz.CopyTo(output);
                    return output.ToArray();
                }
            }
            catch
            {
                return data;
            }
        }

        private ValueDictionary ParseBEncodeDict(MemoryStream ms)
        {
            try
            {
                return (ValueDictionary)BEncode.Parse(ms);
            }
            catch (Exception ex)
            {
                Console.Write(ex.StackTrace);
                return null;
            }
        }
    }
}
