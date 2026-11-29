using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;


namespace Controller
{
public class KernelKeyMapper
    {
        private const string InputEventCodesPath = "/usr/include/linux/input-event-codes.h";

        // Guarda nombres normalizados (ej: "enter", "key_enter", "volumedown") -> código numérico
        private readonly Dictionary<string, int> _keyCodes = new(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyDictionary<string, int> KeyCodes => _keyCodes;

        public void LoadFromKernelHeader(string headerPath = InputEventCodesPath)
        {
            _keyCodes.Clear();

            if (!File.Exists(headerPath))
            {
                throw new FileNotFoundException($"No se encontró el archivo del kernel: {headerPath}");
            }

            foreach (string rawLine in File.ReadLines(headerPath))
            {
                string line = rawLine.Trim();
                if (!line.StartsWith("#define ", StringComparison.Ordinal))
                    continue;

                // Elimina comentarios al final de la línea si existen
                int commentIndex = line.IndexOf("/*", StringComparison.Ordinal);
                if (commentIndex >= 0)
                    line = line[..commentIndex].Trim();

                // Formato esperado: #define KEY_ENTER 28  o  #define KEY_VOLUMEDOWN 114
                string[] parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 3)
                    continue;

                string macroName = parts[1];
                if (!macroName.StartsWith("KEY_", StringComparison.Ordinal))
                    continue;

                if (!TryParseKernelNumber(parts[2], out int code))
                    continue;

                // Registra tanto "key_enter" como "enter" para facilitar búsquedas
                _keyCodes.TryAdd(macroName, code);

                string shortName = macroName["KEY_".Length..];
                if (!string.IsNullOrEmpty(shortName))
                {
                    _keyCodes.TryAdd(shortName, code);
                }
            }
        }

        public bool TryGetCode(string keyName, out int code)
        {
            code = 0;
            if (string.IsNullOrWhiteSpace(keyName))
                return false;

            return _keyCodes.TryGetValue(keyName.Trim(), out code);
        }

        public int GetCode(string keyName)
        {
            if (TryGetCode(keyName, out int code))
                return code;

            throw new KeyNotFoundException($"Tecla no encontrada en input-event-codes.h: '{keyName}'");
        }

        private static bool TryParseKernelNumber(string token, out int value)
        {
            token = token.Trim().Trim('(', ')');

            if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                return int.TryParse(token[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            }

            return int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
    }
}