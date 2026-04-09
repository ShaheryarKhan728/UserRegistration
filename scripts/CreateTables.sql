-- ========================================
-- User Registration Database Schema
-- Idempotent SQL DDL Script
-- ========================================
-- This script creates all necessary tables, indexes, and relationships
-- for the User Registration system. It is idempotent and can be run
-- multiple times safely.
-- ========================================

-- Drop existing tables in reverse dependency order (child first)
IF OBJECT_ID('dbo.RegistrationSteps', 'U') IS NOT NULL DROP TABLE dbo.RegistrationSteps;
IF OBJECT_ID('dbo.OtpVerifications', 'U') IS NOT NULL DROP TABLE dbo.OtpVerifications;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;

-- ========================================
-- CREATE TABLE: Users
-- ========================================
CREATE TABLE dbo.Users
(
    UserId UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,
    CustomerName NVARCHAR(255) NOT NULL,
    ICNumber NVARCHAR(50) NOT NULL,
    MobileNumber NVARCHAR(20) NOT NULL,
    EmailAddress NVARCHAR(255) NOT NULL,
    PIN NVARCHAR(255) NOT NULL,
    BiometricEnabled BIT NOT NULL DEFAULT 0,
    PrivacyPolicyAgreed BIT NOT NULL DEFAULT 0,
    RegistrationType INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL
);

-- ========================================
-- CREATE INDEXES: Users
-- ========================================
CREATE UNIQUE INDEX IX_Users_ICNumber 
    ON dbo.Users(ICNumber);

CREATE UNIQUE INDEX IX_Users_EmailAddress 
    ON dbo.Users(EmailAddress);

CREATE INDEX IX_Users_MobileNumber 
    ON dbo.Users(MobileNumber);

-- ========================================
-- CREATE TABLE: OtpVerifications
-- ========================================
CREATE TABLE dbo.OtpVerifications
(
    OtpVerificationId UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    OtpCode NVARCHAR(50) NOT NULL,
    Channel INT NOT NULL,
    VerificationStatus INT NOT NULL,
    Attempts INT NOT NULL DEFAULT 0,
    ExpiresAt DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_OtpVerifications_Users_UserId 
        FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) 
        ON DELETE CASCADE
);

-- ========================================
-- CREATE INDEXES: OtpVerifications
-- ========================================
CREATE INDEX IX_OtpVerifications_UserId 
    ON dbo.OtpVerifications(UserId);

CREATE INDEX IX_OtpVerifications_UserId_Channel 
    ON dbo.OtpVerifications(UserId, Channel);

CREATE INDEX IX_OtpVerifications_ExpiresAt 
    ON dbo.OtpVerifications(ExpiresAt);

-- ========================================
-- CREATE TABLE: RegistrationSteps
-- ========================================
CREATE TABLE dbo.RegistrationSteps
(
    StepId UNIQUEIDENTIFIER PRIMARY KEY NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    StepNumber INT NOT NULL,
    StepName NVARCHAR(255) NOT NULL,
    Status INT NOT NULL,
    CompletedAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_RegistrationSteps_Users_UserId 
        FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) 
        ON DELETE CASCADE
);

-- ========================================
-- CREATE INDEXES: RegistrationSteps
-- ========================================
CREATE INDEX IX_RegistrationSteps_UserId 
    ON dbo.RegistrationSteps(UserId);

CREATE UNIQUE INDEX IX_RegistrationSteps_UserId_StepNumber 
    ON dbo.RegistrationSteps(UserId, StepNumber);

-- ========================================
-- Script completed successfully
-- ========================================
-- Tables created:
--   - Users (primary user entity)
--   - OtpVerifications (OTP tracking for email/SMS verification)
--   - RegistrationSteps (progress tracking for multi-step registration)
--
-- All indexes created for optimal query performance
-- All foreign keys configured with CASCADE delete
-- ========================================
