using CivicGuide.Data.Entities;
using CivicGuide.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CivicGuide.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FaniloGovDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Procedures.AnyAsync())
        {
            return;
        }

        var categories = new List<CategoryEntity>
        {
            new() { Code = ProcedureCategory.EtatCivil, Name = "Etat civil", Slug = "etat-civil", Description = "Actes de naissance, mariage, deces et documents familiaux." },
            new() { Code = ProcedureCategory.Identite, Name = "Identite", Slug = "identite", Description = "Carte nationale d'identite et documents d'identification." },
            new() { Code = ProcedureCategory.Residence, Name = "Residence", Slug = "residence", Description = "Certificats et attestations lies au domicile." },
            new() { Code = ProcedureCategory.DossierAdministratif, Name = "Dossier administratif", Slug = "dossier-administratif", Description = "Constitution et verification des dossiers administratifs." },
            new() { Code = ProcedureCategory.Education, Name = "Education", Slug = "education", Description = "Dossiers scolaires et services educatifs." },
            new() { Code = ProcedureCategory.Fiscalite, Name = "Fiscalite", Slug = "fiscalite", Description = "Procedures fiscales et declaration." }
        };

        var offices = new List<PublicServiceOfficeEntity>
        {
            new() { Name = "Commune Urbaine d'Antananarivo", Type = "Etat civil", Address = "Analakely", City = "Antananarivo", Commune = "Antananarivo Renivohitra", OpeningHours = "Lun-Ven 08:00-16:00", Phone = "+261 20 22 200 00", Email = "contact@cua.mg", Latitude = -18.908, Longitude = 47.525 },
            new() { Name = "Arrondissement administratif d'Isotry", Type = "Residence", Address = "Isotry", City = "Antananarivo", Commune = "Antananarivo Renivohitra", OpeningHours = "Lun-Ven 08:00-15:30", Phone = "+261 34 00 000 01", Email = "isotry@service-public.mg", Latitude = -18.912, Longitude = 47.514 },
            new() { Name = "Centre d'immatriculation CIN", Type = "Identite nationale", Address = "Anosy", City = "Antananarivo", Commune = "Antananarivo Renivohitra", OpeningHours = "Lun-Ven 07:30-15:00", Phone = "+261 34 00 000 02", Email = "cin@interieur.mg", Latitude = -18.916, Longitude = 47.521 },
            new() { Name = "Direction Regionale de l'Education", Type = "Education", Address = "Ampefiloha", City = "Antananarivo", Commune = "Antananarivo Renivohitra", OpeningHours = "Lun-Ven 08:00-16:00", Phone = "+261 34 00 000 03", Email = "education@service-public.mg", Latitude = -18.920, Longitude = 47.519 }
        };

        context.Categories.AddRange(categories);
        context.PublicServiceOffices.AddRange(offices);
        await context.SaveChangesAsync();

        CategoryEntity Category(ProcedureCategory code) => categories.Single(category => category.Code == code);

        var procedures = new List<ProcedureEntity>
        {
            CreateProcedure(
                "acte-de-naissance",
                "Demande d'acte de naissance",
                "Obtenir une copie officielle d'un acte de naissance pour inscription, dossier scolaire ou formalite administrative.",
                ProcedureCategory.EtatCivil,
                Category(ProcedureCategory.EtatCivil),
                "Citoyens, parents, tuteurs et personnes mandatees",
                "La naissance doit etre declaree dans le registre de la commune concernee.",
                "1 a 3 jours ouvrables",
                "Selon tarif communal",
                "Bureau de l'etat civil de la commune de naissance",
                "Simple",
                1280,
                new DateTime(2026, 5, 4),
                ["naissance", "etat civil", "copie", "commune"],
                [new(1, "Identifier la commune", "Verifier que la naissance a ete declaree dans cette commune."), new(2, "Preparer les informations", "Rassembler nom, prenoms, date de naissance et nom des parents."), new(3, "Deposer la demande", "Se presenter au guichet de l'etat civil ou envoyer un mandataire."), new(4, "Payer les frais", "Regler le cout fixe par la commune et conserver le recu."), new(5, "Recuperer l'acte", "Verifier l'orthographe des informations avant de quitter le bureau.")],
                [new("Reference ou copie ancienne de l'acte", "Facilite la recherche dans le registre."), new("Piece d'identite du demandeur", "CIN, passeport ou document equivalent."), new("Procuration", "Necessaire si la demande est faite pour une autre personne.", false)],
                [offices[0]]),
            CreateProcedure(
                "carte-identite-nationale",
                "Obtention de la carte d'identite nationale",
                "Constituer le dossier de premiere demande ou de renouvellement de CIN.",
                ProcedureCategory.Identite,
                Category(ProcedureCategory.Identite),
                "Citoyens majeurs ou personnes atteignant l'age legal",
                "Avoir la nationalite malagasy et presenter les pieces d'etat civil requises.",
                "7 a 30 jours selon le centre",
                "Variable selon premiere demande, duplicata ou renouvellement",
                "Centre CIN ou service administratif competent",
                "Accompagne",
                1645,
                new DateTime(2026, 5, 10),
                ["cin", "identite", "photo", "duplicata"],
                [new(1, "Verifier le type de demande", "Premiere demande, renouvellement, perte ou deterioration."), new(2, "Constituer le dossier", "Preparer les pieces originales et copies demandees."), new(3, "Deposer au centre", "Faire verifier le dossier par l'agent administratif."), new(4, "Effectuer l'enrolement", "Photo, signature et controle des informations."), new(5, "Suivre le retrait", "Revenir avec le recu a la date indiquee.")],
                [new("Acte de naissance recent", "Copie lisible et conforme."), new("Certificat de residence", "Delivre par le fokontany ou la commune."), new("Photos d'identite", "Format administratif recent."), new("Ancienne CIN", "Pour renouvellement ou remplacement.", false)],
                [offices[2]]),
            CreateProcedure(
                "certificat-de-residence",
                "Certificat de residence",
                "Obtenir une attestation prouvant le lieu de residence actuel du citoyen.",
                ProcedureCategory.Residence,
                Category(ProcedureCategory.Residence),
                "Residents d'un fokontany ou d'une commune",
                "Habiter effectivement dans la zone administrative concernee.",
                "Le jour meme ou 48 heures",
                "Selon fokontany ou commune",
                "Fokontany, arrondissement ou commune",
                "Simple",
                980,
                new DateTime(2026, 4, 28),
                ["residence", "fokontany", "adresse", "attestation"],
                [new(1, "Se presenter localement", "Aller au bureau du fokontany ou de l'arrondissement."), new(2, "Declarer l'adresse", "Indiquer clairement lot, quartier et commune."), new(3, "Verification", "L'agent confirme la residence selon les registres locaux."), new(4, "Signature et cachet", "Le document est valide par le responsable habilite.")],
                [new("Piece d'identite", "Original et copie si demande."), new("Justificatif de domicile", "Facture, declaration du chef fokontany ou certificat d'hebergement."), new("Carnet fokontany", "Si disponible dans la localite.", false)],
                [offices[1]]),
            CreateProcedure(
                "equivalence-dossier-scolaire",
                "Constitution d'un dossier scolaire administratif",
                "Preparer les pieces frequemment demandees pour une inscription, bourse ou transfert scolaire.",
                ProcedureCategory.Education,
                Category(ProcedureCategory.Education),
                "Eleves, etudiants, parents et etablissements",
                "Etre inscrit ou candidat dans un etablissement reconnu.",
                "2 a 10 jours selon les pieces",
                "Variable selon les documents certifies",
                "Etablissement, direction regionale ou service de scolarite",
                "Accompagne",
                720,
                new DateTime(2026, 4, 20),
                ["ecole", "dossier", "certificat", "inscription"],
                [new(1, "Lire l'avis officiel", "Verifier la liste exacte des pieces demandees."), new(2, "Classer les documents", "Mettre originaux et copies dans un ordre logique."), new(3, "Certifier les copies", "Faire legaliser les documents si l'avis l'exige."), new(4, "Deposer avant delai", "Demander un recu ou une preuve de depot.")],
                [new("Acte de naissance", "Copie recente pour identifier l'etudiant."), new("Certificat de scolarite", "Document emis par l'etablissement."), new("Releves de notes", "Selon le niveau ou concours vise."), new("Photos d'identite", "Format demande par l'etablissement.")],
                [offices[3]])
            ,
            CreateProcedure(
                "acte-de-mariage",
                "Demande d'acte de mariage",
                "Obtenir une copie officielle d'un acte de mariage pour dossier familial, visa ou formalite administrative.",
                ProcedureCategory.EtatCivil,
                Category(ProcedureCategory.EtatCivil),
                "Epoux, epouses, ayants droit et personnes mandatees",
                "Le mariage doit etre inscrit dans le registre de la commune concernee.",
                "1 a 3 jours ouvrables",
                "Selon tarif communal",
                "Bureau de l'etat civil de la commune du mariage",
                "Simple",
                865,
                new DateTime(2026, 5, 18),
                ["mariage", "etat civil", "famille", "copie"],
                [new(1, "Identifier la commune", "Confirmer le lieu d'enregistrement du mariage."), new(2, "Rassembler les references", "Preparer noms des epoux et date du mariage."), new(3, "Deposer la demande", "Presenter la piece d'identite ou une procuration."), new(4, "Retirer l'acte", "Verifier les informations avant utilisation.")],
                [new("Piece d'identite du demandeur", "Document original ou copie lisible."), new("Reference du registre", "Date et lieu du mariage si disponible."), new("Procuration", "Demandee si la personne agit pour un tiers.", false)],
                [offices[0]]),
            CreateProcedure(
                "acte-de-deces",
                "Demande d'acte de deces",
                "Obtenir une copie d'acte de deces pour succession, pension, assurance ou regularisation administrative.",
                ProcedureCategory.EtatCivil,
                Category(ProcedureCategory.EtatCivil),
                "Famille, ayants droit, notaires et personnes autorisees",
                "Le deces doit avoir ete declare dans la commune concernee.",
                "1 a 5 jours ouvrables",
                "Selon tarif communal",
                "Bureau de l'etat civil de la commune de deces",
                "Simple",
                740,
                new DateTime(2026, 5, 16),
                ["deces", "etat civil", "succession", "famille"],
                [new(1, "Verifier l'enregistrement", "Confirmer que le deces figure dans le registre communal."), new(2, "Presenter la demande", "Indiquer identite du defunt et date du deces."), new(3, "Payer les frais", "Regler le tarif communal applicable."), new(4, "Retirer la copie", "Controler les noms et dates inscrits.")],
                [new("Piece d'identite du demandeur", "Necessaire pour verifier le lien ou mandat."), new("Informations sur le defunt", "Nom, prenoms, date et lieu de deces."), new("Mandat ou justificatif", "Si demande par un representant.", false)],
                [offices[0]]),
            CreateProcedure(
                "duplicata-cin",
                "Duplicata de carte d'identite nationale",
                "Demander un duplicata de CIN apres perte, vol ou deterioration du document original.",
                ProcedureCategory.Identite,
                Category(ProcedureCategory.Identite),
                "Citoyens disposant deja d'une CIN",
                "Declarer la perte ou presenter l'ancienne carte deterioree selon le cas.",
                "7 a 30 jours selon le centre",
                "Variable selon le motif",
                "Centre CIN ou service administratif competent",
                "Accompagne",
                1190,
                new DateTime(2026, 5, 14),
                ["cin", "duplicata", "perte", "identite"],
                [new(1, "Declarer la perte", "Obtenir une declaration si le document est perdu ou vole."), new(2, "Constituer le dossier", "Joindre acte de naissance, residence et photos."), new(3, "Deposer au centre CIN", "Faire verifier les pieces par l'agent."), new(4, "Suivre le retrait", "Conserver le recu jusqu'a la remise.")],
                [new("Declaration de perte", "Demandee en cas de perte ou vol."), new("Acte de naissance", "Copie recente et lisible."), new("Certificat de residence", "Delivre par l'autorite locale."), new("Photos d'identite", "Format administratif recent.")],
                [offices[2]]),
            CreateProcedure(
                "passeport-ordinaire",
                "Demande de passeport ordinaire",
                "Preparer le dossier de demande ou de renouvellement d'un passeport ordinaire.",
                ProcedureCategory.Identite,
                Category(ProcedureCategory.Identite),
                "Citoyens malagasy souhaitant voyager a l'etranger",
                "Presenter une identite valide et les justificatifs exiges par le service competent.",
                "10 a 30 jours ouvrables",
                "Selon tarif officiel",
                "Service des passeports ou guichet habilite",
                "Accompagne",
                1325,
                new DateTime(2026, 5, 11),
                ["passeport", "voyage", "identite", "renouvellement"],
                [new(1, "Verifier le motif", "Premiere demande, renouvellement ou passeport perdu."), new(2, "Preparer les pieces", "Rassembler documents d'etat civil et identite."), new(3, "Deposer la demande", "Se presenter au service competent."), new(4, "Effectuer l'enrolement", "Photo, signature et controle des informations."), new(5, "Retirer le passeport", "Presenter le recu au retrait.")],
                [new("CIN ou justificatif d'identite", "Original et copie."), new("Acte de naissance", "Copie recente."), new("Photos d'identite", "Format exige par le service."), new("Ancien passeport", "Pour renouvellement.", false)],
                [offices[2]]),
            CreateProcedure(
                "legalisation-signature",
                "Legalisation de signature",
                "Faire certifier une signature sur un document administratif ou une declaration.",
                ProcedureCategory.DossierAdministratif,
                Category(ProcedureCategory.DossierAdministratif),
                "Citoyens, associations et petites entreprises",
                "Signer le document devant l'agent habilite et presenter une piece d'identite.",
                "Le jour meme",
                "Selon tarif communal",
                "Commune, fokontany ou arrondissement habilite",
                "Simple",
                1015,
                new DateTime(2026, 5, 9),
                ["legalisation", "signature", "document", "commune"],
                [new(1, "Preparer le document", "Ne pas signer avant verification si la presence est exigee."), new(2, "Presenter l'identite", "Remettre une piece d'identite valide."), new(3, "Signer devant l'agent", "L'agent compare les informations."), new(4, "Recuperer le document", "Verifier cachet, date et signature officielle.")],
                [new("Document a legaliser", "Original complet et lisible."), new("Piece d'identite", "CIN, passeport ou document equivalent."), new("Copie du document", "Demandee dans certaines communes.", false)],
                [offices[1]]),
            CreateProcedure(
                "certificat-de-celibataire",
                "Certificat de celibat",
                "Obtenir une attestation indiquant qu'une personne n'est pas inscrite comme mariee dans la commune.",
                ProcedureCategory.EtatCivil,
                Category(ProcedureCategory.EtatCivil),
                "Citoyens preparant un mariage ou un dossier administratif",
                "La personne doit etre rattachee a la commune ou presenter les justificatifs requis.",
                "1 a 5 jours ouvrables",
                "Selon tarif communal",
                "Bureau de l'etat civil ou commune de rattachement",
                "Simple",
                690,
                new DateTime(2026, 5, 7),
                ["celibat", "mariage", "etat civil", "certificat"],
                [new(1, "Demander la liste locale", "Verifier les pieces exactes selon la commune."), new(2, "Presenter les actes", "Fournir acte de naissance et identite."), new(3, "Controle du registre", "La commune verifie les inscriptions disponibles."), new(4, "Retirer le certificat", "Verifier l'orthographe et la date.")],
                [new("Acte de naissance recent", "Copie permettant l'identification."), new("Piece d'identite", "Original ou copie conforme."), new("Certificat de residence", "Si la commune le demande.", false)],
                [offices[0]]),
            CreateProcedure(
                "permis-de-construire",
                "Demande de permis de construire",
                "Deposer un dossier de permis avant travaux de construction, extension ou modification importante.",
                ProcedureCategory.DossierAdministratif,
                Category(ProcedureCategory.DossierAdministratif),
                "Proprietaires, mandataires, architectes et promoteurs",
                "Disposer d'un terrain identifiable et respecter les regles d'urbanisme applicables.",
                "15 a 60 jours selon instruction",
                "Selon surface et reglement local",
                "Service urbanisme de la commune",
                "Complexe",
                560,
                new DateTime(2026, 5, 6),
                ["permis", "construire", "urbanisme", "terrain"],
                [new(1, "Retirer le formulaire", "Demander le modele officiel a la commune."), new(2, "Constituer les plans", "Joindre plans, situation et justificatifs fonciers."), new(3, "Deposer le dossier", "Recevoir un recu d'instruction."), new(4, "Suivre l'avis technique", "Repondre aux demandes de complement."), new(5, "Retirer la decision", "Respecter les prescriptions indiquees.")],
                [new("Formulaire de demande", "Complete et signe."), new("Plan de situation", "Localisation du terrain."), new("Pieces foncieres", "Titre, certificat ou justificatif reconnu."), new("Plans de construction", "Selon exigences de la commune.")],
                [offices[0]]),
            CreateProcedure(
                "certificat-de-scolarite",
                "Certificat de scolarite",
                "Obtenir une attestation confirmant l'inscription d'un eleve ou etudiant dans un etablissement.",
                ProcedureCategory.Education,
                Category(ProcedureCategory.Education),
                "Eleves, etudiants, parents ou tuteurs",
                "Etre inscrit dans l'etablissement pour l'annee ou la periode concernee.",
                "Le jour meme a 3 jours",
                "Souvent gratuit selon etablissement",
                "Secretariat de l'etablissement ou service de scolarite",
                "Simple",
                930,
                new DateTime(2026, 5, 5),
                ["scolarite", "ecole", "certificat", "inscription"],
                [new(1, "Identifier l'etablissement", "S'adresser au secretariat competent."), new(2, "Presenter l'identite scolaire", "Indiquer matricule, classe ou niveau."), new(3, "Verifier les frais", "Regler uniquement si l'etablissement l'exige."), new(4, "Retirer le certificat", "Verifier annee scolaire et nom complet.")],
                [new("Carte ou numero d'etudiant", "Facilite la recherche du dossier."), new("Piece d'identite", "Pour demande directe."), new("Autorisation parentale", "Si demande par un tiers.", false)],
                [offices[3]]),
            CreateProcedure(
                "attestation-de-bourse",
                "Attestation de bourse d'etudes",
                "Demander une attestation confirmant l'attribution ou le statut d'une bourse d'etudes.",
                ProcedureCategory.Education,
                Category(ProcedureCategory.Education),
                "Etudiants beneficiaires ou candidats a une bourse",
                "Avoir un dossier de bourse enregistre ou une decision d'attribution.",
                "3 a 10 jours ouvrables",
                "Gratuit",
                "Service de scolarite, direction regionale ou organisme de bourse",
                "Accompagne",
                515,
                new DateTime(2026, 5, 3),
                ["bourse", "etudiant", "attestation", "education"],
                [new(1, "Verifier l'eligibilite", "Confirmer que le dossier existe dans le service."), new(2, "Rassembler les references", "Preparer numero d'etudiant ou decision de bourse."), new(3, "Deposer la demande", "Remettre les pieces au service concerne."), new(4, "Retirer l'attestation", "Verifier montant, periode et identite.")],
                [new("Carte d'etudiant", "Permet l'identification du dossier."), new("Decision ou reference de bourse", "Si disponible."), new("Piece d'identite", "Original ou copie.")],
                [offices[3]]),
            CreateProcedure(
                "certificat-fiscal",
                "Certificat de situation fiscale",
                "Obtenir un document indiquant la situation fiscale d'une personne ou d'une activite.",
                ProcedureCategory.Fiscalite,
                Category(ProcedureCategory.Fiscalite),
                "Contribuables, entrepreneurs, associations et mandataires",
                "Etre identifie aupres du service fiscal et presenter les informations de reference.",
                "2 a 10 jours ouvrables",
                "Selon tarif ou procedure fiscale",
                "Centre fiscal competent",
                "Accompagne",
                780,
                new DateTime(2026, 5, 1),
                ["fiscalite", "impot", "certificat", "contribuable"],
                [new(1, "Identifier le centre fiscal", "Verifier le service competent selon l'adresse ou l'activite."), new(2, "Preparer les references", "Rassembler NIF ou informations contribuable."), new(3, "Deposer la demande", "Faire enregistrer la demande au guichet."), new(4, "Suivre les observations", "Regulariser si le service demande un complement."), new(5, "Retirer le certificat", "Verifier la periode et les informations fiscales.")],
                [new("Piece d'identite", "Pour personne physique ou mandataire."), new("NIF ou reference fiscale", "Si disponible."), new("Mandat", "Si la demande est faite pour une autre personne.", false)],
                [offices[0]]),
            CreateProcedure(
                "declaration-naissance",
                "Declaration de naissance",
                "Declarer une naissance a l'etat civil afin d'inscrire l'enfant dans les registres officiels.",
                ProcedureCategory.EtatCivil,
                Category(ProcedureCategory.EtatCivil),
                "Parents, tuteurs ou declarants autorises",
                "La naissance doit etre declaree dans les delais ou suivre la procedure de regularisation.",
                "Le jour meme a 5 jours",
                "Selon tarif communal",
                "Bureau de l'etat civil de la commune de naissance",
                "Accompagne",
                1120,
                new DateTime(2026, 4, 30),
                ["naissance", "declaration", "enfant", "etat civil"],
                [new(1, "Recuperer l'avis de naissance", "Obtenir le document delivre par la formation sanitaire ou le declarant."), new(2, "Presenter les parents", "Fournir les informations d'identite des parents."), new(3, "Enregistrer la declaration", "L'agent inscrit l'enfant au registre."), new(4, "Verifier l'acte", "Controler noms, date, lieu et filiation.")],
                [new("Avis ou certificat de naissance", "Delivre par la formation sanitaire si disponible."), new("Pieces d'identite des parents", "Originaux ou copies."), new("Livret ou acte de mariage", "Si applicable.", false)],
                [offices[0]])
        };

        context.Procedures.AddRange(procedures);
        context.PublicUpdates.AddRange(
            new PublicUpdateEntity { Title = "Mise a jour CIN", Message = "Les centres pilotes acceptent un suivi par numero de recu.", Type = "Identite", PublishedAt = new DateTime(2026, 5, 12) },
            new PublicUpdateEntity { Title = "Horaires communaux", Message = "Certains guichets ferment plus tot pendant les inventaires mensuels.", Type = "Alerte", PublishedAt = new DateTime(2026, 5, 8) },
            new PublicUpdateEntity { Title = "Guide simplifie", Message = "Les fiches de demarches sont maintenant classees par niveau de difficulte.", Type = "Education", PublishedAt = new DateTime(2026, 5, 2) });

        await context.SaveChangesAsync();
    }

    private static ProcedureEntity CreateProcedure(
        string slug,
        string title,
        string summary,
        ProcedureCategory category,
        CategoryEntity categoryEntity,
        string audience,
        string eligibility,
        string processingTime,
        string cost,
        string depositLocation,
        string languageLevel,
        int views,
        DateTime updatedAt,
        IReadOnlyList<string> tags,
        IReadOnlyList<ProcedureStepEntity> steps,
        IReadOnlyList<RequiredDocumentEntity> documents,
        IReadOnlyList<PublicServiceOfficeEntity> offices)
    {
        var procedure = new ProcedureEntity
        {
            Slug = slug,
            Title = title,
            Summary = summary,
            Category = category,
            CategoryRef = categoryEntity,
            Audience = audience,
            Eligibility = eligibility,
            ProcessingTime = processingTime,
            Cost = cost,
            DepositLocation = depositLocation,
            LanguageLevel = languageLevel,
            LangCode = "fr",
            Status = "Publie",
            Views = views,
            UpdatedAt = updatedAt,
            Tags = tags.Select(tag => new ProcedureTagEntity { Value = tag }).ToList(),
            Steps = steps.Select(step => new ProcedureStepEntity { Order = step.Order, Title = step.Title, Description = step.Description }).ToList(),
            Documents = documents.Select(document => new RequiredDocumentEntity { Name = document.Name, Details = document.Details, IsMandatory = document.IsMandatory }).ToList(),
            Offices = offices.Select(office => new ProcedureOfficeEntity { Office = office }).ToList()
        };

        return procedure;
    }
}
