// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Reglas;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Cajas;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Herramientas.Integridad;

/// <summary>
/// «Partida &gt; Integridad» (PK-BOX-027 y PK-BOX-028, PK-IO-058): comprobar las sumas de verificación del guardado y verificar la legalidad de TODOS los Pokémon guardados (<c>BulkAnalysis</c>). Solo lee: no modifica la
/// partida ni abre ningún diálogo (regla 4: cero diálogos de alternativas). Donde PKHeX pregunta «¿Copiar el informe al portapapeles?», aquí el informe está en pantalla con un botón «Copiar el informe».
/// Los ajustes de PKHeX <c>Legality.Bulk</c> se leen en el momento de verificar (nunca una copia vieja).
/// </summary>
public sealed partial class IntegridadViewModel : HerramientaViewModel
{
    public IntegridadViewModel(ContextoHerramienta contexto, Action volver) : base(contexto, volver)
    {
        Tabla = new TablaResultadosViewModel(
        [
            new ColumnaTabla("texto", IdiomaInterfaz.T("Integridad.Pasa"), o => ((HallazgoBulk)o).Texto),
            new ColumnaTabla("donde", IdiomaInterfaz.T("Informe.Donde"), o => ((HallazgoBulk)o).Donde),
        ]);
        Tabla.SolicitarOrden = h => Contexto.AbrirHoja(h);
    }

    public override string Titulo => IdiomaInterfaz.T("Partida.Herramienta.integridad.Titulo");
    public string Subtitulo => IdiomaInterfaz.T("Integridad.CompruebaPartidaEnteraPokemon");
    public bool HayPartida => Sesion is not null;
    public TablaResultadosViewModel Tabla { get; }

    // ---- Sumas de verificación ----
    [ObservableProperty] private string _textoSumas = string.Empty;
    [ObservableProperty] private string _claseSumas = string.Empty;
    [ObservableProperty] private bool _hayDetalleSumas;
    private ResultadoSumas? _sumas;
    public bool HayResultadoSumas => !string.IsNullOrEmpty(TextoSumas);
    public ResultadoSumas? Sumas => _sumas;
    partial void OnTextoSumasChanged(string value) => OnPropertyChanged(nameof(HayResultadoSumas));
    partial void OnClaseSumasChanged(string value) { OnPropertyChanged(nameof(SumasOk)); OnPropertyChanged(nameof(SumasAviso)); OnPropertyChanged(nameof(SumasError)); }
    public bool SumasOk => ClaseSumas == "ok";
    public bool SumasAviso => ClaseSumas == "aviso";
    public bool SumasError => ClaseSumas == "error";

    [RelayCommand]
    private void ComprobarSumas()
    {
        if (Sesion is null) return;
        _sumas = ModeloIntegridad.ComprobarSumas(Sesion.Guardado, Sesion.CambiosPendientes > 0);
        TextoSumas = _sumas.Mensaje;
        ClaseSumas = _sumas.Estado switch { EstadoSumas.Validas => "ok", EstadoSumas.PartidaEditada => "aviso", _ => "error" };
        HayDetalleSumas = _sumas.Detalle is not null;
        OnPropertyChanged(nameof(Sumas));
    }

    [ObservableProperty] private string _copiado = string.Empty;

    [RelayCommand]
    private async Task CopiarDetalleSumas()
    {
        if (_sumas?.Detalle is not { } detalle || Contexto.Portapapeles() is not { } clip) return;
        Copiado = await clip.CopiarAsync(detalle) ? IdiomaInterfaz.T("Integridad.DetalleCopiadoPortapapeles") : IdiomaInterfaz.T("Informe.PudoCopiar");
    }

    // ---- Verificar todos los Pokémon ----
    [ObservableProperty] private string _textoVerificacion = string.Empty;
    [ObservableProperty] private string _claseVerificacion = string.Empty;
    [ObservableProperty] private bool _hayInforme;
    public bool HayResultadoVerificacion => !string.IsNullOrEmpty(TextoVerificacion);
    public ResultadoVerificacion? Verificacion { get; private set; }
    partial void OnTextoVerificacionChanged(string value) => OnPropertyChanged(nameof(HayResultadoVerificacion));
    partial void OnClaseVerificacionChanged(string value) { OnPropertyChanged(nameof(VerificacionOk)); OnPropertyChanged(nameof(VerificacionError)); }
    public bool VerificacionOk => ClaseVerificacion == "ok";
    public bool VerificacionError => ClaseVerificacion == "error";
    public bool HayTabla => Verificacion is { Limpio: false };

