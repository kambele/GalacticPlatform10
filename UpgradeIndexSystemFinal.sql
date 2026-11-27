USE [KayaKnot]
GO
--Module Page Items
ALTER TABLE [dbo].[module_page_items] DROP CONSTRAINT [FK_module_page_items_module_pages1]
GO

ALTER TABLE [dbo].[module_page_items] DROP CONSTRAINT [FK_module_page_items_module_pages]
GO

ALTER TABLE [dbo].[module_page_items] DROP CONSTRAINT [FK_module_page_items_module_items]
GO

ALTER TABLE [dbo].[module_page_items] DROP CONSTRAINT [FK_module_page_items_control_types]
GO


--Module Items

ALTER TABLE [dbo].[module_items] DROP CONSTRAINT [FK_module_items_modules1]
GO

ALTER TABLE [dbo].[module_items] DROP CONSTRAINT [FK_module_items_modules]
GO

ALTER TABLE [dbo].[module_items] DROP CONSTRAINT [FK_module_items_data_types]
GO

ALTER TABLE [dbo].[module_items] DROP CONSTRAINT [FK_module_items_control_types]
GO

--Module Page


ALTER TABLE [dbo].[module_pages] DROP CONSTRAINT [FK_module_pages_page_types]
GO

ALTER TABLE [dbo].[module_pages] DROP CONSTRAINT [FK_module_pages_modules]
GO

ALTER TABLE [dbo].[module_pages] DROP CONSTRAINT [FK_module_pages_module_pages3]
GO

ALTER TABLE [dbo].[module_pages] DROP CONSTRAINT [FK_module_pages_module_pages2]
GO

ALTER TABLE [dbo].[module_pages] DROP CONSTRAINT [FK_module_pages_module_pages1]
GO

ALTER TABLE [dbo].[module_pages] DROP CONSTRAINT [FK_module_pages_module_pages]
GO


--=============================================================================

ALTER TABLE [dbo].[module_page_items] DROP CONSTRAINT [PK_module_page_items] WITH ( ONLINE = OFF )
GO

ALTER TABLE [dbo].[module_page_items]
ADD [temp_id] bigint null
GO
ALTER TABLE [dbo].[module_page_items]
ADD [temp_guid] uniqueidentifier null
GO

UPDATE [dbo].[module_page_items]
SET [temp_id] = [id]

UPDATE [dbo].[module_page_items]
SET [temp_guid] = NEWID() 

SET IDENTITY_INSERT [dbo].[module_page_items] OFF
GO
--UPDATE [dbo].[module_page_items]
--SET id = NULL
ALTER TABLE [dbo].[module_page_items]
DROP COLUMN [id] 
GO

