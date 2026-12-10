// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Views;
using Android.OS;
using Avalonia.Android;
using Pokekeep.Mobile.Platform;
using Pokekeep.Mobile.Ui.Abrir;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile;

/// <summary>
/// Actividad unica. «Abrir con Pokekeep» y «Compartir con Pokekeep» (bloque 10-2, F10-ABRIR-001/002): filtros de ACTION_VIEW y ACTION_SEND sobre <c>content://</c> con los tipos que dan los gestores de
/// archivos a una partida o un Pokemon (<c>application/octet-stream</c>, los .zip) y, para los proveedores que si ponen la extension en la ruta, las extensiones que lee PKHeX; (pathPattern no admite clases [1-9]: cada una va escrita; su «.*» no retrocede y se para en el PRIMER carácter que sigue, así que cada extensión va también con uno y dos puntos
/// delante para que casen «partida.bak.sav» o «main.2024.zip»; solo minúsculas; lo normal es que el archivo entre por su tipo MIME); lo que llega lo decide el Core
/// (el despachador de la Shell). <c>SingleTask</c>: con la app abierta, el archivo llega por <see cref="OnNewIntent"/> a la misma actividad.
/// Teclado: Teclado: <c>AdjustResize</c> (Android encoge la ventana y TopLevel.InputPane.OccludedRect mide ese mismo hueco): NO se suma otro relleno por el teclado (plan 8.4.4, ADR 0056).
/// </summary>
// X23: los proveedores pueden entregar una URI opaca (sin extensión); SEND lleva el documento en EXTRA_STREAM, sin ruta que filtrar.
// A-06 (dic-2026): sin filtros «*/*» sin ruta. Pokekeep salía en «Compartir» y «Abrir con» de cualquier foto, PDF o vídeo. Medido en el
// emulador: MediaStore (Files de Google) da application/octet-stream a .sav, .dsv, .srm, .gci, .dat, .fla, .SaveRAM, .pk9, .pb8, .wc9, .bin y
// «main», y application/zip al .zip; Material Files manda typ=*/*, que Android casa con cualquier filtro que declare tipos. Las URI opacas
// entran por la lista de tipos de abajo y las que tienen extensión, por los patrones de ruta. Sin esquema file://: RecibirArchivo solo
// acepta content:// (desde Android 7 ningún gestor actual comparte rutas file://), y anunciarlo abría Pokekeep sin hacer nada.
// La aceptación final sigue siendo del Core, antes de abrir la partida.
// Lista de SaveFileMetadata.CustomSaveExtensions del Core; bin/raw/bak ya se admitían.
// Dos barras REALES en el XML: las cadenas verbatim las conservan; aapt consume
// una y PatternMatcher recibe el escape del punto literal (X30).
// «main» va repetido por profundidad: el «.*» de PatternMatcher no retrocede (se para en la primera barra), así que «.*/main» solo casaba con
// /carpeta/main. Medido con cmd package query-activities en el emulador (dic-2026, A-06).
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault }, DataScheme = "content", DataHost = "*", DataMimeType = "*/*",
    DataPathPatterns = new[] { @".*\\.sav", @".*\\..*\\.sav", @".*\\..*\\..*\\.sav", @".*\\.dat", @".*\\.gci", @".*\\.dsv", @".*\\.srm", @".*\\.fla", @".*\\.SaveRAM", @".*/main", @".*/.*/main", @".*/.*/.*/main", @".*/.*/.*/.*/main", @".*/.*/.*/.*/.*/main",
        @".*/.*/.*/.*/.*/.*/main", @".*/.*/.*/.*/.*/.*/.*/main", @".*/.*/.*/.*/.*/.*/.*/.*/main", @".*/.*/.*/.*/.*/.*/.*/.*/.*/main", @".*/.*/.*/.*/.*/.*/.*/.*/.*/.*/main",
        @".*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/main", @".*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/main", @".*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/main", @".*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/.*/main" })]
