using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;

namespace EuroTraining.Api.Data;

public static class SeedData
{
    public static readonly DateOnly BaseDate = new DateOnly(2026, 9, 1);

    public static List<Branch> GetBranches() => new()
    {
        new Branch { Name = "Timișoara", City = "Timișoara", Address = "Str. Principală, Timișoara", Phone = "+40 256 220 357", Email = "timisoara@scoalaeurotraining.ro", Schedule = "L-V 09:00–18:00", IsHeadquarters = true },
        new Branch { Name = "Arad", City = "Arad", Address = "Str. Centrală, Arad", Phone = "+40 257 212 175", Email = "arad@scoalaeurotraining.ro", Schedule = "L-V 09:00–18:00", IsHeadquarters = false },
        new Branch { Name = "Oradea", City = "Oradea", Address = "Str. Republicii, Oradea", Phone = "+40 732 970 189", Email = "oradea@scoalaeurotraining.ro", Schedule = "L-V 08:30–17:00", IsHeadquarters = false },
        new Branch { Name = "Satu Mare", City = "Satu Mare", Address = "Str. Corvinilor, Satu Mare", Phone = "+40 261 712 060", Email = "satumare@scoalaeurotraining.ro", Schedule = "L-V 08:30–17:00", IsHeadquarters = false },
    };

