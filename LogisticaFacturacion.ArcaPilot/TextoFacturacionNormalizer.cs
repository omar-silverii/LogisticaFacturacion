using System.Text;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class TextoFacturacionNormalizer
    {
        public static string Normalizar(string nombreCampo, string valor)
        {
            TextoFacturacionValidator.Validar(nombreCampo, valor);
            if (valor == null) return null;

            string normalizado = valor.Normalize(NormalizationForm.FormC);
            TextoFacturacionValidator.Validar(nombreCampo, normalizado);
            return normalizado;
        }
    }
}