[Activity(
    Label = "Pokekeep",
    Theme = "@style/Theme.Pokekeep",
    Icon = "@mipmap/ic_launcher",
    RoundIcon = "@mipmap/ic_launcher_round",
    MainLauncher = true,
    WindowSoftInputMode = SoftInput.AdjustResize,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.UiMode | ConfigChanges.FontScale | ConfigChanges.Density | ConfigChanges.KeyboardHidden | ConfigChanges.Keyboard)]
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault }, DataScheme = "content", DataMimeTypes = new[] { "application/octet-stream", "application/zip", "application/x-zip-compressed", "application/x-binary" })]
[IntentFilter(new[] { Intent.ActionSend }, Categories = new[] { Intent.CategoryDefault }, DataMimeTypes = new[] { "application/octet-stream", "application/zip", "application/x-zip-compressed", "application/x-binary" })]
// «Mis archivos» de Samsung (S24 de Adrian, 9-dic-2026): no conoce .sav ni «main» y los abre con tipo VACÍO («»,
// no nulo) y la URI de MediaStore, que no lleva el nombre (content://media/external/file/<id>). Medido con cmd package query-activities:
// un tipo vacío no casa con un filtro sin tipo ni con uno de tipos concretos; solo con «*/*» (IntentFilter.findMimeType acepta cualquier
// tipo cuando el filtro tiene el comodín). Por eso «*/*», pero acotado al host «media» y a las rutas de archivos de MediaStore.
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault }, DataScheme = "content", DataHost = "media", DataMimeType = "*/*",
    DataPathPrefixes = new[] { "/external/file/", "/external_primary/file/" })]
[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault }, DataScheme = "content", DataHost = "*", DataMimeType = "*/*",
    DataPathPatterns = new[] {
        @".*\\.sav", @".*\\..*\\.sav", @".*\\..*\\..*\\.sav", @".*\\.dsv", @".*\\..*\\.dsv", @".*\\..*\\..*\\.dsv", @".*\\.gci", @".*\\..*\\.gci", @".*\\..*\\..*\\.gci", @".*\\.raw",
        @".*\\..*\\.raw", @".*\\..*\\..*\\.raw", @".*\\.bin", @".*\\..*\\.bin", @".*\\..*\\..*\\.bin", @".*\\.bak", @".*\\..*\\.bak", @".*\\..*\\..*\\.bak", @".*\\.zip", @".*\\..*\\.zip",
        @".*\\..*\\..*\\.zip", @".*\\.pk1", @".*\\..*\\.pk1", @".*\\..*\\..*\\.pk1", @".*\\.pk2", @".*\\..*\\.pk2", @".*\\..*\\..*\\.pk2", @".*\\.pk3", @".*\\..*\\.pk3", @".*\\..*\\..*\\.pk3",
        @".*\\.pk4", @".*\\..*\\.pk4", @".*\\..*\\..*\\.pk4", @".*\\.pk5", @".*\\..*\\.pk5", @".*\\..*\\..*\\.pk5", @".*\\.pk6", @".*\\..*\\.pk6", @".*\\..*\\..*\\.pk6", @".*\\.pk7",
        @".*\\..*\\.pk7", @".*\\..*\\..*\\.pk7", @".*\\.pk8", @".*\\..*\\.pk8", @".*\\..*\\..*\\.pk8", @".*\\.pk9", @".*\\..*\\.pk9", @".*\\..*\\..*\\.pk9", @".*\\.ek3", @".*\\..*\\.ek3",
        @".*\\..*\\..*\\.ek3", @".*\\.ek4", @".*\\..*\\.ek4", @".*\\..*\\..*\\.ek4", @".*\\.ek5", @".*\\..*\\.ek5", @".*\\..*\\..*\\.ek5", @".*\\.ek6", @".*\\..*\\.ek6", @".*\\..*\\..*\\.ek6",
        @".*\\.ek7", @".*\\..*\\.ek7", @".*\\..*\\..*\\.ek7", @".*\\.ek8", @".*\\..*\\.ek8", @".*\\..*\\..*\\.ek8", @".*\\.ek9", @".*\\..*\\.ek9", @".*\\..*\\..*\\.ek9", @".*\\.pb7",
        @".*\\..*\\.pb7", @".*\\..*\\..*\\.pb7", @".*\\.pb8", @".*\\..*\\.pb8", @".*\\..*\\..*\\.pb8", @".*\\.pa8", @".*\\..*\\.pa8", @".*\\..*\\..*\\.pa8", @".*\\.pa9", @".*\\..*\\.pa9",
        @".*\\..*\\..*\\.pa9", @".*\\.pkh", @".*\\..*\\.pkh", @".*\\..*\\..*\\.pkh", @".*\\.ck3", @".*\\..*\\.ck3", @".*\\..*\\..*\\.ck3", @".*\\.xk3", @".*\\..*\\.xk3", @".*\\..*\\..*\\.xk3",
        @".*\\.bk4", @".*\\..*\\.bk4", @".*\\..*\\..*\\.bk4", @".*\\.rk4", @".*\\..*\\.rk4", @".*\\..*\\..*\\.rk4", @".*\\.sk2", @".*\\..*\\.sk2", @".*\\..*\\..*\\.sk2", @".*\\.wc4",
        @".*\\..*\\.wc4", @".*\\..*\\..*\\.wc4", @".*\\.wc5", @".*\\..*\\.wc5", @".*\\..*\\..*\\.wc5", @".*\\.wc6", @".*\\..*\\.wc6", @".*\\..*\\..*\\.wc6", @".*\\.wc7", @".*\\..*\\.wc7",
        @".*\\..*\\..*\\.wc7", @".*\\.wc8", @".*\\..*\\.wc8", @".*\\..*\\..*\\.wc8", @".*\\.wc9", @".*\\..*\\.wc9", @".*\\..*\\..*\\.wc9", @".*\\.wc6full", @".*\\..*\\.wc6full",
        @".*\\..*\\..*\\.wc6full", @".*\\.wc7full", @".*\\..*\\.wc7full", @".*\\..*\\..*\\.wc7full", @".*\\.pgf", @".*\\..*\\.pgf", @".*\\..*\\..*\\.pgf", @".*\\.pcd", @".*\\..*\\.pcd",
        @".*\\..*\\..*\\.pcd", @".*\\.pgt", @".*\\..*\\.pgt", @".*\\..*\\..*\\.pgt", @".*\\.wa8", @".*\\..*\\.wa8", @".*\\..*\\..*\\.wa8", @".*\\.wa9", @".*\\..*\\.wa9", @".*\\..*\\..*\\.wa9",
        @".*\\.wb7", @".*\\..*\\.wb7", @".*\\..*\\..*\\.wb7", @".*\\.wb8", @".*\\..*\\.wb8", @".*\\..*\\..*\\.wb8", @".*\\.gp1", @".*\\..*\\.gp1", @".*\\..*\\..*\\.gp1" })]
