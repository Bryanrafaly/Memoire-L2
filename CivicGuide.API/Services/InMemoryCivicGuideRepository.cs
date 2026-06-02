using CivicGuide.Data;
using CivicGuide.API.Models;

namespace CivicGuide.API.Services;

public sealed class InMemoryCivicGuideRepository : ICivicGuideRepository
{
    private readonly IReadOnlyList<ProcedureCategoryInfo> _categories =
    [
        new(ProcedureCategory.EtatCivil, "Etat civil", "etat-civil", "Actes de naissance, mariage, deces et documents familiaux."),
        new(ProcedureCategory.Identite, "Identite", "identite", "Carte nationale d'identite et documents d'identification."),
        new(ProcedureCategory.Residence, "Residence", "residence", "Certificats et attestations lies au domicile."),
        new(ProcedureCategory.DossierAdministratif, "Dossier administratif", "dossier-administratif", "Constitution et verification des dossiers administratifs."),
        new(ProcedureCategory.Education, "Education", "education", "Dossiers scolaires et services educatifs."),
        new(ProcedureCategory.Fiscalite, "Fiscalite", "fiscalite", "Procedures fiscales et declarations.")
    ];

    private readonly IReadOnlyList<PublicServiceOffice> _offices =
    [
        new(1, "Commune Urbaine d'Antananarivo", "Etat civil", "Analakely", "Antananarivo", "Lun-Ven 08:00-16:00", "+261 20 22 200 00", "contact@cua.mg", -18.908, 47.525),
        new(2, "Arrondissement administratif d'Isotry", "Residence", "Isotry", "Antananarivo", "Lun-Ven 08:00-15:30", "+261 34 00 000 01", "isotry@service-public.mg", -18.912, 47.514),
        new(3, "Centre d'immatriculation CIN", "Identite nationale", "Anosy", "Antananarivo", "Lun-Ven 07:30-15:00", "+261 34 00 000 02", "cin@interieur.mg", -18.916, 47.521),
        new(4, "Direction Regionale de l'Education", "Education", "Ampefiloha", "Antananarivo", "Lun-Ven 08:00-16:00", "+261 34 00 000 03", "education@service-public.mg", -18.920, 47.519)
    ];

