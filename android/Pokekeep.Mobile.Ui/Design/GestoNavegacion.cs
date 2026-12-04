// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace Pokekeep.Mobile.Ui.Design;

/// <summary>Lo que hace un gesto de navegación cuando se completa.</summary>
public enum TipoGesto { Ninguno, Atras, CerrarHoja, PestanaAnterior, PestanaSiguiente, EntidadAnterior, EntidadSiguiente, DestinoAnterior, DestinoSiguiente }

/// <summary>Zona de la pantalla donde empezó el dedo: el contenido normal, la cabecera de un Pokémon (sprite y nombre del editor) o una hoja inferior.</summary>
public enum ZonaGesto { Contenido, Entidad, Hoja }

/// <summary>El eje por el que se decide un gesto, una vez que el dedo se ha movido lo bastante.</summary>
public enum EjeGesto { Indeciso, Horizontal, Vertical, Descartado }

/// <summary>
/// Lo que la pantalla de ahora permite hacer con un gesto: lo calcula la Shell y lo consume <see cref="GestoNavegacion.Resolver"/>. Todo son banderas: la lógica no sabe de páginas.
/// </summary>
public readonly record struct ContextoGesto(ZonaGesto Zona, bool EmpiezaEnBorde, bool PuedeAtras, bool PuedeCerrarHoja, bool HayPestanas, bool HayEntidades, bool HayDestinos);

/// <summary>
/// Las matemáticas de los gestos de navegación de toda la app (1.3.0), sin pantalla, como <see cref="GestoCaja"/>: cuándo un movimiento del dedo es horizontal o vertical, a dónde lleva al soltar y a qué velocidad iba.
/// Convenio: <c>dx</c> y <c>dy</c> son coordenadas de pantalla (derecha y abajo positivas), en dp; velocidades en dp/s con el mismo signo. La vista solo traduce eventos de puntero a estas funciones.
/// <para>Reparto de gestos: desde el borde izquierdo hacia la derecha = Atrás (como el gesto del sistema); hacia abajo sobre una hoja = cerrarla; a los lados = pestaña vecina, o, sobre la cabecera de un Pokémon
/// del editor, Pokémon vecino; y en las páginas principales sin pestañas, la página vecina de la barra de abajo.</para>
/// </summary>
public static class GestoNavegacion
{
    /// <summary>Franja (dp) pegada al borde izquierdo desde la que un deslizamiento hacia la derecha es «Atrás». Más estrecha que la del sistema (~30 dp) para no pisarle.</summary>
    public const double ZonaBorde = 24;

    /// <summary>Lo que hay que mover el dedo antes de decidir el eje (menos es temblor del pulso: el umbral táctil de Android ronda los 8 dp y un toque algo movido sigue siendo un toque).</summary>
    public const double Holgura = 16;

    /// <summary>Cuántas veces más recorrido que el otro eje para decidir que es horizontal o vertical (unos 58° de tolerancia).</summary>
    public const double Pendiente = 1.6;

    /// <summary>Si el dedo ya recorrió esto (dp) y sigue en diagonal, el gesto se descarta: no es un deslizamiento.</summary>
    public const double TopeIndeciso = 48;

    /// <summary>Recorrido (dp) que completa un deslizamiento horizontal sin necesidad de velocidad, y el de «Atrás» desde el borde.</summary>
    public const double DistanciaHorizontal = 72, DistanciaAtras = 64;

    /// <summary>Recorrido (dp) para cerrar una hoja hacia abajo sin velocidad.</summary>
    public const double DistanciaCerrarHoja = 96;

    /// <summary>Velocidad (dp/s) de un «lanzamiento» y recorrido mínimo (dp) con que cuenta: un gesto rápido y corto vale, un roce no.</summary>
    public const double VelocidadLanzamiento = 500, DistanciaMinimaLanzamiento = 28;

    /// <summary>Ventana (ms) de las últimas muestras con las que se mide la velocidad al soltar: el final del gesto, no su media.</summary>
    public const double VentanaVelocidadMs = 110;

    /// <summary>El dedo empezó pegado al borde izquierdo de la ventana.</summary>
    public static bool EsBordeIzquierdo(double x) => x >= 0 && x <= ZonaBorde;

    /// <summary>Decide el eje con lo recorrido desde que se puso el dedo. «Indeciso» pide seguir mirando; «Descartado», dejar de seguirlo.</summary>
    public static EjeGesto DetectarEje(double dx, double dy)
    {
        var ax = Math.Abs(dx); var ay = Math.Abs(dy);
        if (Math.Max(ax, ay) < Holgura) return EjeGesto.Indeciso;
        if (ax >= Holgura && ax > ay * Pendiente) return EjeGesto.Horizontal;
        if (ay >= Holgura && ay > ax * Pendiente) return EjeGesto.Vertical;
        return Math.Max(ax, ay) >= TopeIndeciso ? EjeGesto.Descartado : EjeGesto.Indeciso;
    }

    /// <summary>¿Cuenta como completo un recorrido <paramref name="distancia"/> (dp, siempre positivo en el sentido del gesto) con <paramref name="velocidad"/> (dp/s, mismo sentido)?</summary>
    public static bool Completa(double distancia, double velocidad, double distanciaSinVelocidad)
        => distancia >= distanciaSinVelocidad || (velocidad >= VelocidadLanzamiento && distancia >= DistanciaMinimaLanzamiento);