public class MainActivity : AvaloniaMainActivity
{
    /// <summary>1.3.3: la frecuencia de refresco del ajuste (120 Hz en el S24): ver <see cref="RefrescoAndroid"/>.</summary>
    private RefrescoAndroid? _refresco;
    private AtrasPredictivoAndroid? _atras;
    private readonly Action _republicarAtajos;

    public MainActivity() => _republicarAtajos = () => AtajosAndroid.Publicar(this);

    protected override void OnCreate(Bundle? savedInstanceState)
    {
#if POKEKEEP_PRUEBAS
        Arranque.PantallaInicial = Intent?.GetStringExtra("pk_pantalla");
        Arranque.TemaInicial = Intent?.GetStringExtra("pk_tema");
        Arranque.RetrasoMotorMs = Intent?.GetStringExtra("pk_retraso_motor_ms");
        ShellViewModel.DiagnosticoEntrada = texto => global::Android.Util.Log.Info("POKEKEEP-ENTRADA", texto);
#endif
        PuenteActividad.Registrar(this);   // los selectores del sistema (abrir, exportar) se lanzan desde esta actividad
        // Lo que dice Android del teclado (API 30+): si lo niega, la altura vieja que conserve el panel de Avalonia no cuenta (fallo del 16-nov-2026).
        if ((int)Build.VERSION.SdkInt >= 30)
            Pokekeep.Mobile.Ui.Design.KeyboardAwareLayout.TecladoDelSistemaVisible = () => Window?.DecorView?.RootWindowInsets is { } insets
                ? insets.IsVisible(global::Android.Views.WindowInsets.Type.Ime()) : null;
        base.OnCreate(savedInstanceState);
        AccesibilidadAndroid.Envolver(this);   // A-04: TalkBack lee el nombre de cada control y su ayuda como pista (no la ayuda en su lugar)
        _refresco = new RefrescoAndroid(this);
        _refresco.Aplicar();   // la ventana ya existe: el modo preferido vale desde el primer fotograma (la superficie se pide al crearse)
        AtajosAndroid.Publicar(this);
        Pokekeep.Mobile.Ui.Localizacion.IdiomaInterfaz.Actual.Cambiado += _republicarAtajos;   // los textos de los atajos siguen al idioma de la interfaz
        if (savedInstanceState is null) RecibirArchivo(Intent);   // arranque en frio desde «Abrir con» o «Compartir» (el equivalente de los argumentos de PKHeX, PK-MENU-045)
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        RecibirArchivo(intent);   // con la app ya abierta (SingleTask)
    }

