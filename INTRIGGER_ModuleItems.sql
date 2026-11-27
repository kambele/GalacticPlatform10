USE [SYSTEM]
GO

/****** Object:  Trigger [dbo].[module_itemsAdd]    Script Date: 23/10/2024 2:41:12 pm ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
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
	DECLARE @id bigint
	DECLARE @module_id bigint
	DECLARE @module_page_id bigint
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


