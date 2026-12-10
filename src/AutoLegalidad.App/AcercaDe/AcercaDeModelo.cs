// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace AutoLegalidad.Ui.AcercaDe;

/// <summary>Una versión del historial de novedades de Pokekeep (resumido de la bitácora del proyecto).</summary>
public sealed record NovedadVersion(string Version, string Fecha, string Resumen, IReadOnlyList<string> Novedades);

/// <summary>Un componente de terceros con su licencia y cómo se usa (los mismos que <c>NOTICE.md</c>).</summary>
public sealed record Credito(string Componente, string Licencia, string Uso);

/// <summary>
/// Contenido de la ventana «Acerca de Pokekeep» (familia Keep): nombre, versión real, autoría, créditos y licencias y novedades por versión. Sin dependencias de WinForms para poder
/// probarlo; <see cref="VentanaAcercaDe"/> solo lo pinta. Todo en castellano de España.
/// </summary>
public static class AcercaDeModelo
{
    public const string Nombre = "Pokekeep";
    public static string Lema => AppIdioma.T("PKHeX portable en castellano con «Legalizar automáticamente».", "Portable PKHeX with “Legalize automatically”.");
    /// <summary>Lema de la app de Android (1.0.0): la de Windows sigue siendo el PKHeX portable.</summary>
    public static string LemaAndroid => AppIdioma.T("El editor de partidas de PKHeX en tu móvil, con «Legalizar automáticamente».", "PKHeX’s save editor on your phone, with “Legalize automatically”.");
    public static string Autoria => AppIdioma.T("Pokekeep está diseñado y desarrollado por IncrediBad. Es una herramienta de la familia Keep (Terrakeep, Starvekeep, ServidorKeep...), con el mismo estándar de calidad que el resto.", "Pokekeep is designed and developed by IncrediBad. It is a tool of the Keep family (Terrakeep, Starvekeep, ServidorKeep...), with the same quality standard as the rest.");
    public static string Licencia => AppIdioma.T("Pokekeep se publica bajo la licencia GNU GPL v3.0 o posterior, la misma que PKHeX, de la que es una obra derivada. Todo el código propio lleva esa cabecera.", "Pokekeep is published under the GNU GPL v3.0 or later license, the same as PKHeX, of which it is a derivative work. All of its own code carries that header.");
    public static string AvisoEventos => AppIdioma.T("Datos de eventos: este paquete incluye una base de datos derivada de EventsGallery (Project Pokémon), que no declara licencia. El repositorio no contiene ninguno de sus ficheros y Pokekeep no muestra ni publica títulos de eventos. Si eres autor de EventsGallery y no estás de acuerdo con este uso, abre una incidencia en el repositorio y se retiran.", "Event data: this package includes a database derived from EventsGallery (Project Pokémon), which declares no license. The repository contains none of its files and Pokekeep does not show or publish event titles. If you are an EventsGallery author and do not agree with this use, open an issue in the repository and they will be removed.");
    public static string AvisoMarcas => AppIdioma.T("Pokémon y sus nombres, formas y datos son marcas y contenido de Nintendo, Creatures Inc. y GAME FREAK inc. Pokekeep es una herramienta no oficial y no está afiliada ni respaldada por ellos. No se distribuyen ROMs, partidas guardadas ni claves.", "Pokémon and its names, forms and data are trademarks and content of Nintendo, Creatures Inc. and GAME FREAK inc. Pokekeep is an unofficial tool and is not affiliated with or endorsed by them. No ROMs, saves or keys are distributed.");
    public static string AvisoPrivacidad => AppIdioma.T("Tus guardados y los datos del entrenador se quedan en tu equipo: Pokekeep no usa la red y nunca los envía a ningún servicio externo.", "Your saves and trainer data stay on your device: Pokekeep does not use the network and never sends them to any external service.");

    public static IReadOnlyList<Credito> Creditos => [
        new(AppIdioma.T("PKHeX, de Kurt «kwsch» y colaboradores (github.com/kwsch/PKHeX)", "PKHeX, by Kurt “kwsch” and contributors (github.com/kwsch/PKHeX)"), "GPL-3.0-or-later", AppIdioma.T("Base del producto: el editor y el motor de legalidad (PKHeX.Core) en su versión 26.12.02, sin cambios de legalidad.", "Foundation of the product: the editor and the legality engine (PKHeX.Core) in its version 26.12.02, with no legality changes.")),
        new(AppIdioma.T("Auto Legality Mod, de PKHeX-Plugins (santacrab2, architdate)", "Auto Legality Mod, from PKHeX-Plugins (santacrab2, architdate)"), "MIT", AppIdioma.T("Motor de generación, encapsulado tras un adaptador propio; cada resultado se vuelve a comprobar con el Core oficial.", "Generation engine, encapsulated behind its own adapter; every result is checked again with the official Core.")),
        new(AppIdioma.T("Project Pokémon: EventsGallery", "Project Pokémon: EventsGallery"), AppIdioma.T("Sin licencia declarada", "No license declared"), AppIdioma.T("Fuente de los datos de eventos; ver el aviso de arriba.", "Source of the event data; see the notice above.")),
        new("Project Pokémon: PoGoEncTool", "AGPL-3.0", AppIdioma.T("Solo sus datos (ventanas de Pokémon GO); no se copia ni se enlaza su código.", "Only its data (Pokémon GO windows); its code is neither copied nor linked.")),
        new(AppIdioma.T("Localizador de Feebas: pret (pokeemerald, pokeruby, pokeplatinum) y PKHeXFeebasLocatorPlugin de BlackShark", "Feebas locator: pret (pokeemerald, pokeruby, pokeplatinum) and BlackShark's PKHeXFeebasLocatorPlugin"), AppIdioma.T("GPL-3.0 (complemento) / pret sin licencia declarada", "GPL-3.0 (plugin) / pret with no license declared"), AppIdioma.T("Los algoritmos salen del código de pret y las casillas, de sus mapas y de la tabla del complemento; ver docs/feebas.md.", "The algorithms come from pret's code and the tiles from its maps and the plugin's table; see docs/feebas.md.")),
        new("Microsoft.Data.Sqlite y SQLite", AppIdioma.T("MIT / Apache-2.0 / dominio público", "MIT / Apache-2.0 / public domain"), AppIdioma.T("Acceso a la base de datos del catálogo.", "Access to the catalog database.")),
        new(AppIdioma.T("Avalonia UI, SkiaSharp, CommunityToolkit.Mvvm y .NET para Android", "Avalonia UI, SkiaSharp, CommunityToolkit.Mvvm and .NET for Android"), "MIT", AppIdioma.T("Interfaz y plataforma de la app de Android.", "Interface and platform of the Android app.")),
        new("QRCoder / ZXing.Net", "MIT / Apache-2.0", AppIdioma.T("Crear y leer los códigos QR de los Pokémon (Android).", "Creating and reading Pokémon QR codes (Android).")),
        new(AppIdioma.T("Roboto y Noto Symbols", "Roboto and Noto Symbols"), "Apache-2.0 / SIL OFL 1.1", AppIdioma.T("Tipografía e iconos de la app de Android.", "Typeface and icons of the Android app.")),
        new(AppIdioma.T("Contenido Pokémon: imágenes, sonidos y datos", "Pokémon content: images, sounds and data"), "© Nintendo, Creatures Inc., GAME FREAK inc. / The Pokémon Company", AppIdioma.T("Vistas previas, iconos y logos sacados de los propios juegos; carátulas de WikiDex; gritos de PokeAPI. Pokekeep es una herramienta no oficial.", "Previews, icons and logos taken from the games themselves; box art from WikiDex; cries from PokeAPI. Pokekeep is an unofficial tool.")),
    ];