    protected override void OnPause()
    {
        Pokekeep.Mobile.Ui.Design.CicloInteraccion.Interrumpir();
        base.OnPause();
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        if (!hasFocus) Pokekeep.Mobile.Ui.Design.CicloInteraccion.Interrumpir();
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus) { RevisarTeclado(); _refresco?.Aplicar(); }
    }

    protected override void OnStart()
    {
        base.OnStart();
        // Después del de Avalonia (lo añade base.OnStart): el último registrado recibe el gesto primero.
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            _atras = new AtrasPredictivoAndroid(this);
            OnBackPressedDispatcher.AddCallback(this, _atras);
        }
    }

    protected override void OnStop()
    {
        Pokekeep.Mobile.Ui.ViewModels.ShellViewModel.PararGritoActivo();
        _atras?.Remove();
        _atras = null;
        base.OnStop();
    }

    protected override void OnDestroy()
    {
        _refresco?.Soltar();
        Pokekeep.Mobile.Ui.Localizacion.IdiomaInterfaz.Actual.Cambiado -= _republicarAtajos;
        base.OnDestroy();
    }

    protected override void OnResume()
    {
        base.OnResume();
        AccesibilidadAndroid.Envolver(this);   // por si Avalonia recreó su vista
        _refresco?.Aplicar();
        ShellViewModel.RevalidarRecientesEnPrimerPlano();
        RevisarTeclado();
    }

    /// <summary>
    /// Al volver a primer plano, el teclado se vuelve a medir contra lo que dice Android (los insets de la ventana), ahora y otra vez cuando Android
    /// ha terminado de colocar la ventana: si se cerró mientras la app estaba en segundo plano, se quita su hueco (fallo del 16-nov-2026).
    /// </summary>
    private void RevisarTeclado()
    {
        Pokekeep.Mobile.Ui.Design.KeyboardAwareLayout.Revisar();
        Window?.DecorView?.PostDelayed(Pokekeep.Mobile.Ui.Design.KeyboardAwareLayout.Revisar, 400);
    }

    /// <summary>Deja en el buzón de la interfaz el documento que trae el Intent; la Shell lo abre cuando esta lista (y si ya lo esta, al momento). Nada se lee aqui.</summary>
    private void RecibirArchivo(Intent? intent)
    {
        if (intent is null) return;
        if (AtajosAndroid.Recibir(intent)) { Intent = new Intent(Intent.ActionMain); return; }   // 1.3.3: un atajo del icono (Última partida, Librería…)
        global::Android.Net.Uri? uri;
        OrigenArchivo origen;
        if (intent.Action == Intent.ActionView) { uri = intent.Data; origen = OrigenArchivo.AbrirCon; }
        else if (intent.Action == Intent.ActionSend)
        {
#pragma warning disable CA1422, CS0618   // GetParcelableExtra(string) sigue siendo la via que funciona en todas las versiones que admite la app
            uri = intent.GetParcelableExtra(Intent.ExtraStream) as global::Android.Net.Uri;
#pragma warning restore CA1422, CS0618
            origen = OrigenArchivo.Compartir;
        }
        else return;
        if (uri is null || uri.Scheme != "content") return;   // solo content:// (sin permiso de almacenamiento, nunca rutas file://)
        // S24, 9-dic-2026: al actualizar la app, Android recrea la tarea con el «Abrir con» de la otra app (su intent base), ya sin su permiso temporal
        // y sin estado guardado. Ese reenvio caducado se ignora; cualquier otro archivo se recuerda como el ultimo recibido.
        var texto = uri.ToString()!;
        var marca = System.IO.Path.Combine(FilesDir!.AbsolutePath, "ultima-entrada-externa.txt");
        string? anterior = null;
        try { if (System.IO.File.Exists(marca)) anterior = System.IO.File.ReadAllText(marca); } catch (System.IO.IOException) { }
        if (EntradasExternas.EsReenvioCaducado(texto, anterior, SePuedeLeer(uri))) { Intent = new Intent(Intent.ActionMain); return; }
        try { System.IO.File.WriteAllText(marca, texto); } catch (System.IO.IOException) { }
        var documento = new AlmacenDocumentosAndroid(this).DeIntent(uri, intent.Flags);
        Intent = new Intent(Intent.ActionMain);   // el mismo Intent no se vuelve a atender al recrear la actividad
        EntradasExternas.Recibir(new EntradaExterna(documento, origen));
    }

    /// <summary>Si el documento se puede abrir para leer ahora mismo: lo que cuenta, venga el permiso de donde venga (concesion del intent o proveedor abierto).</summary>
    private bool SePuedeLeer(global::Android.Net.Uri uri)
    {
        try { using var fd = ContentResolver?.OpenFileDescriptor(uri, "r"); return fd is not null; }
        catch (Exception ex) when (ex is Java.Lang.SecurityException or Java.IO.FileNotFoundException or Java.Lang.IllegalArgumentException) { return false; }
    }

    public override void OnConfigurationChanged(global::Android.Content.Res.Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        Arranque.AplicarPreferenciasDelSistema(this);   // el usuario cambio la escala de fuente con la app abierta
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        if (!PuenteActividad.Entregar(requestCode, resultCode, data)) base.OnActivityResult(requestCode, resultCode, data);
    }
}
