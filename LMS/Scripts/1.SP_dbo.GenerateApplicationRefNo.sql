CREATE OR ALTER PROCEDURE [dbo].[GenerateApplicationRefNo]
(
    @ConfigId BIGINT,
    @ConfigConstant VARCHAR(5),
    @RefMetaDataName VARCHAR(100),    
    @PrefixMetaDataName VARCHAR(100)   
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @LastRefNo NVARCHAR(20);
    DECLARE @Prefix NVARCHAR(10);
    DECLARE @CurrentYYMM CHAR(4);
    DECLARE @NextSeq CHAR(4);
    DECLARE @NewRefNo NVARCHAR(20);

    SELECT @LastRefNo = CM.MetaDataValue
    FROM ITG_Config_Value CV
    JOIN ITG_Config_Metadata CM
        ON CM.ConfigValueSerialId = CV.Id
    WHERE CV.ConfigId = @ConfigId
      AND CV.ConfigConstant = @ConfigConstant
      AND CM.MetaDataName = @RefMetaDataName;

    SELECT @Prefix = CM.MetaDataValue
    FROM ITG_Config_Value CV
    JOIN ITG_Config_Metadata CM
        ON CM.ConfigValueSerialId = CV.Id
    WHERE CV.ConfigId = @ConfigId
      AND CV.ConfigConstant = @ConfigConstant
      AND CM.MetaDataName = @PrefixMetaDataName;

    SET @CurrentYYMM =
        RIGHT(YEAR(GETDATE()), 2)
        + RIGHT('0' + CAST(MONTH(GETDATE()) AS VARCHAR(2)), 2);

    IF @LastRefNo IS NOT NULL
       AND LEFT(@LastRefNo, 4) = @CurrentYYMM
    BEGIN
        SET @NextSeq =
            RIGHT('0000' + CAST(CAST(RIGHT(@LastRefNo, 4) AS INT) + 1 AS VARCHAR), 4);
    END
    ELSE
    BEGIN

        SET @NextSeq = '0001';
    END

    SET @NewRefNo = @CurrentYYMM + @NextSeq;


    UPDATE CM
    SET CM.MetaDataValue = @NewRefNo
    FROM ITG_Config_Value CV
    JOIN ITG_Config_Metadata CM
        ON CM.ConfigValueSerialId = CV.Id
    WHERE CV.ConfigId = @ConfigId
      AND CV.ConfigConstant = @ConfigConstant
      AND CM.MetaDataName = @RefMetaDataName;


    SELECT CONCAT(ISNULL(@Prefix, ''), @NewRefNo) AS RefNo;
END
GO


--EXEC dbo.GenerateApplicationRefNo
--    @ConfigId = 1034,
--    @ConfigConstant = 'LAPRN',
--    @RefMetaDataName = 'ReferenceNumber',
--    @PrefixMetaDataName = 'LoanAppPrefix';


--    SELECT CM.MetaDataValue
--FROM ITG_Config_Value CV
--JOIN ITG_Config_Metadata CM
--    ON CM.ConfigValueSerialId = CV.Id
--WHERE CV.ConfigId = 1034
--  AND CV.ConfigConstant = 'LAPRN'
--  AND CM.MetaDataName = 'ReferenceNumber';