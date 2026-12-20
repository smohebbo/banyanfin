ALTER PROCEDURE [cl].[Client_Get]
    @Token varbinary(256),
    @SecretKey varchar(100),
    @ID int,
    @IsInstitute bit = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserID int, @RoleID tinyint;
    EXEC [sec].[ValidatePrivilege]
        @Token,
        @SecretKey,
        @PrivilegeIDs = 2,
        @Select = 1,
        @UserID = @UserID OUTPUT,
        @RoleID = @RoleID OUTPUT;

    IF @IsInstitute IS NULL
        SELECT @IsInstitute = IsInstitute
        FROM [cl].[Client]
        WHERE ID = @ID;

    IF @IsInstitute = 1
    BEGIN
        SELECT
            c.ID,
            c.ClientName,
            c.ClientNameBangla,
            CAST(NULL AS varchar(50)) AS ClientLastName,
            c.MobileNo,
            c.EmailID,
            c.IsInstitute,
            c.SubscriptionTypeID,
            c.SubscriptionTypeEffectiveDate,
            c.MemberNo,
            c.IntroducerMemNo,
            c.ClientStatusID,
            c.ClientStatusEffectiveDate,
            c.IDIssueDate,
            IsVerified,
            CAST(NULL AS varchar(50)) AS FatherName,
            CAST(NULL AS varchar(50)) AS FatherNameBang,
            CAST(NULL AS int) AS FatherClientNo,
            CAST(NULL AS varchar(50)) AS MotherName,
            CAST(NULL AS varchar(50)) AS MotherNameBang,
            CAST(NULL AS int) AS MotherClientNo,
            CAST(NULL AS varchar(150)) AS SpouseName,
            CAST(NULL AS varchar(50)) AS SpouseNameBang,
            CAST(NULL AS int) AS SpouseClientNo,
            CAST(NULL AS tinyint) AS ProfessionID,
            CAST(NULL AS varchar(1)) AS Gender,
            CAST(NULL AS varchar(1)) AS Religion,
            CAST(NULL AS varchar(1)) AS MaritalStatus,
            CAST(NULL AS varchar(3)) AS BloodGroup,
            CAST(NULL AS datetime) AS DateOfBirth,
            CAST(NULL AS int) AS PresentAddressID,
            CAST(NULL AS int) AS PermanentAddressID,
            CAST(NULL AS varchar(50)) AS EmployerName,
            CAST(NULL AS int) AS EmployerAddressID,
            CAST(NULL AS varchar(50)) AS NID,
            CAST(NULL AS varchar(50)) AS PassportNo,
            CAST(NULL AS varchar(50)) AS TIN,
            CAST(NULL AS int) AS BirthPlaceDistrictID,
            CAST(NULL AS varchar(100)) AS EducationalQualification,
            CAST(NULL AS varchar(50)) AS BirthCertificateNo,
            CAST(NULL AS int) AS GuardianClientIDIfAssociate,
            ins.SignatoryName1,
            ins.SignatoryName2,
            ins.AddressID,
            ins.TradelicenseNo,
            ins.RegNo
        FROM [cl].[Client] c
        LEFT JOIN [cl].[InstitutionDetails] ins
            ON c.ID = ins.ClientID
            AND c.IsInstitute = 1;
    END
    ELSE
    BEGIN
        SELECT
            c.ID,
            c.ClientName,
            c.ClientNameBangla,
            c.ClientLastName,
            c.MobileNo,
            c.EmailID,
            c.IsInstitute,
            c.SubscriptionTypeID,
            c.SubscriptionTypeEffectiveDate,
            c.MemberNo,
            c.IntroducerMemNo,
            c.ClientStatusID,
            c.ClientStatusEffectiveDate,
            c.IDIssueDate,
            IsVerified,
            ind.FatherName,
            ind.FatherNameBang,
            ind.FatherClientNo,
            ind.MotherName,
            ind.MotherNameBang,
            ind.MotherClientNo,
            ind.SpouseName,
            ind.SpouseNameBang,
            ind.SpouseClientNo,
            ind.ProfessionID,
            ind.Gender,
            ind.Religion,
            ind.MaritalStatus,
            ind.BloodGroup,
            ind.DateOfBirth,
            ind.PresentAddressID,
            ind.PermanentAddressID,
            ind.EmployerName,
            ind.EmployerAddressID,
            ind.NID,
            ind.PassportNo,
            ind.TIN,
            ind.BirthPlaceDistrictID,
            ind.EducationalQualification,
            ind.BirthCertificateNo,
            ind.GuardianClientIDIfAssociate,
            CAST(NULL AS varchar(100)) AS SignatoryName1,
            CAST(NULL AS varchar(100)) AS SignatoryName2,
            CAST(NULL AS int) AS AddressID,
            CAST(NULL AS varchar(50)) AS TradelicenseNo,
            CAST(NULL AS varchar(50)) AS RegNo
        FROM [cl].[Client] c
        LEFT JOIN [cl].[IndividualDetails] ind
            ON c.ID = ind.ClientID
            AND c.IsInstitute = 0;
    END
END;
