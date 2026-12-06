CREATE TABLE IF NOT EXISTS `Books` (
    `Id` INT NOT NULL AUTO_INCREMENT,
    `Title` LONGTEXT NOT NULL,
    `Author` LONGTEXT NOT NULL,
    `Genre` LONGTEXT NOT NULL,
    `Year` INT NOT NULL,
    `Price` DECIMAL(18, 2) NOT NULL,
    PRIMARY KEY (`Id`)
);

-- Upgrade databases initialized before the Genre property was added.
SET @add_genre = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Books' AND COLUMN_NAME = 'Genre'),
    'DO 0',
    'ALTER TABLE `Books` ADD COLUMN `Genre` LONGTEXT NOT NULL DEFAULT ('''')'
);
PREPARE add_genre FROM @add_genre;
EXECUTE add_genre;
DEALLOCATE PREPARE add_genre;