    private readonly List<AdministrativeProcedure> _procedures =
    [
        new()
        {
            Id = 1,
            Slug = "acte-de-naissance",
            Title = "Demande d'acte de naissance",
            Summary = "Obtenir une copie officielle d'un acte de naissance pour inscription, dossier scolaire ou formalite administrative.",
            Category = ProcedureCategory.EtatCivil,
            Audience = "Citoyens, parents, tuteurs et personnes mandatees",
            Eligibility = "La naissance doit etre declaree dans le registre de la commune concernee.",
            ProcessingTime = "1 a 3 jours ouvrables",
            Cost = "Selon tarif communal",
            DepositLocation = "Bureau de l'etat civil de la commune de naissance",
            LanguageLevel = "Simple",
            Tags = ["naissance", "etat civil", "copie", "commune"],
            Views = 1280,
            UpdatedAt = new DateTime(2026, 5, 4),
            OfficeIds = [1],
            Documents =
            [
                new("Reference ou copie ancienne de l'acte", "Facilite la recherche dans le registre."),
                new("Piece d'identite du demandeur", "CIN, passeport ou document equivalent."),
                new("Procuration", "Necessaire si la demande est faite pour une autre personne.", false)
            ],
            Steps =
            [
                new(1, "Identifier la commune", "Verifier que la naissance a ete declaree dans cette commune."),
                new(2, "Preparer les informations", "Rassembler nom, prenoms, date de naissance et nom des parents."),
                new(3, "Deposer la demande", "Se presenter au guichet de l'etat civil ou envoyer un mandataire."),
                new(4, "Payer les frais", "Regler le cout fixe par la commune et conserver le recu."),
                new(5, "Recuperer l'acte", "Verifier l'orthographe des informations avant de quitter le bureau.")
            ]
        },
        new()
        {
            Id = 2,
            Slug = "carte-identite-nationale",
            Title = "Obtention de la carte d'identite nationale",
            Summary = "Constituer le dossier de premiere demande ou de renouvellement de CIN.",
            Category = ProcedureCategory.Identite,
            Audience = "Citoyens majeurs ou personnes atteignant l'age legal",
            Eligibility = "Avoir la nationalite malagasy et presenter les pieces d'etat civil requises.",
            ProcessingTime = "7 a 30 jours selon le centre",
            Cost = "Variable selon premiere demande, duplicata ou renouvellement",
            DepositLocation = "Centre CIN ou service administratif competent",
            LanguageLevel = "Accompagne",
            Tags = ["cin", "identite", "photo", "duplicata"],
            Views = 1645,
            UpdatedAt = new DateTime(2026, 5, 10),
            OfficeIds = [3],
            Documents =
            [
                new("Acte de naissance recent", "Copie lisible et conforme."),
                new("Certificat de residence", "Delivre par le fokontany ou la commune."),
                new("Photos d'identite", "Format administratif recent."),
                new("Ancienne CIN", "Pour renouvellement ou remplacement.", false)
            ],
            Steps =
            [
                new(1, "Verifier le type de demande", "Premiere demande, renouvellement, perte ou deterioration."),
                new(2, "Constituer le dossier", "Preparer les pieces originales et copies demandees."),
                new(3, "Deposer au centre", "Faire verifier le dossier par l'agent administratif."),
                new(4, "Effectuer l'enrolement", "Photo, signature et controle des informations."),
                new(5, "Suivre le retrait", "Revenir avec le recu a la date indiquee.")
            ]
        },
        new()
        {
            Id = 3,
            Slug = "certificat-de-residence",
            Title = "Certificat de residence",
            Summary = "Obtenir une attestation prouvant le lieu de residence actuel du citoyen.",
            Category = ProcedureCategory.Residence,
            Audience = "Residents d'un fokontany ou d'une commune",
            Eligibility = "Habiter effectivement dans la zone administrative concernee.",
            ProcessingTime = "Le jour meme ou 48 heures",
            Cost = "Selon fokontany ou commune",
            DepositLocation = "Fokontany, arrondissement ou commune",
            LanguageLevel = "Simple",
            Tags = ["residence", "fokontany", "adresse", "attestation"],
            Views = 980,
            UpdatedAt = new DateTime(2026, 4, 28),
            OfficeIds = [2],
            Documents =
            [
                new("Piece d'identite", "Original et copie si demande."),
                new("Justificatif de domicile", "Facture, declaration du chef fokontany ou certificat d'hebergement."),
                new("Carnet fokontany", "Si disponible dans la localite.", false)
            ],
            Steps =
            [
                new(1, "Se presenter localement", "Aller au bureau du fokontany ou de l'arrondissement."),
                new(2, "Declarer l'adresse", "Indiquer clairement lot, quartier et commune."),
                new(3, "Verification", "L'agent confirme la residence selon les registres locaux."),
                new(4, "Signature et cachet", "Le document est valide par le responsable habilite.")
            ]
        },
        new()
        {
            Id = 4,
            Slug = "equivalence-dossier-scolaire",
            Title = "Constitution d'un dossier scolaire administratif",
            Summary = "Preparer les pieces frequemment demandees pour une inscription, bourse ou transfert scolaire.",
            Category = ProcedureCategory.Education,
            Audience = "Eleves, etudiants, parents et etablissements",
            Eligibility = "Etre inscrit ou candidat dans un etablissement reconnu.",
            ProcessingTime = "2 a 10 jours selon les pieces",
            Cost = "Variable selon les documents certifies",
            DepositLocation = "Etablissement, direction regionale ou service de scolarite",
            LanguageLevel = "Accompagne",
            Tags = ["ecole", "dossier", "certificat", "inscription"],
            Views = 720,
            UpdatedAt = new DateTime(2026, 4, 20),
            OfficeIds = [4],
            Documents =
            [
                new("Acte de naissance", "Copie recente pour identifier l'etudiant."),
                new("Certificat de scolarite", "Document emis par l'etablissement."),
                new("Releves de notes", "Selon le niveau ou concours vise."),
                new("Photos d'identite", "Format demande par l'etablissement.")
            ],
            Steps =
            [
                new(1, "Lire l'avis officiel", "Verifier la liste exacte des pieces demandees."),
                new(2, "Classer les documents", "Mettre originaux et copies dans un ordre logique."),
                new(3, "Certifier les copies", "Faire legaliser les documents si l'avis l'exige."),
                new(4, "Deposer avant delai", "Demander un recu ou une preuve de depot.")
            ]
        },
        CreateProcedure(
            5,
            "acte-de-mariage",
            "Demande d'acte de mariage",
            "Obtenir une copie officielle d'un acte de mariage pour dossier familial, visa ou formalite administrative.",
            ProcedureCategory.EtatCivil,
            "Epoux, epouses, ayants droit et personnes mandatees",
            "Le mariage doit etre inscrit dans le registre de la commune concernee.",
            "1 a 3 jours ouvrables",
            "Selon tarif communal",
            "Bureau de l'etat civil de la commune du mariage",
            "Simple",
            ["mariage", "etat civil", "famille", "copie"],
            865,
            new DateTime(2026, 5, 18),
            [1]),
        CreateProcedure(
            6,
            "acte-de-deces",
            "Demande d'acte de deces",
            "Obtenir une copie d'acte de deces pour succession, pension, assurance ou regularisation administrative.",
            ProcedureCategory.EtatCivil,
            "Famille, ayants droit, notaires et personnes autorisees",
            "Le deces doit avoir ete declare dans la commune concernee.",
            "1 a 5 jours ouvrables",
            "Selon tarif communal",
            "Bureau de l'etat civil de la commune de deces",
            "Simple",
            ["deces", "etat civil", "succession", "famille"],
            740,
            new DateTime(2026, 5, 16),
            [1]),
        CreateProcedure(
            7,
            "duplicata-cin",
            "Duplicata de carte d'identite nationale",
            "Demander un duplicata de CIN apres perte, vol ou deterioration du document original.",
            ProcedureCategory.Identite,
            "Citoyens disposant deja d'une CIN",
            "Declarer la perte ou presenter l'ancienne carte deterioree selon le cas.",
            "7 a 30 jours selon le centre",
            "Variable selon le motif",
            "Centre CIN ou service administratif competent",
            "Accompagne",
            ["cin", "duplicata", "perte", "identite"],
            1190,
            new DateTime(2026, 5, 14),
            [3]),
        CreateProcedure(
            8,
            "passeport-ordinaire",
            "Demande de passeport ordinaire",
            "Preparer le dossier de demande ou de renouvellement d'un passeport ordinaire.",
            ProcedureCategory.Identite,
            "Citoyens malagasy souhaitant voyager a l'etranger",
            "Presenter une identite valide et les justificatifs exiges par le service competent.",
            "10 a 30 jours ouvrables",
            "Selon tarif officiel",
            "Service des passeports ou guichet habilite",
            "Accompagne",
            ["passeport", "voyage", "identite", "renouvellement"],
            1325,
            new DateTime(2026, 5, 11),
            [3]),
        CreateProcedure(
            9,
            "legalisation-signature",
            "Legalisation de signature",
            "Faire certifier une signature sur un document administratif ou une declaration.",
            ProcedureCategory.DossierAdministratif,
            "Citoyens, associations et petites entreprises",
            "Signer le document devant l'agent habilite et presenter une piece d'identite.",
            "Le jour meme",
            "Selon tarif communal",
            "Commune, fokontany ou arrondissement habilite",
            "Simple",
            ["legalisation", "signature", "document", "commune"],
            1015,
            new DateTime(2026, 5, 9),
            [2]),
        CreateProcedure(
            10,
            "certificat-de-celibataire",
            "Certificat de celibat",
            "Obtenir une attestation indiquant qu'une personne n'est pas inscrite comme mariee dans la commune.",
            ProcedureCategory.EtatCivil,
            "Citoyens preparant un mariage ou un dossier administratif",
            "La personne doit etre rattachee a la commune ou presenter les justificatifs requis.",
            "1 a 5 jours ouvrables",
            "Selon tarif communal",
            "Bureau de l'etat civil ou commune de rattachement",
            "Simple",
            ["celibat", "mariage", "etat civil", "certificat"],
            690,
            new DateTime(2026, 5, 7),
            [1]),
        CreateProcedure(
            11,
            "permis-de-construire",
            "Demande de permis de construire",
            "Deposer un dossier de permis avant travaux de construction, extension ou modification importante.",
            ProcedureCategory.DossierAdministratif,
            "Proprietaires, mandataires, architectes et promoteurs",
            "Disposer d'un terrain identifiable et respecter les regles d'urbanisme applicables.",
            "15 a 60 jours selon instruction",
            "Selon surface et reglement local",
            "Service urbanisme de la commune",
            "Complexe",
            ["permis", "construire", "urbanisme", "terrain"],
            560,
            new DateTime(2026, 5, 6),
            [1]),
        CreateProcedure(
            12,
            "certificat-de-scolarite",
            "Certificat de scolarite",
            "Obtenir une attestation confirmant l'inscription d'un eleve ou etudiant dans un etablissement.",
            ProcedureCategory.Education,
            "Eleves, etudiants, parents ou tuteurs",
            "Etre inscrit dans l'etablissement pour l'annee ou la periode concernee.",
            "Le jour meme a 3 jours",
            "Souvent gratuit selon etablissement",
            "Secretariat de l'etablissement ou service de scolarite",
            "Simple",
            ["scolarite", "ecole", "certificat", "inscription"],
            930,
            new DateTime(2026, 5, 5),
            [4]),
        CreateProcedure(
            13,
            "attestation-de-bourse",
            "Attestation de bourse d'etudes",
            "Demander une attestation confirmant l'attribution ou le statut d'une bourse d'etudes.",
            ProcedureCategory.Education,
            "Etudiants beneficiaires ou candidats a une bourse",
            "Avoir un dossier de bourse enregistre ou une decision d'attribution.",
            "3 a 10 jours ouvrables",
            "Gratuit",
            "Service de scolarite, direction regionale ou organisme de bourse",
            "Accompagne",
            ["bourse", "etudiant", "attestation", "education"],
            515,
            new DateTime(2026, 5, 3),
            [4]),
        CreateProcedure(
            14,
            "certificat-fiscal",
            "Certificat de situation fiscale",
            "Obtenir un document indiquant la situation fiscale d'une personne ou d'une activite.",
            ProcedureCategory.Fiscalite,
            "Contribuables, entrepreneurs, associations et mandataires",
            "Etre identifie aupres du service fiscal et presenter les informations de reference.",
            "2 a 10 jours ouvrables",
            "Selon tarif ou procedure fiscale",
            "Centre fiscal competent",
            "Accompagne",
            ["fiscalite", "impot", "certificat", "contribuable"],
            780,
            new DateTime(2026, 5, 1),
            [1]),
        CreateProcedure(
            15,
            "declaration-naissance",
            "Declaration de naissance",
            "Declarer une naissance a l'etat civil afin d'inscrire l'enfant dans les registres officiels.",
            ProcedureCategory.EtatCivil,
            "Parents, tuteurs ou declarants autorises",
            "La naissance doit etre declaree dans les delais ou suivre la procedure de regularisation.",
            "Le jour meme a 5 jours",
            "Selon tarif communal",
            "Bureau de l'etat civil de la commune de naissance",
            "Accompagne",
            ["naissance", "declaration", "enfant", "etat civil"],
            1120,
            new DateTime(2026, 4, 30),
            [1])
    ];

