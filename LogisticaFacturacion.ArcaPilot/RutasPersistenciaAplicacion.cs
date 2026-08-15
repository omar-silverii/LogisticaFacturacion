using System;
using System.IO;

namespace LogisticaFacturacion.ArcaPilot
{
    internal static class RutasPersistenciaAplicacion
    {
        private const string NombreCacheWsaa = "wsaa-homologacion-wsfe-v1.dat";

        public static string CarpetaEmisionesPiloto
        { get { return Path.Combine(ConfiguracionSistema.Actual.RutaDatosAplicacion, "EmisionesPiloto"); } }

        public static string RutaCacheWsaa
        { get { return Path.Combine(ConfiguracionSistema.Actual.RutaDatosAplicacion, "WsaaCache", NombreCacheWsaa); } }

        public static string RutaMarcadorMigracion
        { get { return Path.Combine(ConfiguracionSistema.Actual.RutaDatosAplicacion, "migracion-localappdata-v1.ok"); } }

        public static string CarpetaLegacyEmisionesPiloto
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LogisticaFacturacion", "ArcaPilot", "EmisionesPiloto");
            }
        }

        public static string RutaLegacyCacheWsaa
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LogisticaFacturacion", "ArcaPilot", "WsaaCache", NombreCacheWsaa);
            }
        }
    }
}