ALTER TABLE [dbo].[module_page_items]
 ADD [id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY
GO

UPDATE [dbo].[module_page_items]
SET [id] = [temp_guid]


--
--====Module Pages
--
ALTER TABLE [dbo].[module_pages] DROP CONSTRAINT [PK_module_pages] WITH ( ONLINE = OFF )
GO

ALTER TABLE [dbo].[module_pages]
ADD [temp_id] bigint null
GO
ALTER TABLE [dbo].[module_pages]
ADD [temp_guid] uniqueidentifier null
GO

UPDATE [dbo].[module_pages]
SET [temp_id] = [id]

UPDATE [dbo].[module_pages]
SET [temp_guid] = NEWID() 

SET IDENTITY_INSERT [dbo].[module_pages] OFF
GO
--UPDATE [dbo].[module_page_items]
--SET id = NULL
ALTER TABLE [dbo].[module_pages]
DROP COLUMN [id] 
GO

ALTER TABLE [dbo].[module_pages]
 ADD [id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY
GO
DROP TRIGGER [dbo].[module_pagesAddUpdate]
GO
UPDATE [dbo].[module_pages]
SET [id] = [temp_guid]




--MOdule Items

ALTER TABLE [dbo].[module_items] DROP CONSTRAINT [PK_module_items] WITH ( ONLINE = OFF )
GO

ALTER TABLE [dbo].[module_items]
ADD [temp_id] bigint null
GO
ALTER TABLE [dbo].[module_items]
ADD [temp_guid] uniqueidentifier null
GO
DROP TRIGGER [dbo].[module_itemsAdd]
GO
DROP TRIGGER [module_itemsAddUPdate]
GO
UPDATE [dbo].[module_items]
SET [temp_id] = [id]

UPDATE [dbo].[module_items]
SET [temp_guid] = NEWID() 

SET IDENTITY_INSERT [dbo].[module_items] OFF
GO
--UPDATE [dbo].[module_page_items]
--SET id = NULL
ALTER TABLE [dbo].[module_items]
DROP COLUMN [id] 
GO

ALTER TABLE [dbo].[module_items]
 ADD [id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY
GO

UPDATE [dbo].[module_items]
SET [id] = [temp_guid]

--========Module
ALTER TABLE [dbo].[modules] DROP CONSTRAINT [PK_modules] WITH ( ONLINE = OFF )
GO

ALTER TABLE [dbo].[modules]
ADD [temp_id] bigint null
GO
ALTER TABLE [dbo].[modules]
ADD [temp_guid] uniqueidentifier null
GO
DROP TRIGGER [dbo].[Addmodules]
GO

UPDATE [dbo].[modules]
SET [temp_id] = [id]

UPDATE [dbo].[modules]
SET [temp_guid] = NEWID() 


--UPDATE [dbo].[module_page_items]
--SET id = NULL
ALTER TABLE [dbo].[modules]
DROP COLUMN [id] 
GO

ALTER TABLE [dbo].[modules]
 ADD [id] UNIQUEIDENTIFIER DEFAULT NEWID() PRIMARY KEY
GO

UPDATE [dbo].[modules]
SET [id] = [temp_guid]


--DO WORK HERE
--UPDATE Module ID > Module Items
ALTER TABLE [dbo].[module_items]
ADD [temp_module_id] bigint null
GO
UPDATE [dbo].[module_items]
SET [temp_module_id] = [module_id]

ALTER TABLE [dbo].[module_items]
DROP COLUMN [module_id] 
GO
ALTER TABLE [dbo].[module_items]
ADD [module_id] uniqueidentifier null
GO
UPDATE [dbo].[module_items]
SET [module_id] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_module_id])


--UPDATE Module ID > Module Page
ALTER TABLE [dbo].[module_pages]
ADD [temp_module_id] bigint null
GO
UPDATE [dbo].[module_pages]
SET [temp_module_id] = [module_id]

ALTER TABLE [dbo].[module_pages]
DROP COLUMN [module_id] 
GO
ALTER TABLE [dbo].[module_pages]
ADD [module_id] uniqueidentifier null
GO
UPDATE [dbo].[module_pages]
SET [module_id] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_module_id])

--UPDATE Module Item ID > Module Page Item
ALTER TABLE [dbo].[module_page_items]
ADD [temp_module_item_id] bigint null
GO
UPDATE [dbo].[module_page_items]
SET [temp_module_item_id] = [module_item_id]

ALTER TABLE  [dbo].[module_page_items]
DROP COLUMN [module_item_id]
GO
ALTER TABLE [dbo].[module_page_items]
ADD [module_item_id] uniqueidentifier null
GO
UPDATE [dbo].[module_page_items]
SET [module_item_id] = (SELECT m.[id] FROM [dbo].[module_items] m WHERE m.[temp_id] = [temp_module_item_id])

--UPDATE Module Page ID > Module Page Item
ALTER TABLE [dbo].[module_page_items]
ADD [temp_module_page_id] bigint null
GO
UPDATE [dbo].[module_page_items]
SET [temp_module_page_id] = [module_page_id]

ALTER TABLE  [dbo].[module_page_items]
DROP COLUMN [module_page_id]
GO
ALTER TABLE [dbo].[module_page_items]
ADD [module_page_id] uniqueidentifier null
GO
UPDATE [dbo].[module_page_items]
SET [module_page_id] = (SELECT m.[id] FROM [dbo].[module_pages] m WHERE m.[temp_id] = [temp_module_page_id])

--Module Page Item - Module Page

--UPDATE Module Page ID > Module Page Item
ALTER TABLE [dbo].[module_page_items]
ADD [temp_module_page] bigint null
GO
UPDATE [dbo].[module_page_items]
SET [temp_module_page] = [module_page]

ALTER TABLE  [dbo].[module_page_items]
DROP COLUMN [module_page]
GO
ALTER TABLE [dbo].[module_page_items]
ADD [module_page] uniqueidentifier null
GO
UPDATE [dbo].[module_page_items]
SET [module_page] = (SELECT m.[id] FROM [dbo].[module_pages] m WHERE m.[temp_id] = [temp_module_page])