    /// <summary>De la más reciente a la más antigua. Resumido de <c>bitacora.md</c>; cada versión con su fecha real de publicación.</summary>
    public static IReadOnlyList<NovedadVersion> Novedades => [
        new("1.4.1", FechaVisible("10-dic-2026"), AppIdioma.T("Arreglos de Android: Mis archivos de Samsung y el resalte al pulsar.", "Android fixes: Samsung My Files and the press highlight."),
        [
            AppIdioma.T("«Mis archivos» de Samsung ya ofrece Pokekeep al tocar una partida .sav o main.", "Samsung’s My Files now offers Pokekeep when you tap a .sav or main save."),
            AppIdioma.T("Al pulsar una tarjeta se resalta entera en toda la app, las filas no saltan y los chips que se activan cambian de color mientras se pulsan.", "Pressing a card highlights all of it across the app, rows no longer jump and toggle chips change color while pressed."),
            AppIdioma.T("Arreglado: tras actualizar, la app podía abrirse con un error sobre la última partida recibida desde otra app.", "Fixed: after an update, the app could open with an error about the last save received from another app."),
        ]),
        new("1.4.0", FechaVisible("8-dic-2026"), AppIdioma.T("Herramientas nuevas, APK ligera y un arranque más rápido.", "New tools, a lite APK and a faster start."),
        [
            AppIdioma.T("Pokémon por lugar, incursiones variocolor de Escarlata y Púrpura, localizador de Feebas, cajas en el banco, órdenes de caja propios y «Completar el juego» que mira el banco.", "Pokémon by location, Scarlet and Violet shiny raids, a Feebas finder, boxes in the bank, your own box sorts and “Complete the game” that uses your bank."),
            AppIdioma.T("APK ligera de unos 190 MB junto a la completa, con la misma firma (clave de Pokekeep con rotación v3). En Android arranca en la mitad de tiempo y gasta menos memoria.", "A lite APK of about 190 MB next to the full one, with the same signature (Pokekeep’s key with v3 rotation). On Android it starts in half the time and uses less memory."),
            AppIdioma.T("Windows recibe Pokémon por lugar, Tus órdenes y Exportar para otro emulador. Arreglado: la Pokédex de Leyendas Arceus cambiaba la altura y el peso al guardar con Windows en español.", "Windows gets Pokémon by location, Your sorts and Export for another emulator. Fixed: the Legends: Arceus Pokédex changed height and weight on saving with Windows in Spanish."),
        ]),
        new("1.3.3", FechaVisible("6-dic-2026"), AppIdioma.T("Android más fluido, 120 Hz y cuatro novedades.", "A smoother Android app, 120 Hz and four new features."),
        [
            AppIdioma.T("120 Hz en los móviles que los tienen, con el ajuste Pantalla › «Frecuencia de refresco» (Automática, Máxima o Ahorro). Animaciones en el compositor y pestañas y editor que abren antes.", "120 Hz on phones that have it, with the Display › “Refresh rate” setting (Automatic, Maximum or Battery saver). Animations on the compositor, and tabs and the editor open faster."),
            AppIdioma.T("Atrás predictivo con gestos (Android 14 o posterior) y atajos del icono: Última partida, Abrir partida, Librería y Partidas.", "Predictive back with gestures (Android 14 or later) and app icon shortcuts: Last save, Open save, Library and Saves."),
            AppIdioma.T("Tarjeta del equipo para compartir como imagen (Pokémon › ⋮ › Compartir) y un destello cuando una edición hace variocolor a un Pokémon.", "Team card to share as an image (Pokémon › ⋮ › Share) and a sparkle when an edit makes a Pokémon shiny."),
        ]),
        new("1.3.2", FechaVisible("5-dic-2026"), AppIdioma.T("Corregir todo: lo que esté mal se arregla solo, salvo los clones.", "Fix everything: whatever is wrong gets fixed automatically, except clones."),
        [
            AppIdioma.T("Android (Partida › Integridad › «Corregir todo») y escritorio (Herramientas › «Corregir los Pokémon con problemas…»): los ilegales los legaliza el motor y lo nacido en otra edición pasa al ID de tu otro cartucho, en todas las generaciones. Un solo Deshacer.", "Android (Save › Integrity › “Fix everything”) and desktop (Tools › “Fix Pokémon with problems…”): the engine legalizes illegal Pokémon and those born in another edition move to your other cartridge’s ID, in every generation. A single Undo."),
            AppIdioma.T("Los variocolor también se corrigen y siguen siéndolo si su origen lo permite; si no, gana la legalidad y se dice. Los clones no se tocan.", "Shiny Pokémon are fixed too and stay shiny when their origin allows it; otherwise legality wins and you are told. Clones are left alone."),
            AppIdioma.T("Informe de la edición masiva: la lista ya no queda tapada por el detalle, se ve en inglés y en español, y la columna «Motivo» aparece al abrirlo.", "Bulk edit report: the list is no longer hidden under the details pane, it shows in English and Spanish, and the “Reason” column is visible when it opens."),
        ]),
        new("1.3.1", FechaVisible("4-dic-2026"), AppIdioma.T("Lo que nace en otra edición lleva el ID de tu otro cartucho: se acaban los avisos de «ID de Entrenador compartido en varias versiones».", "Pokémon born in another edition carry the ID of your other cartridge: no more “Trainer ID shared across versions” warnings."),
        [
            AppIdioma.T("Generaciones 3 a 9: tu mismo nombre, sexo e idioma con un ID fijo para cada edición; lo de tu propia edición sigue con tu ID. Pokekeep prefiere además tu edición exacta a la gemela.", "Generations 3 to 9: your same name, gender and language with a fixed ID for each edition; Pokémon from your own edition keep your ID. Pokekeep also prefers your exact edition over its twin."),
            AppIdioma.T("Android, Partida › Integridad: «Corregir el ID de otra edición» arregla lo que ya tienes, con un solo Deshacer; los variocolor y los clones no se tocan.", "Android, Save › Integrity: “Fix the ID from another edition” fixes what you already have, with a single Undo; shiny Pokémon and clones are left alone."),
            AppIdioma.T("Librería: 69 tarjetas coreanas con la Cinta Clásica ya no se ofrecen en partidas no coreanas de Gen 4, donde no pueden existir. En Android, la tarjeta «Hacia el 100 %» se ilumina entera al pulsarla.", "Library: 69 Korean cards with the Classic Ribbon are no longer offered in non-Korean Gen 4 saves, where they cannot exist. On Android, the “Towards 100%” card lights up fully when pressed."),
        ]),
        new("1.3.0", FechaVisible("4-dic-2026"), AppIdioma.T("«Hacia el 100 %» con 22 objetivos más y las estrellas de la Tarjeta de Liga de Espada y Escudo; en Android, gestos en todas las páginas, progreso del 100 % en Partida y el buscador «¿Dónde se edita…?».", "\"Towards 100%\" with 22 more goals and the Sword and Shield League Card stars; on Android, gestures on every page, 100% progress on the Save screen and the \"Where do I edit…?\" search."),
        [
            AppIdioma.T("Objetivos nuevos: Diglett de Alola, Espadas de la Justicia, Dojo y combates restringidos en Espada y Escudo; rango, Pokédex y ensoñación en Leyendas Arceus; bocadillos, Sala del Club, cámaras y Leyendas del Camino en Escarlata y Púrpura; Castillo Batalla en X e Y, y los diplomas del director de Gen 4 a 6.", "New goals: Alolan Diglett, Swords of Justice, Master Dojo and Restricted Sparring in Sword and Shield; rank, Pokédex and Reverie in Legends: Arceus; sandwiches, Club Room, camera effects and Snacksworth legendaries in Scarlet and Violet; Battle Chateau in X and Y, and the game director diplomas from Gen 4 to 6."),
            AppIdioma.T("Comprobado en el juego: las estrellas de la Tarjeta de Liga de Espada se guardan en la propia tarjeta; «Cumplir» de las medallas de Espada y Escudo ya no escribe un valor fuera de rango; Escarlata y Púrpura piden solo el Amuleto Iris.", "Checked in the game: the Sword League Card stars are stored in the card itself; \"Complete\" for Sword and Shield badges no longer writes an out-of-range value; Scarlet and Violet only ask for the Shiny Charm."),
            AppIdioma.T("Android: volver deslizando desde el borde izquierdo, cerrar hojas hacia abajo, cambiar de pestaña o de Pokémon deslizando de lado, pulsación larga con menú en las listas y vibración corta ajustable.", "Android: go back by swiping from the left edge, close sheets downwards, switch tab or Pokémon by swiping sideways, long press menu in lists and an adjustable short vibration."),
        ]),
        new("1.2.0", FechaVisible("3-dic-2026"), AppIdioma.T("«Hacia el 100 %» en todos los juegos, de Rojo y Azul a Leyendas Z-A, y Pokéwood de Negro 2 y Blanco 2 editable película a película.", "\"Towards 100%\" in every game, from Red and Blue to Legends: Z-A, and Pokéwood in Black 2 and White 2 editable film by film."),
        [
            AppIdioma.T("«Hacia el 100 %»: lo que mira el juego para dar la partida por completa, cuánto falta para cada cosa y un botón para cumplirla donde es seguro. En Android, la primera entrada del editor de partida; en Windows, el botón «Hacia el 100 %…» del editor de partidas.", "\"Towards 100%\": what the game checks before it counts the save as complete, how far each goal is and a button to complete it where that is safe. On Android, the first entry of the save editor; on Windows, the \"Towards 100%…\" button of the save editor."),
            AppIdioma.T("Estrellas de la ficha de Gen 3 a 5 con su condición leída en el código del juego, y editores nuevos: Torre Batalla de Rubí y Zafiro, símbolos del Frente de Esmeralda, estrellas del Metro de Negro y Blanco y del Pokéathlon.", "Trainer card stars from Gen 3 to 5 with the condition read in the game's code, and new editors: Ruby and Sapphire Battle Tower, Emerald Frontier symbols, Black and White Subway stars and Pokéathlon star."),
            AppIdioma.T("Gen 1-2 y 6-9: Hall de la Fama, diplomas, sellos, amuletos, medallas y, en Escarlata y Púrpura, historias, representantes, teraincursiones, estacas y recetas de MT. Las misiones de Leyendas Z-A se cuentan, pero no se marcan.", "Gen 1-2 and 6-9: Hall of Fame, diplomas, stamps, charms, badges and, in Scarlet and Violet, story chapters, representatives, Tera Raids, stakes and TM recipes. Legends: Z-A missions are counted, not marked."),
        ]),
        new("1.1.5", FechaVisible("16-nov-2026"), AppIdioma.T("Más topes leídos en el código de los juegos de DS, 3DS y Switch, y arreglados los valores que se guardaban distintos de lo escrito.", "More limits read from the games' code on DS, 3DS and Switch, and values that were saved differently from what was typed, fixed."),
        [
            AppIdioma.T("Topes con su fuente en el código del juego: horas jugadas de Gen 5 a Escarlata y Púrpura (999; Leyendas Z-A no para el reloj), Pokéathlon (200 por prueba, 149 en Disc Catch y un tope por récord), Metro Batalla (65.535), PWT (9.999), Festival (100), Galería Unión, Pokémon Link (999), Salón de la Fama de Gen 6 (9.999), usos del saco de Superentrenamiento, Puntos Batalla y Pokochos de BDSP (100).", "Limits sourced from the game's code: hours played from Gen 5 to Scarlet and Violet (999; Legends: Z-A does not stop the clock), Pokéathlon (200 per event, 149 in Disc Catch and a limit for each record), Battle Subway (65,535), PWT (9,999), Funfest (100), Join Avenue, Pokémon Link (999), Gen 6 Hall of Fame (9,999), Super Training bag uses, Battle Points and BDSP Poffins (100)."),
            AppIdioma.T("Arreglado en Android y Windows: las horas de los juegos de Switch (99.999 volvía como 34.463), la Mochila con HaX, el Castillo Batalla de Platino y HeartGold, las tiendas de la Galería Unión y el mueble del Enlace Global.", "Fixed on Android and Windows: Switch hours (99,999 came back as 34,463), the Bag with HaX, the Platinum and HeartGold Battle Castle, the Join Avenue shops and the Global Link furniture."),
            AppIdioma.T("Windows: ventanas que se paraban con un error o guardaban 0 o 44 (horas del entrenador, Estilo de X e Y, base secreta de Rubí Omega y Zafiro Alfa, constantes de eventos, sociabilidad, concursos y fecha de Escarlata, Púrpura y Z-A).", "Windows: windows that stopped with an error or saved 0 or 44 (trainer hours, X and Y Style, Omega Ruby and Alpha Sapphire secret bases, event constants, sociability, contest stats and the Scarlet, Violet and Z-A dates)."),
        ]),
        new("1.1.4", FechaVisible("15-nov-2026"), AppIdioma.T("Más topes medidos contra los propios juegos, en Android y en Windows.", "More limits measured against the games themselves, on Android and Windows."),
        [
            AppIdioma.T("Topes con su fuente en el código del juego: horas de Oro, Plata y Cristal (999), Pokéathlon (999), bonguris (99), reloj de Rubí, Zafiro y Esmeralda, Galería Unión, dinero (999.999) y Torre Batalla de BDSP, estrellas de un donut (5) y estadística final de Gen 1 y 2 (999).", "Limits sourced from the game's code: Gold, Silver and Crystal hours (999), Pokéathlon (999), Apricorns (99), the Ruby, Sapphire and Emerald clock, Join Avenue, BDSP money (999,999) and Battle Tower, donut stars (5) and the Gen 1 and 2 final stat (999)."),
            AppIdioma.T("Windows: la cantidad de un objeto de Pokémon Link se guardaba en un byte y 300 volvía como 44; ahora se queda en 255. La Torre Batalla de Espada y Escudo llega a 300, como en el juego.", "Windows: a Pokémon Link item quantity was saved in one byte and 300 came back as 44; it now stops at 255. The Sword and Shield Battle Tower goes up to 300, as in the game."),
        ]),
        new("1.1.3", FechaVisible("15-nov-2026"), AppIdioma.T("Android: un número demasiado grande se queda en el máximo del juego.", "Android: a number that is too big stops at the game's maximum."),
        [
            AppIdioma.T("Si escribes 999999999 en un valor de la partida (Pokéathlon, torres, récords, concursos, dinero, puntos, la Mochila…), el campo pasa al máximo del juego y lo dice debajo, en vez de rechazarlo.", "Type 999999999 in a save value (Pokéathlon, towers, records, contests, money, points, the Bag…) and the field changes to the game's maximum and says so underneath, instead of refusing it."),
            AppIdioma.T("Topes leídos en el código de los juegos: horas jugadas (999 en Gen 3 y 4, 255 en Gen 1), récords de Gen 3, Salto Pokémon y A por bayas, rachas de la Maison y del Árbol Batalla (9999) y el récord de cada prueba del Pokéathlon.", "Limits read in the games' code: hours played (999 in Gen 3 and 4, 255 in Gen 1), Gen 3 records, Pokémon Jump and Dodrio Berry Picking, Battle Maison and Battle Tree streaks (9,999) and each Pokéathlon event record."),
        ]),
        new("1.1.2", FechaVisible("15-nov-2026"), AppIdioma.T("Android: editar la partida ya no pide «Aplicar» a cada cambio.", "Android: editing the save no longer asks you to “Apply” every change."),
        [
            AppIdioma.T("Sin la barra «campos cambiados sin aplicar» ni las preguntas «¿Hacer?» y «¿Salir sin aplicar?». Lo que cambias se escribe al salir del editor, al pulsar una acción o al guardar, y el aviso que sale lleva «Deshacer».", "No more “fields changed, not applied” bar and no more “Do it?” or “Leave without applying?” questions. Your changes are written when you leave the editor, press an action or save, and the message that follows has “Undo”."),
            AppIdioma.T("El editor del Pokémon sigue igual: «Aplicar» lo mete en su casilla, como en PKHeX.", "The Pokémon editor is unchanged: “Apply” puts it in its slot, as in PKHeX."),
            AppIdioma.T("Desafíos: «Ir al jefe» en las Torres Batalla de Espada y Escudo y de Diamante Brillante y Perla Reluciente, con los números del código del juego. El Árbol Batalla se queda en 9999 con «Máximo».", "Challenges: “Go to the boss” in the Sword and Shield and Brilliant Diamond and Shining Pearl Battle Towers, with numbers from the game code. “Max” leaves the Battle Tree at 9999."),
        ]),
        new("1.1.1", FechaVisible("15-nov-2026"), AppIdioma.T("«Añadir evento» ya enseña los eventos.", "“Add event” now shows the events."),
        [
            AppIdioma.T("La 1.1.0 llevaba en el APK y en el ZIP un catálogo anterior a «Añadir evento», y la lista salía vacía en todos los juegos. Ahora va el catálogo actual, con las tarjetas de Regalo Misterioso de Gen 4 en todos los juegos que las reciben.", "1.1.0 shipped an older catalog in the APK and the ZIP, from before “Add event”, so the list was empty in every game. Both now carry the current catalog, with Gen 4 Mystery Gift cards in every game that can receive them."),
            AppIdioma.T("Librería de Android: un poco más de aire entre la cabecera, la lista y la paginación.", "Android Library: a little more room between the header, the list and the page buttons."),
        ]),
        new("1.1.0", FechaVisible("14-nov-2026"), AppIdioma.T("Desafíos al máximo, insignias del Pokéathlon y Pokémon de evento en la casilla vacía.", "Challenges at max, Pokéathlon medals and event Pokémon in empty slots."),
        [
            AppIdioma.T("Frente Batalla, Metro, Maison, Árbol y torres: «Ir al jefe» deja la racha justo antes del combate contra el jefe (plata u oro) y «Máximo» la sube al tope del juego. «Ir al jefe» usa el combate del jefe del código de los juegos o de las guías públicas y deja la racha en el último punto donde el juego puede guardar; en las torres que van por rango, el botón explica por qué no.", "Battle Frontier, Subway, Maison, Tree and towers: “Go to boss” sets the streak right before the boss battle (silver or gold) and “Max” raises it to the game’s cap. “Go to boss” uses the boss battle from the games’ code or public guides and leaves the streak at the last point where the game can save; in towers that go by rank, the button explains why not."),
            AppIdioma.T("Editores nuevos para la Torre de DBPR, el PWT, los PB del Metro, la Colina Entrenador de Esmeralda y la Royale de Z-A.", "New editors for the BDSP tower, the PWT, Subway BP, Emerald’s Trainer Hill and the Z-A Royale."),
            AppIdioma.T("Pokéathlon: «Todo al máximo» (insignias, récords, puntos y contadores) y «Elegir Pokémon…» para colocar en un curso cualquiera del equipo o de las cajas. En HGSS, el editor del Pokémon tiene sus cinco insignias con «Dar las cinco».", "Pokéathlon: “Max everything” (medals, records, points and counters) and “Choose Pokémon…” to place any party or box Pokémon on a course. In HGSS, the Pokémon editor shows its five medals with “Give all five”."),
            AppIdioma.T("«Añadir evento…» en el menú de la casilla vacía: primero los eventos repartidos para ese juego y aparte los de juegos anteriores que admite por transferencia, todos legales, también en Gen 1 y 2.", "“Add event…” in the empty slot menu: first the events distributed for that game, then the ones from earlier games it accepts by transfer, all legal, Gen 1 and 2 included."),
        ]),
        new("1.0.1", FechaVisible("26-oct-2026"), AppIdioma.T("Android: ninguna palabra partida ni texto recortado con letra grande.", "Android: no split words or clipped text with large text sizes."),
        [
            AppIdioma.T("Los textos ya no se parten a mitad de palabra en móviles de 360 dp ni con letra grande: «Pokémon» en la barra inferior, la marca de la cabecera y las etiquetas del editor, los ajustes, el banco y las hojas de confirmación. La etiqueta baja su valor a la línea siguiente, las filas de botones se apilan y, como último recurso, el texto se reduce un poco (nunca por debajo de 10 dp).", "Text no longer breaks in the middle of a word on 360 dp phones or with large text: “Pokémon” in the bottom bar, the header logo and the labels in the editor, settings, bank and confirmation sheets. Labels move their value to the next line, button rows stack and, as a last resort, the text shrinks slightly (never below 10 dp)."),
            AppIdioma.T("Tampoco se recorta ningún texto: el botón «Volver a Herramientas», los textos de orden, el selector de caja y los botones segmentados bajan de línea; los valores de las estadísticas base no parten sus cifras.", "No text is clipped either: the “Back to Tools” button, sort labels, the box picker and segmented buttons wrap; base stat values no longer split their digits."),
            AppIdioma.T("En horizontal con el teclado abierto, el aviso de solo lectura del editor ya no saca de la pantalla la barra de acciones. Chips y filtros de al menos 48 dp de ancho, casillas de caja de 48 dp a 360 dp y el icono del objeto equipado en su tamaño.", "In landscape with the keyboard open, the editor’s read-only notice no longer pushes the action bar off the screen. Chips and filters at least 48 dp wide, 48 dp box slots at 360 dp and the held item icon at its normal size."),
            AppIdioma.T("Ajustes de Showdown en castellano: «del» y «al» en vez de «de el» y «a el». En Windows solo cambia el número de versión.", "Showdown settings in Spanish say “del” and “al” instead of “de el” and “a el”. On Windows only the version number changes."),
        ]),
        new("1.0.0", FechaVisible("21-oct-2026"), AppIdioma.T("Pokekeep para Android: la primera versión estable.", "Pokekeep for Android: the first stable version."),
        [
            AppIdioma.T("PKHeX pasa de la 26.08.26 a la 26.10.18, con ALM 26.10.18 y los datos de Pokémon GO más recientes. Reglas nuevas del Core: Rojo Fuego y Verde Hoja de la Consola Virtual de Switch al pasar a HOME, experiencia mínima para los EV de Gen. 3 y 4, cría encadenada de Gen. 1 y de Oro HeartGold/Plata SoulSilver, y el Greninja de la WCS 2026.", "PKHeX moves from 26.08.26 to 26.10.18, with ALM 26.10.18 and the latest Pokémon GO data. New Core rules: FireRed and LeafGreen from Switch Virtual Console when moving to HOME, minimum experience for the EVs of Gen. 3 and 4, chained breeding in Gen. 1 and in HeartGold/SoulSilver, and the 2026 WCS Greninja."),
            AppIdioma.T("Con esas reglas, algunos Pokémon cambian de veredicto: en los guardados de prueba, 5 de 32.599 (cuatro Smeargle de nivel 5 de Esmeralda pasan a ilegales por EV sin la experiencia necesaria y un Dratini de Negro 2 pasa a legal por la cría encadenada).", "With those rules, some Pokémon change verdict: in the test saves, 5 out of 32,599 (four level 5 Smeargle in Emerald become illegal because their EVs lack the required experience, and a Black 2 Dratini becomes legal through chained breeding)."),
            AppIdioma.T("PKHeX ya no importa el Pokémon a tu partida al escribirlo en una casilla (entrenador actual, Pokédex y récords): Pokekeep escribe el resultado tal cual, como antes, y Deshacer sigue dejando la partida byte a byte como estaba.", "PKHeX no longer imports the Pokémon into your save when it is written to a slot (current trainer, Pokédex and records): Pokekeep writes the result as is, as before, and Undo still leaves the save byte for byte as it was."),
            AppIdioma.T("Las tarjetas de Flabébé del Centro Pokémon con escala fija conservan su escala cuando Pokekeep elige la fecha, y ya no se confunden con la tarjeta gemela de escala aleatoria.", "The Pokémon Center Flabébé cards with a fixed scale keep their scale when Pokekeep picks the date, and are no longer mixed up with the twin card with a random scale."),
            AppIdioma.T("Vídeos de batalla de Gen. 4 en Platino y HeartGold/SoulSilver: se ven los equipos de los cuatro vídeos y se importan o exportan, cifrados o sin cifrar. Cintas de regalo de Gen. 3 y 4 con «Todas legales» y «Restablecer».", "Gen 4 Battle Videos in Platinum and HeartGold/SoulSilver: you can see the teams of the four videos and import or export them, encrypted or not. Gen 3 and 4 gift ribbons with “All legal” and “Reset”."),
            AppIdioma.T("Fondos de caja como en PKHeX 26.10.18: los nombres propios de cada juego, un fondo por caja en Colosseum, XD y Battle Revolution, y «Mi fondo» de Pokémon Box Rubí y Zafiro. Las cartas de Gen. 3 permiten elegir la letra de Unown.", "Box wallpapers as in PKHeX 26.10.18: each game’s own names, one wallpaper per box in Colosseum, XD and Battle Revolution, and “My Wallpaper” in Pokémon Box Ruby & Sapphire. Gen 3 mail lets you pick Unown’s letter."),
            AppIdioma.T("Dos ajustes nuevos: «Severidad si el entrenador actual no es el esperado» (Legalidad) y «Pasar de Gen. 3 a HOME directamente» (Conversión), que deja al Pokémon con el origen de Rojo Fuego o Verde Hoja de Switch Online. La ficha enseña la marca de origen de Game Boy Advance.", "Two new settings, shown with PKHeX’s own names: CurrentHandlerMismatch (Legality), the severity when the current trainer is not the expected one, and IsPreferredTransferVirtualHOME (Conversion), which goes from Gen 3 to HOME directly and leaves the Pokémon with the FireRed or LeafGreen Switch Online origin. The sheet shows the Game Boy Advance origin mark."),
            AppIdioma.T("Catálogo, caché de soluciones y bases de datos de Android reconstruidos con el Core nuevo.", "Catalog, solution cache and Android databases rebuilt with the new Core."),
            AppIdioma.T("Primera versión estable de Pokekeep para Android: el editor completo de PKHeX con «Legalizar automáticamente» en el móvil, con la misma comprobación oficial del Core que en Windows.", "First stable version of Pokekeep for Android: PKHeX’s full editor with “Legalize automatically” on your phone, with the same official Core check as on Windows."),
            AppIdioma.T("Cajas, equipo y «Otros» en una sola vista, con modo arrastre (la caja arriba y el equipo debajo), búsqueda que te lleva al Pokémon, selección de varios y menú de caja.", "Boxes, party and “Other” in a single view, with drag mode (the box on top and the party below), a search that takes you to the Pokémon, multi-selection and a box menu."),
            AppIdioma.T("Vistas previas e iconos sacados de cada juego, de Gen. 1 a Leyendas Z-A (también huevos), etiquetas de tipo con el color de Escarlata/Púrpura, carátulas y logos de cada juego, y gritos.", "Previews and icons taken from each game, from Gen 1 to Legends: Z-A (eggs too), type badges with Scarlet/Violet colors, box art and logos of each game, and cries."),
            AppIdioma.T("Edición masiva («Solo los ilegales» legaliza y borra los bytes de basura), «Completar el juego», Librería, Mochila, Partida, banco de Pokémon, cobertura y plantillas de equipo.", "Bulk edit (“Illegal only” legalizes and clears trash bytes), “Complete the game”, Library, Bag, Save, Pokémon bank, team coverage and templates."),
            AppIdioma.T("Todo en español de España y en inglés, con cambio en vivo; tema claro y oscuro, letra grande, TalkBack y el gesto de atrás de Android.", "Everything in Spanish (Spain) and English, switchable live; light and dark themes, large text, TalkBack and the Android back gesture."),
            AppIdioma.T("«Legalizar» de un Pokémon suelto borra también los bytes de basura sin tocar nada más, y el APK va compactado sin perder calidad.", "“Legalize” on a single Pokémon also clears trash bytes without touching anything else, and the APK is compacted without losing quality."),
        ]),
        new("0.7.0", FechaVisible("8-oct-2026"), AppIdioma.T("Cimientos para la versión de Android: nada cambia en Windows.", "Foundations for the Android version: nothing changes on Windows."),
        [
            AppIdioma.T("El núcleo de Pokekeep (coordinadores, operaciones masivas, datos de la Librería, ajustes y textos) se separa de la interfaz de PKHeX para poder compartirlo con la futura versión de Android. En Windows todo funciona igual.", "Pokekeep’s core (coordinators, bulk operations, Library data, settings and texts) is separated from PKHeX’s interface so that it can be shared with the future Android version. On Windows everything works the same."),
            AppIdioma.T("El motor ya puede ejecutarse dentro del propio programa, la identidad de los binarios y las rutas del registro de fallos se reciben desde fuera y los hilos de la búsqueda de semillas son configurables (por defecto, los de siempre).", "The engine can now run inside the program itself, the identity of the binaries and the failure log paths are received from outside, and the seed-search threads are configurable (by default, the usual ones)."),
            AppIdioma.T("El catálogo se divide en lo que usa el producto y lo que solo usa el PC al construir la base de datos; el contrato con el motor se serializa sin reflexión y con el mismo JSON de antes.", "The catalog is split into what the product uses and what only the PC uses when building the database; the contract with the engine is serialized without reflection and with the same JSON as before."),
            AppIdioma.T("La caché de soluciones se ha recalculado con el motor de esta versión.", "The solution cache has been recalculated with this version’s engine."),
        ]),
        new("0.6.6", FechaVisible("8-oct-2026"), AppIdioma.T("Auditoría de Fable: más rigor con HOME, con el nombre del entrenador y con el origen de GO.", "Fable audit: more rigor with HOME, the trainer name and the GO origin."),
        [
            AppIdioma.T("Con el ajuste «Sin HOME (con riesgo)», lo único que se perdona es la matrícula de HOME: un movimiento, una evolución o una cinta que solo valdrían tras pasar por HOME ya no se aceptan, tampoco en un Pokémon nativo.", "With the “Without HOME (risky)” setting, the only thing forgiven is the HOME tracker: a move, an evolution or a ribbon that would only be valid after passing through HOME is no longer accepted, not even on a native Pokémon."),
            AppIdioma.T("Un Pokémon tuyo de Pokémon GO (o de otra generación) sin matrícula conserva su origen con ese ajuste y sale como «Necesita pasar por HOME», nunca como legal; si ya estaba bien, no se reescribe nada.", "A Pokémon of yours from Pokémon GO (or from another generation) without a tracker keeps its origin with that setting and comes out as “Needs to pass through HOME”, never as legal; if it was already fine, nothing is rewritten."),
            AppIdioma.T("El nombre de tu entrenador nunca sale recortado: si no cabe en la generación de un origen, se descarta ese origen y se explica en «Ver cambios».", "Your trainer’s name is never trimmed: if it doesn’t fit in an origin’s generation, that origin is discarded and it is explained in “View changes”."),
            AppIdioma.T("La segunda opinión de la interfaz usa siempre la severidad por defecto de PKHeX, sin tocar sus ajustes desde hilos en segundo plano.", "The interface’s second opinion always uses PKHeX’s default severity, without touching its settings from background threads."),
            AppIdioma.T("Un Pokémon de Consola Virtual con tu nombre y tu TID cuenta como entrenador original tuyo; sin nombre de entrenador en la partida, Pokekeep avisa en vez de inventarse uno.", "A Virtual Console Pokémon with your name and your TID counts as yours as original trainer; with no trainer name in the save, Pokekeep warns instead of making one up."),
            AppIdioma.T("Mensajes más honestos (una imposibilidad de un origen concreto ya no dice que la especie no exista), «Añadir a la caja» respeta las casillas protegidas, la edición masiva relee el ajuste de HOME al aplicar y la ficha exportada de la Librería no lleva títulos de eventos.", "More honest messages (an impossibility of a specific origin no longer says that the species doesn’t exist), “Add to box” respects protected slots, bulk editing rereads the HOME setting when applying and the exported Library summary carries no event titles."),
        ]),
        new("0.6.5", FechaVisible("8-oct-2026"), AppIdioma.T("Origen propio primero: tus Pokémon, con tu entrenador.", "Your own origin first: your Pokémon, with your trainer."),
        [
            AppIdioma.T("Al legalizar sin pista, completar el juego y crear desde la Librería, Pokekeep prefiere un origen capturado o criado en tu juego con el entrenador de tu partida; el entrenador original ajeno solo queda cuando el Core no admite otra ruta (intercambios con personajes, eventos con entrenador propio).", "When legalizing without a hint, completing the game and creating from the Library, Pokekeep prefers an origin caught or bred in your game with your save’s trainer; another original trainer is only kept when the Core allows no other route (trades with characters, events with their own trainer)."),
            AppIdioma.T("Si hace falta otro juego o generación, el entrenador original sigue siendo el de tu partida, con su nombre real; si el nombre no cabe en esa generación (longitud o caracteres), se explica y no se inventa otro.", "If another game or generation is needed, the original trainer is still your save’s, with its real name; if the name doesn’t fit in that generation (length or characters), it is explained and no other is made up."),
            AppIdioma.T("En las evoluciones por intercambio el entrenador anterior eres tú, no un «amigo» inventado.", "In trade evolutions the previous trainer is you, not a made-up “friend”."),
            AppIdioma.T("«Ver cambios» explica el origen: propio, con otro entrenador, transferido desde otro juego o entrenador anterior. La ficha de la Librería dice quién figura como entrenador original.", "“View changes” explains the origin: your own, with another trainer, transferred from another game, or previous trainer. The Library summary says who appears as the original trainer."),
            AppIdioma.T("Lo que ya es tuyo se conserva: un Pokémon con entrenador original ajeno no se pasa a tu entrenador.", "What is already yours is kept: a Pokémon with another original trainer isn’t moved to your trainer."),
        ]),
        new("0.6.4", FechaVisible("7-oct-2026"), AppIdioma.T("Ventana «Acerca de Pokekeep» propia, con créditos, licencias y estas novedades.", "Its own “About Pokekeep” window, with credits, licenses and these release notes."),
        [
            AppIdioma.T("Nueva entrada «Acerca de Pokekeep» en el menú Opciones, con la versión real, la autoría, los créditos y licencias y las novedades por versión.", "New “About Pokekeep” entry in the Options menu, with the real version, the authorship, the credits and licenses and the release notes per version."),
            AppIdioma.T("Paquete reconstruido con el mismo proceso de verificación (auditoría de privacidad, manifiesto SHA-256 y humo con interfaz real sobre una copia de un guardado de prueba).", "Package rebuilt with the same verification process (privacy audit, SHA-256 manifest and smoke test with the real interface on a copy of a test save)."),
        ]),
        new("0.6.3", FechaVisible("7-oct-2026"), AppIdioma.T("Eventos, informe de cobertura y más casos de cría.", "Events, coverage report and more breeding cases."),
        [
            AppIdioma.T("«Preferir la versión de evento» en la edición masiva y en «Completar el juego»; región de los eventos en la Librería y «Exportar ficha…».", "“Prefer the event version” in bulk editing and in “Complete the game”; event region in the Library and “Export summary…”."),
            AppIdioma.T("Informe de cobertura publicable con la matriz por generación y juego, y aviso de eventos nuevos al actualizar el catálogo.", "Publishable coverage report with the matrix by generation and game, and a notice of new events when the catalog is updated."),
            AppIdioma.T("Dos casos de cría resueltos con el Core (Vivillon en Escarlata, crías de Brillante/Reluciente); caché de Espada diagnosticada.", "Two breeding cases solved with the Core (Vivillon in Scarlet, hatchlings of Brilliant/Shining); Sword cache diagnosed."),
        ]),
        new("0.6.2", FechaVisible("7-oct-2026"), AppIdioma.T("Idioma, recuerdos y caché de soluciones ampliada.", "Language, memories and expanded solution cache."),
        [
            AppIdioma.T("El idioma pedido (el tuyo, o español al generar) pesa más que cualquier otro rasgo al elegir el candidato.", "The requested language (yours, or Spanish when generating) weighs more than any other trait when choosing the candidate."),
            AppIdioma.T("Recuerdos de entrenador y de entrenador anterior coherentes con el recorrido del Pokémon, validados por el Core.", "Trainer and previous-trainer memories consistent with the Pokémon’s journey, validated by the Core."),
            AppIdioma.T("Caché de soluciones precalculada con las plantillas de Teratipo (6.375 entradas).", "Solution cache precalculated with the Tera Type templates (6,375 entries)."),
            AppIdioma.T("Corregido: la copia de PKHeX del paquete no llevaba el parche del registro de fallos.", "Fixed: the package’s copy of PKHeX did not carry the failure log patch."),
        ]),
        new("0.6.1", FechaVisible("5-oct-2026"), AppIdioma.T("Registro de fallos y traslado del proyecto.", "Failure log and project move."),
        [
            AppIdioma.T("Registro de fallos: cada error de Pokekeep o de PKHeX queda anotado en la carpeta «registros», sin datos del entrenador (Opciones > Abrir carpeta de registros).", "Failure log: every Pokekeep or PKHeX error is recorded in the “registros” folder, without trainer data (Options > Open logs folder)."),
            AppIdioma.T("Librería honesta con la cría en todos los juegos y pruebas de interfaz estables.", "Library honest about breeding in all games and stable interface tests."),
        ]),
        new("0.6.0", FechaVisible("5-oct-2026"), AppIdioma.T("Primer paquete portable.", "First portable package."),
        [
            AppIdioma.T("Paquete portable autocontenido: sin instalación, sin administrador, sin red y con un único PKHeX.Core comprobado al arrancar.", "Self-contained portable package: no installation, no administrator, no network, and a single PKHeX.Core checked at startup."),
            AppIdioma.T("Caché de soluciones precalculada: «Completar el juego» de Espada pasa de minutos a segundos.", "Precalculated solution cache: “Complete the game” for Sword goes from minutes to seconds."),
            AppIdioma.T("Colosseum como destino completo y registro de la Pokédex al añadir o completar.", "Colosseum as a full target and Pokédex registration when adding or completing."),
            AppIdioma.T("Historia coherente (cintas, fechas, entrenador anterior y memorias que el origen otorga), «Completar el juego» y «Edición masiva».", "Coherent history (ribbons, dates, previous trainer and memories that the origin grants), “Complete the game” and “Bulk edit”."),
            AppIdioma.T("Botones «Legalizar automáticamente» y «Optimizar stats» en el editor y en el menú de cada casilla, y pestaña «Librería».", "“Legalize automatically” and “Optimize stats” buttons in the editor and in each slot’s menu, and a “Library” tab."),
        ]),
    ];

