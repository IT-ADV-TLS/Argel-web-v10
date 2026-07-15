using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebArgel_v9.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<A> As { get; set; }

    public virtual DbSet<ARGEL_Cible> ARGEL_Cibles { get; set; }

    public virtual DbSet<ARGEL_Refu> ARGEL_Refus { get; set; }

    public virtual DbSet<Argel> Argels { get; set; }

    public virtual DbSet<ArgelP_Produit> ArgelP_Produits { get; set; }

    public virtual DbSet<Argel_Centre> Argel_Centres { get; set; }

    public virtual DbSet<Argel_Commande> Argel_Commandes { get; set; }

    public virtual DbSet<Argel_Commandes_N> Argel_Commandes_Ns { get; set; }

    public virtual DbSet<Argel_N> Argel_Ns { get; set; }

    public virtual DbSet<Argel_Periode> Argel_Periodes { get; set; }

    public virtual DbSet<Argel_Produit> Argel_Produits { get; set; }

    public virtual DbSet<Argel_Produits_Auto> Argel_Produits_Autos { get; set; }

    public virtual DbSet<Argel_Produits_archive> Argel_Produits_archives { get; set; }

    public virtual DbSet<Argel_Rupture> Argel_Ruptures { get; set; }

    public virtual DbSet<Argel_Tournee> Argel_Tournees { get; set; }

    public virtual DbSet<Argel_Tournees3> Argel_Tournees3s { get; set; }

    public virtual DbSet<Argel_Tournees_back051120> Argel_Tournees_back051120s { get; set; }

    public virtual DbSet<Argel_catalogue> Argel_catalogues { get; set; }

    public virtual DbSet<Argel_cible_exp> Argel_cible_exps { get; set; }

    public virtual DbSet<Argel_cible_exp_id> Argel_cible_exp_ids { get; set; }

    public virtual DbSet<Argel_cible_exp_non_cde_id> Argel_cible_exp_non_cde_ids { get; set; }

    public virtual DbSet<Argel_suivi_Prod_Tournee> Argel_suivi_Prod_Tournees { get; set; }

    public virtual DbSet<Argel_tournees2> Argel_tournees2s { get; set; }

    public virtual DbSet<Argels_Commande> Argels_Commandes { get; set; }

    public virtual DbSet<BC_liste_produit> BC_liste_produits { get; set; }

    public virtual DbSet<Commande_CLIENTP> Commande_CLIENTPs { get; set; }

    public virtual DbSet<DMT_DMC_> DMT_DMC_s { get; set; }

    public virtual DbSet<GK_correspondance> GK_correspondances { get; set; }

    public virtual DbSet<HorsContraintes_CLIENTP> HorsContraintes_CLIENTPs { get; set; }

    public virtual DbSet<Log_Com_Tum> Log_Com_TAs { get; set; }

    public virtual DbSet<Pas_commande_clientP> Pas_commande_clientPs { get; set; }

    public virtual DbSet<Produits_masque> Produits_masques { get; set; }

    public virtual DbSet<Produits_masqué> Produits_masqués { get; set; }

    public virtual DbSet<Quint_KPI_1> Quint_KPI_1s { get; set; }

    public virtual DbSet<Quint_KPI_2> Quint_KPI_2s { get; set; }

    public virtual DbSet<Quintesens_Objectif> Quintesens_Objectifs { get; set; }

    public virtual DbSet<Recording_details_list> Recording_details_lists { get; set; }

    public virtual DbSet<SOGETREL_KPI_RT> SOGETREL_KPI_RTs { get; set; }

    public virtual DbSet<SOGETREL_N> SOGETREL_Ns { get; set; }

    public virtual DbSet<View_1> View_1s { get; set; }

    public virtual DbSet<View_pbicentre> View_pbicentres { get; set; }

    public virtual DbSet<agence_quintesen> agence_quintesens { get; set; }

    public virtual DbSet<canal_objections_offre> canal_objections_offres { get; set; }

    public virtual DbSet<commande> commandes { get; set; }

    public virtual DbSet<commande_date_contact> commande_date_contacts { get; set; }

    public virtual DbSet<confirmation_dmt_dmc_> confirmation_dmt_dmc_s { get; set; }

    public virtual DbSet<cp_altitude_QUALIF> cp_altitude_QUALIFs { get; set; }

    public virtual DbSet<historique_pauses_agent> historique_pauses_agents { get; set; }

    public virtual DbSet<int_agent> int_agents { get; set; }

    public virtual DbSet<int_quint> int_quints { get; set; }

    public virtual DbSet<int_quint2> int_quint2s { get; set; }

    public virtual DbSet<int_quint3> int_quint3s { get; set; }

    public virtual DbSet<login_argel> login_argels { get; set; }

    public virtual DbSet<refu> refus { get; set; }

    public virtual DbSet<refus_date_contact> refus_date_contacts { get; set; }

    public virtual DbSet<scr1> scr1s { get; set; }

    public virtual DbSet<stat_agent> stat_agents { get; set; }

    public virtual DbSet<stat_agent_cp> stat_agent_cps { get; set; }

    public virtual DbSet<stat_agent_v1_> stat_agent_v1_s { get; set; }

    public virtual DbSet<tab1> tab1s { get; set; }

    public virtual DbSet<tab2> tab2s { get; set; }

    public virtual DbSet<tournee> tournees { get; set; }

    public virtual DbSet<tournee_argel_2> tournee_argel_2s { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<A>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A");

            entity.Property(e => e.Centre).HasMaxLength(255);
            entity.Property(e => e.Contraintes).HasMaxLength(255);
            entity.Property(e => e.Date_Butoir)
                .HasColumnType("datetime")
                .HasColumnName("Date Butoir");
            entity.Property(e => e.Date_Livraison)
                .HasColumnType("datetime")
                .HasColumnName("Date Livraison");
            entity.Property(e => e.Date_Livraison1)
                .HasColumnType("datetime")
                .HasColumnName("Date Livraison1");
            entity.Property(e => e.Lib_Livreur).HasMaxLength(255);
            entity.Property(e => e.Lib_secteur).HasMaxLength(255);
            entity.Property(e => e.Lib_tournee).HasMaxLength(255);
            entity.Property(e => e.Lieu_de_livraison)
                .HasMaxLength(255)
                .HasColumnName("Lieu de livraison");
            entity.Property(e => e.Lieux_à_Prospecter)
                .HasMaxLength(255)
                .HasColumnName("Lieux à Prospecter");
            entity.Property(e => e.Livreur).HasMaxLength(255);
            entity.Property(e => e.Secteur).HasMaxLength(255);
            entity.Property(e => e.Tournee).HasMaxLength(255);
        });

        modelBuilder.Entity<ARGEL_Cible>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ARGEL_Cible");

            entity.Property(e => e.Adresse).HasMaxLength(255);
            entity.Property(e => e.CODE_CLIENT_ARGEL)
                .HasMaxLength(30)
                .HasColumnName("CODE CLIENT ARGEL");
            entity.Property(e => e.Prenom).HasMaxLength(255);
            entity.Property(e => e.TELEPHONE).HasMaxLength(255);
            entity.Property(e => e.Ville).HasMaxLength(255);
            entity.Property(e => e.centre).HasMaxLength(255);
            entity.Property(e => e.civilite).HasMaxLength(255);
            entity.Property(e => e.cp).HasMaxLength(255);
            entity.Property(e => e.date_appel).HasMaxLength(50);
            entity.Property(e => e.easycode).ValueGeneratedOnAdd();
            entity.Property(e => e.nom).HasMaxLength(255);
            entity.Property(e => e.secteur).HasMaxLength(50);
            entity.Property(e => e.tournee).HasMaxLength(50);
        });

        modelBuilder.Entity<ARGEL_Refu>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Date_Livraison_Initiale)
                .HasColumnType("datetime")
                .HasColumnName("Date Livraison Initiale");
            entity.Property(e => e.Date_refus)
                .HasColumnType("datetime")
                .HasColumnName("Date refus");
            entity.Property(e => e.Motif_du_refus)
                .HasMaxLength(255)
                .HasColumnName("Motif du refus");
            entity.Property(e => e.N_TéléphoneClient)
                .HasMaxLength(255)
                .HasColumnName("N°TéléphoneClient");
            entity.Property(e => e.N__Client).HasColumnName("N° Client");
            entity.Property(e => e.Nom_Client)
                .HasMaxLength(255)
                .HasColumnName("Nom Client");
            entity.Property(e => e.agent_)
                .HasMaxLength(255)
                .HasColumnName("agent ");
        });

        modelBuilder.Entity<Argel>(entity =>
        {
            entity.ToTable("Argel");
            entity.HasKey(e => e.easycode);
            entity.Property(e => e.Adresse)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Agent)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Civilite)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire_BL)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire_qual)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Cuisine)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Date_Cde).HasColumnType("datetime");
            entity.Property(e => e.Date_appel).HasColumnType("datetime");
            entity.Property(e => e.Debut_Liv)
                .HasMaxLength(5)
                .IsFixedLength();
            entity.Property(e => e.Detail_Adr)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Etat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Fichier).HasMaxLength(20);
            entity.Property(e => e.Fin_Liv)
                .HasMaxLength(5)
                .IsFixedLength();
            entity.Property(e => e.MT_Cde).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Motif)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PCode)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Prenom)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Reglement)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Secteur)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tournee)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Validation_H_Liv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ville)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.code_cliargel).HasMaxLength(20);
            entity.Property(e => e.contrainte_H)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ArgelP_Produit>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Debut).HasColumnType("datetime");
            entity.Property(e => e.Fin).HasColumnType("datetime");
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Prix).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ref)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.categorie)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Argel_Centre>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Centre).HasMaxLength(50);
            entity.Property(e => e.Plateforme).HasMaxLength(50);
        });

        modelBuilder.Entity<Argel_Commande>(entity =>
        {
            entity.HasKey(e => new { e.Easycode, e.Ref });

            entity.Property(e => e.DateCde).HasColumnType("datetime");
            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.Liveur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PrixU).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argel_Commandes_N>(entity =>
        {
            entity.HasKey(e => new { e.Ref, e.DateCde, e.ContactID });

            entity.ToTable("Argel_Commandes_N");

            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DateCde).HasColumnType("datetime");
            entity.Property(e => e.ContactID).HasMaxLength(50);
            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.Liveur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PrixU).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argel_N>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Argel_N");

            entity.Property(e => e.Adresse)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Agent)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Civilite)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire_BL)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire_qual)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ContactID).HasMaxLength(50);
            entity.Property(e => e.Cuisine)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Date_Cde).HasColumnType("datetime");
            entity.Property(e => e.Date_appel).HasColumnType("datetime");
            entity.Property(e => e.Debut_Liv)
                .HasMaxLength(5)
                .IsFixedLength();
            entity.Property(e => e.Detail_Adr)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Etat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Fichier).HasMaxLength(20);
            entity.Property(e => e.Fin_Liv)
                .HasMaxLength(5)
                .IsFixedLength();
            entity.Property(e => e.MT_Cde).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Motif)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PCode)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Prenom)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Reglement)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Secteur)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tournee)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Validation_H_Liv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ville)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.code_cliargel).HasMaxLength(20);
            entity.Property(e => e.contrainte_H)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argel_Periode>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Argel_Periode");

            entity.Property(e => e.Code_periode).HasMaxLength(5);
            entity.Property(e => e.Debut).HasColumnType("datetime");
            entity.Property(e => e.Fin).HasColumnType("datetime");
        });

        modelBuilder.Entity<Argel_Produit>(entity =>
        {
            entity.HasKey(e => new { e.Ref, e.Code_Periode, e.Annee }).HasName("PK__Argel_Pr__3E5E92C1DF048BA7");

            entity.Property(e => e.Ref)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Code_Periode).HasMaxLength(5);
            entity.Property(e => e.Debut).HasColumnType("datetime");
            entity.Property(e => e.Fin).HasColumnType("datetime");
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Prix).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.categorie)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Argel_Produits_Auto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Argel_Produits_Auto");

            entity.Property(e => e.Debut).HasColumnType("datetime");
            entity.Property(e => e.Fin).HasColumnType("datetime");
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Prix)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ref)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.categorie)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Argel_Produits_archive>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Argel_Produits_archive");

            entity.Property(e => e.Debut).HasColumnType("datetime");
            entity.Property(e => e.Fin).HasColumnType("datetime");
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Prix).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ref)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.categorie)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Argel_Rupture>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Argel_Rupture");

            entity.Property(e => e.Active)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Centre).HasMaxLength(50);
            entity.Property(e => e.Date_Reprise).HasColumnType("datetime");
            entity.Property(e => e.Debut_Rup).HasColumnType("datetime");
            entity.Property(e => e.Ref)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Type_Rupture).HasMaxLength(50);
        });

        modelBuilder.Entity<Argel_Tournee>(entity =>
        {
            entity.HasKey(e => new
            {
                e.DateLivraison,
                e.Secteur,
                e.Tournee,
                e.DateButoir
            });

            entity.HasIndex(e => new { e.DateLivraison, e.Secteur, e.Tournee, e.DateButoir }, "NonClusteredIndex-20210315-095903").IsUnique();

            entity.Property(e => e.Centre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Contraintes)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DateButoir).HasColumnType("datetime");
            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.Lib_Livreur)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Lib_secteur)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Lib_tournee)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Lieu_Livraison)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.LieuxProspection)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Livreur)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Prochaine_Livr).HasColumnType("datetime");
            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.x)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argel_Tournees3>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Argel_Tournees3");

            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.contraintes)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.livreur)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.plateforme).HasMaxLength(50);
            entity.Property(e => e.secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argel_Tournees_back051120>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Argel_Tournees_back051120");

            entity.Property(e => e.Centre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Contraintes)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DateButoir).HasColumnType("datetime");
            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.Lib_Livreur)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Lib_secteur)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Lib_tournee)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Lieu_Livraison)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.LieuxProspection)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Livreur)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argel_catalogue>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Argel_catalogue");

            entity.Property(e => e.debut).HasColumnType("datetime");
            entity.Property(e => e.fin).HasColumnType("datetime");
        });

        modelBuilder.Entity<Argel_cible_exp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Argel_cible_exp");

            entity.Property(e => e.Adresse).HasMaxLength(255);
            entity.Property(e => e.Prenom).HasMaxLength(255);
            entity.Property(e => e.TELEPHONE).HasMaxLength(255);
            entity.Property(e => e.Ville).HasMaxLength(255);
            entity.Property(e => e.centre).HasMaxLength(255);
            entity.Property(e => e.civilite).HasMaxLength(255);
            entity.Property(e => e.cp).HasMaxLength(255);
            entity.Property(e => e.date_appel).HasMaxLength(50);
            entity.Property(e => e.nom).HasMaxLength(255);
            entity.Property(e => e.secteur).HasMaxLength(50);
            entity.Property(e => e.tournee).HasMaxLength(50);
        });

        modelBuilder.Entity<Argel_cible_exp_id>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Argel_cible_exp_id");

            entity.Property(e => e.Adresse).HasMaxLength(255);
            entity.Property(e => e.CODE_CLIENT_ARGEL)
                .HasMaxLength(30)
                .HasColumnName("CODE CLIENT ARGEL");
            entity.Property(e => e.Prenom).HasMaxLength(255);
            entity.Property(e => e.TELEPHONE).HasMaxLength(255);
            entity.Property(e => e.Ville).HasMaxLength(255);
            entity.Property(e => e.centre).HasMaxLength(255);
            entity.Property(e => e.civilite).HasMaxLength(255);
            entity.Property(e => e.cp).HasMaxLength(255);
            entity.Property(e => e.date_appel).HasMaxLength(50);
            entity.Property(e => e.nom).HasMaxLength(255);
            entity.Property(e => e.secteur).HasMaxLength(50);
            entity.Property(e => e.tournee).HasMaxLength(50);
        });

        modelBuilder.Entity<Argel_cible_exp_non_cde_id>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Argel_cible_exp_non_cde_id");

            entity.Property(e => e.Adresse).HasMaxLength(255);
            entity.Property(e => e.CODE_CLIENT_ARGEL)
                .HasMaxLength(30)
                .HasColumnName("CODE CLIENT ARGEL");
            entity.Property(e => e.Prenom).HasMaxLength(255);
            entity.Property(e => e.TELEPHONE).HasMaxLength(255);
            entity.Property(e => e.Ville).HasMaxLength(255);
            entity.Property(e => e.centre).HasMaxLength(255);
            entity.Property(e => e.civilite).HasMaxLength(255);
            entity.Property(e => e.cp).HasMaxLength(255);
            entity.Property(e => e.date_appel).HasMaxLength(50);
            entity.Property(e => e.nom).HasMaxLength(255);
            entity.Property(e => e.secteur).HasMaxLength(50);
            entity.Property(e => e.tournee).HasMaxLength(50);
        });

        modelBuilder.Entity<Argel_suivi_Prod_Tournee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Argel_suivi_Prod_Tournees");

            entity.Property(e => e.Centre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Contraintes)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DateButoir).HasColumnType("datetime");
            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.Lieu_Livraison)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Livreur)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.x)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argel_tournees2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Argel_tournees2");

            entity.Property(e => e.Centre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Contraintes)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DateButoir).HasColumnType("datetime");
            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.Lib_Livreur)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Lib_secteur)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Lib_tournee)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Lieu_Livraison)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.LieuxProspection)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Livreur)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.plateforme).HasMaxLength(50);
            entity.Property(e => e.x)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Argels_Commande>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Argels_Commandes");

            entity.Property(e => e.Adresse)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Agent)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Centre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Civilite)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire_BL)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Contraintes)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DateCde).HasColumnType("datetime");
            entity.Property(e => e.DateLivraison).HasColumnType("datetime");
            entity.Property(e => e.Debut_Liv)
                .HasMaxLength(5)
                .IsFixedLength();
            entity.Property(e => e.Detail_Adr)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Etat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Fichier).HasMaxLength(20);
            entity.Property(e => e.Fin_Liv)
                .HasMaxLength(5)
                .IsFixedLength();
            entity.Property(e => e.Lib_Livreur)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Lib_secteur)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Lib_tournee)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Lieu_Livraison)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Livreur)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.MT_Cde).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PCode)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Prenom)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PrixU).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Reglement)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TA)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tournee)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ville)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.code_cliargel).HasMaxLength(20);
            entity.Property(e => e.date_butoir).HasColumnType("datetime");
        });

        modelBuilder.Entity<BC_liste_produit>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BC_liste_produits");

            entity.Property(e => e.Date_Commande)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Date_Livraison)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Easycode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.PrixU).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Commande_CLIENTP>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Commande_CLIENTP");

            entity.Property(e => e.Date_appel).HasColumnType("datetime");
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DMT_DMC_>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DMT_DMC_");

            entity.Property(e => e.DMC).HasColumnType("datetime");
            entity.Property(e => e.DMT).HasColumnType("datetime");
            entity.Property(e => e.Qualif).HasMaxLength(50);
            entity.Property(e => e.agent).HasMaxLength(50);
            entity.Property(e => e.campaign).HasMaxLength(50);
            entity.Property(e => e.contact).HasMaxLength(20);
            entity.Property(e => e.end_session_script).HasColumnType("datetime");
            entity.Property(e => e.id_sog).HasMaxLength(15);
            entity.Property(e => e.phone).HasMaxLength(15);
            entity.Property(e => e.start_session_script).HasColumnType("datetime");
            entity.Property(e => e.type).HasMaxLength(25);
            entity.Property(e => e.uid).HasMaxLength(20);
        });

        modelBuilder.Entity<GK_correspondance>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GK_correspondance");

            entity.Property(e => e.id_fichier).HasMaxLength(50);
            entity.Property(e => e.q_spec).HasMaxLength(200);
            entity.Property(e => e.q_std)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<HorsContraintes_CLIENTP>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HorsContraintes_CLIENTP");

            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Log_Com_Tum>(entity =>
        {
            entity.HasKey(e => new { e.Jour, e.TA, e.Team }).HasName("PK_Log_Com_TA2");

            entity.ToTable("Log_Com_TA");

            entity.Property(e => e.Jour).HasColumnType("datetime");
            entity.Property(e => e.TA)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Team)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Log_time).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Open_time).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Tp_com).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Tp_com_up).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.notready_time_W).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.notready_time_notW).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ready_time).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.tp_com_arg).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.tp_com_argsup).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Pas_commande_clientP>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Pas_commande_clientP");

            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Produits_masque>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Produits_masques");

            entity.Property(e => e.Date_Commande)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Date_Livraison)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.PrixU).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Produits_masqué>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Produits_masqués");

            entity.Property(e => e.Date_Commande)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Date_Livraison)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Libelle)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.PrixU).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Quint_KPI_1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Quint_KPI_1");

            entity.Property(e => e.Annee).HasColumnType("numeric(4, 0)");
            entity.Property(e => e.Mois).HasColumnType("numeric(2, 0)");
            entity.Property(e => e.__AV).HasColumnName("% AV");
        });

        modelBuilder.Entity<Quint_KPI_2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Quint_KPI_2");

            entity.Property(e => e.__Ratio_du_jour).HasColumnName("%_Ratio_du_jour");
            entity.Property(e => e.__Ratio_du_mois).HasColumnName("%_Ratio_du_mois");
            entity.Property(e => e.name_a).HasMaxLength(50);
        });

        modelBuilder.Entity<Quintesens_Objectif>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Quintesens_Objectif");

            entity.Property(e => e.Annee).HasColumnType("numeric(4, 0)");
            entity.Property(e => e.Mois).HasColumnType("numeric(2, 0)");
        });

        modelBuilder.Entity<Recording_details_list>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Recording_details_list");

            entity.HasIndex(e => e.id_sog, "ClusteredIndex-20211208-094917").IsClustered();

            entity.HasIndex(e => e.usr_name, "NonClusteredIndex-20211208-095159");

            entity.HasIndex(e => e.datex, "NonClusteredIndex-20211208-095439");

            entity.HasIndex(e => e.shortname, "NonClusteredIndex-20211208-095501");

            entity.Property(e => e.date_decalage).HasColumnType("datetime");
            entity.Property(e => e.date_intervention).HasColumnType("datetime");
            entity.Property(e => e.file_size)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.from_address)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.fyt)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.id_sog)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.mobile_phone_value)
                .HasMaxLength(33)
                .IsUnicode(false);
            entity.Property(e => e.rec_time)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.recording_key)
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.rep)
                .HasMaxLength(122)
                .IsUnicode(false);
            entity.Property(e => e.shortname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.start_time).HasColumnType("datetime");
            entity.Property(e => e.statut_metier)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.time_stamp)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.to_address)
                .HasMaxLength(4000)
                .IsUnicode(false);
            entity.Property(e => e.usr_name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<SOGETREL_KPI_RT>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SOGETREL_KPI_RT");

            entity.Property(e => e.cp)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SOGETREL_N>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SOGETREL_N");

            entity.Property(e => e.Agent).HasMaxLength(100);
            entity.Property(e => e.Cellule).HasMaxLength(100);
            entity.Property(e => e.DateHeureAppel).HasColumnType("datetime");
            entity.Property(e => e.DateIntervention).HasColumnType("datetime");
            entity.Property(e => e.Decharge).HasMaxLength(100);
            entity.Property(e => e.FileAttente).HasMaxLength(100);
            entity.Property(e => e.ID_APPEL_NIXXIS).HasMaxLength(100);
            entity.Property(e => e.ID_CONTACT_NIXXIS).HasMaxLength(100);
            entity.Property(e => e.ID_SOG).HasMaxLength(50);
            entity.Property(e => e.Motif).HasMaxLength(100);
            entity.Property(e => e.Qualification).HasMaxLength(100);
            entity.Property(e => e.Resultat).HasMaxLength(100);
            entity.Property(e => e.SousMotif).HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(100);
            entity.Property(e => e.Type_Appel).HasMaxLength(50);
        });

        modelBuilder.Entity<View_1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_1");

            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<View_pbicentre>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_pbicentre");

            entity.Property(e => e.Adresse)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Agent)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Centre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Civilite)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire_BL)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Commentaire_qual)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Cuisine)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Date_Cde).HasColumnType("datetime");
            entity.Property(e => e.Date_appel).HasColumnType("datetime");
            entity.Property(e => e.Detail_Adr)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Etat)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Fichier).HasMaxLength(20);
            entity.Property(e => e.MT_Cde).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Motif)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PCode)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Prenom)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Reglement)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Secteur)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tournee)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Validation_H_Liv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ville)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.code_cliargel).HasMaxLength(20);
            entity.Property(e => e.contrainte_H)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<agence_quintesen>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Adresse).HasMaxLength(100);
            entity.Property(e => e.CP).HasMaxLength(5);
            entity.Property(e => e.Ville).HasMaxLength(30);
            entity.Property(e => e.dep).HasMaxLength(3);
            entity.Property(e => e.email).HasMaxLength(50);
        });

        modelBuilder.Entity<canal_objections_offre>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.argument).HasMaxLength(900);
            entity.Property(e => e.objection).HasMaxLength(255);
        });

        modelBuilder.Entity<commande>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("commande");

            entity.Property(e => e.TA)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.commande1).HasColumnName("commande");
        });

        modelBuilder.Entity<commande_date_contact>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("commande_date_contact");

            entity.Property(e => e.TA)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<confirmation_dmt_dmc_>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("confirmation_dmt_dmc_");

            entity.Property(e => e.Campagne).HasMaxLength(80);
            entity.Property(e => e.DMC).HasPrecision(0);
            entity.Property(e => e.DMT).HasPrecision(0);
        });

        modelBuilder.Entity<cp_altitude_QUALIF>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("cp_altitude_QUALIF");

            entity.Property(e => e.Etat).HasMaxLength(50);
            entity.Property(e => e.agent).HasMaxLength(50);
            entity.Property(e => e.cp).HasMaxLength(50);
            entity.Property(e => e.moment).HasColumnType("datetime");
            entity.Property(e => e.pcode)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.ville).HasMaxLength(100);
        });

        modelBuilder.Entity<historique_pauses_agent>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.agent)
                .HasMaxLength(20)
                .IsFixedLength();
            entity.Property(e => e.cp)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.debut).HasColumnType("datetime");
            entity.Property(e => e.fin).HasColumnType("datetime");
            entity.Property(e => e.motif)
                .HasMaxLength(30)
                .IsFixedLength();
        });

        modelBuilder.Entity<int_agent>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("int_agent");

            entity.Property(e => e.DMC).HasColumnType("datetime");
            entity.Property(e => e.DMT).HasColumnType("datetime");
            entity.Property(e => e.Qualif).HasMaxLength(80);
            entity.Property(e => e.agent).HasMaxLength(50);
            entity.Property(e => e.campaign).HasMaxLength(80);
            entity.Property(e => e.contact).HasMaxLength(20);
            entity.Property(e => e.end_session_script).HasColumnType("datetime");
            entity.Property(e => e.id_sog).HasMaxLength(20);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.start_session_script).HasColumnType("datetime");
            entity.Property(e => e.type).HasMaxLength(50);
            entity.Property(e => e.uid).HasMaxLength(20);
        });

        modelBuilder.Entity<int_quint>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("int_quint");

            entity.Property(e => e.UID).HasMaxLength(20);
            entity.Property(e => e.campagne).HasMaxLength(50);
            entity.Property(e => e.id_qu).HasMaxLength(130);
            entity.Property(e => e.liste_contacts).HasMaxLength(75);
            entity.Property(e => e.p_id).HasMaxLength(20);
            entity.Property(e => e.service).HasMaxLength(50);
            entity.Property(e => e.statut_fin).HasMaxLength(50);
            entity.Property(e => e.statut_metier).HasMaxLength(80);
            entity.Property(e => e.tentative).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<int_quint2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("int_quint2");

            entity.Property(e => e.UID).HasMaxLength(20);
            entity.Property(e => e.campagne).HasMaxLength(50);
            entity.Property(e => e.id_qu).HasMaxLength(130);
            entity.Property(e => e.liste_contacts).HasMaxLength(75);
            entity.Property(e => e.p_id).HasMaxLength(20);
            entity.Property(e => e.service).HasMaxLength(50);
            entity.Property(e => e.statut_fin).HasMaxLength(50);
            entity.Property(e => e.statut_metier).HasMaxLength(80);
            entity.Property(e => e.tentative).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<int_quint3>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("int_quint3");

            entity.Property(e => e.UID).HasMaxLength(20);
            entity.Property(e => e.campagne).HasMaxLength(50);
            entity.Property(e => e.id_qu).HasMaxLength(130);
            entity.Property(e => e.liste_contacts).HasMaxLength(75);
            entity.Property(e => e.service).HasMaxLength(50);
            entity.Property(e => e.source).HasMaxLength(20);
            entity.Property(e => e.statut_fin).HasMaxLength(50);
            entity.Property(e => e.statut_metier).HasMaxLength(80);
            entity.Property(e => e.tentative).HasColumnType("numeric(18, 0)");
        });

        modelBuilder.Entity<login_argel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("login_argel");

            entity.Property(e => e.groupe).HasMaxLength(50);
            entity.Property(e => e.login)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.password)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<refu>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("refus");

            entity.Property(e => e.TA)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<refus_date_contact>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("refus_date_contact");

            entity.Property(e => e.TA)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<scr1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("scr1");

            entity.Property(e => e.column1).HasMaxLength(50);
            entity.Property(e => e.column10).HasMaxLength(50);
            entity.Property(e => e.column2).HasMaxLength(50);
            entity.Property(e => e.column3).HasMaxLength(100);
            entity.Property(e => e.column4).HasMaxLength(50);
            entity.Property(e => e.column5).HasMaxLength(50);
            entity.Property(e => e.column6).HasMaxLength(1);
            entity.Property(e => e.column7).HasMaxLength(50);
            entity.Property(e => e.column9).HasMaxLength(50);
        });

        modelBuilder.Entity<stat_agent>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("stat_agent");

            entity.Property(e => e.Agent).HasMaxLength(50);
            entity.Property(e => e.Durée_effective_en_Connecté)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Connecté");
            entity.Property(e => e.Durée_effective_en_Ouvert_dans_la_campagne)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Ouvert dans la campagne");
            entity.Property(e => e.Durée_effective_en_Pas_prêt_travaille)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Pas prêt travaille");
            entity.Property(e => e.Durée_effective_en_Pas_prêts_ne_travaille_pas)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Pas prêts ne travaille pas");
            entity.Property(e => e.Durée_effective_en_Prêt)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Prêt");
            entity.Property(e => e.Durée_moyenne_en_Conversation)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Conversation");
            entity.Property(e => e.Durée_moyenne_en_Inactif_effectif)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Inactif effectif");
            entity.Property(e => e.Durée_moyenne_en_Mise_en_attente_garde)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Mise en attente garde");
            entity.Property(e => e.Durée_moyenne_en_Wrap_up)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Wrap-up");
            entity.Property(e => e.Durée_totale_en_Conversation)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Conversation");
            entity.Property(e => e.Durée_totale_en_Inactif_effectif)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Inactif effectif");
            entity.Property(e => e.Durée_totale_en_Mise_en_attente_garde)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Mise en attente garde");
            entity.Property(e => e.Durée_totale_en_Session_script)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Session script");
            entity.Property(e => e.Durée_totale_en_Wrap_up)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Wrap-up");
            entity.Property(e => e.Effective_time_in_Not_ready_state)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Effective time in Not ready state");
            entity.Property(e => e.Nb_de_transitions_dinteractions_en_Conversation)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb de transitions dinteractions en Conversation");
            entity.Property(e => e.Nb_interactions_avec_une_Durée_de_conversation_de_moins_de_30s)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions avec une Durée de conversation de moins de 30s");
            entity.Property(e => e.Nb_interactions_avec_une_Durée_de_conversation_entre_30s_et_1mn)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions avec une Durée de conversation entre 30s et 1mn");
            entity.Property(e => e.Nb_interactions_entrantes_Abandonnées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions entrantes Abandonnées");
            entity.Property(e => e.Nb_interactions_entrantes_Présentés)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions entrantes Présentés");
            entity.Property(e => e.Nb_interactions_entrantes_Traitées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions entrantes Traitées");
            entity.Property(e => e.Nb_interactions_sortantes_Générées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions sortantes Générées");
            entity.Property(e => e.Nb_interactions_sortantes_Traitées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions sortantes Traitées");
            entity.Property(e => e.Nb_transitions_de_contacts_en_Succès_Achevé)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb transitions de contacts en Succès-Achevé");
        });

        modelBuilder.Entity<stat_agent_cp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("stat_agent_cp");

            entity.Property(e => e.Agent).HasMaxLength(50);
            entity.Property(e => e.Campagne).HasMaxLength(50);
            entity.Property(e => e.Durée_effective_en_Ouvert_dans_la_campagne)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Ouvert dans la campagne");
            entity.Property(e => e.Durée_effective_en_Pas_prêt_travaille)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Pas prêt travaille");
            entity.Property(e => e.Durée_effective_en_Pas_prêts_ne_travaille_pas)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Pas prêts ne travaille pas");
            entity.Property(e => e.Durée_effective_en_Prêt)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée effective en Prêt");
            entity.Property(e => e.Durée_moyenne_en_Conversation)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Conversation");
            entity.Property(e => e.Durée_moyenne_en_Inactif_effectif)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Inactif effectif");
            entity.Property(e => e.Durée_moyenne_en_Mise_en_attente_garde)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Mise en attente garde");
            entity.Property(e => e.Durée_moyenne_en_Wrap_up)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée moyenne en Wrap-up");
            entity.Property(e => e.Durée_totale_en_Conversation)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Conversation");
            entity.Property(e => e.Durée_totale_en_Inactif_effectif)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Inactif effectif");
            entity.Property(e => e.Durée_totale_en_Mise_en_attente_garde)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Mise en attente garde");
            entity.Property(e => e.Durée_totale_en_Session_script)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Session script");
            entity.Property(e => e.Durée_totale_en_Wrap_up)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Durée totale en Wrap-up");
            entity.Property(e => e.Effective_time_in_Not_ready_state)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Effective time in Not ready state");
            entity.Property(e => e.Nb_de_transitions_dinteractions_en_Conversation)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb de transitions dinteractions en Conversation");
            entity.Property(e => e.Nb_interactions_avec_une_Durée_de_conversation_de_moins_de_30s)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions avec une Durée de conversation de moins de 30s");
            entity.Property(e => e.Nb_interactions_avec_une_Durée_de_conversation_entre_30s_et_1mn)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions avec une Durée de conversation entre 30s et 1mn");
            entity.Property(e => e.Nb_interactions_entrantes_Abandonnées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions entrantes Abandonnées");
            entity.Property(e => e.Nb_interactions_entrantes_Présentés)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions entrantes Présentés");
            entity.Property(e => e.Nb_interactions_entrantes_Traitées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions entrantes Traitées");
            entity.Property(e => e.Nb_interactions_sortantes_Générées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions sortantes Générées");
            entity.Property(e => e.Nb_interactions_sortantes_Traitées)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb interactions sortantes Traitées");
            entity.Property(e => e.Nb_transitions_de_contacts_en_Succès_Achevé)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb transitions de contacts en Succès-Achevé");
        });

        modelBuilder.Entity<stat_agent_v1_>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("stat_agent_v1_");

            entity.Property(e => e.Agent).HasMaxLength(50);
            entity.Property(e => e.Durée_effective_en_Connecté).HasColumnName("Durée effective en Connecté");
            entity.Property(e => e.Durée_effective_en_Ouvert_dans_la_campagne).HasColumnName("Durée effective en Ouvert dans la campagne");
            entity.Property(e => e.Durée_effective_en_Pas_prêt_travaille).HasColumnName("Durée effective en Pas prêt travaille");
            entity.Property(e => e.Durée_effective_en_Pas_prêts_ne_travaille_pas).HasColumnName("Durée effective en Pas prêts ne travaille pas");
            entity.Property(e => e.Durée_effective_en_Prêt).HasColumnName("Durée effective en Prêt");
            entity.Property(e => e.Durée_moyenne_en_Conversation).HasColumnName("Durée moyenne en Conversation");
            entity.Property(e => e.Durée_moyenne_en_Inactif_effectif).HasColumnName("Durée moyenne en Inactif effectif");
            entity.Property(e => e.Durée_moyenne_en_Mise_en_attente_garde).HasColumnName("Durée moyenne en Mise en attente garde");
            entity.Property(e => e.Durée_moyenne_en_Wrap_up).HasColumnName("Durée moyenne en Wrap-up");
            entity.Property(e => e.Durée_totale_en_Conversation).HasColumnName("Durée totale en Conversation");
            entity.Property(e => e.Durée_totale_en_Inactif_effectif).HasColumnName("Durée totale en Inactif effectif");
            entity.Property(e => e.Durée_totale_en_Mise_en_attente_garde).HasColumnName("Durée totale en Mise en attente garde");
            entity.Property(e => e.Durée_totale_en_Session_script).HasColumnName("Durée totale en Session script");
            entity.Property(e => e.Durée_totale_en_Wrap_up).HasColumnName("Durée totale en Wrap-up");
            entity.Property(e => e.Effective_time_in_Not_ready_state).HasColumnName("Effective time in Not ready state");
            entity.Property(e => e.Nb_de_transitions_dinteractions_en_Conversation)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Nb de transitions dinteractions en Conversation");
        });

        modelBuilder.Entity<tab1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tab1");

            entity.Property(e => e.DateCde).HasColumnType("datetime");
            entity.Property(e => e.Easycode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<tab2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tab2");

            entity.Property(e => e.DateCde).HasColumnType("datetime");
            entity.Property(e => e.Easycode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<tournee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("tournee");

            entity.Property(e => e.Secteur)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tournee1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Tournee");
            entity.Property(e => e.datebutoir)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<tournee_argel_2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tournee_argel_2");

            entity.Property(e => e.CP).HasMaxLength(50);
            entity.Property(e => e.secteur).HasMaxLength(4);
            entity.Property(e => e.tournee).HasMaxLength(2);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