--UPDATE Module Page ID > Module Parent Page 
ALTER TABLE [dbo].[module_pages]
ADD [temp_parent_page_id] bigint null
GO
UPDATE [dbo].[module_pages]
SET [temp_parent_page_id] = [parent_page_id]

ALTER TABLE  [dbo].[module_pages]
DROP COLUMN [parent_page_id]
GO
ALTER TABLE  [dbo].[module_pages]
ADD [parent_page_id] uniqueidentifier null
GO
UPDATE [dbo].[module_pages]
SET [parent_page_id] = (SELECT m.[id] FROM [dbo].[module_pages] m WHERE m.[temp_id] = [temp_parent_page_id])

--UPDATE Module Page ID > Module Parent Page 
ALTER TABLE [dbo].[module_items]
ADD [temp_foreign_module_id] bigint null
GO
UPDATE [dbo].[module_items]
SET [temp_foreign_module_id] = [foreign_module_id]

ALTER TABLE  [dbo].[module_items]
DROP COLUMN [foreign_module_id]
GO
ALTER TABLE [dbo].[module_items]
ADD [foreign_module_id] uniqueidentifier null
GO
UPDATE [dbo].[module_items]
SET [foreign_module_id] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_foreign_module_id])

--UPDATE Module  ID > Module Subscriptions
ALTER TABLE [dbo].[module_subscriptions]
ADD [temp_module_id] bigint null
GO
UPDATE [dbo].[module_subscriptions]
SET [temp_module_id] = [module]

ALTER TABLE  [dbo].[module_subscriptions]
DROP COLUMN [module]
GO
ALTER TABLE [dbo].[module_subscriptions]
ADD [module] uniqueidentifier null
GO
UPDATE [dbo].[module_subscriptions]
SET [module] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_module_id])

--UPDATE Module  ID > Module Submission Data
ALTER TABLE [dbo].[form_submission_data]
ADD [temp_module_id] bigint null
GO
UPDATE [dbo].[form_submission_data]
SET [temp_module_id] = [form_module]

ALTER TABLE  [dbo].[form_submission_data]
DROP COLUMN [form_module]
GO
ALTER TABLE [dbo].[form_submission_data]
ADD [form_module] uniqueidentifier null
GO
UPDATE [dbo].[form_submission_data]
SET [form_module] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_module_id])

--UPDATE Module  ID > Module Submission Data
ALTER TABLE [dbo].[form_submission_data]
ADD [temp_page_id] bigint null
GO
UPDATE [dbo].[form_submission_data]
SET [temp_page_id] = [form_module_page]

ALTER TABLE  [dbo].[form_submission_data]
DROP COLUMN [form_module_page]
GO
ALTER TABLE [dbo].[form_submission_data]
ADD [form_module_page] uniqueidentifier null
GO
UPDATE [dbo].[form_submission_data]
SET [form_module_page] = (SELECT m.[id] FROM [dbo].[module_pages] m WHERE m.[temp_id] = [temp_page_id])



--UPDATE Module  ID > System Menu
ALTER TABLE [dbo].[system_menus]
ADD [temp_route_module] bigint null
GO
UPDATE [dbo].[system_menus]
SET [temp_route_module] = [route_module]

ALTER TABLE  [dbo].[system_menus]
DROP COLUMN [route_module]
GO
ALTER TABLE [dbo].[system_menus]
ADD [route_module] uniqueidentifier null
GO
UPDATE [dbo].[system_menus]
SET [route_module] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_route_module])
--UPDATE Module  ID > System Menu
ALTER TABLE [dbo].[system_menus]
ADD [temp_route_page] bigint null
GO
UPDATE [dbo].[system_menus]
SET [temp_route_page] = [route_page]

ALTER TABLE  [dbo].[system_menus]
DROP COLUMN [route_page]
GO
ALTER TABLE [dbo].[system_menus]
ADD [route_page] uniqueidentifier null
GO
UPDATE [dbo].[system_menus]
SET [route_page] = (SELECT m.[id] FROM [dbo].[module_pages] m WHERE m.[temp_id] = [temp_route_page])
--UPDATE Module  ID > Forms
ALTER TABLE [dbo].[forms]
ADD [temp_module] bigint null
GO
UPDATE [dbo].[forms]
SET [temp_module] = [module]