    /// <summary>Versión REAL del ensamblado de la interfaz (<c>InformationalVersion</c> sin el sufijo «+commit»; si no la lleva, la de ensamblado).</summary>
    public static string VersionEnsamblado()
    {
        var asm = typeof(AcercaDeModelo).Assembly;
        var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(info)) return info.Split('+')[0];
        var v = asm.GetName().Version;
        return v is null ? "desconocida" : $"{v.Major}.{v.Minor}.{v.Build}";
    }

    /// <summary>Versión escrita en el manifiesto del paquete portable (<c>Pokekeep\manifiesto.json</c>), o null en desarrollo.</summary>
    public static string? VersionManifiesto(string? carpetaBase = null)
    {
        try
        {
            var p = Path.Combine(carpetaBase ?? Portable.PortableMode.Root, "Pokekeep", "manifiesto.json");
            if (!File.Exists(p)) return null;
            using var doc = JsonDocument.Parse(File.ReadAllBytes(p));
            return doc.RootElement.TryGetProperty("version", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { return null; }
    }

    private static readonly string[] MesesEs = ["ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic"];
    private static readonly string[] MesesEn = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

    /// <summary>«8-oct-2026» tal cual en castellano; en inglés «Oct 8, 2026».</summary>
    private static string FechaVisible(string fecha)
    {
        if (!AppIdioma.Ingles) return fecha;
        var p = fecha.Split('-');
        var mes = p.Length == 3 ? Array.IndexOf(MesesEs, p[1]) : -1;
        return mes >= 0 && int.TryParse(p[0], out var dia) ? $"{MesesEn[mes]} {dia}, {p[2]}" : fecha;
    }

    /// <summary>«Versión 0.6.4 (portable)»; si el manifiesto del paquete no coincide con el ensamblado lo dice (no debería pasar).</summary>
    public static string VersionCompleta(string? carpetaBase = null)
    {
        var real = VersionEnsamblado();
        var man = VersionManifiesto(carpetaBase);
        return man is null ? AppIdioma.F("Versión {0} (desarrollo)", "Version {0} (development)", real) : man == real ? AppIdioma.F("Versión {0} (portable)", "Version {0} (portable)", real) : AppIdioma.F("Versión {0} (el manifiesto del paquete dice {1})", "Version {0} (the package manifest says {1})", real, man);
    }

    // ---- I-05 / A-07 (1.4.0): «Buscar versiones nuevas». Como en Android, solo abre la página de versiones del repositorio público: la app no usa la red. ----

    /// <summary>La página de versiones del repositorio público (la misma de Android).</summary>
    public const string UrlVersiones = "https://github.com/adriandelgadoalcalde-alt/Pokekeep/releases";
    public static string BuscarVersiones => AppIdioma.T("Buscar versiones nuevas", "Check for new versions");
    public static string BuscarVersionesAyuda => AppIdioma.T("Abre la página de versiones de Pokekeep en el navegador", "Opens the Pokekeep releases page in the browser");

    /// <summary>La versión instalada con su fecha (la de su entrada en las novedades) y cómo enterarse de las nuevas.</summary>
    public static string TextoActualizaciones(string? carpetaBase = null)
    {
        var real = VersionEnsamblado();
        return Novedades.FirstOrDefault(n => n.Version == real) is { } n
            ? AppIdioma.F("Tienes la {0}, del {1}. Pokekeep no se conecta a internet: el botón abre la página de versiones en el navegador.", "You have {0}, from {1}. Pokekeep doesn’t connect to the internet: the button opens the releases page in the browser.", real, n.Fecha)
            : AppIdioma.F("Tienes la {0}. Pokekeep no se conecta a internet: el botón abre la página de versiones en el navegador.", "You have {0}. Pokekeep doesn’t connect to the internet: the button opens the releases page in the browser.", real);
    }

    /// <summary>Todo el texto de la ventana en orden de lectura (para las pruebas).</summary>
    public static string TextoCompleto(string? carpetaBase = null)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Nombre).AppendLine(Lema).AppendLine(VersionCompleta(carpetaBase)).AppendLine();
        sb.AppendLine(AppIdioma.T("Autoría", "Authorship")).AppendLine(Autoria).AppendLine();
        sb.AppendLine(AppIdioma.T("Créditos y licencias", "Credits and licenses"));
        foreach (var c in Creditos) sb.Append("• ").Append(c.Componente).Append(" — ").Append(c.Licencia).Append(". ").AppendLine(c.Uso);
        sb.AppendLine().AppendLine(Licencia).AppendLine().AppendLine(AvisoEventos).AppendLine().AppendLine(AvisoMarcas).AppendLine().AppendLine(AvisoPrivacidad).AppendLine();
        sb.AppendLine(AppIdioma.T("Novedades", "Release notes"));
        foreach (var n in Novedades)
        {
            sb.Append(AppIdioma.T("Versión ", "Version ")).Append(n.Version).Append("  ").AppendLine(n.Fecha).AppendLine(n.Resumen);
            foreach (var l in n.Novedades) sb.Append("+ ").AppendLine(l);
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
