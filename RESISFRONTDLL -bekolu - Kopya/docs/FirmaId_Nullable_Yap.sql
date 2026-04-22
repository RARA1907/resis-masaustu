-- ============================================================
-- RESIS: Tüm tablolarda firma_id (veya FirmaId) sütununu
--        boş (NULL) geçilebilir yapma scripti
-- Veritabanında çalıştırın (SQL Server).
-- ============================================================

SET NOCOUNT ON;

-- Seçenek 1: Sadece "firma_id" adlı sütunlar (küçük harf)
DECLARE @TableName NVARCHAR(256);
DECLARE @ColumnName NVARCHAR(128);
DECLARE @DataType NVARCHAR(128);
DECLARE @Sql NVARCHAR(500);

DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
SELECT 
    t.TABLE_SCHEMA + '.' + t.TABLE_NAME,
    c.COLUMN_NAME,
    c.DATA_TYPE + 
    CASE 
        WHEN c.CHARACTER_MAXIMUM_LENGTH IS NOT NULL AND c.DATA_TYPE IN ('varchar','nvarchar','char','nchar') 
        THEN '(' + CASE WHEN c.CHARACTER_MAXIMUM_LENGTH = -1 THEN 'max' ELSE CAST(c.CHARACTER_MAXIMUM_LENGTH AS VARCHAR(10)) END + ')'
        WHEN c.DATA_TYPE IN ('decimal','numeric') AND c.NUMERIC_PRECISION IS NOT NULL 
        THEN '(' + CAST(c.NUMERIC_PRECISION AS VARCHAR(10)) + ',' + CAST(ISNULL(c.NUMERIC_SCALE,0) AS VARCHAR(10)) + ')'
        ELSE ''
    END
FROM INFORMATION_SCHEMA.COLUMNS c
INNER JOIN INFORMATION_SCHEMA.TABLES t ON t.TABLE_NAME = c.TABLE_NAME AND t.TABLE_SCHEMA = c.TABLE_SCHEMA
WHERE t.TABLE_TYPE = 'BASE TABLE'
  AND (c.COLUMN_NAME = 'firma_id' OR c.COLUMN_NAME = 'FirmaId' OR c.COLUMN_NAME = 'firma_Id');
  -- Sirket_id kullanıyorsanız: AND c.COLUMN_NAME = 'sirket_id' ekleyin veya OR c.COLUMN_NAME = 'sirket_id' yazın

OPEN cur;

FETCH NEXT FROM cur INTO @TableName, @ColumnName, @DataType;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Sql = N'ALTER TABLE ' + QUOTENAME(PARSENAME(@TableName, 2)) + '.' + QUOTENAME(PARSENAME(@TableName, 1)) + 
              N' ALTER COLUMN ' + QUOTENAME(@ColumnName) + N' ' + @DataType + N' NULL';
    
    BEGIN TRY
        EXEC sp_executesql @Sql;
        PRINT 'OK: ' + @TableName + '.' + @ColumnName + ' -> NULL kabul ediyor.';
    END TRY
    BEGIN CATCH
        PRINT 'HATA: ' + @TableName + '.' + @ColumnName + ' - ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM cur INTO @TableName, @ColumnName, @DataType;
END;

CLOSE cur;
DEALLOCATE cur;

PRINT 'Islem tamamlandi.';
GO
