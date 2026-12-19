namespace TT
{
    // Personajes.json provides the public names and roles. Gameplay abilities
    // are fictional. Keep the ordering stable because receipts store the index.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Cabinet
    {
        public const int Count = 18;
        public const int Eduardo = 0, Roberto = 1, Ramon = 2, Pepe = 3, Robles = 4, Oltra = 5,
            Ruben = 6, Manuel = 7, Martin = 8, Stivo = 9, Mico = 10, Alex = 11,
            Alejandro = 12, Maria = 13, Juan = 14, Ivan = 15, David = 16, Ezequiel = 17;
        public static bool Valid(int index) => index >= 0 && index < Count;

        public static readonly string[] Ids =
        {
            "Eduardo_Paya",
            "Roberto_Bernabeu",
            "Ramon_Garcia",
            "Pepe_Pastor",
            "Carlos_Robles",
            "Jose_Alberto_Oltra",
            "Ruben_Agullo",
            "Manuel_Rocamora",
            "Martin_Olivares",
            "Stivo_Martinez",
            "Carlos_Mico",
            "Alex_Molto",
            "Alejandro_Gisbert",
            "Maria_Garcia",
            "Juan_Lozano",
            "Ivan_Gabriel_Micluti",
            "David_Bernabeu",
            "Ezequiel_Diaz"
        };

        public static readonly string[] Names =
        {
            "Eduardo Payá",
            "Roberto Bernabeu",
            "Ramón García",
            "Pepe Pastor",
            "Carlos Robles",
            "Jose Alberto Oltra",
            "Rubén Agulló",
            "Manuel Rocamora",
            "Martin Olivares",
            "Stivo Martínez",
            "Carlos Micó",
            "Alex Moltó",
            "Alejandro Gisbert",
            "María García",
            "Juan Lozano",
            "Micluti, Iván Gabriel",
            "David Bernabeu",
            "Ezequiel Díaz"
        };

        public static readonly string[] Roles =
        {
            "Interior",
            "Defensa y Estado Mayor",
            "Cultura",
            "Exteriores",
            "Guerra y Memoria Histórica",
            "Transición Ecológica y Secretaría General",
            "Presidencia y Justicia",
            "Sanidad",
            "Educación y Deportes",
            "Hacienda",
            "Industria y Turismo",
            "Igualdad",
            "Agricultura",
            "Derechos Sociales y Agenda 2030",
            "Inclusión y Migraciones",
            "Juventud e Infancia",
            "Economía",
            "Transportes"
        };

        public static readonly string[] Skills =
        {
            "Detectas al Pato 2 s antes.",
            "El Pato te quita 20 de salud en cada golpe.",
            "La música se oye a solo 18 m.",
            "Al caminar, te cansas un 40 % menos.",
            "En persecución pierdes la mitad de cordura.",
            "La sed aumenta un 25 % más despacio.",
            "Cada proyecto suma 5 puntos menos de desfase.",
            "Comer te devuelve hasta 12 de salud.",
            "Correr cuesta un 20 % menos de energía.",
            "Cobras 4 € extra por cada proyecto.",
            "Cada rotura suma solo 2 de desfase.",
            "Descansar te devuelve hasta 15 de cordura.",
            "El hambre aumenta un 30 % más despacio.",
            "Cada trago solo sube 10 puntos la vejiga.",
            "Al correr, te cansas un 35 % menos.",
            "Recuperas energía un 25 % más rápido.",
            "Recibes un bocadillo por cada proyecto.",
            "Puedes correr con cargas pesadas."
        };
    }
}
