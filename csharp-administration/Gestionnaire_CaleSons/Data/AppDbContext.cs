using System;
using System.Collections.Generic;
using Gestionnaire_CaleSons.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Gestionnaire_CaleSons.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Animateur> Animateurs { get; set; }

    public virtual DbSet<Artiste> Artistes { get; set; }

    public virtual DbSet<Atelier> Ateliers { get; set; }

    public virtual DbSet<Avi> Avis { get; set; }

    public virtual DbSet<Commande> Commandes { get; set; }

    public virtual DbSet<Concert> Concerts { get; set; }

    public virtual DbSet<Conference> Conferences { get; set; }

    public virtual DbSet<Exposition> Expositions { get; set; }

    public virtual DbSet<Festival> Festivals { get; set; }

    public virtual DbSet<Intervenant> Intervenants { get; set; }

    public virtual DbSet<Lieu> Lieus { get; set; }

    public virtual DbSet<Manifestation> Manifestations { get; set; }

    public virtual DbSet<Niveau> Niveaus { get; set; }

    public virtual DbSet<Partenariat> Partenariats { get; set; }

    public virtual DbSet<Personne> Personnes { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<Sponsor> Sponsors { get; set; }

    public virtual DbSet<Sponsoriser> Sponsorisers { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<Statut> Statuts { get; set; }

    public virtual DbSet<Type_Lieu> Type_Lieus { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    public virtual DbSet<actualiter> actualiters { get; set; }

    public virtual DbSet<validation_entree> validation_entrees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=192.168.110.16;database=calesons;user=myosobot;password=4m#2df&WDfG5E!KO", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.44-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Animateur>(entity =>
        {
            entity.HasKey(e => e.Id_Personne).HasName("PRIMARY");

            entity
                .ToTable("Animateur")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id_Personne).ValueGeneratedNever();
            entity.Property(e => e.domaine).HasMaxLength(100);

            entity.HasOne(d => d.Id_PersonneNavigation).WithOne(p => p.Animateur)
                .HasForeignKey<Animateur>(d => d.Id_Personne)
                .HasConstraintName("fk_animateur_personne");
        });

        modelBuilder.Entity<Artiste>(entity =>
        {
            entity.HasKey(e => e.Id_Personne).HasName("PRIMARY");

            entity
                .ToTable("Artiste")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id_Personne).ValueGeneratedNever();
            entity.Property(e => e.domaine).HasMaxLength(100);
            entity.Property(e => e.url_facebook).HasMaxLength(255);
            entity.Property(e => e.url_site_web).HasMaxLength(255);

            entity.HasOne(d => d.Id_PersonneNavigation).WithOne(p => p.Artiste)
                .HasForeignKey<Artiste>(d => d.Id_Personne)
                .HasConstraintName("fk_artiste_personne");
        });

        modelBuilder.Entity<Atelier>(entity =>
        {
            entity.HasKey(e => e.Id_Manifestation).HasName("PRIMARY");

            entity
                .ToTable("Atelier")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id_Manifestation).ValueGeneratedNever();

            entity.HasOne(d => d.Id_ManifestationNavigation).WithOne(p => p.Atelier)
                .HasForeignKey<Atelier>(d => d.Id_Manifestation)
                .HasConstraintName("fk_atelier_manifestation");

            entity.HasMany(d => d.Id_Personnes).WithMany(p => p.Id_Manifestations)
                .UsingEntity<Dictionary<string, object>>(
                    "Animer",
                    r => r.HasOne<Animateur>().WithMany()
                        .HasForeignKey("Id_Personne")
                        .HasConstraintName("fk_animer_animateur"),
                    l => l.HasOne<Atelier>().WithMany()
                        .HasForeignKey("Id_Manifestation")
                        .HasConstraintName("fk_animer_atelier"),
                    j =>
                    {
                        j.HasKey("Id_Manifestation", "Id_Personne")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Animer")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Personne" }, "fk_animer_animateur");
                    });
        });

        modelBuilder.Entity<Avi>(entity =>
        {
            entity.HasKey(e => e.Id_Avis).HasName("PRIMARY");

            entity.UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Id_Festival, "fk_avis_festival");

            entity.HasIndex(e => e.Id_Manifestation, "fk_avis_manifestation");

            entity.HasIndex(e => e.statut_moderation, "fk_avis_statut");

            entity.HasIndex(e => e.Id_Utilisateur, "fk_avis_utilisateur");

            entity.Property(e => e.comm).HasColumnType("text");
            entity.Property(e => e.date_creation).HasColumnType("datetime");
            entity.Property(e => e.date_moderation).HasColumnType("datetime");
            entity.Property(e => e.motif_refus).HasColumnType("text");
            entity.Property(e => e.note).HasPrecision(3, 1);

            entity.HasOne(d => d.Id_FestivalNavigation).WithMany(p => p.Avis)
                .HasForeignKey(d => d.Id_Festival)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_avis_festival");

            entity.HasOne(d => d.Id_ManifestationNavigation).WithMany(p => p.Avis)
                .HasForeignKey(d => d.Id_Manifestation)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_avis_manifestation");

            entity.HasOne(d => d.Id_UtilisateurNavigation).WithMany(p => p.Avis)
                .HasForeignKey(d => d.Id_Utilisateur)
                .HasConstraintName("fk_avis_utilisateur");

            entity.HasOne(d => d.statut_moderationNavigation).WithMany(p => p.Avis)
                .HasForeignKey(d => d.statut_moderation)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_avis_statut");
        });

        modelBuilder.Entity<Commande>(entity =>
        {
            entity.HasKey(e => e.Id_Commande).HasName("PRIMARY");

            entity
                .ToTable("Commande")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Id_Utilisateur, "fk_commande_utilisateur");

            entity.Property(e => e.date_achat).HasColumnType("datetime");
            entity.Property(e => e.montant_total).HasPrecision(10, 2);

            entity.HasOne(d => d.Id_UtilisateurNavigation).WithMany(p => p.Commandes)
                .HasForeignKey(d => d.Id_Utilisateur)
                .HasConstraintName("fk_commande_utilisateur");

            entity.HasMany(d => d.Id_Reservations).WithMany(p => p.Id_Commandes)
                .UsingEntity<Dictionary<string, object>>(
                    "Commande_Reservation",
                    r => r.HasOne<Reservation>().WithMany()
                        .HasForeignKey("Id_Reservation")
                        .HasConstraintName("fk_cr_reservation"),
                    l => l.HasOne<Commande>().WithMany()
                        .HasForeignKey("Id_Commande")
                        .HasConstraintName("fk_cr_commande"),
                    j =>
                    {
                        j.HasKey("Id_Commande", "Id_Reservation")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Commande_Reservation")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Reservation" }, "fk_cr_reservation");
                    });
        });

        modelBuilder.Entity<Concert>(entity =>
        {
            entity.HasKey(e => e.Id_Manifestation).HasName("PRIMARY");

            entity
                .ToTable("Concert")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id_Manifestation).ValueGeneratedNever();
            entity.Property(e => e.duree).HasColumnType("time");

            entity.HasOne(d => d.Id_ManifestationNavigation).WithOne(p => p.Concert)
                .HasForeignKey<Concert>(d => d.Id_Manifestation)
                .HasConstraintName("fk_concert_manifestation");

            entity.HasMany(d => d.Id_Personnes).WithMany(p => p.Id_ManifestationsNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "Interpreter",
                    r => r.HasOne<Artiste>().WithMany()
                        .HasForeignKey("Id_Personne")
                        .HasConstraintName("fk_interpreter_artiste"),
                    l => l.HasOne<Concert>().WithMany()
                        .HasForeignKey("Id_Manifestation")
                        .HasConstraintName("fk_interpreter_concert"),
                    j =>
                    {
                        j.HasKey("Id_Manifestation", "Id_Personne")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Interpreter")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Personne" }, "fk_interpreter_artiste");
                    });
        });

        modelBuilder.Entity<Conference>(entity =>
        {
            entity.HasKey(e => e.Id_Manifestation).HasName("PRIMARY");

            entity
                .ToTable("Conference")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id_Manifestation).ValueGeneratedNever();
            entity.Property(e => e.problematique_debat).HasColumnType("text");

            entity.HasOne(d => d.Id_ManifestationNavigation).WithOne(p => p.Conference)
                .HasForeignKey<Conference>(d => d.Id_Manifestation)
                .HasConstraintName("fk_conference_manifestation");

            entity.HasMany(d => d.Id_Personnes).WithMany(p => p.Id_Manifestations)
                .UsingEntity<Dictionary<string, object>>(
                    "Intervenir",
                    r => r.HasOne<Intervenant>().WithMany()
                        .HasForeignKey("Id_Personne")
                        .HasConstraintName("fk_intervenir_intervenant"),
                    l => l.HasOne<Conference>().WithMany()
                        .HasForeignKey("Id_Manifestation")
                        .HasConstraintName("fk_intervenir_conference"),
                    j =>
                    {
                        j.HasKey("Id_Manifestation", "Id_Personne")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Intervenir")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Personne" }, "fk_intervenir_intervenant");
                    });
        });

        modelBuilder.Entity<Exposition>(entity =>
        {
            entity.HasKey(e => e.Id_Manifestation).HasName("PRIMARY");

            entity
                .ToTable("Exposition")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id_Manifestation).ValueGeneratedNever();
            entity.Property(e => e.theme_expo).HasMaxLength(255);
            entity.Property(e => e.type_expo).HasMaxLength(100);

            entity.HasOne(d => d.Id_ManifestationNavigation).WithOne(p => p.Exposition)
                .HasForeignKey<Exposition>(d => d.Id_Manifestation)
                .HasConstraintName("fk_exposition_manifestation");

            entity.HasMany(d => d.Id_Personnes).WithMany(p => p.Id_Manifestations)
                .UsingEntity<Dictionary<string, object>>(
                    "Exposer",
                    r => r.HasOne<Artiste>().WithMany()
                        .HasForeignKey("Id_Personne")
                        .HasConstraintName("fk_exposer_artiste"),
                    l => l.HasOne<Exposition>().WithMany()
                        .HasForeignKey("Id_Manifestation")
                        .HasConstraintName("fk_exposer_exposition"),
                    j =>
                    {
                        j.HasKey("Id_Manifestation", "Id_Personne")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Exposer")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Personne" }, "fk_exposer_artiste");
                    });
        });

        modelBuilder.Entity<Festival>(entity =>
        {
            entity.HasKey(e => e.Id_Festival).HasName("PRIMARY");

            entity
                .ToTable("Festival")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.adresse).HasMaxLength(255);
            entity.Property(e => e.annee).HasColumnType("year");
            entity.Property(e => e.prix).HasPrecision(10, 2);
            entity.Property(e => e.theme).HasMaxLength(255);
            entity.Property(e => e.url_logo).HasMaxLength(255);

            entity.HasMany(d => d.Id_Manifestations).WithMany(p => p.Id_Festivals)
                .UsingEntity<Dictionary<string, object>>(
                    "Appartenir",
                    r => r.HasOne<Manifestation>().WithMany()
                        .HasForeignKey("Id_Manifestation")
                        .HasConstraintName("fk_appartenir_manifestation"),
                    l => l.HasOne<Festival>().WithMany()
                        .HasForeignKey("Id_Festival")
                        .HasConstraintName("fk_appartenir_festival"),
                    j =>
                    {
                        j.HasKey("Id_Festival", "Id_Manifestation")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Appartenir")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Manifestation" }, "fk_appartenir_manifestation");
                    });

            entity.HasMany(d => d.Id_Staffs).WithMany(p => p.Id_Festivals)
                .UsingEntity<Dictionary<string, object>>(
                    "Creer",
                    r => r.HasOne<Staff>().WithMany()
                        .HasForeignKey("Id_Staff")
                        .HasConstraintName("fk_creer_staff"),
                    l => l.HasOne<Festival>().WithMany()
                        .HasForeignKey("Id_Festival")
                        .HasConstraintName("fk_creer_festival"),
                    j =>
                    {
                        j.HasKey("Id_Festival", "Id_Staff")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Creer")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Staff" }, "fk_creer_staff");
                    });
        });

        modelBuilder.Entity<Intervenant>(entity =>
        {
            entity.HasKey(e => e.Id_Personne).HasName("PRIMARY");

            entity
                .ToTable("Intervenant")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id_Personne).ValueGeneratedNever();
            entity.Property(e => e.organisme).HasMaxLength(255);
            entity.Property(e => e.specialite).HasMaxLength(100);

            entity.HasOne(d => d.Id_PersonneNavigation).WithOne(p => p.Intervenant)
                .HasForeignKey<Intervenant>(d => d.Id_Personne)
                .HasConstraintName("fk_intervenant_personne");
        });

        modelBuilder.Entity<Lieu>(entity =>
        {
            entity.HasKey(e => e.Id_Lieu).HasName("PRIMARY");

            entity
                .ToTable("Lieu")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.type_lieu, "fk_lieu_type");

            entity.Property(e => e.adresse).HasMaxLength(255);
            entity.Property(e => e.equipements).HasColumnType("text");
            entity.Property(e => e.nom_lieu).HasMaxLength(255);

            entity.HasOne(d => d.type_lieuNavigation).WithMany(p => p.Lieus)
                .HasForeignKey(d => d.type_lieu)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_lieu_type");
        });

        modelBuilder.Entity<Manifestation>(entity =>
        {
            entity.HasKey(e => e.Id_Manifestation).HasName("PRIMARY");

            entity
                .ToTable("Manifestation")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Id_Session, "fk_manifestation_session");

            entity.Property(e => e.est_payante).HasDefaultValueSql("'0'");
            entity.Property(e => e.prix).HasPrecision(10, 2);
            entity.Property(e => e.public_vise).HasMaxLength(100);
            entity.Property(e => e.resume).HasColumnType("text");
            entity.Property(e => e.titre).HasMaxLength(255);
            entity.Property(e => e.url_affiche).HasMaxLength(255);

            entity.HasOne(d => d.Id_SessionNavigation).WithMany(p => p.Manifestations)
                .HasForeignKey(d => d.Id_Session)
                .HasConstraintName("fk_manifestation_session");
        });

        modelBuilder.Entity<Niveau>(entity =>
        {
            entity.HasKey(e => e.Id_Niveau).HasName("PRIMARY");

            entity
                .ToTable("Niveau")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.libelle_niveau).HasMaxLength(100);
        });

        modelBuilder.Entity<Partenariat>(entity =>
        {
            entity.HasKey(e => e.Id_Partenariat).HasName("PRIMARY");

            entity
                .ToTable("Partenariat")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Id_Festival, "fk_partenariat_festival");

            entity.HasIndex(e => e.Id_Niveau, "fk_partenariat_niveau");

            entity.HasIndex(e => e.Id_Reservation, "fk_partenariat_reservation");

            entity.HasIndex(e => e.Id_Sponsor, "fk_partenariat_sponsor");

            entity.Property(e => e.date_signature).HasColumnType("datetime");
            entity.Property(e => e.montant_contribution).HasPrecision(10, 2);

            entity.HasOne(d => d.Id_FestivalNavigation).WithMany(p => p.Partenariats)
                .HasForeignKey(d => d.Id_Festival)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_partenariat_festival");

            entity.HasOne(d => d.Id_NiveauNavigation).WithMany(p => p.Partenariats)
                .HasForeignKey(d => d.Id_Niveau)
                .HasConstraintName("fk_partenariat_niveau");

            entity.HasOne(d => d.Id_ReservationNavigation).WithMany(p => p.Partenariats)
                .HasForeignKey(d => d.Id_Reservation)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_partenariat_reservation");

            entity.HasOne(d => d.Id_SponsorNavigation).WithMany(p => p.Partenariats)
                .HasForeignKey(d => d.Id_Sponsor)
                .HasConstraintName("fk_partenariat_sponsor");
        });

        modelBuilder.Entity<Personne>(entity =>
        {
            entity.HasKey(e => e.Id_Personne).HasName("PRIMARY");

            entity
                .ToTable("Personne")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.email).HasMaxLength(255);
            entity.Property(e => e.nom).HasMaxLength(100);
            entity.Property(e => e.prenom).HasMaxLength(100);
            entity.Property(e => e.telephone).HasMaxLength(20);
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id_Reservation).HasName("PRIMARY");

            entity
                .ToTable("Reservation")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.id_festival, "fk_reservation_festival");

            entity.HasIndex(e => e.Id_Manifestation, "fk_reservation_manifestation");

            entity.HasIndex(e => e.Id_Statut, "fk_reservation_statut");

            entity.HasIndex(e => e.Id_Utilisateur, "fk_reservation_utilisateur");

            entity.Property(e => e.date_reservation).HasColumnType("datetime");
            entity.Property(e => e.date_utilisation).HasColumnType("datetime");
            entity.Property(e => e.mode_obtention).HasMaxLength(50);
            entity.Property(e => e.prix_payer).HasPrecision(10, 2);
            entity.Property(e => e.qr_code).HasMaxLength(255);
            entity.Property(e => e.stripe_payment_id).HasMaxLength(255);

            entity.HasOne(d => d.Id_ManifestationNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.Id_Manifestation)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reservation_manifestation");

            entity.HasOne(d => d.Id_StatutNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.Id_Statut)
                .HasConstraintName("fk_reservation_statut");

            entity.HasOne(d => d.Id_UtilisateurNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.Id_Utilisateur)
                .HasConstraintName("fk_reservation_utilisateur");

            entity.HasOne(d => d.id_festivalNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.id_festival)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reservation_festival");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.idRole).HasName("PRIMARY");

            entity.ToTable("Role");

            entity.Property(e => e.libelleRole).HasMaxLength(255);
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id_Session).HasName("PRIMARY");

            entity
                .ToTable("Session")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Id_Lieu, "fk_session_lieu");

            entity.Property(e => e.heure_debut).HasColumnType("time");
            entity.Property(e => e.heure_fin).HasColumnType("time");

            entity.HasOne(d => d.Id_LieuNavigation).WithMany(p => p.Sessions)
                .HasForeignKey(d => d.Id_Lieu)
                .HasConstraintName("fk_session_lieu");
        });

        modelBuilder.Entity<Sponsor>(entity =>
        {
            entity.HasKey(e => e.Id_Sponsor).HasName("PRIMARY");

            entity
                .ToTable("Sponsor")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.contact_email).HasMaxLength(255);
            entity.Property(e => e.contact_nom).HasMaxLength(100);
            entity.Property(e => e.contact_tel).HasMaxLength(20);
            entity.Property(e => e.desc_).HasColumnType("text");
            entity.Property(e => e.nom_entreprise).HasMaxLength(255);
            entity.Property(e => e.secteur_act).HasMaxLength(100);
            entity.Property(e => e.url_logo).HasMaxLength(255);
            entity.Property(e => e.url_site).HasMaxLength(255);
        });

        modelBuilder.Entity<Sponsoriser>(entity =>
        {
            entity.HasKey(e => new { e.Id_Festival, e.Id_Sponsor, e.code_sponsor })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity
                .ToTable("Sponsoriser")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Id_Sponsor, "fk_sponsoriser_sponsor");

            entity.Property(e => e.code_sponsor).HasMaxLength(50);
            entity.Property(e => e.date_utilisation).HasColumnType("datetime");

            entity.HasOne(d => d.Id_FestivalNavigation).WithMany(p => p.Sponsorisers)
                .HasForeignKey(d => d.Id_Festival)
                .HasConstraintName("fk_sponsoriser_festival");

            entity.HasOne(d => d.Id_SponsorNavigation).WithMany(p => p.Sponsorisers)
                .HasForeignKey(d => d.Id_Sponsor)
                .HasConstraintName("fk_sponsoriser_sponsor");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id_Staff).HasName("PRIMARY");

            entity.UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.role, "role");

            entity.Property(e => e.email).HasMaxLength(255);
            entity.Property(e => e.mdp).HasMaxLength(255);
            entity.Property(e => e.nom).HasMaxLength(100);
            entity.Property(e => e.prenom).HasMaxLength(100);
            entity.Property(e => e.telephone).HasMaxLength(20);

            entity.HasOne(d => d.roleNavigation).WithMany(p => p.Staff)
                .HasForeignKey(d => d.role)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Staff_ibfk_1");
        });

        modelBuilder.Entity<Statut>(entity =>
        {
            entity.HasKey(e => e.Id_Statut).HasName("PRIMARY");

            entity
                .ToTable("Statut")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.etat).HasMaxLength(50);
        });

        modelBuilder.Entity<Type_Lieu>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity
                .ToTable("Type_Lieu")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.libelle).HasMaxLength(100);
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.Id_Utilisateur).HasName("PRIMARY");

            entity
                .ToTable("Utilisateur")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.email, "email").IsUnique();

            entity.Property(e => e.mdp).HasMaxLength(255);
            entity.Property(e => e.nom).HasMaxLength(100);
            entity.Property(e => e.prenom).HasMaxLength(100);
            entity.Property(e => e.remember_token).HasMaxLength(100);
            entity.Property(e => e.telephone).HasMaxLength(20);

            entity.HasMany(d => d.Id_Commandes).WithMany(p => p.Id_Utilisateurs)
                .UsingEntity<Dictionary<string, object>>(
                    "Effectuer",
                    r => r.HasOne<Commande>().WithMany()
                        .HasForeignKey("Id_Commande")
                        .HasConstraintName("fk_effectuer_commande"),
                    l => l.HasOne<Utilisateur>().WithMany()
                        .HasForeignKey("Id_Utilisateur")
                        .HasConstraintName("fk_effectuer_utilisateur"),
                    j =>
                    {
                        j.HasKey("Id_Utilisateur", "Id_Commande")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j
                            .ToTable("Effectuer")
                            .UseCollation("utf8mb4_unicode_ci");
                        j.HasIndex(new[] { "Id_Commande" }, "fk_effectuer_commande");
                    });
        });

        modelBuilder.Entity<actualiter>(entity =>
        {
            entity.HasKey(e => e.id_actu).HasName("PRIMARY");

            entity.ToTable("actualiter");

            entity.HasIndex(e => e.id_staff, "actu_clé_staff");

            entity.Property(e => e.created_at).HasColumnType("datetime");
            entity.Property(e => e.message).HasMaxLength(300);
            entity.Property(e => e.titre).HasMaxLength(200);

            entity.HasOne(d => d.id_staffNavigation).WithMany(p => p.actualiters)
                .HasForeignKey(d => d.id_staff)
                .HasConstraintName("actu_clé_staff");
        });

        modelBuilder.Entity<validation_entree>(entity =>
        {
            entity.HasKey(e => e.Id_Reservation).HasName("PRIMARY");

            entity
                .ToTable("validation_entree")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Id_Staff, "fk_validation_staff");

            entity.Property(e => e.Id_Reservation).ValueGeneratedNever();
            entity.Property(e => e.heure_validation).HasColumnType("datetime");

            entity.HasOne(d => d.Id_ReservationNavigation).WithOne(p => p.validation_entree)
                .HasForeignKey<validation_entree>(d => d.Id_Reservation)
                .HasConstraintName("fk_validation_reservation");

            entity.HasOne(d => d.Id_StaffNavigation).WithMany(p => p.validation_entrees)
                .HasForeignKey(d => d.Id_Staff)
                .HasConstraintName("fk_validation_staff");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