ALTER TABLE  [dbo].[forms]
DROP COLUMN [module]
GO
ALTER TABLE [dbo].[forms]
ADD [module] uniqueidentifier null
GO
UPDATE [dbo].[forms]
SET [module] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_module])
--UPDATE Module  ID > Forms
ALTER TABLE [dbo].[forms]
ADD [temp_module_page] bigint null
GO
UPDATE [dbo].[forms]
SET [temp_module_page] = [module_page]

ALTER TABLE  [dbo].[forms]
DROP COLUMN [module_page]
GO
ALTER TABLE [dbo].[forms]
ADD [module_page] uniqueidentifier null
GO
UPDATE [dbo].[forms]
SET [module_page] = (SELECT m.[id] FROM [dbo].[module_pages] m WHERE m.[temp_id] = [temp_module_page])

--UPDATE Module  ID > Files
ALTER TABLE [dbo].[files]
ADD [temp_module] bigint null
GO
UPDATE [dbo].[files]
SET [temp_module] = [module]

ALTER TABLE  [dbo].[files]
DROP COLUMN [module]
GO
ALTER TABLE [dbo].[files]
ADD [module] uniqueidentifier null
GO
UPDATE [dbo].[files]
SET [module] = (SELECT m.[id] FROM [dbo].[modules] m WHERE m.[temp_id] = [temp_module])
--Module pages



DELETE FROM [dbo].[module_pages]
WHERE [add_page] IS NOT NULL AND [name] <> 'Edit Module Page Items Table'
--------
ALTER TABLE  [dbo].[module_pages]
DROP COLUMN [add_page]
GO

ALTER TABLE  [dbo].[module_pages]
ADD [add_page] uniqueidentifier null
GO

ALTER TABLE  [dbo].[module_pages]
DROP COLUMN [edit_page]
GO

ALTER TABLE  [dbo].[module_pages]
ADD [edit_page] uniqueidentifier null
GO

ALTER TABLE  [dbo].[module_pages]
DROP COLUMN [show_page]
GO

ALTER TABLE  [dbo].[module_pages]
ADD [show_page] uniqueidentifier null
GO

  UPDATE [SYSTEM].[dbo].[modules]
  SET unique_type = 2
  where [name] IN( 'Module Builder','Module Pages','Module Items','Module Page Items')

  ALTER TABLE  [dbo].[module_page_items]
DROP COLUMN [custom_control_item]
GO

ALTER TABLE  [dbo].[module_page_items]
ADD [custom_control_item] uniqueidentifier null
GO

  ALTER TABLE  [dbo].[email_templates]
DROP COLUMN [module]
GO

ALTER TABLE [dbo].[email_templates]
ADD [module] uniqueidentifier null
GO

  ALTER TABLE  [dbo].[email_templates]
DROP COLUMN [email_recipient]
GO

ALTER TABLE [dbo].[email_templates]
ADD [email_recipient] uniqueidentifier null
GO

  ALTER TABLE  [dbo].[email_templates]
DROP COLUMN [sms_recipient]
GO

ALTER TABLE [dbo].[email_templates]
ADD [sms_recipient] uniqueidentifier null
GO


--=============================================================================
--Module Page Items

ALTER TABLE [dbo].[module_page_items]  WITH NOCHECK ADD  CONSTRAINT [FK_module_page_items_module_items] FOREIGN KEY([module_item_id])
REFERENCES [dbo].[module_items] ([id])
GO

ALTER TABLE [dbo].[module_page_items] CHECK CONSTRAINT [FK_module_page_items_module_items]
GO

ALTER TABLE [dbo].[module_page_items]  WITH NOCHECK ADD  CONSTRAINT [FK_module_page_items_module_pages] FOREIGN KEY([module_page_id])
REFERENCES [dbo].[module_pages] ([id])
GO

ALTER TABLE [dbo].[module_page_items] CHECK CONSTRAINT [FK_module_page_items_module_pages]
GO

ALTER TABLE [dbo].[module_page_items]  WITH NOCHECK ADD  CONSTRAINT [FK_module_page_items_module_pages1] FOREIGN KEY([module_page])
REFERENCES [dbo].[module_pages] ([id])
GO

ALTER TABLE [dbo].[module_page_items] CHECK CONSTRAINT [FK_module_page_items_module_pages1]
GO


--Module Items
ALTER TABLE [dbo].[module_items]  WITH NOCHECK ADD  CONSTRAINT [FK_module_items_control_types] FOREIGN KEY([control_type_id])
REFERENCES [dbo].[control_types] ([id])
GO