    [RelayCommand]
    public async Task VerificarTodos()
    {
        if (Sesion is null) return;
        var sav = Sesion.Guardado;
        var ajustes = Ajustes.Legality.Bulk;
        var r = await EjecutarAsync(IdiomaInterfaz.T("Integridad.ComprobandoPokemonGuardados"), (cancelar, avance) =>
        {
            avance.Report(new AvanceTrabajo(IdiomaInterfaz.T("Integridad.ComprobandoPokemonGuardados"), null));
            var v = ModeloIntegridad.VerificarTodos(sav, ajustes, Pokekeep.Mobile.Ui.Ajustes.Pkhex.ProgramaPkhex.Idioma, cancelar);
            // 1.3.2: cuántos se pueden corregir, en el mismo hilo (un análisis conjunto más: no en el de la pantalla).
            return new VerificacionYRecuento(v, v.Limpio ? 0 : CorreccionOtroCartucho.Contar(sav, cancelar));
        });
        if (r is null) return;
        MostrarVerificacion(r.Verificacion, r.PorCorregir);
    }

    private sealed record VerificacionYRecuento(ResultadoVerificacion Verificacion, int PorCorregir);

    /// <summary>Deja en pantalla el resultado de una verificación (también lo usa el gate visual para dibujar el estado «con resultado» sin esperar a un trabajo).</summary>
    public void MostrarVerificacion(ResultadoVerificacion r, int? porCorregir = null)
    {
        Verificacion = r;
        Tabla.Establecer(r.Hallazgos);
        HayInforme = !r.Limpio;
        TextoVerificacion = r.Limpio ? IdiomaInterfaz.F("Integridad.LimpioEncontradoNingunProblema", r.Analizados) : IdiomaInterfaz.F("Integridad.EncontradoProblemasPokemon", r.Hallazgos.Count, r.Analizados);
        ClaseVerificacion = r.Limpio ? "ok" : "error";
        Estado = TextoVerificacion;
        OnPropertyChanged(nameof(Verificacion)); OnPropertyChanged(nameof(HayTabla));
        PorCorregir = porCorregir ?? (Sesion is { } s && !r.Limpio ? CorreccionOtroCartucho.Contar(s.Guardado) : 0);
    }

    // ---- 1.3.2: «Corregir todo» (CorreccionOtroCartucho → IntegrityRepair del motor) ----
    /// <summary>Cuántos Pokémon se pueden corregir: todo lo marcado salvo los clones (se cuenta al verificar).</summary>
    [ObservableProperty] private int _porCorregir;
    [ObservableProperty] private string _textoCorreccion = string.Empty;
    public bool HayPorCorregir => PorCorregir > 0;
    public bool HayTextoCorreccion => !string.IsNullOrEmpty(TextoCorreccion);
    public string ExplicaCorregirTodo => IdiomaInterfaz.F("Integridad.CorregirTodoExplica", PorCorregir);
    public string BotonCorregirTodo => IdiomaInterfaz.F("Integridad.CorregirTodo", PorCorregir);
    partial void OnPorCorregirChanged(int value) { OnPropertyChanged(nameof(HayPorCorregir)); OnPropertyChanged(nameof(ExplicaCorregirTodo)); OnPropertyChanged(nameof(BotonCorregirTodo)); }
    partial void OnTextoCorreccionChanged(string value) => OnPropertyChanged(nameof(HayTextoCorreccion));

