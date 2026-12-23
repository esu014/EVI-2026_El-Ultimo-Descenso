using System;
using System.Collections.Generic;

namespace ElUltimoDescenso
{
    public enum StoryFragmentId { None, Hearth, Promise, Choice }

    public static class StoryCatalog
    {
        public static readonly IReadOnlyList<StoryFragmentId> All = Array.AsReadOnly(new[] {
            StoryFragmentId.Hearth, StoryFragmentId.Promise, StoryFragmentId.Choice });
        public const string Introduction = "En el Valhalla, Björn acerca una silla para hacerle sitio a Sigrid. Solo cuando el cuerno de hidromiel pasa de largo recuerda que ella murió antes que él.\n\nEntre los caídos de la batalla nadie ha oído su nombre. Un viejo remero le señala la puerta. «Búscala en Hel».\n\nBjörn toma el hacha. La marca del Valhalla le arde en la muñeca. Cada vez que caiga, lo traerá de vuelta a este salón. Esta noche, al menos, puede elegir marcharse.";
        public const string Binding = "La inscripción describe la marca de los elegidos: su anclaje es un sello custodiado en Hel. La misma fuerza que devuelve a Björn al Valhalla tras cada derrota le impide permanecer aquí.\n\nVencer al Guardián permitirá acercarse al sello. Romperlo exige renunciar voluntariamente al retorno. No devolverá la vida a ninguno de los dos.\n\nBjörn recuerda la voz de Sigrid: «No conviertas lo que compartimos en una deuda. Decide qué quieres hacer con lo que aún puedes elegir».\n\nÉl no puede decidir por ella. Si logra llegar, tendrá que escuchar su respuesta.";
        public const string Reunion = "El sello se apaga. Por primera vez desde la batalla, Björn siente el frío en la muñeca. Sigrid lo espera junto al agua.\n\nSIGRID — ¿Y tu sitio en el Valhalla?\nBJÖRN — Se lo he dejado a otro. Me gustaría quedarme aquí. Si tú también lo quieres.\nSIGRID — Lo quiero. Dame la mano, Björn. El camino está helado.\n\nBjörn deja el hacha en la orilla. Sigrid entrelaza los dedos con los suyos, como hacía en los inviernos del fiordo. Permanecerán en Hel, juntos.";
        public static string Title(StoryFragmentId id)
        {
            switch (id)
            {
                case StoryFragmentId.Hearth: return "Un lugar al que volver";
                case StoryFragmentId.Promise: return "Sin promesas de gloria";
                case StoryFragmentId.Choice: return "Elegir juntos";
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }
        public static string Text(StoryFragmentId id)
        {
            switch (id)
            {
                case StoryFragmentId.Hearth: return "Junto al fuego, Björn afila el hacha. Sigrid aparta las botas mojadas para hacerle sitio.\n\nSIGRID — Puedes dejar eso hasta mañana. No tienes que ganarte cada noche de descanso.\nBJÖRN — Solo quiero estar preparado.\nSIGRID — Entonces aprende también cuándo parar.\n\nEl recuerdo no termina con una hazaña, sino con dos personas compartiendo el silencio.";
                case StoryFragmentId.Promise: return "Antes de partir, Björn promete volver cubierto de honor. Sigrid lo interrumpe.\n\nSIGRID — Prefiero que vuelvas siendo tú. No necesito que otros canten tu nombre.\nBJÖRN — ¿Y si regreso sin nada?\nSIGRID — Tendrás que dejarme decidir qué significa eso para mí.\n\nFrente al guardián vencido, Björn comprende cuánto tiempo ha confundido ser digno de amor con demostrar su fuerza.";
                case StoryFragmentId.Choice: return "Björn recuerda una discusión junto al camino. Había decidido por los dos para evitarle a Sigrid un viaje difícil.\n\nSIGRID — Puedes preocuparte por mí y seguir escuchándome. Acompañar no es elegir en mi lugar.\nBJÖRN — Creía estar protegiéndote.\nSIGRID — Lo sé. Pero quiero caminar contigo, no detrás de tus decisiones.\n\nEn Hel, Björn guarda esas palabras. Reunirse no bastará: también tendrá que preguntar.";
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }
    }
}