    public static List<Course> GetCourses() => new()
    {
        new Course
        {
            Slug = "sudor",
            Name = "Sudor",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "721205",
            Price = 2400,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 120,
            PracticeHours = 240,
            ShortDescription = "Dobândește calificarea de sudor și lucrează în construcții și industrie metalică.",
            Description = "Cursul de Sudor oferă pregătire completă în tehnicile de sudare MIG/MAG, TIG și cu electrod învelit. Vei învăța să lucrezi cu diverse metale, să citești planuri tehnice și să respecți normele de securitate. Calificarea ANC nivel 2 îți deschide ușile către industria construcțiilor și cea metalurgică.",
            Competencies = new[] { "Sudare MIG/MAG", "Sudare TIG", "Sudare cu electrod învelit", "Citire planuri tehnice", "Norme de securitate în sudare", "Controlul calității îmbinărilor sudate" },
            IsActive = true
        },
        new Course
        {
            Slug = "instalator",
            Name = "Instalator",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "712612",
            Price = 2400,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 120,
            PracticeHours = 240,
            ShortDescription = "Cursul de instalator formează specialiști în instalații sanitare, termice și de gaz.",
            Description = "Cursul de Instalator oferă o pregătire practică solidă în montarea și întreținerea instalațiilor sanitare, termice și de gaze naturale. Vei dobândi abilități în citirea planurilor de instalații, utilizarea sculelor specifice și respectarea normelor tehnice în vigoare. Calificarea ANC nivel 2 este recunoscută pe piața muncii din România și UE.",
            Competencies = new[] { "Instalații sanitare", "Instalații termice", "Instalații de gaze", "Citire planuri instalații", "Etanșarea și testarea conductelor", "Norme de securitate în instalații" },
            IsActive = true
        },
        new Course
        {
            Slug = "stivuitorist",
            Name = "Stivuitorist",
            Domain = CourseDomain.Constructii,
            DurationLabel = "1.5 luni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.InvatamantMinim,
            CorCode = "834403",
            Price = 900,
            DownPayment = 300,
            InstallmentCount = 2,
            TheoryHours = 40,
            PracticeHours = 80,
            ShortDescription = "Obține autorizație de stivuitorist și lucrează în depozite și logistică.",
            Description = "Cursul de Stivuitorist pregătește cursanții pentru operarea stivuitoarelor electrice și cu combustibil în depozite, fabrici și spații logistice. Se obține autorizația ISCIR necesară pentru desfășurarea activității. Programul include și noțiuni de manipulare a mărfurilor și securitate la locul de muncă.",
            Competencies = new[] { "Operare stivuitor electric", "Operare stivuitor cu combustibil", "Manipularea mărfurilor", "Norme ISCIR", "Securitate și sănătate în muncă", "Gestiunea spațiului de depozitare" },
            IsActive = true
        },
        new Course
        {
            Slug = "finisor-constructii",
            Name = "Finisor Construcții",
            Domain = CourseDomain.Constructii,
            DurationLabel = "2.5 luni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "712902",
            Price = 1500,
            DownPayment = 500,
            InstallmentCount = 3,
            TheoryHours = 60,
            PracticeHours = 120,
            ShortDescription = "Pregătire practică pentru lucrări de finisaje interioare și exterioare.",
            Description = "Cursul de Finisor Construcții pregătește specialiști în lucrări de finisaje: tencuieli, gleturi, vopsitorii, placări cu gresie și faianță. Vei lucra efectiv pe șantier și vei dobândi competențe apreciate pe piața construcțiilor. Calificarea ANC este recunoscută la nivel național.",
            Competencies = new[] { "Tencuieli interioare și exterioare", "Gleturi și vopsitorii", "Placare cu gresie și faianță", "Montaj parchet", "Citire planuri arhitecturale", "Calculul materialelor de construcții" },
            IsActive = true
        },
        new Course
        {
            Slug = "operator-cnc",
            Name = "Operator CNC",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.InvatamantMinim,
            CorCode = "722308",
            Price = 2600,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 140,
            PracticeHours = 220,
            ShortDescription = "Devino operator CNC și lucrează în industria de prelucrare a metalelor.",
            Description = "Cursul de Operator CNC formează specialiști capabili să programeze și să opereze mașini cu comandă numerică computerizată (CNC) pentru prelucrarea metalelor. Vei învăța limbaje de programare CNC, citirea desenelor tehnice și reglarea parametrilor de lucru. Calificarea ANC nivel 2 asigură acces la posturi bine plătite în industria manufacturieră.",
            Competencies = new[] { "Programare CNC (G-code)", "Operare strung CNC", "Operare freză CNC", "Citire desene tehnice", "Reglarea parametrilor de prelucrare", "Controlul calității pieselor prelucrate" },
            IsActive = true
        },
        new Course
        {
            Slug = "presator-metale-la-rece",
            Name = "Presator metale la rece",
            Domain = CourseDomain.Constructii,
            DurationLabel = "2.5 luni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.InvatamantDeBaza,
            CorCode = "722207",
            Price = 1400,
            DownPayment = 400,
            InstallmentCount = 3,
            TheoryHours = 60,
            PracticeHours = 100,
            ShortDescription = "Cursul formează operatori pentru presarea la rece a metalelor în industrie.",
            Description = "Cursul de Presator Metale la Rece pregătește cursanții pentru operarea preselor mecanice și hidraulice în industria metalurgică. Vei dobândi competențe în citirea documentelor tehnice, reglarea echipamentelor și controlul calității produselor. Programul este destinat persoanelor care doresc să lucreze în fabrici de prelucrare a metalelor.",
            Competencies = new[] { "Operare prese mecanice", "Operare prese hidraulice", "Citire documentație tehnică", "Matriţe și stanţe", "Control calitate produse", "Norme de securitate în industrie" },
            IsActive = true
        },
        new Course
        {
            Slug = "izolator",
            Name = "Izolator",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "712401",
            Price = 2200,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 120,
            PracticeHours = 240,
            ShortDescription = "Formare în izolații termice, fonice și hidrofuge pentru construcții.",
            Description = "Cursul de Izolator pregătește specialiști în aplicarea soluțiilor de izolație termică, fonică și hidrofugă pentru clădiri rezidențiale și industriale. Vei lucra cu materiale moderne de izolație și vei dobândi cunoștințe despre eficiența energetică a clădirilor. Calificarea ANC nivel 2 îți deschide oportunități pe piața construcțiilor.",
            Competencies = new[] { "Izolații termice exterioare (ETICS)", "Izolații fonice", "Hidroizolații terase și fundații", "Termoizolații interioare", "Materiale termoizolante moderne", "Eficiență energetică clădiri" },
            IsActive = true
        },
        new Course
        {
            Slug = "instalator-sisteme-fotovoltaice",
            Name = "Instalator sisteme fotovoltaice",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Perfectionare,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "741103",
            Price = 1800,
            DownPayment = 600,
            InstallmentCount = 2,
            TheoryHours = 60,
            PracticeHours = 100,
            ShortDescription = "Curs specializat în instalarea și configurarea sistemelor fotovoltaice.",
            Description = "Cursul de Instalator Sisteme Fotovoltaice pregătește specialiști în montarea, configurarea și întreținerea panourilor solare și a sistemelor fotovoltaice complete. Vei dobândi competențe tehnice în domeniul energiei regenerabile, un sector în plină expansiune. Perfectă pentru electricienii și instalatorii care vor să se specializeze în energie verde.",
            Competencies = new[] { "Instalare panouri solare fotovoltaice", "Configurare invertoare", "Sisteme de stocare energie", "Conectare la rețea electrică", "Mentenanță sisteme fotovoltaice", "Calculul randamentului energetic" },
            IsActive = true
        },
        new Course
        {
            Slug = "zidar-pietrar-tencuitor",
            Name = "Zidar-Pietrar-Tencuitor",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "711205",
            Price = 2200,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 120,
            PracticeHours = 260,
            ShortDescription = "Calificare completă în zidărie, lucrări cu piatră și tencuieli.",
            Description = "Cursul de Zidar-Pietrar-Tencuitor oferă o calificare complexă care acoperă lucrările de zidărie din cărămidă și BCA, lucrările cu piatră naturală și artificială și aplicarea tencuielilor interioare și exterioare. Este una dintre cele mai căutate meserii în construcții, cu locuri de muncă numeroase atât în România cât și în Uniunea Europeană.",
            Competencies = new[] { "Zidărie din cărămidă și BCA", "Lucrări cu piatră naturală", "Tencuieli interioare", "Tencuieli exterioare", "Citire planuri de construcție", "Calculul materialelor de zidărie" },
            IsActive = true
        },
        new Course
        {
            Slug = "electrician-in-constructii",
            Name = "Electrician în construcții",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "741103",
            Price = 2500,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 140,
            PracticeHours = 220,
            ShortDescription = "Devino electrician autorizat pentru lucrări de instalații electrice în construcții.",
            Description = "Cursul de Electrician în Construcții pregătește specialiști pentru montarea, întreținerea și repararea instalațiilor electrice în clădiri rezidențiale și industriale. Vei dobândi cunoștințe despre circuite electrice, tablouri de distribuție, automatizări și norme de securitate electrică. Absolvenții pot obține autorizația ANRE pentru lucrări electrice.",
            Competencies = new[] { "Instalații electrice interioare", "Tablouri electrice de distribuție", "Instalații de iluminat", "Prize și întrerupătoare", "Norme de securitate electrică", "Citire scheme electrice" },
            IsActive = true
        },
        new Course
        {
            Slug = "macaragiu",
            Name = "Macaragiu",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "834201",
            Price = 2400,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 120,
            PracticeHours = 240,
            ShortDescription = "Formare pentru operarea macaralelor de turn și podurilor rulante.",
            Description = "Cursul de Macaragiu pregătește operatori pentru macarale de turn, poduri rulante și alte echipamente de ridicat autorizate ISCIR. Vei dobândi competențe în operarea în siguranță a echipamentelor, semnalizarea sarcinilor și comunicarea cu echipa de pe teren. Autorizația ISCIR obținută este obligatorie pentru exercitarea meseriei.",
            Competencies = new[] { "Operare macara de turn", "Operare pod rulant", "Semnalizarea sarcinilor", "Norme ISCIR pentru echipamente de ridicat", "Verificări periodice echipamente", "Comunicare în echipă pe șantier" },
            IsActive = true
        },
        new Course
        {
            Slug = "montator-pereti-si-plafoane",
            Name = "Montator pereți și plafoane",
            Domain = CourseDomain.Constructii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "712905",
            Price = 2200,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 100,
            PracticeHours = 260,
            ShortDescription = "Calificare în montajul sistemelor de pereți și plafoane din gips-carton.",
            Description = "Cursul de Montator Pereți și Plafoane pregătește specialiști în montarea sistemelor uscate de compartimentare și amenajare interioară: pereți despărțitori din gips-carton, plafoane suspendate, profile metalice. Este o meserie modernă, foarte căutată în construcțiile de birouri, spații comerciale și rezidențiale.",
            Competencies = new[] { "Sisteme de pereți din gips-carton", "Plafoane suspendate", "Profile metalice portante", "Izolații în sisteme uscate", "Finisarea rosturilor gips-carton", "Citire planuri de compartimentare" },
            IsActive = true
        },
        new Course
        {
            Slug = "bucatar",
            Name = "Bucătar",
            Domain = CourseDomain.Alimentar,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "512001",
            Price = 2200,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 100,
            PracticeHours = 260,
            ShortDescription = "Calificare completă în arta culinară pentru restaurant și catering.",
            Description = "Cursul de Bucătar oferă o pregătire profesională completă în gastronomie: tehnici de preparare a bucatelor, igiena alimentară, organizarea muncii în bucătărie și gestionarea rețetelor. Vei face stagii practice în bucătării profesionale și vei obține calificarea ANC recunoscută în toată Europa, deschizând oportunități în restaurante și hoteluri.",
            Competencies = new[] { "Tehnici de preparare la cald", "Tehnici de preparare la rece", "Patiserie și cofetărie de bază", "Igiena alimentară HACCP", "Organizarea muncii în bucătărie", "Gestionarea stocurilor de alimente" },
            IsActive = true
        },
        new Course
        {
            Slug = "cofetar",
            Name = "Cofetar",
            Domain = CourseDomain.Alimentar,
            DurationLabel = "2.5 luni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "751201",
            Price = 1400,
            DownPayment = 400,
            InstallmentCount = 3,
            TheoryHours = 60,
            PracticeHours = 120,
            ShortDescription = "Formare în prepararea produselor de cofetărie și patiserie fină.",
            Description = "Cursul de Cofetar te introduce în lumea dulciurilor fine: torturi, prăjituri, eclere, macarons și alte produse de cofetărie. Vei învăța tehnici profesionale de decorare, lucrul cu ciocolată și prepararea cremelor. Calificarea ANC îți permite să lucrezi în cofetării, restaurante sau să deschizi propria afacere.",
            Competencies = new[] { "Preparare torturi și prăjituri", "Lucrul cu ciocolată", "Decorare produse de cofetărie", "Fabricarea cremelor și glazurilor", "Igiena produselor de patiserie", "Prezentarea estetică a produselor" },
            IsActive = true
        },
        new Course
        {
            Slug = "barman",
            Name = "Barman",
            Domain = CourseDomain.Alimentar,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "513102",
            Price = 1200,
            DownPayment = 400,
            InstallmentCount = 2,
            TheoryHours = 40,
            PracticeHours = 80,
            ShortDescription = "Curs practic de barman: cocktailuri, cafea și serviciu la bar.",
            Description = "Cursul de Barman îți oferă pregătirea necesară pentru a lucra profesionist în spatele barului: prepararea cocktailurilor clasice și creative, extragerea cafelei espresso, servirea băuturilor și relaționarea cu clienții. Vei studia cultura băuturilor, flair bartending de bază și regulile de servire la bar. Perfectă pentru cei care doresc să lucreze în HoReCa.",
            Competencies = new[] { "Preparare cocktailuri clasice", "Tehnici flair bartending", "Extragere cafea espresso", "Cunoașterea băuturilor alcoolice", "Servire la bar și relaționare cu clienții", "Igiena în industria HoReCa" },
            IsActive = true
        },
        new Course
        {
            Slug = "administrator-de-condominii",
            Name = "Administrator de condominii",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "515303",
            Price = 2000,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 160,
            PracticeHours = 120,
            ShortDescription = "Calificare profesională pentru administrarea blocurilor și condominiilor.",
            Description = "Cursul de Administrator de Condominii pregătește specialiști în administrarea asociațiilor de proprietari. Vei dobândi cunoștințe despre legislația specifică, gestiunea financiară a asociației, întreținerea tehnicii a imobilelor, relațiile cu proprietarii și autoritățile locale. Calificarea este obligatorie prin lege pentru administratorii de condominii.",
            Competencies = new[] { "Legislația asociațiilor de proprietari", "Gestiunea financiară a asociației", "Întreținerea tehnică a imobilelor", "Relații cu proprietarii", "Contracte de prestări servicii", "Raportare către autorități" },
            IsActive = true
        },
        new Course
        {
            Slug = "salvamar",
            Name = "Salvamar",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "541305",
            Price = 1300,
            DownPayment = 400,
            InstallmentCount = 2,
            TheoryHours = 40,
            PracticeHours = 120,
            ShortDescription = "Formare pentru activitatea de salvamar la piscine și zone acvatice.",
            Description = "Cursul de Salvamar pregătește specialiști în supravegherea și salvarea persoanelor aflate în pericol în apă. Vei dobândi tehnici de înot performant, tehnici de salvare acvatică, prim ajutor și resuscitare cardio-pulmonară. Calificarea este necesară pentru a lucra legal ca salvamar la piscine, lacuri și alte zone acvatice.",
            Competencies = new[] { "Tehnici de înot performant", "Tehnici de salvare acvatică", "Prim ajutor și resuscitare CPR", "Supravegherea zonelor acvatice", "Folosirea echipamentelor de salvare", "Prevenirea accidentelor acvatice" },
            IsActive = true
        },
        new Course
        {
            Slug = "manager-cultural",
            Name = "Manager cultural",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Perfectionare,
            StudyRequirement = EducationLevel.StudiiSuperioareMaster,
            CorCode = "143205",
            Price = 1900,
            DownPayment = 600,
            InstallmentCount = 2,
            TheoryHours = 100,
            PracticeHours = 60,
            ShortDescription = "Perfecționare pentru managerii din instituțiile culturale și creative.",
            Description = "Cursul de Manager Cultural este destinat profesioniștilor din sectorul cultural care doresc să-și aprofundeze competențele manageriale. Vei studia managementul instituțiilor culturale, finanțarea proiectelor culturale, marketingul cultural și legislația specifică. Programul de perfecționare este recunoscut de ANC și Ministerul Culturii.",
            Competencies = new[] { "Management instituții culturale", "Finanțarea proiectelor culturale", "Marketing cultural și comunicare", "Legislație culturală", "Managementul proiectelor europene", "Relații publice în sectorul cultural" },
            IsActive = true
        },
        new Course
        {
            Slug = "formator",
            Name = "Formator",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Perfectionare,
            StudyRequirement = EducationLevel.StudiiSuperioareLicenta,
            CorCode = "242401",
            Price = 1500,
            DownPayment = 500,
            InstallmentCount = 2,
            TheoryHours = 80,
            PracticeHours = 80,
            ShortDescription = "Devino formator autorizat ANC și susține cursuri de formare profesională.",
            Description = "Cursul de Formator te pregătește să devii un trainer profesionist autorizat să susțină programe de formare profesională pentru adulți. Vei dobândi competențe în proiectarea curriculum-ului, metode de predare active, evaluarea cursanților și managementul grupului. Autorizația ANC de formator este obligatorie pentru a lucra în centrele de formare acreditate.",
            Competencies = new[] { "Proiectarea programelor de formare", "Metode active de predare și facilitare", "Evaluarea cursanților", "Managementul grupului de cursanți", "Utilizarea resurselor didactice digitale", "Comunicare și prezentare eficientă" },
            IsActive = true
        },
        new Course
        {
            Slug = "expert-dezvoltare-durabila",
            Name = "Expert Dezvoltare Durabilă",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Perfectionare,
            StudyRequirement = EducationLevel.StudiiSuperioareLicenta,
            CorCode = "242227",
            Price = 2000,
            DownPayment = 600,
            InstallmentCount = 2,
            TheoryHours = 100,
            PracticeHours = 60,
            ShortDescription = "Specializare în strategii de dezvoltare durabilă și responsabilitate socială.",
            Description = "Cursul de Expert Dezvoltare Durabilă pregătește specialiști capabili să integreze principiile sustenabilității în strategiile organizaționale. Vei studia obiectivele de dezvoltare durabilă ONU, raportarea ESG, politici de mediu și responsabilitate socială corporativă. Competențele dobândite sunt tot mai cerute de companii și autorități publice.",
            Competencies = new[] { "Obiectivele ONU de Dezvoltare Durabilă", "Raportare ESG", "Politici de mediu și climă", "Responsabilitate socială corporativă", "Economie circulară", "Managementul impactului de mediu" },
            IsActive = true
        },
        new Course
        {
            Slug = "manager-de-proiect",
            Name = "Manager de proiect",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Perfectionare,
            StudyRequirement = EducationLevel.StudiiSuperioareLicenta,
            CorCode = "242101",
            Price = 1900,
            DownPayment = 600,
            InstallmentCount = 2,
            TheoryHours = 100,
            PracticeHours = 60,
            ShortDescription = "Perfecționare în managementul proiectelor - metodologii moderne și practice.",
            Description = "Cursul de Manager de Proiect îți oferă competențe avansate în planificarea, executarea și monitorizarea proiectelor. Vei studia metodologiile PMBOK și Agile/Scrum, instrumentele de management de proiect, gestionarea riscurilor și comunicarea cu echipa și stakeholderii. Calificarea este recunoscută de ANC și pregătește pentru certificări internaționale.",
            Competencies = new[] { "Planificarea proiectelor (PMBOK)", "Metodologie Agile și Scrum", "Managementul riscurilor", "Managementul bugetului și resurselor", "Comunicare cu stakeholderii", "Raportare și monitorizare proiect" },
            IsActive = true
        },
        new Course
        {
            Slug = "manager-resurse-umane",
            Name = "Manager Resurse Umane",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Perfectionare,
            StudyRequirement = EducationLevel.StudiiSuperioareLicenta,
            CorCode = "121207",
            Price = 1900,
            DownPayment = 600,
            InstallmentCount = 2,
            TheoryHours = 100,
            PracticeHours = 60,
            ShortDescription = "Formare avansată în managementul resurselor umane și legislația muncii.",
            Description = "Cursul de Manager Resurse Umane oferă o pregătire comprehensivă în gestionarea capitalului uman: recrutare și selecție, evaluarea performanței, legislația muncii, salarizare și beneficii, formare și dezvoltare. Programul este ideal pentru specialiștii HR care doresc să avanseze în carieră sau să-și aprofundeze cunoștințele.",
            Competencies = new[] { "Recrutare și selecție personal", "Evaluarea performanței angajaților", "Legislația muncii și Codul Muncii", "Salarizare și administrare personal", "Formare și dezvoltare profesională", "Managementul conflictelor la locul de muncă" },
            IsActive = true
        },
        new Course
        {
            Slug = "specialist-managementul-deseurilor",
            Name = "Specialist managementul deșeurilor",
            Domain = CourseDomain.Servicii,
            DurationLabel = "5 săptămâni",
            ProgramType = ProgramType.Perfectionare,
            StudyRequirement = EducationLevel.StudiiSuperioareLicenta,
            CorCode = "325713",
            Price = 2000,
            DownPayment = 600,
            InstallmentCount = 2,
            TheoryHours = 100,
            PracticeHours = 60,
            ShortDescription = "Specializare în gestionarea și valorificarea deșeurilor conform normelor UE.",
            Description = "Cursul de Specialist Managementul Deșeurilor pregătește profesioniști capabili să implementeze sisteme eficiente de management al deșeurilor în conformitate cu directivele europene. Vei dobândi cunoștințe despre colectarea selectivă, reciclarea, tratarea și eliminarea deșeurilor, precum și despre autorizațiile necesare și responsabilitățile legale.",
            Competencies = new[] { "Legislație națională și europeană privind deșeurile", "Colectarea selectivă și reciclarea", "Tratarea și eliminarea deșeurilor", "Deșeuri periculoase - gestionare", "Autorizații de mediu pentru deșeuri", "Raportare de mediu" },
            IsActive = true
        },
        new Course
        {
            Slug = "bijutier",
            Name = "Bijutier",
            Domain = CourseDomain.IndustrieUsoara,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.InvatamantMinim,
            CorCode = "731102",
            Price = 2300,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 100,
            PracticeHours = 260,
            ShortDescription = "Calificare în arta bijuteriei: prelucrarea metalelor prețioase și pietrelor.",
            Description = "Cursul de Bijutier oferă o pregătire completă în meșteșugul aurăriei și bijuteriei. Vei lucra cu metale prețioase (aur, argint, platină) și pietre semiprețioase, învățând tehnici de turnare, forjare, polizare și montare a pietrelor. O meserie creativă cu perspective excelente atât în ateliere proprii cât și în industria de lux.",
            Competencies = new[] { "Prelucrarea metalelor prețioase", "Tehnici de turnare și forjare", "Montarea pietrelor prețioase", "Polizarea și lustruirea bijuteriilor", "Citirea desenelor tehnice pentru bijuterii", "Evaluarea metalelor și pietrelor prețioase" },
            IsActive = true
        },
        new Course
        {
            Slug = "frigotehnist",
            Name = "Frigotehnist",
            Domain = CourseDomain.IndustrieUsoara,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "713603",
            Price = 2400,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 120,
            PracticeHours = 240,
            ShortDescription = "Calificare în instalarea și întreținerea sistemelor de refrigerare și climatizare.",
            Description = "Cursul de Frigotehnist pregătește specialiști în instalarea, reglarea și întreținerea echipamentelor frigorifice și de climatizare: aparate de aer condiționat, instalații frigorifice industriale și comerciale. Vei obține și certificatul de manipulare gaze fluorurate (F-gaze), obligatoriu pentru practicarea meseriei.",
            Competencies = new[] { "Instalare aparate de aer condiționat", "Sisteme frigorifice comerciale", "Manipularea gazelor fluorurate (F-gaze)", "Diagnosticare defecțiuni sisteme frigorifice", "Înlocuire compresoare și componente", "Reglarea parametrilor de funcționare" },
            IsActive = true
        },
        new Course
        {
            Slug = "lucrator-in-comert",
            Name = "Lucrător în comerț",
            Domain = CourseDomain.Comert,
            DurationLabel = "2.5 luni",
            ProgramType = ProgramType.Calificare,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "522004",
            Price = 1300,
            DownPayment = 400,
            InstallmentCount = 3,
            TheoryHours = 60,
            PracticeHours = 100,
            ShortDescription = "Formare pentru activitățile de vânzare și serviciu clienți în comerț.",
            Description = "Cursul de Lucrător în Comerț pregătește absolvenți pentru activitatea comercială: primirea și prezentarea mărfurilor, servirea clienților, operarea caselor de marcat și gestionarea stocurilor. Este o calificare de bază pentru cei care doresc să lucreze în magazine, supermarketuri sau alte unități comerciale.",
            Competencies = new[] { "Primirea și depozitarea mărfurilor", "Prezentarea și etichetarea produselor", "Servirea clienților", "Operarea caselor de marcat", "Gestionarea stocurilor", "Legislație comercială de bază" },
            IsActive = true
        },
        new Course
        {
            Slug = "competente-digitale",
            Name = "Competențe Digitale",
            Domain = CourseDomain.Tic,
            DurationLabel = "2 săptămâni",
            ProgramType = ProgramType.Initiere,
            StudyRequirement = EducationLevel.InvatamantMinim,
            CorCode = "351401",
            Price = 600,
            DownPayment = 200,
            InstallmentCount = 2,
            TheoryHours = 20,
            PracticeHours = 40,
            ShortDescription = "Inițiere rapidă în utilizarea calculatorului, internetului și a aplicațiilor Office.",
            Description = "Cursul de Competențe Digitale este destinat persoanelor care doresc să se inițieze în utilizarea calculatorului și a instrumentelor digitale esențiale. Vei dobândi competențe de bază în operarea sistemului Windows, utilizarea aplicațiilor Office (Word, Excel, PowerPoint), navigarea pe internet și comunicarea prin e-mail. Ideal pentru reconversia profesională.",
            Competencies = new[] { "Utilizarea sistemului de operare Windows", "Microsoft Word - procesare text", "Microsoft Excel - calcul tabelar de bază", "Microsoft PowerPoint - prezentări", "Navigare internet și securitate online", "Comunicare prin e-mail" },
            IsActive = true
        },
        new Course
        {
            Slug = "operator-introducere-prelucrare-date",
            Name = "Operator introducere și prelucrare date",
            Domain = CourseDomain.Tic,
            DurationLabel = "5 luni",
            ProgramType = ProgramType.CalificareNivel2,
            StudyRequirement = EducationLevel.StudiiGenerale,
            CorCode = "413201",
            Price = 2000,
            DownPayment = 600,
            InstallmentCount = 4,
            TheoryHours = 120,
            PracticeHours = 240,
            ShortDescription = "Calificare în introducerea și prelucrarea datelor cu aplicații informatice avansate.",
            Description = "Cursul de Operator Introducere și Prelucrare Date pregătește specialiști în gestionarea și prelucrarea datelor cu ajutorul aplicațiilor informatice profesionale. Vei dobândi competențe avansate în Excel, baze de date, aplicații ERP de bază și tehnici de introducere rapidă a datelor. O calificare valoroasă pentru orice tip de companie care lucrează cu date.",
            Competencies = new[] { "Microsoft Excel avansat", "Baze de date (Access)", "Introducere date cu viteză și precizie", "Aplicații ERP de bază", "Securitatea datelor și GDPR", "Raportare și analiză date" },
            IsActive = true
        },
    };

