IF DB_ID('GestNotes') IS NULL
    CREATE DATABASE GestNotes;
GO

USE GestNotes;
GO

IF OBJECT_ID('dbo.Etudiant', 'U') IS NULL
    CREATE TABLE dbo.Etudiant (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Matricule NVARCHAR(20)  NOT NULL UNIQUE,
        Nom       NVARCHAR(100) NOT NULL,
        Prenom    NVARCHAR(100) NOT NULL
    );
GO

IF OBJECT_ID('dbo.Note', 'U') IS NULL
    CREATE TABLE dbo.Note (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Matricule NVARCHAR(20) NOT NULL REFERENCES dbo.Etudiant(Matricule),
        Valeur    FLOAT NOT NULL CHECK (Valeur BETWEEN 0 AND 20)
    );
GO

IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE name = 'MatriculeSeq')
    CREATE SEQUENCE dbo.MatriculeSeq AS INT START WITH 1 INCREMENT BY 1;
GO