    private readonly IReadOnlyList<PublicUpdate> _updates =
    [
        new("Mise a jour CIN", "Les centres pilotes acceptent un suivi par numero de recu.", "Identite", new DateTime(2026, 5, 12)),
        new("Horaires communaux", "Certains guichets ferment plus tot pendant les inventaires mensuels.", "Alerte", new DateTime(2026, 5, 8)),
        new("Guide simplifie", "Les fiches de demarches sont maintenant classees par niveau de difficulte.", "Education", new DateTime(2026, 5, 2))
    ];

    public IReadOnlyList<ProcedureCategoryInfo> GetCategories() => _categories;

    public IReadOnlyList<AdministrativeProcedure> GetProcedures(string? query = null, ProcedureCategory? category = null)
    {
        return SearchProcedures(new ProcedureSearchCriteria(query, category));
    }

    public IReadOnlyList<AdministrativeProcedure> SearchProcedures(ProcedureSearchCriteria criteria)
    {
        var normalizedQuery = criteria.Query?.Trim();
        var normalizedCommune = criteria.Commune?.Trim();
        var procedures = _procedures.AsEnumerable();

        if (criteria.Category.HasValue)
        {
            procedures = procedures.Where(procedure => procedure.Category == criteria.Category.Value);
        }

        if (!string.IsNullOrWhiteSpace(normalizedQuery))
        {
            procedures = procedures.Where(procedure =>
                procedure.Title.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                procedure.Summary.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                procedure.Tags.Any(tag => tag.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(normalizedCommune))
        {
            var offices = _offices
                .Where(office => office.City.Contains(normalizedCommune, StringComparison.OrdinalIgnoreCase) ||
                                 office.Address.Contains(normalizedCommune, StringComparison.OrdinalIgnoreCase))
                .Select(office => office.Id)
                .ToHashSet();

            procedures = procedures.Where(procedure => procedure.OfficeIds.Any(offices.Contains));
        }

        procedures = criteria.Cost switch
        {
            ProcedureCostFilter.Free => procedures.Where(procedure => IsFree(procedure.Cost)),
            ProcedureCostFilter.Paid => procedures.Where(procedure => !IsFree(procedure.Cost)),
            _ => procedures
        };

        procedures = criteria.Sort switch
        {
            ProcedureSearchSort.UpdatedAt => procedures.OrderByDescending(procedure => procedure.UpdatedAt),
            ProcedureSearchSort.Relevance when !string.IsNullOrWhiteSpace(normalizedQuery) => procedures
                .OrderByDescending(procedure => procedure.Title.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
                .ThenByDescending(procedure => procedure.Tags.Any(tag => tag.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)))
                .ThenByDescending(procedure => procedure.Views),
            _ => procedures.OrderByDescending(procedure => procedure.Views)
        };

        return procedures.ToList();
    }

    public AdministrativeProcedure? GetProcedureBySlug(string slug) =>
        _procedures.FirstOrDefault(procedure => procedure.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<PublicServiceOffice> GetOffices() => _offices;

    public IReadOnlyList<PublicServiceOffice> GetOfficesByIds(IEnumerable<int> ids)
    {
        var idSet = ids.ToHashSet();
        return _offices.Where(office => idSet.Contains(office.Id)).ToList();
    }

    public IReadOnlyList<PublicUpdate> GetUpdates() => _updates.OrderByDescending(update => update.PublishedAt).ToList();

    public DashboardViewModel GetDashboard()
    {
        var proceduresByCategory = _procedures
            .GroupBy(procedure => procedure.Category)
            .ToDictionary(group => group.Key, group => group.Count());

        return new DashboardViewModel(
            _procedures.Count,
            _offices.Count,
            _updates.Count,
            _procedures.Sum(procedure => procedure.Views),
            _procedures.OrderByDescending(procedure => procedure.Views).Take(4).ToList(),
            proceduresByCategory,
            ["Antananarivo Renivohitra", "Atsimondrano", "Toamasina I"],
            BuildDailyActivity(_procedures));
    }

    public AdministrativeProcedure CreateProcedure(ProcedureInput input)
    {
        var procedure = MapInput(input, _procedures.Count == 0 ? 1 : _procedures.Max(item => item.Id) + 1, 0, DateTime.UtcNow);
        _procedures.Add(procedure);
        return procedure;
    }

    public bool UpdateProcedure(int id, ProcedureInput input)
    {
        var index = _procedures.FindIndex(procedure => procedure.Id == id);

        if (index < 0)
        {
            return false;
        }

        _procedures[index] = MapInput(input, id, _procedures[index].Views, DateTime.UtcNow);
        return true;
    }

    public bool DeleteProcedure(int id)
    {
        var procedure = _procedures.FirstOrDefault(item => item.Id == id);

        return procedure is not null && _procedures.Remove(procedure);
    }

    private static AdministrativeProcedure MapInput(ProcedureInput input, int id, int views, DateTime updatedAt) =>
        new()
        {
            Id = id,
            Slug = input.Slug,
            Title = input.Title,
            Summary = input.Summary,
            Category = input.Category,
            Audience = input.Audience,
            Eligibility = input.Eligibility,
            ProcessingTime = input.ProcessingTime,
            Cost = input.Cost,
            DepositLocation = input.DepositLocation,
            LanguageLevel = input.LanguageLevel,
            Tags = input.Tags,
            Steps = input.Steps,
            Documents = input.Documents,
            OfficeIds = input.OfficeIds,
            Views = views,
            UpdatedAt = updatedAt
        };

    private static AdministrativeProcedure CreateProcedure(
        int id,
        string slug,
        string title,
        string summary,
        ProcedureCategory category,
        string audience,
        string eligibility,
        string processingTime,
        string cost,
        string depositLocation,
        string languageLevel,
        IReadOnlyList<string> tags,
        int views,
        DateTime updatedAt,
        IReadOnlyList<int> officeIds) =>
        new()
        {
            Id = id,
            Slug = slug,
            Title = title,
            Summary = summary,
            Category = category,
            Audience = audience,
            Eligibility = eligibility,
            ProcessingTime = processingTime,
            Cost = cost,
            DepositLocation = depositLocation,
            LanguageLevel = languageLevel,
            Tags = tags,
            Views = views,
            UpdatedAt = updatedAt,
            OfficeIds = officeIds,
            Documents =
            [
                new("Piece d'identite", "Original et copie si demande."),
                new("Formulaire ou demande ecrite", "Complete selon le modele du service."),
                new("Justificatif complementaire", "Selon la demarche et le service competent.", false)
            ],
            Steps =
            [
                new(1, "Verifier les conditions", "Lire les criteres et identifier le service competent."),
                new(2, "Constituer le dossier", "Rassembler les pieces obligatoires et facultatives utiles."),
                new(3, "Deposer la demande", "Faire enregistrer le dossier au guichet ou service indique."),
                new(4, "Suivre le traitement", "Conserver le recu et repondre aux demandes de complement."),
                new(5, "Retirer le document", "Verifier les informations avant de quitter le service.")
            ]
        };

    private static IReadOnlyList<DashboardTrendPoint> BuildDailyActivity(IReadOnlyList<AdministrativeProcedure> procedures)
    {
        var startDate = DateTime.Today.AddDays(-29);
        var totalViews = Math.Max(procedures.Sum(procedure => procedure.Views), 1);

        return Enumerable.Range(0, 30)
            .Select(index =>
            {
                var date = startDate.AddDays(index);
                var dailyWeight = 0.72 + (index % 7 * 0.055) + (index / 10 * 0.08);
                var views = Math.Max(8, (int)Math.Round(totalViews / 30.0 * dailyWeight));
                var searches = Math.Max(2, views / 7 + index % 5);

                return new DashboardTrendPoint(date, views, searches);
            })
            .ToList();
    }

    private static bool IsFree(string cost) =>
        cost.Contains("gratuit", StringComparison.OrdinalIgnoreCase) ||
        cost.Contains("0 ar", StringComparison.OrdinalIgnoreCase);
}
