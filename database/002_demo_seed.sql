-- Local interview practice only. Password: Demo@12345
-- Never deploy fixed credentials to a shared environment.
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Email] = N'admin@interviewdesk.local')
BEGIN
    INSERT INTO [Users] ([Id], [FullName], [Email], [PasswordHash], [Role])
    VALUES (
        '11111111-1111-1111-1111-111111111111',
        N'Demo Administrator',
        N'admin@interviewdesk.local',
        N'AQAAAAIAAYagAAAAEOa//yNM+p8m7ESaPFA3/JpceK04fKN9aUCt4vPiarWppP8OzEW4TpbpmZ6Dno+5yA==',
        3);
END;

IF NOT EXISTS (SELECT 1 FROM [TicketCategories] WHERE [Name] = N'Application Support')
BEGIN
    INSERT INTO [TicketCategories] ([Id], [Name])
    VALUES ('22222222-2222-2222-2222-222222222222', N'Application Support');
END;

COMMIT;
