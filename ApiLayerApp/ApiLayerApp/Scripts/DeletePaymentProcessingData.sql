BEGIN TRANSACTION;

BEGIN TRY
    -- Delete dependent records first
    DELETE FROM dead_letter_events;
    DELETE FROM delivery_attempts;
    DELETE FROM event_routes;
    DELETE FROM payment_events;
    DELETE FROM raw_notifications;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