    /// <summary>
    /// «Corregir todo». Adrian (5-dic-2026): «si algo está mal que no sea un clon simplemente lo corrija absolutamente todo de forma automática para todas las generaciones ya sean variocolor o no».
    /// Lo que nació en otra edición con el ID de la partida pasa al ID fijo de «tu otro cartucho» (solo el ID si basta; si no, el motor); lo que el análisis da por ilegal pasa por el motor de Pokekeep
    /// (Legalizar). Los variocolor también: el motor recibe el Pokémon variocolor con el ID nuevo y busca un origen legal que lo conserve; si no lo hay, gana la legalidad y se dice. Los clones no se
    /// tocan. Todo en UNA entrada del historial (un Deshacer) y después se vuelve a verificar.
    /// </summary>
    [RelayCommand]
    public async Task CorregirTodo()
    {
        if (Sesion is not { } sesion) return;
        var sav = sesion.Guardado;
        var casos = await EjecutarAsync(IdiomaInterfaz.T("Integridad.BuscandoQueCorregir"), (cancelar, _) => CorreccionOtroCartucho.Buscar(sav, cancelar));
        if (casos is null) return;
        var listos = casos.Where(c => c.Directo is not null).Select(c => (c.Casilla, Pk: c.Directo!)).ToList();
        var conMotor = casos.Where(c => c.Directo is null).ToList();
        var sinCorregir = new List<string>();
        var sinVariocolor = new List<string>();
        var porMotor = 0;
        if (conMotor.Count > 0 && Contexto.Acciones is { NoDisponible: null } acciones)
        {
            Ocupado = true; FraccionIndeterminada = false;
            try
            {
                for (var i = 0; i < conMotor.Count; i++)
                {
                    var caso = conMotor[i];
                    TextoAvance = IdiomaInterfaz.F("Integridad.CorrigiendoConMotor", i + 1, conMotor.Count, caso.Nombre); Fraccion = 100.0 * i / conMotor.Count;
                    var borrador = caso.Borrador.Clone();
                    try
                    {
                        var r = await acciones.EjecutarEnBorradorAsync(AccionPokemon.Legalizar, sesion, borrador, null, CancellationToken.None).ConfigureAwait(true);
                        if (r.Aplicado && CorreccionOtroCartucho.Aceptar(sav, caso, borrador) is { } final)
                        {
                            listos.Add((caso.Casilla, final)); porMotor++;
                            if (IntegrityRepair.LostShiny(caso.Original, final)) sinVariocolor.Add(caso.Nombre);
                        }
                        else sinCorregir.Add(caso.Nombre);
                    }
                    catch (Exception ex) when (ex is not OutOfMemoryException) { sinCorregir.Add(caso.Nombre); }
                }
            }
            finally { Ocupado = false; FraccionIndeterminada = true; }
        }
        else sinCorregir.AddRange(conMotor.Select(c => c.Nombre));

        if (listos.Count > 0)
        {
            var casillas = listos.Select(l => l.Casilla).ToList();
            sesion.Casillas.Historial.Batch(casillas, _ => { foreach (var (casilla, pk) in listos) casilla.WriteTo(sav, pk, default); });
            sesion.Casillas.Notificar(EditorCasillas.TipoCambio.Escritura, casillas, IdiomaInterfaz.T("Integridad.HistorialCorregirTodo"));
        }
        var texto = IdiomaInterfaz.F("Integridad.CorregirTodoResultado", listos.Count, porMotor);
        if (sinCorregir.Count > 0) texto += " " + IdiomaInterfaz.F("Integridad.CorregirTodoSinCorregir", sinCorregir.Count, string.Join(", ", sinCorregir.Distinct()));
        if (sinVariocolor.Count > 0) texto += " " + IdiomaInterfaz.F("Integridad.CorregirTodoSinVariocolor", sinVariocolor.Count, string.Join(", ", sinVariocolor.Distinct()));
        await VerificarTodos().ConfigureAwait(true);
        TextoCorreccion = texto;
        Estado = texto;
    }

    /// <summary>Comprueba las sumas y deja el resultado en pantalla (síncrono; el gate visual lo usa para el estado «sumas»).</summary>
    public void MostrarSumas() => ComprobarSumasCommand.Execute(null);

    /// <summary>Verifica ahora y en este hilo (sin trabajo en segundo plano): solo para dejar la pantalla en el estado «verificado» en el gate visual y las pruebas.</summary>
    public void VerificarSincrono() { if (Sesion is not null) MostrarVerificacion(ModeloIntegridad.VerificarTodos(Sesion.Guardado, Ajustes.Legality.Bulk)); }

    [RelayCommand]
    private async Task CopiarInforme()
    {
        if (Verificacion is not { Limpio: false } v || Contexto.Portapapeles() is not { } clip) return;
        Copiado = await clip.CopiarAsync(v.Informe) ? IdiomaInterfaz.T("Integridad.InformeCopiadoPortapapeles") : IdiomaInterfaz.T("Informe.PudoCopiar");
    }
}
