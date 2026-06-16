using EuroTraining.Api.Domain.Entities;

namespace EuroTraining.Api.Data;

public static class QuizSeedData
{
    // Seed once; guarded so it is safe to call after the rest of the seeding regardless of order.
    public static void Seed(AppDbContext db)
    {
        if (db.Set<QuizQuestion>().Any()) return;

        var questions = new List<QuizQuestion>();

        AddForCourse(db, questions, "sudor", GetSudorQuestions());
        AddForCourse(db, questions, "stivuitorist", GetStivuitoristQuestions());

        if (questions.Count == 0) return;

        db.Set<QuizQuestion>().AddRange(questions);
        db.SaveChanges();
    }

    private static void AddForCourse(
        AppDbContext db,
        List<QuizQuestion> target,
        string slug,
        List<(string Text, string A, string B, string C, string D, int Correct, string Explanation)> items)
    {
        var course = db.Courses.FirstOrDefault(c => c.Slug == slug);
        if (course == null) return; // skip if the course is missing

        foreach (var q in items)
        {
            target.Add(new QuizQuestion
            {
                CourseId = course.Id,
                Text = q.Text,
                OptionA = q.A,
                OptionB = q.B,
                OptionC = q.C,
                OptionD = q.D,
                CorrectOption = q.Correct,
                Explanation = q.Explanation
            });
        }
    }

    private static List<(string, string, string, string, string, int, string)> GetSudorQuestions() => new()
    {
        (
            "Ce echipament individual de protecție este obligatoriu pentru protejarea ochilor în timpul sudării cu arc electric?",
            "Ochelari de soare obișnuiți",
            "Masca de sudură cu filtru (geam) de protecție adecvat",
            "Lentile de contact",
            "Niciun echipament, dacă lucrezi rapid",
            2,
            "Radiația ultravioletă și infraroșie a arcului electric provoacă leziuni grave ale ochilor; masca de sudură cu filtru optic corespunzător este obligatorie."
        ),
        (
            "Ce gaz de protecție se folosește în mod uzual la sudarea MIG/MAG a oțelurilor nealiate?",
            "Oxigen pur",
            "Dioxid de carbon (CO2) sau amestec Ar/CO2",
            "Hidrogen",
            "Aer comprimat",
            2,
            "La sudarea MAG a oțelurilor se folosește CO2 sau amestecuri de argon cu CO2 pentru a proteja baia de sudură de oxigenul din aer."
        ),
        (
            "Care este principalul rol al învelișului electrodului la sudarea cu electrod învelit?",
            "Crește greutatea electrodului",
            "Protejează baia de sudură și formează zgura protectoare",
            "Colorează cordonul de sudură",
            "Răcește piesa mai repede",
            2,
            "Învelișul electrodului generează gaze de protecție și formează zgura care protejează metalul topit de oxidare în timpul răcirii."
        ),
        (
            "Ce măsură este corectă pentru prevenirea incendiilor în atelierul de sudură?",
            "Sudarea lângă materiale inflamabile pentru economie de spațiu",
            "Îndepărtarea materialelor inflamabile și menținerea unui stingător la îndemână",
            "Lăsarea buteliilor de gaz în soare",
            "Folosirea cârpelor îmbibate cu ulei pentru curățare",
            2,
            "Scânteile și stropii de metal topit pot aprinde materiale inflamabile; zona trebuie eliberată de combustibili, iar stingătorul trebuie să fie accesibil."
        ),
        (
            "Ce defect de sudură reprezintă lipsa de topire între metalul de bază și metalul depus?",
            "Lipsa de pătrundere / lipsa de topire",
            "Supraînălțarea cordonului",
            "Porozitate excesivă",
            "Exces de pătrundere",
            1,
            "Lipsa de topire (nepătrunderea) apare când metalul depus nu fuzionează corect cu metalul de bază, slăbind îmbinarea sudată."
        ),
        (
            "De ce este importantă ventilarea corespunzătoare la locul de sudură?",
            "Pentru a răci sudorul",
            "Pentru a evacua fumul și gazele toxice rezultate din sudare",
            "Pentru a usca electrozii",
            "Nu este importantă",
            2,
            "Fumul de sudură conține particule și gaze nocive; ventilația sau aspirația locală protejează căile respiratorii ale sudorului."
        ),
    };

    private static List<(string, string, string, string, string, int, string)> GetStivuitoristQuestions() => new()
    {
        (
            "Ce document este obligatoriu pentru a opera legal un stivuitor în România?",
            "Permisul auto categoria B",
            "Autorizația ISCIR de stivuitorist",
            "Cartea de identitate",
            "Niciun document",
            2,
            "Operarea stivuitoarelor este reglementată ISCIR; este obligatorie autorizația de stivuitorist obținută în urma cursului și examenului."
        ),
        (
            "Cum trebuie transportată o sarcină cu stivuitorul pentru deplasare în siguranță?",
            "Cu furcile ridicate cât mai sus",
            "Cu sarcina cât mai jos posibil și catargul ușor înclinat spre spate",
            "Cu sarcina înclinată spre înainte",
            "Cu o singură furcă",
            2,
            "Transportul cu sarcina coborâtă și catargul înclinat spre spate menține stabilitatea stivuitorului și reduce riscul de răsturnare."
        ),
        (
            "Ce verificare trebuie efectuată înainte de începerea lucrului cu stivuitorul?",
            "Doar nivelul de combustibil",
            "Verificarea zilnică a frânelor, direcției, claxonului, furcilor și sistemului hidraulic",
            "Nicio verificare",
            "Doar curățenia cabinei",
            2,
            "Verificarea zilnică (de tură) a componentelor de siguranță este obligatorie pentru a depista defecțiunile înainte de a opera utilajul."
        ),
        (
            "Ce reprezintă capacitatea nominală de ridicare a unui stivuitor?",
            "Greutatea proprie a stivuitorului",
            "Sarcina maximă pe care o poate ridica în condițiile indicate de producător",
            "Numărul de paleți transportați pe zi",
            "Viteza maximă de deplasare",
            2,
            "Capacitatea nominală este sarcina maximă admisă, înscrisă pe plăcuța de sarcină; depășirea ei poate provoca răsturnarea utilajului."
        ),
        (
            "Cum trebuie să procedeze stivuitoristul când vizibilitatea spre înainte este obstrucționată de sarcină?",
            "Continuă în viteză mai mare",
            "Se deplasează cu spatele (în marșarier), cu atenție",
            "Ridică sarcina mai sus pentru a vedea",
            "Roagă un coleg să stea pe furci",
            2,
            "Când sarcina blochează vizibilitatea, deplasarea cu spatele cu atenție sporită este procedura corectă pentru a evita accidentele."
        ),
        (
            "Ce este interzis în timpul operării stivuitorului?",
            "Folosirea centurii de siguranță",
            "Transportul de persoane pe furci sau pe sarcină",
            "Respectarea capacității nominale",
            "Semnalizarea la intersecții",
            2,
            "Transportul persoanelor pe furci sau pe sarcină este strict interzis; reprezintă o cauză frecventă de accidente grave."
        ),
    };
}
