using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace LogisticaFacturacion.ArcaPilot
{
    internal sealed class MigradorPersistenciaLegacy
    {
        private const string EstadoCacheMigrado = "MIGRADO";
        private const string EstadoCacheAusente = "NO_DISPONIBLE";
        private const string EstadoCacheNoReutilizable = "NO_REUTILIZABLE";
        private readonly string carpetaLegacyEmisiones;
        private readonly string carpetaDestinoEmisiones;
        private readonly string rutaLegacyCache;
        private readonly string rutaDestinoCache;
        private readonly string rutaMarcador;

        public MigradorPersistenciaLegacy()
            : this(RutasPersistenciaAplicacion.CarpetaLegacyEmisionesPiloto,
                RutasPersistenciaAplicacion.CarpetaEmisionesPiloto,
                RutasPersistenciaAplicacion.RutaLegacyCacheWsaa,
                RutasPersistenciaAplicacion.RutaCacheWsaa,
                RutasPersistenciaAplicacion.RutaMarcadorMigracion) { }

        internal MigradorPersistenciaLegacy(string carpetaLegacyEmisiones,
            string carpetaDestinoEmisiones, string rutaLegacyCache,
            string rutaDestinoCache, string rutaMarcador)
        {
            this.carpetaLegacyEmisiones = Path.GetFullPath(carpetaLegacyEmisiones ?? throw new ArgumentNullException("carpetaLegacyEmisiones"));
            this.carpetaDestinoEmisiones = Path.GetFullPath(carpetaDestinoEmisiones ?? throw new ArgumentNullException("carpetaDestinoEmisiones"));
            this.rutaLegacyCache = Path.GetFullPath(rutaLegacyCache ?? throw new ArgumentNullException("rutaLegacyCache"));
            this.rutaDestinoCache = Path.GetFullPath(rutaDestinoCache ?? throw new ArgumentNullException("rutaDestinoCache"));
            this.rutaMarcador = Path.GetFullPath(rutaMarcador ?? throw new ArgumentNullException("rutaMarcador"));
        }

        public void Preparar()
        {
            Logs.LogProc("Inicio de comprobación de persistencia configurada.");
            ValidarRutasDistintas();

            if (File.Exists(rutaMarcador))
            {
                DatosMarcador datosMarcador = ValidarMarcador();
                ValidarStoreActivoMarcado(datosMarcador);
                Logs.LogProc("Destino configurado activo; marcador de migración válido.");
                return;
            }
            string carpetaMarcador = Path.GetDirectoryName(rutaMarcador);
            if (Directory.Exists(carpetaMarcador) &&
                Directory.GetFiles(carpetaMarcador, Path.GetFileName(rutaMarcador) + ".tmp-*",
                    SearchOption.TopDirectoryOnly).Length > 0)
                Bloquear("Existe un temporal de marcador de una migración incompleta.");

            string estadoCache;
            PrepararStore();
            estadoCache = PrepararCache();
            OperacionEmisionStoreInspection inspeccionActivada =
                new OperacionEmisionStore(carpetaDestinoEmisiones).Inspeccionar();
            CrearMarcador(estadoCache, inspeccionActivada.Operaciones);
            Logs.LogProc("Migración de persistencia confirmada; destino configurado activo.");
        }

        private void PrepararStore()
        {
            string origen = carpetaLegacyEmisiones;
            string destino = carpetaDestinoEmisiones;
            string[] archivosOrigen = ArchivosStore(origen);
            if (Temporales(origen).Length > 0)
                Bloquear("Se detectaron temporales inesperados en el store legacy.");

            OperacionEmisionStoreInspection inspeccionOrigen = new OperacionEmisionStore(origen).Inspeccionar();
            if (inspeccionOrigen.HayCorruptos)
                Bloquear("El store legacy contiene registros corruptos o no resolubles.");
            if (archivosOrigen.Length > 0) Logs.LogProc("Store legacy detectado; copia segura iniciada.");

            Directory.CreateDirectory(destino);
            if (Temporales(destino).Length > 0)
                Bloquear("El store destino contiene temporales de una migración incompleta.");
            ValidarConjuntoDestinoAntesDeCopiar(archivosOrigen, destino);

            foreach (string archivoOrigen in archivosOrigen)
            {
                string archivoDestino = Path.Combine(destino, Path.GetFileName(archivoOrigen));
                if (File.Exists(archivoDestino))
                {
                    if (!SonIguales(archivoOrigen, archivoDestino))
                        Bloquear("Un registro del store destino difiere del legacy.");
                    continue;
                }
                CopiarAtomico(archivoOrigen, archivoDestino);
            }

            ValidarStoreCopiado(archivosOrigen, inspeccionOrigen, destino);
            Logs.LogProc("Store destino validado.");
        }

        private string PrepararCache()
        {
            string origen = rutaLegacyCache;
            string destino = rutaDestinoCache;
            string carpetaDestino = Path.GetDirectoryName(destino);
            Directory.CreateDirectory(carpetaDestino);
            string[] archivosDestino = Directory.GetFiles(carpetaDestino, "*", SearchOption.TopDirectoryOnly);
            foreach (string archivo in archivosDestino)
            {
                if (!string.Equals(Path.GetFullPath(archivo), Path.GetFullPath(destino), StringComparison.OrdinalIgnoreCase))
                    Bloquear("La carpeta destino del cache contiene archivos inesperados.");
            }

            if (!File.Exists(origen))
            {
                if (File.Exists(destino)) Bloquear("Existe un cache destino sin fuente legacy ni marcador.");
                Logs.LogProc("Cache legacy no disponible; el destino queda preparado sin cache.");
                return EstadoCacheAusente;
            }

            Logs.LogProc("Cache legacy detectado; copia segura iniciada.");
            if (File.Exists(destino))
            {
                if (!SonIguales(origen, destino)) Bloquear("El cache destino difiere del legacy.");
            }
            else CopiarAtomico(origen, destino);

            if (!SonIguales(origen, destino)) Bloquear("La copia del cache no coincide con el legacy.");

            WsaaTicketCacheEntry entrada;
            bool reutilizable = new WsaaTicketCache(destino).IntentarLeer(out entrada);
            if (!reutilizable)
            {
                Logs.LogProc("El cache legacy no pudo reutilizarse; el original permanece preservado.");
                return EstadoCacheNoReutilizable;
            }
            Logs.LogProc("Cache migrado y validado sobre la copia destino.");
            return EstadoCacheMigrado;
        }

        private static void ValidarStoreCopiado(string[] archivosOrigen,
            OperacionEmisionStoreInspection inspeccionOrigen, string destino)
        {
            string[] archivosDestino = ArchivosStore(destino);
            if (archivosDestino.Length != archivosOrigen.Length)
                Bloquear("La cantidad de registros del store destino no coincide con el legacy.");
            for (int i = 0; i < archivosOrigen.Length; i++)
            {
                string copia = Path.Combine(destino, Path.GetFileName(archivosOrigen[i]));
                if (!File.Exists(copia) || !SonIguales(archivosOrigen[i], copia))
                    Bloquear("Un registro copiado no coincide byte por byte con el legacy.");
            }

            OperacionEmisionStoreInspection inspeccionDestino = new OperacionEmisionStore(destino).Inspeccionar();
            if (inspeccionDestino.HayCorruptos ||
                inspeccionDestino.Operaciones.Length != inspeccionOrigen.Operaciones.Length)
                Bloquear("El store destino no superó la validación estructural.");

            var destinoPorId = inspeccionDestino.Operaciones.ToDictionary(o => o.IdOperacion);
            foreach (OperacionEmisionPiloto origen in inspeccionOrigen.Operaciones)
            {
                OperacionEmisionPiloto copia;
                if (!destinoPorId.TryGetValue(origen.IdOperacion, out copia))
                    Bloquear("La identidad de una operación no se preservó en el destino.");
                if (origen.PuntoVenta == 4 && origen.TipoComprobante == 11 && origen.NumeroComprobante == 2 &&
                    (origen.Estado != "AUTORIZADA_PENDIENTE_DOCUMENTO" ||
                     copia.Estado != "AUTORIZADA_PENDIENTE_DOCUMENTO"))
                    Bloquear("La operación crítica del comprobante 2 no conservó su estado.");
            }
        }

        private void ValidarStoreActivoMarcado(DatosMarcador marcador)
        {
            string destino = carpetaDestinoEmisiones;
            if (!Directory.Exists(destino)) Bloquear("El store activo marcado no existe.");
            if (Temporales(destino).Length > 0) Bloquear("El store activo contiene temporales inesperados.");
            OperacionEmisionStoreInspection inspeccion = new OperacionEmisionStore(destino).Inspeccionar();
            if (inspeccion.HayCorruptos) Bloquear("El store activo marcado está corrupto.");
            if (inspeccion.Operaciones.Length < marcador.CantidadEmisiones)
                Bloquear("Faltan operaciones que existían al activar el store configurado.");
            var idsActuales = new HashSet<Guid>(inspeccion.Operaciones.Select(o => o.IdOperacion));
            foreach (Guid idMigrado in marcador.IdsEmisiones)
                if (!idsActuales.Contains(idMigrado))
                    Bloquear("Falta una operación que existía al activar el store configurado.");
        }

        private static void ValidarConjuntoDestinoAntesDeCopiar(string[] origen, string destino)
        {
            var esperados = new HashSet<string>(origen.Select(Path.GetFileName), StringComparer.OrdinalIgnoreCase);
            foreach (string archivo in Directory.GetFiles(destino, "*", SearchOption.TopDirectoryOnly))
            {
                string nombre = Path.GetFileName(archivo);
                if (!esperados.Contains(nombre)) Bloquear("El store destino contiene archivos extras.");
            }
        }

        private static string[] ArchivosStore(string carpeta)
        {
            if (!Directory.Exists(carpeta)) return new string[0];
            string[] archivos = Directory.GetFiles(carpeta, "op-*.dat", SearchOption.TopDirectoryOnly);
            Array.Sort(archivos, StringComparer.OrdinalIgnoreCase);
            return archivos;
        }

        private static string[] Temporales(string carpeta)
        { return Directory.Exists(carpeta) ? Directory.GetFiles(carpeta, "*.tmp-*", SearchOption.TopDirectoryOnly) : new string[0]; }

        private static void CopiarAtomico(string origen, string destino)
        {
            string temporal = destino + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                using (var entrada = new FileStream(origen, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var salida = new FileStream(temporal, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                { entrada.CopyTo(salida); salida.Flush(true); }
                if (!SonIguales(origen, temporal)) Bloquear("Una copia temporal no coincide con su origen.");
                File.Move(temporal, destino);
                temporal = null;
            }
            finally { if (temporal != null && File.Exists(temporal)) File.Delete(temporal); }
        }

        private static bool SonIguales(string izquierda, string derecha)
        {
            var infoIzquierda = new FileInfo(izquierda); var infoDerecha = new FileInfo(derecha);
            if (infoIzquierda.Length != infoDerecha.Length) return false;
            using (var a = new FileStream(izquierda, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var b = new FileStream(derecha, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                int valorA; int valorB;
                do { valorA = a.ReadByte(); valorB = b.ReadByte(); if (valorA != valorB) return false; }
                while (valorA != -1);
                return true;
            }
        }

        private void CrearMarcador(string estadoCache, OperacionEmisionPiloto[] operaciones)
        {
            if (operaciones == null) throw new ArgumentNullException("operaciones");
            string marcador = rutaMarcador;
            Directory.CreateDirectory(Path.GetDirectoryName(marcador));
            string temporal = marcador + ".tmp-" + Guid.NewGuid().ToString("N");
            string[] ids = operaciones.Select(o => o.IdOperacion.ToString("D")).ToArray();
            Array.Sort(ids, StringComparer.Ordinal);
            string contenido = "version=1\r\nfecha=" + DateTimeOffset.Now.ToString("O", CultureInfo.InvariantCulture) +
                "\r\nemisiones=VALIDADA\r\nemisionesCantidad=" +
                ids.Length.ToString(CultureInfo.InvariantCulture) + "\r\nemisionesIds=" +
                string.Join(",", ids) + "\r\ncache=" + estadoCache + "\r\n";
            try
            {
                using (var flujo = new FileStream(temporal, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var escritor = new StreamWriter(flujo, new UTF8Encoding(false, true)))
                { escritor.Write(contenido); escritor.Flush(); flujo.Flush(true); }
                File.Move(temporal, marcador);
                temporal = null;
            }
            finally { if (temporal != null && File.Exists(temporal)) File.Delete(temporal); }
        }

        private DatosMarcador ValidarMarcador()
        {
            string[] lineas = File.ReadAllLines(rutaMarcador,
                new UTF8Encoding(false, true));
            if (lineas.Length != 6 || lineas[0] != "version=1" ||
                !lineas[1].StartsWith("fecha=", StringComparison.Ordinal) ||
                lineas[2] != "emisiones=VALIDADA" ||
                !lineas[3].StartsWith("emisionesCantidad=", StringComparison.Ordinal) ||
                !lineas[4].StartsWith("emisionesIds=", StringComparison.Ordinal) ||
                !(lineas[5] == "cache=" + EstadoCacheMigrado || lineas[5] == "cache=" + EstadoCacheAusente ||
                  lineas[5] == "cache=" + EstadoCacheNoReutilizable))
                Bloquear("El marcador de migración es inválido.");
            DateTimeOffset fecha;
            if (!DateTimeOffset.TryParseExact(lineas[1].Substring(6), "O", CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out fecha)) Bloquear("La fecha del marcador de migración es inválida.");
            int cantidad;
            if (!int.TryParse(lineas[3].Substring("emisionesCantidad=".Length), NumberStyles.None,
                CultureInfo.InvariantCulture, out cantidad) || cantidad < 0)
                Bloquear("La cantidad del marcador de migración es inválida.");
            string textoIds = lineas[4].Substring("emisionesIds=".Length);
            string[] partes = textoIds.Length == 0 ? new string[0] : textoIds.Split(',');
            if (partes.Length != cantidad) Bloquear("Los IDs del marcador no coinciden con su cantidad.");
            var ids = new Guid[partes.Length];
            var unicos = new HashSet<Guid>();
            for (int i = 0; i < partes.Length; i++)
            {
                Guid id;
                if (!Guid.TryParseExact(partes[i], "D", out id) ||
                    !string.Equals(partes[i], id.ToString("D"), StringComparison.Ordinal) ||
                    !unicos.Add(id))
                    Bloquear("Los IDs del marcador de migración son inválidos.");
                ids[i] = id;
                if (i > 0 && string.CompareOrdinal(partes[i - 1], partes[i]) >= 0)
                    Bloquear("Los IDs del marcador de migración no tienen orden determinista.");
            }
            return new DatosMarcador(cantidad, ids);
        }

        private void ValidarRutasDistintas()
        {
            if (string.Equals(carpetaLegacyEmisiones, carpetaDestinoEmisiones, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(rutaLegacyCache, rutaDestinoCache, StringComparison.OrdinalIgnoreCase))
                Bloquear("Las rutas de origen legacy y destino configurado deben ser diferentes.");
        }

        private static void Bloquear(string mensaje)
        {
            Logs.LogError(mensaje);
            throw new MigracionPersistenciaException(mensaje);
        }
    }

    internal sealed class DatosMarcador
    {
        public DatosMarcador(int cantidadEmisiones, Guid[] idsEmisiones)
        { CantidadEmisiones = cantidadEmisiones; IdsEmisiones = idsEmisiones; }
        public int CantidadEmisiones { get; private set; }
        public Guid[] IdsEmisiones { get; private set; }
    }

    internal sealed class MigracionPersistenciaException : InvalidOperationException
    { public MigracionPersistenciaException(string mensaje) : base(mensaje) { } }
}
