-- Fix for Password Change Error
-- Add updated_at column to users table if it doesn't exist

USE edulog_db;

-- Check if updated_at column exists, if not add it
SET @dbname = DATABASE();
SET @tablename = 'users';
SET @columnname = 'updated_at';
SET @preparedStatement = (SELECT IF(
  (
    SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
  WHERE
      (table_name = @tablename)
  AND (table_schema = @dbname)
      AND (column_name = @columnname)
  ) > 0,
  'SELECT 1;',
  CONCAT('ALTER TABLE ', @tablename, ' ADD COLUMN ', @columnname, ' TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP AFTER created_at;')
));

PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Verify the column was added
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
 COLUMN_DEFAULT,
    EXTRA
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'edulog_db'
  AND TABLE_NAME = 'users'
  AND COLUMN_NAME IN ('created_at', 'updated_at');

-- Show success message
SELECT 'Updated users table schema successfully!' as Status;