    /// <summary>
    /// ¿Puede ser nuestro este movimiento, en este contexto? Se pregunta en cuanto se decide el eje: si ningún gesto cabe, el detector se aparta y los controles siguen con el dedo (un toque algo movido no se pierde).
    /// </summary>
    public static bool PuedeSerNuestro(ContextoGesto contexto, EjeGesto eje, double dx, double dy)
    {
        if (eje == EjeGesto.Vertical) return contexto.Zona == ZonaGesto.Hoja && contexto.PuedeCerrarHoja && dy > 0;
        if (eje != EjeGesto.Horizontal) return false;
        if (contexto.EmpiezaEnBorde && dx > 0 && contexto.PuedeAtras) return true;
        if (contexto.Zona == ZonaGesto.Hoja) return false;
        return contexto.HayPestanas || contexto.HayDestinos || (contexto.Zona == ZonaGesto.Entidad && contexto.HayEntidades);
    }

    /// <summary>Qué gesto es, al soltar. <see cref="TipoGesto.Ninguno"/> si no llega, si el dedo se echó atrás o si el contexto no lo permite.</summary>
    public static TipoGesto Resolver(ContextoGesto contexto, double dx, double dy, double velocidadX, double velocidadY)
    {
        var eje = DetectarEje(dx, dy);
        if (eje == EjeGesto.Vertical)
        {
            if (contexto.Zona == ZonaGesto.Hoja && contexto.PuedeCerrarHoja && dy > 0 && Completa(dy, velocidadY, DistanciaCerrarHoja)) return TipoGesto.CerrarHoja;
            return TipoGesto.Ninguno;
        }
        if (eje != EjeGesto.Horizontal) return TipoGesto.Ninguno;

        var haciaDerecha = dx > 0;
        var distancia = Math.Abs(dx);
        var velocidadEnSentido = haciaDerecha ? velocidadX : -velocidadX;   // negativa si el dedo se echó atrás al soltar
        if (velocidadEnSentido <= -VelocidadLanzamiento) return TipoGesto.Ninguno;
        if (contexto.EmpiezaEnBorde && haciaDerecha && contexto.PuedeAtras && Completa(distancia, velocidadEnSentido, DistanciaAtras)) return TipoGesto.Atras;
        if (contexto.Zona == ZonaGesto.Hoja) return TipoGesto.Ninguno;
        if (!Completa(distancia, velocidadEnSentido, DistanciaHorizontal)) return TipoGesto.Ninguno;
        // El dedo hacia la izquierda trae lo siguiente (como pasar la página de un libro); hacia la derecha, lo anterior.
        if (contexto.Zona == ZonaGesto.Entidad && contexto.HayEntidades) return haciaDerecha ? TipoGesto.EntidadAnterior : TipoGesto.EntidadSiguiente;
        if (contexto.HayPestanas) return haciaDerecha ? TipoGesto.PestanaAnterior : TipoGesto.PestanaSiguiente;
        if (contexto.HayDestinos) return haciaDerecha ? TipoGesto.DestinoAnterior : TipoGesto.DestinoSiguiente;
        return TipoGesto.Ninguno;
    }

    /// <summary>Índice de la pestaña vecina en la dirección dada (-1 anterior, +1 siguiente), o -1 si ya es la primera o la última: un gesto no da la vuelta.</summary>
    public static int Vecino(int indice, int cantidad, int direccion)
    {
        if (cantidad <= 0 || indice < 0 || indice >= cantidad) return -1;
        var destino = indice + Math.Sign(direccion);
        return destino < 0 || destino >= cantidad ? -1 : destino;
    }

    /// <summary>Dirección (-1 / +1) de un gesto de vecino, o 0 si no lo es.</summary>
    public static int Direccion(TipoGesto gesto) => gesto switch
    {
        TipoGesto.PestanaAnterior or TipoGesto.EntidadAnterior or TipoGesto.DestinoAnterior => -1,
        TipoGesto.PestanaSiguiente or TipoGesto.EntidadSiguiente or TipoGesto.DestinoSiguiente => +1,
        _ => 0,
    };

    /// <summary>
    /// Velocidad (dp/s) en el eje de las muestras al soltar: recorrido entre la primera muestra de la ventana final y la última, partido por su tiempo. Con menos de dos muestras en la ventana, 0.
    /// <paramref name="muestras"/> va en orden de tiempo (ms) con la posición (dp).
    /// </summary>
    public static double Velocidad(IReadOnlyList<(double Ms, double Valor)> muestras)
    {
        if (muestras.Count < 2) return 0;
        var ultima = muestras[^1];
        var primera = ultima;
        for (var i = muestras.Count - 2; i >= 0 && ultima.Ms - muestras[i].Ms <= VentanaVelocidadMs; i--) primera = muestras[i];
        var dt = ultima.Ms - primera.Ms;
        return dt <= 0 ? 0 : (ultima.Valor - primera.Valor) / dt * 1000;
    }

    /// <summary>Cuánto sigue el dedo una hoja que se está cerrando: 1:1 hacia abajo, con resistencia (un tercio) si tira hacia arriba, para que el gesto se sienta atado a la hoja.</summary>
    public static double DesplazamientoDeHoja(double dy) => dy >= 0 ? dy : dy * 0.33;
}
