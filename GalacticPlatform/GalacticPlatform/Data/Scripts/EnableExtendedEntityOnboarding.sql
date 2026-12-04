-- Run in each application database that should offer extended onboarding fields.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID('dbo.entities', 'U') IS NULL
    THROW 50001, 'The GalacticPlatform entities table is required.', 1;

IF COL_LENGTH('dbo.entities', 'title') IS NULL ALTER TABLE dbo.entities ADD title nvarchar(30) NULL;
IF COL_LENGTH('dbo.entities', 'region') IS NULL ALTER TABLE dbo.entities ADD region bigint NULL;
IF COL_LENGTH('dbo.entities', 'constituency') IS NULL ALTER TABLE dbo.entities ADD constituency bigint NULL;
IF COL_LENGTH('dbo.entities', 'geolocation') IS NULL ALTER TABLE dbo.entities ADD geolocation nvarchar(200) NULL;
IF COL_LENGTH('dbo.entities', 'individual_types') IS NULL ALTER TABLE dbo.entities ADD individual_types nvarchar(max) NULL;
IF COL_LENGTH('dbo.entities', 'profile_tags') IS NULL ALTER TABLE dbo.entities ADD profile_tags nvarchar(max) NULL;
IF COL_LENGTH('dbo.entities', 'interest_tags') IS NULL ALTER TABLE dbo.entities ADD interest_tags nvarchar(max) NULL;
IF COL_LENGTH('dbo.entities', 'preferred_language') IS NULL ALTER TABLE dbo.entities ADD preferred_language nvarchar(50) NULL;
IF COL_LENGTH('dbo.entities', 'preferred_contact_method') IS NULL ALTER TABLE dbo.entities ADD preferred_contact_method nvarchar(30) NULL;
IF COL_LENGTH('dbo.entities', 'notification_digest') IS NULL ALTER TABLE dbo.entities ADD notification_digest nvarchar(30) NULL;
IF COL_LENGTH('dbo.entities', 'preferred_portal_landing') IS NULL ALTER TABLE dbo.entities ADD preferred_portal_landing nvarchar(50) NULL;
IF COL_LENGTH('dbo.entities', 'notification_email') IS NULL ALTER TABLE dbo.entities ADD notification_email bit NULL;
IF COL_LENGTH('dbo.entities', 'notification_sms') IS NULL ALTER TABLE dbo.entities ADD notification_sms bit NULL;
IF COL_LENGTH('dbo.entities', 'notification_push') IS NULL ALTER TABLE dbo.entities ADD notification_push bit NULL;
IF COL_LENGTH('dbo.entities', 'notification_marketing') IS NULL ALTER TABLE dbo.entities ADD notification_marketing bit NULL;
IF COL_LENGTH('dbo.entities', 'privacy_profile_visibility') IS NULL ALTER TABLE dbo.entities ADD privacy_profile_visibility nvarchar(30) NULL;
IF COL_LENGTH('dbo.entities', 'privacy_discoverable') IS NULL ALTER TABLE dbo.entities ADD privacy_discoverable bit NULL;
IF COL_LENGTH('dbo.entities', 'privacy_show_contact_details') IS NULL ALTER TABLE dbo.entities ADD privacy_show_contact_details bit NULL;
IF COL_LENGTH('dbo.entities', 'privacy_allow_messages') IS NULL ALTER TABLE dbo.entities ADD privacy_allow_messages bit NULL;
IF COL_LENGTH('dbo.entities', 'privacy_personalized_services') IS NULL ALTER TABLE dbo.entities ADD privacy_personalized_services bit NULL;

IF OBJECT_ID('dbo.citytowns', 'U') IS NOT NULL AND COL_LENGTH('dbo.citytowns', 'region') IS NULL
    ALTER TABLE dbo.citytowns ADD region bigint NULL;

COMMIT TRANSACTION;
