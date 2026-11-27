USE [SYSTEM]
GO

/****** Object:  Trigger [dbo].[Addmodules]    Script Date: 23/10/2024 3:00:15 pm ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER TRIGGER [dbo].[Addmodules]
   ON   [dbo].[modules]
   AFTER INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	DECLARE @id bigint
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