ALTER TABLE [dbo].[module_items] CHECK CONSTRAINT [FK_module_items_control_types]
GO

ALTER TABLE [dbo].[module_items]  WITH NOCHECK ADD  CONSTRAINT [FK_module_items_data_types] FOREIGN KEY([data_type_id])
REFERENCES [dbo].[data_types] ([id])
GO

ALTER TABLE [dbo].[module_items] CHECK CONSTRAINT [FK_module_items_data_types]
GO

ALTER TABLE [dbo].[module_items]  WITH NOCHECK ADD  CONSTRAINT [FK_module_items_modules] FOREIGN KEY([module_id])
REFERENCES [dbo].[modules] ([id])
GO

ALTER TABLE [dbo].[module_items] CHECK CONSTRAINT [FK_module_items_modules]
GO

ALTER TABLE [dbo].[module_items]  WITH NOCHECK ADD  CONSTRAINT [FK_module_items_modules1] FOREIGN KEY([foreign_module_id])
REFERENCES [dbo].[modules] ([id])
GO

ALTER TABLE [dbo].[module_items] CHECK CONSTRAINT [FK_module_items_modules1]
GO

--Module Page 
ALTER TABLE [dbo].[module_pages]  WITH NOCHECK ADD  CONSTRAINT [FK_module_pages_module_pages] FOREIGN KEY([edit_page])
REFERENCES [dbo].[module_pages] ([id])
GO

ALTER TABLE [dbo].[module_pages] CHECK CONSTRAINT [FK_module_pages_module_pages]
GO

ALTER TABLE [dbo].[module_pages]  WITH NOCHECK ADD  CONSTRAINT [FK_module_pages_module_pages1] FOREIGN KEY([parent_page_id])
REFERENCES [dbo].[module_pages] ([id])
GO

ALTER TABLE [dbo].[module_pages] CHECK CONSTRAINT [FK_module_pages_module_pages1]
GO

ALTER TABLE [dbo].[module_pages]  WITH NOCHECK ADD  CONSTRAINT [FK_module_pages_module_pages2] FOREIGN KEY([add_page])
REFERENCES [dbo].[module_pages] ([id])
GO

ALTER TABLE [dbo].[module_pages] CHECK CONSTRAINT [FK_module_pages_module_pages2]
GO

ALTER TABLE [dbo].[module_pages]  WITH NOCHECK ADD  CONSTRAINT [FK_module_pages_module_pages3] FOREIGN KEY([show_page])
REFERENCES [dbo].[module_pages] ([id])
GO

ALTER TABLE [dbo].[module_pages] CHECK CONSTRAINT [FK_module_pages_module_pages3]
GO

ALTER TABLE [dbo].[module_pages]  WITH NOCHECK ADD  CONSTRAINT [FK_module_pages_modules] FOREIGN KEY([module_id])
REFERENCES [dbo].[modules] ([id])
GO

ALTER TABLE [dbo].[module_pages] CHECK CONSTRAINT [FK_module_pages_modules]
GO

ALTER TABLE [dbo].[module_pages]  WITH NOCHECK ADD  CONSTRAINT [FK_module_pages_page_types] FOREIGN KEY([page_type_id])
REFERENCES [dbo].[page_types] ([id])
GO

ALTER TABLE [dbo].[module_pages] CHECK CONSTRAINT [FK_module_pages_page_types]
GO


