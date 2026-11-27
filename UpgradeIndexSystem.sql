USE [SYSTEM]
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
