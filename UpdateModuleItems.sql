USE KayaKnot
GO

ALTER TABLE [dbo].[module_items]
DROP COLUMN [initial_value_module];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [initial_value_item];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [initial_value_where_item];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [calculated_value_module];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [calculated_value_item];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [calculated_value_where_item];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [bill_from_module];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [bill_from_item];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [bill_from_where_value_item];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [bill_to_module];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [bill_to_item];
ALTER TABLE [dbo].[module_items]
DROP COLUMN [bill_to_where_value_item];

ALTER TABLE [dbo].[module_items]
ADD [initial_value_module] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [initial_value_item] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [initial_value_where_item] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [calculated_value_module] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [calculated_value_item] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [calculated_value_where_item] UNIQUEIDENTIFIER null


ALTER TABLE [dbo].[module_items]
ADD [bill_from_module] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [bill_from_item] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [bill_from_where_value_item] UNIQUEIDENTIFIER null



ALTER TABLE [dbo].[module_items]
ADD [bill_to_module] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [bill_to_item] UNIQUEIDENTIFIER null

ALTER TABLE [dbo].[module_items]
ADD [bill_to_where_value_item] UNIQUEIDENTIFIER null

