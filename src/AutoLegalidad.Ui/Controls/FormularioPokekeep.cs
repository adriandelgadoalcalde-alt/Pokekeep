// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Ui.Controls;

/// <summary>
/// Base de todos los formularios propios de Pokekeep (E-01, 1.4.0). PKHeX corre como <c>SystemAware</c>: con la escala de Windows al 125 % o al 150 % el texto (fuente del sistema) crece, pero los tamaños
/// en píxeles que fijan estos formularios no. Con <see cref="AutoScaleMode.Dpi"/> y 96 ppp de diseño, WinForms multiplica al crear la ventana todo lo que se escribió en píxeles (tamaño de la ventana,
/// mínimos, huecos, márgenes, alturas y anchuras de cada control) por <c>DPI del sistema / 96</c>; el texto ya viene a su tamaño de la fuente del sistema. Lo que cada formulario escribe en píxeles
/// sigue siendo «píxeles a 100 %»: no hay que pensar en la escala al diseñar, y lo que se mide en tiempo de ejecución (<c>TextRenderer.MeasureText</c>, <c>PreferredSize</c>) ya es físico.
/// </summary>
public abstract class FormularioPokekeep : Form
{
    /// <summary>Los píxeles de diseño de todos los formularios: 96 ppp (100 %).</summary>
    public const float PpiDeDiseno = 96f;

    private bool _escalaPendiente;

    /// <summary>
    /// Declara la escala de diseño con el diseño suspendido, como hace el diseñador de Visual Studio en <c>InitializeComponent</c>: dar <c>AutoScaleDimensions</c> o <c>AutoScaleMode</c> con el diseño activo
    /// hace que WinForms aplique la escala AL MOMENTO, cuando el formulario aún no tiene ni un control, y la da por hecha (la anota como ya aplicada): después no escala nada de lo que el formulario
    /// añade en su constructor. El diseño se reanuda al crearse la ventana, cuando ya está todo puesto, y ahí se multiplica lo escrito en píxeles por <c>DPI / 96</c>.
    /// </summary>
    protected FormularioPokekeep()
    {
        SuspendLayout();
        _escalaPendiente = true;
        AutoScaleDimensions = new SizeF(PpiDeDiseno, PpiDeDiseno);
        AutoScaleMode = AutoScaleMode.Dpi;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        if (_escalaPendiente)
        {
            _escalaPendiente = false;
            ResumeLayout(true);
        }
        base.OnHandleCreated(e);
    }

    private bool _ajustando;

    /// <summary>
    /// Las etiquetas ancladas arriba o abajo con una altura escrita en píxeles no crecen solas cuando el texto necesita más líneas (escala del sistema alta, o el texto en inglés frente al castellano). Después
    /// de cada diseño se les da la altura que su texto pide a su ancho, solo si no les cabe: nunca se encogen, así que al 100 % con texto que cabe no cambia nada.
    /// </summary>
    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (_ajustando) return;
        _ajustando = true;
        try
        {
            if (AjustarEtiquetas(this)) PerformLayout();
        }
        finally { _ajustando = false; }
    }

    private static bool AjustarEtiquetas(Control raiz)
    {
        var cambio = false;
        foreach (Control c in raiz.Controls)
        {
            if (c is Label { AutoSize: false, Dock: DockStyle.Top or DockStyle.Bottom, Text.Length: > 0, Width: > 0 } l)
            {
                var pide = TextRenderer.MeasureText(l.Text, l.Font, new Size(Math.Max(l.Width - l.Padding.Horizontal, 1), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.TextBoxControl).Height + l.Padding.Vertical + 2;
                if (pide > l.Height) { l.Height = pide; cambio = true; }
            }
            if (c.HasChildren) cambio |= AjustarEtiquetas(c);
        }
        return cambio;
    }
}