    public static List<(string TrainerName, string Email, string Phone, string Specializations, string? Certifications, int BranchIndex)> GetTrainerData() => new()
    {
        // Timișoara (index 0) - 3 trainers
        ("Ion Popescu", "ion.popescu@scoalaeurotraining.ro", "+40 721 100 001", "Construcții, Sudură, Instalații", "Formator ANC, Sudor autorizat ISCIR", 0),
        ("Maria Ionescu", "maria.ionescu@scoalaeurotraining.ro", "+40 721 100 002", "Alimentar, HoReCa, Cofetărie", "Formator ANC, Certificat igiena alimentară", 0),
        ("Andrei Moldovan", "andrei.moldovan@scoalaeurotraining.ro", "+40 721 100 003", "TIC, Competențe digitale, Date", "Formator ANC, ECDL Advanced", 0),

        // Arad (index 1) - 3 trainers
        ("Elena Lazăr", "elena.lazar@scoalaeurotraining.ro", "+40 721 200 001", "Construcții, Electrician, CNC", "Formator ANC, Autorizație ANRE", 1),
        ("Gheorghe Stan", "gheorghe.stan@scoalaeurotraining.ro", "+40 721 200 002", "Servicii, Manager de proiect, HR", "Formator ANC, PMP Certified", 1),
        ("Ana Popa", "ana.popa@scoalaeurotraining.ro", "+40 721 200 003", "Alimentar, Barman, Bucătar", "Formator ANC, Certificare HoReCa", 1),

        // Oradea (index 2) - 2 trainers
        ("Florin Cojocaru", "florin.cojocaru@scoalaeurotraining.ro", "+40 721 300 001", "Construcții, Stivuitorist, Macaragiu", "Formator ANC, Autorizație ISCIR", 2),
        ("Ioana Mureșan", "ioana.muresan@scoalaeurotraining.ro", "+40 721 300 002", "Servicii, Administrare condominii, HR", "Formator ANC, Certificat administrator", 2),

        // Satu Mare (index 3) - 2 trainers
        ("Vasile Bota", "vasile.bota@scoalaeurotraining.ro", "+40 721 400 001", "Construcții, Izolații, Finisaje", "Formator ANC", 3),
        ("Carmen Vlad", "carmen.vlad@scoalaeurotraining.ro", "+40 721 400 002", "Industrie ușoară, Bijutier, Frigotehnist", "Formator ANC, Certificat F-gaze", 3),
    };

