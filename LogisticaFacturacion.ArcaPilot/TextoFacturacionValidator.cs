using System;
using System.Globalization;
using System.Xml;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class TextoFacturacionValidator
    {
        public static void Validar(string nombreCampo, string valor)
        {
            if (valor == null) return;

            try
            {
                XmlConvert.VerifyXmlChars(valor);
            }
            catch (XmlException)
            {
                for (int posicion = 0; posicion < valor.Length; posicion++)
                {
                    char caracter = valor[posicion];
                    if (XmlConvert.IsXmlChar(caracter)) continue;
                    if (char.IsHighSurrogate(caracter) && posicion + 1 < valor.Length &&
                        char.IsSurrogatePair(caracter, valor[posicion + 1]))
                    {
                        posicion++;
                        continue;
                    }

                    throw new TextoFacturacionInvalidoException(nombreCampo, caracter, posicion);
                }

                throw new InvalidOperationException("El campo '" + nombreCampo + "' contiene texto no válido.");
            }
        }
    }

    internal sealed class TextoFacturacionInvalidoException : InvalidOperationException
    {
        public TextoFacturacionInvalidoException(string campo, int codigoUnicode, int posicion)
            : base(string.Format(CultureInfo.InvariantCulture,
                "El campo '{0}' contiene un carácter no permitido (U+{1:X4}) en la posición {2}.",
                campo, codigoUnicode, posicion))
        {
            Campo = campo;
            CodigoUnicode = codigoUnicode;
            Posicion = posicion;
        }

        public string Campo { get; private set; }
        public int CodigoUnicode { get; private set; }
        public int Posicion { get; private set; }
    }
}