/****** Object:  Trigger [dbo].[Addmodules]    Script Date: 29/10/2024 2:52:06 pm ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE TRIGGER [dbo].[Addmodules]
   ON   [dbo].[modules]
   AFTER INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	DECLARE @id uniqueidentifier
	DECLARE @page_type_id bigint
	DECLARE @module_type_id bigint
	DECLARE @page_name varchar(max)
	DECLARE @module_name varchar(max)
	DECLARE @type varchar(max)
	DECLARE @layout varchar(max)

	DECLARE @slug varchar(MAX)
	DECLARE @database_table varchar(MAX)

	SELECT @id = [id], @module_name = [name], @slug = [slug], @module_type_id = [module_type_id]
	FROM inserted

	IF @slug IS NULL OR @slug = ''
	BEGIN
		SET @slug = REPLACE(@module_name, ' ','_')
		SET @slug = REPLACE(@slug, '/','_')
		SET @slug = REPLACE(@slug, '\','_')
		SET @slug = REPLACE(@slug, '#','')
		SET @slug = REPLACE(@slug, '@','')
		SET @slug = REPLACE(@slug, '"','')
		SET @slug = REPLACE(@slug, '[','')
		SET @slug = REPLACE(@slug, ']','')
		SET @slug = REPLACE(@slug, '{','')
		SET @slug = REPLACE(@slug, '"}','')
		SET @slug = REPLACE(@slug, '?','')
		SET @slug = REPLACE(@slug, '-','_')
		SET @slug = LOWER(@slug)
		SET @database_table = @slug

	UPDATE [dbo].[modules]
	SET [slug] = @slug, [database_table] = @database_table
	WHERE id = @id
	END

	IF @module_type_id <> 6
	BEGIN

	DECLARE db_cursor CURSOR FOR 
	SELECT id , name, [type], layout
	FROM  [dbo].[page_types]
	WHERE is_required = 1 

	OPEN db_cursor  
	FETCH NEXT FROM db_cursor INTO @page_type_id ,@page_name, @type ,@layout

	WHILE @@FETCH_STATUS = 0  
	BEGIN  
		  SET @page_name = @page_name + ' ' + @module_name
		  INSERT INTO [dbo].[module_pages]
		  ([module_id],[page_type_id],[name], [type], [layout])
		  VALUES(@id, @page_type_id, @page_name, @type, @layout)

		  FETCH NEXT FROM db_cursor INTO @page_type_id ,@page_name, @type ,@layout
	END 

	CLOSE db_cursor  
	DEALLOCATE db_cursor 
	END


	DECLARE @SQL nvarchar(1000) 

	SET @SQL = 'CREATE TABLE '+@database_table+' ( [id] [bigint] IDENTITY(1,1) NOT NULL) '
 
	EXEC (@SQL)

	


END
GO

ALTER TABLE [dbo].[modules] ENABLE TRIGGER [Addmodules]
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE TRIGGER [dbo].[module_itemsAdd]
   ON  [dbo].[module_items]
   AFTER INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	DECLARE @id uniqueidentifier
	DECLARE @module_id uniqueidentifier
	DECLARE @module_page_id uniqueidentifier
	DECLARE @name varchar(max)
	DECLARE @slug varchar(max)
	DECLARE @database_column varchar(max)
	DECLARE @control_type_id bigint
	DECLARE @sortOrder int

	SELECT @sortOrder = [sort_order], @id = [id], @module_id = [module_id], @name =  [name], @slug = [slug], @control_type_id = [control_type_id]
	FROM inserted


	IF @sortOrder = 0
	BEGIN
		UPDATE [dbo].[module_items]
		SET [sort_order] = (SELECT TOP 1 [sort_order] FROM [dbo].[module_items] WHERE [module_id] = @module_id ORDER BY [sort_order] DESC) + 1
		WHERE [id] = @id
	END
	IF @slug IS NULL OR @slug = ''
	BEGIN
		SET @slug = REPLACE(@name, ' ','_')
	SET @slug = REPLACE(@slug, '/','_')
	SET @slug = REPLACE(@slug, '\','_')
	SET @slug = REPLACE(@slug, '#','')
	SET @slug = REPLACE(@slug, '@','')
	SET @slug = REPLACE(@slug, '"','')
	SET @slug = REPLACE(@slug, '-','_')
	SET @slug = LOWER(@slug)
	SET @database_column = @slug

	UPDATE [dbo].[module_items]
	SET [slug] = @slug, [database_column] = @database_column
	WHERE id = @id
	END

	IF (SELECT alias FROM [dbo].[modules] WHERE [id] = @module_id)  = '' OR (SELECT alias FROM [dbo].[modules] WHERE [id] = @module_id) IS NULL
	BEGIN
		if @control_type_id = 1
		BEGIN
			UPDATE [dbo].[modules]
			SET [alias] = @database_column
			WHERE [id] = @module_id
		END
	END
	

	DECLARE module_itemsAdd_db_cursor CURSOR FOR 
	SELECT id
	FROM  [dbo].[module_pages]
	WHERE [module_id] = @module_id 

	OPEN module_itemsAdd_db_cursor  
	FETCH NEXT FROM module_itemsAdd_db_cursor INTO @module_page_id

	WHILE @@FETCH_STATUS = 0  
	BEGIN  

		IF (SELECT COUNT(*) FROM [dbo].[module_page_items] WHERE [module_page_id] = @module_page_id AND [module_item_id] = @id) = 0
		BEGIN
		INSERT INTO [dbo].[module_page_items]
		  ([module_page_id],[module_item_id],[control_type_id],[placeholder],[help],[slug],[icon],[style],[default_value],[validation],[row], [col], colspan, rowspan, is_show)
		  VALUES(@module_page_id, @id,
		  (SELECT [control_type_id] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [placeholder] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [help] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [slug] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [icon] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [style] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [default_value] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [validation] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [sort_order] FROM [dbo].[module_items] WHERE id = @id),
		  1,1,1,1
		  )
		END
		  

		  FETCH NEXT FROM module_itemsAdd_db_cursor INTO @module_page_id
	END 

	CLOSE module_itemsAdd_db_cursor  
	DEALLOCATE module_itemsAdd_db_cursor 

END
GO

ALTER TABLE [dbo].[module_items] ENABLE TRIGGER [module_itemsAdd]
GO

CREATE TRIGGER [dbo].[module_itemsAddUPdate]
   ON  [dbo].[module_items]
   AFTER UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	DECLARE @id uniqueidentifier
	DECLARE @module_id uniqueidentifier
	DECLARE @module_page_id uniqueidentifier
	DECLARE @name varchar(max)
	DECLARE @slug varchar(max)
	DECLARE @database_column varchar(max)
	DECLARE @control_type_id bigint

	SELECT @id = [id], @module_id = [module_id], @name =  [name], @slug = [slug], @control_type_id = [control_type_id]
	FROM inserted

	IF @slug IS NULL OR @slug = ''
	BEGIN
		SET @slug = REPLACE(@name, ' ','_')
	SET @slug = REPLACE(@slug, '/','_')
	SET @slug = REPLACE(@slug, '\','_')
	SET @slug = REPLACE(@slug, '#','')
	SET @slug = REPLACE(@slug, '@','')
	SET @slug = REPLACE(@slug, '"','')
	SET @slug = REPLACE(@slug, '-','_')
	SET @slug = LOWER(@slug)
	SET @database_column = @slug

	UPDATE [dbo].[module_items]
	SET [slug] = @slug, [database_column] = @database_column
	WHERE id = @id
	END

	IF (SELECT alias FROM [dbo].[modules] WHERE [id] = @module_id)  = '' OR (SELECT alias FROM [dbo].[modules] WHERE [id] = @module_id) IS NULL
	BEGIN
		if @control_type_id = 1
		BEGIN
			UPDATE [dbo].[modules]
			SET [alias] = @database_column
			WHERE [id] = @module_id
		END
	END
	

	DECLARE module_itemsAdd_db_cursor CURSOR FOR 
	SELECT id
	FROM  [dbo].[module_pages]
	WHERE [module_id] = @module_id 

	OPEN module_itemsAdd_db_cursor  
	FETCH NEXT FROM module_itemsAdd_db_cursor INTO @module_page_id

	WHILE @@FETCH_STATUS = 0  
	BEGIN  

		IF (SELECT COUNT(*) FROM [dbo].[module_page_items] WHERE [module_page_id] = @module_page_id AND [module_item_id] = @id) = 0
		BEGIN
		INSERT INTO [dbo].[module_page_items]
		  ([module_page_id],[module_item_id],[control_type_id],[placeholder],[help],[slug],[icon],[style],[default_value],[validation],[row], [col], colspan, rowspan, is_show, [is_required], [condition])
		  VALUES(@module_page_id, @id,
		  (SELECT [control_type_id] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [placeholder] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [help] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [slug] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [icon] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [style] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [default_value] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [validation] FROM [dbo].[module_items] WHERE id = @id),
		  (SELECT [sort_order] FROM [dbo].[module_items] WHERE id = @id),
		  1,1,1,1,(SELECT [is_required] FROM [dbo].[module_items] WHERE id = @id),(SELECT [condition] FROM [dbo].[module_items] WHERE id = @id)
		  )
		END
		  

		  FETCH NEXT FROM module_itemsAdd_db_cursor INTO @module_page_id
	END 

	CLOSE module_itemsAdd_db_cursor  
	DEALLOCATE module_itemsAdd_db_cursor 

END
GO

ALTER TABLE [dbo].[module_items] ENABLE TRIGGER [module_itemsAddUPdate]
GO



-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE TRIGGER [dbo].[module_pagesAddUpdate]
   ON  [dbo].[module_pages]
   AFTER INSERT,UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	DECLARE @id uniqueidentifier
	DECLARE @module_id uniqueidentifier
	DECLARE @module_item_id uniqueidentifier

	SELECT @id = [id], @module_id = [module_id]
	FROM inserted

	DECLARE module_pagesAddUpdate_db_cursor CURSOR FOR 
	SELECT id
	FROM  [dbo].[module_items]
	WHERE [module_id] = @module_id 

	OPEN module_pagesAddUpdate_db_cursor  
	FETCH NEXT FROM module_pagesAddUpdate_db_cursor INTO @module_item_id

	WHILE @@FETCH_STATUS = 0  
	BEGIN  

		IF (SELECT COUNT(*) FROM [dbo].[module_page_items] WHERE [module_item_id] = @module_item_id AND [module_page_id] = @id) = 0

		BEGIN
			INSERT INTO [dbo].[module_page_items]
		  ([module_page_id],[module_item_id],[control_type_id],[placeholder],[help],[slug],[icon],[style],[default_value],[validation],[row],[col] ,[rowspan],[colspan])
		  VALUES(@id, @module_item_id,
		  (SELECT [control_type_id] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [placeholder] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [help] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [slug] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [icon] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [style] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [default_value] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [validation] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  (SELECT [sort_order] FROM [dbo].[module_items] WHERE id = @module_item_id),
		  1,
		  1,
		  1
		  )

		END
		  

		  FETCH NEXT FROM module_pagesAddUpdate_db_cursor INTO @module_item_id
	END 

	CLOSE module_pagesAddUpdate_db_cursor  
	DEALLOCATE module_pagesAddUpdate_db_cursor 

END
GO

ALTER TABLE [dbo].[module_pages] ENABLE TRIGGER [module_pagesAddUpdate]
GO

DECLARE @control_type_id bigint
DECLARE @data_type_id bigint
DECLARE @sort_order int
DECLARE @name varchar(max)
DECLARE @slug varchar(max)
DECLARE @dataenum varchar(max)
DECLARE @database_column varchar(max)
DECLARE @length varchar(max)

DECLARE db_cursor CURSOR FOR 
SELECT 
      [control_type_id]
      ,[data_type_id]
      ,[sort_order]
      ,[name]
      ,[slug]
      ,[dataenum]
      ,[database_column]
      ,[length]
  FROM [SYSTEM].[dbo].[module_items]
  where module_id = (select m1.id from [SYSTEM].[dbo].[modules] m1 WHERE m1.[name] = 'System Setting')
  AND [name] NOT IN(select m2.name FROM [dbo].[module_items] m2 WHERE m2.module_id = (select id from [dbo].[modules] WHERE [name] = 'System Setting'))

	OPEN db_cursor  
	FETCH NEXT FROM db_cursor INTO @control_type_id,
	@data_type_id,
	@sort_order,
	@name,
	@slug,
	@dataenum,
	@database_column,
	@length

	WHILE @@FETCH_STATUS = 0  
	BEGIN  
		  INSERT INTO [dbo].[module_items]
		  ([module_id],
		  [control_type_id]
      ,[data_type_id]
      ,[sort_order]
      ,[name]
      ,[slug]
      ,[dataenum]
      ,[database_column]
      ,[length],[help])
		  VALUES(
		  (select m1.id from [dbo].[modules] m1 WHERE m1.[name] = 'System Setting')
		  ,@control_type_id
      ,@data_type_id
      ,@sort_order
      ,@name
      ,@slug
      ,@dataenum
      ,@database_column
      ,@length,'')

		  FETCH NEXT FROM db_cursor INTO @control_type_id,
	@data_type_id,
	@sort_order,
	@name,
	@slug,
	@dataenum,
	@database_column,
	@length

	END 

	CLOSE db_cursor  
	DEALLOCATE db_cursor 
	
	
UPDATE [dbo].[modules]
SET name = '(Deleted Module)',slug = NULL
WHERE temp_id IN(10031,10017,10011);


SET IDENTITY_INSERT [dbo].[module_types] ON;
INSERT INTO [dbo].[module_types]
([id],[module_type_name])
VALUES(8,'System Meta Data')
SET IDENTITY_INSERT [dbo].[module_types] OFF;