    public static List<(string Name, RoomType Type, int Capacity, int BranchIndex)> GetRoomData() => new()
    {
        // Timișoara
        ("Sala Teoria 1", RoomType.Teorie, 25, 0),
        ("Atelier Sudură", RoomType.Atelier, 15, 0),
        ("Laborator Informatică", RoomType.Laborator, 20, 0),

        // Arad
        ("Sala Teoria A", RoomType.Teorie, 20, 1),
        ("Atelier Construcții", RoomType.Atelier, 12, 1),

        // Oradea
        ("Sala Teoria O1", RoomType.Teorie, 20, 2),
        ("Atelier Polivalent", RoomType.Atelier, 15, 2),

        // Satu Mare
        ("Sala Teoria SM", RoomType.Teorie, 18, 3),
        ("Laborator Frigorific", RoomType.Laborator, 12, 3),
    };

    // Returns (courseSlug, branchIndex, startOffset days, endOffset days, capacity, seatsTaken, trainerIndexInBranch)
    public static List<(string CourseSlug, int BranchIndex, int StartOffsetDays, int EndOffsetDays, int Capacity, int SeatsTaken)> GetSeriesData() => new()
    {
        // Sudor - Timișoara
        ("sudor", 0, 0, 150, 15, 3),
        ("sudor", 0, 30, 180, 15, 7),

        // Instalator - Arad
        ("instalator", 1, 0, 150, 16, 4),

        // Stivuitorist - Timișoara
        ("stivuitorist", 0, 7, 52, 20, 5),
        ("stivuitorist", 1, 14, 59, 18, 8),

        // Bucătar - Timișoara
        ("bucatar", 0, 0, 150, 16, 6),
        ("bucatar", 2, 21, 171, 14, 3),

        // Operator CNC - Arad
        ("operator-cnc", 1, 7, 157, 15, 4),

        // Electrician în construcții - Timișoara
        ("electrician-in-constructii", 0, 14, 164, 16, 5),

        // Formator - Oradea
        ("formator", 2, 0, 35, 20, 9),
        ("formator", 3, 7, 42, 18, 6),

        // Competențe Digitale - Timișoara și Satu Mare
        ("competente-digitale", 0, 0, 14, 20, 10),
        ("competente-digitale", 3, 7, 21, 18, 7),
    };
}
