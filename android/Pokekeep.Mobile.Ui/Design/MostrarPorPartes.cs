// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Monta una lista larga por partes (1.3.3): los primeros elementos en el mismo fotograma y el resto uno por fotograma, con prioridad de fondo. Medido en la noche de fluidez:
/// abrir el editor costaba 160-330 ms de maqueta en el PC (bastante más en el móvil) porque cada sección de la pestaña (cada una con decenas de campos y cuadros de texto)
/// se creaba y se medía antes de enseñar nada. Así, la cabecera y la primera sección salen al momento y las de debajo, que aún no se ven, llegan mientras entra la página.
/// <para>Se usa en lugar de <c>ItemsSource</c>: <c>d:MostrarPorPartes.Fuente="{Binding Secciones}"</c>. Solo el vaciado de la lista (cambiar de Pokémon o de pestaña)
/// vuelve a empezar por partes; añadir, quitar o sustituir un elemento ya enseñado se aplica al momento, para no mover lo que el usuario está editando.</para>
/// </summary>
public sealed class MostrarPorPartes : AvaloniaObject
{
    private MostrarPorPartes() { }

    public static readonly AttachedProperty<IList?> FuenteProperty = AvaloniaProperty.RegisterAttached<MostrarPorPartes, ItemsControl, IList?>("Fuente");
    /// <summary>Cuántos elementos salen en el primer fotograma (2 por defecto).</summary>
    public static readonly AttachedProperty<int> InmediatosProperty = AvaloniaProperty.RegisterAttached<MostrarPorPartes, ItemsControl, int>("Inmediatos", 2);
    private static readonly AttachedProperty<Espejo?> EspejoProperty = AvaloniaProperty.RegisterAttached<MostrarPorPartes, ItemsControl, Espejo?>("Espejo");

    public static IList? GetFuente(ItemsControl c) => c.GetValue(FuenteProperty);
    public static void SetFuente(ItemsControl c, IList? v) => c.SetValue(FuenteProperty, v);
    public static int GetInmediatos(ItemsControl c) => c.GetValue(InmediatosProperty);
    public static void SetInmediatos(ItemsControl c, int v) => c.SetValue(InmediatosProperty, v);

    static MostrarPorPartes()
    {
        FuenteProperty.Changed.AddClassHandler<ItemsControl>((c, e) =>
        {
            c.GetValue(EspejoProperty)?.Soltar();
            if (e.NewValue is IList fuente)
            {
                var espejo = new Espejo(c, fuente);
                c.SetValue(EspejoProperty, espejo);
                c.ItemsSource = espejo.Destino;
                espejo.Empezar();
            }
            else { c.SetValue(EspejoProperty, null); c.ItemsSource = null; }
        });
    }

    /// <summary>Copia de la fuente que el ItemsControl enseña. Invariante: <see cref="Destino"/> es siempre un prefijo de la fuente.</summary>
    private sealed class Espejo
    {
        private readonly ItemsControl _control;
        private readonly IList _fuente;
        private int _version;
        /// <summary>Desde un vaciado hasta que la cadena ha traído todo: lo que se añade más allá de lo enseñado lo trae la cadena, no entra de golpe.</summary>
        private bool _enCurso;
        public ObservableCollection<object?> Destino { get; } = [];
        private int Inmediatos => Math.Max(1, GetInmediatos(_control));

        public Espejo(ItemsControl control, IList fuente)
        {
            _control = control; _fuente = fuente;
            if (fuente is INotifyCollectionChanged n) n.CollectionChanged += AlCambiar;
        }

        public void Soltar()
        {
            _version++;
            if (_fuente is INotifyCollectionChanged n) n.CollectionChanged -= AlCambiar;
        }

        public void Empezar()
        {
            var version = ++_version;
            _enCurso = true;
            Destino.Clear();
            while (Destino.Count < _fuente.Count && Destino.Count < Inmediatos) Destino.Add(_fuente[Destino.Count]);
            Seguir(version);
        }

        // Prioridad de fondo: la maqueta y el pintado del fotograma van antes; cada elemento llega en el siguiente hueco libre. La primera vuelta se encola aunque
        // la fuente aún esté vacía: quien la vacía suele rellenarla justo después, en el mismo paso.
        private void Seguir(int version) => Dispatcher.UIThread.Post(() =>
        {
            if (version != _version) return;
            if (Destino.Count >= _fuente.Count) { _enCurso = false; return; }
            Destino.Add(_fuente[Destino.Count]);
            Seguir(version);
        }, DispatcherPriority.Background);

        private void AlCambiar(object? emisor, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add when e.NewStartingIndex >= 0:
                    for (var i = 0; i < e.NewItems!.Count; i++)
                    {
                        var indice = e.NewStartingIndex + i;
                        // Ya completo: entra al momento. Montando por partes: entra si cae dentro de lo enseñado o si aún no se ha llegado a los inmediatos.
                        if (!_enCurso ? indice <= Destino.Count : indice < Destino.Count || (indice == Destino.Count && Destino.Count < Inmediatos))
                            Destino.Insert(indice, e.NewItems[i]);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove when e.OldStartingIndex >= 0:
                    for (var i = e.OldItems!.Count - 1; i >= 0; i--)
                        if (e.OldStartingIndex + i < Destino.Count) Destino.RemoveAt(e.OldStartingIndex + i);
                    break;
                case NotifyCollectionChangedAction.Replace when e.NewStartingIndex >= 0:
                    for (var i = 0; i < e.NewItems!.Count; i++)
                        if (e.NewStartingIndex + i < Destino.Count) Destino[e.NewStartingIndex + i] = e.NewItems[i];
                    break;
                default:
                    Empezar();   // vaciado (otro Pokémon u otra pestaña) o movimiento: se vuelve a montar por partes
                    break;
            }
        }
    }
}
